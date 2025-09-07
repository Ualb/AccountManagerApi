using api.DataTransferI;
using FluentValidation;
using services;

namespace api.Validators;

public class CustomerValidator : AbstractValidator<List<CustomerInfoValueRequest>>
{
    private readonly CatalogService _catalogService;

    public CustomerValidator(CatalogService catalogService)
    {
        _catalogService = catalogService;

        RuleFor(x => x)
            .NotEmpty().WithMessage("Customer information cannot be empty.");

        RuleForEach(x => x).ChildRules(info =>
        {
            info.RuleFor(x => x.Value)
                .NotEmpty()
                .WithMessage(info => $"Value for InfoType {info.InfoTypeId} is required.");

            info.RuleFor(x => x.InfoTypeId)
                .Must(ExistInfoType)
                .WithMessage(info => $"InfoType {info.InfoTypeId} does not exist.");
        });

        RuleFor(x => x)
            .Must(AllMandatoryIncluded)
            .WithMessage("Not all mandatory InfoTypes are provided.");
    }

    private bool ExistInfoType(int infoTypeId)
    {
        var infoTypes = _catalogService.GetInfoTypes();
        return infoTypes.Any(it => it.InfoTypeId == infoTypeId);
    }

    private bool AllMandatoryIncluded(List<CustomerInfoValueRequest> infoValues)
    {
        var mandatoryTypes = _catalogService.GetInfoTypes()
            .Where(it => it.IsMandatory)
            .Select(it => it.InfoTypeId);

        return mandatoryTypes.All(m =>
            infoValues.Any(iv => iv.InfoTypeId == m && !string.IsNullOrWhiteSpace(iv.Value)));
    }
}