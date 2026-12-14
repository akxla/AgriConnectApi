using AgriConnectApi.DTOs.Farmer;

namespace AgriConnectApi.IServices;

public interface IFarmerService
{
    // Retrieves a farmer's profile using their ID.
    // Returns null if the farmer does not exist.
    Task<FarmerResponseDto?> GetAsync(int id, CancellationToken ct);

    // Updates an existing farmer's profile.
    Task<FarmerResponseDto?> UpdateAsync(int id, UpdateFarmerDto dto, CancellationToken ct);
}
