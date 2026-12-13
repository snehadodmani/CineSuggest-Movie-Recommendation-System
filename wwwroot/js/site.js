(function () {
  'use strict';
  const $ = (s, r = document) => r.querySelector(s);
  const $$ = (s, r = document) => Array.from(r.querySelectorAll(s));
  const token = () => ($('meta[name="csrf"]') || {}).content;
  const CS = (window.CS = window.CS || {});

  /* ---------- Toasts ---------- */
  CS.toast = function (message, kind) {
    const el = document.createElement('div');
    el.className = 'toast cs-toast align-items-center ' + (kind === 'error' ? 'error' : '');
    el.setAttribute('role', 'status');
    el.innerHTML = '<div class="d-flex"><div class="toast-body"></div>' +
      '<button type="button" class="btn-close me-2 m-auto" data-bs-dismiss="toast" aria-label="Close"></button></div>';
    el.querySelector('.toast-body').textContent = message;
    $('#toasts').appendChild(el);
    const t = new bootstrap.Toast(el, { delay: 3500 });
    el.addEventListener('hidden.bs.toast', () => el.remove());
    t.show();
  };

  /* ---------- Fetch helper (AJAX) ---------- */
  async function api(url, method, body) {
    const res = await fetch(url, {
      method: method || 'GET',
      credentials: 'same-origin',
      headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': token() },
      body: body ? JSON.stringify(body) : undefined
    });
    if (res.status === 401) {
      location.href = '/Account/Login?returnUrl=' + encodeURIComponent(location.pathname + location.search);
      throw new Error('auth');
    }
    if (!res.ok) throw new Error('Request failed');
    return res.json();
  }

  /* ---------- Theme (cookie) ---------- */
  const themeBtn = $('#themeToggle');
  if (themeBtn) themeBtn.addEventListener('click', () => {
    const next = document.documentElement.dataset.bsTheme === 'dark' ? 'light' : 'dark';
    document.documentElement.dataset.bsTheme = next;
    document.cookie = 'theme=' + next + '; path=/; max-age=31536000; SameSite=Lax';
  });

  /* ---------- Flash messages from TempData ---------- */
  const flash = $('#flash');
  if (flash) {
    if (flash.dataset.success) CS.toast(flash.dataset.success);
    if (flash.dataset.error) CS.toast(flash.dataset.error, 'error');
  }

  /* ---------- Watchlist toggle (cards and detail page) ---------- */
  document.addEventListener('click', async function (e) {
    const btn = e.target.closest('[data-watch]');
    if (!btn) return;
    e.preventDefault();
    if (!window.CS.auth) {
      location.href = '/Account/Login?returnUrl=' + encodeURIComponent(location.pathname + location.search);
      return;
    }
    try {
      const r = await api('/api/watchlist/' + btn.dataset.watch, 'POST');
      const icon = btn.querySelector('i');
      const label = btn.querySelector('[data-watch-label]');
      btn.classList.toggle('on', r.inList);
      btn.classList.add('pop'); setTimeout(() => btn.classList.remove('pop'), 300);
      if (icon) icon.className = 'bi ' + (r.inList ? 'bi-bookmark-heart-fill' : 'bi-bookmark-heart') + (label ? ' me-1' : '');
      if (label) {
        label.textContent = r.inList ? 'On your watchlist' : 'Add to watchlist';
        btn.classList.toggle('btn-accent', r.inList);
        btn.classList.toggle('btn-quiet', !r.inList);
      }
      CS.toast(r.inList ? 'Saved to your watchlist.' : 'Removed from your watchlist.');
      if (btn.dataset.remove && !r.inList) {
        const card = btn.closest('.mcard');
        if (card) card.remove();
        if (!$('#watchGrid .mcard')) location.reload();
      }
    } catch (err) { if (err.message !== 'auth') CS.toast('That didn\'t work. Try again.', 'error'); }
  });

  /* ---------- Browse: live search and filters ---------- */
  CS.initBrowse = function () {
    const form = $('#filterForm'), host = $('#gridHost'), count = $('#resultCount');
    if (!form || !host) return;
    let timer, seq = 0;
    const run = async () => {
      const qs = new URLSearchParams(new FormData(form));
      for (const [k, v] of Array.from(qs.entries())) if (!v) qs.delete(k);
      const mine = ++seq;
      host.classList.add('loading');
      try {
        const res = await fetch(host.dataset.url + '?' + qs.toString(), { credentials: 'same-origin' });
        const html = await res.text();
        if (mine !== seq) return;
        host.innerHTML = html;
        const inner = $('#gridInner', host);
        count.textContent = inner ? inner.dataset.count : '0';
        history.replaceState(null, '', location.pathname + (qs.toString() ? '?' + qs : ''));
      } catch (e) { CS.toast('Could not update the list.', 'error'); }
      host.classList.remove('loading');
    };
    form.addEventListener('submit', e => { e.preventDefault(); run(); });
    form.addEventListener('input', e => {
      clearTimeout(timer);
      timer = setTimeout(run, e.target.type === 'search' ? 250 : 0);
    });
  };

  /* ---------- Details: star rating ---------- */
  CS.initDetails = function () {
    const tb = $('.trailer-box');
    if (tb) {
      const play = () => {
        const f = document.createElement('iframe');
        f.src = 'https://www.youtube-nocookie.com/embed/' + tb.dataset.id + '?autoplay=1&rel=0';
        f.allow = 'autoplay; encrypted-media; picture-in-picture; fullscreen';
        f.allowFullscreen = true;
        f.referrerPolicy = 'strict-origin-when-cross-origin';
        f.title = 'Trailer';
        tb.innerHTML = '';
        tb.appendChild(f);
        tb.classList.add('playing');
        tb.removeAttribute('role'); tb.removeAttribute('tabindex');
      };
      tb.addEventListener('click', play, { once: true });
      tb.addEventListener('keydown', e => { if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); play(); } });
    }
    const stars = $('.stars');
    if (!stars) return;
    const paint = n => $$('button', stars).forEach(b => b.classList.toggle('on', +b.dataset.v <= n));
    let current = +stars.dataset.value || 0;
    paint(current);
    $$('button', stars).forEach(b => {
      b.addEventListener('mouseenter', () => paint(+b.dataset.v));
      b.addEventListener('focus', () => paint(+b.dataset.v));
      b.addEventListener('click', async () => {
        if (!window.CS.auth) { location.href = '/Account/Login?returnUrl=' + encodeURIComponent(location.pathname); return; }
        try {
          const r = await api('/api/movies/' + stars.dataset.movie + '/rate', 'POST', { rating: +b.dataset.v });
          current = r.rating; paint(current);
          $('#avgRating').textContent = Number(r.average).toFixed(1);
          $('#ratingCount').textContent = r.count;
          $('#rateLabel').textContent = 'Your rating';
          CS.toast('Thanks, you rated this ' + r.rating + ' out of 5.');
        } catch (err) { if (err.message !== 'auth') CS.toast('Your rating wasn\'t saved. Try again.', 'error'); }
      });
    });
    stars.addEventListener('mouseleave', () => paint(current));
    stars.addEventListener('focusout', () => paint(current));
  };

  /* ---------- Admin: genre picker chips ---------- */
  CS.initGenrePicker = function () {
    const input = $('#genreInput');
    if (!input) return;
    const read = () => input.value.split(',').map(s => s.trim()).filter(Boolean);
    const sync = () => {
      const have = read().map(s => s.toLowerCase());
      $$('#genrePicks .pick').forEach(b => b.classList.toggle('on', have.includes(b.dataset.genre.toLowerCase())));
    };
    $$('#genrePicks .pick').forEach(b => b.addEventListener('click', () => {
      let list = read();
      const i = list.findIndex(s => s.toLowerCase() === b.dataset.genre.toLowerCase());
      if (i >= 0) list.splice(i, 1); else list.push(b.dataset.genre);
      input.value = list.join(', ');
      sync();
    }));
    input.addEventListener('input', sync);
    sync();
  };
})();
