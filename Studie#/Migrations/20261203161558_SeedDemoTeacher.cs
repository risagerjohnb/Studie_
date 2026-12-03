using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Studie_.Migrations
{
    /// <inheritdoc />
    public partial class SeedDemoTeacher : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                INSERT INTO AspNetUsers (
                    Id, InstitutionId, Name, Role, EmailNotificationsEnabled, AlternateEmail,
                    UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed,
                    PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber,
                    PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnabled, AccessFailedCount)
                SELECT 'demo-teacher-user', i.Id, 'Demo Teacher', 'Teacher', 0, '',
                    'teacher@test.dk', 'TEACHER@TEST.DK', 'teacher@test.dk', 'TEACHER@TEST.DK', 1,
                    'AQAAAAIAAYagAAAAEOB/2Me8NU98pkeYbcCt00rf0yjPJpDnUEVGpz0GXCxJKRs3d49iTQF8g0ynaOBv/w==',
                    'seed-teacher-security-stamp', 'seed-teacher-concurrency-stamp', NULL, 0, 0, 1, 0
                FROM Institutions i WHERE i.Name = 'Test Institution'
                  AND NOT EXISTS (SELECT 1 FROM AspNetUsers u WHERE u.NormalizedEmail = 'TEACHER@TEST.DK');
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
