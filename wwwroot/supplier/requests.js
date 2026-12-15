window.onload = function () {
  const user = getCurrentUser();
  if (!getToken() || !user || user.role !== "Supplier") {
    window.location.href = "/index.html";
    return;
  }

  loadInventoryDropdown();
  loadRequests();
  loadQuotations();
};

async function loadInventoryDropdown() {
  try {
    const items = await sendRequest("/inventory/inventory", "GET");
    const select = document.getElementById("quoteProductId");
    select.innerHTML = "";

    for (const item of (items || [])) {
      const opt = document.createElement("option");
      opt.value = item.productID;
      opt.textContent = `${item.productName} (Free: ${item.freeStockQuantity})`;
      select.appendChild(opt);
    }
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function loadRequests() {
  try {
    const list = await sendRequest("/quotations/requests", "GET");
    renderRequests(list || []);
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function searchRequests() {
  const phrase = document.getElementById("reqSearch").value.trim();
  try {
    const list = await sendRequest(
      "/quotations/requests/search?searchPhrase=" + encodeURIComponent(phrase),
      "GET"
    );
    renderRequests(list || []);
  } catch (err) {
    showAlert(err.message, true);
  }
}

function renderRequests(list) {
  const tbody = document.getElementById("requestsTable");
  tbody.innerHTML = "";

  for (const r of list) {
    const row = document.createElement("tr");
    row.innerHTML = `
      <td>${r.itemName}</td>
      <td>${r.requestedQuantity} ${r.unit}</td>
      <td>${r.deliveryLocation}</td>
      <td>${(r.preferredDate || "").split("T")[0]}</td>
      <td><button onclick="selectRequest(${r.supplyRequestID}, '${r.itemName}')">Select</button></td>
    `;
    tbody.appendChild(row);
  }
}

function selectRequest(requestId, itemName) {
  resetQuoteForm();
  document.getElementById("selectedRequestId").value = requestId;
  document.getElementById("selectedReqLabel").textContent =
    "Selected Request: #" + requestId + " (" + itemName + ")";
}

function startEditQuotation(q) {
  document.getElementById("quoteFormHeading").textContent = "Edit Pending Quotation #" + q.quotationID;
  document.getElementById("editQuotationId").value = q.quotationID;
  document.getElementById("selectedRequestId").value = q.requestID;
  document.getElementById("selectedReqLabel").textContent = "Editing Request #" + q.requestID;
  document.getElementById("quoteProductId").value = q.productID;
  document.getElementById("quoteProductId").disabled = true;
  document.getElementById("quotePrice").value = q.pricePerUnit;
  document.getElementById("quoteQty").value = q.stockQuantity;
  document.getElementById("quoteDate").value = (q.estimatedDate || "").split("T")[0];
}

function resetQuoteForm() {
  document.getElementById("quoteFormHeading").textContent = "Make a Quotation";
  document.getElementById("editQuotationId").value = "";
  document.getElementById("selectedRequestId").value = "";
  document.getElementById("selectedReqLabel").textContent =
    "Selected Request: None (click Select on a request above)";
  document.getElementById("quoteProductId").disabled = false;
  document.getElementById("quotePrice").value = "";
  document.getElementById("quoteQty").value = "";
  document.getElementById("quoteDate").value = "";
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
      showAlert("Quotation updated.");
    } else {
      const reqId = document.getElementById("selectedRequestId").value;
      const prodId = document.getElementById("quoteProductId").value;
      if (!reqId) {
        showAlert("Select a supply request first.", true);
        return;
      }
      await sendRequest(`/quotations/requests/${reqId}/products/${prodId}`, "POST", dto);
      showAlert("Quotation submitted.");
    }

    resetQuoteForm();
    loadQuotations();
    loadInventoryDropdown();
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function deleteQuotation(quotationId) {
  try {
    await sendRequest("/quotations/" + quotationId, "DELETE");
    showAlert("Quotation deleted.");
    loadQuotations();
    loadInventoryDropdown();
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
    const list = await sendRequest(url, "GET");
    renderQuotations(list || []);
  } catch (err) {
    showAlert(err.message, true);
  }
}

function renderQuotations(list) {
  const tbody = document.getElementById("quotationsTable");
  tbody.innerHTML = "";

  for (const q of list) {
    const canEdit = q.verificationStatus === "Pending";
    const row = document.createElement("tr");
    row.innerHTML = `
      <td>${q.quotationID}</td>
      <td>${q.requestID}</td>
      <td>${q.productID}</td>
      <td>${q.pricePerUnit}</td>
      <td>${q.stockQuantity}</td>
      <td>${(q.estimatedDate || "").split("T")[0]}</td>
      <td>${q.verificationStatus}</td>
      <td>${q.orderSelectionStatus}</td>
      <td>${canEdit ? `
        <button onclick='startEditQuotation(${JSON.stringify(q)})'>Edit</button>
        <button class="danger" onclick="deleteQuotation(${q.quotationID})">Delete</button>
      ` : "-"}</td>
    `;
    tbody.appendChild(row);
  }
}