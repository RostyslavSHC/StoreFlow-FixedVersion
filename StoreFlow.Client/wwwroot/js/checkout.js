(() => {
    'use strict';
    const products = JSON.parse(document.getElementById('checkout-products').textContent);
    let cart = JSON.parse(document.getElementById('checkout-initial-items').textContent).map(i => ({ ...i }));
    const form = document.getElementById('checkout-form');
    const money = n => new Intl.NumberFormat('en-CA', { style: 'currency', currency: 'CAD' }).format(n);
    const get = id => document.getElementById(id);
    let total = 0, quoteValid = false, version = 0, timer, submitting = false;

    function payment() {
        const cash = get('PaymentMethod').value === '0';
        get('cash-payment').hidden = !cash;
        get('card-payment').hidden = cash;
        get('CashReceived').disabled = !cash;
        get('TestCardCode').disabled = cash;
        const received = Number(get('CashReceived').value);
        get('change').textContent = !quoteValid ? 'Awaiting total' : received >= total ? money(received - total) : 'Not enough cash';
        get('complete-sale').disabled = !quoteValid || submitting;
    }

    function cell(row, text, className) {
        const td = document.createElement('td');
        td.textContent = text;
        if (className) td.className = className;
        row.append(td);
        return td;
    }

    function renderCart() {
        const body = get('cart-items');
        body.replaceChildren();
        cart.forEach((item, index) => {
            const product = products.find(p => p.productId === item.productId);
            const row = document.createElement('tr');
            const name = cell(row, product?.name ?? 'Unavailable product');
            const info = document.createElement('small');
            info.className = 'd-block text-muted';
            info.textContent = product ? `SKU ${product.sku} · Tax ${product.taxRate}% · Stock ${product.available}` : 'Remove this item';
            name.append(info);
            const hidden = document.createElement('input');
            hidden.type = 'hidden'; hidden.name = `Items[${index}].ProductId`; hidden.value = item.productId; name.append(hidden);
            cell(row, money(product?.price ?? 0));
            const qtyCell = cell(row, '');
            const qty = document.createElement('input');
            qty.type = 'number'; qty.min = '1'; qty.max = String(Math.min(10000, product?.available ?? 0)); qty.step = '1';
            qty.name = `Items[${index}].Quantity`; qty.value = item.quantity; qty.className = 'form-control'; qty.required = true;
            qty.setAttribute('aria-label', `Quantity for ${product?.name ?? 'product'}`);
            qty.addEventListener('input', () => { item.quantity = Number(qty.value); scheduleQuote(); });
            qtyCell.append(qty);
            cell(row, 'Calculating...', 'line-total');
            const removeCell = cell(row, '');
            const remove = document.createElement('button');
            remove.type = 'button'; remove.className = 'btn btn-sm btn-outline-danger'; remove.textContent = 'Remove';
            remove.addEventListener('click', () => { cart.splice(index, 1); renderCart(); });
            removeCell.append(remove); body.append(row);
        });
        get('empty-cart').hidden = cart.length > 0;
        scheduleQuote();
    }

    function add(product) {
        const existing = cart.find(i => i.productId === product.productId);
        if ((existing?.quantity ?? 0) + 1 > product.available) {
            get('search-message').textContent = `Not enough stock for ${product.name}.`; return;
        }
        if (existing) existing.quantity++;
        else cart.push({ productId: product.productId, quantity: 1 });
        get('search-message').textContent = `Added ${product.name}.`;
        get('product-search').value = ''; get('search-results').replaceChildren();
        renderCart(); get('product-search').focus();
    }

    function search(addExact) {
        const query = get('product-search').value.trim().toLowerCase();
        get('search-results').replaceChildren();
        if (!query) return;
        const exact = products.find(p => p.sku.toLowerCase() === query || p.barcode?.toLowerCase() === query || p.name.toLowerCase() === query);
        if (addExact && exact) { add(exact); return; }
        const matches = products.filter(p => p.name.toLowerCase().includes(query) || p.sku.toLowerCase().includes(query) || p.barcode?.toLowerCase().includes(query)).slice(0, 12);
        get('search-message').textContent = matches.length ? 'Choose a product below.' : 'No matching product.';
        matches.forEach(p => {
            const button = document.createElement('button');
            button.type = 'button'; button.className = 'list-group-item list-group-item-action'; button.disabled = p.available <= 0;
            button.textContent = `${p.name} — ${money(p.price)} · ${p.sku} · ${p.available} in stock`;
            button.addEventListener('click', () => add(p)); get('search-results').append(button);
        });
    }

    function scheduleQuote() {
        clearTimeout(timer); version++; quoteValid = false; total = 0; payment();
        get('item-count').textContent = `${cart.reduce((n, i) => n + (i.quantity || 0), 0)} items`;
        get('quote-status').textContent = cart.length ? 'Checking stock and calculating...' : 'Add products to calculate the total.';
        get('quote-error').textContent = '';
        ['subtotal', 'discount', 'tax', 'total'].forEach(id => get(id).textContent = cart.length ? '—' : money(0));
        if (cart.length) timer = setTimeout(() => quote(version), 250);
    }

    async function quote(currentVersion) {
        if (cart.some(i => !Number.isInteger(i.quantity) || i.quantity < 1)) { get('quote-error').textContent = 'Enter positive whole quantities.'; return; }
        try {
            const response = await fetch(form.dataset.quoteUrl, {
                method: 'POST', headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': form.querySelector('[name="__RequestVerificationToken"]').value },
                body: JSON.stringify({ items: cart, promotionCode: get('PromotionCode').value })
            });
            if (!response.headers.get('content-type')?.includes('application/json')) throw new Error('Could not calculate the sale. Check the API connection and try again.');
            const result = await response.json();
            if (currentVersion !== version) return;
            if (!response.ok) throw new Error(result.message ?? 'Check your cart.');
            get('subtotal').textContent = money(result.subtotal); get('discount').textContent = '-' + money(result.discountTotal);
            get('tax').textContent = money(result.taxTotal); get('total').textContent = money(result.total);
            document.querySelectorAll('#cart-items tr').forEach((row, index) => {
                const item = result.items.find(i => i.productId === cart[index].productId);
                row.querySelector('.line-total').textContent = money(item.lineTotal);
            });
            total = result.total; quoteValid = true;
            get('quote-status').textContent = 'Discounts applied before each product’s tax. Prices and stock checked again on payment.';
        } catch (error) {
            if (currentVersion !== version) return;
            get('quote-error').textContent = error.message; get('quote-status').textContent = 'Correct the cart or try Apply again.';
        }
        payment();
    }

    get('product-search').addEventListener('input', () => search(false));
    get('product-search').addEventListener('keydown', e => { if (e.key === 'Enter') { e.preventDefault(); search(true); } });
    get('find-product').addEventListener('click', () => search(true));
    get('apply-promo').addEventListener('click', scheduleQuote);
    get('PromotionCode').addEventListener('input', scheduleQuote);
    get('PromotionCode').addEventListener('keydown', e => { if (e.key === 'Enter') { e.preventDefault(); scheduleQuote(); } });
    get('PaymentMethod').addEventListener('change', payment);
    get('CashReceived').addEventListener('input', payment);
    get('clear-cart').addEventListener('click', () => { if (!cart.length || confirm('Clear all items from this sale?')) { cart = []; renderCart(); } });
    form.addEventListener('submit', e => {
        if (!quoteValid || submitting) { e.preventDefault(); return; }
        submitting = true; payment(); get('complete-sale').textContent = 'Completing sale...';
    });
    renderCart();
})();
