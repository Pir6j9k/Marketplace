using System.Windows;
using System.Windows.Controls;
using Marketplace.WPF.Helpers;
using Marketplace.WPF.Models;

namespace Marketplace.WPF.Windows;

public partial class CheckoutWindow : Window
{
    private readonly decimal _total;
    private readonly int? _productId;
    private readonly int _quantity;

    public CheckoutWindow(decimal total, int? productId = null, int quantity = 1)
    {
        InitializeComponent();
        _total = total;
        _productId = productId;
        _quantity = quantity;
        TotalText.Text = $"Стоимость заказа: {_total:C2}";
        Loaded += async (_, _) => await LoadOptionsAsync();
    }

    private async Task LoadOptionsAsync()
    {
        try
        {
            var methods = await App.Api.GetDeliveryMethodsAsync();
            if (_total <= 600m) methods = methods.Where(x => x.DeliveryMethodId == 2).ToList();
            MethodComboBox.ItemsSource = methods;
            MethodComboBox.DisplayMemberPath = "MethodName";
            MethodComboBox.SelectedValuePath = "DeliveryMethodId";
            MethodComboBox.SelectedIndex = methods.Count > 0 ? 0 : -1;

            var points = await App.Api.GetPickupPointsAsync();
            PickupComboBox.ItemsSource = points;
            PickupComboBox.DisplayMemberPath = "PointName";
            PickupComboBox.SelectedValuePath = "PickupPointId";
            PickupComboBox.SelectedIndex = points.Count > 0 ? 0 : -1;
            UpdateFields();
        }
        catch (Exception ex) { Ui.Error(ex); }
    }

    private void MethodComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateFields();

    private void UpdateFields()
    {
        int? methodId = MethodComboBox.SelectedValue is int value ? value : null;
        AddressPanel.Visibility = methodId == 1 ? Visibility.Visible : Visibility.Collapsed;
        PickupPanel.Visibility = methodId == 2 ? Visibility.Visible : Visibility.Collapsed;
    }

    private async void Submit_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            int? methodId = MethodComboBox.SelectedValue is int value ? value : null;
            if (methodId == null) { Ui.Info("Выберите способ получения."); return; }
            if (_total <= 600m && methodId != 2)
            {
                Ui.Info("При сумме заказа до 600 рублей доступен только самовывоз.");
                return;
            }

            string? address = null;
            int? pickupId = null;
            if (methodId == 1)
            {
                address = AddressTextBox.Text.Trim();
                if (string.IsNullOrWhiteSpace(address)) { Ui.Info("Введите адрес доставки."); return; }
            }
            else
            {
                pickupId = PickupComboBox.SelectedValue is int pointId ? pointId : null;
                if (pickupId == null) { Ui.Info("Выберите пункт выдачи."); return; }
            }

            if (_productId.HasValue)
                await App.Api.BuyNowAsync(new BuyNowRequest(_productId.Value, _quantity, methodId.Value, address, pickupId));
            else
                await App.Api.CheckoutCartAsync(new CheckoutRequest(methodId.Value, address, pickupId));

            DialogResult = true;
            Close();
        }
        catch (Exception ex) { Ui.Error(ex); }
    }
}
