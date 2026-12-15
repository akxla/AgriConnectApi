window.onload = function () {
  const user = getCurrentUser();
  if (!getToken() || !user || user.role !== "Farmer") {
    window.location.href = "/index.html";
    return;
  }

  loadRequestDropdown();
  loadOrders();
};

async function loadRequestDropdown() {
  try {
    const list = (await sendRequest("/supply-requests", "GET")) || [];
    const select = document.getElementById("supplyRequestId");
    select.innerHTML = "";

    for (const r of list) {
      if (r.status === "Cancelled" || r.status === "Rejected" || r.status === "Fulfilled") continue;
      const opt = document.createElement("option");
      opt.value = r.id;
      opt.textContent = `#${r.id} - ${r.itemName} (${r.quantity} ${r.unit})`;
      select.appendChild(opt);
    }
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function confirmOrder() {
  const dto = {
    supplyRequestId: parseInt(document.getElementById("supplyRequestId").value, 10),
    quotationId: document.getElementById("quotationId").value.trim(),
    agreedAmount: parseFloat(document.getElementById("agreedAmount").value)
  };

  try {
    await sendRequest("/orders/confirm", "POST", dto);
    showAlert("Order confirmed.");
    document.getElementById("quotationId").value = "";
    document.getElementById("agreedAmount").value = "";
    loadRequestDropdown();
    loadOrders();
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function loadOrders() {
  try {
    const list = (await sendRequest("/orders", "GET")) || [];
    const tbody = document.getElementById("ordersTable");
    tbody.innerHTML = "";

    for (const o of list) {
      const canCancel = o.status !== "Dispatched" && o.status !== "Delivered" && o.status !== "Cancelled";
      const row = document.createElement("tr");
      row.innerHTML = `
        <td>${o.id}</td>
        <td>${o.supplyRequestId}</td>
        <td>${o.quotationId}</td>
        <td>${o.agreedAmount}</td>
        <td>${o.status}</td>
        <td>
          ${canCancel ? `<button class="danger" onclick="cancelOrder(${o.id})">Cancel</button>` : "-"}
        </td>
      `;
      tbody.appendChild(row);
    }
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function cancelOrder(id) {
  try {
    await sendRequest("/orders/" + id + "/cancel", "PATCH");
    showAlert("Order cancelled.");
    loadOrders();
  } catch (err) {
    showAlert(err.message, true);
  }
}
