// filter button
const filterButton = document.getElementById('filter-button');
const filterForm = document.getElementById('filter-form');

filterForm.style.transition = "opacity 2s ease, max-height 1s ease";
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


  function readMore(readMoreButton){
    const moreText = readMoreButton.previousElementSibling;

    if (moreText.classList.contains('d-none')) {
        moreText.classList.remove('d-none');
        readMoreButton.innerHTML = '...Read Less';
    }
    else{
        moreText.classList.add('d-none');
        readMoreButton.innerHTML = '...Read More';
    }
}

function fnweeklyHoroscopeDeleteModal(encodeweeklyHoroscopeId) {

    confirmAndDeletePopup(function () {
        $.ajax({
            type: 'POST',
            url: getweeklyHoroscopeDeleteModel,
            data: { encodeweeklyHoroscopeId: encodeweeklyHoroscopeId },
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

