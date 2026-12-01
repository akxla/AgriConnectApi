
initializeOfficerLayout(
    "quotations",
    "Quotation Verification"
);

const quotationsTable =
    document.getElementById("quotations-list");

const refreshQuotationsButton =
    document.getElementById("refresh-quotations");

const verificationForm =
    document.getElementById("verification-form");

const verificationDecision =
    document.getElementById("verification-decision");

const verificationRemarks =
    document.getElementById("verification-remarks");

const verifyButton =
    document.getElementById("verify-button");

const selectedQuotationText =
    document.getElementById("selected-quotation");

const integrationStatus =
    document.getElementById("quotation-integration-status");

let selectedQuotationId = null;
let isLoading = false;
let isSubmitting = false;

function showQuotationTableMessage(message) {
    quotationsTable.replaceChildren();

    const row = quotationsTable.insertRow();
    const cell = row.insertCell();

    cell.colSpan = 3;
    cell.textContent = message;
}

function resetQuotationSelection() {
    selectedQuotationId = null;

    verificationForm.reset();
    verifyButton.disabled = true;

    selectedQuotationText.textContent =
        "Select a quotation from the table.";
}

function getQuotationId(quotation) {
    if (!quotation || typeof quotation !== "object") {
        return null;
    }

    const value =
        quotation.quotationId ??
        quotation.quotationID ??
        quotation.QuotationID;

    if (value === null || value === undefined || value === "") {
        return null;
    }

    const id = Number(value);

    return Number.isSafeInteger(id) && id > 0
        ? id
        : null;
}

function selectQuotation(quotationId) {
    if (isLoading || isSubmitting) {
        return;
    }

    selectedQuotationId = quotationId;

    verificationForm.reset();

    selectedQuotationText.textContent =
        `Selected Quotation ID: ${quotationId}`;

    verifyButton.disabled = false;

    integrationStatus.textContent =
        "Choose Approved or Rejected and submit your decision.";
}

function renderPendingQuotations(quotations) {
    quotationsTable.replaceChildren();

    let displayedCount = 0;

    quotations.forEach(quotation => {
        const quotationId = getQuotationId(quotation);

        const status =
            quotation?.verificationStatus ??
            quotation?.VerificationStatus;

        if (quotationId === null || status !== "Pending") {
            return;
        }

        const row = quotationsTable.insertRow();

        row.insertCell().textContent =
            String(quotationId);

        row.insertCell().textContent =
            status;

        const actionsCell = row.insertCell();

        const selectButton =
            document.createElement("button");

        selectButton.type = "button";
        selectButton.className = "btn btn-secondary";
        selectButton.textContent = "Select";

        selectButton.addEventListener("click", () => {
            selectQuotation(quotationId);
        });

        actionsCell.appendChild(selectButton);

        displayedCount++;
    });

    if (displayedCount === 0) {
        showQuotationTableMessage(
            "No pending quotations found."
        );

        integrationStatus.textContent =
            "There are currently no pending quotations.";
    } else {
        integrationStatus.textContent =
            "Select a pending quotation to review.";
    }
}

async function loadPendingQuotations() {
    if (isLoading || isSubmitting) {
        return;
    }

    isLoading = true;
    refreshQuotationsButton.disabled = true;

    resetQuotationSelection();

    showQuotationTableMessage(
        "Loading quotations..."
    );

    integrationStatus.textContent =
        "Checking quotation service availability...";

    try {
        const quotations = await apiRequest(
            "/api/agricultureofficers/quotations/pending"
        );

        if (!Array.isArray(quotations)) {
            throw new Error(
                "Unexpected quotation response format."
            );
        }

        renderPendingQuotations(quotations);

    } catch (error) {
        showQuotationTableMessage(
            "Pending quotations are currently unavailable."
        );

        integrationStatus.textContent =
            "Quotation retrieval is awaiting backend integration.";

        showMessage(
            error.message ||
            "Unable to retrieve pending quotations.",
            true
        );

    } finally {
        isLoading = false;
        refreshQuotationsButton.disabled = false;
    }
}

verificationForm.addEventListener(
    "submit",
    async function (event) {
        event.preventDefault();

        if (
            selectedQuotationId === null ||
            isLoading ||
            isSubmitting
        ) {
            return;
        }

        const decision =
            verificationDecision.value;

        const remarks =
            verificationRemarks.value.trim();

        if (
            decision !== "Approved" &&
            decision !== "Rejected"
        ) {
            showMessage(
                "Decision must be Approved or Rejected.",
                true
            );

            return;
        }

        if (remarks.length > 500) {
            showMessage(
                "Remarks cannot exceed 500 characters.",
                true
            );

            return;
        }

        if (
            decision === "Rejected" &&
            remarks.length === 0
        ) {
            showMessage(
                "A rejection reason is required.",
                true
            );

            return;
        }

        const quotationId = selectedQuotationId;

        const requestData = {
            decision,
            remarks: remarks || null
        };

        isSubmitting = true;

        verifyButton.disabled = true;
        refreshQuotationsButton.disabled = true;

        verificationDecision.disabled = true;
        verificationRemarks.disabled = true;

        verifyButton.textContent =
            "Submitting...";

        try {
            await apiRequest(
                `/api/agricultureofficers/quotations/${quotationId}/verify`,
                {
                    method: "POST",
                    body: JSON.stringify(requestData)
                }
            );

            showMessage(
                "Quotation verification submitted successfully."
            );

            resetQuotationSelection();

        } catch (error) {
            showMessage(
                error.message ||
                "Unable to submit quotation verification.",
                true
            );

            integrationStatus.textContent =
                "Verification submission is currently unavailable.";

        } finally {
            isSubmitting = false;

            verificationDecision.disabled = false;
            verificationRemarks.disabled = false;

            refreshQuotationsButton.disabled = false;

            verifyButton.textContent =
                "Submit Verification";

            verifyButton.disabled =
                selectedQuotationId === null;
        }

        if (selectedQuotationId === null) {
            await loadPendingQuotations();
        }
    }
);

refreshQuotationsButton.addEventListener(
    "click",
    loadPendingQuotations
);

loadPendingQuotations();
