using Microsoft.EntityFrameworkCore;
using repository;
using repository.Entities;
using services;
using infrastructure.Database.AccountTransaction;

public class TestBase
{
    protected readonly SQliteDbContext _context;
    protected readonly AccountService _accountService;
    protected readonly CustomerService _customerService;
    protected readonly CatalogService _catalogService;
    protected readonly TransactionService _transactionService;

    protected int _customerId;

    protected TestBase()
    {
        var options = new DbContextOptionsBuilder<SQliteDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new SQliteDbContext(options);
        _context.Database.EnsureCreated();

        var accountDb = new AccountDb(_context);
        var customerDb = new CustomerDb(_context);
        var catalogDb = new CatalogsDb(_context);
        var transactionDb = new TransactionDb(_context);

        _customerService = new CustomerService(customerDb);
        _catalogService = new CatalogService(catalogDb);
        _transactionService = new TransactionService(transactionDb, accountDb);
        _accountService = new AccountService(accountDb, _transactionService);


        SeedCatalogs();
        _customerId = CreateTestCustomer();
    }

    private void SeedCatalogs()
    {
        if (!_context.Currencies.Any())
        {
            _context.Currencies.AddRange(
                new CurrencyEntity { CurrencyId = 1, Name = "Cordoba", ISOCode = "NIO", Symbol = "C$" },
                new CurrencyEntity { CurrencyId = 2, Name = "Dolar", ISOCode = "USD", Symbol = "$" }
            );
        }

        if (!_context.InfoTypes.Any())
        {
            _context.InfoTypes.AddRange(
                new InfoTypeEntity { InfoTypeId = 1, Name = "Primer Nombre", IsMandatory = true },
                new InfoTypeEntity { InfoTypeId = 3, Name = "Primer Apellido", IsMandatory = true },
                new InfoTypeEntity { InfoTypeId = 5, Name = "Fecha de Nacimiento", IsMandatory = true },
                new InfoTypeEntity { InfoTypeId = 6, Name = "Sexo", IsMandatory = true },
                new InfoTypeEntity { InfoTypeId = 7, Name = "Ingresos", IsMandatory = true }
            );
        }

        _context.SaveChanges();
    }

    private int CreateTestCustomer()
    {
        var infoTuples = new List<Tuple<int, string>>
        {
            new Tuple<int, string>(1, "Juan"),
            new Tuple<int, string>(3, "Perez"),
            new Tuple<int, string>(5, "1990-01-01"),
            new Tuple<int, string>(6, "M"),
            new Tuple<int, string>(7, "5000")
        };

        var result = _customerService.CreateCustomer(infoTuples);
        return result.Item2; // CustomerId
    }
}