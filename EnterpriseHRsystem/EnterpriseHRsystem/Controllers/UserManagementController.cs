using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using EnterpriseHRsystem.Models;

namespace EnterpriseHRsystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserManagementController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly AppDbContext _context;

        // 👇 Yeh hamesha protected rahega — kabhi bhi role change nahi ho sakta
        private const string ProtectedAdminEmail = "admin@enterprisehr.com";

        public UserManagementController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, AppDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var users = _userManager.Users.OrderBy(u => u.FullName).ToList();
            var userList = new List<UserRoleViewModel>();

            var linkedUserIds = _context.Employees
                .Where(e => e.UserId != null)
                .Select(e => e.UserId)
                .ToHashSet();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userList.Add(new UserRoleViewModel
                {
                    UserId = user.Id,
                    FullName = user.FullName ?? "(No Name)",
                    Email = user.Email,
                    CurrentRole = roles.FirstOrDefault() ?? "None",
                    HasEmployeeProfile = linkedUserIds.Contains(user.Id),
                    IsProtected = user.Email == ProtectedAdminEmail
                });
            }

            ViewBag.Roles = _roleManager.Roles.Select(r => r.Name).ToList();
            return View(userList);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeRole(string userId, string newRole)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            // 🔒 Hard block: System Admin ka role kabhi change nahi ho sakta
            if (user.Email == ProtectedAdminEmail)
            {
                TempData["Error"] = "This is the default System Admin account and its role cannot be changed.";
                return RedirectToAction(nameof(Index));
            }

            var currentRoles = await _userManager.GetRolesAsync(user);

            // Safety net: har waqt kam se kam 1 Admin bacha rahe (extra admins ke liye bhi)
            if (currentRoles.Contains("Admin") && newRole != "Admin")
            {
                var admins = await _userManager.GetUsersInRoleAsync("Admin");
                if (admins.Count <= 1)
                {
                    TempData["Error"] = "Cannot change role — at least one Admin must remain in the system.";
                    return RedirectToAction(nameof(Index));
                }
            }

            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            await _userManager.AddToRoleAsync(user, newRole);

            TempData["Success"] = $"Role updated for {user.Email} to {newRole}.";
            return RedirectToAction(nameof(Index));
        }
    }
}