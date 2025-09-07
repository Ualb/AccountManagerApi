using repository;
using repository.Entities;

namespace infrastructure.Database.AccountTransaction;

public class TransactionDb
{
    private readonly SQliteDbContext _context;

    public TransactionDb(SQliteDbContext context)
    {
        _context = context;
    }

    public TransactionEntity? GetTransaction(int transactionId)
    {
        try
        {
            return _context.Transactions.FirstOrDefault(t => t.TransactionId == transactionId);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public List<TransactionEntity> GetTransactions(int accountId)
    {
        try
        {
            return _context.Transactions
                .Where(t => t.FromAccount == accountId && t.IsCommited == true)
                .OrderBy(t => t.CreateAt)
                .ToList();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public List<TransactionTypeEntity> GetTransactionTypes()
    {
        try
        {
            return  _context.TransactionTypes.ToList();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public TransactionEntity CreateTransaction(int fromAccount, int? toAccount, double amount, int typeId)
    {
        try
        {
            var newTransaction = new TransactionEntity
            {
                FromAccount = fromAccount,
                ToAccount = toAccount,
                Amount = amount,
                TransactionTypeId = typeId,
                IsCommited = false
            };
            _context.Transactions.Add(newTransaction);
            _context.SaveChanges();
            return newTransaction;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public int CreateTransactionConfirm(int transactionId)
    {
        try
        {
            var newTransactionConfirm = new TransactionConfirmEntity
            {
                TransactionId = transactionId,
            };
            _context.TransactionConfirms.Add(newTransactionConfirm);
            _context.SaveChanges();
            return newTransactionConfirm.TransactionConfirmId;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public bool CommitTransaction(int transactionId)
    {
        try
        {
            var transaction = GetTransaction(transactionId);
            if (transaction == null) return false;
            transaction.IsCommited = true;
            _context.Transactions.Update(transaction);
            _context.SaveChanges();
            return true;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
}