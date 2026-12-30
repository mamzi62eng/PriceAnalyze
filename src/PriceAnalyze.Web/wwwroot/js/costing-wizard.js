(() => {
    const container = document.getElementById('itemsContainer');
    const template = document.getElementById('itemTemplate');
    const addButton = document.getElementById('addLine');
    const addBottomButton = document.getElementById('addLineBottom');
    const itemCount = document.getElementById('itemCount');
    if (!container || !template || !addButton) return;

    const rates = window.priceAnalyzeCurrencyRates || {};
    const rialCurrencyIds = new Set((window.priceAnalyzeRialCurrencyIds || []).map(String));
    const rows = () => [...container.querySelectorAll('[data-item-row]')];

    function updateRowTitles() {
        rows().forEach((row, index) => {
            const number = row.querySelector('.table-row-number');
            if (number) number.textContent = String(index + 1);
            const remove = row.querySelector('.remove-line');
            if (remove) remove.setAttribute('aria-label', `حذف ردیف ${index + 1}`);
        });
        if (itemCount) itemCount.textContent = String(rows().length);
    }

    function applyCurrency(select, useDefaultRate) {
        const row = select.closest('[data-item-row]');
        const exchange = row?.querySelector('.exchange-rate');
        const hint = row?.querySelector('[data-rate-hint]');
        if (!exchange) return;

        if (rialCurrencyIds.has(String(select.value))) {
            exchange.value = '1';
            exchange.readOnly = true;
            exchange.setAttribute('aria-readonly', 'true');
            exchange.classList.add('fixed-rate');
            if (hint) hint.textContent = 'ارز ریالی؛ ضریب ثابت ۱';
            return;
        }

        exchange.readOnly = false;
        exchange.removeAttribute('aria-readonly');
        exchange.classList.remove('fixed-rate');
        if (hint) hint.textContent = 'نرخ هر واحد ارز به ریال';
        if (useDefaultRate && select.value && Object.prototype.hasOwnProperty.call(rates, select.value)) {
            const rate = Number(rates[select.value]);
            exchange.value = Number.isFinite(rate) && rate > 0 ? String(rate) : '';
        }
    }

    function renumberNames() {
        rows().forEach((row, index) => {
            row.querySelectorAll('[data-field]').forEach(field => {
                const key = field.dataset.field;
                field.name = `Items[${index}].${key}`;
                field.id = `Items_${index}__${key}`;
            });
            row.querySelectorAll('[data-valmsg-for]').forEach(message => {
                const fieldName = message.getAttribute('data-valmsg-for') || '';
                const key = fieldName.substring(fieldName.lastIndexOf('].') + 2);
                message.setAttribute('data-valmsg-for', `Items[${index}].${key}`);
            });
        });
        updateRowTitles();
    }

    function addRow() {
        const index = rows().length;
        const fragment = template.content.cloneNode(true);
        const row = fragment.querySelector('[data-item-row]');
        row.querySelectorAll('[data-field]').forEach(field => {
            const key = field.dataset.field;
            field.name = `Items[${index}].${key}`;
            field.id = `Items_${index}__${key}`;
        });
        row.querySelectorAll('[data-valmsg-for]').forEach(message => {
            const fieldName = message.getAttribute('data-valmsg-for') || '';
            const key = fieldName.substring(fieldName.lastIndexOf('].') + 2);
            message.setAttribute('data-valmsg-for', `Items[${index}].${key}`);
        });
        container.appendChild(fragment);
        updateRowTitles();
        row.querySelector('[data-field="Name"]')?.focus();
    }

    function resetSingleRow(row) {
        row.querySelectorAll('[data-field]').forEach(field => {
            const key = field.dataset.field;
            if (field.tagName === 'SELECT') field.selectedIndex = 0;
            else if (key === 'NetQuantity' || key === 'GrossQuantity' || key === 'ConsumptionCoefficient') field.value = '1';
            else if (key === 'RecyclableWasteQuantity' || key === 'UnitPrice') field.value = '0';
            else field.value = '';
        });
        const currency = row.querySelector('.currency-select');
        if (currency) applyCurrency(currency, false);
        row.querySelectorAll('.field-error').forEach(x => x.textContent = '');
    }

    function removeRow(button) {
        const row = button.closest('[data-item-row]');
        if (!row) return;
        if (rows().length === 1) resetSingleRow(row);
        else {
            row.remove();
            renumberNames();
        }
        updateRowTitles();
    }

    addButton.addEventListener('click', addRow);
    addBottomButton?.addEventListener('click', addRow);
    container.addEventListener('click', event => {
        const remove = event.target.closest('.remove-line');
        if (remove) removeRow(remove);
    });
    container.addEventListener('change', event => {
        const select = event.target.closest('.currency-select');
        if (select) applyCurrency(select, true);
    });

    // Keep entered foreign-currency rates on load, but always force Rial to 1.
    container.querySelectorAll('.currency-select').forEach(select => applyCurrency(select, false));
    updateRowTitles();
})();
