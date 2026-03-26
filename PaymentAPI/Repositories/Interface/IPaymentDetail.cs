using PaymentAPI.Models;

namespace PaymentAPI.Repositories.Interface
{
    public interface IPaymentDetail
    {
        Task<IEnumerable<PaymentDetail>?> GetPaymentDetails();
        Task<PaymentDetail?> GetPaymentDetailById(int id);
        Task<PaymentDetail> AddPaymentDetail(PaymentDetail paymentDetail);
        Task<PaymentDetail?> UpdatePaymentDetail(int id, PaymentDetail paymentDetail);
        Task<bool> DeletePaymentDetail(int id);
    }
}
