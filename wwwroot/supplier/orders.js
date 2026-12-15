window.onload = function () {
  const user = getCurrentUser();
  if (!getToken() || !user || user.role !== "Supplier") {
    window.location.href = "/index.html";
    return;
  }

  loadOrders();
};

async function loadOrders() {
  const status = document.getElementById("orderStatusFilter").value;
  const url = status
    ? "/supplierorders/status/" + encodeURIComponent(status)
    : "/supplierorders";

  try {
    const list = await sendRequest(url, "GET");
    renderOrders(list || []);
  } catch (err) {
    showAlert(err.message, true);
  }
}

function renderOrders(list) {
  const tbody = document.getElementById("ordersTable");
  tbody.innerHTML = "";

  for (const o of list) {
    const row = document.createElement("tr");
    row.innerHTML = `
      <td>${o.orderId}</td>
      <td>${o.productName}</td>
      <td>${o.orderedQuantity}</td>
      <td>${o.pricePerUnit}</td>
      <td>${o.deliveryLocation}</td>
      <td>${o.orderStatus}</td>
      <td>
        <select id="status-${o.orderId}">
          <option value="Confirmed" ${o.orderStatus === "Confirmed" ? "selected" : ""}>Confirmed</option>
          <option value="In Transit" ${o.orderStatus === "In Transit" ? "selected" : ""}>In Transit</option>
          <option value="Delivered" ${o.orderStatus === "Delivered" ? "selected" : ""}>Delivered</option>
          <option value="Completed" ${o.orderStatus === "Completed" ? "selected" : ""}>Completed</option>
        </select>
        <button onclick="updateOrderStatus(${o.orderId})">Update</button>
      </td>
    `;
    tbody.appendChild(row);
  }
}

async function updateOrderStatus(orderId) {
  const newStatus = document.getElementById("status-" + orderId).value;

  try {
    await sendRequest("/supplierorders/" + orderId + "/status", "PUT", newStatus);
    showAlert("Order status updated.");
    loadOrders();
  } catch (err) {
    showAlert(err.message, true);
  }
}