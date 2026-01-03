using Balta.NotificationContext;
using System;
using System.Collections.Generic;
using System.Text;

namespace Balta.SharedContext
{
    public abstract class BaseEntity : Notifiable
    {
        public BaseEntity()
        {
            Id = Guid.NewGuid();
        }

        public Guid Id { get; set; }
    }
}
