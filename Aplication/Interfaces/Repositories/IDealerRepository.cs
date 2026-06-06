using Domain.Entities;

namespace Aplication.Interfaces.Repositories;

public interface IDealerRepository
{
    Task<IQueryable<Dealer>> GetAllAsync();
    Task<Dealer?> GetByIdAsync(int id);
    Task AddAsync(Dealer dealer);
    Task UpdateAsync(Dealer dealer);
    Task DeleteAsync(Dealer dealer);
}