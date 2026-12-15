const API_BASE = "/api";

function getToken() {
  return localStorage.getItem("jwtToken");
}

function saveSession(token, user) {
  localStorage.setItem("jwtToken", token);
  localStorage.setItem("currentUser", JSON.stringify(user));
}

function getCurrentUser() {
  const raw = localStorage.getItem("currentUser");
  return raw ? JSON.parse(raw) : null;
}

function logout() {
  localStorage.removeItem("jwtToken");
  localStorage.removeItem("currentUser");
  window.location.href = "/index.html";
}

function redirectByRole(role) {
  if (role === "Supplier") window.location.href = "/supplier/inventory.html";
  else if (role === "Farmer") window.location.href = "/farmer/dashboard.html";
  else if (role === "Agricultural_Officer") window.location.href = "/officer/dashboard.html";
  else if (role === "Admin") window.location.href = "/admin/dashboard.html";
}

async function sendRequest(url, method = "GET", data = null) {
  const headers = { "Content-Type": "application/json" };
  const token = getToken();

  if (token) {
    headers["Authorization"] = "Bearer " + token;
  }

  const options = { method, headers };
  if (data !== null) {
    options.body = JSON.stringify(data);
  }

  const response = await fetch(API_BASE + url, options);
  const result = await response.json();

  if (!response.ok) {
    throw new Error(result.message || "Request failed.");
  }

  return result;
}

function showAlert(message, isError = false) {
  const box = document.getElementById("alertBox");
  box.textContent = message;
  box.className = isError ? "alert error" : "alert";
  box.style.display = "block";
}