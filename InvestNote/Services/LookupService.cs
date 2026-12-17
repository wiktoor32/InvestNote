using InvestNote.Data;
using InvestNote.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace InvestNote.Services;

public class LookupService
{
    private IDbContextFactory<InvestNoteDbContext> _contextFactory;

    public LookupService(IDbContextFactory<InvestNoteDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<Broker>> GetBrokersAsync()
    {
        using var context = _contextFactory.CreateDbContext();

        return await context.Brokers
            .AsNoTracking()
            .OrderBy(b => b.ShortName)
            .ToListAsync();
    }

    public async Task<List<Currency>> GetCurrenciesAsync()
    {
        using var context = _contextFactory.CreateDbContext();

        return await context.Currencies
            .AsNoTracking()
            .OrderBy(c => c.Code)
            .ToListAsync();
    }

    public async Task<List<AssetType>> GetAssetTypesAsync()
    {
        using var context = _contextFactory.CreateDbContext();

        return await context.AssetTypes
            .AsNoTracking()
            .OrderBy(a => a.Name)
            .ToListAsync();
    }

    public async Task<List<CashOperationType>> GetCashOperationTypesAsync()
    {
        using var context = _contextFactory.CreateDbContext();

        return await context.CashOperationTypes
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .ToListAsync();
    }

    public async Task<List<TransactionType>> GetTransactionTypesAsync()
    {
        using var context = _contextFactory.CreateDbContext();

        return await context.TransactionTypes
            .AsNoTracking()
            .OrderBy(t => t.Id)
            .ToListAsync();
    }
}