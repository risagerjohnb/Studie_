using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Studie_.Migrations
{
    /// <inheritdoc />
    public partial class SeedDemoContent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                INSERT INTO Institutions (Id, Name)
                SELECT 'demo-test-institution', 'Test Institution'
                WHERE NOT EXISTS (SELECT 1 FROM Institutions WHERE Name = 'Test Institution');

                INSERT INTO Institutions (Id, Name)
                SELECT 'demo-aarhus-tech', 'Aarhus Tech'
                WHERE NOT EXISTS (SELECT 1 FROM Institutions WHERE Name = 'Aarhus Tech');

                INSERT INTO AspNetUsers (
                    Id, InstitutionId, Name, Role, EmailNotificationsEnabled, AlternateEmail,
                    UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed,
                    PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber,
                    PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnabled, AccessFailedCount)
                SELECT 'demo-test-student', i.Id, 'Test Student', 'Student', 0, '',
                    'student@test.dk', 'STUDENT@TEST.DK', 'student@test.dk', 'STUDENT@TEST.DK', 1,
                    'AQAAAAIAAYagAAAAEIbT4xhSbU3ScWS+dz08QneWqds6/ceZdjYpZjKr6zJk4y/HqOcAciCilp+RljmGXQ==',
                    'seed-test-security-stamp', 'seed-test-concurrency-stamp', NULL, 0, 0, 1, 0
                FROM Institutions i WHERE i.Name = 'Test Institution'
                  AND NOT EXISTS (SELECT 1 FROM AspNetUsers u WHERE u.NormalizedEmail = 'STUDENT@TEST.DK');

                INSERT INTO AspNetUsers (
                    Id, InstitutionId, Name, Role, EmailNotificationsEnabled, AlternateEmail,
                    UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed,
                    PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber,
                    PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnabled, AccessFailedCount)
                SELECT 'demo-aarhus-student', i.Id, 'Aarhus Tech Student', 'Student', 0, '',
                    'student@aarhustech.test', 'STUDENT@AARHUSTECH.TEST', 'student@aarhustech.test', 'STUDENT@AARHUSTECH.TEST', 1,
                    'AQAAAAIAAYagAAAAEDZVmlbTOSeTadI2MYwC3Y5+U3zkISugCnlQb1lyssqaWKPfHaPr8ZDcBulnnVl2CA==',
                    'seed-aarhus-security-stamp', 'seed-aarhus-concurrency-stamp', NULL, 0, 0, 1, 0
                FROM Institutions i WHERE i.Name = 'Aarhus Tech'
                  AND NOT EXISTS (SELECT 1 FROM AspNetUsers u WHERE u.NormalizedEmail = 'STUDENT@AARHUSTECH.TEST');

                INSERT INTO Educators (InstitutionId, Name, Email, Role)
                SELECT i.Id, 'Kenneth Larsen', 'klt@aarhustech.test', 'Teacher'
                FROM Institutions i WHERE i.Name = 'Aarhus Tech'
                  AND NOT EXISTS (SELECT 1 FROM Educators e WHERE e.InstitutionId = i.Id AND e.Email = 'klt@aarhustech.test');
                INSERT INTO Educators (InstitutionId, Name, Email, Role)
                SELECT i.Id, 'Sofie Nielsen', 'sofie.nielsen@aarhustech.test', 'Instructor'
                FROM Institutions i WHERE i.Name = 'Aarhus Tech'
                  AND NOT EXISTS (SELECT 1 FROM Educators e WHERE e.InstitutionId = i.Id AND e.Email = 'sofie.nielsen@aarhustech.test');
                INSERT INTO Educators (InstitutionId, Name, Email, Role)
                SELECT i.Id, 'Mikkel Jensen', 'mikkel.jensen@aarhustech.test', 'Teacher'
                FROM Institutions i WHERE i.Name = 'Aarhus Tech'
                  AND NOT EXISTS (SELECT 1 FROM Educators e WHERE e.InstitutionId = i.Id AND e.Email = 'mikkel.jensen@aarhustech.test');
                INSERT INTO Educators (InstitutionId, Name, Email, Role)
                SELECT i.Id, 'Maja Eriksen', 'mje@testinstitution.test', 'Instructor'
                FROM Institutions i WHERE i.Name = 'Test Institution'
                  AND NOT EXISTS (SELECT 1 FROM Educators e WHERE e.InstitutionId = i.Id AND e.Email = 'mje@testinstitution.test');
                INSERT INTO Educators (InstitutionId, Name, Email, Role)
                SELECT i.Id, 'Sara Bruun', 'sbr@testinstitution.test', 'Teacher'
                FROM Institutions i WHERE i.Name = 'Test Institution'
                  AND NOT EXISTS (SELECT 1 FROM Educators e WHERE e.InstitutionId = i.Id AND e.Email = 'sbr@testinstitution.test');

                WITH lesson_data (DayOfWeek, TimeRange, Subject, Educator, Room, Notes) AS (
                    VALUES
                    (0, '08:15 - 09:45', 'projekt 3', 'klt', 'AC206', 'Bring your laptop.'),
                    (0, '10:00 - 11:30', 'projekt 3', 'klt', 'AC206', ''),
                    (0, '12:15 - 13:45', 'projekt 3', 'klt', 'AC206', 'Team project work.'),
                    (1, '08:15 - 09:45', 'projekt 3', 'klt', 'AC206', ''),
                    (1, '10:00 - 11:30', 'projekt 3', 'klt', 'AC206', 'Responsive layouts.'),
                    (1, '12:15 - 13:45', 'projekt 3', 'klt', 'AC206', ''),
                    (2, '09:00 - 10:30', 'projekt 3', 'klt', 'AC206', ''),
                    (2, '10:45 - 12:15', 'projekt 3', 'klt', 'AC206', 'Project check-in.'),
                    (3, '08:15 - 09:45', 'projekt 3', 'klt', 'AC206', ''),
                    (3, '10:00 - 11:30', 'projekt 3', 'klt', 'AC206', ''),
                    (3, '12:15 - 13:45', 'projekt 3', 'klt', 'AC206', ''),
                    (4, '08:30 - 10:00', 'projekt 3', 'klt', 'AC206', ''),
                    (4, '10:15 - 11:45', 'projekt 3', 'klt', 'AC206', 'Review goals and progress.')
                )
                INSERT INTO ClassSessions (InstitutionId, DayOfWeek, TimeRange, Subject, Educator, Room, Notes)
                SELECT i.Id, l.DayOfWeek, l.TimeRange, l.Subject, l.Educator, l.Room, l.Notes
                FROM Institutions i CROSS JOIN lesson_data l
                WHERE i.Name IN ('Aarhus Tech', 'Test Institution')
                  AND NOT EXISTS (
                      SELECT 1 FROM ClassSessions s
                      WHERE s.InstitutionId = i.Id AND s.DayOfWeek = l.DayOfWeek AND s.TimeRange = l.TimeRange
                  );

                INSERT INTO Assignments (InstitutionId, Title, Course, DueDate, Description)
                SELECT i.Id, 'Projekt 3 - Milestone 1', 'projekt 3', datetime('now', 'localtime', '+3 days', 'start of day'), 'write anything new'
                FROM Institutions i WHERE i.Name IN ('Aarhus Tech', 'Test Institution')
                  AND NOT EXISTS (SELECT 1 FROM Assignments a WHERE a.InstitutionId = i.Id AND a.Title = 'Projekt 3 - Milestone 1');
                INSERT INTO Assignments (InstitutionId, Title, Course, DueDate, Description)
                SELECT i.Id, 'Projekt 3 - Final submission', 'projekt 3', datetime('now', 'localtime', '+14 days', 'start of day'), 'write something new'
                FROM Institutions i WHERE i.Name IN ('Aarhus Tech', 'Test Institution')
                  AND NOT EXISTS (SELECT 1 FROM Assignments a WHERE a.InstitutionId = i.Id AND a.Title = 'Projekt 3 - Final submission');
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Demo seed rows are retained to avoid deleting existing or edited records.
        }
    }
}
