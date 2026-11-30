// Enhanced file input functionality
document.getElementById('imageInput').addEventListener('change', function (e) {
    const file = e.target.files[0];
    if (file) {
        const reader = new FileReader();
        reader.onload = function (e) {
            document.querySelector('.current-image').src = e.target.result;
            document.querySelector('.image-preview-section').classList.add('loading');
            setTimeout(() => {
                document.querySelector('.image-preview-section').classList.remove('loading');
            }, 500);
        };
        reader.readAsDataURL(file);
    }
});

// Form submission animation
document.querySelector('form').addEventListener('submit', function (e) {
    const submitBtn = document.querySelector('.btn-success');
    submitBtn.innerHTML = '⏳ Saving...';
    submitBtn.disabled = true;
});

// Input focus animations
document.querySelectorAll('.form-control').forEach(input => {
    input.addEventListener('focus', function () {
        this.parentElement.classList.add('focused');
    });

    input.addEventListener('blur', function () {
        this.parentElement.classList.remove('focused');
    });
});