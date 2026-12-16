using AgriConnectApi.DTOs.QuotationVerification;

namespace AgriConnectApi.IServices;

public interface IQuotationVerificationService
{
    string? ValidateDecision(VerifyQuotationDto dto);

    Task<IReadOnlyList<PendingQuotationDto>> GetPendingAsync();

    Task<QuotationVerificationResponseDto> VerifyAsync(
        int quotationId,
        int userId,
        VerifyQuotationDto dto
    );
}