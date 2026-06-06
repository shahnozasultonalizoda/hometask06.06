using Aplication.Interfaces.Repositories;
using Aplication.Interfaces.Services;
using Aplication.Results;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistance.Services;

public class BrandService : IBrandService
{
    private readonly IBrandRepository _repository;

    public BrandService(IBrandRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<List<Brand>>> GetAllAsync()
    {
        var query = await _repository.GetAllAsync();
        var items = await query.ToListAsync();
        return Result<List<Brand>>.Success(items);
    }

    public async Task<Result<Brand>> GetByIdAsync(int id)
    {
        var brand = await _repository.GetByIdAsync(id);
        if (brand == null) return Result<Brand>.Failure("Brand not found");
        return Result<Brand>.Success(brand);
    }

    public async Task<Result<Brand>> CreateAsync(Brand brand)
    {
        await _repository.AddAsync(brand);
        return Result<Brand>.Success(brand);
    }

    public async Task<Result<Brand>> UpdateAsync(int id, Brand updated)
    {
        var brand = await _repository.GetByIdAsync(id);
        if (brand == null) return Result<Brand>.Failure("Brand not found");

        brand.Name = updated.Name;
        brand.Country = updated.Country;
        brand.LogoUrl = updated.LogoUrl;
        brand.Description = updated.Description;

        await _repository.UpdateAsync(brand);
        return Result<Brand>.Success(brand);
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var brand = await _repository.GetByIdAsync(id);
        if (brand == null) return Result.Failure("Brand not found");

        await _repository.DeleteAsync(brand);
        return Result.Success();
    }
}