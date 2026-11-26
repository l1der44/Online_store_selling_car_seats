using System.Windows;
using lab4_13.Entity;
using lab4_13.Infrastructure;
using lab4_13.Request;

namespace lab4_13;

public partial class Compare : Window
{
    public CompareViewModel Vm { get; }

    public Compare(List<CarSeatDto> carSeats)
    {
        InitializeComponent();
        Vm = new CompareViewModel(carSeats);
        DataContext = Vm;
    }

    private void DifferencesChecked(object sender, RoutedEventArgs e)
    {
        if (Vm != null) Vm.Mode = "differences";
    }

    private void FullChecked(object sender, RoutedEventArgs e)
    {
        if (Vm != null) Vm.Mode = "full";
    }

    private async void CompareClick(object sender, RoutedEventArgs e)
    {
        Vm.ErrorText = "";
        Vm.ResultText = "";
        Vm.Differences.Clear();
        if (Vm.First == null || Vm.Second == null)
        {
            Vm.ErrorText = "Оберіть обидва автокрісла для порівняння.";
            return;
        }

        Vm.IsBusy = true;
        try
        {
            var result = await CompareCarSeatsRequest.Send(Vm.First.Id, Vm.Second.Id, Vm.Mode);
            if (result.Mode == "differences")
            {
                if (result.Differences.Count == 0) Vm.ResultText = "Відмінностей не знайдено — характеристики однакові.";
                foreach (var d in result.Differences) Vm.Differences.Add(d);
            }
            else if (result.First != null && result.Second != null)
            {
                Vm.ResultText =
                    $"{result.First.Model}: {result.First.Type}, {result.First.Price:0} грн, до {result.First.MaxWeight} кг, на складі {result.First.Stock}\n" +
                    $"{result.Second.Model}: {result.Second.Type}, {result.Second.Price:0} грн, до {result.Second.MaxWeight} кг, на складі {result.Second.Stock}";
            }
        }
        catch (Exception ex)
        {
            if (ex is ApiException api) Vm.ErrorText = api.Message;
            else ErrorHelper.Show(ex, "порівняти автокрісла", this);
        }
        finally
        {
            Vm.IsBusy = false;
        }
    }

    private void CloseClick(object sender, RoutedEventArgs e) => Close();
}
