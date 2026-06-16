using FlavorAnalytics.Application.Interfaces;
using FlavorAnalytics.Domain.Entities;

namespace FlavorAnalytics.Application.Services;

public class CategoryService(ICategoryRepository categoryRepository) : ICategoryService
{
    public async Task<IEnumerable<Category>> GetAllAsync() => await categoryRepository.GetAllAsync();
    public async Task<Category?> GetByIdAsync(int id) => await categoryRepository.GetByIdAsync(id);
    public async Task<int> CreateAsync(Category category) => await categoryRepository.AddAsync(category);
    public async Task UpdateAsync(Category category) => await categoryRepository.UpdateAsync(category);
    public async Task DeleteAsync(int id) => await categoryRepository.DeleteAsync(id);
}