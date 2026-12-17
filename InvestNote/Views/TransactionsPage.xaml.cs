using InvestNote.ViewModels;

namespace InvestNote.Views;

public partial class TransactionsPage : ContentPage
{
    private readonly TransactionsViewModel _viewModel;

    public TransactionsPage(TransactionsViewModel viewModel)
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

    private void OnAddTransactionClicked(object sender, EventArgs e)
    {
        AddTransactionOverlay.IsVisible = true;
    }

    private void OnCloseTransactionClicked(object sender, EventArgs e)
    {
        AddTransactionOverlay.IsVisible = false;
        AddAssetTypeForm.IsVisible = false;
        AddInstrumentForm.IsVisible = false;
    }

    private void OnAddAssetTypeClicked(object sender, EventArgs e)
    {
        AddAssetTypeForm.IsVisible = !AddAssetTypeForm.IsVisible;
        AddInstrumentForm.IsVisible = false;
    }

    private void OnCancelAssetTypeClicked(object sender, EventArgs e)
    {
        AddAssetTypeForm.IsVisible = false;
    }

    private void OnAddInstrumentClicked(object sender, EventArgs e)
    {
        AddInstrumentForm.IsVisible = !AddInstrumentForm.IsVisible;
        AddAssetTypeForm.IsVisible = false;
    }

    private void OnCancelInstrumentClicked(object sender, EventArgs e)
    {
        AddInstrumentForm.IsVisible = false;
    }
}