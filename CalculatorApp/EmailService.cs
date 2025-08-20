namespace CalculatorApp
{
    public class EmailService
    {
        private readonly IEmailSender _emailSender;

        public EmailService(IEmailSender emailSender)
        {
            _emailSender = emailSender;
        }

        /*public void NotifyUser(string userEmail)
        {
            string subject = "Welcome!";
            string body = "Thank you for signing up.";
            _emailSender.SendEmail(userEmail, subject, body);
        }
        */
        public void NotifyUser(string email, string subject, string body)
        {
            if (string.IsNullOrWhiteSpace(body))
                throw new ArgumentException("Email body cannot be null or empty");

            _emailSender.SendEmail(email, subject.Trim(), body.Trim());
        }

    }
}
