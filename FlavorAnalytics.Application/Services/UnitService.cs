using FlavorAnalytics.Application.Interfaces;
using FlavorAnalytics.Domain.Entities;

namespace FlavorAnalytics.Application.Services;

public class UnitService(IUnitRepository unitRepository) : IUnitService
{
    public async Task<IEnumerable<Unit>> GetAllAsync() => await unitRepository.GetAllAsync();
    public async Task<Unit?> GetByIdAsync(int id) => await unitRepository.GetByIdAsync(id);
    public async Task<int> CreateAsync(Unit unit) => await unitRepository.AddAsync(unit);
    public async Task UpdateAsync(Unit unit) => await unitRepository.UpdateAsync(unit);
    public async Task DeleteAsync(int id) => await unitRepository.DeleteAsync(id);
}