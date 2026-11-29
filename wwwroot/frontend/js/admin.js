
document.addEventListener("DOMContentLoaded", () => {
    const page = document.body.dataset.page;

    if (page === "dashboard") {
        loadDashboard();
    }

    if (page === "officers") {
        initializeOfficerPage();
    }

    if (page === "users") {
        initializeUserPage();
    }
});

// Show messages to the user.
function setStatus(message, isError = false) {
    const element = document.getElementById("page-status");

    if (!element) {
        return;
    }

    element.textContent = message;
    element.className = isError
        ? "status error"
        : "status";
}

// Display the dashboard statistics.
async function loadDashboard() {
    setStatus("Loading dashboard...");

    try {
        const data = await adminApi.getDashboard();

        const fields = {
            "total-officers": data.totalOfficers,
            "active-officers": data.activeOfficers,
            "inactive-officers": data.inactiveOfficers,
            "total-recommendations": data.totalRecommendations,
            "published-recommendations": data.publishedRecommendations,
            "draft-recommendations": data.draftRecommendations,
            "archived-recommendations": data.archivedRecommendations
        };

        for (const [id, value] of Object.entries(fields)) {
            const element = document.getElementById(id);

            if (element) {
                element.textContent = value ?? "—";
            }
        }

        const generatedAt = document.getElementById("generated-at");

        if (generatedAt && data.generatedAtUtc) {
            generatedAt.textContent =
                "Updated: " +
                new Date(data.generatedAtUtc).toLocaleString();
        }

        setStatus("Dashboard loaded successfully.");
    } catch (error) {
        setStatus(error.message, true);
    }
}

let allOfficers = [];

// Prepare the Officers page.
function initializeOfficerPage() {
    const searchInput = document.getElementById("officer-search");
    const refreshButton = document.getElementById("refresh-officers");

    searchInput.addEventListener("input", () => {
        const searchText = searchInput.value.trim().toLowerCase();

        const filtered = allOfficers.filter(officer => {
            const name = (officer.fullName || "").toLowerCase();
            const district = (officer.district || "").toLowerCase();

            return name.includes(searchText) ||
                district.includes(searchText);
        });

        renderOfficers(filtered);
    });

    refreshButton.addEventListener("click", loadOfficers);

    loadOfficers();
}

// Retrieve Officers from the backend.
async function loadOfficers() {
    setStatus("Loading Agriculture Officers...");

    try {
        allOfficers = await adminApi.getOfficers();

        if (!Array.isArray(allOfficers)) {
            throw new Error("Unexpected Officer data received.");
        }

        const searchInput = document.getElementById("officer-search");
        const searchText = searchInput.value.trim().toLowerCase();

        const filtered = allOfficers.filter(officer => {
            const name = (officer.fullName || "").toLowerCase();
            const district = (officer.district || "").toLowerCase();

            return name.includes(searchText) ||
                district.includes(searchText);
        });

        renderOfficers(filtered);

        setStatus(`${allOfficers.length} Officer profile(s) loaded.`);
    } catch (error) {
        allOfficers = [];
        renderOfficers([]);
        setStatus(error.message, true);
    }
}

// Add a table cell using safe text insertion.
function addCell(row, value) {
    const cell = document.createElement("td");

    cell.textContent = value ?? "—";
    row.appendChild(cell);

    return cell;
}

// Render Officer records.
function renderOfficers(officers) {
    const tbody = document.getElementById("officer-table-body");

    tbody.replaceChildren();

    if (officers.length === 0) {
        const row = document.createElement("tr");
        const cell = document.createElement("td");

        cell.colSpan = 6;
        cell.className = "empty";
        cell.textContent = "No Agriculture Officers to display.";

        row.appendChild(cell);
        tbody.appendChild(row);
        return;
    }

    officers.forEach(officer => {
        const row = document.createElement("tr");

        addCell(row, officer.officerId);
        addCell(row, officer.fullName);
        addCell(row, officer.employeeNumber);
        addCell(row, officer.district);

        const statusCell = document.createElement("td");
        const statusTag = document.createElement("span");

        statusTag.className = officer.isActive
            ? "tag"
            : "tag inactive";

        statusTag.textContent = officer.isActive
            ? "Active"
            : "Inactive";

        statusCell.appendChild(statusTag);
        row.appendChild(statusCell);

        const actionCell = document.createElement("td");
        const button = document.createElement("button");

        button.type = "button";
        button.textContent = officer.isActive
            ? "Deactivate"
            : "Activate";

        if (officer.isActive) {
            button.className = "danger";
        }

        button.addEventListener("click", async () => {
            await changeOfficerStatus(officer, button);
        });

        actionCell.appendChild(button);
        row.appendChild(actionCell);

        tbody.appendChild(row);
    });
}

// Activate or deactivate an Officer.
async function changeOfficerStatus(officer, button) {
    const newStatus = !officer.isActive;

    const action = newStatus ? "activate" : "deactivate";

    const confirmed = confirm(
        `Are you sure you want to ${action} ${officer.fullName}?`
    );

    if (!confirmed) {
        return;
    }

    button.disabled = true;
    setStatus(`Updating ${officer.fullName}...`);

    try {
        await adminApi.updateOfficerStatus(
            officer.officerId,
            newStatus
        );

        await loadOfficers();
    } catch (error) {
        setStatus(error.message, true);
        button.disabled = false;
    }
}

// Display the User Management integration status.
function initializeUserPage() {
    setStatus(
        "User management and Officer account registration " +
        "are pending shared authentication and database integration."
    );
}
