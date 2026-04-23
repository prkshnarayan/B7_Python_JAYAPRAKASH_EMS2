window.StorageService = (() => {
    function buildHeaders(includeAuth = true) {
        const headers = { "Content-Type": "application/json" };
        if (includeAuth && window.AuthService?.getToken()) {
            headers.Authorization = `Bearer ${window.AuthService.getToken()}`;
        }
        return headers;
    }

    async function request(path, options = {}, includeAuth = true) {
        const response = await fetch(`${APP_CONFIG.API_BASE_URL}${path}`, {
            ...options,
            headers: {
                ...buildHeaders(includeAuth),
                ...(options.headers || {})
            }
        });

        const contentType = response.headers.get("content-type") || "";
        const body = contentType.includes("application/json") ? await response.json() : null;

        if (!response.ok) {
            const message = body?.message || body?.title || "Something went wrong.";
            throw { status: response.status, message, body };
        }

        return body;
    }

    function toQuery(params) {
        const query = new URLSearchParams();
        Object.entries(params).forEach(([key, value]) => {
            if (value !== undefined && value !== null && value !== "") {
                query.append(key, value);
            }
        });
        return query.toString();
    }

    return {
        login: payload => request("/auth/login", { method: "POST", body: JSON.stringify(payload) }, false),
        register: payload => request("/auth/register", { method: "POST", body: JSON.stringify(payload) }, false),
        getAll: query => request(`/employees?${toQuery(query)}`),
        getById: id => request(`/employees/${id}`),
        add: payload => request("/employees", { method: "POST", body: JSON.stringify(payload) }),
        update: (id, payload) => request(`/employees/${id}`, { method: "PUT", body: JSON.stringify(payload) }),
        remove: id => request(`/employees/${id}`, { method: "DELETE" }),
        getDashboard: () => request("/employees/dashboard")
    };
})();
