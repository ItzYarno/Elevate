-- Test Data Script for Elevate Database
-- Climbing application with users, locations, routes, sessions and attempts

USE Elevate;

-- Disable foreign key checks to use TRUNCATE
SET FOREIGN_KEY_CHECKS = 0;

-- Truncate all tables (removes data AND resets auto-increment)
TRUNCATE TABLE Attempt;
TRUNCATE TABLE Project;
TRUNCATE TABLE Session;
TRUNCATE TABLE UserLocation;
TRUNCATE TABLE Route;
TRUNCATE TABLE Grade;
TRUNCATE TABLE Location;
TRUNCATE TABLE User;

-- Re-enable foreign key checks
SET FOREIGN_KEY_CHECKS = 1;

-- ==========================================
-- 1. USERS
-- ==========================================
INSERT INTO User (FirstName, LastName, Email, DisplayName, Password, CreatedAt) VALUES
('Jan', 'Jansen', 'jan.jansen@email.com', 'JanTheClimber', 'password123', '2024-01-15 10:30:00'),
('Emma', 'Vermeulen', 'emma.v@email.com', 'EmmaClimbs', 'secure456', '2024-02-20 14:15:00'),
('Thomas', 'De Smet', 'thomas.ds@email.com', 'TomBoulder', 'pass789', '2024-03-10 09:00:00'),
('Sophie', 'Dubois', 'sophie.d@email.com', 'SophieOnRocks', 'climb2024', '2024-04-05 16:45:00'),
('Lucas', 'Peeters', 'lucas.p@email.com', 'LucasLeads', 'bouldering1', '2024-05-12 11:20:00');

-- ==========================================
-- 2. GRADES (Climbing grades)
-- ==========================================
INSERT INTO Grade (Name, Color) VALUES
('4a - 4c', '#00FF00'),  -- Green - Beginner
('5a - 5c', '#0000FF'),  -- Blue - Intermediate
('6a - 6c', '#FFA500'),  -- Orange - Advanced
('7a - 7c', '#FF0000'),  -- Red - Expert
('8a+', '#000000');      -- Black - Elite

-- ==========================================
-- 3. LOCATIONS
-- ==========================================
INSERT INTO Location (Name, Stars, Address, Latitude, Longitude, Type) VALUES
('Bleau Gent', 5, 'Kortrijksesteenweg 1419, 9051 Gent', 51.0163, 3.6629, 'indoor'),
('The Rock Antwerpen', 4, 'Groenendaallaan 394, 2030 Antwerpen', 51.2343, 4.4439, 'indoor'),
('Monk Boulder Leuven', 4, 'Kapeldreef 60, 3001 Leuven', 50.8617, 4.6789, 'indoor'),
('Fontainebleau', 5, 'Seine-et-Marne, France', 48.4084, 2.7003, 'outdoor'),
('Bleau Mechelen', 4, 'Nekkerspoelstraat 301, 2800 Mechelen', 51.0352, 4.4684, 'indoor');

-- ==========================================
-- 4. ROUTES
-- ==========================================
-- Routes for Bleau Gent (Location 1)
INSERT INTO Route (GradeId, CreatedDate, LocationId, PosX, PosY) VALUES
(1, '2024-11-01', 1, 2.5, 1.8),   -- Green route
(1, '2024-11-01', 1, 3.2, 2.1),   -- Green route
(2, '2024-11-05', 1, 5.0, 2.5),   -- Blue route
(2, '2024-11-05', 1, 6.3, 3.0),   -- Blue route
(3, '2024-11-10', 1, 8.5, 2.8),   -- Orange route
(4, '2024-11-15', 1, 10.2, 3.5),  -- Red route
(4, '2024-11-20', 1, 12.0, 4.0);  -- Red route

-- Routes for The Rock Antwerpen (Location 2)
INSERT INTO Route (GradeId, CreatedDate, LocationId, PosX, PosY) VALUES
(1, '2024-10-15', 2, 1.8, 1.5),   -- Green route
(2, '2024-10-20', 2, 4.2, 2.0),   -- Blue route
(2, '2024-10-25', 2, 5.8, 2.8),   -- Blue route
(3, '2024-11-01', 2, 7.5, 3.2),   -- Orange route
(4, '2024-11-05', 2, 9.8, 3.8);   -- Red route

-- Routes for Monk Boulder Leuven (Location 3)
INSERT INTO Route (GradeId, CreatedDate, LocationId, PosX, PosY) VALUES
(1, '2024-11-12', 3, 2.0, 1.6),   -- Green route
(2, '2024-11-12', 3, 4.5, 2.3),   -- Blue route
(3, '2024-11-18', 3, 6.8, 2.9),   -- Orange route
(3, '2024-11-18', 3, 8.2, 3.4),   -- Orange route
(5, '2024-11-25', 3, 11.5, 4.5);  -- Black route (elite)

-- Routes for Fontainebleau (Location 4)
INSERT INTO Route (GradeId, CreatedDate, LocationId, PosX, PosY) VALUES
(2, '2024-01-01', 4, 3.5, 2.0),   -- Blue route
(3, '2024-01-01', 4, 6.0, 2.5),   -- Orange route
(4, '2024-01-01', 4, 9.0, 3.5),   -- Red route
(5, '2024-01-01', 4, 12.5, 4.2);  -- Black route

-- Routes for Bleau Mechelen (Location 5)
INSERT INTO Route (GradeId, CreatedDate, LocationId, PosX, PosY) VALUES
(1, '2024-12-01', 5, 2.8, 1.9),   -- Green route
(2, '2024-12-01', 5, 5.2, 2.6),   -- Blue route
(3, '2024-12-05', 5, 7.8, 3.1);   -- Orange route

-- ==========================================
-- 5. USER_LOCATIONS (Which user visits which location)
-- ==========================================
INSERT INTO UserLocation (UserId, LocationId, Main, LastVisited, GradeId) VALUES
-- Jan's locations
(1, 1, 1, '2024-12-10', 2),  -- Bleau Gent is main location, climbs blue routes
(1, 2, 0, '2024-11-25', 2),  -- Also visited Antwerp

-- Emma's locations
(2, 1, 1, '2024-12-11', 3),  -- Bleau Gent is main, climbs orange routes
(2, 3, 0, '2024-12-05', 3),  -- Also visited Leuven
(2, 4, 0, '2024-08-15', 3),  -- Visited Fontainebleau

-- Thomas' locations
(3, 2, 1, '2024-12-09', 2),  -- The Rock Antwerp is main
(3, 5, 0, '2024-12-01', 2),  -- Also visited Mechelen

-- Sophie's locations
(4, 3, 1, '2024-12-12', 4),  -- Monk Leuven is main, climbs red routes
(4, 1, 0, '2024-11-28', 4),  -- Also visited Gent

-- Lucas' locations
(5, 1, 1, '2024-12-08', 3),  -- Bleau Gent is main
(5, 4, 0, '2024-09-20', 4);  -- Visited Fontainebleau

-- ==========================================
-- 6. PROJECTS (Routes that users are working on)
-- ==========================================
INSERT INTO Project (UserId, RouteId, DateStarted, DateFinished) VALUES
-- Jan's projects (User 1)
(1, 3, '2024-12-01', '2024-12-05'),      -- Blue route completed
(1, 4, '2024-12-03', NULL),              -- Still working on blue route
(1, 5, '2024-12-08', NULL),              -- Just started orange route

-- Emma's projects (User 2)
(2, 5, '2024-11-20', '2024-11-28'),      -- Orange route completed
(2, 13, '2024-12-01', NULL),             -- Working on orange route in Leuven
(2, 14, '2024-12-05', NULL),             -- Working on other orange route
(2, 15, '2024-12-10', NULL),             -- Challenge: black route!

-- Thomas' projects (User 3)
(3, 9, '2024-11-25', '2024-12-02'),      -- Blue route completed
(3, 10, '2024-12-03', NULL),             -- Working on blue route
(3, 11, '2024-12-08', NULL),             -- Working on orange route

-- Sophie's projects (User 4)
(4, 6, '2024-11-15', '2024-11-22'),      -- Red route completed
(4, 7, '2024-11-25', '2024-12-01'),      -- Red route completed
(4, 14, '2024-12-05', NULL),             -- Working on orange in Leuven

-- Lucas' projects (User 5)
(5, 5, '2024-11-28', '2024-12-04'),      -- Orange route completed
(5, 13, '2024-12-06', NULL),             -- Working on orange in Leuven
(5, 19, '2024-12-10', NULL);             -- Working on red route in Fontainebleau

-- ==========================================
-- 7. SESSIONS (Climbing sessions)
-- ==========================================
INSERT INTO Session (UserId, LocationId, StartSession, EndSession) VALUES
-- Jan's sessions
(1, 1, '2024-12-01 18:00:00', '2024-12-01 20:30:00'),
(1, 1, '2024-12-03 19:00:00', '2024-12-03 21:00:00'),
(1, 1, '2024-12-05 18:30:00', '2024-12-05 20:45:00'),
(1, 1, '2024-12-08 19:00:00', '2024-12-08 21:30:00'),
(1, 1, '2024-12-10 18:00:00', '2024-12-10 20:00:00'),

-- Emma's sessions
(2, 1, '2024-11-20 17:30:00', '2024-11-20 20:00:00'),
(2, 1, '2024-11-25 18:00:00', '2024-11-25 21:00:00'),
(2, 3, '2024-12-05 19:00:00', '2024-12-05 21:30:00'),
(2, 1, '2024-12-10 18:30:00', '2024-12-10 20:30:00'),
(2, 1, '2024-12-11 19:00:00', '2024-12-11 21:00:00'),

-- Thomas' sessions
(3, 2, '2024-11-25 18:00:00', '2024-11-25 20:30:00'),
(3, 2, '2024-12-02 19:00:00', '2024-12-02 21:00:00'),
(3, 2, '2024-12-09 18:30:00', '2024-12-09 20:45:00'),

-- Sophie's sessions
(4, 3, '2024-11-15 17:00:00', '2024-11-15 19:30:00'),
(4, 3, '2024-11-22 18:00:00', '2024-11-22 20:00:00'),
(4, 3, '2024-12-05 19:00:00', '2024-12-05 21:30:00'),
(4, 3, '2024-12-12 18:30:00', '2024-12-12 20:30:00'),

-- Lucas' sessions
(5, 1, '2024-11-28 18:00:00', '2024-11-28 20:30:00'),
(5, 1, '2024-12-04 19:00:00', '2024-12-04 21:00:00'),
(5, 1, '2024-12-08 18:30:00', '2024-12-08 20:45:00');

-- ==========================================
-- 8. ATTEMPTS (Attempts during sessions)
-- ==========================================
-- Results enum: 0=Fail, 1=Finished, 2=Progress, 3=Flash, 4=OnSight

INSERT INTO Attempt (SessionId, ProjectId, Results) VALUES
-- Jan's attempts - Session 1-5, Projects 1-3
(1, 1, 2),  -- Progress on project 1 (blue route)
(1, 1, 2),  -- More progress
(2, 1, 2),  -- Even more progress
(3, 1, 1),  -- Finished! Project 1 completed
(3, 2, 0),  -- Fail on project 2
(4, 2, 2),  -- Progress on project 2
(4, 3, 0),  -- Fail on new project 3
(5, 2, 2),  -- Progress on project 2
(5, 3, 0),  -- Still fail on project 3

-- Emma's attempts - Session 6-10, Projects 4-7
(6, 4, 2),  -- Progress on project 4
(6, 4, 1),  -- Finished! Quickly completed
(7, 4, 3),  -- Flash on next attempt
(8, 5, 2),  -- Progress on project 5 in Leuven
(8, 5, 2),  -- More progress
(8, 6, 0),  -- Fail on project 6
(9, 6, 2),  -- Progress on project 6
(10, 6, 2), -- More progress
(10, 7, 0), -- Fail on black route (project 7)
(10, 7, 0), -- Another fail

-- Thomas' attempts - Session 11-13, Projects 8-10
(11, 8, 2), -- Progress on project 8
(11, 8, 1), -- Finished!
(12, 8, 4), -- OnSight next time
(12, 9, 2), -- Progress on project 9
(13, 9, 2), -- More progress
(13, 10, 0),-- Fail on project 10

-- Sophie's attempts - Session 14-17, Projects 11-13
(14, 11, 3),-- Flash on red route! (project 11)
(15, 12, 2),-- Progress on project 12
(15, 12, 1),-- Finished!
(16, 13, 2),-- Progress on project 13
(16, 13, 2),-- More progress
(17, 13, 2),-- Still progress

-- Lucas' attempts - Session 18-20, Projects 14-16
(18, 14, 2),-- Progress on project 14
(18, 14, 1),-- Finished!
(19, 14, 4),-- OnSight second attempt
(19, 15, 2),-- Progress on project 15
(20, 15, 2),-- More progress
(20, 16, 0);-- Fail on project 16

-- ==========================================
-- Verification queries
-- ==========================================
-- SELECT 'Users' as TableName, COUNT(*) as Count FROM User
-- UNION ALL
-- SELECT 'Grades', COUNT(*) FROM Grade
-- UNION ALL
-- SELECT 'Locations', COUNT(*) FROM Location
-- UNION ALL
-- SELECT 'Routes', COUNT(*) FROM Route
-- UNION ALL
-- SELECT 'UserLocations', COUNT(*) FROM UserLocation
-- UNION ALL
-- SELECT 'Projects', COUNT(*) FROM Project
-- UNION ALL
-- SELECT 'Sessions', COUNT(*) FROM Session
-- UNION ALL
-- SELECT 'Attempts', COUNT(*) FROM Attempt;

-- Useful queries to verify data:

-- All projects of a user with their status
-- SELECT u.DisplayName, l.Name as Location, lv.Name as Grade, p.DateStarted, p.DateFinished,
--        CASE WHEN p.DateFinished IS NULL THEN 'In Progress' ELSE 'Completed' END as Status
-- FROM Project p
-- JOIN User u ON p.UserId = u.Id
-- JOIN Route r ON p.RouteId = r.Id
-- JOIN Location l ON r.LocationId = l.Id
-- JOIN Grade lv ON r.GradeId = lv.Id
-- ORDER BY u.DisplayName, p.DateStarted;

-- All attempts with results
-- SELECT u.DisplayName, l.Name as Location, s.StartSession, 
--        CASE a.Results 
--            WHEN 0 THEN 'Fail'
--            WHEN 1 THEN 'Finished'
--            WHEN 2 THEN 'Progress'
--            WHEN 3 THEN 'Flash'
--            WHEN 4 THEN 'OnSight'
--        END as Result
-- FROM Attempt a
-- JOIN Session s ON a.SessionId = s.Id
-- JOIN User u ON s.UserId = u.Id
-- JOIN Location l ON s.LocationId = l.Id
-- ORDER BY u.DisplayName, s.StartSession;
