using Shop.Data.Service;
using Shop.Data.Entities;
using System.Diagnostics;

namespace Shop.App;

public partial class MainPage : ContentPage
{
    private readonly UserService _userService;
    private readonly IServiceProvider _serviceProvider;

    public MainPage(UserService userService, IServiceProvider serviceProvider)
    {
        InitializeComponent();
        _userService = userService;
        _serviceProvider = serviceProvider;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _userService.CreateFirstAdminAsync();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        string userStr = UsernameEntry.Text?.Trim() ?? "";
        string passStr = PasswordEntry.Text ?? "";

        if (string.IsNullOrEmpty(userStr) || string.IsNullOrEmpty(passStr))
        {
            await DisplayAlert("Warning", "Please enter username and password!", "OK");
            return;
        }

        try
        {
            bool succes = await _userService.CheckLoginAsync(userStr, passStr);

            if (succes)
            {
                var users = await _userService.GetAllUsersAsync();
                var loggedUser = users.FirstOrDefault(u => u.Username == userStr);

                if (loggedUser != null)
                {
                    var userService = _serviceProvider.GetRequiredService<UserService>();
                    var productService = _serviceProvider.GetRequiredService<ProductService>();
                    var categoryService = _serviceProvider.GetRequiredService<CategoryService>();

                    if (Application.Current?.Windows.Count > 0)
                    {
                        if (loggedUser.Role == "Admin")
                            Application.Current.Windows[0].Page = new NavigationPage(new AdminPage(userService, productService, categoryService));
                        else
                            Application.Current.Windows[0].Page = new NavigationPage(new UsersProductsPage(productService, categoryService));
                    }
                }
            }
            else
            {
                await DisplayAlert("Error", "Invalid username or password", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Login failed: {ex.Message}", "OK");
        }
    }
}