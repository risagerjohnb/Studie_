using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Mail;
using Microsoft.EntityFrameworkCore;
using Studie_.Data;
using Studie_.Models;

namespace Studie_.Services;

public sealed record NotificationSendResult(bool Sent, string? Message = null);

public sealed class AssignmentNotificationService(
    ApplicationDbContext dbContext,
    IConfiguration configuration,
    ILogger<AssignmentNotificationService> logger)
{
    public async Task<NotificationSendResult> SendSubmissionEmailAsync(
        int assignmentId,
        string studentId,
        string? submissionDescription,
        CancellationToken cancellationToken = default)
    {
        var assignment = await dbContext.Assignments
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == assignmentId, cancellationToken);
        var student = await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.Id == studentId, cancellationToken);
        var submission = await dbContext.AssignmentSubmissions
            .AsNoTracking()
            .Include(item => item.Files)
            .FirstOrDefaultAsync(item => item.AssignmentId == assignmentId && item.UserId == studentId, cancellationToken);

        if (assignment is null || student is null || student.Role != "Student" || student.InstitutionId != assignment.InstitutionId)
        {
            return new NotificationSendResult(false, "Assignment or student account could not be found.");
        }

        if (!student.EmailNotificationsEnabled)
        {
            return new NotificationSendResult(false, "Enable email notifications in your profile first.");
        }

        var alreadySent = await dbContext.AssignmentNotifications.AnyAsync(notification =>
            notification.AssignmentId == assignmentId && notification.UserId == studentId,
            cancellationToken);
        if (alreadySent)
        {
            return new NotificationSendResult(false, "The assignment email was already sent for this account.");
        }

        var recipients = new[] { student.Email, student.AlternateEmail }
            .Where(email => !string.IsNullOrWhiteSpace(email) && new EmailAddressAttribute().IsValid(email))
            .Select(email => email!.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
        if (recipients.Length == 0)
        {
            return new NotificationSendResult(false, "Add a valid email address to your account first.");
        }

        try
        {
            using var message = new MailMessage
            {
                From = new MailAddress(
                    configuration["Email:Smtp:FromAddress"] ?? throw new InvalidOperationException("Set Email:Smtp:FromAddress in user secrets."),
                    configuration["Email:Smtp:FromName"] ?? "Studie #"),
                Subject = $"Assignment submitted: {assignment.Title}",
                Body = $"Your submission for {assignment.Title}\nCourse: {assignment.Course}\nDue: {assignment.DueDate:d}" +
                    (string.IsNullOrWhiteSpace(submissionDescription)
                        ? "\n\nNo submission note provided."
                        : $"\n\nSubmission note:\n{submissionDescription.Trim()}")
            };

            if (submission is not null)
            {
                foreach (var file in submission.Files)
                {
                    var attachment = new Attachment(
                        new MemoryStream(file.Content),
                        Path.GetFileName(file.FileName));
                    message.Attachments.Add(attachment);
                }
            }

            foreach (var address in recipients)
            {
                message.To.Add(address);
            }

            using var client = new SmtpClient(
                configuration["Email:Smtp:Host"] ?? throw new InvalidOperationException("Set Email:Smtp:Host in user secrets."),
                int.TryParse(configuration["Email:Smtp:Port"], out var port) ? port : 587)
            {
                EnableSsl = !bool.TryParse(configuration["Email:Smtp:EnableSsl"], out var enableSsl) || enableSsl
            };

            var username = configuration["Email:Smtp:UserName"];
            if (!string.IsNullOrWhiteSpace(username))
            {
                client.Credentials = new NetworkCredential(username, configuration["Email:Smtp:Password"]);
            }

            await client.SendMailAsync(message, cancellationToken);

            dbContext.AssignmentNotifications.Add(new AssignmentNotification
            {
                AssignmentId = assignment.Id,
                UserId = student.Id,
                SentAt = DateTime.UtcNow
            });
            await dbContext.SaveChangesAsync(cancellationToken);
            return new NotificationSendResult(true);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "Failed to send assignment email for assignment {AssignmentId} to student {UserId}.", assignmentId, studentId);
            return new NotificationSendResult(false, "Email failed. Check SMTP settings and application logs.");
        }
    }
}
