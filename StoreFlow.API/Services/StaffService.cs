using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using StoreFlow.API.Data;
using StoreFlow.API.Exceptions;
using StoreFlow.Library.Shared.DTOs;

namespace StoreFlow.API.Services;

public class StaffService : IStaffService
{
    private readonly UserManager<IdentityUser> _users;
    private readonly AppDbContext _context;
    public StaffService(UserManager<IdentityUser> users, AppDbContext context) { _users = users; _context = context; }

    public async Task<List<StaffDto>> GetAllAsync()
    {
        var result = new List<StaffDto>();
        foreach (var role in new[] { "Cashier", "Manager", "Admin" })
        {
            foreach (var user in await _users.GetUsersInRoleAsync(role))
            {
                var claims = await _users.GetClaimsAsync(user);
                result.Add(new StaffDto { UserId = user.Id, Email = user.Email ?? "", Role = role,
                    DisplayName = claims.FirstOrDefault(c => c.Type == "display_name")?.Value ?? user.Email ?? "Staff" });
            }
        }
        return result;
    }

    public async Task<StaffDto> CreateAsync(CreateStaffDto dto)
    {
        if (dto.Role != "Cashier" && dto.Role != "Manager") throw new BusinessRuleException("Choose Cashier or Manager.");
        if (string.IsNullOrWhiteSpace(dto.DisplayName)) throw new BusinessRuleException("Enter the staff member's name.");
        await using var transaction = await _context.Database.BeginTransactionAsync();
        var user = new IdentityUser { UserName = dto.Email.Trim(), Email = dto.Email.Trim(), EmailConfirmed = true };
        var created = await _users.CreateAsync(user, dto.Password);
        if (!created.Succeeded) throw new BusinessRuleException(string.Join(" ", created.Errors.Select(e => e.Description)));
        var role = await _users.AddToRoleAsync(user, dto.Role);
        var claim = await _users.AddClaimAsync(user, new Claim("display_name", dto.DisplayName.Trim()));
        if (!role.Succeeded || !claim.Succeeded) throw new BusinessRuleException("Could not save staff permissions.");
        await transaction.CommitAsync();
        return new StaffDto { UserId = user.Id, Email = user.Email!, DisplayName = dto.DisplayName.Trim(), Role = dto.Role };
    }
}
