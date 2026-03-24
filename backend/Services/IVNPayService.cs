using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace FashionApp.Services
{
    public interface IVNPayService
    {
        string CreatePaymentUrl(HttpContext context, VNPayRequestModel model);
        VNPayResponseModel PaymentExecute(IQueryCollection collections);
        bool ValidateSignature(IQueryCollection query);
    }

    public class VNPayRequestModel
    {
        public int OrderId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double Amount { get; set; }
        public System.DateTime CreatedDate { get; set; }
    }

    public class VNPayResponseModel
    {
        public bool Success { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string OrderDescription { get; set; } = string.Empty;
        public string OrderId { get; set; } = string.Empty;
        public string? PaymentId { get; set; }
        public string TransactionId { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public string VNPayResponseCode { get; set; } = string.Empty;
    }
}
