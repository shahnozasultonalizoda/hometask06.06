using Aplication.Interfaces.Repositories;
using Domain.Entities;

namespace Infrastructure.Persistance.Repositories;

public class CarRepository : ICarRepository
{
    private readonly AppDbContext _context;

    public CarRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<IQueryable<Car>> GetAllAsync()
        => Task.FromResult(_context.Cars.AsQueryable());

    public async Task<Car?> GetByIdAsync(int id)
        => await _context.Cars.FindAsync(id);

    public async Task AddAsync(Car car)
    {
        _context.Cars.Add(car);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Car car)
    {
        _context.Cars.Update(car);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Car car)
    {
        _context.Cars.Remove(car);
        await _context.SaveChangesAsync();
    }
}