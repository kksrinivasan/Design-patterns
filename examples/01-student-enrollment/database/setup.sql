USE [master];
GO

IF DB_ID(N'StudentEnrollment') IS NULL
BEGIN
    EXEC(N'CREATE DATABASE [StudentEnrollment]');
END;
GO

USE [StudentEnrollment];
GO

IF OBJECT_ID(N'dbo.SubjectFacultyMaster', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SubjectFacultyMaster
    (
        FacultyId int NOT NULL CONSTRAINT PK_SubjectFacultyMaster PRIMARY KEY,
        FacultyName varchar(max) NULL,
        Department varchar(max) NULL,
        Designation varchar(max) NULL,
        IsDeleted bit NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.StudentMaster', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.StudentMaster
    (
        StudentId int NOT NULL CONSTRAINT PK_StudentMaster PRIMARY KEY,
        StudentAge int NOT NULL,
        StudentName varchar(max) NOT NULL,
        Gender varchar(max) NOT NULL,
        DateOfBirth date NOT NULL,
        CourseEnrolled varchar(max) NOT NULL,
        IsDeleted bit NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.SubjectCodeMaster', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SubjectCodeMaster
    (
        SubjectCode int NOT NULL CONSTRAINT PK_SubjectCodeMaster PRIMARY KEY,
        SubjectName varchar(max) NOT NULL,
        SubjectDescription varchar(max) NULL,
        FacultyId int NULL,
        FacultyName varchar(max) NULL,
        CONSTRAINT FK_SubjectCode_Faculty FOREIGN KEY (FacultyId)
            REFERENCES dbo.SubjectFacultyMaster (FacultyId)
    );
END;
GO

IF OBJECT_ID(N'dbo.EnrollmentMaster', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.EnrollmentMaster
    (
        EnrollmentId int NOT NULL CONSTRAINT PK_EnrollmentMaster PRIMARY KEY,
        StudentId int NOT NULL,
        StudentName varchar(255) NULL,
        SubjectCode int NOT NULL,
        SubjectName varchar(255) NULL,
        FacultyId int NOT NULL,
        FacultyName varchar(255) NULL,
        EnrollmentIdDet xml NOT NULL,
        SecuredMarks int NULL,
        TotalMarks int NULL
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.SubjectFacultyMaster WHERE FacultyId = 1)
BEGIN
    INSERT dbo.SubjectFacultyMaster
        (FacultyId, FacultyName, Department, Designation, IsDeleted)
    VALUES
        (1, 'Dr Morgan Lee', 'Computer Science', 'Lecturer', 0);
END;

IF NOT EXISTS (SELECT 1 FROM dbo.StudentMaster WHERE StudentId = 1)
BEGIN
    INSERT dbo.StudentMaster
        (StudentId, StudentAge, StudentName, Gender, DateOfBirth, CourseEnrolled, IsDeleted)
    VALUES
        (1, 21, 'Alex Taylor', 'Other', '2005-01-15', 'Computer Science', 0);
END;

IF NOT EXISTS (SELECT 1 FROM dbo.SubjectCodeMaster WHERE SubjectCode = 101)
BEGIN
    INSERT dbo.SubjectCodeMaster
        (SubjectCode, SubjectName, SubjectDescription, FacultyId, FacultyName)
    VALUES
        (101, 'Design Patterns', 'Companion-book sample subject', 1, 'Dr Morgan Lee');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.EnrollmentMaster WHERE EnrollmentId = 1)
BEGIN
    INSERT dbo.EnrollmentMaster
        (EnrollmentId, StudentId, StudentName, SubjectCode, SubjectName,
         FacultyId, FacultyName, EnrollmentIdDet, SecuredMarks, TotalMarks)
    VALUES
        (1, 1, 'Alex Taylor', 101, 'Design Patterns', 1, 'Dr Morgan Lee',
         N'<Enrollment><StudentId>1</StudentId><SubjectCode>101</SubjectCode></Enrollment>',
         82, 100);
END;
GO

PRINT 'StudentEnrollment is ready.';
GO
