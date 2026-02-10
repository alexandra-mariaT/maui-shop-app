using Shop.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Shop.Data.Helpers;

namespace Shop.Data.Service;

public class UserService
{
    private readonly ShopDbContext _context;

    public UserService(ShopDbContext context)
    {
        _context = context;
    }

    public async Task CreateFirstAdminAsync()
    {
        var adminUsername = Environment.GetEnvironmentVariable("ADMIN_USERNAME") ?? "ale";
        var adminPassword = Environment.GetEnvironmentVariable("ADMIN_PASSWORD") ?? "admin123";
        var adminFullName = Environment.GetEnvironmentVariable("ADMIN_FULLNAME") ?? "Alexandra";

        var existingAdmin = await _context.Users.AnyAsync(u => u.Username == adminUsername);
        if (!existingAdmin)
        {
            PasswordHash.CreatePasswordHash(adminPassword, out string hash, out string salt);
            var admin = new User
            {
                Username = adminUsername,
                FullName = adminFullName,
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = "Admin",
                IsActive = true
            };
            _context.Users.Add(admin);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> RegisterUserAsync(string username, string password, string role, string fullName)
    {
        var exists = await _context.Users.AnyAsync(u => u.Username == username);
        if (exists) return false;

        PasswordHash.CreatePasswordHash(password, out string hash, out string salt);

        var newUser = new User
        {
            Username = username,
            FullName = fullName,
            PasswordHash = hash,
            PasswordSalt = salt,
            Role = role,
            IsActive = true 
        };

        _context.Users.Add(newUser);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        return await _context.Users.ToListAsync();
    }

    public async Task DeleteUserAsync(int userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return;
        
        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
    }

    public async Task UpdatePasswordAsync(int userId, string newPassword)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return;

        PasswordHash.CreatePasswordHash(newPassword, out string hash, out string salt);
        user.PasswordHash = hash;
        user.PasswordSalt = salt;
        await _context.SaveChangesAsync();
    }

    public async Task UpdateUserAsync(int userId, string newUsername, string newFullName, string newRole, bool isActive)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return;

        user.Username = newUsername;
        user.FullName = newFullName;
        user.Role = newRole;
        user.IsActive = isActive;
        
        await _context.SaveChangesAsync();
    }

    public async Task<bool> CheckLoginAsync(string username, string password)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);  
        if (user == null) return false;
    
        if (!user.IsActive) return false;
        return PasswordHash.VerifyPasswordHash(password, user.PasswordHash, user.PasswordSalt);
    }
}