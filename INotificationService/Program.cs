namespace INotificationService
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<INotificationService> services = new List<INotificationService>
            {
                new EmailNotificationService(),
                new SmsNotificationService(),
                new PushNotificationService()
            };

            foreach (var svc in services)
            {
                svc.SendNotification("mo@mail.com", "Hello from mohamed!");
            }

           
            INotificationService email = new EmailNotificationService();
            email.SendNotification("yoo@mail.com", "Welcome!");
        }
    }
    
}
