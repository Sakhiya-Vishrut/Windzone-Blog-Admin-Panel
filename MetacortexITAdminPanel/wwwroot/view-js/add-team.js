$(document).ready(function () {
    // Function to handle role-wise menu fetching
    function fetchRoleWiseMenu(selectedRoleId) {
        if (selectedRoleId != 0) {
            $.ajax({
                type: "GET",
                url: getmenuModel, // Ensure this URL is properly set
                data: { roleId: selectedRoleId },
                success: function (data) {
                    if (Array.isArray(data)) {
                        var badgeContainer = $('#badgeContainer');
                        badgeContainer.empty();
                        data.forEach(function (item) {
                            var badge = $('<span>')
                                .addClass('badge badge-warning')
                                .css({
                                    'color': 'black',
                                    'margin-right': '5px',
                                    'font-size': '12px',
                                    'margin-top': '10px',
                                    'margin-bottom': '10px'
                                })
                                .text(item.menuName);
                            badgeContainer.append(badge);
                        });
                    } else {
                        console.error("Expected an array but received:", data);
                    }
                },
                error: function (xhr, status, error) {
                    console.error("Error occurred: " + error);
                }
            });
        } else {
            $('#badgeContainer').empty();
        }
    }

    // Event listener for dropdown change
    $('#rolewisemenu').change(function () {
        var selectedRoleId = $(this).val();
        console.log("Selected Role ID:", selectedRoleId); // Check if the change event triggers
        fetchRoleWiseMenu(selectedRoleId); // Call the function on change
    });

    // On page load, trigger the function if role ID is already selected
    var initialRoleId = $('#rolewisemenu').val();
    if (initialRoleId != 0) {
        fetchRoleWiseMenu(initialRoleId); // Call the function if there's a value on page load
    }

    $('#stateList').change(function () {
        var selectedStateId = $(this).val();

        if (selectedStateId != 0) {
            $.ajax({
                type: "GET",
                url: getCitiesByStateUrl,  // The URL set from the Razor page
                data: { stateId: selectedStateId },
                success: function (data) {
                    var cityDropdown = $('#cityList');
                    cityDropdown.empty();  // Clear the existing options

                    cityDropdown.append('<option value="">Please select City</option>');  // Default option

                    if (Array.isArray(data)) {
                        data.forEach(function (item) {
                            var option = $('<option></option>').val(item.value).text(item.text);
                            cityDropdown.append(option);
                        });
                    } else {
                        console.error("Expected an array but received:", data);
                    }
                },
                error: function (xhr, status, error) {
                    console.error("Error occurred: " + error);
                }
            });
        } else {
            $('#cityList').empty();  // Clear the cities if no state is selected
            $('#cityList').append('<option value="">Please select City</option>');
        }
    });
});



function fnTeamMemberEdit(encodedTeamId) {
    // Redirect to a cleaner URL format without query parameters
    window.location.href = '/TeamDetails/AddEditTeamDetails/' + encodedTeamId;
}

function fnTeamMemberDelete(encodeTeamMemberId) {

    // Show the confirmation popup
    confirmAndDeletePopup(function () {
        $.ajax({
            type: 'POST',
            url: getTeamMemberDelete,
            data: { encodeTeamMemberId: encodeTeamMemberId },
            success: function (response) {
                if (response.success) {
                    Swal.fire('Deleted!', 'The Team Member has been deleted.', 'success').then(function () {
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



