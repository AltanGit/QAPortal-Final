document.addEventListener('keydown', e => {
    if (e.key === '/' && !e.ctrlKey && !e.metaKey && !e.altKey && !e.target.matches('input,textarea,select')) {
        e.preventDefault();
        document.querySelector('.searchbox input')?.focus();
    }
});
document.querySelectorAll('[data-confirm]').forEach(form => form.addEventListener('submit', e => {
    if (!confirm('Bu içeriği kalıcı olarak silmek istiyor musun?')) e.preventDefault();
}));
document.querySelectorAll('.vote').forEach(form => form.addEventListener('submit', async e => {
    e.preventDefault();
    const current = e.submitter;
    if (!current || form.dataset.busy) return;
    form.dataset.busy = '1';
    const body = new FormData(form);
    body.set('value', current.value);
    try {
        const response = await fetch(form.action, { method: 'POST', body, headers: { Accept: 'application/json' } });
        if (!response.ok) throw Error();
        const data = await response.json();
        form.querySelector('output').textContent = data.score + ' oy';
        const undo = current.getAttribute('aria-pressed') === 'true';
        form.querySelectorAll('button').forEach(b => b.setAttribute('aria-pressed', String(b === current && !undo)));
    } catch {
        alert('Oy kaydedilemedi. Sayfayı yenileyip oturumunu kontrol et.');
    } finally { delete form.dataset.busy; }
}));
