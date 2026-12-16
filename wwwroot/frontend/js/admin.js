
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

    if (page === "monitoring") {
        initializeMonitoringPage();
    }
    if (page === "reports") initializeReportsPage();
    if (page === "profile") initializeAdminProfilePage();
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
            "total-users": data.totalUsers,
            "total-farmers": data.totalFarmers,
            "total-suppliers": data.totalSuppliers,
            "total-agricultural-supplies": data.totalAgriculturalSupplies,
            "total-officer-users": data.totalOfficerUsers,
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
                element.textContent = value ?? "â€”";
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

    cell.textContent = value ?? "â€”";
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

// ================= USER MANAGEMENT =================

let allUsers = [];

function initializeUserPage() {
    const searchInput = document.getElementById("user-search");
    const roleFilter = document.getElementById("user-role-filter");
    const refreshButton = document.getElementById("refresh-users");
    const registrationForm = document.getElementById("officer-registration-form");

    if (!searchInput || !roleFilter || !refreshButton || !registrationForm) {
        setStatus("User Management page elements are missing.", true);
        return;
    }

    searchInput.addEventListener("input", renderFilteredUsers);
    roleFilter.addEventListener("change", renderFilteredUsers);
    refreshButton.addEventListener("click", loadUsers);
    registrationForm.addEventListener("submit", submitOfficerRegistration);

    loadUsers();
}

async function loadUsers() {
    setStatus("Loading registered users...");

    const tbody = document.getElementById("user-table-body");
    if (tbody) {
        const row = document.createElement("tr");
        const cell = document.createElement("td");
        cell.colSpan = 6;
        cell.textContent = "Loading users...";
        row.appendChild(cell);
        tbody.replaceChildren(row);
    }

    try {
        const result = await adminApi.getUsers();

        allUsers = Array.isArray(result)
            ? result
            : Array.isArray(result.users)
                ? result.users
                : [];

        renderFilteredUsers();
        setStatus(`${allUsers.length} registered user(s) loaded.`);
    } catch (error) {
        allUsers = [];
        renderUsers([]);
        setStatus(error.message, true);
    }
}

function renderFilteredUsers() {
    const search = (document.getElementById("user-search")?.value || "")
        .trim().toLowerCase();

    const role = document.getElementById("user-role-filter")?.value || "";

    const filtered = allUsers.filter(user => {
        const fullName = `${user.firstName || ""} ${user.lastName || ""}`.toLowerCase();
        const email = (user.email || "").toLowerCase();

        return (!search || fullName.includes(search) || email.includes(search)) &&
            (!role || user.role === role);
    });

    renderUsers(filtered);
    setStatus(`Showing ${filtered.length} of ${allUsers.length} user(s).`);
}

function renderUsers(users) {
    const tbody = document.getElementById("user-table-body");
    if (!tbody) return;

    tbody.replaceChildren();

    if (users.length === 0) {
        const row = document.createElement("tr");
        const cell = document.createElement("td");
        cell.colSpan = 6;
        cell.className = "empty";
        cell.textContent = "No matching users found.";
        row.appendChild(cell);
        tbody.appendChild(row);
        return;
    }

    users.forEach(user => {
        const row = document.createElement("tr");

        const values = [
            user.userId,
            `${user.firstName || ""} ${user.lastName || ""}`.trim(),
            user.email,
            user.phoneNumber,
            user.role,
            user.createdAt ? new Date(user.createdAt).toLocaleDateString() : "â€”"
        ];

        values.forEach(value => {
            const cell = document.createElement("td");
            cell.textContent = value ?? "â€”";
            row.appendChild(cell);
        });

        tbody.appendChild(row);
    });
}

async function submitOfficerRegistration(event) {
    event.preventDefault();

    const form = event.currentTarget;
    const button = document.getElementById("register-officer-button");
    const status = document.getElementById("registration-status");
    const formData = new FormData(form);

    const payload = {
        fullName: String(formData.get("fullName") || "").trim(),
        email: String(formData.get("email") || "").trim(),
        password: String(formData.get("password") || ""),
        employeeNumber: String(formData.get("employeeNumber") || "").trim(),
        contactNumber: String(formData.get("contactNumber") || "").trim(),
        specialization: String(formData.get("specialization") || "").trim() || null,
        district: String(formData.get("district") || "").trim() || null,
        office: String(formData.get("office") || "").trim() || null
    };

    if (!payload.fullName || !payload.email || payload.password.length < 8 ||
        !payload.employeeNumber || !payload.contactNumber) {
        status.textContent = "Please complete all required fields. Password must contain at least 8 characters.";
        status.className = "status error";
        return;
    }

    button.disabled = true;
    status.textContent = "Registering Agriculture Officer...";
    status.className = "status";

    try {
        const result = await adminApi.registerOfficer(payload);

        status.textContent = result.message || "Agriculture Officer account created successfully.";
        status.className = "status success";

        form.reset();
        await loadUsers();
    } catch (error) {
        status.textContent = error.message;
        status.className = "status error";
    } finally {
        button.disabled = false;
    }
}




// Initialize the Admin Monitoring page.
function initializeMonitoringPage() {
    const refreshButton = document.getElementById("refresh-monitoring");

    if (refreshButton) {
        refreshButton.addEventListener("click", loadAuditLogs);
    }

    loadAuditLogs();
}

// Load officer status activity records.
async function loadAuditLogs() {
    const tableBody = document.getElementById("audit-log-table-body");
    const status = document.getElementById("page-status");

    if (!tableBody || !status) return;

    status.textContent = "Loading monitoring records...";
    tableBody.replaceChildren();

    try {
        const result = await adminApi.getAuditLogs();
        const logs = Array.isArray(result) ? result : [];

        if (logs.length === 0) {
            status.textContent = "No officer status activity records found.";
            return;
        }

        logs.forEach(log => {
            const row = document.createElement("tr");

            const values = [
                log.auditLogId ?? log.AuditLogId,
                log.action ?? log.Action,
                log.adminUserId ?? log.AdminUserId,
                log.officerId ?? log.OfficerId,
                log.previousStatus ?? log.PreviousStatus ?? "-",
                log.newStatus ?? log.NewStatus ?? "-",
                log.createdAtUtc ?? log.CreatedAtUtc
            ];

            values.forEach((value, index) => {
                const cell = document.createElement("td");

                if (index === 6 && value) {
                    const date = new Date(value);
                    cell.textContent = Number.isNaN(date.getTime())
                        ? String(value)
                        : date.toLocaleString();
                } else {
                    cell.textContent = value == null ? "-" : String(value);
                }

                row.appendChild(cell);
            });

            tableBody.appendChild(row);
        });

        status.textContent = `Showing ${logs.length} recent officer status activity record(s).`;
    } catch (error) {
        status.textContent = error.message || "Unable to load monitoring records.";
        status.className = "status error";
    }
}


// Admin Reports - uses the dedicated Admin Reports API.

function initializeReportsPage() {
    loadAdminReports();
}

function reportGet(data, property) {
    if (!data) return undefined;

    const key = Object.keys(data).find(
        item => item.toLowerCase() === property.toLowerCase()
    );

    return key ? data[key] : undefined;
}

function reportFormat(value) {
    if (value === null || value === undefined || value === "") {
        return "-";
    }

    if (typeof value === "boolean") {
        return value ? "Yes" : "No";
    }

    if (typeof value === "number") {
        return value.toLocaleString();
    }

    return String(value);
}

function reportFormatDate(value) {
    if (!value) return "-";

    const date = new Date(value);

    return Number.isNaN(date.getTime())
        ? "-"
        : date.toLocaleString();
}

function reportElement(tag, text, className) {
    const element = document.createElement(tag);

    if (text !== undefined && text !== null) {
        element.textContent = String(text);
    }

    if (className) {
        element.className = className;
    }

    return element;
}

function reportAddSummary(container, items) {
    if (!items || !items.length) return;

    const cards = reportElement("div", null, "cards");

    items.forEach(item => {
        const card = reportElement("div", null, "card");

        card.appendChild(reportElement("h3", item.label));
        card.appendChild(
            reportElement("div", reportFormat(item.value), "value")
        );

        cards.appendChild(card);
    });

    container.appendChild(cards);
}

function reportAddBreakdown(container, title, items, labelKey) {
    if (!Array.isArray(items) || !items.length) return;

    const panel = reportElement("div", null, "panel");
    panel.appendChild(reportElement("h3", title));

    const wrapper = reportElement("div", null, "table-wrapper");
    const table = document.createElement("table");
    const head = document.createElement("thead");
    const headerRow = document.createElement("tr");

    ["Category / Status", "Count"].forEach(label => {
        headerRow.appendChild(reportElement("th", label));
    });

    head.appendChild(headerRow);
    table.appendChild(head);

    const body = document.createElement("tbody");

    items.forEach(item => {
        const row = document.createElement("tr");

        row.appendChild(
            reportElement("td", reportFormat(reportGet(item, labelKey)))
        );

        row.appendChild(
            reportElement("td", reportFormat(reportGet(item, "count")))
        );

        body.appendChild(row);
    });

    table.appendChild(body);
    wrapper.appendChild(table);
    panel.appendChild(wrapper);
    container.appendChild(panel);
}

function reportAddTable(container, title, items, columns) {
    if (!Array.isArray(items)) return;

    const panel = reportElement("div", null, "panel");
    panel.appendChild(reportElement("h3", title));

    if (!items.length) {
        panel.appendChild(reportElement("p", "No records found.", "empty"));
        container.appendChild(panel);
        return;
    }

    const wrapper = reportElement("div", null, "table-wrapper");
    const table = document.createElement("table");
    const head = document.createElement("thead");
    const headerRow = document.createElement("tr");

    columns.forEach(column => {
        headerRow.appendChild(reportElement("th", column.label));
    });

    head.appendChild(headerRow);
    table.appendChild(head);

    const body = document.createElement("tbody");

    items.forEach(item => {
        const row = document.createElement("tr");

        columns.forEach(column => {
            const value = reportGet(item, column.key);
            const displayValue = column.date
                ? reportFormatDate(value)
                : reportFormat(value);

            row.appendChild(reportElement("td", displayValue));
        });

        body.appendChild(row);
    });

    table.appendChild(body);
    wrapper.appendChild(table);
    panel.appendChild(wrapper);
    container.appendChild(panel);
}

function reportAddSection(container, title, summary, content) {
    if (!content) return;

    const section = reportElement("section", null, "report-section");
    section.appendChild(reportElement("h2", title));

    reportAddSummary(section, summary);
    container.appendChild(section);
}

function renderFarmerReport(container, data) {
    if (!data) return;

    const section = reportElement("section", null, "report-section");
    section.appendChild(reportElement("h2", "Farmer Reports"));

    reportAddSummary(section, [
        { label: "Total Farmers", value: reportGet(data, "totalFarmers") },
        { label: "Active Farmers", value: reportGet(data, "activeFarmers") },
        { label: "Inactive Farmers", value: reportGet(data, "inactiveFarmers") },
        { label: "Supply Requests", value: reportGet(data, "supplyRequests") }
    ]);

    reportAddBreakdown(
        section,
        "Supply Requests by Status",
        reportGet(data, "requestsByStatus"),
        "status"
    );

    reportAddTable(
        section,
        "Recent Farmer Registrations",
        reportGet(data, "recentFarmers"),
        [
            { label: "Farmer ID", key: "id" },
            { label: "Full Name", key: "fullName" },
            { label: "District", key: "district" },
            { label: "Active", key: "isActive" },
            { label: "Registered", key: "createdAtUtc", date: true }
        ]
    );

    container.appendChild(section);
}

function renderSupplyReport(container, data) {
    if (!data) return;

    const section = reportElement("section", null, "report-section");
    section.appendChild(reportElement("h2", "Supply Reports"));

    reportAddSummary(section, [
        { label: "Total Products", value: reportGet(data, "totalProducts") },
        { label: "Inventory Records", value: reportGet(data, "totalSupplierInventoryRecords") },
        { label: "Suppliers with Inventory", value: reportGet(data, "totalSuppliersWithInventory") },
        { label: "Free Stock", value: reportGet(data, "totalFreeStock") },
        { label: "Committed Stock", value: reportGet(data, "totalCommittedStock") },
        { label: "Supply Requests", value: reportGet(data, "supplyRequests") }
    ]);

    reportAddBreakdown(
        section,
        "Products by Category",
        reportGet(data, "productsByCategory"),
        "category"
    );

    container.appendChild(section);
}

function renderQuotationReport(container, data) {
    if (!data) return;

    const section = reportElement("section", null, "report-section");
    section.appendChild(reportElement("h2", "Quotation Reports"));

    reportAddSummary(section, [
        { label: "Total Quotations", value: reportGet(data, "totalQuotations") }
    ]);

    reportAddBreakdown(
        section,
        "Verification Status",
        reportGet(data, "byVerificationStatus"),
        "status"
    );

    reportAddBreakdown(
        section,
        "Order Selection Status",
        reportGet(data, "byOrderSelectionStatus"),
        "status"
    );

    reportAddTable(
        section,
        "Recent Quotations",
        reportGet(data, "recentQuotations"),
        [
            { label: "Quotation ID", key: "quotationID" },
            { label: "Request ID", key: "requestID" },
            { label: "Supplier ID", key: "supplierID" },
            { label: "Product ID", key: "productID" },
            { label: "Price per Unit", key: "pricePerUnit" },
            { label: "Stock", key: "stockQuantity" },
            { label: "Verification", key: "verificationStatus" },
            { label: "Order Selection", key: "orderSelectionStatus" },
            { label: "Created", key: "createdAt", date: true }
        ]
    );

    container.appendChild(section);
}

function renderOrderReport(container, data) {
    if (!data) return;

    const section = reportElement("section", null, "report-section");
    section.appendChild(reportElement("h2", "Order Reports"));

    reportAddSummary(section, [
        { label: "Total Orders", value: reportGet(data, "totalOrders") },
        { label: "Total Agreed Amount", value: reportGet(data, "totalAgreedAmount") }
    ]);

    reportAddBreakdown(
        section,
        "Orders by Status",
        reportGet(data, "byStatus"),
        "status"
    );

    reportAddTable(
        section,
        "Recent Orders",
        reportGet(data, "recentOrders"),
        [
            { label: "Order ID", key: "id" },
            { label: "Farmer ID", key: "farmerId" },
            { label: "Supply Request ID", key: "supplyRequestId" },
            { label: "Agreed Amount", key: "agreedAmount" },
            { label: "Status", key: "status" },
            { label: "Confirmed", key: "confirmedAtUtc", date: true }
        ]
    );

    container.appendChild(section);
}

function renderOfficerActivityReport(container, data) {
    if (!data) return;

    const section = reportElement("section", null, "report-section");
    section.appendChild(reportElement("h2", "Officer Activity"));

    reportAddSummary(section, [
        { label: "Total Recommendations", value: reportGet(data, "totalRecommendations") },
        { label: "Admin Audit Records", value: reportGet(data, "totalAdminAuditRecords") }
    ]);

    reportAddBreakdown(
        section,
        "Recommendations by Status",
        reportGet(data, "recommendationsByStatus"),
        "status"
    );

    reportAddTable(
        section,
        "Recent Recommendations",
        reportGet(data, "recentRecommendations"),
        [
            { label: "Recommendation ID", key: "recommendationId" },
            { label: "Officer ID", key: "officerId" },
            { label: "Title", key: "title" },
            { label: "Category", key: "category" },
            { label: "Status", key: "status" },
            { label: "Created", key: "createdAt", date: true }
        ]
    );

    reportAddBreakdown(
        section,
        "Admin Audit Actions",
        reportGet(data, "auditActions"),
        "action"
    );

    reportAddTable(
        section,
        "Recent Admin Audit Records",
        reportGet(data, "recentAuditRecords"),
        [
            { label: "Audit ID", key: "auditLogId" },
            { label: "Action", key: "action" },
            { label: "Officer ID", key: "officerId" },
            { label: "Previous Status", key: "previousStatus" },
            { label: "New Status", key: "newStatus" },
            { label: "Date", key: "createdAtUtc", date: true }
        ]
    );

    container.appendChild(section);
}

async function loadAdminReports() {
    const status = document.getElementById("page-status");
    const results = document.getElementById("report-results");
    const generated = document.getElementById("report-generated");
    const button = document.getElementById("apply-report-filters");

    if (!status || !results) return;

    const fromDate = document.getElementById("report-from-date")?.value || "";
    const toDate = document.getElementById("report-to-date")?.value || "";
    const category = document.getElementById("report-category")?.value || "all";

    if (fromDate && toDate && fromDate > toDate) {
        status.textContent = "From Date cannot be later than To Date.";
        status.className = "status error";
        return;
    }

    status.textContent = "Generating reports...";
    status.className = "status";

    if (button) button.disabled = true;

    try {
        const data = await adminApi.getReports({
            fromDate,
            toDate,
            category
        });

        results.replaceChildren();

        renderFarmerReport(results, reportGet(data, "farmerReport"));
        renderSupplyReport(results, reportGet(data, "supplyReport"));
        renderQuotationReport(results, reportGet(data, "quotationReport"));
        renderOrderReport(results, reportGet(data, "orderReport"));
        renderOfficerActivityReport(
            results,
            reportGet(data, "officerActivityReport")
        );

        if (!results.children.length) {
            results.appendChild(
                reportElement(
                    "p",
                    "No report sections were returned.",
                    "empty"
                )
            );
        }

        const generatedAt = reportGet(data, "generatedAtUtc");

        if (generated) {
            generated.textContent = generatedAt
                ? "Report generated: " + reportFormatDate(generatedAt)
                : "";
        }

        status.textContent = "Reports generated successfully.";
        status.className = "status success";
    } catch (error) {
        results.replaceChildren();

        status.textContent = error.message || "Unable to load reports.";
        status.className = "status error";
    } finally {
        if (button) button.disabled = false;
    }
}

function resetAdminReportFilters() {
    const fromDate = document.getElementById("report-from-date");
    const toDate = document.getElementById("report-to-date");
    const category = document.getElementById("report-category");

    if (fromDate) fromDate.value = "";
    if (toDate) toDate.value = "";
    if (category) category.value = "all";

    loadAdminReports();
}
// Admin Profile - displays non-sensitive signed-in user information.
function initializeAdminProfilePage() {
    const tableBody = document.getElementById("admin-profile-details");
    const status = document.getElementById("profile-status");
    if (!tableBody || !status) return;

    const user = typeof getCurrentUser === "function" ? getCurrentUser() : null;

    if (!user || typeof user !== "object") {
        status.textContent = "Administrator session information is unavailable. Please sign in again.";
        status.className = "status error";
        return;
    }

    const allowedLabels = {
        userId: "User ID",
        id: "User ID",
        firstName: "First Name",
        lastName: "Last Name",
        fullName: "Full Name",
        name: "Name",
        email: "Email",
        role: "Role",
        phoneNumber: "Phone Number"
    };

    Object.entries(allowedLabels).forEach(([key, label]) => {
        const value = user[key] ?? user[key.charAt(0).toUpperCase() + key.slice(1)];
        if (value === undefined || value === null || value === "") return;

        const row = document.createElement("tr");
        const heading = document.createElement("th");
        const cell = document.createElement("td");

        heading.textContent = label;
        cell.textContent = String(value);
        row.append(heading, cell);
        tableBody.appendChild(row);
    });

    if (!tableBody.children.length) {
        status.textContent = "No displayable profile details were found in the current session.";
        status.className = "status";
        return;
    }

    status.textContent = "Profile information loaded from your current login session.";
    status.className = "status success";
}
