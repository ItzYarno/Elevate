-- Set the database context
USE [elevate-BackE];
GO

DELETE FROM [Attempt];
DELETE FROM [Session];
DELETE FROM [Project];
DELETE FROM [Route];
DELETE FROM [UserLocation];
DELETE FROM [Grade];
DELETE FROM [ClimbLocation];

SET IDENTITY_INSERT [ClimbLocation] ON;
INSERT INTO [ClimbLocation] (Id, Name, Address, Type) VALUES (1, 'Boulder Gym Alpha', '123 Boulder St', 0);
INSERT INTO [ClimbLocation] (Id, Name, Address, Type) VALUES (2, 'Lead Gym Beta', '456 Lead Ave', 1);
INSERT INTO [ClimbLocation] (Id, Name, Address, Type) VALUES (3, 'Toprope Center Gamma', '789 Toprope Rd', 2);
INSERT INTO [ClimbLocation] (Id, Name, Address, Type) VALUES (4, 'Boulder Gym Delta', '321 Delta St', 0);
INSERT INTO [ClimbLocation] (Id, Name, Address, Type) VALUES (5, 'Lead Gym Epsilon', '654 Epsilon Ave', 1);
SET IDENTITY_INSERT [ClimbLocation] OFF;

SET IDENTITY_INSERT [Grade] ON;
-- Extra gebruiker: Charlie
-- UserId: 'c1a2b3c4-d5e6-7890-abcd-ef1234567890'
INSERT INTO [Grade] (Id, Name, Color) VALUES (1, '6A', 'Green');
INSERT INTO [Grade] (Id, Name, Color) VALUES (2, '7B', 'Red');
INSERT INTO [Grade] (Id, Name, Color) VALUES (3, '5C', 'Blue');
INSERT INTO [Grade] (Id, Name, Color) VALUES (4, '8A', 'Yellow');
INSERT INTO [Grade] (Id, Name, Color) VALUES (5, '6C+', 'Purple');
SET IDENTITY_INSERT [Grade] OFF;

-- User_Locaties data (elke user heeft relaties met ClimbLocations, slechts 1 Main per user)
SET IDENTITY_INSERT [UserLocation] ON;
-- User: 0b1669fa-f127-47a1-9437-c4af3c147d3b (eerste user)
INSERT INTO [UserLocation] (Id, UserId, ClimbLocationId, Main, LastVisited, GradeId) VALUES (1, '0b1669fa-f127-47a1-9437-c4af3c147d3b', 1, 1, '2025-01-15', 1); -- Main location
INSERT INTO [UserLocation] (Id, UserId, ClimbLocationId, Main, LastVisited, GradeId) VALUES (2, '0b1669fa-f127-47a1-9437-c4af3c147d3b', 2, 0, '2025-01-17', 2);
INSERT INTO [UserLocation] (Id, UserId, ClimbLocationId, Main, LastVisited, GradeId) VALUES (3, '0b1669fa-f127-47a1-9437-c4af3c147d3b', 4, 0, '2025-01-10', 4);

-- User: fb073faa-068b-4d7d-a0eb-d077bcf96a83 (Alice)
INSERT INTO [UserLocation] (Id, UserId, ClimbLocationId, Main, LastVisited, GradeId) VALUES (4, 'fb073faa-068b-4d7d-a0eb-d077bcf96a83', 3, 1, '2025-01-16', 3); -- Main location
INSERT INTO [UserLocation] (Id, UserId, ClimbLocationId, Main, LastVisited, GradeId) VALUES (5, 'fb073faa-068b-4d7d-a0eb-d077bcf96a83', 4, 0, '2025-01-18', 4);
INSERT INTO [UserLocation] (Id, UserId, ClimbLocationId, Main, LastVisited, GradeId) VALUES (6, 'fb073faa-068b-4d7d-a0eb-d077bcf96a83', 1, 0, '2025-03-02', 1);
INSERT INTO [UserLocation] (Id, UserId, ClimbLocationId, Main, LastVisited, GradeId) VALUES (7, 'fb073faa-068b-4d7d-a0eb-d077bcf96a83', 2, 0, '2025-03-06', 2);
INSERT INTO [UserLocation] (Id, UserId, ClimbLocationId, Main, LastVisited, GradeId) VALUES (8, 'fb073faa-068b-4d7d-a0eb-d077bcf96a83', 5, 0, '2025-02-13', 5);
SET IDENTITY_INSERT [UserLocation] OFF;

SET IDENTITY_INSERT [Route] ON;
-- Extra routes voor Charlie
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (11, 2, '2025-02-01', 1, 'Alpha Route 3', 30.0, 40.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (12, 3, '2025-02-02', 2, 'Beta Route 3', 31.0, 41.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (1, 1, '2025-01-01', 1, 'Alpha Route 1', 10.5, 20.5);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (2, 2, '2025-01-02', 2, 'Beta Route 1', 15.0, 25.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (3, 3, '2025-01-03', 3, 'Gamma Route 1', 12.0, 22.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (4, 4, '2025-01-04', 4, 'Delta Route 1', 13.0, 23.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (5, 5, '2025-01-05', 5, 'Epsilon Route 1', 14.0, 24.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (6, 1, '2025-01-06', 1, 'Alpha Route 2', 11.0, 21.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (7, 2, '2025-01-07', 2, 'Beta Route 2', 16.0, 26.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (8, 3, '2025-01-08', 3, 'Gamma Route 2', 17.0, 27.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (9, 4, '2025-01-09', 4, 'Delta Route 2', 18.0, 28.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (10, 5, '2025-01-10', 5, 'Epsilon Route 2', 19.0, 29.0);
SET IDENTITY_INSERT [Route] OFF;

SET IDENTITY_INSERT [Project] ON;
INSERT INTO [Project] (Id, DateStarted, DateFinished, UserId, RouteId) VALUES (1, '2025-01-10', NULL, '0b1669fa-f127-47a1-9437-c4af3c147d3b', 1);
INSERT INTO [Project] (Id, DateStarted, DateFinished, UserId, RouteId) VALUES (2, '2025-01-12', NULL, '0b1669fa-f127-47a1-9437-c4af3c147d3b', 6);
INSERT INTO [Project] (Id, DateStarted, DateFinished, UserId, RouteId) VALUES (3, '2025-01-14', '2025-01-20', '0b1669fa-f127-47a1-9437-c4af3c147d3b', 2);
-- Alice's projects
INSERT INTO [Project] (Id, DateStarted, DateFinished, UserId, RouteId) VALUES (4, '2025-01-11', NULL, 'fb073faa-068b-4d7d-a0eb-d077bcf96a83', 3);
INSERT INTO [Project] (Id, DateStarted, DateFinished, UserId, RouteId) VALUES (5, '2025-01-13', NULL, 'fb073faa-068b-4d7d-a0eb-d077bcf96a83', 7);
INSERT INTO [Project] (Id, DateStarted, DateFinished, UserId, RouteId) VALUES (6, '2025-01-15', '2025-01-22', 'fb073faa-068b-4d7d-a0eb-d077bcf96a83', 4);

-- Meer projecten voor Alice
SET IDENTITY_INSERT [Project] ON;
INSERT INTO [Project] (Id, DateStarted, DateFinished, UserId, RouteId) VALUES (12, '2025-03-01', NULL, 'fb073faa-068b-4d7d-a0eb-d077bcf96a83', 1);
INSERT INTO [Project] (Id, DateStarted, DateFinished, UserId, RouteId) VALUES (13, '2025-03-05', '2025-03-10', 'fb073faa-068b-4d7d-a0eb-d077bcf96a83', 2);
INSERT INTO [Project] (Id, DateStarted, DateFinished, UserId, RouteId) VALUES (14, '2025-03-12', NULL, 'fb073faa-068b-4d7d-a0eb-d077bcf96a83', 3);
INSERT INTO [Project] (Id, DateStarted, DateFinished, UserId, RouteId) VALUES (15, '2025-03-15', NULL, 'fb073faa-068b-4d7d-a0eb-d077bcf96a83', 4);
INSERT INTO [Project] (Id, DateStarted, DateFinished, UserId, RouteId) VALUES (9, '2025-02-01', NULL, 'fb073faa-068b-4d7d-a0eb-d077bcf96a83', 8);
INSERT INTO [Project] (Id, DateStarted, DateFinished, UserId, RouteId) VALUES (10, '2025-02-05', '2025-02-10', 'fb073faa-068b-4d7d-a0eb-d077bcf96a83', 9);
INSERT INTO [Project] (Id, DateStarted, DateFinished, UserId, RouteId) VALUES (11, '2025-02-12', NULL, 'fb073faa-068b-4d7d-a0eb-d077bcf96a83', 10);
SET IDENTITY_INSERT [Project] OFF;

SET IDENTITY_INSERT [Session] ON;
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId) VALUES (1, '2025-01-15 10:00', '2025-01-15 12:00', '0b1669fa-f127-47a1-9437-c4af3c147d3b', 1);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId) VALUES (2, '2025-01-17 14:00', '2025-01-17 16:00', '0b1669fa-f127-47a1-9437-c4af3c147d3b', 2);
-- Alice's sessions
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId) VALUES (3, '2025-01-16 14:00', '2025-01-16 16:00', 'fb073faa-068b-4d7d-a0eb-d077bcf96a83', 3);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId) VALUES (4, '2025-01-18 15:00', '2025-01-18 17:00', 'fb073faa-068b-4d7d-a0eb-d077bcf96a83', 4);

-- Meer sessies voor Alice
SET IDENTITY_INSERT [Session] ON;
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId) VALUES (10, '2025-03-02 10:00', '2025-03-02 12:00', 'fb073faa-068b-4d7d-a0eb-d077bcf96a83', 1);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId) VALUES (11, '2025-03-06 14:00', '2025-03-06 16:00', 'fb073faa-068b-4d7d-a0eb-d077bcf96a83', 2);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId) VALUES (12, '2025-03-13 15:00', '2025-03-13 17:00', 'fb073faa-068b-4d7d-a0eb-d077bcf96a83', 3);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId) VALUES (13, '2025-03-16 15:00', '2025-03-16 17:00', 'fb073faa-068b-4d7d-a0eb-d077bcf96a83', 4);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId) VALUES (7, '2025-02-02 10:00', '2025-02-02 12:00', 'fb073faa-068b-4d7d-a0eb-d077bcf96a83', 3);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId) VALUES (8, '2025-02-06 14:00', '2025-02-06 16:00', 'fb073faa-068b-4d7d-a0eb-d077bcf96a83', 4);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId) VALUES (9, '2025-02-13 15:00', '2025-02-13 17:00', 'fb073faa-068b-4d7d-a0eb-d077bcf96a83', 5);
SET IDENTITY_INSERT [Session] OFF;

SET IDENTITY_INSERT [Attempt] ON;
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results) VALUES (1, 1, 1, 1);
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results) VALUES (2, 2, 2, 0);
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results) VALUES (3, 3, 1, 1);
-- Alice's attempts
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results) VALUES (4, 4, 3, 1);
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results) VALUES (5, 5, 4, 0);
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results) VALUES (6, 6, 3, 1);

-- Meer attempts voor Alice (verschillende resultaten)
SET IDENTITY_INSERT [Attempt] ON;
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results) VALUES (14, 12, 10, 1); -- Finished
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results) VALUES (15, 12, 11, 3); -- Flash
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results) VALUES (16, 13, 11, 4); -- OnSight
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results) VALUES (17, 13, 12, 0); -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results) VALUES (18, 14, 12, 2); -- Progress
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results) VALUES (19, 15, 13, 1); -- Finished
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results) VALUES (20, 15, 13, 3); -- Flash
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results) VALUES (9, 9, 7, 1); -- Finished
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results) VALUES (10, 9, 8, 3); -- Flash
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results) VALUES (11, 10, 8, 4); -- OnSight
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results) VALUES (12, 10, 9, 0); -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results) VALUES (13, 11, 9, 2); -- Progress
SET IDENTITY_INSERT [Attempt] OFF;
