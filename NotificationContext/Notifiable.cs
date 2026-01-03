using System;
using System.Collections.Generic;
using System.Text;

namespace Balta.NotificationContext
{
    public abstract class Notifiable
    {
        public List<Notification> Notifications { get; set; }

        protected Notifiable()
        {
            Notifications = new List<Notification>();
        }

        public void AddNotification(Notification nt)
        {
            if (Notifications == null)
                return;

            Notifications.Add(nt);
        }

        public void AddNotifications(IEnumerable<Notification> notifications)
        {
            Notifications.AddRange(notifications);
        }

        public bool IsValid => !Notifications.Any();
    }
}
