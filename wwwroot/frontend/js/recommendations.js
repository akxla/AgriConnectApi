
initializeOfficerLayout(
    "recommendations",
    "Recommendations"
);

// HTML elements
const recommendationForm =
    document.getElementById("recommendation-form");

const recommendationsTable =
    document.getElementById("recommendations-list");

const saveRecommendationButton =
    document.getElementById("save-recommendation");

const cancelEditButton =
    document.getElementById("cancel-edit");

const refreshRecommendationsButton =
    document.getElementById("refresh-recommendations");

// Application state
let editingRecommendationId = null;
let myRecommendations = [];

let isSaving = false;
let isArchiving = false;
let isLoading = false;

// Check whether a data-changing operation is running.
function isBusy() {
    return isSaving || isArchiving;
}

// Display a fallback for missing values.
function displayValue(value) {
    if (
        value === null ||
        value === undefined ||
        value === ""
    ) {
        return "N/A";
    }

    return String(value);
}

// Format recommendation dates safely.
function formatRecommendationDate(value) {
    if (!value) {
        return "N/A";
    }

    const date = new Date(value);

    if (Number.isNaN(date.getTime())) {
        return "N/A";
    }

    return date.toLocaleDateString();
}

// Reset the form to Create Recommendation mode.
function clearRecommendationForm(force = false) {
    if (isBusy() && !force) {
        return;
    }

    recommendationForm.reset();

    editingRecommendationId = null;

    document.getElementById("form-title").textContent =
        "Create Recommendation";

    saveRecommendationButton.textContent =
        "Save Recommendation";

    cancelEditButton.hidden = true;
}

// Display a message in the recommendations table.
function showEmptyRecommendations(message) {
    recommendationsTable.replaceChildren();

    const row = recommendationsTable.insertRow();
    const cell = row.insertCell();

    cell.colSpan = 5;
    cell.textContent = message;
}

// Create action buttons safely without innerHTML.
function createActionButton(
    label,
    callback,
    className
) {
    const button = document.createElement("button");

    button.type = "button";
    button.textContent = label;
    button.className = className;

    button.addEventListener("click", callback);

    return button;
}

// Render recommendations in the table.
function renderRecommendations() {
    recommendationsTable.replaceChildren();

    if (myRecommendations.length === 0) {
        showEmptyRecommendations(
            "You have no recommendations yet."
        );
        return;
    }

    myRecommendations.forEach(item => {
        const row = recommendationsTable.insertRow();

        // Recommendation details
        row.insertCell().textContent =
            displayValue(item.title);

        row.insertCell().textContent =
            displayValue(item.category);

        row.insertCell().textContent =
            displayValue(item.status);

        row.insertCell().textContent =
            formatRecommendationDate(item.createdAt);

        // Action buttons
        const actionsCell = row.insertCell();
        const actions = document.createElement("div");

        actions.className = "actions";

        if (item.status !== "Archived") {
            // Edit button
            actions.appendChild(
                createActionButton(
                    "Edit",
                    () => startEditing(item),
                    "btn btn-secondary"
                )
            );

            // Archive button
            actions.appendChild(
                createActionButton(
                    "Archive",
                    () => archiveRecommendation(
                        item.recommendationId
                    ),
                    "btn btn-danger"
                )
            );
        } else {
            // Archived records cannot be modified.
            const label = document.createElement("span");

            label.className = "status-label";
            label.textContent = "Archived";

            actions.appendChild(label);
        }

        actionsCell.appendChild(actions);
    });
}

// Load the logged-in Officer's recommendations.
async function loadRecommendations() {
    if (isLoading) {
        return;
    }

    isLoading = true;
    refreshRecommendationsButton.disabled = true;

    showEmptyRecommendations(
        "Loading recommendations..."
    );

    try {
        const data = await apiRequest(
            "/api/recommendations/mine"
        );

        if (!Array.isArray(data)) {
            throw new Error(
                "Unexpected recommendations response."
            );
        }

        myRecommendations = data;

        renderRecommendations();

    } catch (error) {
        myRecommendations = [];

        showEmptyRecommendations(
            "Unable to load recommendations."
        );

        showMessage(
            error.message ||
            "Unable to load recommendations.",
            true
        );

    } finally {
        isLoading = false;
        refreshRecommendationsButton.disabled = false;
    }
}

// Select a recommendation for editing.
function startEditing(item) {
    if (isBusy()) {
        return;
    }

    if (item.status === "Archived") {
        showMessage(
            "Archived recommendations cannot be edited.",
            true
        );

        return;
    }

    editingRecommendationId = item.recommendationId;

    document.getElementById("title").value =
        item.title || "";

    document.getElementById("description").value =
        item.description || "";

    document.getElementById("category").value =
        item.category || "";

    document.getElementById("status").value =
        item.status || "Draft";

    document.getElementById("form-title").textContent =
        "Edit Recommendation";

    saveRecommendationButton.textContent =
        "Update Recommendation";

    cancelEditButton.hidden = false;

    window.scrollTo({
        top: 0,
        behavior: "smooth"
    });
}

// Handle Create and Update operations.
recommendationForm.addEventListener(
    "submit",
    async function (event) {
        event.preventDefault();

        // Prevent duplicate submissions.
        if (isBusy()) {
            return;
        }

        // Read form values.
        const title = document.getElementById("title")
            .value.trim();

        const description = document.getElementById(
            "description"
        ).value.trim();

        const category = document.getElementById(
            "category"
        ).value.trim();

        const status = document.getElementById(
            "status"
        ).value;

        // Validate required fields.
        if (!title || !description) {
            showMessage(
                "Title and Description are required.",
                true
            );

            return;
        }

        // Validate Title length.
        if (title.length > 150) {
            showMessage(
                "Title cannot exceed 150 characters.",
                true
            );

            return;
        }

        // Validate Category length.
        if (category.length > 50) {
            showMessage(
                "Category cannot exceed 50 characters.",
                true
            );

            return;
        }

        // Validate recommendation status.
        if (
            status !== "Draft" &&
            status !== "Published"
        ) {
            showMessage(
                "Status must be Draft or Published.",
                true
            );

            return;
        }

        // Prepare API request data.
        const data = {
            title: title,
            description: description,
            category: category || null,
            status: status
        };

        const isEditing =
            editingRecommendationId !== null;

        const endpoint = isEditing
            ? `/api/recommendations/${editingRecommendationId}`
            : "/api/recommendations";

        const method = isEditing ? "PUT" : "POST";

        // Start save operation.
        isSaving = true;

        saveRecommendationButton.disabled = true;
        cancelEditButton.disabled = true;

        saveRecommendationButton.textContent =
            "Saving...";

        try {
            await apiRequest(endpoint, {
                method: method,
                body: JSON.stringify(data)
            });

            // Reset form after successful saving.
            clearRecommendationForm(true);

            showMessage(
                isEditing
                    ? "Recommendation updated successfully."
                    : "Recommendation created successfully."
            );

            // Refresh displayed recommendations.
            await loadRecommendations();

        } catch (error) {
            showMessage(
                error.message ||
                "Unable to save recommendation.",
                true
            );

        } finally {
            isSaving = false;

            saveRecommendationButton.disabled = false;
            cancelEditButton.disabled = false;

            saveRecommendationButton.textContent =
                editingRecommendationId === null
                    ? "Save Recommendation"
                    : "Update Recommendation";
        }
    }
);

// Archive a recommendation.
async function archiveRecommendation(id) {
    if (isBusy()) {
        return;
    }

    // Ask for confirmation before archiving.
    const confirmed = window.confirm(
        "Do you want to archive this recommendation?"
    );

    if (!confirmed) {
        return;
    }

    // Start archive operation.
    isArchiving = true;

    try {
        await apiRequest(
            `/api/recommendations/${id}`,
            {
                method: "DELETE"
            }
        );

        // Reset form if the archived record is being edited.
        if (editingRecommendationId === id) {
            clearRecommendationForm(true);
        }

        showMessage(
            "Recommendation archived successfully."
        );

        // Refresh the recommendation list.
        await loadRecommendations();

    } catch (error) {
        showMessage(
            error.message ||
            "Unable to archive recommendation.",
            true
        );

    } finally {
        isArchiving = false;
    }
}

// Cancel Edit button.
cancelEditButton.addEventListener(
    "click",
    () => clearRecommendationForm()
);

// Refresh Recommendations button.
refreshRecommendationsButton.addEventListener(
    "click",
    () => {
        if (!isBusy()) {
            loadRecommendations();
        }
    }
);

// Load recommendations when the page opens.
loadRecommendations();
