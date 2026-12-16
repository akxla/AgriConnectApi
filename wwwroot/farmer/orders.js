document.addEventListener("DOMContentLoaded", () => {
  const user = requireFarmer();
  if (!user) return;

  document.getElementById("order-form").addEventListener("submit", handleConfirmOrder);
  loadRequestDropdown();
  loadOrders();
});

function getOrderTagClass(status) {
  const s = (status || "").toLowerCase();
  if (s === "cancelled") return "tag inactive";
  if (s === "dispatched") return "tag warning";
  return "tag";
}

async function loadRequestDropdown() {
  try {
    const list = (await sendRequest("/supply-requests", "GET")) || [];
    const select = document.getElementById("supplyRequestId");
    select.innerHTML = "";

    const openRequests = list.filter(
      r => r.status !== "Cancelled" && r.status !== "Rejected" && r.status !== "Fulfilled"
    );

    if (openRequests.length === 0) {
      const opt = document.createElement("option");
      opt.value = "";
      opt.textContent = "No open supply requests";
      select.appendChild(opt);
      return;
    }

    for (const r of openRequests) {
      const opt = document.createElement("option");
      opt.value = r.id;
      opt.textContent = `#${r.id} - ${r.itemName} (${r.quantity} ${r.unit})`;
      select.appendChild(opt);
    }
  } catch (err) {
    showMessage(err.message, true);
  }
}

async function handleConfirmOrder(event) {
  event.preventDefault();

  const requestIdVal = document.getElementById("supplyRequestId").value;
  if (!requestIdVal) {
    showMessage("Please select an open supply request first.", true);
    return;
  }

  const dto = {
    supplyRequestId: parseInt(requestIdVal, 10),
    quotationId: document.getElementById("quotationId").value.trim(),
    agreedAmount: parseFloat(document.getElementById("agreedAmount").value)
  };

  try {
    await sendRequest("/orders/confirm", "POST", dto);
    showMessage("Order confirmed.");
    document.getElementById("quotationId").value = "";
    document.getElementById("agreedAmount").value = "";
    loadRequestDropdown();
    loadOrders();
  } catch (err) {
    showMessage(err.message, true);
  }
}

async function loadOrders() {
  try {
    const list = (await sendRequest("/orders", "GET")) || [];
    const tbody = document.getElementById("ordersTable");
    tbody.innerHTML = "";

    if (list.length === 0) {
      tbody.innerHTML = `<tr><td colspan="6" class="muted">No orders confirmed yet.</td></tr>`;
      return;
    }

    for (const o of list) {
      const canCancel =
        o.status !== "Dispatched" && o.status !== "Delivered" && o.status !== "Cancelled";
      const row = document.createElement("tr");
      row.innerHTML = `
        <td>#${o.id}</td>
        <td>#${o.supplyRequestId}</td>
        <td>${o.quotationId}</td>
        <td>${o.agreedAmount}</td>
        <td><span class="${getOrderTagClass(o.status)}">${o.status}</span></td>
        <td>
          ${canCancel ? `<button type="button" class="btn btn-danger btn-sm" onclick="cancelOrder(${o.id})">Cancel</button>` : "-"}
        </td>
      `;
      tbody.appendChild(row);
    }
  } catch (err) {
    showMessage(err.message, true);
  }
}

async function cancelOrder(id) {
  try {
    await sendRequest("/orders/" + id + "/cancel", "PATCH");
    showMessage("Order cancelled.");
    loadOrders();
  } catch (err) {
    showMessage(err.message, true);
  }
}