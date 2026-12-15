window.onload = function () {
  const user = getCurrentUser();
  if (!getToken() || !user || user.role !== "Farmer") {
    window.location.href = "/index.html";
    return;
  }

  loadMyCrops();
};

async function loadMyCrops() {
  try {
    const list = await sendRequest("/crop-listings/mine", "GET");
    renderMyCrops(list || []);
  } catch (err) {
    showAlert(err.message, true);
  }
}

function renderMyCrops(list) {
  const tbody = document.getElementById("myCropsTable");
  tbody.innerHTML = "";

  for (const c of list) {
    const isSold = c.status === "Sold";
    const row = document.createElement("tr");
    row.innerHTML = `
      <td>${c.cropName}</td>
      <td>${c.quantity} ${c.unit}</td>
      <td>${c.pricePerUnit}</td>
      <td>${c.location}</td>
      <td>${c.status}</td>
      <td>
        <select id="crop-status-${c.id}">
          <option value="Available" ${c.status === "Available" ? "selected" : ""}>Available</option>
          <option value="Sold" ${c.status === "Sold" ? "selected" : ""}>Sold</option>
          <option value="Unavailable" ${c.status === "Unavailable" ? "selected" : ""}>Unavailable</option>
        </select>
        <button onclick="updateCropStatus(${c.id})">Update</button>
      </td>
      <td>
        ${!isSold ? `<button onclick='startEditCrop(${JSON.stringify(c)})'>Edit</button>` : ""}
        ${!isSold ? `<button class="danger" onclick="deleteCrop(${c.id})">Remove</button>` : "-"}
      </td>
    `;
    tbody.appendChild(row);
  }
}

function startEditCrop(c) {
  document.getElementById("cropFormHeading").textContent = "Edit Crop Listing #" + c.id;
  document.getElementById("editCropId").value = c.id;
  document.getElementById("cropName").value = c.cropName;
  document.getElementById("cropQty").value = c.quantity;
  document.getElementById("cropUnit").value = c.unit;
  document.getElementById("cropPrice").value = c.pricePerUnit;
  document.getElementById("cropLocation").value = c.location;
  document.getElementById("cropDesc").value = c.description || "";
}

function resetCropForm() {
  document.getElementById("cropFormHeading").textContent = "Publish Crop Listing";
  document.getElementById("editCropId").value = "";
  document.getElementById("cropName").value = "";
  document.getElementById("cropQty").value = "";
  document.getElementById("cropUnit").value = "";
  document.getElementById("cropPrice").value = "";
  document.getElementById("cropLocation").value = "";
  document.getElementById("cropDesc").value = "";
}

async function saveCrop() {
  const editId = document.getElementById("editCropId").value;
  const dto = {
    cropName: document.getElementById("cropName").value.trim(),
    quantity: parseFloat(document.getElementById("cropQty").value),
    unit: document.getElementById("cropUnit").value.trim(),
    pricePerUnit: parseFloat(document.getElementById("cropPrice").value),
    location: document.getElementById("cropLocation").value.trim(),
    description: document.getElementById("cropDesc").value.trim() || null
  };

  try {
    if (editId) {
      await sendRequest("/crop-listings/" + editId, "PUT", dto);
      showAlert("Crop listing updated.");
    } else {
      await sendRequest("/crop-listings", "POST", dto);
      showAlert("Crop listing published.");
    }
    resetCropForm();
    loadMyCrops();
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function updateCropStatus(id) {
  const status = document.getElementById("crop-status-" + id).value;
  try {
    await sendRequest("/crop-listings/" + id + "/status", "PATCH", { status });
    showAlert("Crop status updated.");
    loadMyCrops();
  } catch (err) {
    showAlert(err.message, true);
  }
}

async function deleteCrop(id) {
  try {
    await sendRequest("/crop-listings/" + id, "DELETE");
    showAlert("Crop listing marked unavailable.");
    loadMyCrops();
  } catch (err) {
    showAlert(err.message, true);
  }
}
