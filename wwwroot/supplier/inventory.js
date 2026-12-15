let currentTab = "all";
let productsCache = [];
let inventoryCache = [];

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
    productsCache = await sendRequest("/inventory/products", "GET");
    inventoryCache = await sendRequest("/inventory/inventory", "GET");
    renderCurrentTab();
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function searchProducts() {
  const phrase = document.getElementById("productSearch").value.trim();
  try {
    if (!phrase) {
      await loadData();
      return;
    }
    productsCache = await sendRequest(
      "/inventory/products/search?searchPhrase=" + encodeURIComponent(phrase),
      "GET"
    );
    inventoryCache = await sendRequest(
      "/inventory/inventory/search?searchPhrase=" + encodeURIComponent(phrase),
      "GET"
    );
    renderCurrentTab();
  } catch (err) {
    showAlert(err.message, true);
  }
}

function resetProducts() {
  document.getElementById("productSearch").value = "";
  loadData();
}

function showTab(tab) {
  currentTab = tab;
  document.getElementById("btnTabAll").classList.toggle("active", tab === "all");
  document.getElementById("btnTabMine").classList.toggle("active", tab === "mine");
  renderCurrentTab();
}

function renderCurrentTab() {
  const thead = document.getElementById("productsTableHead");
  const tbody = document.getElementById("productsTableBody");
  tbody.innerHTML = "";

  if (currentTab === "all") {
    thead.innerHTML = `
      <tr>
        <th>Product</th>
        <th>Status</th>
        <th>Action</th>
      </tr>
    `;

    for (const p of productsCache) {
      const inv = inventoryCache.find((x) => x.productID === p.productID);
      const statusText = inv
        ? `<span class="in-inv">in inventory</span>`
        : `<span class="not-inv">Not inventory</span>`;

      const row = document.createElement("tr");
      row.innerHTML = `
        <td>${p.productName}</td>
        <td>${statusText}</td>
        <td><button onclick="viewItem(${p.productID})">View</button></td>
      `;
      tbody.appendChild(row);
    }
  } else {
    thead.innerHTML = `
      <tr>
        <th>Product</th>
        <th>Price</th>
        <th>Free</th>
        <th>Committed</th>
        <th>Action</th>
      </tr>
    `;

    for (const inv of inventoryCache) {
      const row = document.createElement("tr");
      row.innerHTML = `
        <td>${inv.productName}</td>
        <td>${inv.unitPrice}</td>
        <td>${inv.freeStockQuantity}</td>
        <td>${inv.committedQuantity}</td>
        <td><button onclick="viewItem(${inv.productID})">View</button></td>
      `;
      tbody.appendChild(row);
    }
  }
}

function viewItem(productId) {
  document.getElementById("selectedProductId").value = productId;
  document.getElementById("actionHint").style.display = "none";

  const prod = productsCache.find((p) => p.productID === productId);
  const inv = inventoryCache.find((x) => x.productID === productId);

  document.getElementById("detailName").textContent = prod
    ? prod.productName
    : inv
    ? inv.productName
    : "";
  document.getElementById("detailDesc").textContent = prod ? prod.description : "";
  document.getElementById("detailCategory").textContent = prod
    ? prod.category
    : inv
    ? inv.category
    : "-";
  document.getElementById("detailUnit").textContent = prod ? prod.unit : "-";

  if (inv) {
    document.getElementById("addActionBox").style.display = "none";
    document.getElementById("updateActionBox").style.display = "flex";
    document.getElementById("updPrice").value = inv.unitPrice;
    document.getElementById("updFreeQty").value = inv.freeStockQuantity;
    document.getElementById("updCommittedQty").textContent = inv.committedQuantity;
  } else {
    document.getElementById("updateActionBox").style.display = "none";
    document.getElementById("addActionBox").style.display = "flex";
    document.getElementById("addPrice").value = "";
    document.getElementById("addFreeQty").value = "";
    document.getElementById("addCommittedQty").textContent = "0";
  }
}

async function addSelectedProductToInventory() {
  const productId = document.getElementById("selectedProductId").value;
  if (!productId) {
    showAlert("Select a product first.", true);
    return;
  }

  const dto = {
    price: parseFloat(document.getElementById("addPrice").value),
    addingQuantity: parseFloat(document.getElementById("addFreeQty").value)
  };

  try {
    await sendRequest("/inventory/items/" + productId, "POST", dto);
    showAlert("OK: Added to your inventory.");
    await loadData();
    viewItem(parseInt(productId, 10));
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function updateSelectedInventoryItem() {
  const productId = document.getElementById("selectedProductId").value;
  if (!productId) return;

  const dto = {
    price: parseFloat(document.getElementById("updPrice").value),
    freeStockQuantity: parseFloat(document.getElementById("updFreeQty").value)
  };

  try {
    await sendRequest("/inventory/items/" + productId, "PUT", dto);
    showAlert("OK: Inventory updated.");
    await loadData();
    viewItem(parseInt(productId, 10));
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function removeSelectedInventoryItem() {
  const productId = document.getElementById("selectedProductId").value;
  if (!productId) return;

  try {
    await sendRequest("/inventory/items/" + productId, "DELETE");
    showAlert("OK: Removed from inventory.");
    await loadData();
    viewItem(parseInt(productId, 10));
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function createGlobalProduct() {
  const dto = {
    productName: document.getElementById("newProdName").value.trim(),
    category: document.getElementById("newProdCategory").value,
    unit: document.getElementById("newProdUnit").value.trim(),
    description: document.getElementById("newProdDesc").value.trim()
  };

  try {
    const created = await sendRequest("/inventory/products", "POST", dto);
    showAlert("OK: Created product: " + created.productName);
    document.getElementById("newProdName").value = "";
    document.getElementById("newProdUnit").value = "";
    document.getElementById("newProdDesc").value = "";
    await loadData();
    viewItem(created.productID);
  } catch (err) {
    showAlert(err.message, true);
  }
}