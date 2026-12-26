// One player's bad network, for tests that play finished games: everything a game says to PurrLay and hears from it goes
// through here, held back, unevenly, some of it lost, and cut off whole while the network is out. PURR_RELAY is `url`, so
// the game is the one players get, with nothing in it for a test. In front of consensus_local.mjs or purrlay_local.mjs.
//
//   const network = await badNetwork(lay.url, { delay: 120, jitter: 25, loss: 0.05 });   // milliseconds each way
//   network.url      the balancer, for the player's PURR_RELAY
//   network.out()    nothing comes or goes and neither side is told, as a phone in a tunnel, until network.back()
//   network.counts   { udp, lost, tcp, stalls }: datagrams, those lost, what the WebSocket carried, and its waits
//
// A lost datagram is gone. Lost TCP is sent again: everything after it waits a round trip. Everything is on 127.0.0.1.

import { createSocket } from 'node:dgram';
import { createServer } from 'node:http';
import { createConnection, createServer as createTcp } from 'node:net';

const host = '127.0.0.1';
const listen = server => new Promise(done => server.listen(0, host, done));

export async function badNetwork(relay, { delay = 0, jitter = 0, loss = 0, seed = 1 } = {}) {
    const counts = { udp: 0, lost: 0, tcp: 0, stalls: 0 }, sockets = new Set(), tcp = new Map(), udp = new Map();
    const waiting = []; // For the network to be back
    let isOut = false;
    const random = () => (seed = seed * 48271 % 0x7fffffff) / 0x7fffffff;
    const wait = () => Math.max(0, delay + (2 * random() - 1) * jitter);

    // One way of a connection: in order, so what waits holds back all that follows
    function pipe(from, to) {
        let due = 0;
        const queue = []; // Two timers due at once fire in either order: each takes the oldest there is
        const next = () => {
            if (isOut) return waiting.push(next); // Sent again until it's through
            const data = queue.shift();
            if (to.destroyed) return;
            if (data) to.write(data);
            else to.end();
        };
        from.on('data', data => {
            counts.tcp += data.length;
            const lost = random() < loss;
            if (lost) counts.stalls++;
            due = Math.max(due, performance.now() + wait() + (lost ? 2 * delay : 0));
            queue.push(data);
            setTimeout(next, due - performance.now());
        });
        from.on('end', () => {
            queue.push(null);
            setTimeout(next, Math.max(0, due - performance.now()));
        });
        from.on('close', () => {
            if (from.readableEnded) return;
            if (isOut) waiting.push(() => to.destroy()); // The other side doesn't hear of it till then
            else to.destroy();
        });
    }

    async function tcpTo(port) {
        if (tcp.has(port)) return tcp.get(port).address().port;
        const server = createTcp({ allowHalfOpen: true }, near => {
            if (isOut) return near.destroy();
            const far = createConnection({ port, host, allowHalfOpen: true });
            for (const s of [near, far]) {
                sockets.add(s);
                s.setNoDelay(true);
                s.on('error', () => {}).on('close', () => sockets.delete(s));
            }
            pipe(near, far);
            pipe(far, near);
        });
        tcp.set(port, server);
        await listen(server);
        return server.address().port;
    }

    // Each of the player's sockets has its own towards the relay, which tells players apart by their port
    async function udpTo(port) {
        if (udp.has(port)) return udp.get(port).address().port;
        const near = createSocket('udp4'), far = new Map();
        const carry = send => {
            counts.udp++;
            if (isOut || random() < loss) return counts.lost++;
            setTimeout(() => { if (!isOut && !near.gone) send(); }, wait());
        };
        near.on('error', () => {}).on('message', (m, from) => {
            let out = far.get(from.port);
            if (!out) {
                far.set(from.port, out = createSocket('udp4'));
                out.on('error', () => {}).on('message', back => carry(() => near.send(back, from.port, host)));
                out.bind(0, host);
            }
            carry(() => out.send(m, port, host));
        });
        near.end = () => {
            near.gone = true;
            for (const s of [near, ...far.values()]) s.close();
        };
        udp.set(port, near);
        await new Promise(done => near.bind(0, host, done));
        return near.address().port;
    }

    // The balancer's answers, with this network's ports in place of the relay's
    async function through(value) {
        if (Array.isArray(value)) return Promise.all(value.map(through));
        if (!value || typeof value !== 'object') return typeof value === 'string' ? value.replaceAll(relay, url) : value;
        const said = {};
        for (const [name, v] of Object.entries(value)) {
            said[name] = !v ? v : name === 'webSocketsPort' || name === 'port' ? await tcpTo(v) : name === 'udpPortV2' ? await udpTo(v) : await through(v);
        }
        return said;
    }
    const balancer = createServer((request, response) => {
        const parts = [];
        request.on('error', () => {}).on('data', part => parts.push(part)).on('end', () => setTimeout(async () => {
            if (isOut) return request.socket.destroy();
            try {
                const { host: _, connection, 'content-length': __, ...headers } = request.headers;
                const answer = await fetch(relay + request.url, { method: request.method, headers, body: parts.length ? Buffer.concat(parts) : undefined, redirect: 'manual' });
                const text = await answer.text(), body = text && JSON.stringify(await through(JSON.parse(text)));
                setTimeout(() => {
                    if (isOut) return request.socket.destroy();
                    response.writeHead(answer.status, { 'Content-Type': 'application/json', 'Access-Control-Allow-Origin': '*', 'Access-Control-Allow-Headers': '*', 'Access-Control-Allow-Methods': '*' });
                    response.end(body);
                }, wait());
            } catch { request.socket.destroy(); }
        }, wait()));
    });
    await listen(balancer);
    const url = `http://${host}:${balancer.address().port}`;

    return { url, counts,
        out() { isOut = true; },
        back() {
            isOut = false;
            for (const go of waiting.splice(0)) go();
        },
        close() {
            isOut = true;
            for (const s of sockets) s.destroy();
            for (const s of [balancer, ...tcp.values()]) s.close();
            balancer.closeAllConnections();
            for (const s of udp.values()) s.end();
        } };
}
