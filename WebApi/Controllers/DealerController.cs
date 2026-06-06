using Aplication.Filters;
using Aplication.Interfaces.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/dealers")]
public class DealersController : ControllerBase
{
    private readonly IDealerService _service;

    public DealersController(IDealerService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Dealer dealer)
    {
        var result = await _service.CreateAsync(dealer);
        if (!result.IsSuccess) return BadRequest(result.Error);
        return Ok(result.Data);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] DealerFilter filter,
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

    [HttpGet("city/{cityId}")]
    public async Task<IActionResult> GetByCity([FromRoute] int cityId)
    {
        var filter = new DealerFilter { CityId = cityId };
        var result = await _service.GetAllAsync(filter, 1, 100);
        if (!result.IsSuccess) return BadRequest(result.Error);
        return Ok(result.Data);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] Dealer dealer)
    {
        var result = await _service.UpdateAsync(id, dealer);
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