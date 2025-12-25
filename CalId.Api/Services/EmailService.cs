namespace CalId.Api.Services
{
    public class EmailService
    {
        public void send(string email, string message)
        {
            Console.WriteLine($"Email sent to {email}: {message}");
        }
    }
}
