using Aplication.Interfaces.Repositories;
using Domain.Entities;

namespace Infrastructure.Persistance.Repositories;

public class CityRepository : ICityRepository
{
    private readonly AppDbContext _context;

    public CityRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<IQueryable<City>> GetAllAsync()
        => Task.FromResult(_context.Cities.AsQueryable());

    public async Task<City?> GetByIdAsync(int id)
        => await _context.Cities.FindAsync(id);

    public async Task AddAsync(City city)
    {
        _context.Cities.Add(city);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(City city)
    {
        _context.Cities.Update(city);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(City city)
    {
        _context.Cities.Remove(city);
        await _context.SaveChangesAsync();
    }
}