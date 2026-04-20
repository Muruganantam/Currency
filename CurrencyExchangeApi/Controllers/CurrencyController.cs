using CurrencyExchangeApi.DTOs;
using CurrencyExchangeApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CurrencyExchangeApi.Controllers;

[ApiController]
[Route("api/currency")]
[Authorize]   
public class CurrencyController : ControllerBase
{
    private readonly CurrencyService _service;

    public CurrencyController(CurrencyService service)
    {
        _service = service;
    }

    // 🔹 Dropdown data (optional public)
    [HttpGet("list")]
    //[AllowAnonymous] 
    public async Task<IActionResult> GetCurrencies()
    {
        var data = await _service.GetCurrencies();
        return Ok(data);
    }

    // 🔹 Convert (protected)
    [HttpPost("convert")]
    public async Task<IActionResult> Convert([FromBody] ConvertCurrencyDto dto)
    {
        var result = await _service.Convert(dto);

        if (result == null)
            return BadRequest("Rate not found");

        return Ok(new
        {
            amount = dto.Amount,
            result = result
        });
    }
}