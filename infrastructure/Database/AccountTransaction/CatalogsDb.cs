using repository;
using repository.Entities;

namespace infrastructure.Database.AccountTransaction;

public class CatalogsDb
{
    private readonly SQliteDbContext _context;

    public CatalogsDb(SQliteDbContext context)
    {
        _context = context;
    }
    
    public List<SexEntity> GetSexes()
    {
        try
        {
            return _context.Sexes.ToList();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    
    public List<CurrencyEntity> GetCurrencies()
    {
        try
        {
            return _context.Currencies.ToList();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    
    public List<TransactionTypeEntity> GetTransactionTypes()
    {
        try
        {
            return _context.TransactionTypes.ToList();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    
    public List<InfoTypeEntity> GetInfoTypes()
    {
        try
        {
            return _context.InfoTypes.ToList();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    
    
}