using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Linq;

namespace EducationDE;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
    }

    private void Login_Click(object? sender, RoutedEventArgs e)
    {
 var login = LoginBox.Text;
    var password = PasswordBox.Text;

    var user = App.DbContext.Users
        .FirstOrDefault(u => u.Login == login && u.PasswordHash == password);

    if (user == null)
    {
        ErrorText.Text = "Неверный логин или пароль";
        return;
    }

    var main = new MainWindow(user);
    main.Show();
    this.Close();
    }
}
