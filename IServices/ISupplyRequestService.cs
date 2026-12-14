using AgriConnectApi.DTOs.SupplyRequest;

namespace AgriConnectApi.IServices;

public interface ISupplyRequestService
{
    // Creates a new supply request for a farmer.
    Task<SupplyRequestResponseDto> CreateAsync(
        int farmerId,
        CreateSupplyRequestDto dto,
        CancellationToken ct);

    // Retrieves all supply requests submitted by a specific farmer.
    Task<IReadOnlyList<SupplyRequestResponseDto>> GetMineAsync(
        int farmerId,
        CancellationToken ct);

    // Retrieves a specific supply request belonging to a farmer.
    Task<SupplyRequestResponseDto?> GetAsync(
        int farmerId,
        int id,
        CancellationToken ct);

    // Updates an existing supply request belonging to a farmer.
    Task<SupplyRequestResponseDto?> UpdateAsync(
        int farmerId,
        int id,
        UpdateSupplyRequestDto dto,
        CancellationToken ct);

    // Cancels a supply request belonging to a farmer.
    Task<bool> CancelAsync(
        int farmerId,
        int id,
        CancellationToken ct);
        
}