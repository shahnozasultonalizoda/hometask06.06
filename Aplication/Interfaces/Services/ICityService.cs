using Aplication.Results;
using Domain.Entities;

namespace Aplication.Interfaces.Services;

public interface ICityService
{
    Task<Result<List<City>>> GetAllAsync();
    Task<Result<City>> GetByIdAsync(int id);
    Task<Result<City>> CreateAsync(City city);
    Task<Result<City>> UpdateAsync(int id, City city);
    Task<Result> DeleteAsync(int id);
}