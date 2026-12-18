using InvestNote.Models;
using InvestNote.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace InvestNote.ViewModels;

public class BrokerageAccountsViewModel : INotifyPropertyChanged
{
    private readonly LookupService _lookupService;

    public ObservableCollection<Broker> Brokers { get; } = new();
    public ObservableCollection<Currency> Currencies { get; } = new();
    public ObservableCollection<CashOperationType> CashOperationTypes { get; } = new();

    public Command AddBrokerCommand { get; }
    public Command AddCurrencyCommand { get; }

    private string _brokerFullName = string.Empty;
    private string _brokerShortName = string.Empty;
    private string _currencyCode = string.Empty;
    private string _currencyName = string.Empty;

    public string BrokerFullName
    {
        get => _brokerFullName;
        set
        {
            _brokerFullName = value;
            OnPropertyChanged();
        }
    }

    public string BrokerShortName
    {
        get => _brokerShortName;
        set
        {
            _brokerShortName = value;
            OnPropertyChanged();
        }
    }

    public string CurrencyCode
    {
        get => _currencyCode;
        set
        {
            _currencyCode = value;
            OnPropertyChanged();
        }
    }

    public string CurrencyName
    {
        get => _currencyName;
        set
        {
            _currencyName = value;
            OnPropertyChanged();
        }
    }

    public BrokerageAccountsViewModel(LookupService lookupService)
    {
        _lookupService = lookupService;

        AddBrokerCommand = new Command(async () => await AddBrokerAsync());
        AddCurrencyCommand = new Command(async () => await AddCurrencyAsync());
    }

    public async Task LoadBrokersAsync()
    {
        var brokers = await _lookupService.GetBrokersAsync();

        Brokers.Clear();

        foreach (var broker in brokers)
        {
            Brokers.Add(broker);
        }
    }

    public async Task LoadCurrenciesAsync()
    {
        var currencies = await _lookupService.GetCurrenciesAsync();

        Currencies.Clear();

        foreach (var currency in currencies)
        {
            Currencies.Add(currency);
        }
    }

    public async Task LoadCashOperationTypesAsync()
    {
        var cashOperationTypes = await _lookupService.GetCashOperationTypesAsync();

        CashOperationTypes.Clear();

        foreach (var cashOperationType in cashOperationTypes)
        {
            CashOperationTypes.Add(cashOperationType);
        }
    }

    public async Task LoadAsync()
    {
        await LoadBrokersAsync();
        await LoadCurrenciesAsync();
        await LoadCashOperationTypesAsync();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    private async Task AddBrokerAsync()
    {
        var broker = new Broker
        {
            FullName = BrokerFullName,
            ShortName = BrokerShortName
        };

        await _lookupService.AddBrokerAsync(broker);

        await LoadBrokersAsync();

        BrokerFullName = string.Empty;
        BrokerShortName = string.Empty;
    }

    private async Task AddCurrencyAsync()
    {
        var currency = new Currency
        {
            Code = CurrencyCode,
            Name = CurrencyName
        };

        await _lookupService.AddCurrencyAsync(currency);

        await LoadCurrenciesAsync();

        CurrencyCode = string.Empty;
        CurrencyName = string.Empty;
    }
}