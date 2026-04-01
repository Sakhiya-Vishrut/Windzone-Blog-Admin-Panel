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

// update count

function updateCharCount() {
  var input = document.getElementById("newstitle");
  var charCountDisplay = document.getElementById("charcount");
  if (input && charCountDisplay) {
    var charCount = input.value.length;
    charCountDisplay.textContent = charCount + "/115 characters used";
  }
}

function updateCharCountShort() {
  var inputShort = document.getElementById("shortDescription");
  var charCountShortDisplay = document.getElementById("charShortCount");
  if (inputShort && charCountShortDisplay) {
    var charCount = inputShort.value.length;
    charCountShortDisplay.textContent = charCount + "/300 characters used";
  }
}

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
function previewVideo(inputId, videoContainerId) {
    const fileInput = document.getElementById(inputId);
    const videoContainer = document.getElementById(videoContainerId);
    const errorContainer = document.getElementById('errorContainer');
    // Clear existing videos in the container
    videoContainer.innerHTML = '';

    const file = fileInput.files[0]; // Get the selected file

    if (file) {
        // Check if the file is a valid video format
        const allowedTypes = ['video/mp4', 'video/avi', 'video/mov', 'video/webm'];
        const maxSize = 50 * 1024 * 1024; // 50MB size limit

        // Check the MIME type of the file
        if (!allowedTypes.includes(file.type)) {
            errorContainer.innerHTML ='Please upload a valid video file (MP4, AVI, MOV, WebM).';
            fileInput.value = ''; 
            return; // Exit the function if the file type is invalid
        }

        // Check the file size
        if (file.size > maxSize) {
            alert('File size is too large. Maximum size allowed is 50MB.');
            fileInput.value = ''; // Clear the file input
            return; // Exit the function if the file size exceeds the limit
        }

        // Create a URL for the video file and display it
        const videoURL = URL.createObjectURL(file);

        const displayVideo = document.createElement('video'); // Create a video element
        displayVideo.id = `${inputId}DisplayVideo`; // Unique ID based on input ID
        displayVideo.src = videoURL; // Set the video source
        displayVideo.width = 300; // Set the video width
        displayVideo.controls = true; // Show controls for video playback
        displayVideo.muted = true; // Optional: mute the video

        videoContainer.appendChild(displayVideo); // Append the video to the video container

        // Optionally, you can load and play the video automatically
        // displayVideo.play();
    } else {
        // No file selected or an invalid file was cleared
        console.log('No file selected or invalid file cleared.');
    }
}

