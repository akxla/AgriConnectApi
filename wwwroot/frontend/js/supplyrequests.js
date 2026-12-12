
initializeOfficerLayout(
    "requests",
    "Supply Request Review"
);

const requestsTable =
    document.getElementById("requests-list");

const refreshRequestsButton =
    document.getElementById("refresh-requests");

const reviewForm =
    document.getElementById("review-form");

const submitReviewButton =
    document.getElementById("submit-review");

const reviewDecision =
    document.getElementById("review-decision");

const reviewRemarks =
    document.getElementById("review-remarks");

const selectedRequestText =
    document.getElementById("selected-request");

const requestDetailsText =
    document.getElementById("request-details");

const requestIntegrationStatus =
    document.getElementById("request-integration-status");

let selectedRequestId = null;
let selectedRequestIsPending = false;

let isLoadingRequests = false;
let isLoadingDetails = false;
let isSubmittingReview = false;

let requestListVersion = 0;
let detailRequestVersion = 0;

function showRequestTableMessage(message) {
    requestsTable.replaceChildren();

    const row = requestsTable.insertRow();
    const cell = row.insertCell();

    cell.colSpan = 4;
    cell.textContent = message;
}

function getValidRequestId(value) {
    if (
        value === null ||
        value === undefined ||
        value === "" ||
        typeof value === "boolean"
    ) {
        return null;
    }

    const id = Number(value);

    if (!Number.isSafeInteger(id) || id <= 0) {
        return null;
    }

    return id;
}

function getRequestId(request) {
    if (
        !request ||
        typeof request !== "object" ||
        Array.isArray(request)
    ) {
        return null;
    }

    return getValidRequestId(
        request.supplyRequestId ??
        request.SupplyRequestId
    );
}

function getRequestStatus(request) {
    if (!request || typeof request !== "object") {
        return "";
    }

    const status =
        request.requestStatus ??
        request.RequestStatus;

    return typeof status === "string"
        ? status.trim()
        : "";
}

function updateSubmitButton() {
    submitReviewButton.disabled =
        selectedRequestId === null ||
        !selectedRequestIsPending ||
        isLoadingRequests ||
        isLoadingDetails ||
        isSubmittingReview;
}

function resetRequestSelection() {
    detailRequestVersion++;

    selectedRequestId = null;
    selectedRequestIsPending = false;

    reviewForm.reset();

    selectedRequestText.textContent =
        "Select a supply request from the table.";

    requestDetailsText.textContent =
        "Product and quantity details will appear " +
        "after backend integration.";

    updateSubmitButton();
}

function renderPendingRequests(requests) {
    requestsTable.replaceChildren();

    let displayedCount = 0;

    requests.forEach(request => {
        const requestId = getRequestId(request);

        if (requestId === null) {
            return;
        }

        const farmerId =
            request.farmerId ??
            request.FarmerId ??
            "N/A";

        const requestStatus =
            getRequestStatus(request);

        if (requestStatus !== "Pending") {
            return;
        }

        const row = requestsTable.insertRow();

        row.insertCell().textContent =
            String(requestId);

        row.insertCell().textContent =
            String(farmerId);

        row.insertCell().textContent =
            requestStatus;

        const actionCell = row.insertCell();

        const viewButton =
            document.createElement("button");

        viewButton.type = "button";
        viewButton.className = "btn btn-secondary";
        viewButton.textContent = "View";

        viewButton.addEventListener("click", () => {
            selectRequest(requestId);
        });

        actionCell.appendChild(viewButton);

        displayedCount++;
    });

    if (displayedCount === 0) {
        showRequestTableMessage(
            "No pending supply requests found."
        );

        requestIntegrationStatus.textContent =
            "There are no pending supply requests to review.";
    } else {
        requestIntegrationStatus.textContent =
            "Select a pending supply request to review.";
    }
}

async function loadPendingRequests() {
    if (isLoadingRequests || isSubmittingReview) {
        return;
    }

    isLoadingRequests = true;

    const currentVersion = ++requestListVersion;

    refreshRequestsButton.disabled = true;

    resetRequestSelection();

    showRequestTableMessage(
        "Loading pending supply requests..."
    );

    requestIntegrationStatus.textContent =
        "Checking supply request service availability...";

    try {
        const requests = await apiRequest(
            "/api/agricultureofficers/supplyrequests/pending"
        );

        if (currentVersion !== requestListVersion) {
            return;
        }

        if (!Array.isArray(requests)) {
            throw new Error(
                "Unexpected supply request response format."
            );
        }

        renderPendingRequests(requests);

    } catch (error) {
        if (currentVersion !== requestListVersion) {
            return;
        }

        showRequestTableMessage(
            "Supply Request information is unavailable."
        );

        requestIntegrationStatus.textContent =
            "Supply Request retrieval is awaiting backend integration.";

        showMessage(
            error.message ||
            "Unable to retrieve pending supply requests.",
            true
        );

    } finally {
        if (currentVersion === requestListVersion) {
            isLoadingRequests = false;
            refreshRequestsButton.disabled = false;
            updateSubmitButton();
        }
    }
}

async function selectRequest(requestId) {
    if (
        isLoadingRequests ||
        isSubmittingReview
    ) {
        return;
    }

    const id = getValidRequestId(requestId);

    if (id === null) {
        showMessage(
            "Invalid Supply Request ID.",
            true
        );
        return;
    }

    const version = ++detailRequestVersion;

    selectedRequestId = id;
    selectedRequestIsPending = false;
    isLoadingDetails = true;

    reviewForm.reset();

    selectedRequestText.textContent =
        `Selected Supply Request ID: ${id}`;

    requestDetailsText.textContent =
        "Loading request details...";

    requestIntegrationStatus.textContent =
        "Retrieving selected supply request details...";

    updateSubmitButton();

    try {
        const request = await apiRequest(
            `/api/agricultureofficers/supplyrequests/${id}`
        );

        if (version !== detailRequestVersion) {
            return;
        }

        if (
            !request ||
            typeof request !== "object" ||
            Array.isArray(request)
        ) {
            throw new Error(
                "Unexpected request details response."
            );
        }

        const detailsId = getRequestId(request);

        if (detailsId !== id) {
            throw new Error(
                "Request details do not match the selected request."
            );
        }

        const farmerId =
            request.farmerId ??
            request.FarmerId ??
            "N/A";

        const requestStatus =
            getRequestStatus(request);

        selectedRequestIsPending =
            requestStatus === "Pending";

        const product =
            request.productName ??
            request.ProductName ??
            request.product ??
            request.Product ??
            null;

        const quantity =
            request.quantity ??
            request.Quantity ??
            null;

        const details = [
            `Request ID: ${id}`,
            `Farmer ID: ${farmerId}`,
            `Status: ${requestStatus || "N/A"}`
        ];

        if (typeof product === "string" && product.trim()) {
            details.push(`Product: ${product.trim()}`);
        }

        if (
            quantity !== null &&
            quantity !== undefined &&
            quantity !== ""
        ) {
            details.push(`Quantity: ${quantity}`);
        }

        requestDetailsText.textContent =
            details.join(" | ");

        requestIntegrationStatus.textContent =
            selectedRequestIsPending
                ? "Select a review decision and enter remarks."
                : "This request is not pending and cannot be reviewed.";

    } catch (error) {
        if (version !== detailRequestVersion) {
            return;
        }

        selectedRequestIsPending = false;

        requestDetailsText.textContent =
            "Unable to retrieve request details.";

        requestIntegrationStatus.textContent =
            "Request details are currently unavailable.";

        showMessage(
            error.message ||
            "Unable to load request details.",
            true
        );

    } finally {
        if (version === detailRequestVersion) {
            isLoadingDetails = false;
            updateSubmitButton();
        }
    }
}

reviewForm.addEventListener(
    "submit",
    async function (event) {
        event.preventDefault();

        if (
            selectedRequestId === null ||
            !selectedRequestIsPending ||
            isLoadingRequests ||
            isLoadingDetails ||
            isSubmittingReview
        ) {
            return;
        }

        const decision =
            reviewDecision.value;

        const remarks =
            reviewRemarks.value.trim();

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

        const requestId = selectedRequestId;

        const requestData = {
            decision,
            remarks: remarks || null
        };

        isSubmittingReview = true;

        refreshRequestsButton.disabled = true;

        reviewDecision.disabled = true;
        reviewRemarks.disabled = true;

        submitReviewButton.textContent =
            "Submitting...";

        requestIntegrationStatus.textContent =
            "Submitting supply request review...";

        updateSubmitButton();

        let submittedSuccessfully = false;

        try {
            await apiRequest(
                `/api/agricultureofficers/supplyrequests/${requestId}/review`,
                {
                    method: "POST",
                    body: JSON.stringify(requestData)
                }
            );

            submittedSuccessfully = true;

            showMessage(
                "Supply Request review submitted successfully."
            );

            resetRequestSelection();

            requestIntegrationStatus.textContent =
                "Review submitted. Refreshing pending requests...";

        } catch (error) {
            selectedRequestIsPending = false;

            requestIntegrationStatus.textContent =
                "Review submission is currently unavailable.";

            showMessage(
                error.message ||
                "Unable to submit Supply Request review.",
                true
            );

        } finally {
            isSubmittingReview = false;

            reviewDecision.disabled = false;
            reviewRemarks.disabled = false;

            refreshRequestsButton.disabled = false;

            submitReviewButton.textContent =
                "Submit Review";

            updateSubmitButton();
        }

        if (submittedSuccessfully) {
            await loadPendingRequests();
        }
    }
);

refreshRequestsButton.addEventListener(
    "click",
    loadPendingRequests
);

loadPendingRequests();
