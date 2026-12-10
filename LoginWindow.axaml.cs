using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using chudo.Models;

namespace chudo;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
    }

    private async void LoginButton_Click(object? sender, RoutedEventArgs e)
    {
        string login = LoginBox.Text?.Trim() ?? "";

        if (login == "")
        {
            await MessageWindow.ShowAsync(this, "Предупреждение",
                "Введите логин и нажмите «Войти».", MessageType.Warning);
            return;
        }

        User? user;
        try
        {
            using var db = new PostgresContext();
            user = db.Users.FirstOrDefault(u => u.Login == login);
        }
        catch (Exception)
        {
            await MessageWindow.ShowAsync(this, "Ошибка",
                "Не удалось подключиться к базе данных. Проверьте, что PostgreSQL запущен.",
                MessageType.Error);
            return;
        }

        if (user == null)
        {
            await MessageWindow.ShowAsync(this, "Ошибка входа",
                "Пользователь с таким логином не найден. Проверьте логин и попробуйте ещё раз.",
                MessageType.Error);
            return;
        }

        OpenCatalog(user);
    }

    private void GuestButton_Click(object? sender, RoutedEventArgs e)
    {
        OpenCatalog(null);
    }

    private void OpenCatalog(User? user)
    {
        var catalogWindow = new CatalogWindow(user);
        catalogWindow.Show();
        Close();
    }
}
