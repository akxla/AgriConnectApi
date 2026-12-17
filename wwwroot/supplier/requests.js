let allRequests = [];
let requestsCache = [];
let inventoryCache = [];

window.onload = function () {
  const user = getCurrentUser();
  if (!getToken() || !user || user.role !== "Supplier") {
    window.location.href = "/index.html";
    return;
  }

  loadInventoryList();
  loadRequests();
  loadQuotations();
};

async function loadInventoryList() {
  try {
    inventoryCache = (await sendRequest("/inventory/inventory", "GET")) || [];
    renderInventoryList();
  } catch (err) {
    showAlert(err.message, true);
  }
}

function renderInventoryList() {
  const tbody = document.getElementById("quoteInventoryTable");
  tbody.innerHTML = "";

  for (const item of inventoryCache) {
    const tr = document.createElement("tr");
    tr.innerHTML = `
      <td>${item.productName}</td>
      <td>${item.unitPrice}</td>
      <td>${item.freeStockQuantity}</td>
      <td><button onclick="selectInventoryItem(${item.productID})">Select</button></td>
    `;
    tbody.appendChild(tr);
  }
}

function selectInventoryItem(productId) {
  const item = inventoryCache.find((x) => x.productID === productId);
  if (!item) return;

  document.getElementById("selectedProductId").value = item.productID;
  document.getElementById("selectedItemBox").textContent = item.productName;
  document.getElementById("freeStockHint").textContent = item.freeStockQuantity;

  if (!document.getElementById("editQuotationId").value) {
    document.getElementById("quotePrice").value = item.unitPrice;
  }
}

async function loadRequests() {
  try {
    allRequests = (await sendRequest("/quotations/requests", "GET")) || [];
    requestsCache = allRequests;
    renderRequests(requestsCache);
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function searchRequests() {
  const phrase = document.getElementById("reqSearch").value.trim();
  if (!phrase) return loadRequests();

  try {
    requestsCache = (await sendRequest(
      "/quotations/requests/search?searchPhrase=" + encodeURIComponent(phrase),
      "GET"
    )) || [];
    renderRequests(requestsCache);
  } catch (err) {
    showAlert(err.message, true);
  }
}

function renderRequests(list) {
  const tbody = document.getElementById("requestsTable");
  tbody.innerHTML = "";

  for (const r of list) {
    const tr = document.createElement("tr");
    tr.innerHTML = `
      <td>${r.itemName}</td>
      <td>${r.requestedQuantity} ${r.unit}</td>
      <td>${r.deliveryLocation}</td>
      <td>${(r.preferredDate || "").split("T")[0]}</td>
      <td><button onclick="selectRequest(${r.supplyRequestID})">Select</button></td>
    `;
    tbody.appendChild(tr);
  }
}

function renderSelectedRequest(req) {
  document.getElementById("selectedRequestBox").innerHTML = req
    ? `<strong>${req.itemName}</strong><br />Qty: ${req.requestedQuantity} ${req.unit}<br />Location: ${req.deliveryLocation}<br />Date: ${(req.preferredDate || "").split("T")[0]}`
    : "No request selected.";
}

function selectRequest(requestId) {
  const req = allRequests.find((x) => x.supplyRequestID === requestId);
  if (!req) return;

  resetQuoteForm();
  document.getElementById("selectedRequestId").value = req.supplyRequestID;
  renderSelectedRequest(req);
}

async function startEditQuotation(q) {
  if (q.verificationStatus !== "Pending") return;

  document.getElementById("quoteFormHeading").textContent = "Edit Quotation";
  document.getElementById("editQuotationId").value = q.quotationID;
  document.getElementById("selectedRequestId").value = q.requestID;
  document.getElementById("selectedProductId").value = q.productID;

  let req = allRequests.find((x) => x.supplyRequestID === q.requestID);
  if (!req) {
    try {
      req = await sendRequest("/quotations/requests/" + q.requestID, "GET");
      if (req) allRequests.push(req);
    } catch {
      req = null;
    }
  }
  renderSelectedRequest(req);

  const item = inventoryCache.find((x) => x.productID === q.productID);
  document.getElementById("selectedItemBox").textContent = item ? item.productName : "";
  document.getElementById("freeStockHint").textContent = item ? item.freeStockQuantity : "-";

  document.getElementById("quotePrice").value = q.pricePerUnit;
  document.getElementById("quoteQty").value = q.stockQuantity;
  document.getElementById("quoteDate").value = (q.estimatedDate || "").split("T")[0];
}

function resetQuoteForm() {
  document.getElementById("quoteFormHeading").textContent = "Quotation";
  document.getElementById("editQuotationId").value = "";
  document.getElementById("selectedRequestId").value = "";
  document.getElementById("selectedProductId").value = "";
  document.getElementById("quotePrice").value = "";
  document.getElementById("quoteQty").value = "";
  document.getElementById("quoteDate").value = "";
  document.getElementById("freeStockHint").textContent = "-";
  document.getElementById("selectedItemBox").textContent = "No inventory item selected.";
  renderSelectedRequest(null);
}

async function saveQuotation() {
  const editId = document.getElementById("editQuotationId").value;
  const dto = {
    pricePerUnit: parseFloat(document.getElementById("quotePrice").value),
    stockQuantity: parseFloat(document.getElementById("quoteQty").value),
    estimatedDate: document.getElementById("quoteDate").value
  };

  try {
    if (editId) {
      await sendRequest("/quotations/" + editId, "PUT", dto);
      showAlert("OK: Quotation updated.");
    } else {
      const reqId = document.getElementById("selectedRequestId").value;
      const prodId = document.getElementById("selectedProductId").value;
      if (!reqId || !prodId) {
        showAlert("Select a supply request and an inventory item first.", true);
        return;
      }
      await sendRequest(`/quotations/requests/${reqId}/products/${prodId}`, "POST", dto);
      showAlert("OK: Quotation submitted.");
    }

    resetQuoteForm();
    loadQuotations();
    loadInventoryList();
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function deleteQuotation(quotationId) {
  try {
    await sendRequest("/quotations/" + quotationId, "DELETE");
    showAlert("OK: Quotation deleted.");
    loadQuotations();
    loadInventoryList();
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function loadQuotations() {
  const status = document.getElementById("quoteStatusFilter").value;
  const url = status
    ? "/quotations/quotations/status/" + encodeURIComponent(status)
    : "/quotations/quotations";

  try {
    const list = (await sendRequest(url, "GET")) || [];
    renderQuotations(list);
  } catch (err) {
    showAlert(err.message, true);
  }
}

function renderQuotations(list) {
  const tbody = document.getElementById("quotationsTable");
  tbody.innerHTML = "";

  for (const q of list) {
    const item = inventoryCache.find((x) => x.productID === q.productID);
    const isPending = q.verificationStatus === "Pending";

    const tr = document.createElement("tr");
    tr.innerHTML = `
      <td>${item ? item.productName : ""}</td>
      <td>${q.pricePerUnit}</td>
      <td>${q.stockQuantity}</td>
      <td>${(q.estimatedDate || "").split("T")[0]}</td>
      <td>${q.verificationStatus}</td>
      <td>${q.orderSelectionStatus}</td>
      <td>${isPending ? `
        <button onclick='startEditQuotation(${JSON.stringify(q)})'>Edit</button>
        <button class="danger" onclick="deleteQuotation(${q.quotationID})">Delete</button>
      ` : "-"}</td>
    `;
    tbody.appendChild(tr);
  }
}