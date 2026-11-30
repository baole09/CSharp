/* Lab 6: toàn bộ dữ liệu trang API lấy từ GET/POST/PUT/DELETE /api/products. */
window.apiProducts = (() => {
  const fmt = new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' });
  const $ = id => document.getElementById(id);
  const productId = () => Number($('api-detail-page').dataset.productId);
  const message = value => { const el = $('api-message'); if (el) el.textContent = value; };
  const image = url => url && url.startsWith('/images/') ? url : '/images/placeholder.svg';
  async function request(path, options) {
    const response = await fetch(path, { credentials: 'same-origin', ...options });
    if (!response.ok) {
      const body = await response.json().catch(() => null);
      const errors = body?.errors && Object.values(body.errors).flat().join(' ');
      throw new Error(errors || body?.message || (response.status === 403 ? 'Bạn cần quyền Admin.' : `Yêu cầu thất bại (${response.status}).`));
    }
    return response.status === 204 ? null : response.json();
  }
  function el(tag, cls, value) {
    const node = document.createElement(tag);
    if (cls) node.className = cls;
    if (value != null) node.textContent = value;
    return node;
  }
  async function showList() {
    try {
      const products = await request('/api/products');
      const list = $('api-list'); list.replaceChildren();
      if (!products.length) { message('Chưa có sản phẩm.'); return; }
      products.forEach(p => {
        const card = el('article', 'card');
        const pictureLink = el('a'); pictureLink.href = `/ApiProducts/Display/${p.id}`;
        const picture = el('img'); picture.src = image(p.imageUrl); picture.alt = p.name;
        pictureLink.append(picture);
        const body = el('div', 'card-body');
        const category = el('span', 'tag', p.categoryName || 'Sản phẩm');
        const heading = el('h3'); const detail = el('a', '', p.name); detail.href = pictureLink.href; heading.append(detail);
        const summary = el('p', '', p.description || 'Khám phá thông tin sản phẩm.');
        const bottom = el('div', 'card-bottom');
        const price = el('span', 'price', fmt.format(p.price));
        const more = el('a', 'text-link', 'Chi tiết →'); more.href = detail.href;
        bottom.append(price, more); body.append(category, heading, summary, bottom); card.append(pictureLink, body);
        list.append(card);
      });
      message(`${products.length} sản phẩm được tải từ API.`);
    } catch (error) { message(error.message); }
  }
  async function showDetail() {
    const id = productId();
    try {
      const p = await request(`/api/products/${id}`);
      $('detail-image').src = image(p.imageUrl); $('detail-image').alt = p.name;
      $('detail-name').textContent = p.name;
      $('detail-category').textContent = p.categoryName || 'Sản phẩm';
      $('detail-description').textContent = p.description || '';
      $('detail-price').textContent = fmt.format(p.price);
      const gallery = $('detail-gallery');
      for (const src of p.imageUrls || []) { const img = el('img');img.src = image(src);img.alt = `Ảnh của ${p.name}`;gallery.append(img); }
      $('mvc-product-link').href = `/Product/Display/${id}`;
      if ($('edit-link')) $('edit-link').href = `/ApiProducts/Edit/${id}`;
      if ($('delete-link')) $('delete-link').href = `/ApiProducts/Delete/${id}`;
      $('api-detail').hidden = false; message('');
    } catch (error) { message(error.message); }
  }
  function token() { return document.querySelector('input[name="__RequestVerificationToken"]').value; }
  function formData(id = 0) {
    return { id, name: $('name').value.trim(), price: Number($('price').value),
      description: $('description').value.trim(), categoryId: Number($('categoryId').value) };
  }
  async function bindForm(mode) {
    const id = mode === 'edit' ? productId() : 0;
    if (mode === 'edit') {
      try {
        const p = await request(`/api/products/${id}`);
        $('name').value = p.name; $('price').value = p.price;
        $('description').value = p.description || ''; $('categoryId').value = p.categoryId;
      } catch (error) { message(error.message); $('api-form').querySelector('button[type="submit"]').disabled = true; }
    }
    $('api-form').addEventListener('submit', async event => {
      event.preventDefault();
      if (!$('api-form').reportValidity()) return;
      const submit = $('api-form').querySelector('button[type="submit"]'); submit.disabled = true;
      try {
        const p = await request(mode === 'edit' ? `/api/products/${id}` : '/api/products', {
          method: mode === 'edit' ? 'PUT' : 'POST',
          headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': token() },
          body: JSON.stringify(formData(id))
        });
        window.location.assign(`/ApiProducts/Display/${p?.id || id}`);
      } catch (error) { message(error.message); submit.disabled = false; }
    });
  }
  async function bindDelete() {
    const id = productId();
    try { const p = await request(`/api/products/${id}`); $('detail-name').textContent = `Xóa ${p.name}?`; }
    catch (error) { message(error.message); $('api-delete-form').querySelector('button').disabled = true; }
    $('api-delete-form').addEventListener('submit', async event => {
      event.preventDefault();
      const button = $('api-delete-form').querySelector('button');button.disabled = true;
      try {
        await request(`/api/products/${id}`, { method: 'DELETE', headers: { RequestVerificationToken: token() } });
        window.location.assign('/ApiProducts/Index');
      } catch (error) { message(error.message);button.disabled = false; }
    });
  }
  return { showList, showDetail, bindForm, bindDelete };
})();
