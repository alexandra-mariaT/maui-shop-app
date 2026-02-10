using Shop.Data.Service;
using Shop.Data.Entities;

namespace Shop.App;

public partial class ProductsPage : ContentPage
{
    private readonly ProductService _productService;
    private readonly CategoryService _categoryService;
    private List<Product> _allProducts = new();
    private List<Category> _categories = new();
    private const string AdminRole = "Admin";

    public ProductsPage(ProductService productService, CategoryService categoryService)
    {
        InitializeComponent();
        _productService = productService;
        _categoryService = categoryService;
        LoadData();
    }

    private async void LoadData()
    {
        _categories = await _categoryService.GetAllCategoriesAsync();
        _allProducts = await _productService.GetAllProductsAsync(); 
        
        AddCategoryPicker.ItemsSource = _categories;
        EditCategoryPicker.ItemsSource = _categories;
        
        var filterList = new List<Category> { new Category { Id = 0, Name = "-" } };
        filterList.AddRange(_categories);
        CategoryFilterPicker.ItemsSource = filterList;
        CategoryFilterPicker.SelectedIndex = 0;

        ApplyFilters();
    }

    private void OnFiltersChanged(object sender, EventArgs e) => ApplyFilters();

    private void ApplyFilters()
    {
        string searchText = ProductSearchBar.Text?.ToLower() ?? "";
        var selectedCat = CategoryFilterPicker.SelectedItem as Category;

        var filtered = _allProducts.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(searchText))
            filtered = filtered.Where(p => p.Name.ToLower().Contains(searchText));

        if (selectedCat != null && selectedCat.Id != 0)
            filtered = filtered.Where(p => p.CategoryId == selectedCat.Id);

        ProductsCollection.ItemsSource = filtered.ToList();
    }

    private async void OnAddProductClicked(object sender, EventArgs e)
    {
        if (AddCategoryPicker.SelectedItem is not Category cat || string.IsNullOrWhiteSpace(AddNameEntry.Text)) return;

        try
        {
            decimal.TryParse(AddPriceEntry.Text, out decimal p);
            int.TryParse(AddStockEntry.Text, out int s);

            await _productService.AddProductAsync(new Product { Name = AddNameEntry.Text, Price = p, Stock = s, CategoryId = cat.Id }, AdminRole);
            AddNameEntry.Text = AddPriceEntry.Text = AddStockEntry.Text = string.Empty;
            LoadData();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to add product: {ex.Message}", "OK");
        }
    }

    private async void OnUpdateProductClicked(object sender, EventArgs e)
    {
        if (!int.TryParse(EditIdEntry.Text, out int id)) return;
        var existing = _allProducts.FirstOrDefault(x => x.Id == id);
        if (existing == null) return;

        try
        {
            var updated = new Product
            {
                Id = id,
                Name = !string.IsNullOrWhiteSpace(EditNameEntry.Text) ? EditNameEntry.Text : existing.Name,
                Price = decimal.TryParse(EditPriceEntry.Text, out decimal p) ? p : existing.Price,
                Stock = int.TryParse(EditStockEntry.Text, out int s) ? s : existing.Stock,
                CategoryId = (EditCategoryPicker.SelectedItem is Category c) ? c.Id : existing.CategoryId
            };

            await _productService.UpdateProductAsync(updated, AdminRole);
            EditIdEntry.Text = EditNameEntry.Text = EditPriceEntry.Text = EditStockEntry.Text = string.Empty;
            LoadData();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to update product: {ex.Message}", "OK");
        }
    }

    private async void OnDeleteProductClicked(object sender, EventArgs e)
    {
        if (int.TryParse(DeleteIdEntry.Text, out int id) && await DisplayAlert("Confirm", "Are you sure?", "Yes", "No"))
        {
            try
            {
                await _productService.DeleteProductAsync(id, AdminRole);
                DeleteIdEntry.Text = string.Empty;
                LoadData();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to delete product: {ex.Message}", "OK");
            }
        }
    }
}