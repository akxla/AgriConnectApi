initializeOfficerLayout(
    "quotations",
    "Quotation Verification"
);

const quotationsTable = document.getElementById("quotations-list");
const refreshButton = document.getElementById("refresh-quotations");
const verificationForm = document.getElementById("verification-form");
const decisionInput = document.getElementById("verification-decision");
const remarksInput = document.getElementById("verification-remarks");
const verifyButton = document.getElementById("verify-button");
const clearButton = document.getElementById("clear-selection");
const selectedDetails = document.getElementById("selected-quotation-details");
const integrationStatus = document.getElementById("quotation-integration-status");
const pendingCount = document.getElementById("pending-count");
const remarksCounter = document.getElementById("remarks-counter");

let pendingQuotations = [];
let selectedQuotationId = null;
let isLoading = false;
let isSubmitting = false;

function getQuotationId(quotation) {
    const value = quotation?.quotationId ?? quotation?.QuotationId ??
        quotation?.quotationID ?? quotation?.QuotationID;

    const id = Number(value);

    return Number.isSafeInteger(id) && id > 0 ? id : null;
}

function getValue(object, camelCase, pascalCase) {
    return object?.[camelCase] ?? object?.[pascalCase] ?? null;
}

function formatDate(value) {
    if (!value) return "Not specified";

    const date = new Date(value);

    if (Number.isNaN(date.getTime())) {
        return "Not specified";
    }

    return date.toLocaleDateString();
}

function formatDateTime(value) {
    if (!value) return "Not specified";

    const date = new Date(value);

    if (Number.isNaN(date.getTime())) {
        return "Not specified";
    }

    return date.toLocaleString();
}

function formatNumber(value) {
    if (value === null || value === undefined || value === "") {
        return "Not specified";
    }

    const number = Number(value);

    return Number.isFinite(number)
        ? number.toLocaleString(undefined, { maximumFractionDigits: 3 })
        : "Not specified";
}

function createCell(row, value) {
    const cell = row.insertCell();
    cell.textContent = value === null || value === undefined || value === ""
        ? "Not specified"
        : String(value);

    return cell;
}

function showTableMessage(message) {
    quotationsTable.replaceChildren();

    const row = quotationsTable.insertRow();
    const cell = row.insertCell();

    cell.colSpan = 11;
    cell.textContent = message;
}

function updateRemarksCounter() {
    remarksCounter.textContent = `${remarksInput.value.length} / 500`;
}

function resetSelection() {
    selectedQuotationId = null;

    verificationForm.reset();

    decisionInput.disabled = true;
    remarksInput.disabled = true;
    verifyButton.disabled = true;
    clearButton.disabled = true;

    selectedDetails.replaceChildren();

    const message = document.createElement("p");
    message.className = "muted";
    message.textContent =
        "Select a pending quotation from the table to view its details.";

    selectedDetails.appendChild(message);

    updateRemarksCounter();

    document.querySelectorAll(".quotation-select-button").forEach(button => {
        button.textContent = "Select";
        button.classList.remove("selected");
    });
}

function addDetail(container, label, value) {
    const item = document.createElement("div");
    item.className = "quotation-detail-item";

    const heading = document.createElement("span");
    heading.className = "quotation-detail-label";
    heading.textContent = label;

    const content = document.createElement("strong");
    content.textContent = value ?? "Not specified";

    item.append(heading, content);
    container.appendChild(item);
}

function renderSelectedQuotation(quotation) {
    selectedDetails.replaceChildren();

    const heading = document.createElement("h3");
    heading.textContent = `Quotation #${getQuotationId(quotation)}`;

    const grid = document.createElement("div");
    grid.className = "quotation-details-grid";

    addDetail(grid, "Supplier", getValue(quotation, "supplierName", "SupplierName"));
    addDetail(grid, "Product", getValue(quotation, "productName", "ProductName"));
    addDetail(grid, "Requested Item", getValue(quotation, "requestedItem", "RequestedItem"));
    addDetail(grid, "Price per Unit", formatNumber(getValue(quotation, "pricePerUnit", "PricePerUnit")));
    addDetail(grid, "Stock Quantity", formatNumber(getValue(quotation, "stockQuantity", "StockQuantity")));
    addDetail(grid, "Estimated Date", formatDate(getValue(quotation, "estimatedDate", "EstimatedDate")));
    addDetail(grid, "Submitted Date", formatDateTime(getValue(quotation, "createdAt", "CreatedAt")));

    selectedDetails.append(heading, grid);
}

function selectQuotation(quotationId) {
    if (isLoading || isSubmitting) return;

    const quotation = pendingQuotations.find(
        item => getQuotationId(item) === quotationId
    );

    if (!quotation) return;

    selectedQuotationId = quotationId;

    verificationForm.reset();

    decisionInput.disabled = false;
    remarksInput.disabled = false;
    verifyButton.disabled = false;
    clearButton.disabled = false;

    renderSelectedQuotation(quotation);

    document.querySelectorAll(".quotation-select-button").forEach(button => {
        const isSelected = Number(button.dataset.quotationId) === quotationId;

        button.textContent = isSelected ? "Selected" : "Select";
        button.classList.toggle("selected", isSelected);
    });

    integrationStatus.textContent =
        `Quotation #${quotationId} selected. Review the details and submit your decision.`;

    updateRemarksCounter();
}

function renderPendingQuotations(quotations) {
    quotationsTable.replaceChildren();

    pendingQuotations = quotations.filter(quotation => {
        const id = getQuotationId(quotation);
        const status = getValue(quotation, "verificationStatus", "VerificationStatus");

        return id !== null && status === "Pending";
    });

    pendingCount.textContent = String(pendingQuotations.length);

    if (pendingQuotations.length === 0) {
        showTableMessage("There are currently no pending quotations.");

        integrationStatus.textContent =
            "All submitted quotations have been reviewed, or no quotations have been submitted yet.";

        return;
    }

    pendingQuotations.forEach(quotation => {
        const row = quotationsTable.insertRow();
        const quotationId = getQuotationId(quotation);

        createCell(row, quotationId);
        createCell(row, getValue(quotation, "requestId", "RequestId"));
        createCell(row, getValue(quotation, "supplierName", "SupplierName"));
        createCell(row, getValue(quotation, "productName", "ProductName"));
        createCell(row, getValue(quotation, "requestedItem", "RequestedItem"));
        createCell(row, formatNumber(getValue(quotation, "pricePerUnit", "PricePerUnit")));
        createCell(row, formatNumber(getValue(quotation, "stockQuantity", "StockQuantity")));
        createCell(row, formatDate(getValue(quotation, "estimatedDate", "EstimatedDate")));
        createCell(row, formatDateTime(getValue(quotation, "createdAt", "CreatedAt")));

        const statusCell = row.insertCell();
        const statusBadge = document.createElement("span");
        statusBadge.className = "quotation-status pending";
        statusBadge.textContent = "Pending";
        statusCell.appendChild(statusBadge);

        const actionCell = row.insertCell();
        const selectButton = document.createElement("button");

        selectButton.type = "button";
        selectButton.className = "btn btn-secondary quotation-select-button";
        selectButton.textContent = "Select";
        selectButton.dataset.quotationId = String(quotationId);

        selectButton.addEventListener("click", () => {
            selectQuotation(quotationId);
        });

        actionCell.appendChild(selectButton);
    });

    integrationStatus.textContent =
        `${pendingQuotations.length} pending quotation(s) available for verification.`;
}

async function loadPendingQuotations() {
    if (isLoading || isSubmitting) return;

    isLoading = true;
    refreshButton.disabled = true;

    resetSelection();

    showTableMessage("Loading pending quotations...");
    pendingCount.textContent = "…";

    integrationStatus.textContent =
        "Retrieving pending quotations from the server...";

    try {
        const quotations = await apiRequest(
            "/api/agricultureofficers/quotations/pending"
        );

        if (!Array.isArray(quotations)) {
            throw new Error("The quotation service returned an invalid response.");
        }

        renderPendingQuotations(quotations);

    } catch (error) {
        pendingCount.textContent = "0";

        showTableMessage("Unable to load pending quotations.");

        integrationStatus.textContent =
            "The quotation service could not be reached.";

        showMessage(
            error.message || "Unable to retrieve pending quotations.",
            true
        );

    } finally {
        isLoading = false;
        refreshButton.disabled = false;
    }
}

verificationForm.addEventListener("submit", async event => {
    event.preventDefault();

    if (
        selectedQuotationId === null ||
        isLoading ||
        isSubmitting
    ) {
        return;
    }

    const decision = decisionInput.value;
    const remarks = remarksInput.value.trim();

    if (decision !== "Approved" && decision !== "Rejected") {
        showMessage("Please select a valid verification decision.", true);
        return;
    }

    if (decision === "Rejected" && !remarks) {
        showMessage("A rejection reason is required.", true);
        remarksInput.focus();
        return;
    }

    if (remarks.length > 500) {
        showMessage("Remarks cannot exceed 500 characters.", true);
        return;
    }

    const quotationId = selectedQuotationId;

    const confirmed = window.confirm(
        `Are you sure you want to ${decision.toLowerCase()} quotation #${quotationId}?`
    );

    if (!confirmed) return;

    isSubmitting = true;

    verifyButton.disabled = true;
    clearButton.disabled = true;
    refreshButton.disabled = true;
    decisionInput.disabled = true;
    remarksInput.disabled = true;

    verifyButton.textContent = "Submitting...";

    try {
        const result = await apiRequest(
            `/api/agricultureofficers/quotations/${quotationId}/verify`,
            {
                method: "POST",
                body: JSON.stringify({
                    decision,
                    remarks: remarks || null
                })
            }
        );

        showMessage(
            result?.message || `Quotation #${quotationId} ${decision.toLowerCase()} successfully.`
        );

        resetSelection();

    } catch (error) {
        showMessage(
            error.message || "Unable to submit quotation verification.",
            true
        );

    } finally {
        isSubmitting = false;

        verifyButton.textContent = "Submit Verification";
        refreshButton.disabled = false;

        // If submission failed, allow the officer to try again.
        if (selectedQuotationId !== null) {
            decisionInput.disabled = false;
            remarksInput.disabled = false;
            verifyButton.disabled = false;
            clearButton.disabled = false;
        }
    }

    if (selectedQuotationId === null) {
        await loadPendingQuotations();
    }
});

refreshButton.addEventListener("click", loadPendingQuotations);

clearButton.addEventListener("click", resetSelection);

remarksInput.addEventListener("input", updateRemarksCounter);

loadPendingQuotations();
