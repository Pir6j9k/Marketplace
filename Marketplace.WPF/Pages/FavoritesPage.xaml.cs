using System.Windows;
using System.Windows.Controls;
using Marketplace.WPF.Helpers;
using Marketplace.WPF.Models;

namespace Marketplace.WPF.Pages;

public partial class FavoritesPage : UserControl
{
    public FavoritesPage() => InitializeComponent();

    private async void Page_Loaded(object sender, RoutedEventArgs e) => await LoadAsync();

    private async Task LoadAsync()
    {
        try
        {
            var favorites = await App.Api.GetFavoritesAsync();
            FavoritesGrid.ItemsSource = favorites.Select(x => x.Product).ToList();
        }
        catch (Exception ex) { Ui.Error(ex); }
    }

    private ProductDto? Selected => FavoritesGrid.SelectedItem as ProductDto;

    private void Details_Click(object sender, RoutedEventArgs e)
    {
        if (Selected == null) { Ui.Info("Выберите товар."); return; }
        ((MainWindow)Window.GetWindow(this)!).ShowPage(new ProductDetailsPage(Selected.ProductId));
    }

    private async void Move_Click(object sender, RoutedEventArgs e)
    {
        if (Selected == null) { Ui.Info("Выберите товар."); return; }
        try { await App.Api.MoveFavoriteToCartAsync(Selected.ProductId); await LoadAsync(); Ui.Info("Товар перенесён в корзину."); }
        catch (Exception ex) { Ui.Error(ex); }
    }

    private async void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (Selected == null) { Ui.Info("Выберите товар."); return; }
        try { await App.Api.RemoveFavoriteAsync(Selected.ProductId); await LoadAsync(); }
        catch (Exception ex) { Ui.Error(ex); }
    }
}
