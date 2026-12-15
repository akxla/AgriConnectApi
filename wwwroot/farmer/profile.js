window.onload = function () {
  const user = getCurrentUser();
  if (!getToken() || !user || user.role !== "Farmer") {
    window.location.href = "/index.html";
    return;
  }

  loadMyProfile();
};

async function loadMyProfile() {
  try {
    const p = await sendRequest("/farmers/me", "GET");
    document.getElementById("fullName").value = p.fullName;
    document.getElementById("phoneNumber").value = p.phoneNumber;
    document.getElementById("address").value = p.address;
    document.getElementById("district").value = p.district;
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function saveProfile() {
  const dto = {
    fullName: document.getElementById("fullName").value.trim(),
    phoneNumber: document.getElementById("phoneNumber").value.trim(),
    address: document.getElementById("address").value.trim(),
    district: document.getElementById("district").value.trim()
  };

  try {
    await sendRequest("/farmers/me", "PUT", dto);
    showAlert("Profile updated.");
  } catch (err) {
    showAlert(err.message, true);
  }
}
