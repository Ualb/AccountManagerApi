using Xunit;
using Assert = Xunit.Assert;

namespace test;

public class TransactionServiceTest : TestBase
{ 
    
    [Fact]
    public void CreateAccount_ShouldReturnTrue_WhenValidData()
    { 
        int customerId = 1;
        int currencyId = 1;
        double baseAmount = 1000;

        // Act
        var result = _accountService.CreateAccount(customerId, baseAmount, currencyId);

        // Assert
        Assert.True(result.Item1);
        var account = _accountService.GetAccountAmount(_accountService.GetAccount(result.Item2).Number);
        Assert.Equal(baseAmount, account);
    }
    
    [Fact]
    public void DepositAndWithdraw_ShouldUpdateBalanceCorrectly()
    { 
        int customerId = 1;
        int currencyId = 1;
        double baseAmount = 1000;

        var result = _accountService.CreateAccount(customerId, baseAmount, currencyId);
        var accountNumber = _accountService.GetAccount(result.Item2).Number;

        // Act
        _transactionService.CreateTransaction(accountNumber, null, 500, 2); // credit
        _transactionService.CreateTransaction(accountNumber, null, 200, 1); // debit

        var finalBalance = _accountService.GetAccountAmount(accountNumber);

        // Assert
        Assert.Equal(1300, finalBalance); // 1000 + 500 - 200
    }
    
    [Fact]
    public void ApplyInterest_ShouldIncreaseBalance()
    { 
        var result = _accountService.CreateAccount(1, 1000, 1);
        var accountNumber = _accountService.GetAccount(result.Item2).Number;

        // Act
        double interest = 0.05; // 5%
        var currentAmount = _accountService.GetAccountAmount(accountNumber);
        _accountService.UpdateAccountAmount(accountNumber, currentAmount * interest);

        var newBalance = _accountService.GetAccountAmount(accountNumber);

        // Assert
        Assert.Equal(1050, newBalance);
    }

    
    [Fact]
    public void GetTransactions_ShouldReturnAllTransactions()
    {
        var result = _accountService.CreateAccount(1, 1000, 1);
        var accountNumber = _accountService.GetAccount(result.Item2).Number;

        _transactionService.CreateTransaction(accountNumber, null, 500, 2); // deposit
        _transactionService.CreateTransaction(accountNumber, null, 200, 1); // withdraw

        // Act
        var transactions = _transactionService.GetTransactions(accountNumber);
        var balance = _accountService.GetAccountAmount(accountNumber);

        // Assert
        Assert.Equal(3, transactions.Count); // the initial transaction is counted
        Assert.Equal(1300, balance);
    }


}