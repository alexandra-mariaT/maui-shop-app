using Shop.Data.Entities;
using Shop.Data.Service;
using System.Diagnostics;

namespace Shop.App;

public partial class UsersProductsPage : ContentPage
{
    private readonly ProductService _productService;
    private readonly CategoryService _categoryService;
    private List<Product> _allProducts = new();

    public UsersProductsPage(ProductService productService, CategoryService categoryService)
    {
        InitializeComponent();
        _productService = productService;
        _categoryService = categoryService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadData();
    }

    private async Task LoadData()
    {
        try
        {
            Trace.WriteLine("Start loading products...");
            
            _allProducts = await _productService.GetAllProductsAsync();
            Trace.WriteLine($"Found {_allProducts.Count} products");

            var categories = await _categoryService.GetAllCategoriesAsync();
            var filterList = new List<Category> { new Category { Id = 0, Name = "All categories" } };
            filterList.AddRange(categories);
            
            CategoryPicker.ItemsSource = filterList;
            CategoryPicker.SelectedIndex = 0;

            ApplyFilters();
        }
        catch (Exception ex)
        {
            Trace.WriteLine($"ERROR LOAD DATA: {ex.Message}");
            await DisplayAlert("Error", "Could not load data", "OK");
        }
    }

    private void OnFilterChanged(object sender, EventArgs e)
    {
        ApplyFilters();
    }

    private void ApplyFilters()
    {
        var text = ProductSearchBar.Text?.ToLower() ?? "";
        var selectedCat = CategoryPicker.SelectedItem as Category;

        var filtered = _allProducts.Where(p => 
            (string.IsNullOrEmpty(text) || p.Name.ToLower().Contains(text)) &&
            (selectedCat == null || selectedCat.Id == 0 || p.CategoryId == selectedCat.Id)
        ).ToList();

        ProductsCollection.ItemsSource = filtered;
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Logout", "Are you sure you want to log out?", "Yes", "No");
        if (confirm)
        {
            var userService = Handler.MauiContext.Services.GetRequiredService<UserService>();
            var serviceProvider = Handler.MauiContext.Services;
            Application.Current.Windows[0].Page = new NavigationPage(new MainPage(userService, serviceProvider));
        }
    }
}