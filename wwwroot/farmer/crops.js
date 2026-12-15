let myCropsList = [];

document.addEventListener("DOMContentLoaded", () => {
  const user = requireFarmer();
  if (!user) return;

  document.getElementById("crop-form").addEventListener("submit", handleSaveCrop);
  loadMyCrops();
});

function getCropTagClass(status) {
  const s = (status || "").toLowerCase();
  if (s === "sold" || s === "unavailable") return "tag inactive";
  return "tag";
}

async function loadMyCrops() {
  try {
    myCropsList = (await sendRequest("/crop-listings/mine", "GET")) || [];
    renderMyCrops(myCropsList);
  } catch (err) {
    showMessage(err.message, true);
  }
}

function renderMyCrops(list) {
  const tbody = document.getElementById("myCropsTable");
  tbody.innerHTML = "";

  if (list.length === 0) {
    tbody.innerHTML = `<tr><td colspan="7" class="muted">No crop listings published yet.</td></tr>`;
    return;
  }

  for (const c of list) {
    const isSold = c.status === "Sold";
    const row = document.createElement("tr");
    row.innerHTML = `
      <td>${c.cropName}</td>
      <td>${c.quantity} ${c.unit}</td>
      <td>${c.pricePerUnit}</td>
      <td>${c.location}</td>
      <td><span class="${getCropTagClass(c.status)}">${c.status}</span></td>
      <td>
        <div class="actions">
          <select id="crop-status-${c.id}">
            <option value="Available" ${c.status === "Available" ? "selected" : ""}>Available</option>
            <option value="Sold" ${c.status === "Sold" ? "selected" : ""}>Sold</option>
            <option value="Unavailable" ${c.status === "Unavailable" ? "selected" : ""}>Unavailable</option>
          </select>
          <button type="button" class="btn btn-sm" onclick="updateCropStatus(${c.id})">Update</button>
        </div>
      </td>
      <td>
        ${
          !isSold
            ? `<div class="actions">
                 <button type="button" class="btn btn-secondary btn-sm" onclick="startEditCrop(${c.id})">Edit</button>
                 <button type="button" class="btn btn-danger btn-sm" onclick="deleteCrop(${c.id})">Remove</button>
               </div>`
            : "-"
        }
      </td>
    `;
    tbody.appendChild(row);
  }
}

function startEditCrop(id) {
  const c = myCropsList.find(item => item.id === id);
  if (!c) return;

  document.getElementById("cropFormHeading").textContent = "Edit Crop Listing #" + c.id;
  document.getElementById("editCropId").value = c.id;
  document.getElementById("cropName").value = c.cropName;
  document.getElementById("cropQty").value = c.quantity;
  document.getElementById("cropUnit").value = c.unit;
  document.getElementById("cropPrice").value = c.pricePerUnit;
  document.getElementById("cropLocation").value = c.location;
  document.getElementById("cropDesc").value = c.description || "";
  document.getElementById("save-crop-btn").textContent = "Update Listing";
  window.scrollTo({ top: 0, behavior: "smooth" });
}

function resetCropForm() {
  document.getElementById("crop-form").reset();
  document.getElementById("cropFormHeading").textContent = "Publish Crop Listing";
  document.getElementById("editCropId").value = "";
  document.getElementById("save-crop-btn").textContent = "Save Listing";
}

async function handleSaveCrop(event) {
  event.preventDefault();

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
      showMessage("Crop listing updated.");
    } else {
      await sendRequest("/crop-listings", "POST", dto);
      showMessage("Crop listing published.");
    }
    resetCropForm();
    loadMyCrops();
  } catch (err) {
    showMessage(err.message, true);
  }
}

async function updateCropStatus(id) {
  const status = document.getElementById("crop-status-" + id).value;
  try {
    await sendRequest("/crop-listings/" + id + "/status", "PATCH", { status });
    showMessage("Crop status updated.");
    loadMyCrops();
  } catch (err) {
    showMessage(err.message, true);
  }
}

async function deleteCrop(id) {
  try {
    await sendRequest("/crop-listings/" + id, "DELETE");
    showMessage("Crop listing marked unavailable.");
    loadMyCrops();
  } catch (err) {
    showMessage(err.message, true);
  }
}