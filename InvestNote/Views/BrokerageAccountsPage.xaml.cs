using InvestNote.ViewModels;

namespace InvestNote.Views;

public partial class BrokerageAccountsPage : ContentPage
{
    private readonly BrokerageAccountsViewModel _viewModel;

    public BrokerageAccountsPage(BrokerageAccountsViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _viewModel.LoadAsync();
    }

    private void OnAddAccountClicked(object sender, EventArgs e)
    {
        AddAccountOverlay.IsVisible = true;
    }

    private void OnCloseAccountClicked(object sender, EventArgs e)
    {
        AddAccountOverlay.IsVisible = false;
        AddBrokerForm.IsVisible = false;
        AddCurrencyForm.IsVisible = false;
    }

    private void OnAddBrokerClicked(object sender, EventArgs e)
    {
        AddBrokerForm.IsVisible = !AddBrokerForm.IsVisible;
        AddCurrencyForm.IsVisible = false;
    }

    private void OnCancelBrokerClicked(object sender, EventArgs e)
    {
        AddBrokerForm.IsVisible = false;
    }

    private void OnAddCurrencyClicked(object sender, EventArgs e)
    {
        AddCurrencyForm.IsVisible = !AddCurrencyForm.IsVisible;
        AddBrokerForm.IsVisible = false;
    }

    private void OnCancelCurrencyClicked(object sender, EventArgs e)
    {
        AddCurrencyForm.IsVisible = false;
    }

    private void OnAddCashOperationClicked(object sender, EventArgs e)
    {
        AddCashOperationOverlay.IsVisible = true;
    }

    private void OnCloseCashOperationClicked(object sender, EventArgs e)
    {
        AddCashOperationOverlay.IsVisible = false;
    }
}