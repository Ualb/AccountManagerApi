using api.DataTransferI;
using Microsoft.AspNetCore.Mvc;
using services;

namespace api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomerController : ControllerBase
{
    private readonly CustomerService _customerService;

    public CustomerController(CustomerService customerService)
    {
        _customerService = customerService;
    }

    // POST: api/Customer
    [HttpPost]
    public IActionResult CreateCustomer([FromBody] List<CustomerInfoValueRequest> customerInfoValues)
    {
        if (customerInfoValues == null || !customerInfoValues.Any())
            throw new ArgumentException("Customer information is required");

        var infoTuples = customerInfoValues
            .Select(info => new Tuple<int, string>(info.InfoTypeId, info.Value))
            .ToList();

        var result = _customerService.CreateCustomer(infoTuples);

        if (!result.isCreated)
            throw new Exception("Failed to create customer");

        return Ok(new { Message = "Customer created successfully", CustomerId = result.CustomerId });
    }
}