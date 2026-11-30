document.addEventListener('DOMContentLoaded', function () {
    initializeTimestamp();
    initializeInteractiveEffects();
    initializeSecurityFeatures();
});

function initializeTimestamp() {
    const timestamp = new Date().toLocaleString('en-US', {
        year: 'numeric',
        month: 'short',
        day: '2-digit',
        hour: '2-digit',
        minute: '2-digit',
        second: '2-digit',
        timeZoneName: 'short'
    });
    document.getElementById('timestamp').textContent = timestamp;
}

function initializeInteractiveEffects() {
    // Add mouse tracking for 3D effect
    const card = document.querySelector('.error-card');

    document.addEventListener('mousemove', function (e) {
        const rect = card.getBoundingClientRect();
        const x = e.clientX - rect.left - rect.width / 2;
        const y = e.clientY - rect.top - rect.height / 2;

        const rotateX = (y / rect.height) * 10;
        const rotateY = -(x / rect.width) * 10;

        card.style.transform = `perspective(1000px) rotateX(${rotateX}deg) rotateY(${rotateY}deg) translateZ(20px)`;
    });

    document.addEventListener('mouseleave', function () {
        card.style.transform = 'perspective(1000px) rotateX(0) rotateY(0) translateZ(0)';
    });

    // Add ripple effect to buttons
    document.querySelectorAll('.btn').forEach(button => {
        button.addEventListener('click', function (e) {
            createRipple(e, this);
        });
    });
}

function initializeSecurityFeatures() {
    // Simulate security logging
    console.log('%c🔒 Security Notice', 'color: #ff4757; font-size: 16px; font-weight: bold;');
    console.log('Access attempt logged. Timestamp:', new Date().toISOString());

    // Update request ID periodically
    setInterval(() => {
        const requestId = '#' + Math.random().toString(36).substr(2, 4).toUpperCase() +
            '-' + Math.random().toString(36).substr(2, 4).toUpperCase();
        document.getElementById('request-id').innerHTML =
            '<i class="fas fa-file-alt info-icon"></i>Request ID: ' + requestId;
    }, 30000);
}

function createRipple(event, button) {
    const circle = document.createElement('span');
    const diameter = Math.max(button.clientWidth, button.clientHeight);
    const radius = diameter / 2;

    const rect = button.getBoundingClientRect();
    circle.style.width = circle.style.height = diameter + 'px';
    circle.style.left = (event.clientX - rect.left - radius) + 'px';
    circle.style.top = (event.clientY - rect.top - radius) + 'px';
    circle.classList.add('ripple');

    const rippleStyles = `
                position: absolute;
                border-radius: 50%;
                transform: scale(0);
                animation: ripple-animation 600ms linear;
                background-color: rgba(255, 255, 255, 0.6);
                pointer-events: none;
            `;
    circle.setAttribute('style', circle.getAttribute('style') + rippleStyles);

    const rippleAnimation = document.createElement('style');
    rippleAnimation.innerHTML = `
                @keyframes ripple-animation {
                    to {
                        transform: scale(4);
                        opacity: 0;
                    }
                }
            `;
    document.head.appendChild(rippleAnimation);

    button.appendChild(circle);

    setTimeout(() => {
        circle.remove();
    }, 600);
}

function handleLogin(event) {
    event.preventDefault();
    const btn = event.currentTarget;
    btn.classList.add('loading');

    setTimeout(() => {
        window.location.href = '/login';
    }, 1000);
}

function handleHome(event) {
    event.preventDefault();
    const btn = event.currentTarget;
    btn.classList.add('loading');

    setTimeout(() => {
        window.location.href = '/';
    }, 800);
}

function handleSupport(event) {
    event.preventDefault();
    const btn = event.currentTarget;
    btn.classList.add('loading');

    setTimeout(() => {
        window.location.href = '/support';
    }, 1000);
}

// Security context menu disable
document.addEventListener('contextmenu', function (e) {
    e.preventDefault();
});

// Keyboard shortcuts
document.addEventListener('keydown', function (e) {
    if (e.key === 'Enter') {
        document.querySelector('.btn-primary').click();
    }
    if (e.key === 'Escape') {
        document.querySelector('.btn-secondary').click();
    }
});

// Performance monitoring
window.addEventListener('load', function () {
    const loadTime = performance.now();
    console.log(`Page loaded in ${Math.round(loadTime)}ms`);
});