document.addEventListener("DOMContentLoaded", () => {
  const user = requireFarmer();
  if (!user) return;

  if (user.fullName) {
    document.getElementById("welcome").textContent = "Welcome, " + user.fullName;
  }

  loadProfile();
  loadSummary();
});

async function loadProfile() {
  try {
    const p = await sendRequest("/farmers/me", "GET");

    document.getElementById("welcome").textContent = "Welcome, " + p.fullName;
    document.getElementById("farmer-subtitle").textContent =
      [p.district, p.phoneNumber, p.email].filter(Boolean).join(" | ");

    const box = document.getElementById("profileBox");
    box.innerHTML = "";

    const fields = [
      ["Full Name", p.fullName],
      ["Email", p.email],
      ["Phone Number", p.phoneNumber],
      ["District", p.district],
      ["Address", p.address]
    ];

    fields.forEach(([label, value]) => {
      const item = document.createElement("p");
      const strong = document.createElement("strong");
      strong.textContent = label + ": ";
      item.appendChild(strong);
      item.appendChild(document.createTextNode(value || "N/A"));
      box.appendChild(item);
    });
  } catch (err) {
    showMessage(err.message, true);
  }
}

async function loadSummary() {
  try {
    const s = await sendRequest("/dashboard", "GET");
    document.getElementById("total-requests").textContent = s.totalSupplyRequests ?? 0;
    document.getElementById("pending-requests").textContent = s.pendingSupplyRequests ?? 0;
    document.getElementById("active-crops").textContent = s.activeCropListings ?? 0;
    document.getElementById("total-orders").textContent = s.totalOrders ?? 0;
    document.getElementById("delivered-orders").textContent = s.deliveredOrders ?? 0;
  } catch (err) {
    showMessage(err.message, true);
  }
}