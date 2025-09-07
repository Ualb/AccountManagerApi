using api.DataTransferI;
using FluentValidation;
using services;

namespace api.Validators;

public class CreateAccountValidator : AbstractValidator<CreateAccountRequest>
{
    private readonly CatalogService _catalogService;
    private readonly CustomerService _customerService;

    public CreateAccountValidator(CatalogService catalogService, CustomerService customerService)
    {
        _catalogService = catalogService;
        _customerService = customerService;

        RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("CustomerId must be greater than 0")
            .Must( (ca, cancellation) => CustomerExists(ca.CustomerId))
            .WithMessage("Customer with the given ID does not exist");

        RuleFor(x => x.BaseAmount)
            .GreaterThanOrEqualTo(0).WithMessage("BaseAmount cannot be negative");

        RuleFor(x => x.CurrencyId)
            .GreaterThan(0).WithMessage("CurrencyId must be greater than 0")
            .Must( (ca, cancellation) => CurrencyExists(ca.CurrencyId))
            .WithMessage("Currency with the given ID does not exist");
    }

    private bool CustomerExists(int customerId)
    {
        try
        {
            var customer = _customerService.GetCustomer(customerId);
            return customer != null;
        }
        catch (Exception ex)
        {
            return false;
        }
    }

    private bool CurrencyExists(int currencyId)
    {
        var currency = _catalogService.GetCurrencies().Any(c => c.CurrencyId == currencyId);
        return currency != null;
    }
}