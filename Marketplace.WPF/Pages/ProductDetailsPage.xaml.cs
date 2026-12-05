using System.Windows;
using System.Windows.Controls;
using Marketplace.WPF.Helpers;
using Marketplace.WPF.Models;
using Marketplace.WPF.Windows;

namespace Marketplace.WPF.Pages;

public partial class ProductDetailsPage : UserControl
{
    private readonly int _productId;
    private ProductDto? _product;

    public ProductDetailsPage(int productId)
    {
        InitializeComponent();
        _productId = productId;
        RatingComboBox.ItemsSource = Enumerable.Range(1, 5).Reverse().ToList();
        RatingComboBox.SelectedIndex = 0;
        ReviewPanel.Visibility = Session.CurrentUser == null ? Visibility.Collapsed : Visibility.Visible;
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e) => await LoadAsync();

    private async Task LoadAsync()
    {
        try
        {
            _product = await App.Api.GetProductAsync(_productId);
            ProductInfoText.Text = $"{_product.ProductName}\n\nЦена: {_product.Price:C2}\nКатегория: {_product.CategoryName}\n" +
                $"Остаток: {_product.StockQuantity}\nВ упаковке: {_product.PackageQuantity?.ToString() ?? "не указано"}\n" +
                $"Оценка: {_product.AverageRating} ({_product.ReviewCount} отзывов)\n\n{_product.Description}";
            ProductImage.Source = await App.Api.LoadImageAsync(_product.ImagePath);
            ReviewsGrid.ItemsSource = await App.Api.GetReviewsAsync(_productId);
        }
        catch (Exception ex) { Ui.Error(ex); }
    }

    private async void AddCart_Click(object sender, RoutedEventArgs e)
    {
        if (!RequireLogin()) return;
        try { await App.Api.AddCartItemAsync(_productId, 1); Ui.Info("Товар добавлен в корзину."); }
        catch (Exception ex) { Ui.Error(ex); }
    }

    private async void AddFavorite_Click(object sender, RoutedEventArgs e)
    {
        if (!RequireLogin()) return;
        try { await App.Api.AddFavoriteAsync(_productId); Ui.Info("Товар добавлен в избранное."); }
        catch (Exception ex) { Ui.Error(ex); }
    }

    private void BuyNow_Click(object sender, RoutedEventArgs e)
    {
        if (!RequireLogin() || _product == null) return;
        var window = new CheckoutWindow(_product.Price, _product.ProductId, 1) { Owner = Window.GetWindow(this) };
        if (window.ShowDialog() == true) Ui.Info("Заказ оформлен.");
    }

    private async void AddReview_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            int rating = RatingComboBox.SelectedItem is int value ? value : 5;
            await App.Api.AddReviewAsync(_productId, rating, ReviewTextBox.Text.Trim());
            ReviewTextBox.Clear();
            await LoadAsync();
            Ui.Info("Отзыв добавлен.");
        }
        catch (Exception ex) { Ui.Error(ex); }
    }

    private bool RequireLogin()
    {
        if (Session.CurrentUser != null) return true;
        Ui.Info("Сначала войдите в аккаунт.");
        ((MainWindow)Window.GetWindow(this)!).ShowPage(new LoginPage());
        return false;
    }
}
