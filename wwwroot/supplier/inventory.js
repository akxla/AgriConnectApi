window.onload = function () {
  const user = getCurrentUser();
  if (!getToken() || !user || user.role !== "Supplier") {
    window.location.href = "/index.html";
    return;
  }

  loadMyInventory();
  loadGlobalProducts();
};

// --- Personal Inventory ---

async function loadMyInventory() {
  try {
    const items = await sendRequest("/inventory/inventory", "GET");
    renderMyInventory(items);
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function searchMyInventory() {
  const phrase = document.getElementById("myInventorySearch").value.trim();
  try {
    const items = await sendRequest(
      "/inventory/inventory/search?searchPhrase=" + encodeURIComponent(phrase),
      "GET"
    );
    renderMyInventory(items);
  } catch (err) {
    showAlert(err.message, true);
  }
}

function renderMyInventory(items) {
  const tbody = document.getElementById("myInventoryTable");
  tbody.innerHTML = "";

  for (const item of items) {
    const row = document.createElement("tr");
    row.innerHTML = `
      <td>${item.productName}</td>
      <td>${item.category}</td>
      <td>${item.freeStockQuantity}</td>
      <td>${item.committedQuantity}</td>
      <td>${item.unitPrice}</td>
      <td>
        <input type="number" step="0.01" id="free-${item.productID}" value="${item.freeStockQuantity}" style="width:80px;" />
        <input type="number" step="0.01" id="price-${item.productID}" value="${item.unitPrice}" style="width:80px;" />
        <button onclick="updateInventoryItem(${item.productID})">Save</button>
      </td>
      <td>
        <button class="danger" onclick="removeInventoryItem(${item.productID})">Remove</button>
      </td>
    `;
    tbody.appendChild(row);
  }
}

async function addSelectedProductToInventory() {
  const productId = document.getElementById("selectedProductId").value;
  if (!productId) {
    showAlert("Select a product from Global Products first.", true);
    return;
  }

  const dto = {
    addingQuantity: parseFloat(document.getElementById("addFreeStock").value),
    price: parseFloat(document.getElementById("addUnitPrice").value)
  };

  try {
    await sendRequest("/inventory/items/" + productId, "POST", dto);
    showAlert("Added to your inventory.");
    document.getElementById("addFreeStock").value = "";
    document.getElementById("addUnitPrice").value = "";
    loadMyInventory();
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function updateInventoryItem(productId) {
  const dto = {
    freeStockQuantity: parseFloat(document.getElementById("free-" + productId).value),
    price: parseFloat(document.getElementById("price-" + productId).value)
  };

  try {
    await sendRequest("/inventory/items/" + productId, "PUT", dto);
    showAlert("Inventory updated.");
    loadMyInventory();
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function removeInventoryItem(productId) {
  try {
    await sendRequest("/inventory/items/" + productId, "DELETE");
    showAlert("Removed from inventory.");
    loadMyInventory();
  } catch (err) {
    showAlert(err.message, true);
  }
}

// --- Global Products ---

async function loadGlobalProducts() {
  try {
    const products = await sendRequest("/inventory/products", "GET");
    renderGlobalProducts(products);
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function searchGlobalProducts() {
  const phrase = document.getElementById("globalProductSearch").value.trim();
  try {
    const products = await sendRequest(
      "/inventory/products/search?searchPhrase=" + encodeURIComponent(phrase),
      "GET"
    );
    renderGlobalProducts(products);
  } catch (err) {
    showAlert(err.message, true);
  }
}

function renderGlobalProducts(products) {
  const tbody = document.getElementById("globalProductsTable");
  tbody.innerHTML = "";

  for (const p of products) {
    const row = document.createElement("tr");
    row.innerHTML = `
      <td>${p.productName}</td>
      <td>${p.category}</td>
      <td>${p.unit}</td>
      <td>${p.description}</td>
      <td><button onclick="selectProduct(${p.productID}, '${p.productName}')">Select</button></td>
    `;
    tbody.appendChild(row);
  }
}

function selectProduct(productId, productName) {
  document.getElementById("selectedProductId").value = productId;
  document.getElementById("selectedProductText").textContent =
    "Selected product: " + productName;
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
    showAlert("Created product: " + created.productName);
    document.getElementById("newProdName").value = "";
    document.getElementById("newProdUnit").value = "";
    document.getElementById("newProdDesc").value = "";
    loadGlobalProducts();
    selectProduct(created.productID, created.productName);
  } catch (err) {
    showAlert(err.message, true);
  }
}