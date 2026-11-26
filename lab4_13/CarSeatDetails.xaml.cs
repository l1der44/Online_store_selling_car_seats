using System.Globalization;
using System.Windows;
using lab4_13.Entity;
using lab4_13.Infrastructure;
using lab4_13.Request;

namespace lab4_13;

public partial class CarSeatDetails : Window
{
    public CarSeatDetailsViewModel Vm { get; } = new();
    private readonly int _carSeatId;

    public CarSeatDetails(int carSeatId)
    {
        InitializeComponent();
        DataContext = Vm;
        _carSeatId = carSeatId;
        Loaded += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        Vm.IsBusy = true;
        try
        {
            var dto = await CarSeatDetailsRequest.Send(_carSeatId);
            Vm.Load(dto);
        }
        catch (Exception ex)
        {
            if (ex is ApiException api) Vm.ErrorText = api.Message;
            else ErrorHelper.Show(ex, "завантажити інформацію про автокрісло", this);
        }
        finally
        {
            Vm.IsBusy = false;
        }
    }

    private async void SaveClick(object sender, RoutedEventArgs e)
    {
        Vm.ErrorText = Vm.ValidateFields(out var price, out var maxWeight);
        if (Vm.ErrorText.Length > 0) return;

        Vm.IsBusy = true;
        try
        {
            await UpdateCarSeatRequest.Send(_carSeatId, Vm.Model.Trim(), Vm.Type, price, maxWeight);
            Vm.Load(await CarSeatDetailsRequest.Send(_carSeatId));
            MessageBox.Show(this, "Інформацію про автокрісло оновлено.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            if (ex is ApiException api) Vm.ErrorText = api.Message;
            else ErrorHelper.Show(ex, "оновити автокрісло", this);
        }
        finally
        {
            Vm.IsBusy = false;
        }
    }

    private async void UpdateStockClick(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(Vm.Stock, NumberStyles.Integer, CultureInfo.InvariantCulture, out var quantity) || quantity < 0)
        {
            Vm.ErrorText = "Кількість на складі має бути цілим невід'ємним числом.";
            return;
        }

        Vm.ErrorText = "";
        Vm.IsBusy = true;
        try
        {
            await UpdateStockRequest.Send(_carSeatId, quantity);
            MessageBox.Show(this, "Запаси автокрісла оновлено.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            if (ex is ApiException api) Vm.ErrorText = api.Message;
            else ErrorHelper.Show(ex, "оновити запаси", this);
        }
        finally
        {
            Vm.IsBusy = false;
        }
    }

    private async void AddToCartClick(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(Vm.AddQuantity, NumberStyles.Integer, CultureInfo.InvariantCulture, out var quantity) || quantity <= 0)
        {
            Vm.ErrorText = "Кількість для корзини має бути додатним цілим числом.";
            return;
        }

        Vm.ErrorText = "";
        Vm.IsBusy = true;
        try
        {
            await AddToCartRequest.Send(_carSeatId, quantity);
            MessageBox.Show(this, "Автокрісло додано в корзину.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            if (ex is ApiException api) Vm.ErrorText = api.Message;
            else ErrorHelper.Show(ex, "додати в корзину", this);
        }
        finally
        {
            Vm.IsBusy = false;
        }
    }

    private void CloseClick(object sender, RoutedEventArgs e) => Close();
}
