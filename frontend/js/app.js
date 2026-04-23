(() => {
    const state = {
        page: 1,
        pageSize: APP_CONFIG.PAGE_SIZE,
        search: "",
        department: "",
        status: "",
        sortBy: "createdAt",
        sortDir: "desc",
        pendingDeleteId: null
    };

    let employeeModal;
    let viewModal;
    let deleteModal;
    let toast;

    async function handleLogin(event) {
        event.preventDefault();
        hideAuthErrors();
        clearFieldErrors(["loginUsername", "loginPassword"]);
        toggleButtonLoading("loginBtn", "loginSpinner", true);

        const payload = {
            username: document.getElementById("loginUsername").value.trim(),
            password: document.getElementById("loginPassword").value
        };

        const errors = ValidationService.validateLogin(payload);
        if (Object.keys(errors).length) {
            showFieldErrors(errors);
            toggleButtonLoading("loginBtn", "loginSpinner", false);
            return;
        }

        try {
            const result = await AuthService.login(payload);

            toggleApp(true);
            UIService.setNavigation("dashboard");
            await loadDashboard();
            await loadEmployees();
            showToast("Login Successful", result.message);
        } catch (error) {
            showAuthError("loginError", "loginErrorMessage", error.message || "Login failed.");
        } finally {
            toggleButtonLoading("loginBtn", "loginSpinner", false);
        }
    }

    async function handleRegister(event) {
        event.preventDefault();
        hideAuthErrors();
        clearFieldErrors(["registerUsername", "registerPassword", "registerRole"]);
        toggleButtonLoading("signupBtn", "signupSpinner", true);

        const payload = {
            username: document.getElementById("registerUsername").value.trim(),
            password: document.getElementById("registerPassword").value,
            role: document.getElementById("registerRole").value
        };

        const errors = ValidationService.validateRegister(payload);
        if (Object.keys(errors).length) {
            showFieldErrors(errors);
            toggleButtonLoading("signupBtn", "signupSpinner", false);
            return;
        }

        try {
            const result = await AuthService.signup(payload);

            showToast("Account Created", result.message);
            document.getElementById("registerForm").reset();
            showSection("login");
        } catch (error) {
            if (error.status === 409) {
                showFieldErrors({ registerUsername: error.message || "Username already exists." });
            } else {
                showAuthError("signupError", "signupErrorMessage", error.message || "Registration failed.");
            }
        } finally {
            toggleButtonLoading("signupBtn", "signupSpinner", false);
        }
    }

    async function loadDashboard() {
        const summary = await DashboardService.getSummary();
        UIService.renderDashboard(summary);
        UIService.applyRoleUI();
    }

    async function loadEmployees() {
        const result = await EmployeeService.getAll(state);
        UIService.renderEmployeeTable(result);
        UIService.renderPagination(result, state.page, async page => {
            state.page = page;
            await loadEmployees();
        });
        UIService.applyRoleUI();
    }

    function showSection(section) {
        document.getElementById("loginSection").style.display = section === "login" ? "block" : "none";
        document.getElementById("signupSection").style.display = section === "signup" ? "block" : "none";
    }

    function toggleApp(isAuthenticated) {
        document.getElementById("loginSection").style.display = isAuthenticated ? "none" : "block";
        document.getElementById("signupSection").style.display = "none";
        document.getElementById("appSection").style.display = isAuthenticated ? "block" : "none";
    }

    function logout() {
        AuthService.logout();
        toggleApp(false);
        showSection("login");
    }

    function openAddModal() {
        document.getElementById("employeeForm").reset();
        document.getElementById("employeeId").value = "";
        document.getElementById("employeeModalTitle").innerHTML = '<i class="bi bi-person-plus-fill me-2"></i>Add Employee';
        document.getElementById("formError").classList.add("d-none");
        clearFieldErrors(["firstName", "lastName", "email", "department", "jobTitle", "salary", "joinDate", "employeeStatus"]);
        employeeModal.show();
    }

    async function handleTableAction(event) {
        const button = event.target.closest("button[data-action]");
        if (!button) {
            return;
        }

        const id = Number(button.dataset.id);
        const action = button.dataset.action;
        const employee = await EmployeeService.getById(id);

        if (action === "view") {
            UIService.populateViewModal(employee);
            viewModal.show();
            return;
        }

        if (action === "edit") {
            document.getElementById("employeeId").value = employee.id;
            document.getElementById("employeeModalTitle").innerHTML = '<i class="bi bi-pencil-square me-2"></i>Edit Employee';
            document.getElementById("firstName").value = employee.firstName;
            document.getElementById("lastName").value = employee.lastName;
            document.getElementById("email").value = employee.email;
            document.getElementById("department").value = employee.department;
            document.getElementById("jobTitle").value = employee.jobTitle;
            document.getElementById("salary").value = employee.salary;
            document.getElementById("joinDate").value = employee.joinDate.slice(0, 10);
            document.getElementById("employeeStatus").value = employee.status;
            document.getElementById("formError").classList.add("d-none");
            clearFieldErrors(["firstName", "lastName", "email", "department", "jobTitle", "salary", "joinDate", "employeeStatus"]);
            employeeModal.show();
            return;
        }

        if (action === "delete") {
            state.pendingDeleteId = id;
            document.getElementById("deleteEmployeeName").textContent = employee.fullName;
            deleteModal.show();
        }
    }

    async function confirmDelete() {
        if (!state.pendingDeleteId) {
            return;
        }

        await EmployeeService.remove(state.pendingDeleteId);
        state.pendingDeleteId = null;
        deleteModal.hide();
        await loadDashboard();
        await loadEmployees();
        showToast("Employee Deleted", "Employee removed successfully.");
    }

    async function handleEmployeeSubmit(event) {
        event.preventDefault();
        clearFieldErrors(["firstName", "lastName", "email", "department", "jobTitle", "salary", "joinDate", "employeeStatus"]);

        const payload = {
            firstName: document.getElementById("firstName").value.trim(),
            lastName: document.getElementById("lastName").value.trim(),
            email: document.getElementById("email").value.trim(),
            department: document.getElementById("department").value.trim(),
            jobTitle: document.getElementById("jobTitle").value.trim(),
            salary: Number(document.getElementById("salary").value),
            joinDate: document.getElementById("joinDate").value,
            status: document.getElementById("employeeStatus").value
        };

        const errors = ValidationService.validateEmployee(payload);
        if (Object.keys(errors).length) {
            showFieldErrors(errors);
            return;
        }

        try {
            const id = document.getElementById("employeeId").value;
            if (id) {
                await EmployeeService.update(id, payload);
                showToast("Employee Updated", "Employee details saved successfully.");
            } else {
                await EmployeeService.add(payload);
                showToast("Employee Added", "Employee created successfully.");
            }

            employeeModal.hide();
            await loadDashboard();
            await loadEmployees();
        } catch (error) {
            if (error.status === 409) {
                showFieldErrors({ email: error.message || "Email already exists." });
            } else {
                showFormError(ValidationService.mapServerErrors(error));
            }
        }
    }

    function showFormError(message) {
        const formError = document.getElementById("formError");
        formError.textContent = message;
        formError.classList.remove("d-none");
    }

    function bindFilters() {
        document.getElementById("searchInput").addEventListener("input", async event => {
            state.search = event.target.value;
            state.page = 1;
            await loadEmployees();
        });

        document.getElementById("departmentInput").addEventListener("input", async event => {
            state.department = event.target.value;
            state.page = 1;
            await loadEmployees();
        });

        document.getElementById("statusFilter").addEventListener("change", async event => {
            state.status = event.target.value;
            state.page = 1;
            await loadEmployees();
        });

        document.getElementById("sortBy").addEventListener("change", async event => {
            state.sortBy = event.target.value;
            await loadEmployees();
        });

        document.getElementById("sortDir").addEventListener("change", async event => {
            state.sortDir = event.target.value;
            await loadEmployees();
        });
    }

    function bindNavigation() {
        document.getElementById("navDashboard").addEventListener("click", event => {
            event.preventDefault();
            UIService.setNavigation("dashboard");
        });

        document.getElementById("navEmployees").addEventListener("click", async event => {
            event.preventDefault();
            UIService.setNavigation("employees");
            await loadEmployees();
        });
    }

    function bindTogglePassword() {
        document.querySelectorAll(".toggle-password").forEach(button => {
            button.addEventListener("click", () => {
                const input = button.parentElement.querySelector(".password-input");
                const icon = button.querySelector("i");
                const isPassword = input.type === "password";
                input.type = isPassword ? "text" : "password";
                icon.className = isPassword ? "bi bi-eye-slash" : "bi bi-eye";
            });
        });
    }

    function hideAuthErrors() {
        document.getElementById("loginError").classList.add("d-none");
        document.getElementById("signupError").classList.add("d-none");
    }

    function showAuthError(containerId, messageId, message) {
        document.getElementById(messageId).textContent = message;
        document.getElementById(containerId).classList.remove("d-none");
    }

    function showFieldErrors(errors) {
        Object.entries(errors).forEach(([fieldId, message]) => {
            const input = document.getElementById(fieldId);
            const error = document.getElementById(`${fieldId}Error`);

            if (input) {
                input.classList.add("is-invalid");
            }

            if (error) {
                error.textContent = message;
                error.classList.remove("d-none");
            }
        });
    }

    function clearFieldErrors(fieldIds) {
        fieldIds.forEach(fieldId => {
            const input = document.getElementById(fieldId);
            const error = document.getElementById(`${fieldId}Error`);

            if (input) {
                input.classList.remove("is-invalid");
            }

            if (error) {
                error.textContent = "";
                error.classList.add("d-none");
            }
        });
    }

    function toggleButtonLoading(buttonId, spinnerId, isLoading) {
        document.getElementById(buttonId).disabled = isLoading;
        document.getElementById(spinnerId).classList.toggle("d-none", !isLoading);
    }

    function showToast(title, message) {
        document.getElementById("toastTitle").textContent = title;
        document.getElementById("toastMessage").textContent = message;
        toast.show();
    }

    document.addEventListener("DOMContentLoaded", () => {
        employeeModal = new bootstrap.Modal(document.getElementById("employeeModal"));
        viewModal = new bootstrap.Modal(document.getElementById("viewModal"));
        deleteModal = new bootstrap.Modal(document.getElementById("deleteModal"));
        toast = new bootstrap.Toast(document.getElementById("toast"));

        document.getElementById("loginForm").addEventListener("submit", handleLogin);
        document.getElementById("registerForm").addEventListener("submit", handleRegister);
        document.getElementById("showSignup").addEventListener("click", event => {
            event.preventDefault();
            showSection("signup");
        });
        document.getElementById("showLogin").addEventListener("click", event => {
            event.preventDefault();
            showSection("login");
        });
        document.getElementById("logoutBtn").addEventListener("click", logout);
        document.getElementById("addEmployeeBtn").addEventListener("click", openAddModal);
        document.getElementById("employeeTableBody").addEventListener("click", handleTableAction);
        document.getElementById("employeeForm").addEventListener("submit", handleEmployeeSubmit);
        document.getElementById("confirmDeleteBtn").addEventListener("click", confirmDelete);

        bindFilters();
        bindNavigation();
        bindTogglePassword();
        showSection("login");
    });
})();
