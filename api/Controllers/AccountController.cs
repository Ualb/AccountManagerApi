using api.DataTransferI;
using Microsoft.AspNetCore.Mvc;
using services;

namespace api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
    private readonly AccountService _accountService;

    public AccountController(AccountService accountService)
    {
        _accountService = accountService;
    }

    // GET: api/Account/{accountNumber}/balance
    [HttpGet("{accountNumber}/balance")]
    public IActionResult GetBalance(string accountNumber)
    {
        var balance = _accountService.GetAccountAmount(accountNumber);
        return Ok(new { AccountNumber = accountNumber, Balance = balance });
    }

    // POST: api/Account
    [HttpPost]
    public IActionResult CreateAccount([FromBody] CreateAccountRequest request)
    {
        var result = _accountService.CreateAccount(request.CustomerId, request.BaseAmount, request.CurrencyId);
        if (result.Item1) return Ok(new { Message = "Account created successfully", Number = result.Item2 });
        throw new Exception("Failed to create account");
    }
}