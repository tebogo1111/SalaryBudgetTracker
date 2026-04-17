using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using SalaryBudgetTracker.Application.Interfaces;
using SalaryBudgetTracker.Domain.Entities;

namespace SalaryBudgetTracker.Application.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public AuthService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<AuthResponse> RegisterAsync(string email, string password, string firstName, string lastName)
    {
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FirstName = firstName,
            LastName = lastName
        };
        var result = await _userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            return new AuthResponse
            {
                Success = false,
                Message = string.Join("; ", result.Errors.Select(e => e.Description))
            };
        }
        return new AuthResponse
        {
            Success = true,
            UserId = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName
        };
    }

    public async Task<AuthResponse> LoginAsync(string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return new AuthResponse { Success = false, Message = "Invalid credentials." };
        }
        var valid = await _userManager.CheckPasswordAsync(user, password);
        if (!valid)
        {
            return new AuthResponse { Success = false, Message = "Invalid credentials." };
        }
        return new AuthResponse
        {
            Success = true,
            UserId = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName
        };
    }
}
