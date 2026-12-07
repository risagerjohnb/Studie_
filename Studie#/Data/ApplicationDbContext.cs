using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Studie_.Models;

namespace Studie_.Data
{
    public class ApplicationDbContext : IdentityDbContext<InstitutionUsers>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Educator>()
                .HasOne<Institutions>()
                .WithMany()
                .HasForeignKey(educator => educator.InstitutionId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Entity<Educator>()
                .HasIndex(educator => new { educator.InstitutionId, educator.Email })
                .IsUnique();

            builder.Entity<ClassSession>()
                .HasOne<Institutions>()
                .WithMany()
                .HasForeignKey(lesson => lesson.InstitutionId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Entity<ClassSession>()
                .HasIndex(lesson => new { lesson.InstitutionId, lesson.DayOfWeek, lesson.TimeRange })
                .IsUnique();

            builder.Entity<Assignment>()
                .HasOne<Institutions>()
                .WithMany()
                .HasForeignKey(assignment => assignment.InstitutionId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Entity<Assignment>()
                .HasIndex(assignment => new { assignment.InstitutionId, assignment.Title })
                .IsUnique();

            builder.Entity<AssignmentSubmission>()
                .HasOne(submission => submission.Assignment)
                .WithMany()
                .HasForeignKey(submission => submission.AssignmentId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Entity<AssignmentSubmission>()
                .HasOne(submission => submission.User)
                .WithMany()
                .HasForeignKey(submission => submission.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Entity<AssignmentSubmission>()
                .HasIndex(submission => new { submission.AssignmentId, submission.UserId })
                .IsUnique();

            builder.Entity<AssignmentSubmissionFile>()
                .HasOne(file => file.AssignmentSubmission)
                .WithMany(submission => submission.Files)
                .HasForeignKey(file => file.AssignmentSubmissionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<AssignmentNotification>()
                .HasOne(notification => notification.Assignment)
                .WithMany()
                .HasForeignKey(notification => notification.AssignmentId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Entity<AssignmentNotification>()
                .HasOne(notification => notification.User)
                .WithMany()
                .HasForeignKey(notification => notification.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Entity<AssignmentNotification>()
                .HasIndex(notification => new { notification.AssignmentId, notification.UserId })
                .IsUnique();
        }

        public DbSet<Institutions> Institutions { get; set; }
        public DbSet<Educator> Educators { get; set; }
        public DbSet<ClassSession> ClassSessions { get; set; }
        public DbSet<Assignment> Assignments { get; set; }
        public DbSet<AssignmentSubmission> AssignmentSubmissions { get; set; }
        public DbSet<AssignmentSubmissionFile> AssignmentSubmissionFiles { get; set; }
        public DbSet<AssignmentNotification> AssignmentNotifications { get; set; }
    }
}
