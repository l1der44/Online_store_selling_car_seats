using System.Windows;
using lab4_13.Entity;
using lab4_13.Infrastructure;
using lab4_13.Request;

namespace lab4_13;

public partial class Cart : Window
{
    public CartViewModel Vm { get; } = new();

    public Cart()
    {
        InitializeComponent();
        DataContext = Vm;
        Loaded += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        Vm.IsBusy = true;
        try
        {
            var items = await MyCartRequest.Send();
            Vm.Items.Clear();
            foreach (var i in items) Vm.Items.Add(i);
            var total = items.Sum(x => x.Price * x.Quantity);
            Vm.StatusText = items.Count == 0 ? "Корзина порожня." : $"Разом до сплати: {total:0} грн";
        }
        catch (Exception ex)
        {
            if (ex is ApiException api) Vm.ErrorText = api.Message;
            else ErrorHelper.Show(ex, "завантажити корзину", this);
        }
        finally
        {
            Vm.IsBusy = false;
        }
    }

    private async void OrderClick(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(Vm.Address))
        {
            Vm.ErrorText = "Введіть адресу відділення пошти.";
            return;
        }

        Vm.ErrorText = "";
        Vm.IsBusy = true;
        try
        {
            var count = await OrderRequest.Send(Vm.Address.Trim());
            MessageBox.Show(this, $"Замовлення оформлено: {count} шт.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }
        catch (Exception ex)
        {
            if (ex is ApiException api) Vm.ErrorText = api.Message;
            else ErrorHelper.Show(ex, "оформити замовлення", this);
        }
        finally
        {
            Vm.IsBusy = false;
        }
    }

    private void CloseClick(object sender, RoutedEventArgs e) => Close();
}
