using infrastructure.Database.AccountTransaction;
using repository.Entities;

namespace services;

public class AccountService
{
    private readonly AccountDb _accountDb;
    private readonly TransactionService _transactionService;

    public AccountService(AccountDb accountDb, TransactionService transactionService)
    {
        _accountDb = accountDb;
        _transactionService = transactionService;
    }

    public AccountEntity? GetAccount(string accountNumber)
    {
        var account = _accountDb.GetAccount(accountNumber);
        if (account == null) throw new Exception("ACCOUNT_NOT_FOUND");
        return account;
    }

    public double GetAccountAmount(string accountNumber)
    {
        var account=  _accountDb.GetAccount(accountNumber);
        if (account == null) throw new Exception("ACCOUNT_NOT_FOUND");
        return account.Amount;
    }

    public (bool, string) CreateAccount(int customerId, double baseAmount, int currencyId)
    {
        var customerAccounts = _accountDb.GetAccounts(customerId);
        if (customerAccounts.Any(ca => ca.CurrencyId == currencyId))
        {
            throw new Exception("ACCOUNT_HAS_ALREADY_BEEN_ADDED");
        }

        var accountNumber = Guid.NewGuid().ToString();
        var newAccount = _accountDb.CreateAccount(customerId, accountNumber, currencyId);
        
        var transactionId = _transactionService.CreateTransaction(newAccount.Number, null, baseAmount, 2); // credit - deposit
        
        return (transactionId > 0, newAccount.Number);
    }

    public bool UpdateAccountAmount(string accountNumber, double amount)
    {
        return _accountDb.UpdateAccountAmount(accountNumber, amount);
    }
}