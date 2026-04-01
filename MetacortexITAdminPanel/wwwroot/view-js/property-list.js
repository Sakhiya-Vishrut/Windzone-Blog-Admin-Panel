const filterButton = document.getElementById('filter-button');
const filterForm = document.getElementById('filter-form');

filterForm.style.transition = "opacity 2s ease, max-height 1s ease";
filterForm.style.opacity = "0";
filterForm.style.maxHeight = "0";
filterForm.style.overflow = "hidden";
filterForm.style.display = "none";

filterButton.addEventListener('click', function () {
    if (filterForm.style.display === "none" || filterForm.style.opacity === "0") {
        filterForm.style.display = "flex";
        requestAnimationFrame(() => {
            filterForm.style.opacity = "1";
            filterForm.style.maxHeight = "300px";
        });
    } else {
        filterForm.style.opacity = "0";
        filterForm.style.maxHeight = "0";
        setTimeout(() => {
            filterForm.style.display = "none";
        }, 800);
    }
});

function fnPropertyEdit(encodedPropertyId) {
    // Redirect to a cleaner URL format without query parameters
    window.location.href = '/Property/AddEditProperty/' + encodedPropertyId;
}

function fnPropertyDelete(encodePropertyId) {

    // Show the confirmation popup
    confirmAndDeletePopup(function () {
        $.ajax({
            type: 'POST',
            url: getPropertyDelete,
            data: { encodePropertyId: encodePropertyId },
            success: function (response) {
                if (response.success) {
                    Swal.fire('Deleted!', 'The Property has been deleted.', 'success').then(function () {
                        location.reload(); // Reload the page on successful deletion
                    });
                }
            },
            error: function () {
                Swal.fire('Error!', 'There was an error processing your request.', 'error');
            }
        });
    });
}