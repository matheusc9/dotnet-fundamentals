
using Balta.SharedContext;

namespace Balta.SubscriptionContext
{
    public class Plan : BaseEntity
    {
        public string Title { get; set; }
        public decimal Price { get; set; }
    }
}
