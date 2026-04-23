window.ValidationService = {
    validateEmployee(payload) {
        const errors = {};

        if (!payload.firstName) {
            errors.firstName = "First name is required.";
        }

        if (!payload.lastName) {
            errors.lastName = "Last name is required.";
        }

        if (!payload.email) {
            errors.email = "Email is required.";
        } else if (!/\S+@\S+\.\S+/.test(payload.email)) {
            errors.email = "Enter a valid email address.";
        }

        if (!payload.department) {
            errors.department = "Department is required.";
        }

        if (!payload.jobTitle) {
            errors.jobTitle = "Job title is required.";
        }

        if (!payload.salary && payload.salary !== 0) {
            errors.salary = "Salary is required.";
        } else if (payload.salary < 0) {
            errors.salary = "Salary cannot be negative.";
        }

        if (!payload.joinDate) {
            errors.joinDate = "Join date is required.";
        }

        if (!payload.status) {
            errors.employeeStatus = "Status is required.";
        }

        return errors;
    },
    validateLogin(payload) {
        const errors = {};

        if (!payload.username) {
            errors.loginUsername = "Username is required.";
        }

        if (!payload.password) {
            errors.loginPassword = "Password is required.";
        }

        return errors;
    },
    validateRegister(payload) {
        const errors = {};

        if (!payload.username) {
            errors.registerUsername = "Username is required.";
        }

        if (!payload.password) {
            errors.registerPassword = "Password is required.";
        } else if (payload.password.length < 6) {
            errors.registerPassword = "Password must be at least 6 characters.";
        }

        if (!payload.role) {
            errors.registerRole = "Role is required.";
        }

        return errors;
    },
    mapServerErrors(error) {
        if (error.status === 409) {
            return error.message;
        }
        return "Unable to save employee.";
    }
};
