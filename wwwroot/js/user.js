const userIdInput = document.getElementById("userIdInput");
const loadUserBtn = document.getElementById("loadUserBtn");
const resultEl = document.getElementById("result");

async function fetchUserById(userId) {
  try {
    const res = await authFetch(`${AUTH_API_URL}/user/${encodeURIComponent(userId)}`);
    const data = await res.json();

    if (!res.ok) {
      resultEl.textContent = `HTTP ${res.status}:\n${JSON.stringify(data, null, 2)}`;
      return;
    }

    resultEl.textContent = JSON.stringify(data, null, 2);
  } catch (err) {
    resultEl.textContent = err.message;
  }
}

loadUserBtn.addEventListener("click", () => {
  const id = userIdInput.value.trim();
  if (!id) {
    resultEl.textContent = "Please enter a numeric User ID.";
    return;
  }
  fetchUserById(id);
});