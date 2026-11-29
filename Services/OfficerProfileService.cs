
using System;
using System.Threading;
using System.Threading.Tasks;
using AgriConnectApi.Data;
using AgriConnectApi.DTOs.AgricultureOfficer;
using AgriConnectApi.IServices;
using AgriConnectApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnectApi.Services
{
    public class OfficerProfileService : IOfficerProfileService
    {
        private readonly AppDbContext _context;

        public OfficerProfileService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<OfficerProfileResult> GetMyProfileAsync(
            int userId,
            CancellationToken cancellationToken = default)
        {
            var officer = await _context.AgricultureOfficers
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    o => o.UserId == userId,
                    cancellationToken);

            if (officer == null)
            {
                return new OfficerProfileResult(
                    OfficerProfileResultStatus.NotFound);
            }

            if (!officer.IsActive)
            {
                return new OfficerProfileResult(
                    OfficerProfileResultStatus.Inactive);
            }

            return new OfficerProfileResult(
                OfficerProfileResultStatus.Success,
                ToProfileDto(officer));
        }

        public async Task<OfficerProfileResult> UpdateMyProfileAsync(
            int userId,
            UpdateOfficerProfileDto dto,
            CancellationToken cancellationToken = default)
        {
            var officer = await _context.AgricultureOfficers
                .FirstOrDefaultAsync(
                    o => o.UserId == userId,
                    cancellationToken);

            if (officer == null)
            {
                return new OfficerProfileResult(
                    OfficerProfileResultStatus.NotFound);
            }

            if (!officer.IsActive)
            {
                return new OfficerProfileResult(
                    OfficerProfileResultStatus.Inactive);
            }

            if (string.IsNullOrWhiteSpace(dto.FullName))
            {
                return new OfficerProfileResult(
                    OfficerProfileResultStatus.InvalidFullName);
            }

            officer.FullName = dto.FullName.Trim();
            officer.Specialization = NormalizeOptional(dto.Specialization);
            officer.District = NormalizeOptional(dto.District);
            officer.Office = NormalizeOptional(dto.Office);
            officer.ContactNumber = NormalizeOptional(dto.ContactNumber);

            await _context.SaveChangesAsync(cancellationToken);

            return new OfficerProfileResult(
                OfficerProfileResultStatus.Success,
                ToProfileDto(officer));
        }

        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }

        private static OfficerProfileDto ToProfileDto(
            AgricultureOfficer officer)
        {
            return new OfficerProfileDto
            {
                OfficerId = officer.OfficerId,
                UserId = officer.UserId,
                FullName = officer.FullName,
                EmployeeNumber = officer.EmployeeNumber,
                Specialization = officer.Specialization,
                District = officer.District,
                Office = officer.Office,
                ContactNumber = officer.ContactNumber,
                IsActive = officer.IsActive,
                CreatedAt = officer.CreatedAt
            };
        }
    }
}
