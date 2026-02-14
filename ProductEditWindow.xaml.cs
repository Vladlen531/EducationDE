using Avalonia.Controls;
using Avalonia.Interactivity;
using EducationDE.Models;
using System.Linq;
using System;

    namespace EducationDE;

public partial class ProductEditWindow : Window
{
    private Product _product;

    public ProductEditWindow()
    {
        InitializeComponent();
        InitializeData(null);
    }

   public ProductEditWindow(Product product = null)
{
    InitializeComponent();
    InitializeData(product);

}

    private void InitializeData(Product? product)
{
    var categories = App.DbContext.Categories.ToList();
    CategoryBox.ItemsSource = categories;

    if (product == null)
    {
       _product = new Product();

  
    _product.ProductArticle = Guid.NewGuid().ToString().Substring(0, 8);
    _product.Unit = "шт.";
    _product.ManufacturerId = 1;
    _product.SupplierId = 1;

    if (categories.Any())
        CategoryBox.SelectedIndex = 0;
    }
    else
    {
        _product = product;

        NameBox.Text = _product.ProductName;
        PriceBox.Text = _product.Price.ToString();

        CategoryBox.SelectedItem =
            categories.FirstOrDefault(c => c.CategoryId == _product.CategoryId);
    }
    }

    private void Save_Click(object? sender, RoutedEventArgs e)
    {
         try
    {
        if (string.IsNullOrWhiteSpace(NameBox.Text))
        {
            return;
        }

        if (!decimal.TryParse(PriceBox.Text, out decimal price))
        {
            return;
        }

        var selectedCategory = CategoryBox.SelectedItem as Category;
        if (selectedCategory == null)
        {
            return;
        }

        _product.ProductName = NameBox.Text;
        _product.Price = price;
        _product.CategoryId = selectedCategory.CategoryId;
        _product.Unit = "шт.";

        if (_product.ProductId == 0)
        {
            App.DbContext.Products.Add(_product);
        }

        App.DbContext.SaveChanges();

        Close(true);
    }
  catch (Exception ex)
{
    var msg = new Window
    {
        Content = new TextBlock 
        { 
            Text = ex.ToString()   // ВАЖНО
        },
        Width = 600,
        Height = 400
    };

    msg.Show();
}
    }
}
