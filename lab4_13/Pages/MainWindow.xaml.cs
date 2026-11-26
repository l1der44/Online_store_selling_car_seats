using System.Windows;
using System.Windows.Input;
using lab4_13.Entity;
using lab4_13.Infrastructure;
using lab4_13.Request;

namespace lab4_13;

public partial class MainWindow : Window
{
    public CatalogViewModel Catalog { get; } = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = Catalog;
        HelloText.Text = $"Вітаємо, {AppSession.Email}!";
        Loaded += async (_, _) => await SearchAsync();
    }

    private async void SearchClick(object sender, RoutedEventArgs e) => await SearchAsync();

    private async Task SearchAsync()
    {
        Catalog.ErrorText = "";
        Catalog.IsBusy = true;
        try
        {
            var seats = await SearchCarSeatsRequest.Send(Catalog.Query.Trim());
            Catalog.CarSeats.Clear();
            foreach (var s in seats) Catalog.CarSeats.Add(s);
            Catalog.StatusText = $"Знайдено автокрісел: {seats.Count}";
        }
        catch (Exception ex)
        {
            if (ex is ApiException api) Catalog.ErrorText = api.Message;
            else ErrorHelper.Show(ex, "завантажити каталог", this);
        }
        finally
        {
            Catalog.IsBusy = false;
        }
    }

    private void Grid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (Grid.SelectedItem is not CarSeatDto seat) return;
        var details = new CarSeatDetails(seat.Id);
        details.Owner = this;
        details.ShowDialog();
        _ = SearchAsync();
    }

    private void AddCarSeatClick(object sender, RoutedEventArgs e)
    {
        var add = new AddCarSeat { Owner = this };
        add.ShowDialog();
        _ = SearchAsync();
    }

    private void CompareClick(object sender, RoutedEventArgs e)
    {
        var compare = new Compare(Catalog.CarSeats.ToList()) { Owner = this };
        compare.ShowDialog();
    }

    private void CartClick(object sender, RoutedEventArgs e)
    {
        var cart = new Cart { Owner = this };
        cart.ShowDialog();
    }

    private async void LogoutClick(object sender, RoutedEventArgs e)
    {
        try
        {
            await LogoutRequest.Send();
        }
        catch (Exception ex)
        {
            if (ex is not ApiException) ErrorHelper.Show(ex, "повідомити сервер про вихід", this);
        }

        WindowNavigator.ToLogin();
    }
}
