//const { log } = require("console");

//display image
function previewImage(input) {
  const file = input.files[0];
  if (file) {
      const reader = new FileReader();
      reader.onload = function(e) {
          const imageContainer = document.getElementById('imageContainer'); 
          imageContainer.innerHTML = '';

          const imgElement = document.createElement('img');
          imgElement.src = e.target.result;
          imgElement.alt = 'img';
          imgElement.style.display = 'block';
          imgElement.style.maxWidth = '100%';

          imageContainer.appendChild(imgElement);
      }
      reader.readAsDataURL(file);
  }
}

function DisplayData() {
  const tableBody = document.getElementById("tBody");
  const inputImg = document.getElementById("inputImg");
  const errorContainer = document.querySelector(".errorContainer"); 
  const errorContainerName = document.querySelector(".errorContainerName"); 
 
  errorContainer.innerHTML = '';

  const file = inputImg.files[0]; 
  
  
  if (!file) {
      errorContainer.innerHTML = 'Please upload an image/video.';
      return;
  }
  

  const reader = new FileReader();

  reader.onload = function (e) {
      const newRow = document.createElement('tr');
      const numberCell = document.createElement('th');
      numberCell.scope = 'row';
      numberCell.className = 'text-center table-data';
      numberCell.innerText = tableBody.children.length + 1;

      const mediaCell = document.createElement('td');
      mediaCell.className = 'text-center table-data';
      
      const media = document.createElement('img');
      media.src = e.target.result; 
      media.style.width = '100px'; 
      media.style.height = 'auto'; 
      mediaCell.appendChild(media);


      const actionCell = document.createElement('td');
      actionCell.className = 'text-center col-fix table-data';
      actionCell.innerHTML = `
          <ul class="action">
              <li class="edit"><a href="#" class="bg-success p-2 rounded"><i class="fa fa-pencil text-white" aria-hidden="true"></i></a></li>
              <li class="delete"><a href="#" class="bg-danger p-2 rounded" onclick="deleteRow()"><i class="fa fa-trash-o text-white" aria-hidden="true"></i></a></li>
          </ul>
      `;
      
      newRow.appendChild(numberCell);
      newRow.appendChild(mediaCell);
      newRow.appendChild(actionCell);

      tableBody.appendChild(newRow);

      inputImg.value = '';
  };
  
  reader.readAsDataURL(file);
}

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


(function () {
    // Initialize Quill editor
    var editor8 = new Quill("#editor8", {
        modules: { toolbar: "#toolbar8" },
        theme: "snow",
        placeholder: "Enter your messages...",
    });
    // Set initial content if editing an existing property
    var existingContent = document.getElementById("PropertyDescription").value; // Get hidden input value
    if (existingContent) {
        editor8.root.innerHTML = existingContent; // Populate Quill editor with the existing data
    }
})();

// yes-no button
const yesButton = document.getElementById("yes-btn");
const noButton = document.getElementById("no-btn");

const toggleRow = document.getElementById("toggle-row");

toggleRow.style.display = "none";

//click event
yesButton.addEventListener("click", function () {
    noButton.classList.remove('active');
    toggleRow.style.display = "flex";
});

noButton.addEventListener("click", function () {
    toggleRow.style.display = "none";
});



