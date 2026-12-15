window.onload = function () {
  const user = getCurrentUser();
  if (!getToken() || !user || user.role !== "Supplier") {
    window.location.href = "/index.html";
    return;
  }

  loadProfile(user);
  loadSummary();
  loadNotifications();
};

function loadProfile(user) {
  document.getElementById("profileBox").innerHTML = `
    <p><strong>Name:</strong> ${user.firstName} ${user.lastName}</p>
    <p><strong>Email:</strong> ${user.email}</p>
    <p><strong>Role:</strong> ${user.role}</p>
  `;
}

async function loadSummary() {
  try {
    const s = await sendRequest("/supplierdashboard/summary", "GET");
    document.getElementById("summaryBox").innerHTML = `
      <p>Pending Quotations: <strong>${s.pendingQuotationCount}</strong></p>
      <p>Approved Quotations: <strong>${s.approvedQuotationCount}</strong></p>
      <p>Rejected Quotations: <strong>${s.rejectedQuotationCount}</strong></p>
      <p>Active Orders: <strong>${s.activeOrdersCount}</strong></p>
      <p>Completed Orders: <strong>${s.completedOrdersCount}</strong></p>
    `;
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function loadNotifications() {
  try {
    const n = await sendRequest("/supplierdashboard/notifications", "GET");
    document.getElementById("notificationsBox").innerHTML = `
      <p>Available Supply Requests: <strong>${n.availableRequestCount}</strong></p>
      <p>Approved Quotations: <strong>${n.approvedQuotationCount}</strong></p>
      <p>Rejected Quotations: <strong>${n.rejectedQuotationCount}</strong></p>
      <p>New Orders: <strong>${n.newOrderCount}</strong></p>
    `;
  } catch (err) {
    showAlert(err.message, true);
  }
}