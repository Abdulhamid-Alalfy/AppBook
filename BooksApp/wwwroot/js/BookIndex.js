$(document).ready(function () {
    // Enhanced Add to cart functionality with loading animation
    $('#addToCartBtn').click(function () {
        const $btn = $(this);
        const originalText = $btn.html();

        // Add loading state
        $btn.html('<div class="loading-spinner"></div>');
        $btn.prop('disabled', true);
        $btn.css('opacity', '0.7');

        // Simulate API call with enhanced feedback
        setTimeout(() => {
            $btn.html(originalText);
            $btn.prop('disabled', false);
            $btn.css('opacity', '1');

            // Show success modal
            const modal = new bootstrap.Modal(document.getElementById('addToCartModal'));
            modal.show();

            // Add success animation to button
            $btn.addClass('btn-success-flash');
            setTimeout(() => {
                $btn.removeClass('btn-success-flash');
            }, 1000);
        }, 1200);
    });

    // Enhanced scroll animations with stagger effect
    const observerOptions = {
        threshold: 0.15,
        rootMargin: '0px 0px -80px 0px'
    };

    const observer = new IntersectionObserver((entries) => {
        entries.forEach((entry, index) => {
            if (entry.isIntersecting) {
                // Add staggered delay for multiple elements
                const delay = index * 100;
                setTimeout(() => {
                    entry.target.style.animationDelay = '0ms';
                    entry.target.classList.add(entry.target.classList.contains('slide-in-right') ? 'slide-in-right' : 'fade-in');
                }, delay);
            }
        });
    }, observerOptions);

    // Observe all animated elements
    document.querySelectorAll('.glass-card, .breadcrumb-container').forEach(card => {
        observer.observe(card);
    });

    // Enhanced hover effects for buttons with ripple animation
    document.querySelectorAll('.btn-custom').forEach(btn => {
        btn.addEventListener('mouseenter', function () {
            this.style.transform = 'translateY(-4px) scale(1.05)';
            this.style.transition = 'all 0.3s cubic-bezier(0.4, 0, 0.2, 1)';
        });

        btn.addEventListener('mouseleave', function () {
            this.style.transform = 'translateY(0) scale(1)';
        });

        // Enhanced click effect with ripple
        btn.addEventListener('click', function (e) {
            const rect = this.getBoundingClientRect();
            const x = e.clientX - rect.left;
            const y = e.clientY - rect.top;

            const ripple = document.createElement('span');
            ripple.style.cssText = `
                        position: absolute;
                        border-radius: 50%;
                        background: rgba(255, 255, 255, 0.6);
                        transform: scale(0);
                        animation: ripple 0.6s linear;
                        left: ${x}px;
                        top: ${y}px;
                        width: 20px;
                        height: 20px;
                        margin-left: -10px;
                        margin-top: -10px;
                        pointer-events: none;
                    `;

            this.appendChild(ripple);

            setTimeout(() => {
                ripple.remove();
            }, 600);

            this.style.transform = 'scale(0.95)';
            setTimeout(() => {
                this.style.transform = 'translateY(-4px) scale(1.05)';
            }, 150);
        });
    });

    // Enhanced image hover effects
    document.querySelectorAll('.book-image, .similar-book-image').forEach(img => {
        img.addEventListener('mouseenter', function () {
            this.style.filter = 'brightness(1.1) contrast(1.1)';
        });

        img.addEventListener('mouseleave', function () {
            this.style.filter = 'brightness(1) contrast(1)';
        });
    });

    // Enhanced info row animations
    document.querySelectorAll('.info-row').forEach(row => {
        row.addEventListener('mouseenter', function () {
            const label = this.querySelector('.info-label');
            if (label) {
                label.style.color = 'var(--dark-green)';
                label.style.fontWeight = '800';
            }
        });

        row.addEventListener('mouseleave', function () {
            const label = this.querySelector('.info-label');
            if (label) {
                label.style.color = 'var(--primary-green)';
                label.style.fontWeight = '700';
            }
        });
    });

    // Enhanced review animations
    document.querySelectorAll('.review-item').forEach((review, index) => {
        review.style.animationDelay = `${index * 200}ms`;
        review.classList.add('fade-in-review');
    });

    // Parallax effect for background
    let ticking = false;

    function updateBackground() {
        const scrolled = window.pageYOffset;
        const background = document.querySelector('.bg-animated');

        if (background) {
            background.style.transform = `translateY(${scrolled * 0.1}px)`;
        }

        ticking = false;
    }

    function requestTick() {
        if (!ticking) {
            requestAnimationFrame(updateBackground);
            ticking = true;
        }
    }

    window.addEventListener('scroll', requestTick);

    // Enhanced modal animations
    const modal = document.getElementById('addToCartModal');
    if (modal) {
        modal.addEventListener('show.bs.modal', function () {
            this.querySelector('.modal-content').style.transform = 'scale(0.7)';
            this.querySelector('.modal-content').style.opacity = '0';

            setTimeout(() => {
                this.querySelector('.modal-content').style.transform = 'scale(1)';
                this.querySelector('.modal-content').style.opacity = '1';
            }, 100);
        });
    }

    // Add custom animations to CSS
    const style = document.createElement('style');
    style.textContent = `
                @keyframes ripple {
                    to {
                        transform: scale(4);
                        opacity: 0;
                    }
                }

                .btn-success-flash {
                    animation: successFlash 1s ease-in-out;
                }

                @keyframes successFlash {
                    0%, 100% { background: linear-gradient(135deg, var(--success), var(--primary-green)); }
                    50% { background: linear-gradient(135deg, #32CD32, #00FF00); box-shadow: 0 0 25px rgba(50, 205, 50, 0.6); }
                }

                .fade-in-review {
                    opacity: 0;
                    transform: translateX(-30px);
                    animation: fadeInLeft 0.6s ease forwards;
                }

                @keyframes fadeInLeft {
                    to {
                        opacity: 1;
                        transform: translateX(0);
                    }
                }

                .modal-content {
                    transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
                }
            `;
    document.head.appendChild(style);
});