let myRequestsList = [];

document.addEventListener("DOMContentLoaded", () => {
  const user = requireFarmer();
  if (!user) return;

  document.getElementById("request-form").addEventListener("submit", handleSaveRequest);
  loadRequests();
});

function getRequestTagClass(status) {
  const s = (status || "").toLowerCase();
  if (s === "cancelled" || s === "rejected") return "tag inactive";
  if (s === "pending" || s === "partiallyfulfilled") return "tag warning";
  return "tag";
}

async function loadRequests() {
  try {
    myRequestsList = (await sendRequest("/supply-requests", "GET")) || [];
    renderRequests(myRequestsList);
  } catch (err) {
    showMessage(err.message, true);
  }
}

function renderRequests(list) {
  const tbody = document.getElementById("requestsTable");
  tbody.innerHTML = "";

  if (list.length === 0) {
    tbody.innerHTML = `<tr><td colspan="7" class="muted">No supply requests submitted yet.</td></tr>`;
    return;
  }

  for (const r of list) {
    const isPending = r.status === "Pending";
    const canCancel = r.status !== "Fulfilled" && r.status !== "Cancelled";
    const dateText = (r.preferredDate || "").split("T")[0];

    const row = document.createElement("tr");
    row.innerHTML = `
      <td>#${r.id}</td>
      <td>${r.itemName}</td>
      <td>${r.quantity} ${r.unit}</td>
      <td>${r.deliveryLocation}</td>
      <td>${dateText}</td>
      <td><span class="${getRequestTagClass(r.status)}">${r.status}</span></td>
      <td>
        ${
          isPending || canCancel
            ? `<div class="actions">
                 ${isPending ? `<button type="button" class="btn btn-secondary btn-sm" onclick="startEditRequest(${r.id})">Edit</button>` : ""}
                 ${canCancel ? `<button type="button" class="btn btn-danger btn-sm" onclick="cancelRequest(${r.id})">Cancel</button>` : ""}
               </div>`
            : "-"
        }
      </td>
    `;
    tbody.appendChild(row);
  }
}

function startEditRequest(id) {
  const r = myRequestsList.find(item => item.id === id);
  if (!r) return;

  document.getElementById("reqFormHeading").textContent = "Edit Supply Request #" + r.id;
  document.getElementById("editRequestId").value = r.id;
  document.getElementById("itemName").value = r.itemName;
  document.getElementById("quantity").value = r.quantity;
  document.getElementById("unit").value = r.unit;
  document.getElementById("deliveryLocation").value = r.deliveryLocation;
  document.getElementById("preferredDate").value = (r.preferredDate || "").split("T")[0];
  document.getElementById("save-request-btn").textContent = "Update Request";
  window.scrollTo({ top: 0, behavior: "smooth" });
}

function resetRequestForm() {
  document.getElementById("request-form").reset();
  document.getElementById("reqFormHeading").textContent = "Create Supply Request";
  document.getElementById("editRequestId").value = "";
  document.getElementById("save-request-btn").textContent = "Save Request";
}

async function handleSaveRequest(event) {
  event.preventDefault();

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
      showMessage("Supply request updated.");
    } else {
      await sendRequest("/supply-requests", "POST", dto);
      showMessage("Supply request submitted.");
    }
    resetRequestForm();
    loadRequests();
  } catch (err) {
    showMessage(err.message, true);
  }
}

async function cancelRequest(id) {
  try {
    await sendRequest("/supply-requests/" + id, "DELETE");
    showMessage("Supply request cancelled.");
    loadRequests();
  } catch (err) {
    showMessage(err.message, true);
  }
}