(function () {
  'use strict';

  var form = document.getElementById('enquiry-form');
  if (!form) {
    return;
  }

  var status = document.getElementById('form-status');
  var EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/;

  var rules = {
    name: function (value) {
      if (value.trim() === '') { return 'Enter your full name.'; }
      if (value.trim().length < 2) { return 'Your name must be at least 2 characters.'; }
      return '';
    },
    email: function (value) {
      if (value.trim() === '') { return 'Enter your email address.'; }
      if (!EMAIL_PATTERN.test(value.trim())) { return 'Enter a valid email address, for example name@example.com.'; }
      return '';
    },
    topic: function (value) {
      return value === '' ? 'Choose what your enquiry is about.' : '';
    },
    message: function (value) {
      if (value.trim() === '') { return 'Enter your message.'; }
      if (value.trim().length < 10) { return 'Your message must be at least 10 characters.'; }
      return '';
    },
    consent: function (value, field) {
      return field.checked ? '' : 'Tick the box so we can reply to your enquiry.';
    }
  };

  function validateField(field) {
    var rule = rules[field.id];
    if (!rule) { return true; }

    var message = rule(field.value, field);
    var error = document.getElementById(field.id + '-error');

    if (error) { error.textContent = message; }
    if (message) {
      field.setAttribute('aria-invalid', 'true');
    } else {
      field.removeAttribute('aria-invalid');
    }
    return message === '';
  }

  var fields = Array.prototype.slice.call(form.elements).filter(function (el) {
    return rules[el.id];
  });

  fields.forEach(function (field) {
    field.addEventListener('blur', function () { validateField(field); });
    field.addEventListener('input', function () {
      if (field.getAttribute('aria-invalid') === 'true') { validateField(field); }
    });
    field.addEventListener('change', function () { validateField(field); });
  });

  form.addEventListener('submit', function (event) {
    status.className = 'form-status';

    var firstInvalid = null;
    var invalidCount = 0;
    fields.forEach(function (field) {
      if (!validateField(field)) {
        invalidCount += 1;
        if (!firstInvalid) { firstInvalid = field; }
      }
    });

    if (firstInvalid) {
      event.preventDefault();
      status.textContent = 'Please fix ' + invalidCount + (invalidCount === 1 ? ' error' : ' errors') + ' before sending your enquiry.';
      status.classList.add('form-status--error');
      firstInvalid.focus();
      return;
    }

  });
})();
