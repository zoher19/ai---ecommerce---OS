using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayerPerfume.Entities
{
    public enum enPaymentStatus
    {
        Failed,
        Success
    }

    public class Payment
    {
        public int PaymentId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public enPaymentStatus Status { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;
    }
}
