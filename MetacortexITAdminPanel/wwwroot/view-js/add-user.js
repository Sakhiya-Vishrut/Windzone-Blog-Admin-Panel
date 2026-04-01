function togglePassword() {
    var passwordField = document.getElementById("password");
    var showHideIcon = document.querySelector(".show-hide span");

    if (passwordField.type === "password") {
        passwordField.type = "text";  // Show password
    } else {
        passwordField.type = "password";  // Hide password
    }

    // Set focus back to the password input field
    passwordField.focus();
}



// Function to toggle password visibility
function togglePasswordVisibility(inputId) {
    var passwordField = document.getElementById(inputId);
    var showHideIcon = passwordField.nextElementSibling.querySelector("span");

    if (passwordField.type === "password") {
        passwordField.type = "text";  // Show password

    } else {
        passwordField.type = "password";  // Hide password

    }

    // Refocus the password field after toggling
    passwordField.focus();
}