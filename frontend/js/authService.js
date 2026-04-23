window.AuthService = (() => {
    let session = {
        token: "",
        username: "",
        role: ""
    };

    async function login(credentials) {
        const result = await StorageService.login(credentials);
        if (result.success) {
            session = {
                token: result.token,
                username: result.username,
                role: result.role
            };
        }
        return result;
    }

    async function signup(payload) {
        return StorageService.register(payload);
    }

    function logout() {
        session = { token: "", username: "", role: "" };
    }

    function getToken() {
        return session.token;
    }

    function getRole() {
        return session.role;
    }

    function isAuthenticated() {
        return Boolean(session.token);
    }

    function isAdmin() {
        return session.role === "Admin";
    }

    function getUsername() {
        return session.username;
    }

    return {
        login,
        signup,
        logout,
        getToken,
        getRole,
        getUsername,
        isAuthenticated,
        isAdmin
    };
})();
