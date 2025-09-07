using infrastructure.Database.AccountTransaction;
using repository.Entities;

namespace services;

public class CustomerService
{
    private readonly CustomerDb _customerDb;

    public CustomerService(CustomerDb customerDb)
    {
        _customerDb = customerDb;
    }

    public CustomerEntity GetCustomer(int customerId)
    {
        return _customerDb.GetCustomer(customerId);
    }
    
    public (bool isCreated, int CustomerId) CreateCustomer(List<Tuple<int, string>> customerInfoValues)
    {
        var newCustomer = _customerDb.CreateCustomer();
        var isCreated = _customerDb.InsertCustomerInformation(customerInfoValues, newCustomer.CustomerId);
        return (isCreated, newCustomer.CustomerId);
    }
}