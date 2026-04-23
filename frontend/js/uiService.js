window.UIService = (() => {
    const departmentColorMap = {
        Engineering: "background:#dbeafe;color:#1d4ed8;",
        Marketing: "background:#fef3c7;color:#a16207;",
        HR: "background:#d1fae5;color:#0f766e;",
        Finance: "background:#fee2e2;color:#b91c1c;",
        Operations: "background:#ede9fe;color:#6d28d9;"
    };

    function renderDashboard(summary) {
        const cards = [
            { title: "Total Employees", value: summary.totalEmployees, borderClass: "border-start-primary", textClass: "text-primary" },
            { title: "Active Employees", value: summary.activeEmployees, borderClass: "border-start-success", textClass: "text-success" },
            { title: "Inactive Employees", value: summary.inactiveEmployees, borderClass: "border-start-warning", textClass: "text-warning" },
            { title: "Departments", value: summary.totalDepartments, borderClass: "border-start-info", textClass: "text-info" }
        ];

        document.getElementById("dashboardCards").innerHTML = cards.map(card => `
            <div class="col-xl-3 col-md-6 mb-4">
                <div class="card dashboard-card ${card.borderClass} shadow h-100 py-2">
                    <div class="card-body">
                        <div class="row align-items-center">
                            <div class="col">
                                <div class="text-xs fw-bold ${card.textClass} text-uppercase mb-1">${card.title}</div>
                                <div class="h2 mb-0 fw-bold text-dark">${card.value}</div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>`).join("");

        document.getElementById("departmentBreakdown").innerHTML = summary.departmentBreakdown.map(item => `
            <div class="department-row">
                <span class="dept-chip" style="${departmentColorMap[item.department] || "background:#e5e7eb;color:#374151;"}">${item.department}</span>
                <div class="dept-track">
                    <div class="dept-fill" style="width:${item.percentage}%"></div>
                </div>
                <span class="dept-count">${item.count}</span>
            </div>`).join("");

        document.getElementById("recentEmployees").innerHTML = summary.recentEmployees.map(employee => `
            <div class="list-group-item">
                <div class="d-flex align-items-center gap-3">
                    <div class="recent-avatar">${getInitials(employee.fullName)}</div>
                    <div>
                        <div class="fs-4 fw-semibold text-dark">${employee.fullName}</div>
                        <div class="d-flex gap-2 flex-wrap mt-2">
                            <span class="dept-badge" style="${departmentColorMap[employee.department] || "background:#e5e7eb;color:#374151;"}">${employee.department}</span>
                            <span class="status-badge ${employee.status === "Active" ? "status-active" : "status-inactive"}">${employee.status}</span>
                        </div>
                    </div>
                </div>
            </div>`).join("");
    }

    function renderEmployeeTable(pagedResult) {
        const tbody = document.getElementById("employeeTableBody");

        if (!pagedResult.items.length) {
            tbody.innerHTML = `<tr><td colspan="9" class="text-center text-muted py-4">No employees found.</td></tr>`;
        } else {
            tbody.innerHTML = pagedResult.items.map(employee => `
                <tr>
                    <td>${employee.id}</td>
                    <td>${employee.fullName}</td>
                    <td>${employee.email}</td>
                    <td><span class="dept-badge" style="${departmentColorMap[employee.department] || "background:#e5e7eb;color:#374151;"}">${employee.department}</span></td>
                    <td>${employee.jobTitle}</td>
                    <td>INR ${Number(employee.salary).toLocaleString()}</td>
                    <td>${formatDate(employee.joinDate)}</td>
                    <td><span class="status-badge ${employee.status === "Active" ? "status-active" : "status-inactive"}">${employee.status}</span></td>
                    <td>
                        <div class="employee-action-group">
                            <button class="btn btn-sm btn-outline-primary" data-action="view" data-id="${employee.id}">View</button>
                            <button class="btn btn-sm btn-outline-success admin-only" data-action="edit" data-id="${employee.id}">Edit</button>
                            <button class="btn btn-sm btn-outline-danger admin-only" data-action="delete" data-id="${employee.id}">Delete</button>
                        </div>
                    </td>
                </tr>`).join("");
        }

        document.getElementById("recordLabel").textContent = `Showing ${pagedResult.startItem}-${pagedResult.endItem} of ${pagedResult.totalCount} employees`;
    }

    function renderPagination(pagedResult, currentPage, onPageChange) {
        const bar = document.getElementById("paginationBar");
        bar.innerHTML = "";

        const totalPages = pagedResult.totalPages || 1;
        for (let page = 1; page <= totalPages; page += 1) {
            const button = document.createElement("button");
            button.className = `btn btn-outline-primary btn-sm ${page === currentPage ? "active" : ""}`;
            button.textContent = page;
            button.addEventListener("click", () => onPageChange(page));
            bar.appendChild(button);
        }
    }

    function applyRoleUI() {
        const isAdmin = AuthService.isAdmin();
        document.querySelectorAll(".admin-only").forEach(element => {
            element.classList.toggle("d-none", !isAdmin);
        });
        document.getElementById("addEmployeeBtn").classList.toggle("d-none", !isAdmin);
        document.getElementById("viewerNotice").classList.toggle("d-none", isAdmin);
    }

    function populateViewModal(employee) {
        document.getElementById("viewFirstName").textContent = employee.firstName;
        document.getElementById("viewLastName").textContent = employee.lastName;
        document.getElementById("viewEmail").textContent = employee.email;
        document.getElementById("viewDepartment").textContent = employee.department;
        document.getElementById("viewJobTitle").textContent = employee.jobTitle;
        document.getElementById("viewSalary").textContent = `INR ${Number(employee.salary).toLocaleString()}`;
        document.getElementById("viewJoinDate").textContent = formatDate(employee.joinDate);
        document.getElementById("viewStatus").textContent = employee.status;
    }

    function setNavigation(activeView) {
        document.getElementById("navDashboard").classList.toggle("active", activeView === "dashboard");
        document.getElementById("navEmployees").classList.toggle("active", activeView === "employees");
        document.getElementById("dashboardView").style.display = activeView === "dashboard" ? "block" : "none";
        document.getElementById("employeeListView").style.display = activeView === "employees" ? "block" : "none";
    }

    function getInitials(fullName) {
        return fullName.split(" ").map(part => part[0]).join("").slice(0, 2).toUpperCase();
    }

    function formatDate(value) {
        return new Date(value).toLocaleDateString();
    }

    return {
        renderDashboard,
        renderEmployeeTable,
        renderPagination,
        applyRoleUI,
        populateViewModal,
        setNavigation
    };
})();
