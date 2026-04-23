using EMS.API.Dtos;

namespace EMS.API.Services;

public interface IEmployeeService
{
    Task<PagedResult<EmployeeResponseDto>> GetAllAsync(EmployeeQueryParams queryParams, CancellationToken cancellationToken = default);
    Task<EmployeeResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<DashboardSummaryDto> GetDashboardAsync(CancellationToken cancellationToken = default);
    Task<(bool Success, string Message, EmployeeResponseDto? Employee)> CreateAsync(EmployeeRequestDto request, CancellationToken cancellationToken = default);
    Task<(bool Success, string Message, EmployeeResponseDto? Employee)> UpdateAsync(int id, EmployeeRequestDto request, CancellationToken cancellationToken = default);
    Task<(bool Success, string Message)> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
