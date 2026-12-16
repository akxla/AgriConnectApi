const EXPECTED_ROLE = "Agricultural_Officer";

window.onload = async function () {
  const sessionUser = getCurrentUser();
  if (!getToken() || !sessionUser || sessionUser.role !== EXPECTED_ROLE) {
    window.location.href = "/index.html";
    return;
  }

  await loadProfile(sessionUser);
};

async function loadProfile(fallbackUser) {
  let profile = fallbackUser;
  try {
    if (fallbackUser.userId) {
      profile = await sendRequest("/auth/user/" + fallbackUser.userId, "GET");
    }
  } catch (_) {
    // Keep session info if profile endpoint isn't needed or returns nothing extra
  }

  document.getElementById("profileBox").innerHTML = `
    <p><strong>Name:</strong> ${profile.firstName || ""} ${profile.lastName || ""}</p>
    <p><strong>Email:</strong> ${profile.email || ""}</p>
    <p><strong>Role:</strong> ${profile.role || EXPECTED_ROLE}</p>
  `;
}