using AgriConnectApi.DTOs.Order;

namespace AgriConnectApi.IServices;

public interface IOrderService
{
    // Confirms a new order for a farmer using the supplied quotation details.
    Task<OrderResponseDto> ConfirmAsync(
        int farmerId,
        ConfirmOrderDto dto,
        CancellationToken ct);

    // Retrieves all orders placed by a specific farmer.
    Task<IReadOnlyList<OrderResponseDto>> GetMineAsync(
        int farmerId,
        CancellationToken ct);

    // Retrieves a specific order belonging to a farmer. null if...
    Task<OrderResponseDto?> GetAsync(
        int farmerId,
        int id,
        CancellationToken ct);

    // Cancels an existing order belonging to a farmer.
    // Returns true if the cancellation is successful.
    Task<bool> CancelAsync(
        int farmerId,
        int id,
        CancellationToken ct);
}