let allCrops = [];

window.onload = function () {
  const user = getCurrentUser();
  if (!getToken() || !user || user.role !== "Farmer") {
    window.location.href = "/index.html";
    return;
  }

  loadCrops();
};

async function loadCrops() {
  try {
    allCrops = (await sendRequest("/crop-listings", "GET")) || [];
    renderCrops(allCrops);
  } catch (err) {
    showAlert(err.message, true);
  }
}

function searchCrops() {
  const phrase = document.getElementById("cropSearch").value.trim().toLowerCase();
  const filtered = allCrops.filter(c =>
    c.cropName.toLowerCase().includes(phrase) ||
    c.location.toLowerCase().includes(phrase)
  );
  renderCrops(filtered);
}

function renderCrops(list) {
  const tbody = document.getElementById("cropTable");
  tbody.innerHTML = "";

  for (const c of list) {
    const row = document.createElement("tr");
    row.innerHTML = `
      <td>${c.cropName}</td>
      <td>${c.farmerName}</td>
      <td>${c.quantity} ${c.unit}</td>
      <td>${c.pricePerUnit}</td>
      <td>${c.location}</td>
      <td>${c.description || "-"}</td>
    `;
    tbody.appendChild(row);
  }
}
