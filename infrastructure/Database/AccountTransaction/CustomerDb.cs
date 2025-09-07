using repository;
using repository.Entities;

namespace infrastructure.Database.AccountTransaction;

public class CustomerDb
{
    private readonly SQliteDbContext _context;

    public CustomerDb(SQliteDbContext context)
    {
        _context = context;
    }

    public CustomerEntity? GetCustomer(int customerId)
    {
        try
        {
            return _context.Customers.SingleOrDefault(c => c.CustomerId == customerId);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public CustomerEntity CreateCustomer()
    {
        try
        {
            var newCustomer = new CustomerEntity();
            _context.Customers.Add(newCustomer);
            _context.SaveChanges();
            return newCustomer;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public bool InsertCustomerInformation(List<Tuple<int, string>> customerInfoValues, int customerId)
    {
        try
        {
            for (int i = 0; i < customerInfoValues.Count; i++)
            {
                var newCustomerInfoValue = new CustomerInfoValueEntity()
                {
                    CustomerId = customerId,
                    InfoTypeId = customerInfoValues[i].Item1,
                    Value = customerInfoValues[i].Item2
                };
                _context.CustomerInfoValues.Add(newCustomerInfoValue);
                _context.SaveChanges();
            }

            return true;
        }
        catch (Exception ex)
        {
            return false;
        }
    }
}