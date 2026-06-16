using FlavorAnalytics.Domain.Entities;

namespace FlavorAnalytics.Web.Client.Services;

public interface IUnitService
{
    Task<List<Unit>> GetAllAsync();
}