// Tagify JS
(function () {
    ("use strict");
    // 1. Basic Select

    // The DOM element you wish to replace with Tagify
    var input = document.querySelector("input[name=basic]");

    // initialize Tagify on the above input node reference
    new Tagify(input);

    var input2 = document.querySelector("input[name=tags-select-mode]");
    var input1 = document.querySelector("input[name=tags-select-value-mode");

    tagify = new Tagify(input1, {
        enforceWhitelist: true,
        mode: "select",
        whitelist: ["Web designer", "UI/UX designer", "Web devloper"],
        blacklist: ["foo", "bar"],
    });

    tagify = new Tagify(input2, {
        enforceWhitelist: true,
        mode: "select",
        whitelist: ["UI Kits", "Bonus UI", "Bookmarks"],
        blacklist: ["foo", "bar"],
    });

    //tagify.DOM.input.addEventListener("focus", onSelectFocus);
})()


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

function
    fnSweetMessage(msgType, title, message, confirmButtonText = "Ok", showCancelButton = false, confirmButtonColor = '#495f8f') {
    return swal.fire({
        title: title,
        text: message,
        icon: msgType,
        buttons: {
            cancel: {
                text: "Cancel",
                visible: showCancelButton,
                className: 'btn btn-secondary',
            },
            confirm: {
                text: confirmButtonText,
                className: 'btn btn-primary',
                closeModal: true
            }
        },
        dangerMode: false,
        closeOnClickOutside: false, // Disable clicking outside the popup
        confirmButtonColor: confirmButtonColor
    });
}



function confirmAndDeletePopup(onConfirm) {
    Swal.fire({
        title: 'Are you sure?',
        text: "You won't be able to revert this!",
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#25c00e',
        cancelButtonColor: '#e44141',
        confirmButtonText: 'Yes, delete it!'
    }).then((result) => {
        if (result.isConfirmed) {
            onConfirm(); // Call the provided callback if user confirms
        }
    });
}

function updateCharCount() {
    var input = document.getElementById("newstitle");
    var charCountDisplay = document.getElementById("charcount");
    if (input && charCountDisplay) {
        var charCount = input.value.length;
        charCountDisplay.textContent = charCount + "/115 characters used";
    }
}

function handleImageInput(fileInput,errorContainerId) {
    const file = fileInput.files[0]; // Get the selected file

    // Get the container where you want to display the error and image
    const errorContainer = document.getElementById(errorContainerId); // Error message container
    const imageContainer = document.getElementById("imageContainer"); // Container to display the image

    // Remove any previously displayed image element
    const existingImage = document.getElementById("displayImage");
    if (existingImage) {
        existingImage.remove();
    }

    // Remove any previously displayed error message
    const existingError = document.querySelector("small.error");
    if (existingError) {
        existingError.remove();
    }

    if (file) {
        const reader = new FileReader();
        reader.onload = function (e) {
            const tempImage = new Image(); // Create a temporary image object
            tempImage.src = e.target.result;

            // Once the image is loaded, check the aspect ratio
            tempImage.onload = function () {
                const width = tempImage.width;
                const height = tempImage.height;
                const aspectRatio = width / height;

                // Check if the aspect ratio is approximately 16:9 (with some margin for floating-point precision)
                if (Math.abs(aspectRatio - 16 / 9) < 0.01) {
                    // Create a new <img> element dynamically
                    const displayImage = document.createElement("img");
                    displayImage.id = "displayImage";
                    displayImage.src = tempImage.src; // Set the image source
                    displayImage.width = 300; // Set the image width
                    imageContainer.appendChild(displayImage); // Append the image to the image container
                } else {
                    const errorSmall = document.createElement("small");
                    errorSmall.className = "error text-danger";
                    errorSmall.textContent =
                        "The image does not have a 16:9 aspect ratio. Please select a different image.";
                    errorContainer.appendChild(errorSmall);
                    fileInput.value = "";
                }
            };
        };
        reader.readAsDataURL(file); // Read the file as a data URL (base64)
    }
}
//16:9 ratio mate

function previewImage(input, previewSelector) {
    const previewContainer = document.querySelector(previewSelector);
    previewContainer.innerHTML = ""; // clear existing preview

    // If user cancels file selection
    if (!input.files || input.files.length === 0) {
        input.value = "";
        return;
    }

    const file = input.files[0];

    // Ensure it's an image
    if (!file.type.startsWith("image/")) {
        input.value = "";
        return;
    }

    const reader = new FileReader();

    reader.onload = function (e) {
        const img = document.createElement("img");
        img.src = e.target.result;
        img.className = "img-fluid rounded";
        img.style.maxHeight = "200px";

        previewContainer.appendChild(img);
    };

    reader.readAsDataURL(file);
}

function validateAndPreviewFile(input, previewSelector) {

    const previewContainer = document.querySelector(previewSelector);
    previewContainer.innerHTML = "";

    if (!input.files || input.files.length === 0) {
        return;
    }

    const allowedExtensions = ["png", "jpg", "jpeg", "webp", "pdf"];
    const file = input.files[0];
    const fileExtension = file.name.split('.').pop().toLowerCase();

    // Validate file type
    if (!allowedExtensions.includes(fileExtension)) {
        alert("Only PNG, JPG, JPEG, WEBP, and PDF files are allowed.");
        input.value = "";
        return;
    }

    // If it's NOT an image, allow upload but don't show preview
    if (!["png", "jpg", "jpeg", "webp"].includes(fileExtension)) {
        return;
    }

    // Image preview logic
    const reader = new FileReader();

    reader.onload = function (e) {
        const img = document.createElement("img");
        img.src = e.target.result;
        img.className = "img-fluid rounded";
        img.style.maxHeight = "200px";

        previewContainer.appendChild(img);
    };

    reader.readAsDataURL(file);
}
