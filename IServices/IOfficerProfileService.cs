
using System.Threading;
using System.Threading.Tasks;
using AgriConnectApi.DTOs.AgricultureOfficer;

namespace AgriConnectApi.IServices
{
    public enum OfficerProfileResultStatus
    {
        Success,
        NotFound,
        Inactive,
        InvalidFullName
    }

    public sealed record OfficerProfileResult(
        OfficerProfileResultStatus Status,
        OfficerProfileDto? Profile = null
    );

    public interface IOfficerProfileService
    {
        Task<OfficerProfileResult> GetMyProfileAsync(
            int userId,
            CancellationToken cancellationToken = default);

        Task<OfficerProfileResult> UpdateMyProfileAsync(
            int userId,
            UpdateOfficerProfileDto dto,
            CancellationToken cancellationToken = default);
    }
}
