(() => {
    const container = document.getElementById('itemsContainer');
    const template = document.getElementById('itemTemplate');
    const addButton = document.getElementById('addLine');
    if (!container || !template || !addButton) return;

    const rates = window.priceAnalyzeCurrencyRates || {};
    const getIndex = () => container.querySelectorAll('[data-item-row]').length;

    function updateRowTitles() {
        [...container.querySelectorAll('[data-item-row]')].forEach((row, index) => {
            row.querySelector('.item-index').textContent = String(index + 1);
            const heading = row.querySelector('.item-entry-header strong');
            if (heading) heading.textContent = `قلم مصرفی ${index + 1}`;
        });
    }

    function addRow() {
        const index = getIndex();
        const fragment = template.content.cloneNode(true);
        const row = fragment.querySelector('[data-item-row]');
        row.querySelectorAll('[data-field]').forEach(field => {
            const key = field.dataset.field;
            field.name = `Items[${index}].${key}`;
            if (field.tagName === 'INPUT' && field.type !== 'checkbox') field.id = `Items_${index}__${key}`;
        });
        container.appendChild(fragment);
        updateRowTitles();
    }

    addButton.addEventListener('click', addRow);
    container.addEventListener('click', event => {
        const remove = event.target.closest('.remove-line');
        if (!remove) return;
        const rows = container.querySelectorAll('[data-item-row]');
        if (rows.length === 1) {
            rows[0].querySelectorAll('input').forEach(input => {
                if (input.dataset.field === 'ConsumptionCoefficient') input.value = '1';
                else if (input.type === 'number') input.value = input.dataset.field === 'NetQuantity' || input.dataset.field === 'GrossQuantity' ? '0.0001' : '0';
                else input.value = '';
            });
            rows[0].querySelectorAll('select').forEach(select => select.selectedIndex = 0);
        } else {
            remove.closest('[data-item-row]').remove();
            renumberNames();
        }
        updateRowTitles();
    });

    function renumberNames() {
        [...container.querySelectorAll('[data-item-row]')].forEach((row, index) => {
            row.querySelectorAll('[name]').forEach(field => {
                const key = field.name.substring(field.name.lastIndexOf('].') + 2);
                field.name = `Items[${index}].${key}`;
                if (field.tagName === 'INPUT') field.id = `Items_${index}__${key}`;
            });
        });
    }

    container.addEventListener('change', event => {
        const select = event.target.closest('.currency-select');
        if (!select) return;
        const row = select.closest('[data-item-row]');
        const exchange = row?.querySelector('.exchange-rate');
        const rate = rates[select.value];
        if (exchange && rate !== undefined) exchange.value = rate;
    });

    updateRowTitles();
})();
