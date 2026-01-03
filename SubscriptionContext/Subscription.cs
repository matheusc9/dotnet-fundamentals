using Balta.SharedContext;
using System;
using System.Collections.Generic;
using System.Text;

namespace Balta.SubscriptionContext
{
    public class Subscription : BaseEntity
    {
        public Plan Plan { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive => EndDate > DateTime.Now;
    }
}
