using System.Windows;
using lab4_13.Entity;
using lab4_13.Infrastructure;
using lab4_13.Request;

namespace lab4_13;

public partial class AddCarSeat : Window
{
    public AddCarSeatViewModel Vm { get; } = new();

    public AddCarSeat()
    {
        InitializeComponent();
        DataContext = Vm;
    }

    private async void AddClick(object sender, RoutedEventArgs e)
    {
        Vm.ErrorText = Vm.Validate(out var price, out var maxWeight, out var stock);
        if (Vm.ErrorText.Length > 0) return;

        Vm.IsBusy = true;
        try
        {
            await AddCarSeatRequest.Send(Vm.Model.Trim(), Vm.Type, price, maxWeight, stock);
            MessageBox.Show(this, "Автокрісло додано в асортимент.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }
        catch (Exception ex)
        {
            if (ex is ApiException api) Vm.ErrorText = api.Message;
            else ErrorHelper.Show(ex, "додати автокрісло", this);
        }
        finally
        {
            Vm.IsBusy = false;
        }
    }

    private void CloseClick(object sender, RoutedEventArgs e) => Close();
}
