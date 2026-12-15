document.addEventListener("DOMContentLoaded", () => {
  const user = getCurrentUser();
  if (getToken() && user && user.role === "Farmer") {
    window.location.href = "/farmer/dashboard.html";
    return;
  }

  const form = document.getElementById("login-form");
  const btn = document.getElementById("login-btn");

  form.addEventListener("submit", async (event) => {
    event.preventDefault();

    const dto = {
      email: document.getElementById("loginEmail").value.trim(),
      password: document.getElementById("loginPassword").value
    };

    btn.disabled = true;
    btn.textContent = "Logging in...";

    try {
      const res = await sendRequest("/auth/login", "POST", dto);
      saveSession(res.token, {
        userId: res.userId,
        fullName: res.fullName,
        email: res.email,
        role: res.role
      });
      window.location.href = "/farmer/dashboard.html";
    } catch (err) {
      showMessage(err.message, true);
    } finally {
      btn.disabled = false;
      btn.textContent = "Log in";
    }
  });
});