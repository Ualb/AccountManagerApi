using api.DataTransferI;
using Microsoft.AspNetCore.Mvc;
using services;

namespace api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionController : ControllerBase
{
    private readonly TransactionService _transactionService;

    public TransactionController(TransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    // POST: api/Transaction
    [HttpPost]
    public IActionResult CreateTransaction([FromBody] CreateTransactionRequest dto)
    {
        try
        {
            var transactionConfirmId = _transactionService.CreateTransaction(
                dto.FromAccountNumber,
                dto.ToAccountNumber,
                dto.Amount,
                dto.TypeId
            );

            return Ok(new { TransactionConfirmId = transactionConfirmId });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }

    // GET: api/Transaction/{accountNumber}
    [HttpGet("{accountNumber}")]
    public IActionResult GetTransactions(string accountNumber)
    {
        var transactions = _transactionService.GetTransactions(accountNumber);
        return Ok(transactions);
    }
}