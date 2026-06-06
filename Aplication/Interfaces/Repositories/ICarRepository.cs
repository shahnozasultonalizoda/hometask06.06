using Domain.Entities;

namespace Aplication.Interfaces.Repositories;

public interface ICarRepository
{
    Task<IQueryable<Car>> GetAllAsync();
    Task<Car?> GetByIdAsync(int id);
    Task AddAsync(Car car);
    Task UpdateAsync(Car car);
    Task DeleteAsync(Car car);
}