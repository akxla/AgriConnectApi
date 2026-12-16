let profileLoaded = false;
let isSaving = false;

document.addEventListener("DOMContentLoaded", () => {
  const user = requireFarmer();
  if (!user) return;

  const form = document.getElementById("profile-form");
  form.addEventListener("submit", handleSaveProfile);

  loadMyProfile();
});

async function loadMyProfile() {
  const saveButton = document.getElementById("save-profile");
  profileLoaded = false;
  saveButton.disabled = true;

  try {
    const p = await sendRequest("/farmers/me", "GET");
    document.getElementById("farmer-id").textContent = p.id ?? "N/A";
    document.getElementById("farmer-email").textContent = p.email || "N/A";
    document.getElementById("fullName").value = p.fullName || "";
    document.getElementById("phoneNumber").value = p.phoneNumber || "";
    document.getElementById("district").value = p.district || "";
    document.getElementById("address").value = p.address || "";

    profileLoaded = true;
    saveButton.disabled = false;
  } catch (err) {
    showMessage(err.message || "Unable to load Farmer profile.", true);
  }
}

async function handleSaveProfile(event) {
  event.preventDefault();
  if (!profileLoaded || isSaving) return;

  const dto = {
    fullName: document.getElementById("fullName").value.trim(),
    phoneNumber: document.getElementById("phoneNumber").value.trim(),
    address: document.getElementById("address").value.trim(),
    district: document.getElementById("district").value.trim()
  };

  if (!dto.fullName || !dto.phoneNumber || !dto.address || !dto.district) {
    showMessage("All profile fields are required.", true);
    return;
  }

  const saveButton = document.getElementById("save-profile");
  isSaving = true;
  saveButton.disabled = true;
  saveButton.textContent = "Saving...";

  try {
    const updated = await sendRequest("/farmers/me", "PUT", dto);

    const currentUser = getCurrentUser();
    if (currentUser && updated?.fullName) {
      currentUser.fullName = updated.fullName;
      localStorage.setItem("currentUser", JSON.stringify(currentUser));
    }

    showMessage("Profile updated successfully.");
  } catch (err) {
    showMessage(err.message || "Unable to update profile.", true);
  } finally {
    isSaving = false;
    saveButton.disabled = !profileLoaded;
    saveButton.textContent = "Save Changes";
  }
}