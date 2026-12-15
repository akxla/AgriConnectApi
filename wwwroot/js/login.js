window.onload = function () {
  const user = getCurrentUser();
  if (getToken() && user && user.role) {
    redirectByRole(user.role);
  }
};

async function loginUser() {
  const dto = {
    email: document.getElementById("loginEmail").value.trim(),
    password: document.getElementById("loginPassword").value
  };

  try {
    const res = await sendRequest("/auth/login", "POST", dto);
    saveSession(res.token, {
      firstName: res.firstName,
      lastName: res.lastName,
      email: res.email,
      role: res.role
    });
    redirectByRole(res.role);
  } catch (err) {
    showAlert(err.message, true);
  }
}