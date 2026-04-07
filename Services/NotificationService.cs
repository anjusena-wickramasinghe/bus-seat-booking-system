using BusSeatBooking.Models;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using Twilio;
using Twilio.Rest.Api.V2010.Account;

namespace BusSeatBooking.Services
{
    public interface INotificationService
    {
        Task SendBookingConfirmationAsync(Booking booking);
        Task SendCancellationNoticeAsync(Booking booking);
    }

    public class NotificationService : INotificationService
    {
        private readonly EmailSettings _email;
        private readonly SmsSettings _sms;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(
            IOptions<EmailSettings> email,
            IOptions<SmsSettings> sms,
            ILogger<NotificationService> logger)
        {
            _email = email.Value;
            _sms = sms.Value;
            _logger = logger;
        }

        public async Task SendBookingConfirmationAsync(Booking booking)
        {
            var subject = $"Booking Confirmed – #{booking.Id}";
            var body = $"""
                Dear {booking.PassengerName},

                Your seat has been successfully booked!

                Booking ID : #{booking.Id}
                Route      : {booking.Route}
                Travel Date: {booking.TravelDate:yyyy-MM-dd}
                Seat       : {booking.SeatNumber}

                Please arrive 15 minutes before departure and carry a valid ID.

                Thank you for choosing Bus Seat Booking!
                """;

            await SendEmailAsync(booking.PassengerName, booking.Email, subject, body);
            await SendSmsAsync(booking.PhoneNumber,
                $"Booking Confirmed! ID:#{booking.Id} | {booking.Route} | {booking.TravelDate:yyyy-MM-dd} | Seat:{booking.SeatNumber}");
        }

        public async Task SendCancellationNoticeAsync(Booking booking)
        {
            var subject = $"Booking Cancelled – #{booking.Id}";
            var body = $"""
                Dear {booking.PassengerName},

                Your booking #{booking.Id} for {booking.Route} on {booking.TravelDate:yyyy-MM-dd} (Seat: {booking.SeatNumber}) has been cancelled.

                If this was a mistake, please book again on our website.

                Bus Seat Booking Team
                """;

            await SendEmailAsync(booking.PassengerName, booking.Email, subject, body);
            await SendSmsAsync(booking.PhoneNumber,
                $"Booking #{booking.Id} cancelled. Route:{booking.Route} Date:{booking.TravelDate:yyyy-MM-dd}. Visit our site to rebook.");
        }

        private async Task SendEmailAsync(string toName, string? toEmail, string subject, string body)
        {
            if (string.IsNullOrWhiteSpace(_email.SmtpHost) || string.IsNullOrWhiteSpace(toEmail))
            {
                _logger.LogWarning("Email not configured or recipient email missing. Skipping email.");
                return;
            }

            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(_email.SenderName, _email.SenderEmail));
                message.To.Add(new MailboxAddress(toName, toEmail));
                message.Subject = subject;
                message.Body = new TextPart("plain") { Text = body };

                using var client = new SmtpClient();
                await client.ConnectAsync(_email.SmtpHost, _email.SmtpPort, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(_email.SenderEmail, _email.Password);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);

                _logger.LogInformation("Email sent to {Email}", toEmail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {Email}", toEmail);
            }
        }

        private async Task SendSmsAsync(string toPhone, string message)
        {
            if (string.IsNullOrWhiteSpace(_sms.AccountSid) || string.IsNullOrWhiteSpace(toPhone))
            {
                _logger.LogWarning("SMS not configured or phone missing. Skipping SMS.");
                return;
            }

            try
            {
                TwilioClient.Init(_sms.AccountSid, _sms.AuthToken);
                await MessageResource.CreateAsync(
                    body: message,
                    from: new Twilio.Types.PhoneNumber(_sms.FromNumber),
                    to: new Twilio.Types.PhoneNumber(toPhone));

                _logger.LogInformation("SMS sent to {Phone}", toPhone);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send SMS to {Phone}", toPhone);
            }
        }


    }
}
