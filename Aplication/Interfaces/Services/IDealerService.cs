using Aplication.Filters;
using Aplication.Results;
using Domain.Entities;

namespace Aplication.Interfaces.Services;

public interface IDealerService
{
    Task<Result<PagedResult<Dealer>>> GetAllAsync(DealerFilter filter, int page, int pageSize);
    Task<Result<Dealer>> GetByIdAsync(int id);
    Task<Result<Dealer>> CreateAsync(Dealer dealer);
    Task<Result<Dealer>> UpdateAsync(int id, Dealer dealer);
    Task<Result> DeleteAsync(int id);
    
}