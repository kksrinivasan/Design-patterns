USE [master];
GO

IF DB_ID(N'ShakthiJothidam') IS NULL
BEGIN
    EXEC(N'CREATE DATABASE [ShakthiJothidam]');
END;
GO

USE [ShakthiJothidam];
GO

IF OBJECT_ID(N'dbo.CustomerMaster', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CustomerMaster
    (
        CustomerId varchar(50) NOT NULL CONSTRAINT PK_CustomerMaster PRIMARY KEY,
        CustomerName varchar(50) NOT NULL,
        EnableDisableCustomer bit NOT NULL,
        EnableDateOfBirth bit NOT NULL,
        ApplicationNo varchar(50) NULL,
        DateOfRegistration date NOT NULL,
        Gender varchar(50) NOT NULL,
        Address varchar(max) NOT NULL,
        MobileNo varchar(50) NOT NULL,
        BirthDate date NOT NULL,
        MarriageDate date NOT NULL,
        HourOfBirth varchar(50) NOT NULL,
        MinOfBirth varchar(50) NOT NULL,
        AMOrPM varchar(50) NOT NULL,
        TimeOfBirth time(7) NOT NULL,
        PlaceOfBirth varchar(50) NOT NULL,
        MarriedOrUnmarried varchar(50) NOT NULL,
        FatherName varchar(50) NOT NULL,
        HusbandName varchar(50) NOT NULL,
        MotherName varchar(50) NOT NULL,
        Rasi varchar(50) NOT NULL,
        Star varchar(50) NOT NULL,
        Padam varchar(50) NOT NULL,
        Lagnam varchar(50) NOT NULL,
        CurrentDasa varchar(50) NOT NULL,
        EmailAddress varchar(50) NOT NULL,
        Note varchar(max) NOT NULL,
        PlaceOfConsultation varchar(50) NOT NULL,
        DasaBalancePlanet varchar(50) NOT NULL,
        DasaBalanceYear varchar(50) NOT NULL,
        DasaBalanceMonth varchar(50) NOT NULL,
        DasaBalanceDays varchar(50) NOT NULL,
        ScannedCopyPath varchar(max) NULL,
        CustomerIdGenerated bigint NOT NULL CONSTRAINT UQ_CustomerIdGenerated UNIQUE
    );
END;
GO

IF OBJECT_ID(N'dbo.CustomerEnquiryComboMaster', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CustomerEnquiryComboMaster
    (
        CustomerEnquiryClassification varchar(50) NOT NULL
            CONSTRAINT PK_CustomerEnquiryComboMaster PRIMARY KEY
    );
END;
GO

IF OBJECT_ID(N'dbo.CustomerEnquiryMaster', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CustomerEnquiryMaster
    (
        CustomerId varchar(50) NOT NULL,
        EnquiryId varchar(50) NOT NULL,
        DateOfConsultaion date NOT NULL,
        HourOfConsultation varchar(50) NOT NULL,
        MinOfConsultation varchar(50) NOT NULL,
        AMOrPM varchar(50) NOT NULL,
        TimeOfConsultation time(7) NOT NULL,
        EnquiryClassification varchar(50) NOT NULL,
        RemediesPrescribed varchar(max) NOT NULL,
        OtherComments varchar(max) NOT NULL,
        EnquiryIdGenerated bigint NOT NULL CONSTRAINT UQ_EnquiryIdGenerated UNIQUE,
        CONSTRAINT PK_CustomerEnquiryMaster PRIMARY KEY (CustomerId, EnquiryId),
        CONSTRAINT FK_CustomerEnquiry_Customer FOREIGN KEY (CustomerId)
            REFERENCES dbo.CustomerMaster (CustomerId)
    );
END;
GO

IF OBJECT_ID(N'dbo.RasiMaster', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RasiMaster
    (
        CustomerId varchar(50) NOT NULL,
        HouseNo int NOT NULL,
        Suriyan bit NOT NULL CONSTRAINT DF_Rasi_Suriyan DEFAULT 0,
        Budhan bit NOT NULL CONSTRAINT DF_Rasi_Budhan DEFAULT 0,
        Sukiran bit NOT NULL CONSTRAINT DF_Rasi_Sukiran DEFAULT 0,
        Chandiran bit NOT NULL CONSTRAINT DF_Rasi_Chandiran DEFAULT 0,
        Chevvai bit NOT NULL CONSTRAINT DF_Rasi_Chevvai DEFAULT 0,
        Guru bit NOT NULL CONSTRAINT DF_Rasi_Guru DEFAULT 0,
        Sani bit NOT NULL CONSTRAINT DF_Rasi_Sani DEFAULT 0,
        Rahu bit NOT NULL CONSTRAINT DF_Rasi_Rahu DEFAULT 0,
        Ketu bit NOT NULL CONSTRAINT DF_Rasi_Ketu DEFAULT 0,
        Lagnam bit NOT NULL CONSTRAINT DF_Rasi_Lagnam DEFAULT 0,
        CONSTRAINT PK_RasiMaster PRIMARY KEY (CustomerId, HouseNo),
        CONSTRAINT FK_Rasi_Customer FOREIGN KEY (CustomerId) REFERENCES dbo.CustomerMaster (CustomerId)
    );
END;
GO

IF OBJECT_ID(N'dbo.NavamsamMaster', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.NavamsamMaster
    (
        CustomerId varchar(50) NOT NULL,
        HouseNo int NOT NULL,
        Suriyan bit NOT NULL CONSTRAINT DF_Navamsam_Suriyan DEFAULT 0,
        Budhan bit NOT NULL CONSTRAINT DF_Navamsam_Budhan DEFAULT 0,
        Sukiran bit NOT NULL CONSTRAINT DF_Navamsam_Sukiran DEFAULT 0,
        Chandiran bit NOT NULL CONSTRAINT DF_Navamsam_Chandiran DEFAULT 0,
        Chevvai bit NOT NULL CONSTRAINT DF_Navamsam_Chevvai DEFAULT 0,
        Guru bit NOT NULL CONSTRAINT DF_Navamsam_Guru DEFAULT 0,
        Sani bit NOT NULL CONSTRAINT DF_Navamsam_Sani DEFAULT 0,
        Rahu bit NOT NULL CONSTRAINT DF_Navamsam_Rahu DEFAULT 0,
        Ketu bit NOT NULL CONSTRAINT DF_Navamsam_Ketu DEFAULT 0,
        Lagnam bit NOT NULL CONSTRAINT DF_Navamsam_Lagnam DEFAULT 0,
        CONSTRAINT PK_NavamsamMaster PRIMARY KEY (CustomerId, HouseNo),
        CONSTRAINT FK_Navamsam_Customer FOREIGN KEY (CustomerId) REFERENCES dbo.CustomerMaster (CustomerId)
    );
END;
GO

IF OBJECT_ID(N'dbo.PalmChartMaster', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PalmChartMaster
    (
        CustomerId varchar(50) NOT NULL CONSTRAINT PK_PalmChartMaster PRIMARY KEY,
        Suriyan varchar(50) NOT NULL,
        Budhan varchar(50) NOT NULL,
        Sukiran varchar(50) NOT NULL,
        Chandiran varchar(50) NOT NULL,
        Chevvai varchar(50) NOT NULL,
        Guru varchar(50) NOT NULL,
        Sani varchar(50) NOT NULL,
        Rahu varchar(50) NOT NULL,
        Ketu varchar(50) NOT NULL,
        CONSTRAINT FK_PalmChart_Customer FOREIGN KEY (CustomerId) REFERENCES dbo.CustomerMaster (CustomerId)
    );
END;
GO

IF OBJECT_ID(N'dbo.SMSMessageMaster', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SMSMessageMaster
    (
        SMSId varchar(50) NOT NULL CONSTRAINT PK_SMSMessageMaster PRIMARY KEY,
        CustomerId varchar(50) NOT NULL,
        MobileNo varchar(50) NOT NULL,
        SMSMessage varchar(max) NOT NULL,
        SMSIdGenerated bigint NOT NULL CONSTRAINT UQ_SMSIdGenerated UNIQUE,
        CONSTRAINT FK_SMS_Customer FOREIGN KEY (CustomerId) REFERENCES dbo.CustomerMaster (CustomerId)
    );
END;
GO

IF OBJECT_ID(N'dbo.StaffMaster', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.StaffMaster
    (
        StaffId varchar(50) NOT NULL CONSTRAINT PK_StaffMaster PRIMARY KEY,
        StaffIdGenerated bigint NOT NULL CONSTRAINT UQ_StaffIdGenerated UNIQUE,
        StaffName varchar(max) NOT NULL,
        FatherOrSpouseName varchar(max) NULL,
        Address varchar(max) NULL,
        MobileNo varchar(50) NULL,
        PhoneNo varchar(50) NULL,
        StaffNo varchar(50) NULL CONSTRAINT UQ_StaffNo UNIQUE,
        Status varchar(50) NULL,
        EmailId varchar(50) NULL,
        DateOfJoin date NULL,
        DateOfLeaving date NULL,
        LoginId varchar(50) NULL,
        LoginPassword varchar(100) NULL
    );
END;
ELSE IF COL_LENGTH(N'dbo.StaffMaster', N'LoginPassword') < 100
BEGIN
    ALTER TABLE dbo.StaffMaster ALTER COLUMN LoginPassword varchar(100) NULL;
END;
GO

IF OBJECT_ID(N'dbo.MultiUserLoginTracker', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MultiUserLoginTracker
    (
        UserId varchar(50) NOT NULL CONSTRAINT PK_MultiUserLoginTracker PRIMARY KEY,
        IsLoggedIn bit NOT NULL CONSTRAINT DF_MultiUserLoginTracker_IsLoggedIn DEFAULT 0
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.CustomerEnquiryComboMaster WHERE CustomerEnquiryClassification = 'General')
    INSERT dbo.CustomerEnquiryComboMaster VALUES ('General');
IF NOT EXISTS (SELECT 1 FROM dbo.CustomerEnquiryComboMaster WHERE CustomerEnquiryClassification = 'Career')
    INSERT dbo.CustomerEnquiryComboMaster VALUES ('Career');
IF NOT EXISTS (SELECT 1 FROM dbo.CustomerEnquiryComboMaster WHERE CustomerEnquiryClassification = 'Family')
    INSERT dbo.CustomerEnquiryComboMaster VALUES ('Family');

IF NOT EXISTS (SELECT 1 FROM dbo.StaffMaster WHERE LoginId = 'admin')
BEGIN
    INSERT dbo.StaffMaster
        (StaffId, StaffIdGenerated, StaffName, FatherOrSpouseName, Address,
         MobileNo, PhoneNo, StaffNo, Status, EmailId, DateOfJoin, DateOfLeaving,
         LoginId, LoginPassword)
    VALUES
        ('STAFF-001', 1, 'Companion Administrator', NULL, 'Fictional local account',
         NULL, NULL, '001', 'Active', 'admin@example.invalid', CAST(GETDATE() AS date),
         NULL, 'admin', '$2b$12$s7RcrulayYEbG3Sle/cWw.NR8LpYmuR5bnOXuER0wj2ZLf3SeVAD2');
END;

UPDATE dbo.StaffMaster
SET LoginPassword = '$2b$12$s7RcrulayYEbG3Sle/cWw.NR8LpYmuR5bnOXuER0wj2ZLf3SeVAD2'
WHERE LoginId = 'admin' AND LoginPassword = 'Ramana123';

IF NOT EXISTS (SELECT 1 FROM dbo.MultiUserLoginTracker WHERE UserId = '001')
    INSERT dbo.MultiUserLoginTracker (UserId, IsLoggedIn) VALUES ('001', 0);
GO

PRINT 'ShakthiJothidam is ready. Demo login: admin / Ramana123';
GO
