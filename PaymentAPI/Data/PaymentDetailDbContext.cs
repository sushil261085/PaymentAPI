using Microsoft.EntityFrameworkCore;
using PaymentAPI.Models;

namespace PaymentAPI.Data
{
    public class PaymentDetailDbContext : DbContext
    {
        public PaymentDetailDbContext(DbContextOptions<PaymentDetailDbContext> options) : base(options)
        {
            
        }

        public DbSet<PaymentDetail> PaymentDetails { get; set; }
    }
}
