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
INSERT INTO [ClimbLocation] (Id, Name, Address, Type, Url) VALUES (1, 'Boulder Gym Alpha', '123 Boulder St', 0, 'https://desendblob.blob.core.windows.net/plategrond/Map%206.png');
INSERT INTO [ClimbLocation] (Id, Name, Address, Type, Url) VALUES (2, 'Lead Gym Beta', '456 Lead Ave', 1, 'https://desendblob.blob.core.windows.net/plategrond/Map%202.png');
INSERT INTO [ClimbLocation] (Id, Name, Address, Type, Url) VALUES (3, 'Toprope Center Gamma', '789 Toprope Rd', 2, 'https://desendblob.blob.core.windows.net/plategrond/Map%203.png');
INSERT INTO [ClimbLocation] (Id, Name, Address, Type, Url) VALUES (4, 'Boulder Gym Delta', '321 Delta St', 0, 'https://desendblob.blob.core.windows.net/plategrond/Map%204.png');
INSERT INTO [ClimbLocation] (Id, Name, Address, Type, Url) VALUES (5, 'Lead Gym Epsilon', '654 Epsilon Ave', 1, 'https://desendblob.blob.core.windows.net/plategrond/Map%205.png');
SET IDENTITY_INSERT [ClimbLocation] OFF;

SET IDENTITY_INSERT [Grade] ON;
-- Extra gebruiker: Charlie
-- UserId: 'c1a2b3c4-d5e6-7890-abcd-ef1234567890'
INSERT INTO [Grade] (Id, Name, Color) VALUES (1, '6A', 'Green');
INSERT INTO [Grade] (Id, Name, Color) VALUES (2, '7B', 'Red');
INSERT INTO [Grade] (Id, Name, Color) VALUES (3, '5C', 'Blue');
INSERT INTO [Grade] (Id, Name, Color) VALUES (4, '8A', 'Yellow');
INSERT INTO [Grade] (Id, Name, Color) VALUES (5, '6C+', 'Purple');
INSERT INTO [Grade] (Id, Name, Color) VALUES (6, '6B', 'Orange');
INSERT INTO [Grade] (Id, Name, Color) VALUES (7, '7A', 'Pink');
INSERT INTO [Grade] (Id, Name, Color) VALUES (8, '7C', 'Black');
INSERT INTO [Grade] (Id, Name, Color) VALUES (9, '5A', 'White');
INSERT INTO [Grade] (Id, Name, Color) VALUES (10, '8B', 'Brown');
SET IDENTITY_INSERT [Grade] OFF;

-- User_Locaties data (elke user heeft relaties met ClimbLocations, slechts 1 Main per user)
SET IDENTITY_INSERT [UserLocation] ON;
INSERT INTO [UserLocation] (Id, UserId, ClimbLocationId, Main, LastVisited, GradeId) VALUES (1, '0b1669fa-f127-47a1-9437-c4af3c147d3b', 1, 1, '2025-01-15', 1); -- Main location
INSERT INTO [UserLocation] (Id, UserId, ClimbLocationId, Main, LastVisited, GradeId) VALUES (2, '0b1669fa-f127-47a1-9437-c4af3c147d3b', 2, 0, '2025-01-17', 2);

-- User: 07e14c59-bf37-4656-88e0-a8f9166c0933 (Alice)
INSERT INTO [UserLocation] (Id, UserId, ClimbLocationId, Main, LastVisited, GradeId) VALUES (4, '07e14c59-bf37-4656-88e0-a8f9166c0933', 3, 1, '2025-01-16', 3); -- Main location
INSERT INTO [UserLocation] (Id, UserId, ClimbLocationId, Main, LastVisited, GradeId) VALUES (5, '07e14c59-bf37-4656-88e0-a8f9166c0933', 4, 0, '2025-01-18', 4);
INSERT INTO [UserLocation] (Id, UserId, ClimbLocationId, Main, LastVisited, GradeId) VALUES (6, '07e14c59-bf37-4656-88e0-a8f9166c0933', 1, 0, '2025-03-02', 1);
INSERT INTO [UserLocation] (Id, UserId, ClimbLocationId, Main, LastVisited, GradeId) VALUES (7, '07e14c59-bf37-4656-88e0-a8f9166c0933', 2, 0, '2025-03-06', 2);
INSERT INTO [UserLocation] (Id, UserId, ClimbLocationId, Main, LastVisited, GradeId) VALUES (8, '07e14c59-bf37-4656-88e0-a8f9166c0933', 5, 0, '2025-02-13', 5);
SET IDENTITY_INSERT [UserLocation] OFF;

SET IDENTITY_INSERT [Route] ON;
-- ClimbLocation 1: Boulder Gym Alpha (Type 0 - Bouldering)
-- AngelType: 0=Slab, 1=Verticaal, 2=Overhang, 3=Roof
-- TechnicalStyle: 0=Technisch, 1=Kracht, 2=Uithoudingvermogen
-- MovementType: 0=Balans, 1=Crimpy, 2=Sloper
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (1, 1, '2024-12-01', 1, 0, 0, 0, 'Alpha Easy Corner', 10.5, 20.5);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (6, 1, '2024-12-15', 1, 0, 0, 0, 'Alpha Slab', 11.0, 21.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (11, 2, '2025-01-05', 1, 2, 1, 1, 'Alpha Overhang', 30.0, 40.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (16, 3, '2025-01-20', 1, 3, 1, 2, 'Alpha Beast', 35.0, 45.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (17, 1, '2024-11-10', 1, 0, 2, 0, 'Alpha Warmup', 8.0, 18.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (27, 6, '2025-01-30', 1, 1, 0, 1, 'Alpha Vertical', 40.0, 50.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (28, 7, '2025-02-01', 1, 2, 1, 2, 'Alpha Power', 42.0, 52.0);

-- ClimbLocation 2: Lead Gym Beta (Type 1 - Lead Climbing)
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (2, 2, '2024-12-02', 2, 1, 0, 1, 'Beta Starter', 15.0, 25.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (7, 2, '2024-12-20', 2, 1, 2, 1, 'Beta Classic', 16.0, 26.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (12, 3, '2025-01-08', 2, 2, 1, 2, 'Beta Challenge', 31.0, 41.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (18, 4, '2025-01-25', 2, 2, 1, 2, 'Beta Extreme', 40.0, 50.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (19, 2, '2024-11-15', 2, 0, 0, 1, 'Beta Intro', 14.5, 24.5);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (29, 7, '2025-02-05', 2, 2, 1, 1, 'Beta Crimps', 45.0, 55.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (30, 8, '2025-02-10', 2, 3, 1, 2, 'Beta Roof Monster', 48.0, 58.0);

-- ClimbLocation 3: Toprope Center Gamma (Type 2 - Rope Climbing)
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (3, 3, '2024-12-03', 3, 1, 2, 0, 'Gamma Tower', 12.0, 22.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (8, 3, '2024-12-25', 3, 1, 0, 1, 'Gamma Pillar', 17.0, 27.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (20, 4, '2025-01-15', 3, 2, 1, 2, 'Gamma Spire', 45.0, 55.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (21, 3, '2024-10-20', 3, 0, 0, 0, 'Gamma Entry', 10.0, 20.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (31, 6, '2025-02-15', 3, 1, 0, 1, 'Gamma Wall', 50.0, 60.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (32, 9, '2025-02-20', 3, 0, 0, 0, 'Gamma Easy', 8.0, 18.0);

-- ClimbLocation 4: Boulder Gym Delta (Type 0 - Bouldering)
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (4, 4, '2024-12-04', 4, 2, 1, 1, 'Delta Power', 13.0, 23.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (9, 4, '2024-12-28', 4, 3, 1, 2, 'Delta Roof', 18.0, 28.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (22, 5, '2025-01-18', 4, 2, 1, 2, 'Delta Monster', 50.0, 60.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (23, 3, '2024-11-05', 4, 1, 0, 1, 'Delta Starter', 12.5, 22.5);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (24, 4, '2025-01-22', 4, 1, 0, 1, 'Delta Crimps', 52.0, 62.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (33, 7, '2025-02-25', 4, 2, 1, 2, 'Delta Overhang Beast', 55.0, 65.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (34, 6, '2025-03-01', 4, 0, 0, 0, 'Delta Slab Special', 58.0, 68.0);

-- ClimbLocation 5: Lead Gym Epsilon (Type 1 - Lead Climbing)
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (5, 5, '2024-12-05', 5, 2, 2, 2, 'Epsilon Summit', 14.0, 24.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (10, 5, '2024-12-30', 5, 2, 1, 2, 'Epsilon Peak', 19.0, 29.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (25, 4, '2025-01-12', 5, 1, 2, 1, 'Epsilon Wall', 55.0, 65.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (26, 5, '2025-01-28', 5, 2, 1, 2, 'Epsilon Crux', 60.0, 70.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (35, 8, '2025-03-05', 5, 3, 1, 2, 'Epsilon Roof Challenge', 65.0, 75.0);
INSERT INTO [Route] (Id, GradeId, CreateAt, ClimbLocationId, AngelType, TechnicalStyle, MovementType, Name, PosX, PosY) VALUES (36, 10, '2025-03-10', 5, 3, 1, 2, 'Epsilon Ultimate', 70.0, 80.0);
SET IDENTITY_INSERT [Route] OFF;

SET IDENTITY_INSERT [Project] ON;
-- User 0b1669fa-f127-47a1-9437-c4af3c147d3b Projects
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (1, '2025-01-10', '2025-01-17', 1, '0b1669fa-f127-47a1-9437-c4af3c147d3b', 1);  -- Finished Alpha Easy Corner
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (2, '2025-01-12', NULL, 2, '0b1669fa-f127-47a1-9437-c4af3c147d3b', 6);  -- Progress Alpha Slab
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (3, '2025-01-14', '2025-01-20', 1, '0b1669fa-f127-47a1-9437-c4af3c147d3b', 2);  -- Finished Beta Starter

-- Alice's projects (07e14c59-bf37-4656-88e0-a8f9166c0933) - uitgebreid met veel meer projects!
-- Results: 0=Fail, 1=Finished, 2=Progress, 3=Flash, 4=OnSight

-- Januari 2025 - Begin van Alice's klimreis
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (4, '2025-01-11', NULL, 2, '07e14c59-bf37-4656-88e0-a8f9166c0933', 3);  -- Progress Gamma Tower (5C)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (5, '2025-01-13', '2025-01-19', 4, '07e14c59-bf37-4656-88e0-a8f9166c0933', 7);  -- OnSight Beta Classic (7B)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (6, '2025-01-15', '2025-01-22', 1, '07e14c59-bf37-4656-88e0-a8f9166c0933', 4);  -- Finished Delta Power (8A)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (7, '2025-02-01', NULL, 2, '07e14c59-bf37-4656-88e0-a8f9166c0933', 8);  -- Progress Gamma Pillar (5C)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (8, '2025-02-05', '2025-02-10', 3, '07e14c59-bf37-4656-88e0-a8f9166c0933', 9);  -- Flash Delta Roof (8A)

-- Februari 2025 - Alice wordt sterker
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (9, '2025-02-12', '2025-02-20', 1, '07e14c59-bf37-4656-88e0-a8f9166c0933', 10);  -- Finished Epsilon Peak (6C+)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (10, '2025-03-01', NULL, 2, '07e14c59-bf37-4656-88e0-a8f9166c0933', 1);  -- Progress Alpha Easy Corner (6A)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (11, '2025-03-05', '2025-03-10', 1, '07e14c59-bf37-4656-88e0-a8f9166c0933', 2);  -- Finished Beta Starter (7B)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (12, '2025-03-12', NULL, 2, '07e14c59-bf37-4656-88e0-a8f9166c0933', 12);  -- Progress Beta Challenge (5C)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (13, '2025-03-15', NULL, 0, '07e14c59-bf37-4656-88e0-a8f9166c0933', 22);  -- Fail Delta Monster (6C+) - moeilijke route

-- Maart 2025 - Alice probeert uitdagende routes
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (14, '2025-03-18', '2025-03-25', 1, '07e14c59-bf37-4656-88e0-a8f9166c0933', 17);  -- Finished Alpha Warmup (6A)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (15, '2025-03-20', '2025-03-22', 3, '07e14c59-bf37-4656-88e0-a8f9166c0933', 21);  -- Flash Gamma Entry (5C)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (16, '2025-03-23', NULL, 2, '07e14c59-bf37-4656-88e0-a8f9166c0933', 18);  -- Progress Beta Extreme (8A)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (17, '2025-03-26', '2025-04-02', 1, '07e14c59-bf37-4656-88e0-a8f9166c0933', 23);  -- Finished Delta Starter (5C)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (18, '2025-03-28', '2025-03-29', 4, '07e14c59-bf37-4656-88e0-a8f9166c0933', 32);  -- OnSight Gamma Easy (5A)

-- April 2025 - Alice focus op technische routes
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (19, '2025-04-01', NULL, 2, '07e14c59-bf37-4656-88e0-a8f9166c0933', 27);  -- Progress Alpha Vertical (6B)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (20, '2025-04-05', '2025-04-12', 1, '07e14c59-bf37-4656-88e0-a8f9166c0933', 24);  -- Finished Delta Crimps (8A)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (21, '2025-04-08', '2025-04-10', 3, '07e14c59-bf37-4656-88e0-a8f9166c0933', 31);  -- Flash Gamma Wall (6B)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (22, '2025-04-15', NULL, 2, '07e14c59-bf37-4656-88e0-a8f9166c0933', 28);  -- Progress Alpha Power (7A)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (23, '2025-04-18', '2025-04-25', 1, '07e14c59-bf37-4656-88e0-a8f9166c0933', 19);  -- Finished Beta Intro (7B)

-- Mei 2025 - Alice tackelt overhang routes
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (24, '2025-05-01', '2025-05-08', 1, '07e14c59-bf37-4656-88e0-a8f9166c0933', 11);  -- Finished Alpha Overhang (7B)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (25, '2025-05-05', NULL, 2, '07e14c59-bf37-4656-88e0-a8f9166c0933', 29);  -- Progress Beta Crimps (7A)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (26, '2025-05-10', '2025-05-15', 1, '07e14c59-bf37-4656-88e0-a8f9166c0933', 34);  -- Finished Delta Slab Special (6B)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (27, '2025-05-12', NULL, 0, '07e14c59-bf37-4656-88e0-a8f9166c0933', 30);  -- Fail Beta Roof Monster (7C) - te moeilijk
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (28, '2025-05-18', '2025-05-20', 3, '07e14c59-bf37-4656-88e0-a8f9166c0933', 25);  -- Flash Epsilon Wall (8A)

-- Juni 2025 - Alice werkt aan endurance
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (29, '2025-06-01', '2025-06-10', 1, '07e14c59-bf37-4656-88e0-a8f9166c0933', 5);  -- Finished Epsilon Summit (6C+)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (30, '2025-06-05', NULL, 2, '07e14c59-bf37-4656-88e0-a8f9166c0933', 33);  -- Progress Delta Overhang Beast (7A)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (31, '2025-06-12', '2025-06-18', 1, '07e14c59-bf37-4656-88e0-a8f9166c0933', 20);  -- Finished Gamma Spire (8A)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (32, '2025-06-15', '2025-06-17', 4, '07e14c59-bf37-4656-88e0-a8f9166c0933', 6);  -- OnSight Alpha Slab (6A)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (33, '2025-06-20', NULL, 2, '07e14c59-bf37-4656-88e0-a8f9166c0933', 26);  -- Progress Epsilon Crux (6C+)

-- Juli 2025 - Alice gaat voor moeilijke projecten
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (34, '2025-07-01', NULL, 2, '07e14c59-bf37-4656-88e0-a8f9166c0933', 35);  -- Progress Epsilon Roof Challenge (7C)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (35, '2025-07-05', '2025-07-12', 1, '07e14c59-bf37-4656-88e0-a8f9166c0933', 16);  -- Finished Alpha Beast (5C)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (36, '2025-07-10', NULL, 0, '07e14c59-bf37-4656-88e0-a8f9166c0933', 36);  -- Fail Epsilon Ultimate (8B) - te zwaar
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (37, '2025-07-15', '2025-07-22', 1, '07e14c59-bf37-4656-88e0-a8f9166c0933', 27);  -- Finished Alpha Vertical (6B)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (38, '2025-07-20', '2025-07-25', 3, '07e14c59-bf37-4656-88e0-a8f9166c0933', 28);  -- Flash Alpha Power (7A)

-- Augustus 2025 - Alice's sterkste maand
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (39, '2025-08-01', '2025-08-08', 1, '07e14c59-bf37-4656-88e0-a8f9166c0933', 29);  -- Finished Beta Crimps (7A)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (40, '2025-08-05', '2025-08-12', 1, '07e14c59-bf37-4656-88e0-a8f9166c0933', 33);  -- Finished Delta Overhang Beast (7A)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (41, '2025-08-10', '2025-08-15', 3, '07e14c59-bf37-4656-88e0-a8f9166c0933', 18);  -- Flash Beta Extreme (8A)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (42, '2025-08-15', '2025-08-20', 1, '07e14c59-bf37-4656-88e0-a8f9166c0933', 26);  -- Finished Epsilon Crux (6C+)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (43, '2025-08-22', '2025-08-28', 1, '07e14c59-bf37-4656-88e0-a8f9166c0933', 22);  -- Finished Delta Monster (6C+) - eindelijk!

-- September 2025 - Alice doet nu advanced routes
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (44, '2025-09-01', '2025-09-10', 1, '07e14c59-bf37-4656-88e0-a8f9166c0933', 30);  -- Finished Beta Roof Monster (7C)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (45, '2025-09-05', NULL, 2, '07e14c59-bf37-4656-88e0-a8f9166c0933', 36);  -- Progress Epsilon Ultimate (8B) - tweede poging
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (46, '2025-09-12', '2025-09-18', 1, '07e14c59-bf37-4656-88e0-a8f9166c0933', 35);  -- Finished Epsilon Roof Challenge (7C)
INSERT INTO [Project] (Id, DateStarted, DateFinished, Results, UserId, RouteId) VALUES (47, '2025-09-20', '2025-09-22', 4, '07e14c59-bf37-4656-88e0-a8f9166c0933', 12);  -- OnSight Beta Challenge (5C) - eindelijk!
SET IDENTITY_INSERT [Project] OFF;

SET IDENTITY_INSERT [Session] ON;
-- User 0b1669fa sessions
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (1, '2025-01-15 10:00', '2025-01-15 12:00', '0b1669fa-f127-47a1-9437-c4af3c147d3b', 1, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (2, '2025-01-17 14:00', '2025-01-17 16:00', '0b1669fa-f127-47a1-9437-c4af3c147d3b', 2, 0);

-- Alice's sessions (07e14c59-bf37-4656-88e0-a8f9166c0933) - uitgebreid!
-- Januari - Maart 2025
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (3, '2025-01-16 14:00', '2025-01-16 16:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 3, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (4, '2025-01-18 15:00', '2025-01-18 17:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 4, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (7, '2025-02-02 10:00', '2025-02-02 12:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 3, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (8, '2025-02-06 14:00', '2025-02-06 16:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 4, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (9, '2025-02-13 15:00', '2025-02-13 17:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 5, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (10, '2025-03-02 10:00', '2025-03-02 12:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 1, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (11, '2025-03-06 14:00', '2025-03-06 16:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 2, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (12, '2025-03-13 15:00', '2025-03-13 17:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 3, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (13, '2025-03-16 15:00', '2025-03-16 17:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 4, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (14, '2025-03-20 10:00', '2025-03-20 12:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 3, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (15, '2025-03-25 14:00', '2025-03-25 16:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 1, 0);

-- April - Juni 2025
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (16, '2025-04-02 10:00', '2025-04-02 13:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 4, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (17, '2025-04-08 14:00', '2025-04-08 17:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 3, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (18, '2025-04-12 09:00', '2025-04-12 12:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 4, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (19, '2025-04-18 15:00', '2025-04-18 18:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 2, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (20, '2025-04-25 10:00', '2025-04-25 13:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 1, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (21, '2025-05-05 14:00', '2025-05-05 17:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 2, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (22, '2025-05-10 10:00', '2025-05-10 13:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 4, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (23, '2025-05-15 15:00', '2025-05-15 18:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 5, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (24, '2025-05-20 09:00', '2025-05-20 12:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 5, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (25, '2025-06-01 10:00', '2025-06-01 14:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 5, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (26, '2025-06-10 14:00', '2025-06-10 17:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 4, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (27, '2025-06-15 10:00', '2025-06-15 13:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 1, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (28, '2025-06-20 15:00', '2025-06-20 18:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 5, 0);

-- Juli - September 2025
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (29, '2025-07-05 10:00', '2025-07-05 14:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 1, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (30, '2025-07-12 14:00', '2025-07-12 18:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 1, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (31, '2025-07-18 09:00', '2025-07-18 13:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 5, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (32, '2025-07-22 15:00', '2025-07-22 19:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 1, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (33, '2025-08-01 10:00', '2025-08-01 14:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 2, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (34, '2025-08-08 14:00', '2025-08-08 18:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 4, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (35, '2025-08-12 10:00', '2025-08-12 14:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 2, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (36, '2025-08-20 15:00', '2025-08-20 19:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 5, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (37, '2025-08-28 09:00', '2025-08-28 13:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 4, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (38, '2025-09-05 10:00', '2025-09-05 14:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 2, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (39, '2025-09-10 14:00', '2025-09-10 18:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 2, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (40, '2025-09-18 10:00', '2025-09-18 15:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 5, 0);
INSERT INTO [Session] (Id, StartSession, EndSession, UserId, ClimbLocationId, IsActive) VALUES (41, '2025-09-22 14:00', '2025-09-22 17:00', '07e14c59-bf37-4656-88e0-a8f9166c0933', 2, 0);
SET IDENTITY_INSERT [Session] OFF;

SET IDENTITY_INSERT [Attempt] ON;
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (1, 1, 1, 0, 1, '2026-01-11T10:00:00');  -- Fail eerste poging
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (2, 1, 1, 2, 2, '2026-01-11T10:10:00');  -- Progress tweede poging
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (3, 1, 2, 1, 3, '2026-01-11T10:20:00');  -- Finished derde poging (DateFinished: 2025-01-17)

INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (4, 2, 1, 0, 1, '2026-01-11T10:30:00');  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (5, 2, 2, 2, 2, '2026-01-11T10:40:00');  -- Progress (nog bezig)

INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (6, 3, 2, 1, 1, '2026-01-11T10:50:00');  -- Finished eerste keer (DateFinished: 2025-01-20)

INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (7, 4, 3, 0, 1, '2026-01-11T11:00:00');  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (8, 4, 3, 2, 2, '2026-01-11T11:10:00');  -- Progress

INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (9, 5, 4, 4, 1, '2026-01-11T11:20:00');  -- OnSight eerste keer!

INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (10, 6, 3, 0, 1, '2026-01-11T11:30:00');  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (11, 6, 4, 2, 2, '2026-01-11T11:40:00');  -- Progress
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (12, 6, 4, 1, 3, '2026-01-11T11:50:00');  -- Finished

INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (13, 7, 7, 0, 1, '2026-01-11T12:00:00');  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (14, 7, 7, 2, 2, '2026-01-11T12:10:00');  -- Progress

INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (15, 8, 8, 3, 1, '2026-01-11T12:20:00');  -- Flash eerste keer!

INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (16, 9, 9, 0, 1, '2026-01-11T12:30:00');  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (17, 9, 9, 0, 2, '2026-01-11T12:40:00');  -- Fail again
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (18, 9, 9, 2, 3, '2026-01-11T12:50:00');  -- Progress
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (19, 9, 9, 1, 4, '2026-01-11T13:00:00');  -- Finished

INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (20, 10, 10, 0, 1, '2026-01-11T13:10:00');  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (21, 10, 10, 2, 2, '2026-01-11T13:20:00');  -- Progress

INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (22, 11, 11, 2, 1, '2026-01-11T13:30:00');  -- Progress
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (23, 11, 11, 1, 2, '2026-01-11T13:40:00');  -- Finished

-- Project 12: Alice progress on Beta Challenge (Results=2=Progress)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (24, 12, 12, 0, 1, '2026-01-11T17:00:00');  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (25, 12, 12, 0, 2, '2026-01-11T17:10:00');  -- Fail again
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (26, 12, 12, 2, 3, '2026-01-11T17:20:00');  -- Progress

-- Project 13: Alice fail on Delta Monster (Results=0=Fail)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (27, 13, 13, 0, 1, '2026-01-11T17:30:00');  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (28, 13, 13, 0, 2, '2026-01-11T17:40:00');  -- Fail again (te moeilijk)

-- Project 14: Alice finished Alpha Warmup (Results=1=Finished)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (29, 14, 15, 0, 1, '2026-01-11T17:50:00');  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (30, 14, 15, 2, 2, '2026-01-11T18:00:00');  -- Progress
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (31, 14, 15, 1, 3, '2026-01-11T18:10:00');  -- Finished

-- Project 15: Alice Flash Gamma Entry (Results=3=Flash)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (32, 15, 14, 3, 1, '2026-01-11T18:20:00');  -- Flash!

-- Project 16: Alice progress on Beta Extreme (Results=2=Progress)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (33, 16, 11, 0, 1, '2026-01-11T18:30:00');  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (34, 16, 19, 2, 2, '2026-01-11T18:40:00');  -- Progress

-- Project 17: Alice finished Delta Starter (Results=1=Finished)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (35, 17, 16, 0, 1, '2026-01-11T18:50:00');  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (36, 17, 16, 1, 2, '2026-01-11T19:00:00');  -- Finished

-- Project 18: Alice OnSight Gamma Easy (Results=4=OnSight)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (37, 18, 14, 4, 1, '2026-01-11T19:10:00');  -- OnSight!

-- Project 19: Alice progress on Alpha Vertical (Results=2=Progress)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (38, 19, 20, 0, 1, '2026-01-11T19:20:00');  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (39, 19, 20, 2, 2, '2026-01-11T19:30:00');  -- Progress

-- Project 20: Alice finished Delta Crimps (Results=1=Finished)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (40, 20, 18, 0, 1, '2026-01-11T19:40:00');  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (41, 20, 18, 2, 2, '2026-01-11T19:50:00');  -- Progress
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (42, 20, 18, 1, 3, '2026-01-11T20:00:00');  -- Finished

-- Project 21: Alice Flash Gamma Wall (Results=3=Flash)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (43, 21, 17, 3, 1, '2026-01-11T20:10:00');  -- Flash!

-- Project 22: Alice progress on Alpha Power (Results=2=Progress)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (44, 22, 20, 0, 1, '2026-01-11T20:20:00');  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (45, 22, 29, 2, 2, '2026-01-11T20:30:00');  -- Progress

-- Project 23: Alice finished Beta Intro (Results=1=Finished)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (46, 23, 19, 2, 1, '2026-01-11T20:40:00');  -- Progress
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (47, 23, 19, 1, 2, '2026-01-11T20:50:00');  -- Finished

-- Project 24: Alice finished Alpha Overhang (Results=1=Finished)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (48, 24, 20, 0, 1, '2026-01-11T21:00:00');  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (49, 24, 20, 2, 2, '2026-01-11T21:10:00');  -- Progress
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (50, 24, 20, 1, 3, '2026-01-11T21:20:00');  -- Finished

-- Project 25: Alice progress on Beta Crimps (Results=2=Progress)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (51, 25, 21, 0, 1, '2026-01-11T21:30:00');  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (52, 25, 21, 2, 2, '2026-01-11T21:40:00');  -- Progress

-- Project 26: Alice finished Delta Slab Special (Results=1=Finished)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (53, 26, 22, 2, 1, '2026-01-11T21:50:00');  -- Progress
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (54, 26, 22, 1, 2, '2026-01-11T22:00:00');  -- Finished

-- Project 27: Alice fail on Beta Roof Monster (Results=0=Fail)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (55, 27, 21, 0, 1, '2026-01-11T22:10:00');  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (56, 27, 21, 0, 2, '2026-01-11T22:20:00');  -- Fail (te moeilijk)

-- Project 28: Alice Flash Epsilon Wall (Results=3=Flash)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (57, 28, 24, 3, 1, '2026-01-11T22:30:00');  -- Flash!

-- Project 29: Alice finished Epsilon Summit (Results=1=Finished)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (58, 29, 25, 0, 1, '2026-01-11T22:40:00');  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (59, 29, 25, 2, 2, '2026-01-11T22:50:00');  -- Progress
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (60, 29, 25, 2, 3, '2026-01-11T23:00:00');  -- Progress
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (61, 29, 25, 1, 4, '2026-01-11T23:10:00');  -- Finished

-- Project 30: Alice progress on Delta Overhang Beast (Results=2=Progress)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (62, 30, 26, 0, 1, '2026-01-11T23:20:00');  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (63, 30, 26, 2, 2, '2026-01-11T23:30:00');  -- Progress

-- Project 31: Alice finished Gamma Spire (Results=1=Finished)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (64, 31, 17, 0, 1, '2026-01-11T23:40:00');  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (65, 31, 17, 2, 2, '2026-01-11T23:50:00');  -- Progress
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (66, 31, 17, 1, 3, '2026-01-12T00:00:00');  -- Finished

-- Project 32: Alice OnSight Alpha Slab (Results=4=OnSight)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (67, 32, 27, 4, 1, '2026-01-12T00:10:00');  -- OnSight!

-- Project 33: Alice progress on Epsilon Crux (Results=2=Progress)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (68, 33, 28, 0, 1, '2026-01-12T00:20:00');  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (69, 33, 28, 2, 2, '2026-01-12T00:30:00');  -- Progress

-- Project 34: Alice progress on Epsilon Roof Challenge (Results=2=Progress)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (70, 34, 40, 0, 1, '2026-01-12T00:40:00');  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (71, 34, 40, 0, 2, '2026-01-12T00:50:00');  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (72, 34, 40, 2, 3, '2026-01-12T01:00:00');  -- Progress

-- Project 35: Alice finished Alpha Beast (Results=1=Finished)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (73, 35, 29, 0, 1, '2026-01-12T01:10:00');  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (74, 35, 29, 2, 2, '2026-01-12T01:20:00');  -- Progress
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (75, 35, 29, 1, 3, '2026-01-12T01:30:00');  -- Finished

-- Project 36: Alice fail on Epsilon Ultimate (Results=0=Fail)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (76, 36, 31, 0, 1, '2026-01-12T01:40:00');  -- Fail (te zwaar)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (77, 36, 31, 0, 2, '2026-01-12T01:50:00');  -- Fail

-- Project 37: Alice finished Alpha Vertical (Results=1=Finished)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (78, 37, 30, 0, 1, '2026-01-12T02:00:00');  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (79, 37, 30, 2, 2, '2026-01-12T02:10:00');  -- Progress
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (80, 37, 32, 1, 3, '2026-01-12T02:20:00');  -- Finished

-- Project 38: Alice Flash Alpha Power (Results=3=Flash)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (81, 38, 32, 3, 1, '2026-01-12T02:30:00');  -- Flash!

-- Project 39: Alice finished Beta Crimps (Results=1=Finished)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (82, 39, 33, 0, 1, '2026-01-12T02:40:00');  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (83, 39, 33, 2, 2, '2026-01-12T02:50:00');  -- Progress
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (84, 39, 33, 1, 3, '2026-01-12T03:00:00');  -- Finished

-- Project 40: Alice finished Delta Overhang Beast (Results=1=Finished)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (85, 40, 34, 2, 1, '2026-01-12T03:10:00');  -- Progress
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (86, 40, 34, 1, 2, '2026-01-12T03:20:00');  -- Finished

-- Project 41: Alice Flash Beta Extreme (Results=3=Flash)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (87, 41, 35, 3, 1, '2026-01-12T03:30:00');  -- Flash!

-- Project 42: Alice finished Epsilon Crux (Results=1=Finished)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (88, 42, 36, 2, 1, '2026-01-12T03:40:00');  -- Progress
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (89, 42, 36, 1, 2, '2026-01-12T03:50:00');  -- Finished

-- Project 43: Alice finished Delta Monster (Results=1=Finished) - eindelijk!
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (90, 43, 37, 0, 1, '2026-01-12T04:00:00');  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (91, 43, 37, 2, 2, '2026-01-12T04:10:00');  -- Progress
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (92, 43, 37, 2, 3, '2026-01-12T04:20:00');  -- Progress
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (93, 43, 37, 1, 4, '2026-01-12T04:30:00');  -- Finished

-- Project 44: Alice finished Beta Roof Monster (Results=1=Finished)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (94, 44, 38, 0, 1, '2026-01-12T04:40:00');  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (95, 44, 39, 2, 2, '2026-01-12T04:50:00');  -- Progress
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (96, 44, 39, 1, 3, '2026-01-12T05:00:00');  -- Finished

-- Project 45: Alice progress on Epsilon Ultimate (Results=2=Progress) - tweede poging
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (97, 45, 38, 0, 1, '2026-01-12T05:10:00');  -- Fail
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (98, 45, 40, 2, 2, '2026-01-12T05:20:00');  -- Progress

-- Project 46: Alice finished Epsilon Roof Challenge (Results=1=Finished)
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (99, 46, 40, 2, 1, '2026-01-12T05:30:00');  -- Progress
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (100, 46, 40, 1, 2, '2026-01-12T05:40:00');  -- Finished

-- Project 47: Alice OnSight Beta Challenge (Results=4=OnSight) - eindelijk!
INSERT INTO [Attempt] (Id, ProjectId, SessionId, Results, AttemptNumber, AttemptDate) VALUES (101, 47, 41, 4, 1, '2026-01-12T05:50:00');  -- OnSight!
SET IDENTITY_INSERT [Attempt] OFF;

