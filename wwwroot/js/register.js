document.addEventListener("DOMContentLoaded", () => {
  const form = document.getElementById("register-form");
  const btn = document.getElementById("register-btn");

  form.addEventListener("submit", async (event) => {
    event.preventDefault();

    const dto = {
      fullName: document.getElementById("fullName").value.trim(),
      email: document.getElementById("email").value.trim(),
      phoneNumber: document.getElementById("phoneNumber").value.trim(),
      address: document.getElementById("address").value.trim(),
      district: document.getElementById("district").value.trim(),
      role: "Farmer",
      password: document.getElementById("password").value
    };

    btn.disabled = true;
    btn.textContent = "Registering...";

    try {
      await sendRequest("/auth/register", "POST", dto);
      showMessage("Registered successfully. You can now log in.");
      form.reset();
    } catch (err) {
      showMessage(err.message, true);
    } finally {
      btn.disabled = false;
      btn.textContent = "Register";
    }
  });
});