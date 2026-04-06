namespace Astronomy;

// Тобі може знадобитися цей using, якщо сторінки лежать у папці Pages
using Astronomy.Pages;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Реєструємо маршрут для переходу на сторінку деталей
        // Тепер команда GoToAsync("astronomicalbodydetails") буде працювати
        Routing.RegisterRoute("astronomicalbodydetails", typeof(AstronomicalBodyPage));
    }
}