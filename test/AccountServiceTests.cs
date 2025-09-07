using Xunit;
using Assert = Xunit.Assert;

public class AccountServiceTests : TestBase
{
    [Fact]
    public void CreateAccount_ShouldReturnTrue_WhenValidData()
    {
        // Arrange
        int customerId = 1;
        int currencyId = 1;
        double baseAmount = 1000;

        var result = _accountService.CreateAccount(customerId, baseAmount, currencyId);

        Assert.True(result.Item1);
        var account = _accountService.GetAccountAmount(_accountService.GetAccount(result.Item2).Number);
        Assert.Equal(baseAmount, account);
    }
}