using Aplication.Filters;
using Aplication.Interfaces.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/cars")]
public class CarsController : ControllerBase
{
    private readonly ICarService _service;

    public CarsController(ICarService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Car car)
    {
        var result = await _service.CreateAsync(car);
        if (!result.IsSuccess) return BadRequest(result.Error);
        return Ok(result.Data);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] CarFilter filter,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _service.GetAllAsync(filter, page, pageSize);
        if (!result.IsSuccess) return BadRequest(result.Error);
        return Ok(result.Data);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var result = await _service.GetByIdAsync(id);
        if (!result.IsSuccess) return NotFound(result.Error);
        return Ok(result.Data);
    }

    [HttpGet("dealer/{dealerId}")]
    public async Task<IActionResult> GetByDealer([FromRoute] int dealerId)
    {
        var filter = new CarFilter { DealerId = dealerId };
        var result = await _service.GetAllAsync(filter, 1, 100);
        if (!result.IsSuccess) return BadRequest(result.Error);
        return Ok(result.Data);
    }

    [HttpGet("brand/{brandId}")]
    public async Task<IActionResult> GetByBrand([FromRoute] int brandId)
    {
        var filter = new CarFilter { BrandId = brandId };
        var result = await _service.GetAllAsync(filter, 1, 100);
        if (!result.IsSuccess) return BadRequest(result.Error);
        return Ok(result.Data);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] Car car)
    {
        var result = await _service.UpdateAsync(id, car);
        if (!result.IsSuccess) return NotFound(result.Error);
        return Ok(result.Data);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var result = await _service.DeleteAsync(id);
        if (!result.IsSuccess) return NotFound(result.Error);
        return Ok();
    }
}