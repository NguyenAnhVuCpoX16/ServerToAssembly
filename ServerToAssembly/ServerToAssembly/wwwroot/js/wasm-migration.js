window.wasmMigration = {
    setWasmPreference: function () {
        localStorage.setItem('renderMode', 'wasm');
        document.cookie = 'PreferWebAssembly=true; path=/; max-age=31536000; SameSite=Lax';
    },

    clearWasmPreference: function () {
        localStorage.removeItem('renderMode');
        document.cookie = 'PreferWebAssembly=; path=/; max-age=0; SameSite=Lax';
    },

    prefetchAssets: async function (dotNetRef) {
        const response = await fetch('/api/wasm-assets');
        if (!response.ok) {
            throw new Error('Failed to load WASM asset manifest: ' + response.status);
        }

        const urls = await response.json();
        if (!urls.length) {
            return false;
        }

        let done = 0;
        const concurrency = 6;
        let index = 0;

        async function worker() {
            while (index < urls.length) {
                const current = index++;
                const url = urls[current];
                await fetch(url, { cache: 'force-cache' });
                done++;
                if (dotNetRef) {
                    const percent = Math.round((100 * done) / urls.length);
                    await dotNetRef.invokeMethodAsync('ReportProgress', percent);
                }
            }
        }

        const workers = Array.from({ length: Math.min(concurrency, urls.length) }, () => worker());
        await Promise.all(workers);
        return true;
    }
};
