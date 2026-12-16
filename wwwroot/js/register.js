function toggleFarmerFields() {
  const role = document.getElementById("role").value;
  document.getElementById("farmerFields").style.display =
    role === "Farmer" ? "block" : "none";
}

async function registerUser() {
  const firstName = document.getElementById("firstName").value.trim();
  const lastName = document.getElementById("lastName").value.trim();
  const email = document.getElementById("email").value.trim();
  const phoneNumber = document.getElementById("phoneNumber").value.trim();
  const role = document.getElementById("role").value;
  const password = document.getElementById("password").value;

  try {
    if (role === "Farmer") {
      const fullName = `${firstName} ${lastName}`.trim();
      const address = document.getElementById("address").value.trim();
      const district = document.getElementById("district").value.trim();

      if (!fullName || !address || !district) {
        showAlert("Please fill in name, address, and district for Farmer registration.", true);
        return;
      }

      const farmerDto = {fullName,email,password,role: "Farmer",phoneNumber,address,district};

      await sendRequest("/auth/farmer/register", "POST", farmerDto);
    } else {
      const dto = {firstName,lastName,email,phoneNumber,role,password
      };

      await sendRequest("/auth/register", "POST", dto);
    }

    showAlert("Registered successfully. You can now log in.");
  } catch (err) {
    showAlert(err.message, true);
  }
}