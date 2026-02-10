using Shop.Data.Service;

namespace Shop.App;

public partial class AdminPage : ContentPage
{
    private readonly UserService _userService;
    private readonly ProductService _productService;
    private readonly CategoryService _categoryService;

    public AdminPage(UserService userService, ProductService productService, CategoryService categoryService)
    {
        InitializeComponent();

        _userService = userService;
        _productService = productService;
        _categoryService = categoryService;
    }

    private async void OnManageUsersClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new UsersPage(_userService));
    }

    private async void OnManageProductsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductsPage(_productService, _categoryService));
    }

    private async void OnManageCategoriesClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CategoriesPage(_categoryService));
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        //Application.Current.MainPage = new NavigationPage(new MainPage(_userService, null)); 
            bool confirm = await DisplayAlert("Logout", "Are you sure you want to log out?", "Yes", "No");
        if (confirm)
        {
            var userService = Handler.MauiContext.Services.GetRequiredService<UserService>();
            var serviceProvider = Handler.MauiContext.Services;
            Application.Current.Windows[0].Page = new NavigationPage(new MainPage(userService, serviceProvider));
        }
    }
}