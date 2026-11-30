document.addEventListener('DOMContentLoaded', function () {
    const form = document.querySelector('form');
    const submitBtn = document.querySelector('input[type="submit"]');
    const inputs = document.querySelectorAll('.form-control');

    // Enhanced input interactions
    inputs.forEach(input => {
        input.addEventListener('input', function () {
            if (this.value.trim()) {
                this.classList.add('has-value');
                this.parentElement.classList.add('has-content');
            } else {
                this.classList.remove('has-value');
                this.parentElement.classList.remove('has-content');
            }
        });

        input.addEventListener('focus', function () {
            this.closest('.form-group').classList.add('focused');
        });

        input.addEventListener('blur', function () {
            this.closest('.form-group').classList.remove('focused');
        });
    });

    // Form submission with enhanced loading
    form.addEventListener('submit', function (e) {
        if (form.checkValidity()) {
            submitBtn.classList.add('btn-loading');
            submitBtn.value = 'Processing...';
            submitBtn.disabled = true;

            // Success animation
            document.querySelector('.col-md-4').classList.add('success-pulse');

            // Create success particles
            createSuccessParticles();
        }
    });

    // Success particle animation
    function createSuccessParticles() {
        for (let i = 0; i < 6; i++) {
            setTimeout(() => {
                const particle = document.createElement('div');
                particle.innerHTML = '✅';
                particle.style.position = 'fixed';
                particle.style.fontSize = '20px';
                particle.style.pointerEvents = 'none';
                particle.style.zIndex = '1000';
                particle.style.animation = 'particleFloat 2s ease-out forwards';

                const rect = submitBtn.getBoundingClientRect();
                particle.style.left = rect.left + Math.random() * rect.width + 'px';
                particle.style.top = rect.top + 'px';

                document.body.appendChild(particle);

                setTimeout(() => particle.remove(), 2000);
            }, i * 100);
        }
    }

    // Add particle animation styles
    const particleStyles = document.createElement('style');
    particleStyles.textContent = `
                @keyframes particleFloat {
                    0% {
                        transform: translateY(0) rotate(0deg);
                        opacity: 1;
                    }
                    100% {
                        transform: translateY(-100px) rotate(360deg);
                        opacity: 0;
                    }
                }
            `;
    document.head.appendChild(particleStyles);

    // Enhanced validation display
    const validationElements = document.querySelectorAll('[data-valmsg-for]');
    validationElements.forEach(element => {
        const observer = new MutationObserver(function (mutations) {
            mutations.forEach(function (mutation) {
                if (mutation.type === 'childList' || mutation.type === 'characterData') {
                    if (element.textContent.trim()) {
                        element.style.display = 'block';
                        element.parentElement.classList.add('has-error');

                        // Add error shake to input
                        const input = element.parentElement.querySelector('.form-control');
                        if (input) {
                            input.style.animation = 'shakeAndGlow 0.6s ease-in-out';
                            setTimeout(() => {
                                input.style.animation = '';
                            }, 600);
                        }
                    } else {
                        element.style.display = 'none';
                        element.parentElement.classList.remove('has-error');
                    }
                }
            });
        });

        observer.observe(element, {
            childList: true,
            characterData: true,
            subtree: true
        });
    });

    // Password matching checker (if applicable)
    const newPasswordInput = document.querySelector('input[asp-for="NewPassword"]');
    const confirmPasswordInput = document.querySelector('input[asp-for="ConfirmNewPassword"]');

    if (newPasswordInput && confirmPasswordInput) {
        function checkPasswordMatch() {
            const newPassword = newPasswordInput.value;
            const confirmPassword = confirmPasswordInput.value;

            if (newPassword && confirmPassword) {
                if (newPassword === confirmPassword) {
                    confirmPasswordInput.style.borderColor = '#28a745';
                    confirmPasswordInput.style.backgroundColor = '#f8fff9';
                } else {
                    confirmPasswordInput.style.borderColor = '#dc3545';
                    confirmPasswordInput.style.backgroundColor = '#fff5f5';
                }
            }
        }

        newPasswordInput.addEventListener('input', checkPasswordMatch);
        confirmPasswordInput.addEventListener('input', checkPasswordMatch);
    }

    // Caps lock detection
    inputs.forEach(input => {
        input.addEventListener('keydown', function (e) {
            if (e.getModifierState('CapsLock')) {
                this.setAttribute('title', 'Caps Lock is ON');
                this.style.borderColor = '#ffc107';
            } else {
                this.removeAttribute('title');
            }
        });
    });
});