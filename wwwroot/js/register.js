async function registerUser() {
  const dto = {
    fullName: document.getElementById("fullName").value.trim(),
    email: document.getElementById("email").value.trim(),
    phoneNumber: document.getElementById("phoneNumber").value.trim(),
    address: document.getElementById("address").value.trim(),
    district: document.getElementById("district").value.trim(),
    role: "Farmer",
    password: document.getElementById("password").value
  };

  try {
    await sendRequest("/auth/register", "POST", dto);
    showAlert("Registered successfully. You can now log in.");
  } catch (err) {
    showAlert(err.message, true);
  }
}
