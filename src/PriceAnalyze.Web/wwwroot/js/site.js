(() => {
    const search = document.getElementById('tableSearch');
    if (!search) return;
    search.addEventListener('input', () => {
        const term = search.value.trim().toLocaleLowerCase();
        document.querySelectorAll('.searchable-table tbody tr').forEach(row => {
            row.hidden = !row.innerText.toLocaleLowerCase().includes(term);
        });
    });
})();
