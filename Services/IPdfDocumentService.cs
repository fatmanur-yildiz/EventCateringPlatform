using Catering.Mvc.Models;

namespace Catering.Mvc.Services
{
    public interface IPdfDocumentService
    {
        byte[] GenerateReceiptPdf(Order order);

        byte[] GenerateAgreementPdf(Order order);
    }
}