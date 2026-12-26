// The arena's page (web/tests/arena) as `vite build` leaves it, played by bots on bad networks, each in a browser of its
// own: a Consensus room of three on this machine's relay, one far away with loss, one that loses its network, and then its
// page, and comes back (platform/tests/consensus/bad_match.mjs). For hours with --minutes, where memory is read as well.
//
//   node web/tests/bad_network.mjs --purr <an installed purr> [--browser <chrome|edge>] [--minutes 1]

import { cpSync, existsSync, mkdirSync, mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { join, resolve } from 'node:path';
import { parseArgs } from 'node:util';
import { build } from 'vite';
import { badMatch } from '../../platform/tests/consensus/bad_match.mjs';
import { folder, isolated, serve } from '../../tools/test_program.mjs';
import { resolveBrowser } from './browser.mjs';

const { values: options } = parseArgs({ options: { purr: { type: 'string' }, browser: { type: 'string' }, minutes: { type: 'string' } } });
if (!options.purr || !existsSync(options.purr)) {
    console.log(`web bad network: --purr names an installed purr, and was ${options.purr ?? 'not given'}`);
    process.exit(2);
}
const browser = resolveBrowser(options.browser);
if (!browser) {
    console.log('SKIPPED: no Chrome or Edge found. Set PURR_BROWSER to run web tests.');
    process.exit(0);
}
Object.assign(process.env, { PURR_COMMAND: resolve(options.purr), PURR_HIDDEN: '1' });
const here = import.meta.dirname, out = join(here, '.out', 'bad-network'), project = join(out, 'project');
rmSync(out, { recursive: true, force: true });
cpSync(join(here, 'arena'), project, { recursive: true });
cpSync(join(here, 'bad_network', 'main.ts'), join(project, 'src', 'main.ts'));
await build({ logLevel: 'error', configFile: join(project, 'vite.config.ts'), root: project, build: { outDir: join(out, 'dist'), emptyOutDir: true } });

const pages = await serve(folder(join(out, 'dist'), isolated)), logs = join(out, 'logs');
mkdirSync(logs);
const found = await badMatch({ command: browser, out: logs, minutes: Number(options.minutes ?? 1), over: 'websocket', wrong: /CONSOLE.*(error|desync|uncaught)/i,
    // The browser writes the page's console with its own. A page behind others is no slower than the one in front
    words: ({ number, relay, key, join: code }) => ['--headless', '--mute-audio', '--no-first-run', '--no-default-browser-check', '--disable-extensions', '--disable-gpu',
        '--disable-background-timer-throttling', '--disable-renderer-backgrounding', '--enable-logging=stderr', `--user-data-dir=${mkdtempSync(join(out, `player${number}-`))}`,
        `${pages.url}/?${new URLSearchParams({ bot: number, relay, key, join: code })}`] });
writeFileSync(join(logs, 'found.json'), JSON.stringify(found, null, 1));
console.log(JSON.stringify(found, null, 1));
console.log(found.problems.length ? `web bad network: FAILED: ${found.problems.length} problems; what each page said is in ${logs}` : 'ok: web bad network');
process.exit(found.problems.length ? 1 : 0);
