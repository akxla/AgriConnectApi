window.onload = function () {
  const user = getCurrentUser();
  if (!getToken() || !user || user.role !== "Farmer") {
    window.location.href = "/index.html";
    return;
  }

  loadRequests();
};

async function loadRequests() {
  try {
    const list = await sendRequest("/supply-requests", "GET");
    renderRequests(list || []);
  } catch (err) {
    showAlert(err.message, true);
  }
}

function renderRequests(list) {
  const tbody = document.getElementById("requestsTable");
  tbody.innerHTML = "";

  for (const r of list) {
    const isPending = r.status === "Pending";
    const canCancel = r.status !== "Fulfilled" && r.status !== "Cancelled";
    const row = document.createElement("tr");
    row.innerHTML = `
      <td>${r.id}</td>
      <td>${r.itemName}</td>
      <td>${r.quantity} ${r.unit}</td>
      <td>${r.deliveryLocation}</td>
      <td>${r.preferredDate}</td>
      <td>${r.status}</td>
      <td>
        ${isPending ? `<button onclick='startEditRequest(${JSON.stringify(r)})'>Edit</button>` : ""}
        ${canCancel ? `<button class="danger" onclick="cancelRequest(${r.id})">Cancel</button>` : "-"}
      </td>
    `;
    tbody.appendChild(row);
  }
}

function startEditRequest(r) {
  document.getElementById("reqFormHeading").textContent = "Edit Supply Request #" + r.id;
  document.getElementById("editRequestId").value = r.id;
  document.getElementById("itemName").value = r.itemName;
  document.getElementById("quantity").value = r.quantity;
  document.getElementById("unit").value = r.unit;
  document.getElementById("deliveryLocation").value = r.deliveryLocation;
  document.getElementById("preferredDate").value = r.preferredDate;
}

function resetRequestForm() {
  document.getElementById("reqFormHeading").textContent = "Create Supply Request";
  document.getElementById("editRequestId").value = "";
  document.getElementById("itemName").value = "";
  document.getElementById("quantity").value = "";
  document.getElementById("unit").value = "";
  document.getElementById("deliveryLocation").value = "";
  document.getElementById("preferredDate").value = "";
}

async function saveRequest() {
  const editId = document.getElementById("editRequestId").value;
  const dto = {
    itemName: document.getElementById("itemName").value.trim(),
    quantity: parseFloat(document.getElementById("quantity").value),
    unit: document.getElementById("unit").value.trim(),
    deliveryLocation: document.getElementById("deliveryLocation").value.trim(),
    preferredDate: document.getElementById("preferredDate").value
  };

  try {
    if (editId) {
      await sendRequest("/supply-requests/" + editId, "PUT", dto);
      showAlert("Supply request updated.");
    } else {
      await sendRequest("/supply-requests", "POST", dto);
      showAlert("Supply request submitted.");
    }
    resetRequestForm();
    loadRequests();
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function cancelRequest(id) {
  try {
    await sendRequest("/supply-requests/" + id, "DELETE");
    showAlert("Supply request cancelled.");
    loadRequests();
  } catch (err) {
    showAlert(err.message, true);
  }
}
