fileInput.addEventListener('change', function (e) {
    handleFileSelect(e.target.files[0]);
});

// Drag and drop functionality
fileInputContainer.addEventListener('dragover', function (e) {
    e.preventDefault();
    this.classList.add('dragover');
});

fileInputContainer.addEventListener('dragleave', function (e) {
    e.preventDefault();
    this.classList.remove('dragover');
});

fileInputContainer.addEventListener('drop', function (e) {
    e.preventDefault();
    this.classList.remove('dragover');
    const files = e.dataTransfer.files;
    if (files.length > 0) {
        handleFileSelect(files[0]);
    }
});

function handleFileSelect(file) {
    if (!file) return;

    // Validate file type
    if (!file.type.startsWith('image/')) {
        alert('Please select an image file.');
        return;
    }

    // Validate file size (5MB)
    if (file.size > 5 * 1024 * 1024) {
        alert('File size must be less than 5MB.');
        return;
    }

    // Show file preview
    const reader = new FileReader();
    reader.onload = function (e) {
        filePreview.innerHTML = `
                    <img src="${e.target.result}" alt="Preview" />
                    <div class="file-preview-info">
                        <i class="fas fa-file-image file-preview-icon"></i>
                        <div class="file-preview-details">
                            <div class="file-preview-name">${file.name}</div>
                            <div class="file-preview-size">${formatFileSize(file.size)}</div>
                        </div>
                    </div>
                `;
        filePreview.style.display = 'block';
    };
    reader.readAsDataURL(file);
}

function formatFileSize(bytes) {
    if (bytes === 0) return '0 Bytes';
    const k = 1024;
    const sizes = ['Bytes', 'KB', 'MB', 'GB'];
    const i = Math.floor(Math.log(bytes) / Math.log(k));
    return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
}

// Form submission handling
form.addEventListener('submit', function (e) {
    // Show loading state
    submitBtn.classList.add('btn-loading');
    submitBtn.disabled = true;

    // Validate all fields
    let isValid = true;
    inputs.forEach(input => {
        validateField(input);
        if (input.classList.contains('is-invalid')) {
            isValid = false;
        }
    });

    if (!isValid) {
        e.preventDefault();
        submitBtn.classList.remove('btn-loading');
        submitBtn.disabled = false;

        // Smooth scroll to first error
        const firstError = form.querySelector('.is-invalid');
        if (firstError) {
            firstError.scrollIntoView({ behavior: 'smooth', block: 'center' });
            firstError.focus();
        }
    }
});

// Smooth scroll for better UX
document.querySelectorAll('a[href^="#"]').forEach(anchor => {
    anchor.addEventListener('click', function (e) {
        e.preventDefault();
        const target = document.querySelector(this.getAttribute('href'));
        if (target) {
            target.scrollIntoView({ behavior: 'smooth' });
        }
    });
});

// Add floating label effect
inputs.forEach(input => {
    input.addEventListener('focus', function () {
        this.parentElement.classList.add('focused');
    });

    input.addEventListener('blur', function () {
        if (this.value === '') {
            this.parentElement.classList.remove('focused');
        }
    });

    // Check if field has value on load
    if (input.value !== '') {
        input.parentElement.classList.add('focused');
    }
});
    });