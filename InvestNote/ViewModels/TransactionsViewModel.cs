using InvestNote.Models;
using InvestNote.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace InvestNote.ViewModels;

public class TransactionsViewModel
{
    private readonly LookupService _lookupService;

    public ObservableCollection<TransactionType> TransactionTypes { get; } = new();
    public ObservableCollection<AssetType> AssetTypes { get; } = new();

    public TransactionsViewModel(LookupService lookupService)
    {
        _lookupService = lookupService;
    }

    public async Task LoadTransactionTypesAsync()
    {
        var transactionTypes = await _lookupService.GetTransactionTypesAsync();

        TransactionTypes.Clear();

        foreach (var transactionType in transactionTypes)
        {
            TransactionTypes.Add(transactionType);
        }
    }

    public async Task LoadAssetTypesAsync()
    {
        var assetTypes = await _lookupService.GetAssetTypesAsync();

        AssetTypes.Clear();

        foreach (var assetType in assetTypes)
        {
            AssetTypes.Add(assetType);
        }
    }

    public async Task LoadAsync()
    {
        await LoadTransactionTypesAsync();
        await LoadAssetTypesAsync();
    }
}