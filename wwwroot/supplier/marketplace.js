window.onload = function () {
  const user = getCurrentUser();
  if (!getToken() || !user || user.role !== "Supplier") {
    window.location.href = "/index.html";
    return;
  }

  loadCrops();
};

async function loadCrops() {
  try {
    const list = await sendRequest("/cropmarketplace", "GET");
    renderCrops(list || []);
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function searchCrops() {
  const phrase = document.getElementById("cropSearch").value.trim();
  try {
    const list = await sendRequest(
      "/cropmarketplace/search?searchPhrase=" + encodeURIComponent(phrase),
      "GET"
    );
    renderCrops(list || []);
  } catch (err) {
    showAlert(err.message, true);
  }
}

function renderCrops(list) {
  const tbody = document.getElementById("cropTable");
  tbody.innerHTML = "";

  for (const c of list) {
    const row = document.createElement("tr");
    row.innerHTML = `
      <td>${c.cropName}</td>
      <td>${c.quantity} ${c.unit}</td>
      <td>${c.pricePerUnit}</td>
      <td>${c.location}</td>
      <td>${c.description}</td>
      <td>${c.farmerPhoneNumber || "-"}</td>
    `;
    tbody.appendChild(row);
  }
}