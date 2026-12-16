using AgriConnectApi.Data;
using AgriConnectApi.DTOs.Admin;
using AgriConnectApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectApi.Controllers
{
    [ApiController]
    [Route("api/admin/users")]
    [Authorize(Roles = "Admin")]
    public class AdminUsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AdminUsersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers(
            [FromQuery] AdminUserFilterDto filters,
            CancellationToken cancellationToken)
        {
            var query = _context.Users.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(filters.Search))
            {
                var search = filters.Search.Trim().ToLower();

                query = query.Where(u =>
                    u.FirstName.ToLower().Contains(search) ||
                    u.LastName.ToLower().Contains(search) ||
                    u.Email.ToLower().Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(filters.Role))
            {
                var role = filters.Role.Trim();
                query = query.Where(u => u.Role == role);
            }

            var users = await query
                .OrderByDescending(u => u.CreatedAt)
                .Select(u => new
                {
                    u.UserId,
                    u.FirstName,
                    u.LastName,
                    u.Email,
                    u.PhoneNumber,
                    u.Role,
                    u.CreatedAt
                })
                .ToListAsync(cancellationToken);

            return Ok(new
            {
                total = users.Count,
                users
            });
        }

        [HttpPost("register-officer")]
        public async Task<IActionResult> RegisterOfficer(
            [FromBody] RegisterOfficerRequestDto request,
            CancellationToken cancellationToken)
        {
            var email = request.Email.Trim().ToLowerInvariant();
            var employeeNumber = request.EmployeeNumber.Trim();

            if (await _context.Users.AnyAsync(
                u => u.Email.ToLower() == email, cancellationToken))
            {
                return Conflict(new { message = "This email is already registered." });
            }

            if (await _context.AgricultureOfficers.AnyAsync(
                o => o.EmployeeNumber == employeeNumber, cancellationToken))
            {
                return Conflict(new { message = "This employee number is already registered." });
            }

            var nameParts = request.FullName.Trim()
                .Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);

            var firstName = nameParts[0];
            var lastName = nameParts.Length > 1 ? nameParts[1] : nameParts[0];

            if (firstName.Length > 50 || lastName.Length > 50)
            {
                return BadRequest(new
                {
                    message = "First and last names must each be 50 characters or fewer."
                });
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var user = new User
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Email = email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                    Role = "Agricultural_Officer",
                    PhoneNumber = request.ContactNumber.Trim(),
                    CreatedAt = DateTime.UtcNow
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync(cancellationToken);

                var officer = new AgricultureOfficer
                {
                    UserId = user.UserId,
                    FullName = request.FullName.Trim(),
                    EmployeeNumber = employeeNumber,
                    Specialization = request.Specialization?.Trim(),
                    District = request.District?.Trim(),
                    Office = request.Office?.Trim(),
                    ContactNumber = request.ContactNumber.Trim(),
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                _context.AgricultureOfficers.Add(officer);
                await _context.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                return Ok(new
                {
                    message = "Agriculture Officer account created successfully.",
                    officerId = officer.OfficerId,
                    userId = user.UserId,
                    fullName = officer.FullName,
                    email = user.Email,
                    role = user.Role
                });
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}
