using System.Windows;
using System.Windows.Controls;
using Marketplace.WPF.Helpers;
using Marketplace.WPF.Models;
using Marketplace.WPF.Windows;

namespace Marketplace.WPF.Pages;

public partial class CartPage : UserControl
{
    public CartPage() => InitializeComponent();

    private async void Page_Loaded(object sender, RoutedEventArgs e) => await LoadAsync();

    private async Task LoadAsync()
    {
        try
        {
            CartResponse cart = await App.Api.GetCartAsync();
            CartGrid.ItemsSource = cart.Items;
            TotalText.Text = $"Итого: {cart.TotalAmount:C2}";
        }
        catch (Exception ex) { Ui.Error(ex); }
    }

    private CartLineDto? Selected => CartGrid.SelectedItem as CartLineDto;

    private async void Update_Click(object sender, RoutedEventArgs e)
    {
        if (Selected == null) { Ui.Info("Выберите товар в корзине."); return; }
        if (!int.TryParse(QuantityTextBox.Text, out int quantity) || quantity <= 0) { Ui.Info("Введите положительное количество."); return; }
        try { await App.Api.UpdateCartItemAsync(Selected.CartItemId, quantity); await LoadAsync(); }
        catch (Exception ex) { Ui.Error(ex); }
    }

    private async void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (Selected == null) { Ui.Info("Выберите товар в корзине."); return; }
        if (!Ui.Confirm("Удалить выбранный товар из корзины?")) return;
        try { await App.Api.RemoveCartItemAsync(Selected.CartItemId); await LoadAsync(); }
        catch (Exception ex) { Ui.Error(ex); }
    }

    private async void Checkout_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            CartResponse cart = await App.Api.GetCartAsync();
            if (cart.Items.Count == 0) { Ui.Info("Корзина пуста."); return; }
            var window = new CheckoutWindow(cart.TotalAmount) { Owner = Window.GetWindow(this) };
            if (window.ShowDialog() == true)
            {
                await LoadAsync();
                Ui.Info("Заказ оформлен. Посмотреть его можно в разделе «Мои заказы».");
            }
        }
        catch (Exception ex) { Ui.Error(ex); }
    }
}
