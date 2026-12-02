using Altaris.Service;
using Microsoft.AspNetCore.Mvc;

namespace Altaris.Controller;

[ApiController]
[Route("api/[controller]")]
public class CuentaController : ControllerBase
{
    private readonly CuentaService _cuentaService;

    public CuentaController(CuentaService cuentaService)
    {
        _cuentaService = cuentaService;
    }

    [HttpGet]
    public async Task<IActionResult> GetCuentaInfo()
    {
        var cuenta = await _cuentaService.getCuentaInfo();
        return Ok(cuenta);
    }

    
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetCuentaInfoById(int id)
    {
        var cuenta = await _cuentaService.getCuentaById(id);
        return Ok(cuenta);
    }
}
