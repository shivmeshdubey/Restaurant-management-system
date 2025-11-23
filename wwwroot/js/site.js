// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
$('#productTable')?.DataTable({
    pageLength: 10,
    searching: true,
    ordering: true,
    lengthChange: false,
    language: {
        paginate: {
            first: "&lt;&lt;",
            previous: "&lt;",
            last: "&gt;&gt;",
            next: "&gt;"
        }
    }
});

// Handle double-click on a table row
$('#productTable tbody').on('dblclick', 'tr', function () {
    var ingredientId = $(this).data('id');
    if (ingredientId) {
        window.location.href = '/Ingredient/Details/' + ingredientId;
    }
});

