
initializeOfficerLayout("profile", "My Profile");

const profileForm = document.getElementById("profile-form");
const saveButton = document.getElementById("save-profile");

let profileLoaded = false;
let isSaving = false;

// Display a message using the shared layout helper.
function displayProfileMessage(message, isError = false) {
    showMessage(message, isError);
}

// Load the currently authenticated Officer profile.
async function loadProfile() {
    profileLoaded = false;
    saveButton.disabled = true;

    try {
        const officer = await apiRequest(
            "/api/agricultureofficers/me"
        );

        document.getElementById("officer-id").textContent =
            officer.officerId ?? "N/A";

        document.getElementById("employee-number").textContent =
            officer.employeeNumber || "N/A";

        document.getElementById("full-name").value =
            officer.fullName || "";

        document.getElementById("specialization").value =
            officer.specialization || "";

        document.getElementById("district").value =
            officer.district || "";

        document.getElementById("office").value =
            officer.office || "";

        document.getElementById("contact-number").value =
            officer.contactNumber || "";

        profileLoaded = true;
        saveButton.disabled = false;

    } catch (error) {
        displayProfileMessage(
            error.message || "Unable to load Officer profile.",
            true
        );
    }
}

// Save changes to the Officer profile.
profileForm.addEventListener("submit", async function (event) {
    event.preventDefault();

    // Prevent saving before the profile has loaded.
    if (!profileLoaded || isSaving) {
        return;
    }

    const fullName = document
        .getElementById("full-name")
        .value
        .trim();

    // Validate Full Name.
    if (fullName.length === 0) {
        displayProfileMessage(
            "Full Name is required.",
            true
        );
        return;
    }

    if (fullName.length > 100) {
        displayProfileMessage(
            "Full Name cannot exceed 100 characters.",
            true
        );
        return;
    }

    // Prepare the profile update DTO.
    const data = {
        fullName: fullName,

        specialization:
            document.getElementById("specialization")
                .value.trim() || null,

        district:
            document.getElementById("district")
                .value.trim() || null,

        office:
            document.getElementById("office")
                .value.trim() || null,

        contactNumber:
            document.getElementById("contact-number")
                .value.trim() || null
    };

    isSaving = true;
    saveButton.disabled = true;
    saveButton.textContent = "Saving...";

    try {
        await apiRequest(
            "/api/agricultureofficers/me",
            {
                method: "PUT",
                body: JSON.stringify(data)
            }
        );

        displayProfileMessage(
            "Profile updated successfully."
        );

    } catch (error) {
        displayProfileMessage(
            error.message || "Unable to update Officer profile.",
            true
        );

    } finally {
        isSaving = false;
        saveButton.disabled = !profileLoaded;
        saveButton.textContent = "Save Changes";
    }
});

// Load profile information when the page opens.
loadProfile();
