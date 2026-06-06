using Domain.Entities;

namespace Aplication.Interfaces.Repositories;

public interface ICityRepository
{
    Task<IQueryable<City>> GetAllAsync();
    Task<City?> GetByIdAsync(int id);
    Task AddAsync(City city);
    Task UpdateAsync(City city);
    Task DeleteAsync(City city);
}