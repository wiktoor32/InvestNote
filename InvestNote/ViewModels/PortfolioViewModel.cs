using InvestNote.Models;
using InvestNote.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace InvestNote.ViewModels;

public class PortfolioViewModel
{
    private readonly LookupService _lookupService;

    public ObservableCollection<AssetType> AssetTypes { get; } = new();

    public PortfolioViewModel(LookupService lookupService)
    {
        _lookupService = lookupService;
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
}