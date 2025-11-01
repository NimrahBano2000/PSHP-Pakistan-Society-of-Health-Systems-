// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.


// Add this to your site.js or a dedicated dashboard.js file
$(document).ready(function () {
    // Enable tooltips
    $('[data-bs-toggle="tooltip"]').tooltip();

    // Mark notifications as read when clicked
    $('.list-group-item-action').click(function () {
        $(this).removeClass('list-group-item-action');
    });

    // Handle membership renewal modal
    $('#renewModal').on('show.bs.modal', function (event) {
        var button = $(event.relatedTarget);
        var expiryDate = button.data('expiry');
        var modal = $(this);
        modal.find('.modal-body #expiryDate').text(expiryDate);
    });

    // Payment plan selector
    $('.payment-plan-select').change(function () {
        var plan = $(this).val();
        $('.plan-details').addClass('d-none');
        $('#' + plan + '-details').removeClass('d-none');
    });
});
