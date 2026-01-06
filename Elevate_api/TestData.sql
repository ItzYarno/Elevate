-- Set the database context
USE [Desend-backend];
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

-- User: 07e14c59-bf37-4656-88e0-a8f9166c0933 (Alice)
INSERT INTO [UserLocation] (Id, UserId, ClimbLocationId, Main, LastVisited, GradeId) VALUES (4, '07e14c59-bf37-4656-88e0-a8f9166c0933', 3, 1, '2025-01-16', 3); -- Main location
INSERT INTO [UserLocation] (Id, UserId, ClimbLocationId, Main, LastVisited, GradeId) VALUES (5, '07e14c59-bf37-4656-88e0-a8f9166c0933', 4, 0, '2025-01-18', 4);
INSERT INTO [UserLocation] (Id, UserId, ClimbLocationId, Main, LastVisited, GradeId) VALUES (6, '07e14c59-bf37-4656-88e0-a8f9166c0933', 1, 0, '2025-03-02', 1);
INSERT INTO [UserLocation] (Id, UserId, ClimbLocationId, Main, LastVisited, GradeId) VALUES (7, '07e14c59-bf37-4656-88e0-a8f9166c0933', 2, 0, '2025-03-06', 2);
INSERT INTO [UserLocation] (Id, UserId, ClimbLocationId, Main, LastVisited, GradeId) VALUES (8, '07e14c59-bf37-4656-88e0-a8f9166c0933', 5, 0, '2025-02-13', 5);
SET IDENTITY_INSERT [UserLocation] OFF;

SET IDENTITY_INSERT [Route] ON;
-- ClimbLocation 1: Boulder Gym Alpha (Type 0 - Bouldering)
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (1, 1, '2024-12-01', 1, 'Alpha Easy Corner', 10.5, 20.5);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (6, 1, '2024-12-15', 1, 'Alpha Slab', 11.0, 21.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (11, 2, '2025-01-05', 1, 'Alpha Overhang', 30.0, 40.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (16, 3, '2025-01-20', 1, 'Alpha Beast', 35.0, 45.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (17, 1, '2024-11-10', 1, 'Alpha Warmup', 8.0, 18.0);

-- ClimbLocation 2: Lead Gym Beta (Type 1 - Lead Climbing)
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (2, 2, '2024-12-02', 2, 'Beta Starter', 15.0, 25.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (7, 2, '2024-12-20', 2, 'Beta Classic', 16.0, 26.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (12, 3, '2025-01-08', 2, 'Beta Challenge', 31.0, 41.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (18, 4, '2025-01-25', 2, 'Beta Extreme', 40.0, 50.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (19, 2, '2024-11-15', 2, 'Beta Intro', 14.5, 24.5);

-- ClimbLocation 3: Toprope Center Gamma (Type 2 - Rope Climbing)
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (3, 3, '2024-12-03', 3, 'Gamma Tower', 12.0, 22.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (8, 3, '2024-12-25', 3, 'Gamma Pillar', 17.0, 27.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (20, 4, '2025-01-15', 3, 'Gamma Spire', 45.0, 55.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (21, 3, '2024-10-20', 3, 'Gamma Entry', 10.0, 20.0);

-- ClimbLocation 4: Boulder Gym Delta (Type 0 - Bouldering)
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (4, 4, '2024-12-04', 4, 'Delta Power', 13.0, 23.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (9, 4, '2024-12-28', 4, 'Delta Roof', 18.0, 28.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (22, 5, '2025-01-18', 4, 'Delta Monster', 50.0, 60.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (23, 3, '2024-11-05', 4, 'Delta Starter', 12.5, 22.5);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (24, 4, '2025-01-22', 4, 'Delta Crimps', 52.0, 62.0);

-- ClimbLocation 5: Lead Gym Epsilon (Type 1 - Lead Climbing)
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (5, 5, '2024-12-05', 5, 'Epsilon Summit', 14.0, 24.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (10, 5, '2024-12-30', 5, 'Epsilon Peak', 19.0, 29.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (25, 4, '2025-01-12', 5, 'Epsilon Wall', 55.0, 65.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, Name, PosX, PosY) VALUES (26, 5, '2025-01-28', 5, 'Epsilon Crux', 60.0, 70.0);
SET IDENTITY_INSERT [Route] OFF;

SET IDENTITY_INSERT [Project] ON;
-- User 0b1669fa-f127-47a1-9437-c4af3c147d3b Projects
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (1, '2025-01-10', '2025-01-17', 1, '0b1669fa-f127-47a1-9437-c4af3c147d3b', 1);  -- Finished Alpha Easy Corner
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (2, '2025-01-12', NULL, 2, '0b1669fa-f127-47a1-9437-c4af3c147d3b', 6);  -- Progress Alpha Slab
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (3, '2025-01-14', '2025-01-20', 1, '0b1669fa-f127-47a1-9437-c4af3c147d3b', 2);  -- Finished Beta Starter

-- Alice's projects (07e14c59-bf37-4656-88e0-a8f9166c0933)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (4, '2025-01-11', NULL, 2, '07e14c59-bf37-4656-88e0-a8f9166c0933', 3);  -- Progress Gamma Tower
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (5, '2025-01-13', '2025-01-19', 4, '07e14c59-bf37-4656-88e0-a8f9166c0933', 7);  -- OnSight Beta Classic
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (6, '2025-01-15', '2025-01-22', 1, '07e14c59-bf37-4656-88e0-a8f9166c0933', 4);  -- Finished Delta Power
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (7, '2025-02-01', NULL, 2, '07e14c59-bf37-4656-88e0-a8f9166c0933', 8);  -- Progress Gamma Pillar
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (8, '2025-02-05', '2025-02-10', 3, '07e14c59-bf37-4656-88e0-a8f9166c0933', 9);  -- Flash Delta Roof
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (9, '2025-02-12', '2025-02-20', 1, '07e14c59-bf37-4656-88e0-a8f9166c0933', 10);  -- Finished Epsilon Peak
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (10, '2025-03-01', NULL, 2, '07e14c59-bf37-4656-88e0-a8f9166c0933', 1);  -- Progress Alpha Easy Corner
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (11, '2025-03-05', '2025-03-10', 1, '07e14c59-bf37-4656-88e0-a8f9166c0933', 2);  -- Finished Beta Starter
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (12, '2025-03-12', NULL, 2, '07e14c59-bf37-4656-88e0-a8f9166c0933', 12);  -- Progress Beta Challenge
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (13, '2025-03-15', NULL, 0, '07e14c59-bf37-4656-88e0-a8f9166c0933', 22);  -- Fail Delta Monster (moeilijke route)
SET IDENTITY_INSERT [Project] OFF;

SET IDENTITY_INSERT [Session] ON;
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId) VALUES (1, '2025-01-15 10:00', '2025-01-15 12:00', '0b1669fa-f127-47a1-9437-c4af3c147d3b', 1);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId) VALUES (2, '2025-01-17 14:00', '2025-01-17 16:00', '0b1669fa-f127-47a1-9437-c4af3c147d3b', 2);
-- Alice's sessions
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId) VALUES (3, '2025-01-16 14:00', '2025-01-16 16:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 3);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId) VALUES (4, '2025-01-18 15:00', '2025-01-18 17:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 4);

-- Meer sessies voor Alice
SET IDENTITY_INSERT [Session] ON;
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId) VALUES (10, '2025-03-02 10:00', '2025-03-02 12:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 1);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId) VALUES (11, '2025-03-06 14:00', '2025-03-06 16:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 2);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId) VALUES (12, '2025-03-13 15:00', '2025-03-13 17:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 3);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId) VALUES (13, '2025-03-16 15:00', '2025-03-16 17:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 4);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId) VALUES (7, '2025-02-02 10:00', '2025-02-02 12:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 3);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId) VALUES (8, '2025-02-06 14:00', '2025-02-06 16:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 4);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId) VALUES (9, '2025-02-13 15:00', '2025-02-13 17:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 5);
SET IDENTITY_INSERT [Session] OFF;

SET IDENTITY_INSERT [Attempt] ON;
-- Project 1: User 0b1669fa finished Alpha Easy Corner (Results=1=Finished)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber) VALUES (1, 1, 1, 0, 1);  -- Fail eerste poging
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber) VALUES (2, 1, 1, 2, 2);  -- Progress tweede poging
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber) VALUES (3, 1, 2, 1, 3);  -- Finished derde poging (DateFinished: 2025-01-17)

-- Project 2: User 0b1669fa progress on Alpha Slab (Results=2=Progress)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber) VALUES (4, 2, 1, 0, 1);  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber) VALUES (5, 2, 2, 2, 2);  -- Progress (nog bezig)

-- Project 3: User 0b1669fa finished Beta Starter (Results=1=Finished)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber) VALUES (6, 3, 2, 1, 1);  -- Finished eerste keer (DateFinished: 2025-01-20)

-- Project 4: Alice progress on Gamma Tower (Results=2=Progress)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber) VALUES (7, 4, 3, 0, 1);  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber) VALUES (8, 4, 3, 2, 2);  -- Progress

-- Project 5: Alice OnSight Beta Classic (Results=4=OnSight)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber) VALUES (9, 5, 4, 4, 1);  -- OnSight eerste keer! (DateFinished: 2025-01-19)

-- Project 6: Alice finished Delta Power (Results=1=Finished)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber) VALUES (10, 6, 3, 0, 1);  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber) VALUES (11, 6, 4, 2, 2);  -- Progress
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber) VALUES (12, 6, 4, 1, 3);  -- Finished (DateFinished: 2025-01-22)

-- Project 7: Alice progress on Gamma Pillar (Results=2=Progress)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber) VALUES (13, 7, 7, 0, 1);  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber) VALUES (14, 7, 7, 2, 2);  -- Progress

-- Project 8: Alice Flash Delta Roof (Results=3=Flash)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber) VALUES (15, 8, 8, 3, 1);  -- Flash eerste keer! (DateFinished: 2025-02-10)

-- Project 9: Alice finished Epsilon Peak (Results=1=Finished)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber) VALUES (16, 9, 9, 0, 1);  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber) VALUES (17, 9, 9, 0, 2);  -- Fail again
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber) VALUES (18, 9, 9, 2, 3);  -- Progress
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber) VALUES (19, 9, 9, 1, 4);  -- Finished (DateFinished: 2025-02-20)

-- Project 10: Alice progress on Alpha Easy Corner (Results=2=Progress)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber) VALUES (20, 10, 10, 0, 1);  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber) VALUES (21, 10, 10, 2, 2);  -- Progress

-- Project 11: Alice finished Beta Starter (Results=1=Finished)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber) VALUES (22, 11, 11, 2, 1);  -- Progress
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber) VALUES (23, 11, 11, 1, 2);  -- Finished (DateFinished: 2025-03-10)

-- Project 12: Alice progress on Beta Challenge (Results=2=Progress)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber) VALUES (24, 12, 12, 0, 1);  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber) VALUES (25, 12, 12, 0, 2);  -- Fail again
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber) VALUES (26, 12, 12, 2, 3);  -- Progress

-- Project 13: Alice fail on Delta Monster (Results=0=Fail)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber) VALUES (27, 13, 13, 0, 1);  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber) VALUES (28, 13, 13, 0, 2);  -- Fail again (te moeilijk)
SET IDENTITY_INSERT [Attempt] OFF;
