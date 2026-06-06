using Aplication.Interfaces.Repositories;
using Aplication.Interfaces.Services;
using Aplication.Results;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistance.Services;

public class CityService : ICityService
{
    private readonly ICityRepository _repository;

    public CityService(ICityRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<List<City>>> GetAllAsync()
    {
        var query = await _repository.GetAllAsync();
        var items = await query.ToListAsync();
        return Result<List<City>>.Success(items);
    }

    public async Task<Result<City>> GetByIdAsync(int id)
    {
        var city = await _repository.GetByIdAsync(id);
        if (city == null) return Result<City>.Failure("City not found");
        return Result<City>.Success(city);
    }

    public async Task<Result<City>> CreateAsync(City city)
    {
        await _repository.AddAsync(city);
        return Result<City>.Success(city);
    }

    public async Task<Result<City>> UpdateAsync(int id, City updated)
    {
        var city = await _repository.GetByIdAsync(id);
        if (city == null) return Result<City>.Failure("City not found");

        city.Name = updated.Name;
        city.Region = updated.Region;
        city.Country = updated.Country;

        await _repository.UpdateAsync(city);
        return Result<City>.Success(city);
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var city = await _repository.GetByIdAsync(id);
        if (city == null) return Result.Failure("City not found");

        await _repository.DeleteAsync(city);
        return Result.Success();
    }
}