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

function expireSession() {
  localStorage.removeItem("jwtToken");
  localStorage.removeItem("currentUser");
  window.location.href = "/index.html?expired=1";
}

function isTokenExpired(token) {
  try {
    const part = token.split(".")[1];
    if (!part) return true;
    const base64 = part.replace(/-/g, "+").replace(/_/g, "/");
    const payload = JSON.parse(atob(base64));
    if (!payload.exp) return false;
    return Date.now() / 1000 >= payload.exp - 10;
  } catch (_) {
    return true;
  }
}

function redirectByRole(role) {
  if (role === "Supplier") window.location.href = "/supplier/dashboard.html";
  else if (role === "Farmer") window.location.href = "/farmer/dashboard.html";
  else if (role === "Agricultural_Officer") window.location.href = "/officer/dashboard.html";
  else if (role === "Admin") window.location.href = "/admin/dashboard.html";
}

async function sendRequest(url, method = "GET", data = null) {
  const headers = { "Content-Type": "application/json" };
  const token = getToken();

  if (token) {
    if (isTokenExpired(token)) {
      expireSession();
      throw new Error("Session expired. Please log in again.");
    }
    headers["Authorization"] = "Bearer " + token;
  }

  const options = { method, headers };
  if (data !== null) {
    options.body = JSON.stringify(data);
  }

  const response = await fetch(API_BASE + url, options);

  if (response.status === 401 && url !== "/auth/login") {
    expireSession();
    throw new Error("Session expired. Please log in again.");
  }

  const text = await response.text();
  let result = null;
  if (text) {
    try {
      result = JSON.parse(text);
    } catch (_) {
      result = { message: text };
    }
  }

  if (!response.ok) {
    throw new Error((result && result.message) || `Request failed (${response.status}).`);
  }

  return result;
}

function showAlert(message, isError = false) {
  const box = document.getElementById("alertBox");
  if (!box) return;
  box.textContent = message;
  box.className = isError ? "alert error" : "alert";
  box.style.display = "block";
}