const form = document.querySelector('#order-form');
const lines = document.querySelector('#order-lines');
const prototype = lines.firstElementChild?.cloneNode(true);
const money = new Intl.NumberFormat('ru-RU', { style: 'currency', currency: 'RUB' });
const add = document.querySelector('#add-line');
const dialog = document.querySelector('#confirmation');

function update() {
    let cents = 0;
    const used = new Set();
    Array.from(lines.children).forEach((row, i) => {
        const stock = row.querySelector('.stock');
        const quantity = row.querySelector('.quantity');
        const option = stock.selectedOptions[0];
        stock.name = 'Lines[' + i + '].StockItemId';
        quantity.name = 'Lines[' + i + '].Quantity';
        stock.setCustomValidity(used.has(stock.value) && stock.value ? 'Эта позиция уже добавлена. Измените количество в первой строке.' : '');
        used.add(stock.value);
        if (option?.dataset.available) quantity.max = option.dataset.available;
        else quantity.removeAttribute('max');
        cents += Math.round(Number(option?.dataset.price || 0) * 100) * Number(quantity.value || 0);
    });
    document.querySelector('#total').textContent = money.format(cents / 100);
    document.querySelector('#submit-order').disabled = lines.children.length === 0;
}

add?.addEventListener('click', () => {
    if (!prototype) return;
    const row = prototype.cloneNode(true);
    row.querySelector('select').selectedIndex = 0;
    row.querySelector('input').value = 1;
    lines.append(row);
    update();
    row.querySelector('select').focus();
});
lines.addEventListener('click', event => {
    if (event.target.matches('.remove')) {
        event.target.closest('.order-line').remove();
        update();
    }
});
lines.addEventListener('input', update);
form.addEventListener('submit', event => {
    if (event.submitter?.id === 'save-draft') return;
    event.preventDefault();
    document.querySelector('#confirmation-text').textContent =
        'Подтвердить заказ на сумму ' + document.querySelector('#total').textContent + '? После подтверждения остатки обуви изменятся.';
    dialog.showModal();
});
document.querySelector('#cancel').addEventListener('click', () => dialog.close());
document.querySelector('#confirm').addEventListener('click', () => {
    dialog.close();
    document.querySelector('#submit-order').disabled = true;
    form.submit();
});
update();
