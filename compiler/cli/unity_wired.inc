// What the Inspector wires to a Button's OnClick, or to any other event of Unity's that runs on one machine.
// Included by unity_assets.c.
//
// A method of a simulated class with no mark that changes the match is no code a click may call: it would change this
// machine's copy alone, until the next tick took it back. The lowering says so where C# calls or hands one on
// (PCS0506); a scene or a prefab that names one is C# nobody wrote, so the build says it here. The facts list those
// methods (`"changes"`, Lowerer.Identity.Helpers.cs), and each persistent call of a scene's or a prefab's own objects,
// or of a change it makes to an instance's, that names one is an error at the object, with what to do.
//
// A UnityEvent the simulation raises is no part of it: the match calls its listeners (unity_listeners.inc). None of this
// runs for a project whose classes have no such method.

// A method a click can't call: its class as Unity saves it, where it is, and whether it can be a [Command] itself
typedef struct wired_method {
    char *type;
    char *method;
    char *file;
    int line;
    bool command;
} wired_method;

static wired_method *wired_methods;
static int wired_method_count, wired_method_capacity;

static void wired_reset(void)
{
    for (int i = 0; i < wired_method_count; i++) {
        free(wired_methods[i].type);
        free(wired_methods[i].method);
        free(wired_methods[i].file);
    }
    free(wired_methods);
    wired_methods = NULL;
    wired_method_count = wired_method_capacity = 0;
}

// An assembly's facts' "changes"
static void wired_read(const json *facts)
{
    const json *listed = json_get(facts, "changes");
    for (int i = 0; listed && listed->kind == JSON_ARRAY && i < listed->count; i++) {
        const json *j = listed->items[i], *command = json_get(j, "command");
        const char *type = json_str(json_get(j, "class")), *method = json_str(json_get(j, "method")), *file = json_str(json_get(j, "file"));
        if (!type || !method || !file) continue;
        grow((void **)&wired_methods, &wired_method_capacity, wired_method_count, sizeof *wired_methods);
        wired_methods[wired_method_count++] = (wired_method){dup(type), dup(method), dup(file), json_int(json_get(j, "line"), 0),
                                                             command && command->kind == JSON_TRUE};
    }
}

// The method a call names, by the type Unity saved ("Game.Player, Assembly-CSharp"), where a click can't call it
static const wired_method *wired_method_of(const char *saved, const char *method)
{
    if (!saved || !method || !method[0]) return NULL;
    for (int i = 0; i < wired_method_count; i++) {
        const wired_method *w = &wired_methods[i];
        const size_t n = strlen(w->type);
        if (strcmp(w->method, method) == 0 && strncmp(saved, w->type, n) == 0 && (saved[n] == ',' || saved[n] == '\0')) return w;
    }
    return NULL;
}

// The object of `file` with the ID a component or a change names, among those under `n`
static const node *wired_node(const node *n, const char *guid, const int64_t id)
{
    for (int i = 0; i < n->id_count; i++) {
        if (n->ids[i].file_id == id && strcmp(n->ids[i].guid, guid) == 0) return n;
    }
    for (int i = 0; i < n->child_count; i++) {
        const node *found = wired_node(n->children[i], guid, id);
        if (found) return found;
    }
    return NULL;
}

// An event's field as the Inspector shows it: OnClick for m_OnClick, onClick for a script's own
static const char *wired_event(const char *field) { return strncmp(field, "m_", 2) == 0 && field[2] ? field + 2 : field; }

static void wired_say(emitter *e, const node *n, const char *object, const char *field, const wired_method *w)
{
    char *said = n ? object_said(e, n) : dup(object ? object : "An object");
    const char *event = wired_event(field);
    const size_t length = strcspn(event, "."); // (a change's path goes on: m_OnClick.m_PersistentCalls...)
    const char *slash = strrchr(w->file, '/'), *file = slash ? slash + 1 : w->file, *dot = strrchr(w->type, '.'), *type = dot ? dot + 1 : w->type;
    const bool setter = strncmp(w->method, "set_", 4) == 0;
    const char *method = setter ? w->method + 4 : w->method;
    text fix = {0};
    if (w->command) putf(&fix, "Make `%s` a [Command] (%s line %d)", method, file, w->line);
    else putf(&fix, "Wire a [Command] method that %s `%s` instead (%s line %d)", setter ? "sets" : "calls", method, file, w->line);
    say_error_at(e->file->local, 0, 0,
                 "%s's %.*s %s `%s.%s` in the Inspector, which changes simulation state, and this event runs only on this machine. %s",
                 said, (int)length, event, setter ? "sets" : "calls", type, method, fix.s);
    e->p->failed = true;
    free(fix.s);
    free(said);
}

// The calls saved under `y`, a value of the component's field `field`
static void wired_calls(emitter *e, const yaml_file *f, const yaml_document *d, const yaml_node *y, const char *field)
{
    if (!y) return;
    if (y->kind == YAML_SEQ) {
        for (int i = 0; i < y->count; i++) wired_calls(e, f, d, y->items[i], field);
        return;
    }
    if (y->kind != YAML_MAP) return;
    const yaml_node *calls = yaml_get(yaml_get(y, "m_PersistentCalls"), "m_Calls");
    for (int i = 0; calls && calls->kind == YAML_SEQ && i < calls->count; i++) {
        const yaml_node *call = calls->items[i];
        const wired_method *w = wired_method_of(yaml_text(call, "m_TargetAssemblyTypeName", ""), yaml_text(call, "m_MethodName", ""));
        char unused[33];
        // Off, or on no object: Unity calls nothing
        if (!w || yaml_number(call, "m_CallState", 2) == 0 || !yaml_reference(yaml_get(call, "m_Target"), unused)) continue;
        const int64_t id = yaml_reference(yaml_get(d->body, "m_GameObject"), unused);
        const yaml_document *object = yaml_find_document(f, id);
        wired_say(e, wired_node(e->root, e->file->guid, id), object ? yaml_text(object->body, "m_Name", NULL) : NULL, field, w);
    }
    for (int i = 0; i < y->count; i++) {
        if (y->items[i]->kind != YAML_SCALAR) wired_calls(e, f, d, y->items[i], field);
    }
}

// Whether the match calls the listeners of a class's field (unity_listeners.inc)
static bool wired_heard(const map_component *c, const char *field)
{
    for (; c; c = base_of(c)) {
        for (int i = 0; i < c->field_count; i++) {
            if (c->fields[i].listeners && strcmp(c->fields[i].key, field) == 0) return true;
        }
    }
    return false;
}

// What an instance's changes wire: one call's type and method are changes of their own, beside each other in the file.
// One that changes the method alone keeps the prefab's type, which the prefab's own call says
static void wired_changes(emitter *e, const yaml_document *d)
{
    const yaml_node *changes = yaml_get(yaml_get(d->body, "m_Modification"), "m_Modifications");
    static const char named[] = ".m_MethodName";
    for (int i = 0; changes && changes->kind == YAML_SEQ && i < changes->count; i++) {
        const yaml_node *one = changes->items[i];
        const char *path = yaml_text(one, "propertyPath", ""), *method = yaml_text(one, "value", "");
        const size_t n = strlen(path);
        if (n < sizeof named || strcmp(path + n - (sizeof named - 1), named) != 0 || !strstr(path, ".m_PersistentCalls.m_Calls.Array.data[")) continue;
        const size_t call = n - (sizeof named - 1);
        char guid[33], other[33];
        const int64_t id = yaml_reference(yaml_get(one, "target"), guid);
        const char *type = NULL;
        bool off = false;
        for (int k = 0; k < changes->count; k++) {
            const yaml_node *beside = changes->items[k];
            const char *at = yaml_text(beside, "propertyPath", "");
            if (strncmp(at, path, call) != 0 || yaml_reference(yaml_get(beside, "target"), other) != id || strcmp(guid, other) != 0) continue;
            if (strcmp(at + call, ".m_TargetAssemblyTypeName") == 0) type = yaml_text(beside, "value", "");
            else if (strcmp(at + call, ".m_CallState") == 0) off = yaml_number(beside, "value", 2) == 0;
        }
        const wired_method *w = off ? NULL : wired_method_of(type, method);
        if (!w) continue;
        // A field of a simulated class's that the match raises, by its name: the change says no class
        const size_t field = strcspn(path, ".");
        bool heard = false;
        for (int c = 0; c < e->p->component_count && !heard; c++) {
            for (int k = 0; k < e->p->components[c].field_count && !heard; k++) {
                const map_field *of = &e->p->components[c].fields[k];
                heard = of->listeners && strlen(of->key) == field && strncmp(of->key, path, field) == 0;
            }
        }
        if (heard) continue;
        const char *name = NULL; // The instance's, where it is named
        for (int k = 0; k < changes->count && !name; k++) {
            if (strcmp(yaml_text(changes->items[k], "propertyPath", ""), "m_Name") == 0) name = yaml_text(changes->items[k], "value", NULL);
        }
        wired_say(e, wired_node(e->root, guid, id), name, path, w);
    }
}

// Every event of the asset's own objects, once each is named (write_prefab)
static void wired_said(emitter *e)
{
    if (!wired_method_count) return;
    asset *a = (asset *)e->file;
    const yaml_file *f = yaml_acquire_with_body(e->p, a, NULL);
    for (int i = 0; f && i < f->count; i++) {
        const yaml_document *d = &f->documents[i];
        if (d->class_id == 1001) wired_changes(e, d);
        if (d->class_id != 114 || !d->body || d->body->kind != YAML_MAP) continue;
        char guid[33];
        yaml_reference(yaml_get(d->body, "m_Script"), guid);
        const map_component *of = component_of(e->p, guid);
        for (int k = 0; k < d->body->count; k++) {
            if (d->body->items[k]->kind == YAML_SCALAR || (of && wired_heard(of, d->body->keys[k]))) continue;
            wired_calls(e, f, d, d->body->items[k], d->body->keys[k]);
        }
    }
    if (f) yaml_release(e->p, a, false);
}
