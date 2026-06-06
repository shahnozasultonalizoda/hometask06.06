using Aplication.Filters;
using Aplication.Results;
using Domain.Entities;

namespace Aplication.Interfaces.Services;

public interface ICarService
{
    Task<Result<PagedResult<Car>>> GetAllAsync(CarFilter filter, int page, int pageSize);
    Task<Result<Car>> GetByIdAsync(int id);
    Task<Result<Car>> CreateAsync(Car car);
    Task<Result<Car>> UpdateAsync(int id, Car car);
    Task<Result> DeleteAsync(int id);
}

