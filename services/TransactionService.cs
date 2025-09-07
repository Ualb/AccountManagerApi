using infrastructure.Database.AccountTransaction;
using repository.Entities;
using services.DataTransferO;

namespace services;

public class TransactionService
{
    private readonly TransactionDb _transactionDb;
    private readonly AccountDb _accountDb;

    public TransactionService(TransactionDb transactionDb, AccountDb accountDb)
    {
        _transactionDb = transactionDb;
        _accountDb = accountDb;
    }

    public int CreateTransaction(string fromAccountNumber, string toAccountNumber, double amount, int typeId)
    {
        var fromAccount = _accountDb.GetAccount(fromAccountNumber);
        if (fromAccount == null) throw new Exception("ACCOUNT_NOT_FOUND");

        // debit
        if (typeId == 1)
        {
            if (fromAccount?.Amount < amount) throw new Exception("INSUFFICIENT_FUNDS");

            var toAccount = _accountDb.GetAccount(toAccountNumber);
            if (toAccount != null) // send to another account
            {
                if (fromAccount?.CurrencyId != toAccount.CurrencyId)
                    throw new Exception("NO_AVAILABLE_WITH_DIFFERENCE_CURRENCY");

                var transactionSend =
                    _transactionDb.CreateTransaction(fromAccount.AccountId, toAccount.AccountId, amount, typeId);
                var amountFromIsModify = _accountDb.UpdateAccountAmount(fromAccountNumber, -amount);
                var transactionId = CreateTransaction(toAccountNumber, null, amount, 2); // credit - deposit
                if (amountFromIsModify && transactionId > 0)
                {
                    var isCommited = _transactionDb.CommitTransaction(transactionSend.TransactionId);
                    if (!isCommited) throw new Exception("TRANSACTION_NOT_COMMITED");
                    var transactionConfirmId = _transactionDb.CreateTransactionConfirm(transactionSend.TransactionId);
                    return transactionConfirmId;
                }

                throw new Exception("INTERNAL_ERROR");
            }

            // withdrawal
            var transaction = _transactionDb.CreateTransaction(fromAccount.AccountId, null, amount, typeId);
            var amountIsModify = _accountDb.UpdateAccountAmount(fromAccountNumber, -amount);
            if (amountIsModify)
            {
                var isCommited = _transactionDb.CommitTransaction(transaction.TransactionId);
                if (!isCommited) throw new Exception("TRANSACTION_NOT_COMMITED");
                var transactionConfirmId = _transactionDb.CreateTransactionConfirm(transaction.TransactionId);
                return transactionConfirmId;
            }

            throw new Exception("INTERNAL_ERROR");
        }

        // credit
        if (typeId == 2)
        {
            // deposit
            var transactionDeposit = _transactionDb.CreateTransaction(fromAccount.AccountId, null, amount, typeId);
            var amountIsModify = _accountDb.UpdateAccountAmount(fromAccountNumber, amount);
            if (amountIsModify)
            {
                var isCommited = _transactionDb.CommitTransaction(transactionDeposit.TransactionId);
                if (!isCommited) throw new Exception("TRANSACTION_NOT_COMMITED");
                var transactionConfirmId = _transactionDb.CreateTransactionConfirm(transactionDeposit.TransactionId);
                return transactionConfirmId;
            }
        }

        throw new Exception("INTERNAL_ERROR");
    }

    public List<ResumeTransaction> GetTransactions(string accountNumber)
    {
        var resume = new List<ResumeTransaction>();
        var account = _accountDb.GetAccount(accountNumber);
        if (account == null) throw new Exception("ACCOUNT_NOT_FOUND");

        var transactions = _transactionDb.GetTransactions(account.AccountId);
        var transactionTypes = _transactionDb.GetTransactionTypes();

        double balance = 0;

        foreach (var tx in transactions)
        {
            var resumeTransaction = new ResumeTransaction
            {
                TransactionId = tx.TransactionId,
                Amount = tx.Amount,
                CreateAt = tx.CreateAt,
                TransactionTypeId = tx.TransactionTypeId,
                TransactionTypeName = transactionTypes
                    .Find(tt => tt.TransactionTypeId == tx.TransactionTypeId)?.Name
            };

            if (tx.TransactionTypeId == 1) // debit
            {
                // withdrawal or send another account
                balance -= tx.Amount;
            }
            else if (tx.TransactionTypeId == 2) // credit - deposit
            {
                balance += tx.Amount;
            }

            resumeTransaction.CustomerAmount = balance;
            resume.Add(resumeTransaction);
        }

        return resume;
    }
}