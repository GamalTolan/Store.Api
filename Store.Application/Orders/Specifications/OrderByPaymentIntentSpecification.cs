using Store.Application.Specifications;
using Store.Domain.Entities;

namespace Store.Application.Orders.Specifications
{
    public class OrderByPaymentIntentSpecification : Specification<Order>
    {
        public OrderByPaymentIntentSpecification(string paymentIntentId)
        {
            var query = Query.Where(o => o.PaymentIntentId == paymentIntentId).AsTracking();

        }
    }
}
