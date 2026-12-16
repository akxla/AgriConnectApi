const API_BASE = "/api";

function getToken() {
    return localStorage.getItem("jwtToken");
}

function saveSession(token, user) {
    localStorage.setItem("jwtToken", token);
    localStorage.setItem("currentUser", JSON.stringify(user));
}

function getCurrentUser() {
    try {
        return JSON.parse(localStorage.getItem("currentUser") || "null");
    } catch {
        return null;
    }
}

function logout() {
    localStorage.removeItem("jwtToken");
    localStorage.removeItem("currentUser");
    window.location.href = "/index.html";
}

function redirectByRole(role) {
    const destinations = {
        Admin: "/frontend/admin/dashboard.html",
        Agricultural_Officer: "/frontend/officer/dashboard.html",
        Farmer: "/farmer/dashboard.html",
        Supplier: "/supplier/inventory.html"
    };

    const destination = destinations[role];

    if (!destination) {
        showAlert("Your account role is not recognized.", true);
        return;
    }

    window.location.href = destination;
}

async function sendRequest(url, method = "GET", data = null) {
    const headers = { "Content-Type": "application/json" };
    const token = getToken();

    if (token) headers.Authorization = "Bearer " + token;

    const options = { method, headers };

    if (data !== null) options.body = JSON.stringify(data);

    const response = await fetch(API_BASE + url, options);
    const result = await response.json().catch(() => ({}));

    if (!response.ok) {
        throw new Error(result.message || result.title || "Request failed.");
    }

    return result;
}

function showAlert(message, isError = false) {
    const box = document.getElementById("alertBox");

    if (!box) {
        alert(message);
        return;
    }

    box.textContent = message;
    box.className = isError ? "alert error" : "alert";
    box.style.display = "block";
}
