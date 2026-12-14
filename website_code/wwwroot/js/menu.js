(function () {
  'use strict';

  var header = document.querySelector('.site-header');
  var toggle = document.getElementById('menu-toggle');
  var list = document.getElementById('nav-list');

  if (!header || !toggle || !list) {
    return;
  }

  var label = toggle.querySelector('.menu-toggle__label');
  var desktopQuery = window.matchMedia('(min-width: 1024px)');

  function isOpen() {
    return toggle.getAttribute('aria-expanded') === 'true';
  }

  function setOpen(open) {
    toggle.setAttribute('aria-expanded', String(open));
    list.classList.toggle('is-open', open);
    if (label) {
      label.textContent = open ? 'Close' : 'Menu';
    }
    if (open) {
      header.classList.remove('is-hidden');
    }
  }

  toggle.addEventListener('click', function () {
    setOpen(!isOpen());
  });

  document.addEventListener('keydown', function (event) {
    if (event.key === 'Escape' && isOpen()) {
      setOpen(false);
      toggle.focus();
    }
  });

  list.addEventListener('click', function (event) {
    if (event.target.closest('a') && !desktopQuery.matches) {
      setOpen(false);
    }
  });

  desktopQuery.addEventListener('change', function (event) {
    if (event.matches) {
      setOpen(false);
    }
  });

    var lastY = window.scrollY;
  var ticking = false;
  var THRESHOLD = 8;
  var MIN_OFFSET = 200;

  function update() {
    var y = window.scrollY;
    var delta = y - lastY;

    if (Math.abs(delta) > THRESHOLD) {
      var active = document.activeElement;
      var focusInside = header.contains(active) && active.matches(':focus-visible');
      if (delta > 0 && y > MIN_OFFSET && !isOpen() && !focusInside) {
        header.classList.add('is-hidden');
      } else if (delta < 0) {
        header.classList.remove('is-hidden');
      }
      lastY = y;
    }
    ticking = false;
  }

  window.addEventListener(
    'scroll',
    function () {
      if (!ticking) {
        window.requestAnimationFrame(update);
        ticking = true;
      }
    },
    { passive: true }
  );

  header.addEventListener('focusin', function () {
    header.classList.remove('is-hidden');
  });
})();
