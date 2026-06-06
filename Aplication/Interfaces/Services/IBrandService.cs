using Aplication.Results;

namespace Aplication.Interfaces.Services;
using Domain.Entities;
public interface IBrandService
{
    Task<Result<List<Brand>>> GetAllAsync();
    Task<Result<Brand>> GetByIdAsync(int id);
    Task<Result<Brand>> CreateAsync(Brand brand);
    Task<Result<Brand>> UpdateAsync(int id, Brand brand);
    Task<Result> DeleteAsync(int id);
}