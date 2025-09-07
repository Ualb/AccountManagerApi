using repository;
using repository.Entities;

namespace infrastructure.Database.AccountTransaction;

public class AccountDb
{
    private readonly SQliteDbContext _context;

    public AccountDb(SQliteDbContext context)
    {
        _context = context;
    }

    public List<AccountEntity> GetAccounts(int customerId)
    {
        try
        {
            return _context.Accounts.Where(a => a.CustomerId == customerId).ToList();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public AccountEntity? GetAccount(string accountNumber)
    {
        try
        {
            return _context.Accounts.FirstOrDefault(a => a.Number == accountNumber);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public AccountEntity CreateAccount(int customerId, string number, int currencyId)
    {
        try
        {
            var newAccount = new AccountEntity()
            {
                CustomerId = customerId,
                Number = number,
                Amount = 0,
                CurrencyId = currencyId
            };
            _context.Accounts.Add(newAccount);
            _context.SaveChanges();
            return newAccount;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public bool UpdateAccountAmount(string accountNumber, double amount)
    {
        try
        { 
            var account = GetAccount(accountNumber);
            if (account == null) throw new Exception("ACCOUNT_NOT_FOUND");
            account.Amount = account.Amount + amount;
            _context.Accounts.Update(account);
            _context.SaveChanges();
            return true;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
}