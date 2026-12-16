(function () {
    const token = localStorage.getItem("jwtToken");
    let user = null;

    try {
        user = JSON.parse(localStorage.getItem("currentUser") || "null");
    } catch {
        user = null;
    }

    const requiredRole = document.body.dataset.requiredRole;

    if (!token || !user || user.role !== requiredRole) {
        window.location.replace("/index.html");
    }
})();
