// Site-wide JavaScript
$(document).ready(function () {
    // Initialize tooltips
    var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    var tooltipList = tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl);
    });

    // Initialize DataTables
    if ($.fn.DataTable) {
        $('.datatable').DataTable({
            "pageLength": 10,
            "ordering": true,
            "language": {
                "search": "Search:",
                "lengthMenu": "Show _MENU_ entries",
                "info": "Showing _START_ to _END_ of _TOTAL_ entries"
            }
        });
    }

    // Auto-hide alerts after 5 seconds
    setTimeout(function () {
        $('.alert').fadeOut('slow');
    }, 5000);

    // Confirm delete actions
    $('.btn-delete').on('click', function (e) {
        if (!confirm('Are you sure you want to delete this item? This action cannot be undone.')) {
            e.preventDefault();
        }
    });

    // Date validation
    $('input[type="date"]').on('change', function () {
        var startDate = $('#StartDate').val();
        var endDate = $('#EndDate').val();

        if (startDate && endDate) {
            if (new Date(endDate) < new Date(startDate)) {
                alert('End date must be after start date');
                $('#EndDate').val('');
            }
        }
    });
});

// Show loading spinner
function showLoading() {
    var spinner = '<div class="spinner-overlay"><div class="spinner-border text-primary" role="status"><span class="visually-hidden">Loading...</span></div></div>';
    $('body').append(spinner);
}

// Hide loading spinner
function hideLoading() {
    $('.spinner-overlay').remove();
}