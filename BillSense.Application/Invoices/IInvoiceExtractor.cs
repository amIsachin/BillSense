namespace BillSense.Application.Invoices;

// Fields are nullable because an invoice may not show everything.
public record ExtractedInvoice(
    string? InvoiceNumber, 
    string? InvoiceDate,
    string? SellerName, 
    string? SellerGstin,
    string? BuyerName, 
    decimal? TaxableAmount, 
    decimal? TaxAmount,
    decimal? TotalAmount
);

public interface IInvoiceExtractor
{
    Task<ExtractedInvoice?> ExtractAsync(byte[] image, string mimeType, CancellationToken cancellationToken = default);
}
