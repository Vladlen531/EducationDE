using Avalonia.Controls;
using Avalonia.Controls.Templates;
using EducationDE.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Avalonia;

namespace EducationDE;

public partial class MainWindow : Window
{
    private User _currentUser;   

     public MainWindow()
    {
        InitializeComponent();
    }

    public MainWindow(User user) 
    {
        InitializeComponent();
        _currentUser = user;

        ConfigureAccess();
        LoadProducts();
        LoadOrders();
        LoadUsers();
    }

    private void LoadProducts()
    {
        var products = App.DbContext.Products
        .Include(p => p.Category)
        .ToList();

    this.Title = "Loaded: " + products.Count;

    ProductsGrid.ItemsSource = null;
    ProductsGrid.ItemsSource = products;
    }

    private void LoadOrders()
    {
   var orders = App.DbContext.Orders
        .Include(o => o.Status)
        .Include(o => o.User)
        .ToList();

    OrdersGrid.ItemsSource = orders;
    }


    private void ConfigureAccess()
    {
        
        // ROLE_ID:
        // 1 - Админ
        // 2 - Менеджер
        // 3 - Гость

        if (_currentUser.RoleId == 3) // гость
        {
            OrdersTab.IsVisible = false;
            AdminPanel.IsVisible = false;
            AddProductButton.IsVisible = false;
            EditProductButton.IsVisible = false;
            DeleteProductButton.IsVisible = false;
        }

        if (_currentUser.RoleId == 2) // менеджер
        {
            AdminPanel.IsVisible = false;
        }
    }

    private async void AddProduct_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var window = new ProductEditWindow();
        var result = await window.ShowDialog<bool>(this);

        if (result)
            LoadProducts();
    }



    private async void EditProduct_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var selected = ProductsGrid.SelectedItem as Product;
        if (selected == null) return;

        var window = new ProductEditWindow(selected);
        var result = await window.ShowDialog<bool>(this);

        if (result)
            LoadProducts();
    }

    private void DeleteProduct_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var selected = ProductsGrid.SelectedItem as Product;
        if (selected == null) return;

        App.DbContext.Products.Remove(selected);
        App.DbContext.SaveChanges();

        LoadProducts();
    }


    private void SearchBox_KeyUp(object? sender, Avalonia.Input.KeyEventArgs e)
    {
     string search = SearchBox.Text?.Trim() ?? "";

    var query = App.DbContext.Products
        .Include(p => p.Category)
        .AsQueryable();

    if (!string.IsNullOrWhiteSpace(search))
    {
        query = query.Where(p =>
            EF.Functions.Like(p.ProductName, $"%{search}%"));
    }

    ProductsGrid.ItemsSource = query.ToList();
    }

         private async void ChangeStatus_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
    var selected = OrdersGrid.SelectedItem as Order;
    if (selected == null) return;

    var statuses = App.DbContext.OrderStatuses.ToList();

    var dialog = new Window
    {
        Width = 300,
        Height = 200,
        Title = "Смена статуса"
    };

    var combo = new ComboBox
    {
        ItemsSource = statuses,
        SelectedItem = statuses.FirstOrDefault(s => s.StatusId == selected.StatusId)
    };

    combo.ItemTemplate = new FuncDataTemplate<OrderStatus>((x, _) =>
        new TextBlock { Text = x.StatusName });

    var button = new Button
    {
        Content = "Сохранить"
    };

    button.Click += (_, __) =>
    {
        var newStatus = combo.SelectedItem as OrderStatus;
        if (newStatus == null) return;

        selected.StatusId = newStatus.StatusId;
        App.DbContext.SaveChanges();

        dialog.Close();
        LoadOrders();
    };

    dialog.Content = new StackPanel
    {
        Margin = new Thickness(10),
        Children = { combo, button }
    };

    await dialog.ShowDialog(this);
    }

    private void LoadUsers()
{
    var users = App.DbContext.Users
        .Include(u => u.Role)
        .ToList();

    UsersGrid.ItemsSource = users;
}

private async void ChangeRole_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
{
    var selected = UsersGrid.SelectedItem as User;
    if (selected == null) return;

    var roles = App.DbContext.Roles.ToList();

    var dialog = new Window
    {
        Width = 300,
        Height = 200,
        Title = "Смена роли"
    };

    var combo = new ComboBox
    {
        ItemsSource = roles,
        SelectedItem = roles.FirstOrDefault(r => r.RoleId == selected.RoleId)
    };

    combo.ItemTemplate = new FuncDataTemplate<Role>((x, _) =>
        new TextBlock { Text = x.RoleName });

    var button = new Button
    {
        Content = "Сохранить"
    };

    button.Click += (_, __) =>
    {
        var newRole = combo.SelectedItem as Role;
        if (newRole == null) return;

        selected.RoleId = newRole.RoleId;
        App.DbContext.SaveChanges();

        dialog.Close();
        LoadUsers();
    };

    dialog.Content = new StackPanel
    {
        Margin = new Thickness(10),
        Children = { combo, button }
    };

    await dialog.ShowDialog(this);
}

private void DeleteUser_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
{
    var selected = UsersGrid.SelectedItem as User;
    if (selected == null) return;

    if (selected.UserId == _currentUser.UserId)
        return; // нельзя удалить самого себя

    App.DbContext.Users.Remove(selected);
    App.DbContext.SaveChanges();

    LoadUsers();
}







}
