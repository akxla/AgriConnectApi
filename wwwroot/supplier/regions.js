let currentTab = "all";
let allRegionsCache = [];
let myScopesCache = [];

window.onload = function () {
  const user = getCurrentUser();
  if (!getToken() || !user || user.role !== "Supplier") {
    window.location.href = "/index.html";
    return;
  }

  loadData();
};

async function loadData() {
  try {
    allRegionsCache = (await sendRequest("/supplierregionscopes/regions", "GET")) || [];
    myScopesCache = (await sendRequest("/supplierregionscopes/scope", "GET")) || [];
    renderCurrentTab();
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function searchRegions() {
  const phrase = document.getElementById("regionSearch").value.trim();
  try {
    if (!phrase) {
      await loadData();
      return;
    }
    allRegionsCache =
      (await sendRequest(
        "/supplierregionscopes/regions/search?searchphrase=" + encodeURIComponent(phrase),
        "GET"
      )) || [];
    myScopesCache =
      (await sendRequest(
        "/supplierregionscopes/scope/search?searchphrase=" + encodeURIComponent(phrase),
        "GET"
      )) || [];
    renderCurrentTab();
  } catch (err) {
    showAlert(err.message, true);
  }
}

function resetRegions() {
  document.getElementById("regionSearch").value = "";
  loadData();
}

function showTab(tab) {
  currentTab = tab;
  document.getElementById("btnTabAll").classList.toggle("active", tab === "all");
  document.getElementById("btnTabMine").classList.toggle("active", tab === "mine");
  renderCurrentTab();
}

function isInScope(regionId) {
  return myScopesCache.some((r) => r.regionID === regionId);
}

function renderCurrentTab() {
  const tbody = document.getElementById("regionsTableBody");
  tbody.innerHTML = "";

  const rows = currentTab === "all" ? allRegionsCache : myScopesCache;

  for (const r of rows) {
    const scoped = currentTab === "mine" || isInScope(r.regionID);
    const statusHtml = scoped
      ? `<span class="in-scope">in scope</span>`
      : `<span class="not-scope">not in scope</span>`;
    const actionHtml = scoped
      ? `<button class="danger" onclick="removeScope(${r.regionID})">Remove</button>`
      : `<button onclick="addScope(${r.regionID})">Add</button>`;

    const row = document.createElement("tr");
    row.innerHTML = `
      <td>${r.regionName}</td>
      <td>${statusHtml}</td>
      <td>${actionHtml}</td>
    `;
    tbody.appendChild(row);
  }
}

async function addScope(regionId) {
  try {
    await sendRequest("/supplierregionscopes/scope/" + regionId, "POST");
    showAlert("OK: Region added to your scope.");
    await loadData();
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function removeScope(regionId) {
  try {
    await sendRequest("/supplierregionscopes/scope/" + regionId, "DELETE");
    showAlert("OK: Region removed from your scope.");
    await loadData();
  } catch (err) {
    // If DELETE succeeded with empty body and only response.json() failed, still refresh
    if (err.message && err.message.includes("Unexpected end of JSON input")) {
      showAlert("OK: Region removed from your scope.");
      await loadData();
      return;
    }
    showAlert(err.message, true);
  }
}

async function createRegion() {
  const name = document.getElementById("newRegionName").value.trim();
  if (!name) return;

  try {
    await sendRequest("/supplierregionscopes/regions", "POST", name);
    document.getElementById("newRegionName").value = "";
    showAlert("OK: New region created.");
    await loadData();
  } catch (err) {
    showAlert(err.message, true);
  }
}