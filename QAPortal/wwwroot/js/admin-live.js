// SignalR JSON Hub protokolü, doğrudan WebSocket taşıması.
// Yerel ağda CDN veya ek JavaScript paketine ihtiyaç duymaz.
(() => {
    const state = document.getElementById('connection');
    const activity = document.getElementById('activity');
    const path = new URL('/hubs/admin', location.href);
    path.protocol = location.protocol === 'https:' ? 'wss:' : 'ws:';
    const separator = '\u001e';
    let retry = 1000, closed = false, socket, refreshId = 0;
    async function refresh(message) {
        const id = ++refreshId;
        const response = await fetch('/Admin/Stats', { cache: 'no-store', headers: { Accept: 'application/json' } });
        if ([401,403].includes(response.status) || response.redirected) {
            closed = true;
            socket.close();
            location.replace('/Account/Login');
            return;
        }
        if (!response.ok) throw Error();
        const counts = await response.json();
        if (id !== refreshId) return;
        document.querySelectorAll('[data-stat]').forEach(el => el.textContent = counts[el.dataset.stat]);
        if (!message) return;
        if (activity) {
            activity.textContent = new Date().toLocaleTimeString('tr-TR') + ' · ' + message;
            const result = await fetch('/Admin', { cache:'no-store' });
            if (!result.ok || id !== refreshId) return;
            const doc = new DOMParser().parseFromString(await result.text(), 'text/html');
            const rows = doc.querySelector('#recentQuestions');
            if (rows) document.querySelector('#recentQuestions')?.replaceWith(rows);
        } else if (message !== 'Yönetim paneli güncellendi.') window.showToast(message);
    }
    function status(label, up = false) {
        if (state) { state.textContent = label; state.classList.toggle('online', up); }
    }
    function connect() {
        const ws = socket = new WebSocket(path.href);
        let buffer = '', ready = false, last = Date.now();
        const send = obj => ws.send(JSON.stringify(obj) + separator);
        const ping = setInterval(() => {
            if (Date.now() - last > 45000) ws.close();
            else if (ready && ws.readyState === WebSocket.OPEN) send({ type:6 });
        }, 12000);
        ws.onopen = () => send({ protocol:'json', version:1 });
        ws.onmessage = e => {
            last = Date.now();
            const records = (buffer + e.data).split(separator);
            buffer = records.pop();
            for (const record of records) {
                const frame = JSON.parse(record);
                if (frame.error || frame.type === 7) { ws.close(); return; }
                if (!ready) {
                    ready = true; retry = 1000; status('Canlı',true);
                    refresh().catch(() => ws.close());
                } else if (frame.type === 1 && frame.target === 'PortalChanged') {
                    refresh(frame.arguments[0]).catch(() => ws.close());
                }
            }
        };
        ws.onclose = () => {
            clearInterval(ping);
            status('Yeniden bağlanıyor');
            if (!closed) setTimeout(connect,retry);
            retry = Math.min(30000,retry*2);
        };
    }
    if ('WebSocket' in window) connect();
    else status('Çevrimdışı');
    window.addEventListener('pagehide', () => { closed = true; socket?.close(); });
    window.addEventListener('pageshow', e => { if(e.persisted) {closed = false; connect();} });
})();
