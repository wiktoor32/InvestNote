using InvestNote.Models;
using InvestNote.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace InvestNote.ViewModels;

public class TransactionsViewModel : INotifyPropertyChanged
{
    private readonly LookupService _lookupService;

    public ObservableCollection<TransactionType> TransactionTypes { get; } = new();
    public ObservableCollection<AssetType> AssetTypes { get; } = new();

    public Command AddAssetTypeCommand { get; }

    private string _assetTypeName = string.Empty;

    public string AssetTypeName
    {
        get => _assetTypeName;
        set
        {
            _assetTypeName = value;
            OnPropertyChanged();
        }
    }

    public TransactionsViewModel(LookupService lookupService)
    {
        _lookupService = lookupService;

        AddAssetTypeCommand = new Command(async () => await AddAssetTypeAsync());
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

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this, new PropertyChangedEventArgs(propertyName));
    }

    private async Task AddAssetTypeAsync()
    {
        var assetType = new AssetType
        {
            Name = AssetTypeName
        };

        await _lookupService.AddAssetTypeAsync(assetType);

        await LoadAssetTypesAsync();

        AssetTypeName = string.Empty;
    }
}