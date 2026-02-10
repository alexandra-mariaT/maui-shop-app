using Shop.Data.Service;
using Shop.Data.Entities;
using System.Diagnostics;

namespace Shop.App;

public partial class UsersPage : ContentPage
{
    private readonly UserService _userService;
    private List<User> _allUsers = new();

    public UsersPage(UserService userService)
    {
        InitializeComponent();
        _userService = userService;
        LoadUsers();
    }

    private async void LoadUsers()
    {
        _allUsers = await _userService.GetAllUsersAsync();
        UsersCollection.ItemsSource = _allUsers;
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        string filter = e.NewTextValue?.ToLower() ?? "";
        UsersCollection.ItemsSource = _allUsers
            .Where(u => u.Username.ToLower().Contains(filter) || 
                       (u.FullName?.ToLower().Contains(filter) ?? false))
            .ToList();
    }

    private async void OnAddUserClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(AddUserEntry.Text) || string.IsNullOrWhiteSpace(AddPassEntry.Text))
        {
            await DisplayAlert("Warning", "Username and password are required!", "OK");
            return;
        }

        try
        {
            string specialCharacters = @"!.,_?";
            if (AddPassEntry.Text.Length < 3)
            {
                await DisplayAlert("Error", "Password must be at least 3 characters long", "OK");
                return;
            }

            if (!AddPassEntry.Text.Any(ch => specialCharacters.Contains(ch)))
            {
                await DisplayAlert("Error", "Password must contain at least one special character", "OK");
                return;
            }

            bool succes = await _userService.RegisterUserAsync(
                AddUserEntry.Text.Trim(), 
                AddPassEntry.Text, 
                AddRolePicker.SelectedItem?.ToString() ?? "User",
                AddFullEntry.Text?.Trim() ?? ""
            );

            if (succes)
            {
                AddFullEntry.Text = AddUserEntry.Text = AddPassEntry.Text = string.Empty;
                LoadUsers();
                await DisplayAlert("Success", "User created!", "OK");
            }
            else
            {
                await DisplayAlert("Error", "Username already exists!", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to add user: {ex.Message}", "OK");
        }
    }

    private async void OnUpdateUserClicked(object sender, EventArgs e)
    {
        if (!int.TryParse(EditIdEntry.Text, out int userId))
        {
            await DisplayAlert("Error", "Please enter a valid ID!", "OK");
            return;
        }
        if (string.IsNullOrEmpty(EditUserEntry.Text) && string.IsNullOrEmpty(EditFullEntry.Text) && EditRolePicker.SelectedItem == null)
        {
            await DisplayAlert("Error", "Please provide at least one field to update!", "OK");
            return;
        }

        try
        {
            var existingUser = _allUsers.FirstOrDefault(u => u.Id == userId);
            if (existingUser != null)
            {
                string username = !string.IsNullOrWhiteSpace(EditUserEntry.Text) ? EditUserEntry.Text.Trim() : existingUser.Username;
                string fullName = !string.IsNullOrWhiteSpace(EditFullEntry.Text) ? EditFullEntry.Text.Trim() : existingUser.FullName;
                string role = EditRolePicker.SelectedItem?.ToString() ?? existingUser.Role;

                await _userService.UpdateUserAsync(userId, username, fullName, role, existingUser.IsActive);
                
                EditIdEntry.Text = EditUserEntry.Text = EditFullEntry.Text = string.Empty;
                LoadUsers();
                await DisplayAlert("Success", "Data updated!", "OK");
            }
            else
            {
                await DisplayAlert("Error", "User not found!", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to update user: {ex.Message}", "OK");
        }
    }

    private async void OnResetPasswordClicked(object sender, EventArgs e)
    {
        if (!int.TryParse(PassIdEntry.Text, out int userId) || string.IsNullOrWhiteSpace(NewPassEntry.Text))
        {
            await DisplayAlert("Error", "ID and new password are required!", "OK");
            return;
        }

        try
        {
            string specialCharacters = @"!.,_?";
            if (NewPassEntry.Text.Length < 3)
            {
                await DisplayAlert("Error", "Password must be at least 3 characters long", "OK");
                return;
            }

            if (!NewPassEntry.Text.Any(ch => specialCharacters.Contains(ch)))
            {
                await DisplayAlert("Error", "Password must contain at least one special character", "OK");
                return;
            }

            await _userService.UpdatePasswordAsync(userId, NewPassEntry.Text);
            PassIdEntry.Text = NewPassEntry.Text = string.Empty;
            await DisplayAlert("Success", "Password reset successfully!", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to reset password: {ex.Message}", "OK");
        }
    }

    private async void OnToggleStatusClicked(object sender, EventArgs e)
    {
        if (!int.TryParse(StatusIdEntry.Text, out int userId))
        {
            await DisplayAlert("Error", "Please enter a valid ID!", "OK");
            return;
        }

        try
        {
            var user = _allUsers.FirstOrDefault(u => u.Id == userId);
            if (user != null)
            {
                await _userService.UpdateUserAsync(user.Id, user.Username, user.FullName, user.Role, !user.IsActive);
                LoadUsers();
            }
            else
            {
                await DisplayAlert("Error", "User not found!", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to toggle status: {ex.Message}", "OK");
        }
    }

    private async void OnDeleteUserClicked(object sender, EventArgs e)
    {
        if (!int.TryParse(StatusIdEntry.Text, out int userId)) return;

        bool confirm = await DisplayAlert("Warning", "Delete this user permanently?", "Yes", "No");
        if (confirm)
        {
            try
            {
                await _userService.DeleteUserAsync(userId);
                LoadUsers();
                StatusIdEntry.Text = string.Empty;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to delete user: {ex.Message}", "OK");
            }
        }
    }
}