using Domain.Entities;

namespace Aplication.Interfaces.Repositories;

public interface IBrandRepository
{
    Task<IQueryable<Brand>> GetAllAsync();
    Task<Brand?> GetByIdAsync(int id);
    Task AddAsync(Brand brand);
    Task UpdateAsync(Brand brand);
    Task DeleteAsync(Brand brand);
}