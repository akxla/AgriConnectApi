const AUTH_API_URL = "/api/auth";

function saveToken(token) {
  localStorage.setItem("token", token);
}

function getToken() {
  return localStorage.getItem("token");
}

function clearToken() {
  localStorage.removeItem("token");
}

async function registerUser(payload) {
  const res = await fetch(`${AUTH_API_URL}/register`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(payload)
  });

  const text = await res.text();
  let data = text;
  try { data = JSON.parse(text); } catch {}

  if (!res.ok) {
    const msg = typeof data === "object" && data?.message ? data.message : `HTTP ${res.status}`;
    throw new Error(msg);
  }

  if (data?.token) {
    saveToken(data.token);
  }

  return data;
}

async function login(email, password) {
  const res = await fetch(`${AUTH_API_URL}/login`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ email, password })
  });

  if (!res.ok) {
    throw new Error(`Login failed (HTTP ${res.status})`);
  }

  const data = await res.json();
  if (!data.token) {
    throw new Error("No token returned from /api/auth/login");
  }

  saveToken(data.token);
  return data;
}

async function authFetch(url, options = {}) {
  const token = getToken();
  const headers = {
    ...(options.headers || {}),
    ...(token ? { Authorization: `Bearer ${token}` } : {})
  };

  const res = await fetch(url, { ...options, headers });
  if (res.status === 401) {
    throw new Error("Unauthorized (HTTP 401) - please log in first");
  }
  return res;
}