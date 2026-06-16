using FlavorAnalytics.Domain.Entities;

namespace FlavorAnalytics.Web.Client.Services;

public interface ICategoryService
{
    Task<List<Category>> GetAllAsync();
    Task<Category> CreateAsync(string name);
}