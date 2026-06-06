using Aplication.Filters;
using Aplication.Interfaces.Repositories;
using Aplication.Interfaces.Services;
using Aplication.Results;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistance.Services;

public class CarService : ICarService
{
    private readonly ICarRepository _repository;

    public CarService(ICarRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<PagedResult<Car>>> GetAllAsync(CarFilter filter, int page, int pageSize)
    {
        var query = await _repository.GetAllAsync();

        if (filter.MinPrice != null) query = query.Where(c => c.Price >= filter.MinPrice);
        if (filter.MaxPrice != null) query = query.Where(c => c.Price <= filter.MaxPrice);
        if (filter.MinYear != null) query = query.Where(c => c.Year >= filter.MinYear);
        if (filter.MaxYear != null) query = query.Where(c => c.Year <= filter.MaxYear);
        if (filter.MinMileage != null) query = query.Where(c => c.Mileage >= filter.MinMileage);
        if (filter.MaxMileage != null) query = query.Where(c => c.Mileage <= filter.MaxMileage);
        if (filter.FuelType != null) query = query.Where(c => c.FuelType == filter.FuelType);
        if (filter.Transmission != null) query = query.Where(c => c.Transmission == filter.Transmission);
        if (filter.BrandId != null) query = query.Where(c => c.BrandId == filter.BrandId);
        if (filter.DealerId != null) query = query.Where(c => c.DealerId == filter.DealerId);
        if (filter.IsAvailable != null) query = query.Where(c => c.IsAvailable == filter.IsAvailable);

        var total = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Result<PagedResult<Car>>.Success(PagedResult<Car>.Ok(items, total, page, pageSize));
    }

    public async Task<Result<Car>> GetByIdAsync(int id)
    {
        var car = await _repository.GetByIdAsync(id);
        if (car == null) return Result<Car>.Failure("Car not found");
        return Result<Car>.Success(car);
    }

    public async Task<Result<Car>> CreateAsync(Car car)
    {
        await _repository.AddAsync(car);
        return Result<Car>.Success(car);
    }

    public async Task<Result<Car>> UpdateAsync(int id, Car updated)
    {
        var car = await _repository.GetByIdAsync(id);
        if (car == null) return Result<Car>.Failure("Car not found");

        car.Model = updated.Model;
        car.Year = updated.Year;
        car.Price = updated.Price;
        car.Mileage = updated.Mileage;
        car.Color = updated.Color;
        car.FuelType = updated.FuelType;
        car.Transmission = updated.Transmission;
        car.IsAvailable = updated.IsAvailable;
        car.Description = updated.Description;
        car.BrandId = updated.BrandId;
        car.DealerId = updated.DealerId;

        await _repository.UpdateAsync(car);
        return Result<Car>.Success(car);
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var car = await _repository.GetByIdAsync(id);
        if (car == null) return Result.Failure("Car not found");

        await _repository.DeleteAsync(car);
        return Result.Success();
    }
}