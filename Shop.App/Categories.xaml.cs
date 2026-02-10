using Shop.Data.Service;
using Shop.Data.Entities;
using System.Diagnostics;

namespace Shop.App;

public partial class CategoriesPage : ContentPage
{
    private readonly CategoryService _categoryService;
    private List<Category> _allCategories = new();
    private const string AdminRole = "Admin"; 

    public CategoriesPage(CategoryService categoryService)
    {
        InitializeComponent();
        _categoryService = categoryService;
        LoadCategories();
    }

    private async void LoadCategories()
    {
        _allCategories = await _categoryService.GetAllCategoriesAsync();
        CategoriesCollection.ItemsSource = _allCategories;
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        string filter = e.NewTextValue?.ToLower() ?? "";
        CategoriesCollection.ItemsSource = _allCategories
            .Where(c => c.Name.ToLower().Contains(filter))
            .ToList();
    }

    private async void OnAddCategoryClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(AddNameEntry.Text))
        {
            await DisplayAlert("Warning", "Name is required!", "OK");
            return;
        }

        try
        {
            var newCat = new Category { Name = AddNameEntry.Text.Trim() };
            await _categoryService.AddCategoryAsync(newCat, AdminRole);
            
            Trace.WriteLine($"[ADMIN] Category added: {newCat.Name}");
            AddNameEntry.Text = string.Empty;
            LoadCategories();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to add category: {ex.Message}", "OK");
        }
    }

    private async void OnUpdateCategoryClicked(object sender, EventArgs e)
    {
        if (!int.TryParse(EditIdEntry.Text, out int id) || string.IsNullOrWhiteSpace(EditNameEntry.Text))
        {
            await DisplayAlert("Warning", "Invalid ID or name!", "OK");
            return;
        }

        try
        {
            await _categoryService.UpdateCategoryAsync(id, EditNameEntry.Text.Trim(), AdminRole);
            
            Trace.WriteLine($"[ADMIN] Category ID {id} updated.");
            EditIdEntry.Text = EditNameEntry.Text = string.Empty;
            LoadCategories();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to update category: {ex.Message}", "OK");
        }
    }

    private async void OnDeleteCategoryClicked(object sender, EventArgs e)
    {
        if (!int.TryParse(DeleteIdEntry.Text, out int id)) return;

        bool confirm = await DisplayAlert("Confirm", "Are you sure you want to delete this category?", "Yes", "No");
        if (confirm)
        {
            try
            {
                await _categoryService.DeleteCategoryAsync(id, AdminRole);
                Trace.WriteLine($"[ADMIN] Category deleted ID: {id}");
                DeleteIdEntry.Text = string.Empty;
                LoadCategories();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to delete category: {ex.Message}", "OK");
            }
        }
    }
}