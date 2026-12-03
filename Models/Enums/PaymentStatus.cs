namespace Ecommerce.Models
{
    public enum PaymentStatus
    {
        Unpaid = 1,
        PartiallyPaid,
        Paid,
        Failed,
        Refunded
    }
}