using Microsoft.EntityFrameworkCore;
using PaymentAPI.Data;
using PaymentAPI.Models;
using PaymentAPI.Repositories.Interface;

namespace PaymentAPI.Repositories.Services
{
    public class PaymentService : IPaymentDetail
    {
        private readonly PaymentDetailDbContext _context;
        public PaymentService(PaymentDetailDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PaymentDetail>?> GetPaymentDetails()
        {
            var paymentDetails = await _context.PaymentDetails.ToListAsync();
            if (paymentDetails == null || !paymentDetails.Any())
            {
                return null;
            }
            return paymentDetails;
        }

        public async Task<PaymentDetail?> GetPaymentDetailById(int id)
        {
            var paymentDetail = await _context.PaymentDetails.FindAsync(id);
            if (paymentDetail == null) {
                return null;
            }
            return paymentDetail;
        }

        public async Task<PaymentDetail> AddPaymentDetail(PaymentDetail paymentDetail)
        {
            _context.PaymentDetails.Add(paymentDetail);
            await _context.SaveChangesAsync();
            return paymentDetail;
        }

        public async Task<PaymentDetail?> UpdatePaymentDetail(int id, PaymentDetail paymentDetail)
        {
            var existingPaymentDetail = await _context.PaymentDetails.FindAsync(id);
            if (existingPaymentDetail == null)
            {
                return null;
            }
            existingPaymentDetail.CardOwnerName = paymentDetail.CardOwnerName;
            existingPaymentDetail.CardNumber = paymentDetail.CardNumber;
            existingPaymentDetail.ExpirationDate = paymentDetail.ExpirationDate;
            existingPaymentDetail.SecurityCode = paymentDetail.SecurityCode;
            await _context.SaveChangesAsync();
            return existingPaymentDetail;
        }

        public async Task<bool> DeletePaymentDetail(int id)
        {
            var paymentDetail = await _context.PaymentDetails.FindAsync(id);
            if (paymentDetail == null)
            {
                return false;
            }
            _context.PaymentDetails.Remove(paymentDetail);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
