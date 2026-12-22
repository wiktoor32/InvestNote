using InvestNote.Data;
using InvestNote.Models;
using Microsoft.EntityFrameworkCore;

namespace InvestNote.Services;

public class LookupService
{
    private readonly DbContextOptions<InvestNoteDbContext> _options;

    public LookupService(DbContextOptions<InvestNoteDbContext> options)
    {
        _options = options;
    }

    public async Task<List<Broker>> GetBrokersAsync()
    {
        using var context = new InvestNoteDbContext(_options);

        return await context.Brokers
            .AsNoTracking()
            .OrderBy(b => b.ShortName)
            .ToListAsync();
    }

    public async Task<List<Currency>> GetCurrenciesAsync()
    {
        using var context = new InvestNoteDbContext(_options);

        return await context.Currencies
            .AsNoTracking()
            .OrderBy(c => c.Code)
            .ToListAsync();
    }

    public async Task<List<AssetType>> GetAssetTypesAsync()
    {
        using var context = new InvestNoteDbContext(_options);

        return await context.AssetTypes
            .AsNoTracking()
            .OrderBy(a => a.Name)
            .ToListAsync();
    }

    public async Task<List<CashOperationType>> GetCashOperationTypesAsync()
    {
        using var context = new InvestNoteDbContext(_options);

        return await context.CashOperationTypes
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .ToListAsync();
    }


    public async Task<List<TransactionType>> GetTransactionTypesAsync()
    {
        using var context = new InvestNoteDbContext(_options);

        return await context.TransactionTypes
            .AsNoTracking()
            .OrderBy(t => t.Id)
            .ToListAsync();
    }

    public async Task AddBrokerAsync(Broker broker)
    {
        using var context = new InvestNoteDbContext(_options);

        context.Brokers.Add(broker);

        await context.SaveChangesAsync();
    }

    public async Task AddCurrencyAsync(Currency currency)
    {
        using var context = new InvestNoteDbContext(_options);

        context.Currencies.Add(currency);

        await context.SaveChangesAsync();
    }

    public async Task AddAssetTypeAsync(AssetType assetType)
    {
        using var context = new InvestNoteDbContext(_options);

        context.AssetTypes.Add(assetType);

        await context.SaveChangesAsync();
    }
}