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

function requireFarmer() {
  const user = getCurrentUser();
  if (!getToken() || !user || user.role !== "Farmer") {
    window.location.href = "/index.html";
    return null;
  }
  return user;
}

async function sendRequest(url, method = "GET", data = null) {
  const headers = {
    Accept: "application/json",
    "Content-Type": "application/json"
  };

  const token = getToken();
  if (token) {
    headers["Authorization"] = "Bearer " + token;
  }

  const options = { method, headers };
  if (data !== null) {
    options.body = JSON.stringify(data);
  }

  const response = await fetch(API_BASE + url, options);
  if (response.status === 204) return null;

  const text = await response.text();
  let result = {};
  try {
    result = text ? JSON.parse(text) : {};
  } catch {
    result = { message: text };
  }

  if (!response.ok) {
    let validationMsg = "";
    if (result.errors) {
      const firstKey = Object.keys(result.errors)[0];
      if (firstKey && result.errors[firstKey].length > 0) {
        validationMsg = result.errors[firstKey][0];
      }
    }

    throw new Error(
      result.message || validationMsg || result.detail || result.title || "Request failed."
    );
  }

  return result;
}

function showMessage(message, isError = false) {
  const box = document.getElementById("message");
  if (!box) return;
  box.textContent = message;
  box.className = isError ? "message error" : "message";
  box.hidden = false;
}