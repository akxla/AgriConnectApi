function renderNavbar() {
  const navEl = document.getElementById("navbar");
  if (!navEl) return;

  const isLoggedIn = Boolean(getToken());

  navEl.innerHTML = `
    <nav>
      <a href="index.html">Login</a> |
      <a href="register.html">Register</a> |
      <a href="user.html">User Lookup</a>
      ${isLoggedIn ? ' | <button type="button" id="navLogoutBtn">Logout</button>' : ""}
    </nav>
    <hr />
  `;

  const logoutBtn = document.getElementById("navLogoutBtn");
  if (logoutBtn) {
    logoutBtn.addEventListener("click", () => {
      clearToken();
      window.location.href = "index.html";
    });
  }
}

renderNavbar();