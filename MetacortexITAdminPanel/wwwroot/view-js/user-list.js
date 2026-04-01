const { ajax } = require("jquery");

//Toggle
const filterButton = document.getElementById('filter-button');
const filterForm = document.getElementById('filter-form');

filterForm.style.transition = "opacity 1s ease, max-height 1s ease";
filterForm.style.opacity = "0"; 
filterForm.style.maxHeight = "0"; 
filterForm.style.overflow = "hidden";
filterForm.style.display = "none";

filterButton.addEventListener('click', function() {
    if (filterForm.style.display === "none" || filterForm.style.opacity === "0") {
        filterForm.style.display =   "flex"; 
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

function fnZodiacSignDeleteModal(encodeUserId) {

    // Show the confirmation popup
    confirmAndDeletePopup(function () {
        $.ajax({
            type: 'POST',
            url: getUserDeleteModel,
            data: { encodeUserId: encodeUserId },
            success: function (response) {
                if (response.success) {
                    Swal.fire('Deleted!', 'The User has been deleted.', 'success').then(function () {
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

function deleteBlogCategoryRecord(deleteButton)
{
    debugger;
    var BlogCategoryRecordId = deleteButton.getAttribute("blog-category-id");
    console.log(BlogCategoryRecordId);
    if (confirm("Are you sure,you want to delete this record?"))
    {
        $.ajax({
            url: "/Blog/DeleteBlogCategoryRecord",
            type: "POST",
            data: { BlogCategoryId : BlogCategoryRecordId},
            success: function (data) {
                window.location.reload();
            },
            error: function (req, status, err) {
                alert("Error in deleting blog category record");
            }
        });
    }
}