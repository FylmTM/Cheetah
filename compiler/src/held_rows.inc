// ---------------------------------------------------------------------------
// Loops over a query whose rows can be of the entity the code runs for
//
// Code that takes `mut Unit unit` changes a copy, put back as it ends. A loop over every Unit goes through the rows as
// they're stored, so a copy changed before the loop is put in its row first, as a row's end puts it (stmt.rows_put):
// once a loop, however many rows it has, and only where the lanes it reads are ones the code writes. Such a system runs
// its rows in order as it is (world_reads_own_writes), and what's put is what it writes anyway, so nothing of what runs
// beside what changes. Where the loop's own body changes the copy, its row is looked at again as the loop gets to it
// and after each change (stmt.rows_own).
//
// Which loops: from each code that holds a copy, through what it calls (find_held_rows). The copies are found as a World
// read finds them, by purr_bindings, whose `put` puts one back.

// The lanes of a query's binding `i` that loop `s` reads of its rows
static lane_mask loop_row_lanes(const stmt *s, const int i)
{
    const param *p = &s->query->query.items[i];
    const decl *d = p->type.decl, *row = s->query->type.decl;
    const lane_mask every = lane_every(comp_lanes(d));
    int f = 1;
    for (int k = 0; k < i; k++) f += param_binding(&s->query->query.items[k]) ? 1 : 0;
    const int size = decl_layout(d).size;
    if (size <= 0 || size > LANE_WRITES_MOST || comp_lanes(d) > LANE_MASK_MOST) return every;
    byte_writes r = {size, false, arena_alloc((size_t)size)};
    memset(r.bytes, 0, (size_t)size);
    const reads_root root = {NULL, s, &row->fields.items[f], true};
    stmt_reads(s->then_stmt, &root, &r);
    lane_mask mask;
    return reads_lane_mask(d, &r, &mask) ? mask : every;
}

static bool lanes_meet(const lane_mask *a, const lane_mask *b)
{
    for (int i = 0; i < LANE_MASK_WORDS; i++) if (a->w[i] & b->w[i]) return true;
    return false;
}

// Whether `e` is `row.entity`, of the row of loop `s`
static bool names_row_entity(const expr *e, const stmt *s)
{
    return e && e->kind == E_MEMBER && e->object && e->object->kind == E_NAME && e->object->bind == BIND_LOCAL && e->object->local == s
        && str_eq(e->member, s->query->type.decl->fields.items[0].name);
}

static bool reads_no_row(const expr *e, const stmt *s)
{
    if (!e) return true;
    if (e->block || e->lambda || e->lambda_body || (e->kind == E_NAME && e->bind == BIND_LOCAL && e->local == s)) return false;
    if (names_row_entity(e, s)) return true;
    for (int i = 0; i < e->args.count; i++) if (!reads_no_row(e->args.items[i], s)) return false;
    for (int i = 0; i < e->inits.count; i++) if (!reads_no_row(e->inits.items[i].value, s)) return false;
    return reads_no_row(e->object, s) && reads_no_row(e->lhs, s) && reads_no_row(e->rhs, s) && reads_no_row(e->cond, s);
}

// Whether condition `e` is settled by the row being the entity's own before it reads any of the row: `op` T_EQ, true
// for it (`o.entity == this || ..`), T_NE, false (`o.entity != this && ..`)
static bool settles_own(const expr *e, const stmt *s, const tok_kind op)
{
    if (!e || e->kind != E_BINARY) return false;
    if (e->op == (op == T_EQ ? T_OR : T_AND)) {
        return settles_own(e->lhs, s, op) || (reads_no_row(e->lhs, s) && settles_own(e->rhs, s, op));
    }
    if (e->op != op) return false;
    return (names_row_entity(e->lhs, s) && e->rhs->kind == E_THIS) || (names_row_entity(e->rhs, s) && e->lhs->kind == E_THIS);
}

// Whether a system's loop leaves the row of the entity it runs for out, by its first test
static bool loop_skips_own(const stmt *s)
{
    const stmt *t = s->then_stmt;
    int left = 0;
    while (t && t->kind == S_BLOCK && t->stmts.count) {
        left += t->stmts.count - 1;
        t = t->stmts.items[0];
    }
    if (!t || t->kind != S_IF) return false;
    const stmt *then = t->then_stmt;
    while (then && then->kind == S_BLOCK && then->stmts.count == 1) then = then->stmts.items[0];
    if (then && then->kind == S_CONTINUE && !t->else_stmt) return settles_own(t->cond, s, T_EQ);
    return !left && !t->else_stmt && settles_own(t->cond, s, T_NE);
}

typedef struct held_rows {
    const program *prog;
    const decl *code; // What holds the copy
    const decl *comp;
    lane_mask lanes;  // What it can have changed of it
    bool own;         // The copy is of the entity its code runs for, whose row a loop of its text may leave out
    bool any;
    VEC(const decl *) seen;
} held_rows;

static bool held_rows_routine(held_rows *h, decl *m);

// Loop `s` of `code` may come after a change
static bool held_rows_loop(held_rows *h, const decl *code, stmt *s)
{
    const param *q = s->query;
    if (!q || q->query_local || q->query_rows || (h->own && code == h->code && loop_skips_own(s))) return false;
    bool any = false;
    for (int i = 0; i < q->query.count; i++) {
        const param *p = &q->query.items[i];
        if (!param_binding(p) || p->type.decl != h->comp) continue;
        const lane_mask reads = loop_row_lanes(s, i);
        any = any || lanes_meet(&reads, &h->lanes);
    }
    if (any) s->rows_put = true;
    return any;
}

static bool held_rows_stmt(held_rows *h, const decl *code, stmt *s);

static bool held_rows_expr(held_rows *h, const decl *code, expr *e)
{
    if (!e) return false;
    bool any = e->method ? held_rows_routine(h, (decl *)(uintptr_t)e->method) : false;
    any |= held_rows_expr(h, code, e->object);
    any |= held_rows_expr(h, code, e->lhs);
    any |= held_rows_expr(h, code, e->rhs);
    any |= held_rows_expr(h, code, e->cond);
    any |= held_rows_expr(h, code, e->priority_arg);
    any |= held_rows_expr(h, code, e->lambda_body);
    for (int i = 0; i < e->args.count; i++) any |= held_rows_expr(h, code, e->args.items[i]);
    for (int i = 0; i < e->inits.count; i++) any |= held_rows_expr(h, code, e->inits.items[i].value);
    any |= held_rows_stmt(h, code, e->block);
    any |= held_rows_stmt(h, code, e->step);
    any |= held_rows_stmt(h, code, e->binding);
    any |= held_rows_stmt(h, code, e->out_local);
    return any;
}

static bool held_rows_stmt(held_rows *h, const decl *code, stmt *s)
{
    if (!s) return false;
    bool any = (s->kind == S_FOREACH || s->kind == S_PARALLEL) && s->query ? held_rows_loop(h, code, s) : false;
    any |= held_rows_expr(h, code, s->cond);
    any |= held_rows_expr(h, code, s->value);
    any |= held_rows_expr(h, code, s->target);
    any |= held_rows_expr(h, code, s->property_set);
    any |= held_rows_expr(h, code, s->by);
    any |= held_rows_expr(h, code, s->offset);
    any |= held_rows_stmt(h, code, s->init);
    any |= held_rows_stmt(h, code, s->step);
    any |= held_rows_stmt(h, code, s->then_stmt);
    any |= held_rows_stmt(h, code, s->else_stmt);
    for (int i = 0; i < s->stmts.count; i++) any |= held_rows_stmt(h, code, s->stmts.items[i]);
    for (int i = 0; i < s->cases.count; i++) {
        switch_case *c = &s->cases.items[i];
        for (int k = 0; k < c->labels.count; k++) any |= held_rows_expr(h, code, c->labels.items[k]);
        for (int k = 0; k < c->body.count; k++) any |= held_rows_stmt(h, code, c->body.items[k]);
    }
    return any;
}

// ...and every loop of a function called then, and of what it calls
static bool held_rows_routine(held_rows *h, decl *m)
{
    if (!m->body || m->is_extern || (m->kind != DECL_FUNCTION && m->kind != DECL_METHOD)) return false;
    for (int i = 0; i < h->seen.count; i++) if (h->seen.items[i] == m) return m->rows_held;
    vec_push(h->seen, m);
    if (!held_rows_stmt(h, m, m->body)) return false;
    return m->rows_held = true;
}

static bool held_rows_late(void *with, stmt *loop, const decl *called)
{
    held_rows *h = with;
    const bool any = loop ? held_rows_loop(h, h->code, loop) : held_rows_routine(h, (decl *)(uintptr_t)called);
    h->any = h->any || any;
    return any;
}

// What an Edit's block of a component runs: the copy it changes may be of any entity
static void held_rows_edits_stmt(const program *prog, decl *code, const stmt *s);
static void held_rows_edits(const program *prog, decl *code, const expr *e)
{
    if (!e) return;
    if (e->call == CALL_WORLD && e->block && str_eq_c(e->name, "Edit") && !e->type_decl->is_local) {
        held_rows h = {.prog = prog, .code = code, .comp = e->type_decl, .lanes = lane_every(comp_lanes(e->type_decl))};
        if (held_rows_stmt(&h, code, e->block)) code->rows_held = ((decl *)(uintptr_t)h.comp)->rows_held = true;
    }
    held_rows_edits(prog, code, e->object);
    held_rows_edits(prog, code, e->lhs);
    held_rows_edits(prog, code, e->rhs);
    held_rows_edits(prog, code, e->cond);
    for (int i = 0; i < e->args.count; i++) held_rows_edits(prog, code, e->args.items[i]);
    for (int i = 0; i < e->inits.count; i++) held_rows_edits(prog, code, e->inits.items[i].value);
    held_rows_edits_stmt(prog, code, e->block);
}

static void held_rows_edits_stmt(const program *prog, decl *code, const stmt *s)
{
    if (!s) return;
    held_rows_edits(prog, code, s->cond);
    held_rows_edits(prog, code, s->value);
    held_rows_edits(prog, code, s->target);
    held_rows_edits_stmt(prog, code, s->init);
    held_rows_edits_stmt(prog, code, s->step);
    held_rows_edits_stmt(prog, code, s->then_stmt);
    held_rows_edits_stmt(prog, code, s->else_stmt);
    for (int i = 0; i < s->stmts.count; i++) held_rows_edits_stmt(prog, code, s->stmts.items[i]);
    for (int i = 0; i < s->cases.count; i++) {
        for (int k = 0; k < s->cases.items[i].body.count; k++) held_rows_edits_stmt(prog, code, s->cases.items[i].body.items[k]);
    }
}

// What statement or expression-statement `s` of `code` can change of a copy of `comp` the code around it holds
static lane_mask held_rows_writes(const decl *code, const stmt *s, const decl *comp)
{
    const int lanes = comp_lanes(comp);
    lane_mask mask = {{0}};
    if (lanes > LANE_MASK_MOST || stmt_writes_component(s, comp)) return lane_every(lanes);
    if (code->kind == DECL_METHOD && code->owner == comp && code->is_mut_method) return lane_every(lanes);
    for (int i = 0; i < code->params.count; i++) {
        const param *p = &code->params.items[i];
        if (p->type.kind != TY_COMPONENT || p->type.decl != comp || p->mode != PARAM_MUT) continue;
        const int width = comp_width(comp), size = type_layout(p->type).size;
        if (size != lanes * width || size > LANE_WRITES_MOST) return lane_every(lanes);
        byte_writes w = {size, false, arena_alloc((size_t)size)};
        memset(w.bytes, 0, (size_t)size);
        stmt_writes(s, p, &w);
        if (w.all) return lane_every(lanes);
        for (int b = 0; b < size; b++) if (w.bytes[b]) lane_set(&mask, b / width);
    }
    return mask;
}

// The loops of `code` whose own steps change what they read of a row that may be the entity's
static void held_rows_steps(const decl *code, stmt *s)
{
    if (!s) return;
    if (s->kind == S_FOREACH && s->query && s->query->query.count <= 32) {
        for (int i = 0; s->rows_put && i < s->query->query.count; i++) {
            const param *p = &s->query->query.items[i];
            if (!param_binding(p) || !p->type.decl->rows_held) continue;
            const lane_mask reads = loop_row_lanes(s, i), writes = held_rows_writes(code, s->then_stmt, p->type.decl);
            if (lanes_meet(&reads, &writes)) s->rows_own |= 1u << i;
        }
    }
    held_rows_steps(code, s->init);
    held_rows_steps(code, s->step);
    held_rows_steps(code, s->then_stmt);
    held_rows_steps(code, s->else_stmt);
    if (s->value) held_rows_steps(code, s->value->block);
    for (int i = 0; i < s->stmts.count; i++) held_rows_steps(code, s->stmts.items[i]);
    for (int i = 0; i < s->cases.count; i++) {
        for (int k = 0; k < s->cases.items[i].body.count; k++) held_rows_steps(code, s->cases.items[i].body.items[k]);
    }
}

static bool any_held_rows(const program *prog)
{
    for (int i = 0; i < prog->components.count; i++) if (prog->components.items[i]->rows_held) return true;
    return false;
}

static bool calls_held_rows(const expr *e, const void *with)
{
    (void)with;
    return e->method && e->method->rows_held && (e->method->kind == DECL_FUNCTION || e->method->kind == DECL_METHOD);
}

static void find_held_rows(gen *g)
{
    const program *prog = g->prog;
    for (int pass = 0; pass < 2; pass++) {
        for (int i = 0; i < prog->decls.count; i++) {
            decl *d = prog->decls.items[i];
            for (int k = -1; k < d->methods.count; k++) {
                decl *code = k < 0 ? d : d->methods.items[k];
                if (!code->body || code->is_view || code->is_local || code->is_worker
                    || (code->kind != DECL_SYSTEM && code->kind != DECL_FUNCTION && code->kind != DECL_METHOD)) continue;
                if (pass) {
                    held_rows_steps(code, code->body);
                    continue;
                }
                held_rows_edits_stmt(prog, code, code->body);
                const bool rows = code->kind == DECL_SYSTEM && !code->is_async;
                if (!rows && !code->is_async) continue; // A function's is its caller's
                for (int n = 0; n < code->params.count; n++) {
                    param *p = &code->params.items[n];
                    decl *comp = p->type.kind == TY_COMPONENT ? (decl *)(uintptr_t)p->type.decl : NULL;
                    if (!comp || comp->is_local || p->mode != PARAM_MUT || (rows && !world_reads_own_writes(code))) continue;
                    held_rows h = {.prog = prog, .code = code, .comp = comp, .own = !stmt_writes_component(code->body, comp)};
                    h.lanes = rows ? written_lanes(g, code, comp->index) : lane_every(comp_lanes(comp));
                    if (rows) held_rows_after_change(code, comp, held_rows_late, &h);
                    else h.any = held_rows_stmt(&h, code, code->body);
                    if (h.any) p->rows_put = code->rows_held = comp->rows_held = true;
                }
            }
        }
        if (!any_held_rows(prog)) return;
    }
    // What calls such a function hands it what it holds, or is handed itself
    for (bool grew = true; grew;) {
        grew = false;
        for (int i = 0; i < prog->decls.count; i++) {
            decl *d = prog->decls.items[i];
            for (int k = -1; k < d->methods.count; k++) {
                decl *code = k < 0 ? d : d->methods.items[k];
                if (!code->rows_held && code->body && gather_find_stmt(code->body, calls_held_rows, NULL)) code->rows_held = grew = true;
            }
        }
    }
}

// ...and what puts a copy back: the lanes a system's row end does, or all an Edit's or a task's does
static const char *held_put_name(const decl *code, const param *p)
{
    sb b = {0};
    if (code && code->kind == DECL_SYSTEM && !code->is_async) sb_printf(&b, "purr_put_%s_%d", decl_cname(code), (int)(p - code->params.items));
    else sb_printf(&b, "purr_put_all_%s", type_cname(p->type.decl));
    return b.data;
}

static void gen_held_put(gen *g, const char *name, const decl *comp, const lane_run *runs, const int n)
{
    sb *o = &g->c;
    sb_printf(o, "static __attribute__((unused)) void %s(void *w, const purr_entity e, const void *v)\n{\n"
                 "    const purr_location loc = purr_entity_location(&((purr_world *)w)->entities, e);\n"
                 "    if (loc.archetype >= PURR_ARCHETYPE_COUNT || purr_comp_col_%s[loc.archetype] == UINT16_MAX) return;\n"
                 "    const purr_arch_desc *const ad = &purr_arches[loc.archetype];\n"
                 "    purr_table *const t = (purr_table *)(void *)((uint8_t *)w + ad->table_offset);\n",
              name, type_cname(comp));
    for (int r = 0; r < n; r++) {
        sb_printf(o, "    purr_table_scatter(t, ad->columns, loc.row, purr_comp_col_%s[loc.archetype] + %du, %du, %du, (const uint8_t *)v + %d);\n",
                  type_cname(comp), runs[r].first, runs[r].count, comp_width(comp), runs[r].first * comp_width(comp));
    }
    sb_put(o, "}\n\n");
}

static void gen_held_puts(gen *g)
{
    if (!any_held_rows(g->prog)) return;
    sb *o = &g->c;
    sb_put(o, "// What code has changed of its copy of a component, put in its row before a loop goes through the rows\n\n");
    for (int c = 0; c < g->prog->components.count; c++) {
        const decl *d = g->prog->components.items[c];
        if (!d->rows_held || !comp_stored_count(g, c) || !comp_lanes(d)) continue;
        const param p = {.type = {TY_COMPONENT, (decl *)(uintptr_t)d}};
        const lane_run all = {0, comp_lanes(d)};
        gen_held_put(g, held_put_name(NULL, &p), d, &all, 1);
        for (int i = 0; i < g->prog->decls.count; i++) { // (A handler of an event too)
            const decl *sys = g->prog->decls.items[i];
            if (sys->kind != DECL_SYSTEM) continue;
            for (int k = 0; k < sys->params.count; k++) {
                if (!sys->params.items[k].rows_put || sys->params.items[k].type.decl != d || sys->is_async) continue;
                lane_run runs[LANE_MASK_MOST];
                const int n = written_runs(g, sys, c, runs);
                gen_held_put(g, held_put_name(sys, &sys->params.items[k]), d, runs, n);
            }
        }
    }
    sb_put(o, "PURR_HELPER void purr_rows_take(const purr_world *w, const purr_entity e, const uint16_t *cols, const uint32_t first,\n"
              "                                const uint32_t lanes, const uint32_t width, void *v)\n{\n"
              "    const purr_location loc = purr_entity_location(&w->entities, e);\n"
              "    if (loc.archetype >= PURR_ARCHETYPE_COUNT || cols[loc.archetype] == UINT16_MAX) return;\n"
              "    const purr_arch_desc *const ad = &purr_arches[loc.archetype];\n"
              "    purr_table_gather((const purr_table *)(const void *)((const uint8_t *)w + ad->table_offset), ad->columns, loc.row,\n"
              "                      cols[loc.archetype] + first, lanes, width, v);\n}\n\n");
}

// The world a loop's query is of, as its code has it; NULL for rows made before the code ran, and a local world's
static const char *held_rows_world(gen *g, const stmt *s)
{
    const param *q = s->query;
    const param *of = q->function_param ? source_query(query_source(g->routine, g->borrow, q)) : q;
    if (of->query_local || of->query_rows || !bindings_here(g) || (g->task && g->task->local) || (g->code && (g->code->is_view || g->code->is_local))) return NULL;
    return q->function_param ? local_cname(g, q->name) : "purr_w";
}

// Before a loop
static void gen_held_rows_put(gen *g, const stmt *s)
{
    const char *w = s->rows_put ? held_rows_world(g, s) : NULL;
    for (int i = 0; w && i < s->query->query.count; i++) {
        const param *p = &s->query->query.items[i];
        if (!param_binding(p) || !p->type.decl->rows_held || !comp_stored_count(g, p->type.decl->index)) continue;
        line(g, &g->c, "purr_rows_put(purr_bindings, %s, %du);", w, p->type.decl->index);
    }
}

// The copy of `comp` a loop in a system's own body can change: what holds it is known there, so its row takes the lanes
// from it by one test of the entity. (A call would have it kept in memory, written and read again at every row.) NULL
// where something else may hold one too, or change it: found by purr_bindings then
static const param *held_rows_param(gen *g, const decl *comp)
{
    const decl *sys = g->code;
    if (g->routine || g->task || g->direct_lanes || !sys || sys->kind != DECL_SYSTEM || sys->is_async || comp_lanes(comp) > LANE_MASK_MOST
        || stmt_writes_component(sys->body, comp)) return NULL;
    const param *held = NULL;
    for (int i = 0; i < sys->params.count; i++) {
        const param *p = &sys->params.items[i];
        if (p->type.kind != TY_COMPONENT || p->type.decl != comp || p->mode != PARAM_MUT) continue;
        if (held || !p->rows_put) return NULL;
        held = p;
    }
    return held;
}

// As a loop gets to a row, and after a statement of its steps that changes the copy: the row's, if it's the entity's own
static void gen_held_row_own(gen *g, const stmt *s, const char *name, const unsigned which)
{
    const char *w = s->rows_own & which ? held_rows_world(g, s) : NULL;
    const decl *row = s->query->type.decl;
    for (int i = 0, f = 1; w && i < s->query->query.count; i++) {
        const param *p = &s->query->query.items[i];
        if (!param_binding(p)) continue;
        const field *value = &row->fields.items[f++];
        const decl *d = p->type.decl;
        if (!(s->rows_own & which & 1u << i) || !comp_stored_count(g, d->index)) continue;
        lane_mask reads = loop_row_lanes(s, i);
        const param *held = held_rows_param(g, d);
        if (held) { // Those it writes: the others are the row's, as the loop read them
            const lane_mask writes = written_lanes(g, g->code, d->index);
            for (int k = 0; k < LANE_MASK_WORDS; k++) reads.w[k] &= writes.w[k];
            line(g, &g->c, "if (purr_entity_equal(%s.%s, purr_this)) { // The row of what the code runs for: as it is now", name,
                 field_cname(&row->fields.items[0]));
        } else line(g, &g->c, "if (purr_rows_own(purr_bindings, %s, %s.%s, %du)) { // The row of what the code runs for: as it is now", w, name,
             field_cname(&row->fields.items[0]), d->index);
        const int lanes = comp_lanes(d), width = comp_width(d);
        for (int k = 0, run; k < lanes; k += run) {
            const bool read = lanes > LANE_MASK_MOST || lane_has(&reads, k);
            for (run = 1; k + run < lanes && (lanes > LANE_MASK_MOST || lane_has(&reads, k + run)) == read;) run++;
            if (read && held) line(g, &g->c, "    memcpy((uint8_t *)&%s.%s + %d, (const uint8_t *)%s + %d, %d);", name, field_cname(value), k * width,
                                   local_cname(g, held->name), k * width, run * width);
            else if (read) line(g, &g->c, "    purr_rows_take(%s, %s.%s, purr_comp_col_%s, %du, %du, %du, (uint8_t *)&%s.%s + %d);", w, name,
                           field_cname(&row->fields.items[0]), type_cname(d), k, run, width, name, field_cname(value), k * width);
        }
        line(g, &g->c, "}");
    }
}

// After statement `s`: the rows of the loops around it, where it changed what they read
static void gen_held_rows_changed(gen *g, const stmt *s)
{
    if (s->kind != S_ASSIGN && s->kind != S_EXPR && s->kind != S_VAR) return;
    const decl *code = g->routine ? g->routine : query_home(g);
    for (int i = 0; code && i < g->held_loops.count; i++) {
        const stmt *loop = g->held_loops.items[i].loop;
        unsigned which = 0;
        for (int k = 0; k < loop->query->query.count && k < 32; k++) {
            if (!(loop->rows_own >> k & 1u)) continue;
            const lane_mask reads = loop_row_lanes(loop, k), writes = held_rows_writes(code, s, loop->query->query.items[k].type.decl);
            if (lanes_meet(&reads, &writes)) which |= 1u << k;
        }
        if (which) gen_held_row_own(g, loop, g->held_loops.items[i].name, which);
    }
}
