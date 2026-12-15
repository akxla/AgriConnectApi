async function registerUser() {
  const dto = {
    firstName: document.getElementById("firstName").value.trim(),
    lastName: document.getElementById("lastName").value.trim(),
    email: document.getElementById("email").value.trim(),
    phoneNumber: document.getElementById("phoneNumber").value.trim(),
    role: document.getElementById("role").value,
    password: document.getElementById("password").value
  };

  try {
    await sendRequest("/auth/register", "POST", dto);
    showAlert("Registered successfully. You can now log in.");
  } catch (err) {
    showAlert(err.message, true);
  }
}