using AgriConnectApi.DTOs;

namespace AgriConnectApi.IServices;

public interface IQuotationService
{
    // view Supply Requests
    // Search against supplier's region.
    // Assumes: supplier cannot quote or browse any order out of their scope.
    Task<List<SupplyRequestResponseDto>> ViewAvailableRequestsAsync(int supplierId);
    Task<SupplyRequestResponseDto?> GetRequestsDetailsByIdAsync(int requestId, int supplierId);
    Task<List<SupplyRequestResponseDto>> SearchRequestsAsync(string searchPhrase, int supplierId);

    // Quotation Management CRUD
    Task<QuotationResponseDto> CreateQuotationAsync(int requestID, int productId, MakeAQuoteToARequestDto quotationDto, int supplierId);
    Task<List<QuotationResponseDto>> ViewMyQuotationsAsync(int supplierId);
    Task<List<QuotationResponseDto>> ViewMyQuotationsByStatusAsync(int supplierId, string status);
    Task<QuotationResponseDto?> ViewQuotationDetailsByIdAsync(int quotationId, int supplierId);


    //only before reviewing only if verification pending
    Task<bool> DeleteQuotationAsync(int quotationId, int supplierId);
    Task<QuotationResponseDto?> UpdateQuotationAsync(int quotationId, MakeAQuoteToARequestDto quotationRequest, int supplierId);
    
}