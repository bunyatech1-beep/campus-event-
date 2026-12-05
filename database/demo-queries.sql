-- Campus Events - queries to show the data
-- Server: (localdb)\mssqllocaldb    Database: CampusEventsDb
-- Run the project once first so the database and demo data are created.

USE CampusEventsDb;
GO

-- 1) All users with their role
SELECT u.FullName, u.Email, r.Name AS Role, u.CreatedAt
FROM AspNetUsers u
JOIN AspNetUserRoles ur ON ur.UserId = u.Id
JOIN AspNetRoles r ON r.Id = ur.RoleId
ORDER BY r.Name, u.FullName;

-- 2) All events with the category, organizer and status
--    Status: 0 = Pending, 1 = Approved, 2 = Rejected, 3 = Cancelled, 4 = Draft
SELECT e.Id, e.Title, e.Location, c.Name AS Category, e.StartDate, e.Capacity,
       CASE e.Status WHEN 0 THEN 'Pending' WHEN 1 THEN 'Approved' WHEN 2 THEN 'Rejected'
                     WHEN 3 THEN 'Cancelled' ELSE 'Draft' END AS Status,
       u.FullName AS Organizer
FROM Events e
JOIN Categories c ON c.Id = e.CategoryId
JOIN AspNetUsers u ON u.Id = e.OrganizerId
ORDER BY e.StartDate;

-- 2b) How many events in every category
SELECT c.Name, COUNT(e.Id) AS Events
FROM Categories c
LEFT JOIN Events e ON e.CategoryId = c.Id
GROUP BY c.Name
ORDER BY c.Name;

-- 3) Registrations: who registered in which event, with the ticket code
SELECT ev.Title AS Event, s.FullName AS Student, s.Email, reg.TicketCode, reg.RegisteredAt
FROM Registrations reg
JOIN Events ev ON ev.Id = reg.EventId
JOIN AspNetUsers s ON s.Id = reg.StudentId
ORDER BY ev.Title, reg.RegisteredAt;

-- 4) Seats: registered vs capacity for every event
SELECT e.Title, e.Capacity,
       COUNT(reg.Id) AS Registered,
       e.Capacity - COUNT(reg.Id) AS SeatsLeft
FROM Events e
LEFT JOIN Registrations reg ON reg.EventId = e.Id
GROUP BY e.Id, e.Title, e.Capacity
ORDER BY e.Title;

-- 5) Passwords are stored as a hash, never as plain text
SELECT Email, PasswordHash FROM AspNetUsers;

-- 6) Show that a student can't register twice in the same event
--    (this fails because of the unique index IX_Registrations_EventId_StudentId)
-- INSERT INTO Registrations (EventId, StudentId, RegisteredAt, TicketCode)
-- SELECT TOP 1 EventId, StudentId, GETUTCDATE(), 'CE-TEST0001' FROM Registrations;
