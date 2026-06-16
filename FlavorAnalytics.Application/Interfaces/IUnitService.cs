using FlavorAnalytics.Domain.Entities;

namespace FlavorAnalytics.Application.Interfaces;

public interface IUnitService
{
    Task<IEnumerable<Unit>> GetAllAsync();
    Task<Unit?> GetByIdAsync(int id);
    Task<int> CreateAsync(Unit unit);
    Task UpdateAsync(Unit unit);
    Task DeleteAsync(int id);
}
