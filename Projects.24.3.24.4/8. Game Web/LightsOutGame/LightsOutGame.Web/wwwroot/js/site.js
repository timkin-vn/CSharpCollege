// Таймер партии.
(function () {
    const timer = document.getElementById('timer');
    if (timer) {
        const started = Number(timer.dataset.started);
        const running = timer.dataset.running === 'true';
        const format = s => String(Math.floor(s / 60)).padStart(2, '0') + ':' + String(s % 60).padStart(2, '0');
        const tick = () => {
            const seconds = running ? Math.max(0, Math.floor((Date.now() - started) / 1000)) : Number(timer.dataset.elapsed);
            timer.textContent = format(seconds);
        };
        tick();
        if (running) setInterval(tick, 1000);
    }

})();
