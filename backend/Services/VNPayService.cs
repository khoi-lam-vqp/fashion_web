using System;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using FashionApp.Utils;

namespace FashionApp.Services
{
    public class VNPayService : IVNPayService
    {
        private readonly IConfiguration _config;

        public VNPayService(IConfiguration config)
        {
            _config = config;
        }

        public string CreatePaymentUrl(HttpContext context, VNPayRequestModel model)
        {
            var vnpay = new VnPayLibrary();
            var tick = DateTime.Now.Ticks.ToString();

            vnpay.AddRequestData("vnp_Version", _config["VNPay:Version"] ?? "2.1.0");
            vnpay.AddRequestData("vnp_Command", _config["VNPay:Command"] ?? "pay");
            vnpay.AddRequestData("vnp_TmnCode", _config["VNPay:TmnCode"] ?? "");
            vnpay.AddRequestData("vnp_Amount", (model.Amount * 100).ToString()); // Số tiền nhân 100 theo yêu cầu VNPay

            vnpay.AddRequestData("vnp_CreateDate", model.CreatedDate.ToString("yyyyMMddHHmmss"));
            vnpay.AddRequestData("vnp_CurrCode", _config["VNPay:CurrCode"] ?? "VND");
            vnpay.AddRequestData("vnp_IpAddr", Utils.Utils.GetIpAddress(context));
            vnpay.AddRequestData("vnp_Locale", _config["VNPay:Locale"] ?? "vn");

            vnpay.AddRequestData("vnp_OrderInfo", "Thanh toan don hang:" + model.OrderId);
            vnpay.AddRequestData("vnp_OrderType", "other"); //default value: other
            vnpay.AddRequestData("vnp_ReturnUrl", _config["VNPay:ReturnUrl"] ?? "");
            vnpay.AddRequestData("vnp_TxnRef", tick); // Mã tham chiếu của giao dịch tại hệ thống của đơn vị thanh toán (Mã đơn hàng)

            var paymentUrl = vnpay.CreateRequestUrl(_config["VNPay:BaseUrl"] ?? "", _config["VNPay:HashSecret"] ?? "");

            return paymentUrl;
        }

        public bool ValidateSignature(IQueryCollection query)
        {
            var vnpay = new VnPayLibrary();
            foreach (var (key, value) in query)
            {
                if (!string.IsNullOrEmpty(key) && key.StartsWith("vnp_"))
                {
                    vnpay.AddResponseData(key, value.ToString());
                }
            }

            var vnp_SecureHash = query.FirstOrDefault(x => x.Key == "vnp_SecureHash").Value.ToString();
            return vnpay.ValidateSignature(vnp_SecureHash, _config["VNPay:HashSecret"] ?? "");
        }

        public VNPayResponseModel PaymentExecute(IQueryCollection collections)
        {
            var vnpay = new VnPayLibrary();
            foreach (var (key, value) in collections)
            {
                if (!string.IsNullOrEmpty(key) && key.StartsWith("vnp_"))
                {
                    vnpay.AddResponseData(key, value.ToString());
                }
            }

            var vnp_orderId = vnpay.GetResponseData("vnp_TxnRef");
            var vnpayTranId = vnpay.GetResponseData("vnp_TransactionNo");
            var vnp_ResponseCode = vnpay.GetResponseData("vnp_ResponseCode");
            var vnp_TransactionStatus = vnpay.GetResponseData("vnp_TransactionStatus");
            var vnp_SecureHash = collections.FirstOrDefault(x => x.Key == "vnp_SecureHash").Value.ToString();
            var vnp_OrderInfo = vnpay.GetResponseData("vnp_OrderInfo");

            bool checkSignature = vnpay.ValidateSignature(vnp_SecureHash, _config["VNPay:HashSecret"] ?? "");
            if (!checkSignature)
            {
                return new VNPayResponseModel
                {
                    Success = false
                };
            }

            return new VNPayResponseModel
            {
                Success = true,
                PaymentMethod = "VnPay",
                OrderDescription = vnp_OrderInfo,
                OrderId = vnp_orderId,
                TransactionId = vnpayTranId,
                Token = vnp_SecureHash,
                VNPayResponseCode = vnp_ResponseCode
            };
        }
    }
}
