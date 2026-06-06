using Aplication.Filters;
using Aplication.Interfaces.Repositories;
using Aplication.Interfaces.Services;
using Aplication.Results;
using Aplication.Interfaces.Repositories;
using Aplication.Interfaces.Services;
using Aplication.Results;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistance.Services;

public class DealerService : IDealerService
{
    private readonly IDealerRepository _repository;

    public DealerService(IDealerRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<PagedResult<Dealer>>> GetAllAsync(DealerFilter filter, int page, int pageSize)
    {
        var query = await _repository.GetAllAsync();

        if (filter.CityId != null) query = query.Where(d => d.CityId == filter.CityId);
        if (filter.Name != null) query = query.Where(d => d.Name.Contains(filter.Name));

        var total = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Result<PagedResult<Dealer>>.Success(PagedResult<Dealer>.Ok(items, total, page, pageSize));
    }

    public async Task<Result<Dealer>> GetByIdAsync(int id)
    {
        var dealer = await _repository.GetByIdAsync(id);
        if (dealer == null) return Result<Dealer>.Failure("Dealer not found");
        return Result<Dealer>.Success(dealer);
    }

    public async Task<Result<Dealer>> CreateAsync(Dealer dealer)
    {
        await _repository.AddAsync(dealer);
        return Result<Dealer>.Success(dealer);
    }

    public async Task<Result<Dealer>> UpdateAsync(int id, Dealer updated)
    {
        var dealer = await _repository.GetByIdAsync(id);
        if (dealer == null) return Result<Dealer>.Failure("Dealer not found");

        dealer.Name = updated.Name;
        dealer.Address = updated.Address;
        dealer.Phone = updated.Phone;
        dealer.Email = updated.Email;
        dealer.Rating = updated.Rating;
        dealer.CityId = updated.CityId;

        await _repository.UpdateAsync(dealer);
        return Result<Dealer>.Success(dealer);
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var dealer = await _repository.GetByIdAsync(id);
        if (dealer == null) return Result.Failure("Dealer not found");

        await _repository.DeleteAsync(dealer);
        return Result.Success();
    }
}