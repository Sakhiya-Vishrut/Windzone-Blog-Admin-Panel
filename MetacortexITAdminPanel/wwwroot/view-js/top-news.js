function fnTopNewsDeletemodal(encodeTopNewsId) {
   
    // Show the confirmation popup
    confirmAndDeletePopup(function () {
        $.ajax({
            type: 'POST',
            url: getTopNewsDeleteModel,
            data: { encodeTopNewsId: encodeTopNewsId },
            success: function (response) {
                if (response.success) {
                    Swal.fire('Deleted!', 'The Top News has been deleted.', 'success').then(function () {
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