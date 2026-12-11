(() => {
    const form = document.querySelector('#catalog-filters');
    if (!form) return;
    const category = form.elements.namedItem('category');
    const subcategory = form.elements.namedItem('subcategory');
    const search = form.elements.namedItem('search');
    const results = document.querySelector('#catalog-results');
    const status = document.querySelector('#catalog-status');
    let timer, pending, sequence = 0;

    function updateSubcategories() {
        for (const option of subcategory.options) {
            option.hidden = option.disabled = !!option.value && !!category.value && option.dataset.category !== category.value;
        }
        if (subcategory.selectedOptions[0]?.disabled) subcategory.value = '';
    }

    // Отменяем устаревшие запросы: медленный ответ не заменит более свежий результат.
    function schedule(delay = 0) {
        clearTimeout(timer);
        pending?.abort();
        const ticket = ++sequence;
        status.textContent = 'Обновление каталога…';
        timer = setTimeout(() => refresh(ticket), delay);
    }
    async function refresh(ticket) {
        const params = new URLSearchParams(new FormData(form));
        for (const [key, value] of [...params]) if (!value) params.delete(key);
        const query = params.toString();
        const url = new URL(form.dataset.resultsUrl, location.origin);
        url.search = query;
        const controller = new AbortController();
        pending = controller;
        results.setAttribute('aria-busy', 'true');
        try {
            const response = await fetch(url, { signal: controller.signal, cache: 'no-store' });
            if (ticket !== sequence) return;
            if (response.redirected) {
                const login = new URL(response.url);
                login.searchParams.delete('ReturnUrl');
                login.searchParams.set('returnUrl', location.pathname + location.search + location.hash);
                location.assign(login); return;
            }
            if (!response.ok) throw new Error('HTTP ' + response.status);
            const html = await response.text();
            if (ticket !== sequence) return;
            results.innerHTML = html;
            // Сохраняем состояние в URL, в том числе при перезагрузке страницы.
            history.replaceState(null, '', location.pathname + (query ? '?' + query : '') + location.hash);
            status.textContent = '';
        } catch (error) {
            if (error.name !== 'AbortError' && ticket === sequence)
                status.textContent = 'Не удалось обновить каталог. Измените параметр или обновите страницу.';
        } finally {
            if (ticket === sequence) results.removeAttribute('aria-busy');
        }
    }
    updateSubcategories();
    form.addEventListener('change', event => {
        if (event.target === category) {
            if (!category.value) subcategory.value = '';
            updateSubcategories();
        }
        if (event.target !== search) schedule();
    });
    search.addEventListener('input', () => schedule(250));
    window.addEventListener('pageshow', event => { if (event.persisted) schedule(); });
    form.addEventListener('submit', event => { event.preventDefault(); schedule(); });
    document.querySelector('#reset-filters').addEventListener('click', event => {
        event.preventDefault(); search.value = ''; category.value = ''; subcategory.value = '';
        form.elements.namedItem('sort').value = ''; updateSubcategories(); schedule();
    });
})();
