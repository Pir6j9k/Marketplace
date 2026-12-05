using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Marketplace.WPF.Helpers;
using Marketplace.WPF.Models;
using Marketplace.WPF.Windows;

namespace Marketplace.WPF.Pages;

public partial class CatalogPage : UserControl
{
    public CatalogPage()
    {
        InitializeComponent();
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            var categories = await App.Api.GetCategoriesAsync();
            CategoryComboBox.ItemsSource = new[] { new CategoryDto { CategoryId = 0, CategoryName = "Все категории" } }.Concat(categories).ToList();
            CategoryComboBox.DisplayMemberPath = "CategoryName";
            CategoryComboBox.SelectedValuePath = "CategoryId";
            CategoryComboBox.SelectedIndex = 0;
            await SearchAsync();
        }
        catch (Exception ex) { Ui.Error(ex); }
    }

    private async Task SearchAsync()
    {
        decimal? min = ParsePrice(MinPriceTextBox.Text);
        decimal? max = ParsePrice(MaxPriceTextBox.Text);
        int? categoryId = CategoryComboBox.SelectedValue is int id && id > 0 ? id : null;
        var products = await App.Api.GetProductsAsync(SearchTextBox.Text.Trim(), categoryId, min, max, AvailableOnlyCheckBox.IsChecked == true);
        ProductsGrid.ItemsSource = products;
    }

    private static decimal? ParsePrice(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        if (decimal.TryParse(value, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal result) ||
            decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out result)) return result;
        throw new InvalidOperationException("Некорректно указана цена фильтра.");
    }

    private ProductDto? SelectedProduct => ProductsGrid.SelectedItem as ProductDto;

    private async void Search_Click(object sender, RoutedEventArgs e)
    {
        try { await SearchAsync(); }
        catch (Exception ex) { Ui.Error(ex); }
    }

    private void ProductsGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e) => Details_Click(sender, e);

    private void Details_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedProduct == null) { Ui.Info("Выберите товар."); return; }
        ((MainWindow)Window.GetWindow(this)!).ShowPage(new ProductDetailsPage(SelectedProduct.ProductId));
    }

    private async void AddCart_Click(object sender, RoutedEventArgs e)
    {
        if (!RequireLogin()) return;
        if (SelectedProduct == null) { Ui.Info("Выберите товар."); return; }
        try { await App.Api.AddCartItemAsync(SelectedProduct.ProductId, 1); Ui.Info("Товар добавлен в корзину."); }
        catch (Exception ex) { Ui.Error(ex); }
    }

    private async void AddFavorite_Click(object sender, RoutedEventArgs e)
    {
        if (!RequireLogin()) return;
        if (SelectedProduct == null) { Ui.Info("Выберите товар."); return; }
        try { await App.Api.AddFavoriteAsync(SelectedProduct.ProductId); Ui.Info("Товар добавлен в избранное."); }
        catch (Exception ex) { Ui.Error(ex); }
    }

    private void BuyNow_Click(object sender, RoutedEventArgs e)
    {
        if (!RequireLogin()) return;
        if (SelectedProduct == null) { Ui.Info("Выберите товар."); return; }
        var window = new CheckoutWindow(SelectedProduct.Price, SelectedProduct.ProductId, 1) { Owner = Window.GetWindow(this) };
        if (window.ShowDialog() == true) Ui.Info("Заказ оформлен.");
    }

    private bool RequireLogin()
    {
        if (Session.CurrentUser != null) return true;
        Ui.Info("Для этого действия необходимо войти в аккаунт.");
        ((MainWindow)Window.GetWindow(this)!).ShowPage(new LoginPage());
        return false;
    }
}
