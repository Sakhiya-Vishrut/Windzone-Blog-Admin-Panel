function fnlatestPropertyDeletemodal(encodeLatestPropertyId) {

    // Show the confirmation popup
    confirmAndDeletePopup(function () {
        $.ajax({
            type: 'POST',
            url: getLatestPropertyDeleteModel,
            data: { encodeLatestPropertyId: encodeLatestPropertyId },
            success: function (response) {
                if (response.success) {
                    Swal.fire('Deleted!', 'The Latest Property has been deleted.', 'success').then(function () {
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