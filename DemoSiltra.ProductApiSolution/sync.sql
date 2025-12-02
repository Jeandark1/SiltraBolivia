IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE TABLE [CargoSharingGroups] (
        [Id] int NOT NULL IDENTITY,
        [GroupCode] nvarchar(max) NULL,
        [RouteDescription] nvarchar(max) NULL,
        [DepartureDatetime] datetime2 NULL,
        [SharingStatus] nvarchar(max) NOT NULL,
        [MaxVehicles] int NULL,
        [CurrentVehicles] int NULL,
        [TotalDistance] decimal(18,2) NULL,
        [EstimatedDuration] decimal(18,2) NULL,
        [CostPerVehicle] decimal(18,2) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DateDeletionAt] datetime2 NULL,
        [UserRegistry] nvarchar(max) NULL,
        [UserModification] nvarchar(max) NULL,
        [UserDeletion] nvarchar(max) NULL,
        [Status] nvarchar(max) NULL,
        CONSTRAINT [PK_CargoSharingGroups] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE TABLE [DataUsers] (
        [Id] int NOT NULL IDENTITY,
        [ExternalUserId] int NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [FSurname] nvarchar(100) NOT NULL,
        [MSurname] nvarchar(100) NOT NULL,
        [Email] nvarchar(255) NULL,
        [Phone] nvarchar(20) NOT NULL,
        [Address] nvarchar(500) NULL,
        [IdentityNumber] nvarchar(50) NOT NULL,
        [DateBirth] datetime2 NULL,
        [Nationality] nvarchar(max) NULL,
        [Position] nvarchar(max) NULL,
        [UserType] nvarchar(max) NOT NULL,
        [GeneralStatus] nvarchar(max) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DateDeletionAt] datetime2 NULL,
        [UserRegistry] nvarchar(max) NULL,
        [UserModification] nvarchar(max) NULL,
        [UserDeletion] nvarchar(max) NULL,
        [Status] nvarchar(max) NULL,
        CONSTRAINT [PK_DataUsers] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE TABLE [BankAccounts] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [BankAccountType] nvarchar(50) NOT NULL,
        [BankName] nvarchar(100) NOT NULL,
        [BankAccountNumber] nvarchar(50) NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DateDeletionAt] datetime2 NULL,
        [UserRegistry] nvarchar(max) NULL,
        [UserModification] nvarchar(max) NULL,
        [UserDeletion] nvarchar(max) NULL,
        [Status] nvarchar(max) NULL,
        CONSTRAINT [PK_BankAccounts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_BankAccounts_DataUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [DataUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE TABLE [DataClients] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [TermsAccepted] bit NOT NULL,
        [PoliticsAccepted] bit NOT NULL,
        [TermsAcceptedDate] datetime2 NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DateDeletionAt] datetime2 NULL,
        [UserRegistry] nvarchar(max) NULL,
        [UserModification] nvarchar(max) NULL,
        [UserDeletion] nvarchar(max) NULL,
        [Status] nvarchar(max) NULL,
        CONSTRAINT [PK_DataClients] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DataClients_DataUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [DataUsers] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE TABLE [DataCompanies] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [CompanyName] nvarchar(200) NOT NULL,
        [ComercialName] nvarchar(200) NULL,
        [NitId] nvarchar(50) NULL,
        [SeprecRegistration] nvarchar(50) NULL,
        [CompanyType] nvarchar(100) NOT NULL,
        [MainActivity] nvarchar(200) NULL,
        [LegalAddress] nvarchar(500) NOT NULL,
        [OperatingCities] nvarchar(300) NULL,
        [OfficePhone] nvarchar(20) NULL,
        [CorporateEmail] nvarchar(255) NULL,
        [Website] nvarchar(255) NULL,
        [VerificationStatus] nvarchar(max) NOT NULL,
        [IsActive] bit NOT NULL,
        [TermsAccepted] bit NOT NULL,
        [PoliticsAccepted] bit NOT NULL,
        [TermsAcceptedDate] datetime2 NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DateDeletionAt] datetime2 NULL,
        [UserRegistry] nvarchar(max) NULL,
        [UserModification] nvarchar(max) NULL,
        [UserDeletion] nvarchar(max) NULL,
        [Status] nvarchar(max) NULL,
        CONSTRAINT [PK_DataCompanies] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DataCompanies_DataUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [DataUsers] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE TABLE [Drivers] (
        [Id] int NOT NULL IDENTITY,
        [DriverType] nvarchar(max) NOT NULL,
        [UserId] int NOT NULL,
        [LicenseNumber] nvarchar(50) NOT NULL,
        [LicenseCategory] nvarchar(10) NOT NULL,
        [LicenseExpiry] datetime2 NULL,
        [TermsAccepted] bit NOT NULL,
        [PoliticsAccepted] bit NOT NULL,
        [TermsAcceptedDate] datetime2 NULL,
        [VerificationStatus] nvarchar(max) NOT NULL,
        [IsActive] bit NOT NULL,
        [EmergencyContactName] nvarchar(100) NULL,
        [EmergencyContactPhone] nvarchar(20) NULL,
        [SalaryPerKm] decimal(10,2) NULL,
        [IsAvailableForSharing] bit NOT NULL,
        [Rating] decimal(3,1) NOT NULL,
        [TotalTrips] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DateDeletionAt] datetime2 NULL,
        [UserRegistry] nvarchar(max) NULL,
        [UserModification] nvarchar(max) NULL,
        [UserDeletion] nvarchar(max) NULL,
        [Status] nvarchar(max) NULL,
        CONSTRAINT [PK_Drivers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Drivers_DataUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [DataUsers] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE TABLE [Histories] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [Action] nvarchar(100) NOT NULL,
        [EntityType] nvarchar(100) NOT NULL,
        [EntityId] int NOT NULL,
        [OldValues] nvarchar(4000) NULL,
        [NewValues] nvarchar(4000) NULL,
        [UserAgent] nvarchar(500) NULL,
        [Timestamp] datetime2 NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DateDeletionAt] datetime2 NULL,
        [UserRegistry] nvarchar(max) NULL,
        [UserModification] nvarchar(max) NULL,
        [UserDeletion] nvarchar(max) NULL,
        [Status] nvarchar(max) NULL,
        CONSTRAINT [PK_Histories] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Histories_DataUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [DataUsers] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE TABLE [Notifications] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [NotificationType] nvarchar(max) NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [Message] nvarchar(1000) NOT NULL,
        [Data] nvarchar(2000) NULL,
        [IsRead] bit NOT NULL,
        [IsPushSent] bit NOT NULL,
        [PushSentAt] datetime2 NULL,
        [Priority] nvarchar(max) NOT NULL,
        [ExpiresAt] datetime2 NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DateDeletionAt] datetime2 NULL,
        [UserRegistry] nvarchar(max) NULL,
        [UserModification] nvarchar(max) NULL,
        [UserDeletion] nvarchar(max) NULL,
        [Status] nvarchar(max) NULL,
        CONSTRAINT [PK_Notifications] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Notifications_DataUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [DataUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE TABLE [Ratings] (
        [Id] int NOT NULL IDENTITY,
        [RaterId] int NOT NULL,
        [RatedId] int NOT NULL,
        [RatingType] nvarchar(max) NOT NULL,
        [ServiceQualityRating] int NULL,
        [PunctualityRating] int NULL,
        [CommunicationRating] int NULL,
        [OverallRating] decimal(18,2) NULL,
        [Comments] nvarchar(1000) NULL,
        [IsPublic] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DateDeletionAt] datetime2 NULL,
        [UserRegistry] nvarchar(max) NULL,
        [UserModification] nvarchar(max) NULL,
        [UserDeletion] nvarchar(max) NULL,
        [Status] nvarchar(max) NULL,
        CONSTRAINT [PK_Ratings] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Ratings_DataUsers_RatedId] FOREIGN KEY ([RatedId]) REFERENCES [DataUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Ratings_DataUsers_RaterId] FOREIGN KEY ([RaterId]) REFERENCES [DataUsers] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE TABLE [CompanyDocuments] (
        [Id] int NOT NULL IDENTITY,
        [CompanyId] int NOT NULL,
        [DocumentType] nvarchar(max) NOT NULL,
        [DocumentName] nvarchar(200) NOT NULL,
        [DocumentDescription] nvarchar(500) NULL,
        [FilePath] nvarchar(500) NULL,
        [MimeType] nvarchar(50) NULL,
        [UploadDate] datetime2 NOT NULL,
        [ExpiryDate] datetime2 NULL,
        [VerifiedAt] datetime2 NULL,
        [VerifiedById] int NULL,
        [VerificationStatus] nvarchar(max) NOT NULL,
        [DocumentStatus] nvarchar(max) NOT NULL,
        [IsActive] bit NOT NULL,
        [IsVerified] bit NOT NULL,
        [RejectionReason] nvarchar(500) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DateDeletionAt] datetime2 NULL,
        [UserRegistry] nvarchar(max) NULL,
        [UserModification] nvarchar(max) NULL,
        [UserDeletion] nvarchar(max) NULL,
        [Status] nvarchar(max) NULL,
        CONSTRAINT [PK_CompanyDocuments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CompanyDocuments_DataCompanies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [DataCompanies] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CompanyDocuments_DataUsers_VerifiedById] FOREIGN KEY ([VerifiedById]) REFERENCES [DataUsers] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE TABLE [CompanyLegalRepresentatives] (
        [Id] int NOT NULL IDENTITY,
        [CompanyId] int NOT NULL,
        [FullName] nvarchar(200) NOT NULL,
        [IdentityNumber] nvarchar(50) NOT NULL,
        [Position] nvarchar(100) NOT NULL,
        [ContactPhone] nvarchar(20) NULL,
        [ContactEmail] nvarchar(255) NULL,
        [IsPrimary] bit NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DateDeletionAt] datetime2 NULL,
        [UserRegistry] nvarchar(max) NULL,
        [UserModification] nvarchar(max) NULL,
        [UserDeletion] nvarchar(max) NULL,
        [Status] nvarchar(max) NULL,
        CONSTRAINT [PK_CompanyLegalRepresentatives] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CompanyLegalRepresentatives_DataCompanies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [DataCompanies] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE TABLE [CompanyUsers] (
        [Id] int NOT NULL IDENTITY,
        [CompanyId] int NOT NULL,
        [UserId] int NOT NULL,
        [Role] nvarchar(50) NOT NULL,
        [DataCompanyId] int NULL,
        [DataUserId] int NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DateDeletionAt] datetime2 NULL,
        [UserRegistry] nvarchar(max) NULL,
        [UserModification] nvarchar(max) NULL,
        [UserDeletion] nvarchar(max) NULL,
        [Status] nvarchar(max) NULL,
        CONSTRAINT [PK_CompanyUsers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CompanyUsers_DataCompanies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [DataCompanies] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_CompanyUsers_DataCompanies_DataCompanyId] FOREIGN KEY ([DataCompanyId]) REFERENCES [DataCompanies] ([Id]),
        CONSTRAINT [FK_CompanyUsers_DataUsers_DataUserId] FOREIGN KEY ([DataUserId]) REFERENCES [DataUsers] ([Id]),
        CONSTRAINT [FK_CompanyUsers_DataUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [DataUsers] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE TABLE [ServiceAgreement] (
        [Id] int NOT NULL IDENTITY,
        [CompanyId] int NOT NULL,
        [AgreementType] nvarchar(max) NOT NULL,
        [ContractTerms] bit NOT NULL,
        [MonthlyFee] decimal(12,2) NULL,
        [DiscountPercentage] decimal(5,2) NULL,
        [ContractStartDate] datetime2 NOT NULL,
        [ContractEndDate] datetime2 NOT NULL,
        [StatusService] nvarchar(max) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DateDeletionAt] datetime2 NULL,
        [UserRegistry] nvarchar(max) NULL,
        [UserModification] nvarchar(max) NULL,
        [UserDeletion] nvarchar(max) NULL,
        [Status] nvarchar(max) NULL,
        CONSTRAINT [PK_ServiceAgreement] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ServiceAgreement_DataCompanies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [DataCompanies] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE TABLE [DriverDocuments] (
        [Id] int NOT NULL IDENTITY,
        [DriverId] int NOT NULL,
        [DocumentType] nvarchar(max) NOT NULL,
        [DocumentName] nvarchar(200) NOT NULL,
        [DocumentDescription] nvarchar(500) NULL,
        [FilePath] nvarchar(500) NOT NULL,
        [MimeType] nvarchar(100) NOT NULL,
        [UploadDate] datetime2 NOT NULL,
        [ExpiryDate] datetime2 NULL,
        [VerifiedAt] datetime2 NULL,
        [VerifiedById] int NULL,
        [VerificationStatus] nvarchar(max) NOT NULL,
        [DocumentStatus] nvarchar(max) NOT NULL,
        [RejectionReason] nvarchar(500) NULL,
        [IsActive] bit NOT NULL,
        [IsVerified] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DateDeletionAt] datetime2 NULL,
        [UserRegistry] nvarchar(max) NULL,
        [UserModification] nvarchar(max) NULL,
        [UserDeletion] nvarchar(max) NULL,
        [Status] nvarchar(max) NULL,
        CONSTRAINT [PK_DriverDocuments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DriverDocuments_DataUsers_VerifiedById] FOREIGN KEY ([VerifiedById]) REFERENCES [DataUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DriverDocuments_Drivers_DriverId] FOREIGN KEY ([DriverId]) REFERENCES [Drivers] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE TABLE [Vehicles] (
        [Id] int NOT NULL IDENTITY,
        [DriverId] int NOT NULL,
        [VehicleType] nvarchar(max) NOT NULL,
        [CharacteristicsVehicle] nvarchar(max) NOT NULL,
        [Brand] nvarchar(50) NOT NULL,
        [Model] nvarchar(50) NOT NULL,
        [Year] int NOT NULL,
        [Color] nvarchar(30) NOT NULL,
        [LicensePlate] nvarchar(20) NULL,
        [ChassisNumber] nvarchar(50) NULL,
        [PassengerCapacity] int NULL,
        [CargoCapacity] decimal(10,2) NULL,
        [CargoVolume] decimal(10,3) NULL,
        [OperationalStatus] nvarchar(max) NOT NULL,
        [VerificationStatus] nvarchar(max) NOT NULL,
        [CurrentLatitude] decimal(9,6) NULL,
        [CurrentLongitude] decimal(9,6) NULL,
        [LastLocationUpdate] datetime2 NULL,
        [EstimatedAvailabilityTime] datetime2 NULL,
        [CurrentRoute] nvarchar(500) NULL,
        [ScheduledDestination] nvarchar(200) NULL,
        [RentalRatePerHour] decimal(10,2) NULL,
        [RentalRatePerKm] decimal(10,2) NULL,
        [IsAvailableForRental] bit NOT NULL,
        [MaintenanceNotes] nvarchar(1000) NULL,
        [LastMaintenanceDate] datetime2 NULL,
        [OwnerType] nvarchar(max) NOT NULL,
        [DriverAssingnment] int NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DateDeletionAt] datetime2 NULL,
        [UserRegistry] nvarchar(max) NULL,
        [UserModification] nvarchar(max) NULL,
        [UserDeletion] nvarchar(max) NULL,
        [Status] nvarchar(max) NULL,
        CONSTRAINT [PK_Vehicles] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Vehicles_Drivers_DriverId] FOREIGN KEY ([DriverId]) REFERENCES [Drivers] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE TABLE [Feedbacks] (
        [Id] int NOT NULL IDENTITY,
        [RatingId] int NOT NULL,
        [FeedbackType] nvarchar(max) NOT NULL,
        [Category] nvarchar(100) NULL,
        [Description] nvarchar(1000) NULL,
        [Severity] nvarchar(50) NULL,
        [StatusFeed] nvarchar(max) NOT NULL,
        [ResolutionNotes] nvarchar(1000) NULL,
        [ResolvedAt] datetime2 NULL,
        [ResolvedBy] int NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DateDeletionAt] datetime2 NULL,
        [UserRegistry] nvarchar(max) NULL,
        [UserModification] nvarchar(max) NULL,
        [UserDeletion] nvarchar(max) NULL,
        [Status] nvarchar(max) NULL,
        CONSTRAINT [PK_Feedbacks] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Feedbacks_DataUsers_ResolvedBy] FOREIGN KEY ([ResolvedBy]) REFERENCES [DataUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Feedbacks_Ratings_RatingId] FOREIGN KEY ([RatingId]) REFERENCES [Ratings] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE TABLE [CargoLoads] (
        [Id] int NOT NULL IDENTITY,
        [VehicleId] int NOT NULL,
        [DriverId] int NOT NULL,
        [SharingGroupId] int NULL,
        [IsShared] bit NOT NULL,
        [CargoType] nvarchar(50) NOT NULL,
        [LoadCode] nvarchar(50) NOT NULL,
        [TotalPrice] decimal(18,2) NULL,
        [PricePerKm] decimal(18,2) NULL,
        [ServiceType] nvarchar(max) NOT NULL,
        [MaxSharingVehicles] int NULL,
        [MaxWeightCapacity] decimal(18,2) NOT NULL,
        [MaxVolumeCapacity] decimal(18,2) NOT NULL,
        [MaxHeightCapacity] decimal(18,2) NOT NULL,
        [MaxWidthCapacity] decimal(18,2) NOT NULL,
        [MaxLengthCapacity] decimal(18,2) NOT NULL,
        [CurrentWeight] decimal(18,2) NOT NULL,
        [CurrentVolume] decimal(18,2) NOT NULL,
        [DeliveryDate] datetime2 NOT NULL,
        [Status_Cargo] nvarchar(max) NOT NULL,
        [ReservationDate] datetime2 NULL,
        [PickupDatetime] datetime2 NULL,
        [EstimatedDuration] int NULL,
        [CancellationReason] nvarchar(500) NULL,
        [CancelledById] int NULL,
        [IsActive] bit NOT NULL,
        [CancelledAt] datetime2 NULL,
        [CompletedAt] datetime2 NULL,
        [ConfirmedAt] datetime2 NULL,
        [CargoSharingGroupId] int NULL,
        [DriverId1] int NULL,
        [VehicleId1] int NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DateDeletionAt] datetime2 NULL,
        [UserRegistry] nvarchar(max) NULL,
        [UserModification] nvarchar(max) NULL,
        [UserDeletion] nvarchar(max) NULL,
        [Status] nvarchar(max) NULL,
        CONSTRAINT [PK_CargoLoads] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CargoLoads_CargoSharingGroups_CargoSharingGroupId] FOREIGN KEY ([CargoSharingGroupId]) REFERENCES [CargoSharingGroups] ([Id]),
        CONSTRAINT [FK_CargoLoads_CargoSharingGroups_SharingGroupId] FOREIGN KEY ([SharingGroupId]) REFERENCES [CargoSharingGroups] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CargoLoads_DataUsers_CancelledById] FOREIGN KEY ([CancelledById]) REFERENCES [DataUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CargoLoads_Drivers_DriverId] FOREIGN KEY ([DriverId]) REFERENCES [Drivers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CargoLoads_Drivers_DriverId1] FOREIGN KEY ([DriverId1]) REFERENCES [Drivers] ([Id]),
        CONSTRAINT [FK_CargoLoads_Vehicles_VehicleId] FOREIGN KEY ([VehicleId]) REFERENCES [Vehicles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_CargoLoads_Vehicles_VehicleId1] FOREIGN KEY ([VehicleId1]) REFERENCES [Vehicles] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE TABLE [VehicleDocuments] (
        [Id] int NOT NULL IDENTITY,
        [VehicleId] int NOT NULL,
        [DocumentType] nvarchar(max) NOT NULL,
        [DocumentName] nvarchar(200) NOT NULL,
        [DocumentDescription] nvarchar(500) NULL,
        [FilePath] nvarchar(500) NOT NULL,
        [MimeType] nvarchar(100) NOT NULL,
        [UploadDate] datetime2 NOT NULL,
        [ExpiryDate] datetime2 NULL,
        [VerifiedAt] datetime2 NULL,
        [VerifiedById] int NULL,
        [VerificationStatus] nvarchar(max) NOT NULL,
        [DocumentStatus] nvarchar(max) NOT NULL,
        [RejectionReason] nvarchar(500) NULL,
        [IsActive] bit NOT NULL,
        [IsVerified] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DateDeletionAt] datetime2 NULL,
        [UserRegistry] nvarchar(max) NULL,
        [UserModification] nvarchar(max) NULL,
        [UserDeletion] nvarchar(max) NULL,
        [Status] nvarchar(max) NULL,
        CONSTRAINT [PK_VehicleDocuments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_VehicleDocuments_DataUsers_VerifiedById] FOREIGN KEY ([VerifiedById]) REFERENCES [DataUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_VehicleDocuments_Vehicles_VehicleId] FOREIGN KEY ([VehicleId]) REFERENCES [Vehicles] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE TABLE [VehicleRental] (
        [Id] int NOT NULL IDENTITY,
        [ClientCompanyId] int NOT NULL,
        [VehicleId] int NOT NULL,
        [DriverId] int NOT NULL,
        [RentalStartDatetime] datetime2 NOT NULL,
        [RentalEndDatetime] datetime2 NOT NULL,
        [HourlyRate] decimal(10,2) NULL,
        [KmRate] decimal(10,2) NULL,
        [EstimatedTotalCost] decimal(12,2) NOT NULL,
        [ActualTotalCost] decimal(12,2) NULL,
        [SecurityDeposit] decimal(12,2) NULL,
        [RentalStatus] nvarchar(max) NOT NULL,
        [RentalTerms] nvarchar(max) NULL,
        [CancellationReason] nvarchar(max) NULL,
        [DataCompanyId] int NULL,
        [DriverId1] int NULL,
        [VehicleId1] int NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DateDeletionAt] datetime2 NULL,
        [UserRegistry] nvarchar(max) NULL,
        [UserModification] nvarchar(max) NULL,
        [UserDeletion] nvarchar(max) NULL,
        [Status] nvarchar(max) NULL,
        CONSTRAINT [PK_VehicleRental] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_VehicleRental_DataCompanies_ClientCompanyId] FOREIGN KEY ([ClientCompanyId]) REFERENCES [DataCompanies] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_VehicleRental_DataCompanies_DataCompanyId] FOREIGN KEY ([DataCompanyId]) REFERENCES [DataCompanies] ([Id]),
        CONSTRAINT [FK_VehicleRental_Drivers_DriverId] FOREIGN KEY ([DriverId]) REFERENCES [Drivers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_VehicleRental_Drivers_DriverId1] FOREIGN KEY ([DriverId1]) REFERENCES [Drivers] ([Id]),
        CONSTRAINT [FK_VehicleRental_Vehicles_VehicleId] FOREIGN KEY ([VehicleId]) REFERENCES [Vehicles] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_VehicleRental_Vehicles_VehicleId1] FOREIGN KEY ([VehicleId1]) REFERENCES [Vehicles] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE TABLE [Conversations] (
        [Id] int NOT NULL IDENTITY,
        [CargoLoadId] int NULL,
        [Participant1Id] int NOT NULL,
        [Participant2Id] int NOT NULL,
        [ConversationType] int NULL,
        [LastMessageAt] datetime2 NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DateDeletionAt] datetime2 NULL,
        [UserRegistry] nvarchar(max) NULL,
        [UserModification] nvarchar(max) NULL,
        [UserDeletion] nvarchar(max) NULL,
        [Status] nvarchar(max) NULL,
        CONSTRAINT [PK_Conversations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Conversations_CargoLoads_CargoLoadId] FOREIGN KEY ([CargoLoadId]) REFERENCES [CargoLoads] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Conversations_DataUsers_Participant1Id] FOREIGN KEY ([Participant1Id]) REFERENCES [DataUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Conversations_DataUsers_Participant2Id] FOREIGN KEY ([Participant2Id]) REFERENCES [DataUsers] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE TABLE [GpsTrackings] (
        [Id] int NOT NULL IDENTITY,
        [VehicleId] int NOT NULL,
        [LoadId] int NOT NULL,
        [UserId] int NULL,
        [Latitude] decimal(9,6) NOT NULL,
        [Longitude] decimal(9,6) NOT NULL,
        [Altitude] decimal(12,6) NULL,
        [Distance] decimal(10,2) NOT NULL,
        [Heading] int NULL,
        [Accuracy] decimal(8,2) NULL,
        [Timestamp] datetime2 NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DateDeletionAt] datetime2 NULL,
        [UserRegistry] nvarchar(max) NULL,
        [UserModification] nvarchar(max) NULL,
        [UserDeletion] nvarchar(max) NULL,
        [Status] nvarchar(max) NULL,
        CONSTRAINT [PK_GpsTrackings] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_GpsTrackings_CargoLoads_LoadId] FOREIGN KEY ([LoadId]) REFERENCES [CargoLoads] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_GpsTrackings_DataUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [DataUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_GpsTrackings_Vehicles_VehicleId] FOREIGN KEY ([VehicleId]) REFERENCES [Vehicles] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE TABLE [PackageLoads] (
        [Id] int NOT NULL IDENTITY,
        [CargoLoadId] int NOT NULL,
        [ClientId] int NOT NULL,
        [PackageCode] nvarchar(50) NOT NULL,
        [OriginAddress] nvarchar(500) NOT NULL,
        [OriginLatitude] decimal(9,6) NOT NULL,
        [OriginLongitude] decimal(9,6) NOT NULL,
        [DestinationLatitudeSuggested] decimal(9,6) NULL,
        [DestinationLongitudeSuggested] decimal(9,6) NULL,
        [DestinationAddressSuggested] nvarchar(500) NULL,
        [DestinationLatitudeFinal] decimal(18,2) NULL,
        [DestinationLongitudeFinal] decimal(18,2) NULL,
        [DestinationAddressFinal] nvarchar(500) NULL,
        [Distance] decimal(10,2) NULL,
        [DistanceFinal] decimal(10,2) NULL,
        [TotalPrice] decimal(18,2) NULL,
        [PricePerKm] decimal(10,2) NULL,
        [SharingGroupId] int NULL,
        [Title] nvarchar(500) NOT NULL,
        [ContentType] nvarchar(max) NOT NULL,
        [Pieces] nvarchar(max) NOT NULL,
        [Isquimical] bit NOT NULL,
        [IsFragile] bit NOT NULL,
        [IsPerishable] bit NOT NULL,
        [IsDangerous] bit NOT NULL,
        [RequiresCooling] bit NOT NULL,
        [IshighValue] bit NOT NULL,
        [Photo] nvarchar(max) NOT NULL,
        [CargoDescription] nvarchar(max) NOT NULL,
        [CargoWeight] decimal(10,2) NULL,
        [CargoVolume] decimal(10,3) NULL,
        [CargoHeight] decimal(18,2) NULL,
        [CargoWidth] decimal(18,2) NULL,
        [CargoLength] decimal(18,2) NULL,
        [CargoValue] decimal(18,2) NULL,
        [PickupDate] datetime2 NULL,
        [DateInit] datetime2 NULL,
        [DeliveryDate] datetime2 NULL,
        [DateFinal] datetime2 NULL,
        [EstimatedDeliveryTime] datetime2 NULL,
        [SpecialInstructions] nvarchar(1000) NULL,
        [Priority] nvarchar(max) NOT NULL,
        [PackStatusProcess] nvarchar(max) NOT NULL,
        [IsPaid] bit NOT NULL,
        [VehicleId] int NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DateDeletionAt] datetime2 NULL,
        [UserRegistry] nvarchar(max) NULL,
        [UserModification] nvarchar(max) NULL,
        [UserDeletion] nvarchar(max) NULL,
        [Status] nvarchar(max) NULL,
        CONSTRAINT [PK_PackageLoads] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PackageLoads_CargoLoads_CargoLoadId] FOREIGN KEY ([CargoLoadId]) REFERENCES [CargoLoads] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_PackageLoads_CargoSharingGroups_SharingGroupId] FOREIGN KEY ([SharingGroupId]) REFERENCES [CargoSharingGroups] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PackageLoads_DataUsers_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [DataUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_PackageLoads_Vehicles_VehicleId] FOREIGN KEY ([VehicleId]) REFERENCES [Vehicles] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE TABLE [RouteOptimization] (
        [Id] int NOT NULL IDENTITY,
        [CargoLoadId] int NULL,
        [Origin] nvarchar(max) NOT NULL,
        [Destination] nvarchar(max) NOT NULL,
        [Route] nvarchar(max) NULL,
        [VehicleId] int NULL,
        [OptimizedRouteJson] nvarchar(max) NULL,
        [TotalDistance] decimal(10,2) NULL,
        [EstimatedDurationMinutes] int NULL,
        [FuelCostEstimate] decimal(10,2) NULL,
        [FuelCostTotal] decimal(10,2) NULL,
        [WaypointsJson] nvarchar(max) NULL,
        [CalculatedAt] datetime2 NOT NULL,
        [CargoLoadId1] int NULL,
        [VehicleId1] int NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DateDeletionAt] datetime2 NULL,
        [UserRegistry] nvarchar(max) NULL,
        [UserModification] nvarchar(max) NULL,
        [UserDeletion] nvarchar(max) NULL,
        [Status] nvarchar(max) NULL,
        CONSTRAINT [PK_RouteOptimization] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RouteOptimization_CargoLoads_CargoLoadId] FOREIGN KEY ([CargoLoadId]) REFERENCES [CargoLoads] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_RouteOptimization_CargoLoads_CargoLoadId1] FOREIGN KEY ([CargoLoadId1]) REFERENCES [CargoLoads] ([Id]),
        CONSTRAINT [FK_RouteOptimization_Vehicles_VehicleId] FOREIGN KEY ([VehicleId]) REFERENCES [Vehicles] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_RouteOptimization_Vehicles_VehicleId1] FOREIGN KEY ([VehicleId1]) REFERENCES [Vehicles] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE TABLE [Messages] (
        [Id] int NOT NULL IDENTITY,
        [ConversationId] int NOT NULL,
        [SenderId] int NOT NULL,
        [Content] nvarchar(2000) NOT NULL,
        [FilePath] nvarchar(500) NULL,
        [FileSize] int NULL,
        [MimeType] nvarchar(100) NULL,
        [IsRead] bit NOT NULL,
        [ReadAt] datetime2 NULL,
        [IsEdited] bit NOT NULL,
        [EditedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAt] datetime2 NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DateDeletionAt] datetime2 NULL,
        [UserRegistry] nvarchar(max) NULL,
        [UserModification] nvarchar(max) NULL,
        [UserDeletion] nvarchar(max) NULL,
        [Status] nvarchar(max) NULL,
        CONSTRAINT [PK_Messages] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Messages_Conversations_ConversationId] FOREIGN KEY ([ConversationId]) REFERENCES [Conversations] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Messages_DataUsers_SenderId] FOREIGN KEY ([SenderId]) REFERENCES [DataUsers] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE TABLE [Transactions] (
        [Id] int NOT NULL IDENTITY,
        [PackageLoadId] int NOT NULL,
        [PayerId] int NOT NULL,
        [PayeeId] int NOT NULL,
        [ImageQr] nvarchar(500) NULL,
        [TransactionCode] nvarchar(50) NOT NULL,
        [TransactionType] nvarchar(max) NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [Currency] nvarchar(10) NOT NULL,
        [CommissionAmount] decimal(18,2) NULL,
        [NetAmount] decimal(18,2) NULL,
        [StatusTransaction] nvarchar(max) NOT NULL,
        [StatusPaid] bit NOT NULL,
        [PaymentGateway] nvarchar(50) NOT NULL,
        [ProcessedAt] datetime2 NULL,
        [Description] nvarchar(500) NOT NULL,
        [Metadata] nvarchar(2000) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DateDeletionAt] datetime2 NULL,
        [UserRegistry] nvarchar(max) NULL,
        [UserModification] nvarchar(max) NULL,
        [UserDeletion] nvarchar(max) NULL,
        [Status] nvarchar(max) NULL,
        CONSTRAINT [PK_Transactions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Transactions_DataUsers_PayeeId] FOREIGN KEY ([PayeeId]) REFERENCES [DataUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Transactions_DataUsers_PayerId] FOREIGN KEY ([PayerId]) REFERENCES [DataUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Transactions_PackageLoads_PackageLoadId] FOREIGN KEY ([PackageLoadId]) REFERENCES [PackageLoads] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE TABLE [Invoices] (
        [Id] int NOT NULL IDENTITY,
        [PackageLoadId] int NOT NULL,
        [TransactionId] int NOT NULL,
        [ClientId] int NOT NULL,
        [InvoiceNumber] nvarchar(50) NOT NULL,
        [InvoiceDate] datetime2 NOT NULL,
        [DueDate] datetime2 NOT NULL,
        [Subtotal] decimal(18,2) NULL,
        [TaxAmount] decimal(18,2) NULL,
        [DiscountAmount] decimal(18,2) NULL,
        [TotalAmount] decimal(18,2) NULL,
        [Currency] nvarchar(10) NULL,
        [StatusInvoice] nvarchar(20) NOT NULL,
        [ElectronicInvoiceCode] nvarchar(100) NULL,
        [InvoiceFilePath] nvarchar(500) NULL,
        [InvoiceType] nvarchar(30) NOT NULL,
        [ServiceAgreementId] int NULL,
        [VehicleRentalId] int NULL,
        [ServiceAgreementId1] int NULL,
        [VehicleRentalId1] int NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [DateDeletionAt] datetime2 NULL,
        [UserRegistry] nvarchar(max) NULL,
        [UserModification] nvarchar(max) NULL,
        [UserDeletion] nvarchar(max) NULL,
        [Status] nvarchar(max) NULL,
        CONSTRAINT [PK_Invoices] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Invoices_DataUsers_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [DataUsers] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Invoices_PackageLoads_PackageLoadId] FOREIGN KEY ([PackageLoadId]) REFERENCES [PackageLoads] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Invoices_ServiceAgreement_ServiceAgreementId] FOREIGN KEY ([ServiceAgreementId]) REFERENCES [ServiceAgreement] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Invoices_ServiceAgreement_ServiceAgreementId1] FOREIGN KEY ([ServiceAgreementId1]) REFERENCES [ServiceAgreement] ([Id]),
        CONSTRAINT [FK_Invoices_Transactions_TransactionId] FOREIGN KEY ([TransactionId]) REFERENCES [Transactions] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Invoices_VehicleRental_VehicleRentalId] FOREIGN KEY ([VehicleRentalId]) REFERENCES [VehicleRental] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Invoices_VehicleRental_VehicleRentalId1] FOREIGN KEY ([VehicleRentalId1]) REFERENCES [VehicleRental] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_BankAccounts_UserId] ON [BankAccounts] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_CargoLoads_CancelledById] ON [CargoLoads] ([CancelledById]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_CargoLoads_CargoSharingGroupId] ON [CargoLoads] ([CargoSharingGroupId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_CargoLoads_DriverId] ON [CargoLoads] ([DriverId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_CargoLoads_DriverId1] ON [CargoLoads] ([DriverId1]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE UNIQUE INDEX [IX_CargoLoads_LoadCode] ON [CargoLoads] ([LoadCode]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_CargoLoads_SharingGroupId] ON [CargoLoads] ([SharingGroupId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_CargoLoads_VehicleId] ON [CargoLoads] ([VehicleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_CargoLoads_VehicleId1] ON [CargoLoads] ([VehicleId1]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_CompanyDocuments_CompanyId] ON [CompanyDocuments] ([CompanyId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_CompanyDocuments_VerifiedById] ON [CompanyDocuments] ([VerifiedById]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_CompanyLegalRepresentatives_CompanyId] ON [CompanyLegalRepresentatives] ([CompanyId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE UNIQUE INDEX [IX_CompanyUsers_CompanyId_UserId] ON [CompanyUsers] ([CompanyId], [UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_CompanyUsers_DataCompanyId] ON [CompanyUsers] ([DataCompanyId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_CompanyUsers_DataUserId] ON [CompanyUsers] ([DataUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_CompanyUsers_UserId] ON [CompanyUsers] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Conversations_CargoLoadId] ON [Conversations] ([CargoLoadId]) WHERE [CargoLoadId] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_Conversations_Participant1Id] ON [Conversations] ([Participant1Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_Conversations_Participant2Id] ON [Conversations] ([Participant2Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE UNIQUE INDEX [IX_DataClients_UserId] ON [DataClients] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE UNIQUE INDEX [IX_DataCompanies_UserId] ON [DataCompanies] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE UNIQUE INDEX [IX_DataUsers_ExternalUserId] ON [DataUsers] ([ExternalUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_DriverDocuments_DriverId] ON [DriverDocuments] ([DriverId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_DriverDocuments_VerifiedById] ON [DriverDocuments] ([VerifiedById]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Drivers_LicenseNumber] ON [Drivers] ([LicenseNumber]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Drivers_UserId] ON [Drivers] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Feedbacks_RatingId] ON [Feedbacks] ([RatingId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_Feedbacks_ResolvedBy] ON [Feedbacks] ([ResolvedBy]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_GpsTrackings_LoadId] ON [GpsTrackings] ([LoadId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_GpsTrackings_UserId] ON [GpsTrackings] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_GpsTrackings_VehicleId] ON [GpsTrackings] ([VehicleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_Histories_UserId] ON [Histories] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_Invoices_ClientId] ON [Invoices] ([ClientId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Invoices_InvoiceNumber] ON [Invoices] ([InvoiceNumber]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_Invoices_PackageLoadId] ON [Invoices] ([PackageLoadId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_Invoices_ServiceAgreementId] ON [Invoices] ([ServiceAgreementId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_Invoices_ServiceAgreementId1] ON [Invoices] ([ServiceAgreementId1]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_Invoices_TransactionId] ON [Invoices] ([TransactionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_Invoices_VehicleRentalId] ON [Invoices] ([VehicleRentalId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_Invoices_VehicleRentalId1] ON [Invoices] ([VehicleRentalId1]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_Messages_ConversationId] ON [Messages] ([ConversationId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_Messages_SenderId] ON [Messages] ([SenderId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_Notifications_UserId] ON [Notifications] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_PackageLoads_CargoLoadId] ON [PackageLoads] ([CargoLoadId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_PackageLoads_ClientId] ON [PackageLoads] ([ClientId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE UNIQUE INDEX [IX_PackageLoads_PackageCode] ON [PackageLoads] ([PackageCode]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_PackageLoads_SharingGroupId] ON [PackageLoads] ([SharingGroupId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_PackageLoads_VehicleId] ON [PackageLoads] ([VehicleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_Ratings_RatedId] ON [Ratings] ([RatedId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_Ratings_RaterId] ON [Ratings] ([RaterId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_RouteOptimization_CargoLoadId] ON [RouteOptimization] ([CargoLoadId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_RouteOptimization_CargoLoadId1] ON [RouteOptimization] ([CargoLoadId1]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_RouteOptimization_VehicleId] ON [RouteOptimization] ([VehicleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_RouteOptimization_VehicleId1] ON [RouteOptimization] ([VehicleId1]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_ServiceAgreement_CompanyId] ON [ServiceAgreement] ([CompanyId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_Transactions_PackageLoadId] ON [Transactions] ([PackageLoadId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_Transactions_PayeeId] ON [Transactions] ([PayeeId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_Transactions_PayerId] ON [Transactions] ([PayerId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Transactions_TransactionCode] ON [Transactions] ([TransactionCode]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_VehicleDocuments_VehicleId] ON [VehicleDocuments] ([VehicleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_VehicleDocuments_VerifiedById] ON [VehicleDocuments] ([VerifiedById]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_VehicleRental_ClientCompanyId] ON [VehicleRental] ([ClientCompanyId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_VehicleRental_DataCompanyId] ON [VehicleRental] ([DataCompanyId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_VehicleRental_DriverId] ON [VehicleRental] ([DriverId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_VehicleRental_DriverId1] ON [VehicleRental] ([DriverId1]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_VehicleRental_VehicleId] ON [VehicleRental] ([VehicleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_VehicleRental_VehicleId1] ON [VehicleRental] ([VehicleId1]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Vehicles_ChassisNumber] ON [Vehicles] ([ChassisNumber]) WHERE [ChassisNumber] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    CREATE INDEX [IX_Vehicles_DriverId] ON [Vehicles] ([DriverId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Vehicles_LicensePlate] ON [Vehicles] ([LicensePlate]) WHERE [LicensePlate] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251015170608_SyncExistingDatabase'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251015170608_SyncExistingDatabase', N'8.0.8');
END;
GO

COMMIT;
GO

