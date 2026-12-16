async function adminApiRequest(path, options = {}) {
    const token = localStorage.getItem("jwtToken");

    const response = await fetch(`/api/admin${path}`, {
        ...options,
        credentials: "same-origin",
        headers: {
            "Content-Type": "application/json",
            ...(token ? { Authorization: `Bearer ${token}` } : {}),
            ...(options.headers || {})
        }
    });

    const contentType = response.headers.get("content-type") || "";
    let data = null;

    if (contentType.includes("application/json")) {
        data = await response.json();
    } else {
        data = await response.text();
    }

    if (!response.ok) {
        const message = data && typeof data === "object"
            ? data.message || data.title
            : null;

        throw new Error(message || `Request failed with HTTP ${response.status}.`);
    }

    return data;
}

const adminApi = {
    getDashboard() {
        return adminApiRequest("/dashboard");
    },

    getOfficers() {
        return adminApiRequest("/officers");
    },

    getOfficerById(officerId) {
        return adminApiRequest(`/officers/${officerId}`);
    },

    updateOfficerStatus(officerId, isActive) {
        return adminApiRequest(`/officers/${officerId}/status`, {
            method: "PATCH",
            body: JSON.stringify({ isActive })
        });
    },

    getUsers(filters = {}) {
        const query = new URLSearchParams();

        if (filters.search) query.set("search", filters.search);
        if (filters.role) query.set("role", filters.role);

        const suffix = query.toString();
        return adminApiRequest(`/users${suffix ? `?${suffix}` : ""}`);
    },

    registerOfficer(payload) {
        return adminApiRequest("/users/register-officer", {
            method: "POST",
            body: JSON.stringify(payload)
        });
    },
    getReports(filters = {}) {
        const query = new URLSearchParams();

        if (filters.fromDate) query.set("fromDate", filters.fromDate);
        if (filters.toDate) query.set("toDate", filters.toDate);
        if (filters.category) query.set("category", filters.category);

        const suffix = query.toString();
        return adminApiRequest(`/reports${suffix ? `?${suffix}` : ""}`);
    },

    getAuditLogs() {
        return adminApiRequest("/monitoring/audit-logs");
    }
};
