window.EmployeeService = {
    getAll: query => StorageService.getAll(query),
    getById: id => StorageService.getById(id),
    add: payload => StorageService.add(payload),
    update: (id, payload) => StorageService.update(id, payload),
    remove: id => StorageService.remove(id)
};
