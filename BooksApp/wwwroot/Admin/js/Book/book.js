// Auto-submit form when page size changes
document.getElementById('pageSize').addEventListener('change', function () {
    this.form.submit();
});

// Auto-submit form when sort options change
document.querySelector('select[name="SortBy"]').addEventListener('change', function () {
    this.form.submit();
});

document.querySelector('select[name="SortOrder"]').addEventListener('change', function () {
    this.form.submit();
});