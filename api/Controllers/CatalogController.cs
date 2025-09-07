using Microsoft.AspNetCore.Mvc;
using repository.Entities;
using services;

namespace api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CatalogController : ControllerBase
{
    private readonly CatalogService _catalogService;

    public CatalogController(CatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    // GET: api/Catalog/sexes
    [HttpGet("sexes")]
    public ActionResult<List<SexEntity>> GetSexes()
    {
        var sexes = _catalogService.GetSexes();
        return Ok(sexes);
    }

    // GET: api/Catalog/currencies
    [HttpGet("currencies")]
    public ActionResult<List<CurrencyEntity>> GetCurrencies()
    {
        var currencies = _catalogService.GetCurrencies();
        return Ok(currencies);
    }

    // GET: api/Catalog/transaction-types
    [HttpGet("transaction-types")]
    public ActionResult<List<TransactionTypeEntity>> GetTransactionTypes()
    {
        var types = _catalogService.GetTransactionTypes();
        return Ok(types);
    }

    // GET: api/Catalog/info-types
    [HttpGet("info-types")]
    public ActionResult<List<InfoTypeEntity>> GetInfoTypes()
    {
        var infoTypes = _catalogService.GetInfoTypes();
        return Ok(infoTypes);
    }
}