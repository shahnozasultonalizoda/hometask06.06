using Aplication.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistance.Repositories;

public class DealerRepository : IDealerRepository
{
    private readonly AppDbContext _context;

    public DealerRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<IQueryable<Dealer>> GetAllAsync()
        => Task.FromResult(_context.Dealers.AsQueryable());

    public async Task<Dealer?> GetByIdAsync(int id)
        => await _context.Dealers.FindAsync(id);

    public async Task AddAsync(Dealer dealer)
    {
        _context.Dealers.Add(dealer);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Dealer dealer)
    {
        _context.Dealers.Update(dealer);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Dealer dealer)
    {
        _context.Dealers.Remove(dealer);
        await _context.SaveChangesAsync();
    }
}