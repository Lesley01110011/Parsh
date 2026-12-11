(() => {
    const size = document.querySelector('#detail-size');
    const quantity = document.querySelector('#detail-quantity');
    function update() {
        const available = size.selectedOptions[0]?.dataset.available;
        if (available) quantity.max = available;
        else quantity.removeAttribute('max');
    }
    size.addEventListener('change', update);
    update();
})();
