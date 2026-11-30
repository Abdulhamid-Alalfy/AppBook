document.addEventListener('DOMContentLoaded', function () {
    const form = document.getElementById('createRoleForm');
    const loadingOverlay = document.getElementById('loadingOverlay');
    const nameInput = document.querySelector('input[name="Name"]');

    // Add loading animation on form submit
    form.addEventListener('submit', function (e) {
        const isValid = form.checkValidity();
        if (isValid && nameInput.value.trim() !== '') {
            loadingOverlay.style.display = 'flex';
        }
    });

    // Real-time validation
    nameInput.addEventListener('input', function () {
        const errorSpan = this.parentNode.nextElementSibling;
        if (this.value.trim() === '') {
            errorSpan.textContent = 'Role name required
            ';
            errorSpan.style.display = 'block';
            this.style.borderColor = '#e74c3c';
        } else if (this.value.length < 2) {
            errorSpan.textContent = 'Role name must be at least two letters.
            ';
            errorSpan.style.display = 'block';
            this.style.borderColor = '#e74c3c';
        } else {
            errorSpan.style.display = 'none';
            this.style.borderColor = '#28a745';
        }
    });

    // Add floating label effect
    const inputs = document.querySelectorAll('.form-control');
    inputs.forEach(input => {
        input.addEventListener('focus', function () {
            this.parentNode.parentNode.classList.add('focused');
        });

        input.addEventListener('blur', function () {
            if (this.value === '') {
                this.parentNode.parentNode.classList.remove('focused');
            }
        });
    });

    // Add character counter for name field
    nameInput.addEventListener('input', function () {
        let counter = this.parentNode.parentNode.querySelector('.char-counter');
        if (!counter) {
            counter = document.createElement('div');
            counter.className = 'char-counter';
            counter.style.cssText = 'font-size: 12px; color: #6c757d; text-align: left; margin-top: 5px;';
            this.parentNode.parentNode.appendChild(counter);
        }
        const length = this.value.length;
        counter.textContent = `${length}/50
        character`;

        if (length > 50) {
            counter.style.color = '#e74c3c';
            this.style.borderColor = '#e74c3c';
        } else if (length > 40) {
            counter.style.color = '#f39c12';
        } else {
            counter.style.color = '#6c757d';
        }
    });
});