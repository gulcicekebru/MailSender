namespace MailSender.Models
{
    public class Notification
    {
        public bool IsVisible { get; set; }
        public int NotificationType { get; set; }
        public string NotificationText { get; set; } = string.Empty;

        public Notification(bool isVisible, int notificationType, string notificationText)
        {
            this.IsVisible = isVisible;
            this.NotificationType = notificationType;
            this.NotificationText = notificationText;
        }

    }
}