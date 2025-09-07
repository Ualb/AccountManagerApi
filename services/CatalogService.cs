using infrastructure.Database.AccountTransaction;
using repository.Entities;

namespace services;

public class CatalogService
{
    private readonly CatalogsDb _catalogsDb;

    public CatalogService(CatalogsDb catalogsDb)
    {
        _catalogsDb = catalogsDb;
    }

    public List<SexEntity> GetSexes()
    {
        return _catalogsDb.GetSexes();
    }

    public List<CurrencyEntity> GetCurrencies()
    {
        return _catalogsDb.GetCurrencies();
    }

    public List<TransactionTypeEntity> GetTransactionTypes()
    {
        return _catalogsDb.GetTransactionTypes();
    }

    public List<InfoTypeEntity> GetInfoTypes()
    {
        return _catalogsDb.GetInfoTypes();
    }
}