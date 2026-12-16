let allCrops = [];

document.addEventListener("DOMContentLoaded", () => {
  const user = requireFarmer();
  if (!user) return;

  document.getElementById("cropSearch").addEventListener("input", searchCrops);
  loadCrops();
});

async function loadCrops() {
  try {
    allCrops = (await sendRequest("/crop-listings", "GET")) || [];
    renderCrops(allCrops);
  } catch (err) {
    showMessage(err.message, true);
  }
}

function searchCrops() {
  const phrase = document.getElementById("cropSearch").value.trim().toLowerCase();
  const filtered = allCrops.filter(c =>
    (c.cropName || "").toLowerCase().includes(phrase) ||
    (c.location || "").toLowerCase().includes(phrase)
  );
  renderCrops(filtered);
}

function resetSearch() {
  document.getElementById("cropSearch").value = "";
  renderCrops(allCrops);
}

function renderCrops(list) {
  const tbody = document.getElementById("cropTable");
  tbody.innerHTML = "";

  if (list.length === 0) {
    tbody.innerHTML = `<tr><td colspan="6" class="muted">No matching crop listings found.</td></tr>`;
    return;
  }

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