window.onload = function () {
  const user = getCurrentUser();
  if (!getToken() || !user || user.role !== "Farmer") {
    window.location.href = "/index.html";
    return;
  }

  loadProfile();
  loadSummary();
};

async function loadProfile() {
  try {
    const p = await sendRequest("/farmers/me", "GET");
    document.getElementById("profileBox").innerHTML = `
      <p><strong>Name:</strong> ${p.fullName}</p>
      <p><strong>Email:</strong> ${p.email}</p>
      <p><strong>Phone:</strong> ${p.phoneNumber}</p>
      <p><strong>District:</strong> ${p.district}</p>
      <p><strong>Address:</strong> ${p.address}</p>
    `;
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function loadSummary() {
  try {
    const s = await sendRequest("/dashboard", "GET");
    document.getElementById("summaryBox").innerHTML = `
      <p>Total Supply Requests: <strong>${s.totalSupplyRequests}</strong></p>
      <p>Pending Supply Requests: <strong>${s.pendingSupplyRequests}</strong></p>
      <p>Active Crop Listings: <strong>${s.activeCropListings}</strong></p>
      <p>Total Orders: <strong>${s.totalOrders}</strong></p>
      <p>Delivered Orders: <strong>${s.deliveredOrders}</strong></p>
    `;
  } catch (err) {
    showAlert(err.message, true);
  }
}
