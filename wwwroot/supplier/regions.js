window.onload = function () {
  const user = getCurrentUser();
  if (!getToken() || !user || user.role !== "Supplier") {
    window.location.href = "/index.html";
    return;
  }

  loadMyScopes();
  loadAllRegions();
};

async function loadMyScopes() {
  try {
    const list = await sendRequest("/supplierregionscopes/scope", "GET");
    renderMyScopes(list || []);
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function searchMyScopes() {
  const phrase = document.getElementById("myScopeSearch").value.trim();
  try {
    const list = await sendRequest(
      "/supplierregionscopes/scope/search?searchphrase=" + encodeURIComponent(phrase),
      "GET"
    );
    renderMyScopes(list || []);
  } catch (err) {
    showAlert(err.message, true);
  }
}

function renderMyScopes(list) {
  const tbody = document.getElementById("myScopesTable");
  tbody.innerHTML = "";

  for (const r of list) {
    const row = document.createElement("tr");
    row.innerHTML = `
      <td>${r.regionName}</td>
      <td><button class="danger" onclick="removeScope(${r.regionID})">Remove</button></td>
    `;
    tbody.appendChild(row);
  }
}

async function addScope(regionId) {
  try {
    await sendRequest("/supplierregionscopes/scope/" + regionId, "POST");
    showAlert("Region added to your scope.");
    loadMyScopes();
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function removeScope(regionId) {
  try {
    await sendRequest("/supplierregionscopes/scope/" + regionId, "DELETE");
    showAlert("Region removed from your scope.");
    loadMyScopes();
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function loadAllRegions() {
  try {
    const list = await sendRequest("/supplierregionscopes/regions", "GET");
    renderAllRegions(list || []);
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function searchAllRegions() {
  const phrase = document.getElementById("allRegionSearch").value.trim();
  try {
    const list = await sendRequest(
      "/supplierregionscopes/regions/search?searchphrase=" + encodeURIComponent(phrase),
      "GET"
    );
    renderAllRegions(list || []);
  } catch (err) {
    showAlert(err.message, true);
  }
}

function renderAllRegions(list) {
  const tbody = document.getElementById("allRegionsTable");
  tbody.innerHTML = "";

  for (const r of list) {
    const row = document.createElement("tr");
    row.innerHTML = `
      <td>${r.regionName}</td>
      <td><button onclick="addScope(${r.regionID})">Add to My Scope</button></td>
    `;
    tbody.appendChild(row);
  }
}

async function createRegion() {
  const name = document.getElementById("newRegionName").value.trim();
  if (!name) return;

  try {
    await sendRequest("/supplierregionscopes/regions", "POST", name);
    document.getElementById("newRegionName").value = "";
    showAlert("New region created.");
    loadAllRegions();
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function checkAddressInScope() {
  const addr = document.getElementById("checkAddressInput").value.trim();
  if (!addr) return;

  try {
    const matched = await sendRequest(
      "/supplierregionscopes/scope/ismatching?address=" + encodeURIComponent(addr),
      "GET"
    );
    document.getElementById("addressMatchResult").textContent =
      matched ? "Address is IN your region scope." : "Address is OUT of your region scope.";
  } catch (err) {
    showAlert(err.message, true);
  }
}