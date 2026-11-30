function createParticles() {
    const particlesContainer = document.querySelector('.particles-container');

    for (let i = 0; i < 15; i++) {
        const particle = document.createElement('div');
        particle.className = 'particle';
        particle.style.left = Math.random() * 100 + '%';
        particle.style.animationDelay = Math.random() * 15 + 's';
        particle.style.animationDuration = (Math.random() * 10 + 10) + 's';
        particlesContainer.appendChild(particle);
    }
}

document.addEventListener('DOMContentLoaded', function () {
    createParticles();

    const form = document.querySelector('form');
    const submitBtn = form.querySelector('input[type="submit"]');
    form.addEventListener('submit', function (e) {
        submitBtn.classList.add('loading');
        submitBtn.disabled = true;
    });

    const inputs = form.querySelectorAll('.form-control');
    inputs.forEach(input => {
        input.addEventListener('focus', function () {
            this.parentElement.parentElement.querySelector('.control-label').style.color = '#fff';
        });

        input.addEventListener('blur', function () {
            this.parentElement.parentElement.querySelector('.control-label').style.color = 'rgba(255, 255, 255, 0.9)';
        });
        input.addEventListener('input', function () {
            if (this.value.length > 0) {
                this.style.borderColor = 'rgba(255, 255, 255, 0.6)';
            } else {
                this.style.borderColor = 'rgba(255, 255, 255, 0.2)';
            }
        });
    });
    submitBtn.addEventListener('click', function (e) {
        if (!this.classList.contains('loading')) {
            const ripple = document.createElement('div');
            ripple.className = 'ripple';
            this.appendChild(ripple);

            setTimeout(() => {
                ripple.remove();
            }, 600);
        }
    });
});