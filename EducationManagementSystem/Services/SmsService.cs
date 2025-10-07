using EducationManagementSystem.Models;
using Twilio;
using Twilio.Rest.Api.V2010.Account;

namespace EducationManagementSystem.Services
{
    public interface ISmsService
    {
        Task<bool> SendSmsAsync(string phoneNumber, string message);
        Task<bool> SendAttendanceNotificationAsync(Student student, AttendanceStatus status, DateTime date);
        Task<bool> SendGradeNotificationAsync(Student student, Grade grade);
        Task<bool> SendBulkNotificationAsync(List<string> phoneNumbers, string message);
    }

    public class SmsService : ISmsService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<SmsService> _logger;

        public SmsService(IConfiguration configuration, ILogger<SmsService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> SendSmsAsync(string phoneNumber, string message)
        {
            try
            {
                var accountSid = _configuration["Twilio:AccountSid"];
                var authToken = _configuration["Twilio:AuthToken"];
                var fromPhoneNumber = _configuration["Twilio:PhoneNumber"];

                if (string.IsNullOrEmpty(accountSid) || string.IsNullOrEmpty(authToken) || string.IsNullOrEmpty(fromPhoneNumber))
                {
                    _logger.LogWarning("Twilio configuration is missing. SMS will not be sent.");
                    return false;
                }

                TwilioClient.Init(accountSid, authToken);

                var messageResource = await MessageResource.CreateAsync(
                    body: message,
                    from: new Twilio.Types.PhoneNumber(fromPhoneNumber),
                    to: new Twilio.Types.PhoneNumber(phoneNumber)
                );

                _logger.LogInformation($"SMS sent successfully to {phoneNumber}. Message SID: {messageResource.Sid}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to send SMS to {phoneNumber}");
                return false;
            }
        }

        public async Task<bool> SendAttendanceNotificationAsync(Student student, AttendanceStatus status, DateTime date)
        {
            var message = status switch
            {
                AttendanceStatus.Absent => $"Dear Parent, {student.FullName} was absent on {date:dd/MM/yyyy}. Please contact the school if this is unexpected.",
                AttendanceStatus.Late => $"Dear Parent, {student.FullName} was late to school on {date:dd/MM/yyyy}.",
                AttendanceStatus.Excused => $"Dear Parent, {student.FullName} was excused from school on {date:dd/MM/yyyy}.",
                _ => $"Dear Parent, {student.FullName} attended school on {date:dd/MM/yyyy}."
            };

            if (student.Parent != null && !string.IsNullOrEmpty(student.Parent.PhoneNumber))
            {
                return await SendSmsAsync(student.Parent.PhoneNumber, message);
            }

            return false;
        }

        public async Task<bool> SendGradeNotificationAsync(Student student, Grade grade)
        {
            var message = $"Dear Parent, {student.FullName} received {grade.Marks} marks ({grade.LetterGrade}) in {grade.Subject?.Name} on {grade.ExamDate:dd/MM/yyyy}.";

            if (student.Parent != null && !string.IsNullOrEmpty(student.Parent.PhoneNumber))
            {
                return await SendSmsAsync(student.Parent.PhoneNumber, message);
            }

            return false;
        }

        public async Task<bool> SendBulkNotificationAsync(List<string> phoneNumbers, string message)
        {
            var tasks = phoneNumbers.Select(phoneNumber => SendSmsAsync(phoneNumber, message));
            var results = await Task.WhenAll(tasks);
            return results.All(r => r);
        }
    }
}
