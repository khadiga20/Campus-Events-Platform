
(() => {
  const reduce = window.matchMedia('(prefers-reduced-motion: reduce)').matches;

  // Header shadow on scroll
  const header = document.querySelector('[data-header]');
  const onScroll = () => header && header.classList.toggle('is-scrolled', window.scrollY > 8);
  onScroll();
  window.addEventListener('scroll', onScroll, { passive: true });

  // Mobile nav
  const toggle = document.querySelector('[data-nav-toggle]');
  const nav = document.querySelector('[data-nav]');

  if (toggle && nav) {
    const set = (open) => {
      toggle.setAttribute('aria-expanded', String(open));
      nav.classList.toggle('is-open', open);
      const icon = toggle.querySelector('i');
      if (icon) icon.className = open ? 'bi bi-x-lg' : 'bi bi-list';
    };

    toggle.addEventListener('click', () => {
      set(toggle.getAttribute('aria-expanded') !== 'true');
    });

    document.addEventListener('keydown', (e) => {
      if (e.key === 'Escape' && nav.classList.contains('is-open')) {
        set(false);
        toggle.focus();
      }
    });

    nav.querySelectorAll('a').forEach((a) => {
      a.addEventListener('click', () => set(false));
    });
  }

  // Reveal on scroll
  const items = document.querySelectorAll('.reveal');

  if (reduce || !('IntersectionObserver' in window)) {
    items.forEach((el) => el.classList.add('is-in'));
  } else {
    const io = new IntersectionObserver((entries) => {
      entries.forEach((en) => {
        if (en.isIntersecting) {
          en.target.classList.add('is-in');
          io.unobserve(en.target);
        }
      });
    }, { rootMargin: '0px 0px -8% 0px', threshold: 0.08 });

    items.forEach((el) => io.observe(el));
  }

  // Count up
  if (!reduce) {
    document.querySelectorAll('[data-count]').forEach((el) => {
      const target = parseInt(el.dataset.count, 10);
      if (!target || target < 3) return;

      const start = performance.now();
      const duration = 900;

      const tick = (time) => {
        const progress = Math.min(1, (time - start) / duration);
        el.textContent = Math.round(
          target * (1 - Math.pow(1 - progress, 3))
        ).toLocaleString();

        if (progress < 1) requestAnimationFrame(tick);
      };

      el.textContent = '0';
      requestAnimationFrame(tick);
    });
  }

  // Accessible tabs
  document.querySelectorAll('[role="tablist"]').forEach((list) => {
    const tabs = [...list.querySelectorAll('[role="tab"]')];

    const activate = (tab) => {
      tabs.forEach((t) => {
        const active = t === tab;
        t.setAttribute('aria-selected', String(active));
        t.tabIndex = active ? 0 : -1;

        const panel = document.getElementById(t.getAttribute('aria-controls'));
        if (panel) panel.hidden = !active;
      });

      tab.focus();
    };

    tabs.forEach((tab, index) => {
      tab.addEventListener('click', () => activate(tab));

      tab.addEventListener('keydown', (e) => {
        if (e.key === 'ArrowRight') {
          activate(tabs[(index + 1) % tabs.length]);
        }

        if (e.key === 'ArrowLeft') {
          activate(tabs[(index - 1 + tabs.length) % tabs.length]);
        }
      });
    });
  });

  // Custom Campusly confirmation modal
  let pendingConfirmation = null;

  function createConfirmModal() {
    const existing = document.querySelector('.confirm-modal');
    if (existing) return existing;

    const modal = document.createElement('div');
    modal.className = 'confirm-modal';
    modal.setAttribute('aria-hidden', 'true');

    modal.innerHTML = `
      <div class="confirm-dialog" role="dialog"
           aria-modal="true"
           aria-labelledby="confirmTitle"
           aria-describedby="confirmMessage">

        <div class="confirm-icon">
          <i class="bi bi-shield-check"></i>
        </div>

        <h2 id="confirmTitle">Are you sure?</h2>

        <p id="confirmMessage">Please confirm this action.</p>

        <div class="confirm-actions">
          <button type="button" class="confirm-cancel">Cancel</button>
          <button type="button" class="confirm-accept">Confirm</button>
        </div>
      </div>
    `;

    document.body.appendChild(modal);

    const cancelButton = modal.querySelector('.confirm-cancel');
    const acceptButton = modal.querySelector('.confirm-accept');

    function closeModal(confirmed) {
      if (!pendingConfirmation) return;

      const action = pendingConfirmation;
      pendingConfirmation = null;

      modal.classList.remove('is-open');
      modal.setAttribute('aria-hidden', 'true');
      document.body.style.overflow = '';

      if (confirmed) {
        action();
      } else if (modal.previousFocus) {
        modal.previousFocus.focus();
      }
    }

    cancelButton.addEventListener('click', () => closeModal(false));
    acceptButton.addEventListener('click', () => closeModal(true));

    modal.addEventListener('click', (event) => {
      if (event.target === modal) closeModal(false);
    });

    document.addEventListener('keydown', (event) => {
      if (!modal.classList.contains('is-open')) return;

      if (event.key === 'Escape') {
        closeModal(false);
      }

      if (event.key === 'Tab') {
        event.preventDefault();

        if (document.activeElement === acceptButton) {
          cancelButton.focus();
        } else {
          acceptButton.focus();
        }
      }
    });

    modal.openConfirm = function (message, onConfirm, options = {}) {
      if (pendingConfirmation) return;

      pendingConfirmation = onConfirm;
      modal.previousFocus = document.activeElement;

      modal.querySelector('#confirmTitle').textContent =
        options.title || 'Are you sure?';

      modal.querySelector('#confirmMessage').textContent =
        message || 'Please confirm this action.';

      acceptButton.textContent = options.confirmText || 'Confirm';

      acceptButton.classList.toggle(
        'is-danger',
        options.danger === true
      );

      const icon = modal.querySelector('.confirm-icon i');

      icon.className = options.danger
        ? 'bi bi-exclamation-triangle'
        : 'bi bi-shield-check';

      modal.classList.add('is-open');
      modal.setAttribute('aria-hidden', 'false');

      document.body.style.overflow = 'hidden';

      cancelButton.focus();
    };

    return modal;
  }

  const confirmModal = createConfirmModal();

  // Form validation and confirmation
  document.addEventListener('submit', (e) => {
    const form = e.target;

    if (!(form instanceof HTMLFormElement)) return;

    // Password confirmation
    const password = form.querySelector('[name="Password"]');
    const confirmation = form.querySelector('[name="ConfirmPassword"]');

    if (password && confirmation && confirmation.value !== password.value) {
      e.preventDefault();

      confirmation.setCustomValidity('Passwords must match.');
      confirmation.reportValidity();

      confirmation.addEventListener(
        'input',
        () => confirmation.setCustomValidity(''),
        { once: true }
      );

      return;
    }


    // Allow the confirmed submission
    if (form.dataset.confirmApproved === 'true') {
      delete form.dataset.confirmApproved;
      return;
    }

    const button = e.submitter;
    const message = (button && button.dataset.confirm) || form.dataset.confirm;

    if (!message) return;

    e.preventDefault();

    confirmModal.openConfirm(message, () => {
      form.dataset.confirmApproved = 'true';

      if (button && button.form === form) {
        form.requestSubmit(button);
      } else {
        form.requestSubmit();
      }
    }, {
      title: 'Confirm your action',
      confirmText: 'Yes, continue',
      danger: /delete|reject|cancel/i.test(message)
    });
  });

  // Profile: View and Edit modes
  const profileForm = document.getElementById('profileForm');

  if (profileForm) {
    const editButton = document.getElementById('editProfileBtn');
    const cancelButton = document.getElementById('cancelEditBtn');
    const viewElements = profileForm.querySelectorAll('.view-only');
    const editElements = profileForm.querySelectorAll('.edit-only');
    const description = document.getElementById('profileDescription');

    function showEditMode() {
      viewElements.forEach((element) => {
        element.hidden = true;
      });

      editElements.forEach((element) => {
        element.hidden = false;
      });

      if (description) {
        description.textContent =
          'Update your information and save your changes.';
      }
    }

    function showViewMode() {
      viewElements.forEach((element) => {
        element.hidden = false;
      });

      editElements.forEach((element) => {
        element.hidden = true;
      });

      if (description) {
        description.textContent =
          'Your Campusly account information.';
      }
    }

    if (editButton && cancelButton) {
      editButton.addEventListener('click', showEditMode);

      cancelButton.addEventListener('click', () => {
        profileForm.reset();
        showViewMode();
      });

      const validationSummary =
        profileForm.querySelector('.validation-summary');

      if (validationSummary && validationSummary.textContent.trim()) {
        showEditMode();
      }
    }
  }

  // Auto-dismiss alerts
  document.querySelectorAll('.alert-success[role="status"]').forEach((alert) => {
    setTimeout(() => alert.classList.add('is-hidden'), 6000);
  });

  
  // Event form: validate capacity before submitting
  const eventForm = document.querySelector('[data-event-form]');

  if (eventForm) {
    const capacityInput = document.getElementById('eventCapacity');
    const capacityError = document.getElementById('capacityError');

    const activeRegistrations = Number(
      eventForm.dataset.activeRegistrations || 0
    );

    if (capacityInput && capacityError) {
      function validateCapacity() {
        const capacity = Number(capacityInput.value);

        const isInvalid =
          capacityInput.value.trim() !== '' &&
          capacity < activeRegistrations;

        capacityError.hidden = !isInvalid;

        capacityInput.setCustomValidity(
          isInvalid
            ? `Capacity cannot be smaller than ${activeRegistrations} active registrations.`
            : ''
        );

        return !isInvalid;
      }

      capacityInput.addEventListener('input', validateCapacity);
      capacityInput.addEventListener('change', validateCapacity);

      eventForm.addEventListener('submit', function (event) {
        if (!validateCapacity()) {
          event.preventDefault();
          capacityInput.reportValidity();
          capacityInput.focus();
        }
      });
    }
  }

  
  // Event form: validate dates immediately
  const startDateInput = document.getElementById('eventStartDate');
  const endDateInput = document.getElementById('eventEndDate');
  const startDateError = document.getElementById('startDateError');
  const endDateError = document.getElementById('endDateError');

  if (startDateInput && endDateInput && startDateError && endDateError) {

    function validateEventDates() {
      const startValue = startDateInput.value;
      const endValue = endDateInput.value;

      const startDate = startValue ? new Date(startValue) : null;
      const endDate = endValue ? new Date(endValue) : null;
      const now = new Date();

      let startMessage = '';
      let endMessage = '';

      if (startDate && startDate <= now) {
        startMessage = 'Choose a future start time.';
      }

      if (endDate && startDate && endDate <= startDate) {
        endMessage = 'End time must be after start time.';
      }

      startDateError.textContent = startMessage;
      startDateError.hidden = !startMessage;

      endDateError.textContent = endMessage;
      endDateError.hidden = !endMessage;

      startDateInput.setCustomValidity(startMessage);
      endDateInput.setCustomValidity(endMessage);

      return !startMessage && !endMessage;
    }

    startDateInput.addEventListener('input', validateEventDates);
    startDateInput.addEventListener('change', validateEventDates);

    endDateInput.addEventListener('input', validateEventDates);
    endDateInput.addEventListener('change', validateEventDates);

    const eventForm = startDateInput.closest('form');

    if (eventForm) {
      eventForm.addEventListener('submit', function (event) {
        if (!validateEventDates()) {
          event.preventDefault();

          if (startDateInput.validationMessage) {
            startDateInput.reportValidity();
            startDateInput.focus();
          } else {
            endDateInput.reportValidity();
            endDateInput.focus();
          }
        }
      });
    }
  }

  
  // Event form: image upload preview
  const fileInput = document.getElementById('UploadImage');
  const previewContainer = document.getElementById('uploadImagePreviewContainer');
  const preview = document.getElementById('uploadImagePreview');
  const removeButton = document.getElementById('removeUploadedImage');
  const errorMessage = document.getElementById('uploadImageError');
  const imageRadios = document.querySelectorAll('input[name="ImagePath"]');

  if (fileInput && previewContainer && preview &&
      removeButton && errorMessage) {

    const maxSize = 5 * 1024 * 1024;
    const allowedTypes = ['image/jpeg', 'image/png', 'image/webp'];

    let previewUrl = null;

   function clearPreview() {
  preview.src = '';
  previewContainer.style.display = 'none';
}

    fileInput.addEventListener('change', function () {
      errorMessage.hidden = true;
      errorMessage.textContent = '';

      const file = fileInput.files[0];

      if (!file) {
        clearPreview();
        return;
      }

      const extension = file.name.split('.').pop().toLowerCase();
      const allowedExtensions = ['jpg', 'jpeg', 'png', 'webp'];

      if (!allowedExtensions.includes(extension) ||
          !allowedTypes.includes(file.type)) {

        fileInput.value = '';
        clearPreview();

        errorMessage.textContent =
          'Please choose a JPG, PNG or WEBP image.';

        errorMessage.hidden = false;
        return;
      }

      if (file.size > maxSize) {
        fileInput.value = '';
        clearPreview();

        errorMessage.textContent =
          'Image size must not exceed 5 MB.';

        errorMessage.hidden = false;
        return;
      }

      imageRadios.forEach(radio => {
        radio.checked = false;
      });

      clearPreview();

const reader = new FileReader();

reader.onload = function (event) {
  preview.src = event.target.result;
  previewContainer.style.display = 'block';
};

reader.onerror = function () {
  errorMessage.textContent = 'Could not read the selected image.';
  errorMessage.hidden = false;
};

reader.readAsDataURL(file);
    });

    removeButton.addEventListener('click', function () {
      fileInput.value = '';
      errorMessage.hidden = true;
      clearPreview();
    });

    imageRadios.forEach(radio => {
      radio.addEventListener('change', function () {
        if (radio.checked) {
          fileInput.value = '';
          errorMessage.hidden = true;
          clearPreview();
        }
      });
    });
  }


})();
