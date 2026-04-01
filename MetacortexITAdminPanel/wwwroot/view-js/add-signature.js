function previewImage(inputId, imageContainerId) {
    const fileInput = document.getElementById(inputId);
    const imageContainer = document.getElementById(imageContainerId);

    // Clear existing images in the container
    imageContainer.innerHTML = '';

    const file = fileInput.files[0]; // Get the selected file

    if (file) {
        const reader = new FileReader();
        reader.onload = function (e) {
            const displayImage = new Image();
            displayImage.id = `${inputId}DisplayImage`; // Unique ID based on input ID
            displayImage.src = e.target.result; // Set the image source
            displayImage.width = 200; // Set the image width
            imageContainer.appendChild(displayImage); // Append the image to the image container
        };
        reader.readAsDataURL(file); // Read the file as a data URL (base64)
    }
}
