USE [master];
GO

IF DB_ID(N'BachFlowerXMLDB') IS NULL
BEGIN
    EXEC(N'CREATE DATABASE [BachFlowerXMLDB]');
END;
GO

USE [BachFlowerXMLDB];
GO

IF OBJECT_ID(N'dbo.DOCTORMASTER', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DOCTORMASTER
    (
        DoctorId bigint NOT NULL,
        DoctorName varchar(max) NOT NULL,
        ConsultingSlot xml NULL,
        Specialization varchar(max) NOT NULL,
        ConsultingDate date NOT NULL,
        IsDeleted bit NULL,
        CONSTRAINT PK_DoctorMaster PRIMARY KEY (DoctorId, ConsultingDate)
    );
END;
GO

IF OBJECT_ID(N'dbo.APPOINTMENTMASTER', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.APPOINTMENTMASTER
    (
        AppointmentId bigint NOT NULL CONSTRAINT PK_AppointmentMaster PRIMARY KEY,
        DoctorsName varchar(max) NOT NULL,
        AppointmentSlot varchar(max) NOT NULL,
        DoctorFees money NOT NULL,
        AppointmentDate date NOT NULL,
        PatientName varchar(max) NULL,
        IsDeleted bit NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.PATIENTMASTER1', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PATIENTMASTER1
    (
        PatientId bigint NOT NULL,
        PatientName varchar(max) NOT NULL,
        ConsultedDate1 date NOT NULL,
        Symptoms varchar(max) NOT NULL,
        Diagnosis varchar(max) NOT NULL,
        SuggestedMedicines varchar(max) NOT NULL,
        IsDeleted bit NULL,
        DoctorsName varchar(max) NULL,
        PatientMedicine1 xml NULL,
        DoctorId int NOT NULL,
        CONSTRAINT PK_PatientMaster1 PRIMARY KEY (PatientId, DoctorId, ConsultedDate1)
    );
END;
GO

IF OBJECT_ID(N'dbo.PATIENTMASTER2', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PATIENTMASTER2
    (
        PatientId bigint NOT NULL,
        PatientName varchar(max) NOT NULL,
        ConsultedDate2 date NOT NULL,
        Symptoms varchar(max) NOT NULL,
        Diagnosis varchar(max) NOT NULL,
        SuggestedMedicines varchar(max) NOT NULL,
        IsDeleted bit NULL,
        DoctorsName varchar(max) NULL,
        PatientMedicine2 xml NULL,
        DoctorId int NOT NULL,
        CONSTRAINT PK_PatientMaster2 PRIMARY KEY (PatientId, DoctorId, ConsultedDate2)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.DOCTORMASTER WHERE DoctorId = 1)
BEGIN
    INSERT dbo.DOCTORMASTER
        (DoctorId, DoctorName, ConsultingSlot, Specialization, ConsultingDate, IsDeleted)
    VALUES
        (1, 'Dr Casey Rowan', N'<Slots><Slot>10:00</Slot><Slot>10:30</Slot></Slots>',
         'Flower remedy demonstration', CAST(GETDATE() AS date), 0);
END;

IF NOT EXISTS (SELECT 1 FROM dbo.APPOINTMENTMASTER WHERE AppointmentId = 1)
BEGIN
    INSERT dbo.APPOINTMENTMASTER
        (AppointmentId, DoctorsName, AppointmentSlot, DoctorFees, AppointmentDate, PatientName, IsDeleted)
    VALUES
        (1, 'Dr Casey Rowan', '10:00', 50.00, CAST(GETDATE() AS date), 'Jamie Quinn', 0);
END;

-- The patient form reads each remedy as a named dosage attribute.
DECLARE @DemoMedicineXml nvarchar(max) = N'<PatientMedicineDetails
    PatientId="1" PatientName="Jamie Quinn" DoctorId="1" DoctorsName="Dr Casey Rowan"
    ConsultedDate1="{date}"
    AGRIMONY="" ASPEN="" BEECH="" CENTAURY="" CERATO="" CHERRYPLUM=""
    CHESTNUTBUD="" CHICORY="" CLEMATIS="" CRABAPPLE="" ELM="" GENTIAN=""
    GORSE="" HEATHER="" HOLLY="" HONEYSUCKLE="" HORNBEAM="" IMPATIENS=""
    LARCH="" MIMULUS="" />';

DECLARE @DemoConsultationDate date = CAST(GETDATE() AS date);

IF NOT EXISTS (SELECT 1 FROM dbo.PATIENTMASTER1 WHERE PatientId = 1)
BEGIN
    INSERT dbo.PATIENTMASTER1
        (PatientId, PatientName, ConsultedDate1, Symptoms, Diagnosis,
         SuggestedMedicines, IsDeleted, DoctorsName, PatientMedicine1, DoctorId)
    VALUES
        (1, 'Jamie Quinn', @DemoConsultationDate, 'Fictional demonstration record',
         'Educational example only', 'Mimulus', 0, 'Dr Casey Rowan',
         REPLACE(@DemoMedicineXml, N'{date}', CONVERT(nvarchar(10), @DemoConsultationDate, 23)), 1);
END;

-- Repair only the original fictional row when rerunning setup on an older database.
DECLARE @LegacyDemoMedicine xml = N'<Medicines><Medicine>Mimulus</Medicine></Medicines>';

UPDATE dbo.PATIENTMASTER1
SET PatientMedicine1 = REPLACE(@DemoMedicineXml, N'{date}', CONVERT(nvarchar(10), ConsultedDate1, 23))
WHERE PatientId = 1 AND DoctorId = 1 AND IsDeleted = 0
  AND CONVERT(varbinary(max), PatientName) = CONVERT(varbinary(max), 'Jamie Quinn')
  AND CONVERT(varbinary(max), Symptoms) = CONVERT(varbinary(max), 'Fictional demonstration record')
  AND CONVERT(varbinary(max), Diagnosis) = CONVERT(varbinary(max), 'Educational example only')
  AND CONVERT(varbinary(max), SuggestedMedicines) = CONVERT(varbinary(max), 'Mimulus')
  AND CONVERT(varbinary(max), DoctorsName) = CONVERT(varbinary(max), 'Dr Casey Rowan')
  AND CONVERT(varbinary(max), CONVERT(nvarchar(max), PatientMedicine1)) =
      CONVERT(varbinary(max), CONVERT(nvarchar(max), @LegacyDemoMedicine));
GO

PRINT 'BachFlowerXMLDB is ready.';
GO
