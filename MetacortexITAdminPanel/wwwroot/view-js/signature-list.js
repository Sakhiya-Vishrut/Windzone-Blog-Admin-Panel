function fnZodiacSignDeleteModal(encodeZodiacSignId) {
    var deleteUrl = 'getZodiacSignDeleteModel'; 

    // Show the confirmation popup
    confirmAndDeletePopup(function () {
        $.ajax({
            type: 'POST',
            url: getZodiacSignDeleteModel,
            data: { encodeZodiacSignId: encodeZodiacSignId },
            success: function (response) {
                if (response.success) {
                    Swal.fire('Deleted!', 'The Zodiac Sign has been deleted.', 'success').then(function () {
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
