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

SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.EnrollmentMaster', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.EnrollmentMaster
    (
        EnrollmentId int NOT NULL,
        StudentId int NOT NULL,
        StudentName varchar(255) NULL,
        SubjectCode int NOT NULL,
        SubjectName varchar(255) NULL,
        FacultyId int NOT NULL,
        FacultyName varchar(255) NULL,
        EnrollmentIdDet xml NOT NULL,
        SecuredMarks int NULL,
        TotalMarks int NULL,
        CONSTRAINT PK_EnrollmentMaster PRIMARY KEY (EnrollmentId, StudentId, SubjectCode, FacultyId)
    );
END;
ELSE
BEGIN
    DECLARE @EnrollmentKey sysname, @EnrollmentKeyIndex int;

    SELECT @EnrollmentKey = name, @EnrollmentKeyIndex = unique_index_id
    FROM sys.key_constraints
    WHERE parent_object_id = OBJECT_ID(N'dbo.EnrollmentMaster') AND type = 'PK';

    -- Replace the earlier companion key, which allowed only one row per enrollment.
    IF @EnrollmentKey = N'PK_EnrollmentMaster'
        AND INDEX_COL(N'dbo.EnrollmentMaster', @EnrollmentKeyIndex, 1) = N'EnrollmentId'
        AND INDEX_COL(N'dbo.EnrollmentMaster', @EnrollmentKeyIndex, 2) IS NULL
    BEGIN
        ALTER TABLE dbo.EnrollmentMaster DROP CONSTRAINT PK_EnrollmentMaster;
        SET @EnrollmentKey = NULL;
    END;

    IF @EnrollmentKey IS NULL
    BEGIN
        IF EXISTS
        (
            SELECT 1 FROM dbo.EnrollmentMaster
            GROUP BY EnrollmentId, StudentId, SubjectCode, FacultyId
            HAVING COUNT(*) > 1
        )
        BEGIN
            THROW 50001, 'EnrollmentMaster has duplicate assignments for the same enrollment, student, subject and faculty. Review those rows before rerunning setup.', 1;
        END;

        ALTER TABLE dbo.EnrollmentMaster ADD CONSTRAINT PK_EnrollmentMaster
            PRIMARY KEY (EnrollmentId, StudentId, SubjectCode, FacultyId);
    END
    ELSE IF ISNULL(INDEX_COL(N'dbo.EnrollmentMaster', @EnrollmentKeyIndex, 1), N'') <> N'EnrollmentId'
        OR ISNULL(INDEX_COL(N'dbo.EnrollmentMaster', @EnrollmentKeyIndex, 2), N'') <> N'StudentId'
        OR ISNULL(INDEX_COL(N'dbo.EnrollmentMaster', @EnrollmentKeyIndex, 3), N'') <> N'SubjectCode'
        OR ISNULL(INDEX_COL(N'dbo.EnrollmentMaster', @EnrollmentKeyIndex, 4), N'') <> N'FacultyId'
        OR INDEX_COL(N'dbo.EnrollmentMaster', @EnrollmentKeyIndex, 5) IS NOT NULL
    BEGIN
        THROW 50002, 'EnrollmentMaster has a different primary key. Review that key before rerunning setup.', 1;
    END;
END;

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

DECLARE @SampleEnrollment xml = N'<Student>
  <StudentId>1</StudentId>
  <StudentName>Alex Taylor</StudentName>
  <StudentAge>21</StudentAge>
  <Gender>Other</Gender>
  <DateOfBirth>2005-01-15T00:00:00</DateOfBirth>
  <CourseEnrolled>Computer Science</CourseEnrolled>
  <objStudentEnrollment>
    <Enrollment>
      <StudentId>1</StudentId>
      <StudentName>Alex Taylor</StudentName>
      <EnrollmentId>1</EnrollmentId>
      <objSubCode>
        <SubjectCodeMaster>
          <SubjectCode>101</SubjectCode>
          <SubjectName>Design Patterns</SubjectName>
          <SubjectDescription>Companion-book sample subject</SubjectDescription>
          <MaxMarks>100</MaxMarks>
          <SecuredMarks>82</SecuredMarks>
          <objSubjectFaculty>
            <SubjectFacultyMaster>
              <FacultyId>1</FacultyId>
              <FacultyName>Dr Morgan Lee</FacultyName>
              <Designation>Lecturer</Designation>
              <Department>Computer Science</Department>
              <IsDeleted>false</IsDeleted>
            </SubjectFacultyMaster>
          </objSubjectFaculty>
        </SubjectCodeMaster>
      </objSubCode>
    </Enrollment>
  </objStudentEnrollment>
</Student>';

IF NOT EXISTS (SELECT 1 FROM dbo.EnrollmentMaster WHERE EnrollmentId = 1)
BEGIN
    INSERT dbo.EnrollmentMaster
        (EnrollmentId, StudentId, StudentName, SubjectCode, SubjectName,
         FacultyId, FacultyName, EnrollmentIdDet, SecuredMarks, TotalMarks)
    VALUES
        (1, 1, 'Alex Taylor', 101, 'Design Patterns', 1, 'Dr Morgan Lee',
         @SampleEnrollment, 82, 100);
END;

-- Repair only the unchanged fixture written by the previous companion setup.
UPDATE dbo.EnrollmentMaster
SET EnrollmentIdDet = @SampleEnrollment
WHERE EnrollmentId = 1 AND StudentId = 1 AND SubjectCode = 101 AND FacultyId = 1
    AND StudentName = 'Alex Taylor' AND SubjectName = 'Design Patterns' AND FacultyName = 'Dr Morgan Lee'
    AND SecuredMarks = 82 AND TotalMarks = 100
    AND CONVERT(nvarchar(max), EnrollmentIdDet) =
        N'<Enrollment><StudentId>1</StudentId><SubjectCode>101</SubjectCode></Enrollment>';

COMMIT TRANSACTION;
PRINT 'StudentEnrollment is ready.';
GO
