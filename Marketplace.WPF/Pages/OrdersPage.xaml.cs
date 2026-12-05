using System.Windows;
using System.Windows.Controls;
using Marketplace.WPF.Helpers;
using Marketplace.WPF.Models;

namespace Marketplace.WPF.Pages;

public partial class OrdersPage : UserControl
{
    private string _sort = "new";

    public OrdersPage() => InitializeComponent();

    private async void Page_Loaded(object sender, RoutedEventArgs e) => await LoadAsync();

    private async Task LoadAsync()
    {
        try
        {
            OrdersGrid.ItemsSource = await App.Api.GetOrdersAsync(_sort);
            OrderDetailsText.Text = "Выберите заказ.";
        }
        catch (Exception ex) { Ui.Error(ex); }
    }

    private async void OrdersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (OrdersGrid.SelectedItem is not OrderDto item) return;
        try
        {
            OrderDto order = await App.Api.GetOrderAsync(item.OrderId);
            OrderDetailsText.Text = $"Заказ №{order.OrderId}\nДата: {order.OrderDate:g}\nСтатус: {order.Status}\n" +
                $"Способ получения: {order.DeliveryMethod}\nАдрес: {order.DeliveryAddress ?? "не указан"}\n" +
                $"ПВЗ: {order.PickupPoint ?? "не выбран"}\n\n" +
                string.Join("\n", order.Items.Select(x => $"{x.ProductNameSnapshot}: {x.Quantity} × {x.UnitPrice:C2} = {x.LineTotal:C2}")) +
                $"\n\nИтого: {order.TotalAmount:C2}";
        }
        catch (Exception ex) { Ui.Error(ex); }
    }

    private async void Newest_Click(object sender, RoutedEventArgs e) { _sort = "new"; await LoadAsync(); }
    private async void Oldest_Click(object sender, RoutedEventArgs e) { _sort = "old"; await LoadAsync(); }
    private async void Refresh_Click(object sender, RoutedEventArgs e) => await LoadAsync();

    private async void Cancel_Click(object sender, RoutedEventArgs e)
    {
        if (OrdersGrid.SelectedItem is not OrderDto order) { Ui.Info("Выберите заказ."); return; }
        if (!Ui.Confirm($"Отменить заказ №{order.OrderId}?")) return;
        try { await App.Api.CancelOrderAsync(order.OrderId); await LoadAsync(); }
        catch (Exception ex) { Ui.Error(ex); }
    }
}
