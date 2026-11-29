
async function adminApiRequest(path, options = {}) {
    const response = await fetch(`/api/admin${path}`, {
        ...options,
        credentials: "same-origin",
        headers: {
            "Content-Type": "application/json",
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
        const message =
            data && typeof data === "object"
                ? data.message || data.title
                : null;

        throw new Error(
            message || `Request failed with HTTP ${response.status}.`
        );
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

    getUsers() {
        return adminApiRequest("/users");
    }
};
