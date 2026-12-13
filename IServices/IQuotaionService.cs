using AgriConnectApi.DTOs;

namespace AgriConnectApi.IServices;

public interface IQuotationService
{
    // view Supply Requests
    Task<List<SupplyRequestResponseDto>> ViewAvailableRequestsAsync(int supplierId);
    Task<SupplyRequestResponseDto?> GetRequestsDetailsByIdAsync(int requestId);
    Task<List<SupplyRequestResponseDto>> SearchRequestsAsync(string searchPhrase, int supplierId);

    // Quotation Management CRUD
    Task<QuotationResponseDto> CreateQuotationAsync(int requestID, int productId, MakeAQuoteToARequestDto quotationDto, int supplierId);
    Task<List<QuotationResponseDto>> ViewMyQuotationsAsync(int supplierId);
    Task<List<QuotationResponseDto>> ViewMyQuotationsByStatusAsync(int supplierId, string status);
    Task<QuotationResponseDto> ViewQuotationDetailsByIdAsync(int quotationId, int supplierId);


    //only before reviewing
    Task<bool> DeleteQuotationAsync(int quotationId, int supplierId);
    Task<QuotationResponseDto> UpdateQuotationAsync(int quotationId, MakeAQuoteToARequestDto quotationRequest, int supplierId);
    
}