/* StudentManagement_ADO - schema (SQL Server)
   Run in SSMS: connect to your server, open this file, press Execute.
   Reconstructed from the SQL used by the ADO.NET repositories. */
IF DB_ID('StudentManagement_ADO') IS NULL
    CREATE DATABASE StudentManagement_ADO;
GO
USE StudentManagement_ADO;
GO

CREATE TABLE Users (
    UserId             INT IDENTITY(1,1) PRIMARY KEY,
    Name               NVARCHAR(100)  NOT NULL,
    DOB                DATE           NOT NULL,
    Email              NVARCHAR(150)  NOT NULL CONSTRAINT UQ_Users_Email UNIQUE,
    PasswordHash       NVARCHAR(200)  NOT NULL,          -- BCrypt hash, never plain text
    Role               NVARCHAR(20)   NOT NULL CONSTRAINT CK_Users_Role CHECK (Role IN ('Admin','Teacher','Student')),
    MustChangePassword BIT            NOT NULL CONSTRAINT DF_Users_MustChange DEFAULT 0
);

CREATE TABLE Students (
    StudentId      INT IDENTITY(1,1) PRIMARY KEY,
    UserId         INT           NOT NULL CONSTRAINT UQ_Students_User UNIQUE
                                 CONSTRAINT FK_Students_Users REFERENCES Users(UserId),
    RegisterNumber NVARCHAR(30)  NOT NULL CONSTRAINT UQ_Students_RegNo UNIQUE,
    Department     NVARCHAR(100) NOT NULL,
    [Year]         INT           NOT NULL CONSTRAINT CK_Students_Year CHECK ([Year] BETWEEN 1 AND 5)
);

CREATE TABLE Teachers (
    TeacherId      INT IDENTITY(1,1) PRIMARY KEY,
    UserId         INT           NOT NULL CONSTRAINT UQ_Teachers_User UNIQUE
                                 CONSTRAINT FK_Teachers_Users REFERENCES Users(UserId),
    EmployeeNumber NVARCHAR(30)  NOT NULL CONSTRAINT UQ_Teachers_EmpNo UNIQUE,
    Department     NVARCHAR(100) NOT NULL
);

CREATE TABLE Subjects (
    SubjectId   INT IDENTITY(1,1) PRIMARY KEY,
    SubjectCode NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Subjects_Code UNIQUE,
    SubjectName NVARCHAR(100) NOT NULL,
    Department  NVARCHAR(100) NOT NULL,
    Semester    INT           NOT NULL CONSTRAINT CK_Subjects_Sem CHECK (Semester BETWEEN 1 AND 8)
);

CREATE TABLE TeacherSubjects (
    TeacherSubjectId INT IDENTITY(1,1) PRIMARY KEY,
    TeacherId INT NOT NULL CONSTRAINT FK_TS_Teacher REFERENCES Teachers(TeacherId),
    SubjectId INT NOT NULL CONSTRAINT FK_TS_Subject REFERENCES Subjects(SubjectId),
    CONSTRAINT UQ_TeacherSubjects UNIQUE (TeacherId, SubjectId)
);

CREATE TABLE StudentSubjects (
    StudentSubjectId INT IDENTITY(1,1) PRIMARY KEY,
    StudentId INT NOT NULL CONSTRAINT FK_SS_Student REFERENCES Students(StudentId),
    SubjectId INT NOT NULL CONSTRAINT FK_SS_Subject REFERENCES Subjects(SubjectId),
    CONSTRAINT UQ_StudentSubjects UNIQUE (StudentId, SubjectId)
);

CREATE TABLE StudentTeacherAssignments (
    AssignmentId INT IDENTITY(1,1) PRIMARY KEY,
    StudentId    INT NOT NULL CONSTRAINT FK_STA_Student REFERENCES Students(StudentId),
    TeacherId    INT NOT NULL CONSTRAINT FK_STA_Teacher REFERENCES Teachers(TeacherId),
    AssignedDate DATETIME2 NOT NULL CONSTRAINT DF_STA_Date DEFAULT SYSUTCDATETIME(),
    CONSTRAINT UQ_STA UNIQUE (StudentId, TeacherId)
);

CREATE TABLE Attendance (
    AttendanceId   INT IDENTITY(1,1) PRIMARY KEY,
    StudentId      INT  NOT NULL CONSTRAINT FK_Att_Student REFERENCES Students(StudentId),
    SubjectId      INT  NOT NULL CONSTRAINT FK_Att_Subject REFERENCES Subjects(SubjectId),
    AttendanceDate DATE NOT NULL,
    Status         NVARCHAR(10) NOT NULL CONSTRAINT CK_Att_Status CHECK (Status IN ('Present','Absent','Late')),
    CONSTRAINT UQ_Attendance UNIQUE (StudentId, SubjectId, AttendanceDate)
);

CREATE TABLE Examinations (
    ExaminationId INT IDENTITY(1,1) PRIMARY KEY,
    SubjectId     INT NOT NULL CONSTRAINT FK_Exam_Subject REFERENCES Subjects(SubjectId),
    ExamName      NVARCHAR(100) NOT NULL,
    ExamDate      DATE NOT NULL,
    TotalMarks    DECIMAL(8,2) NOT NULL CONSTRAINT CK_Exam_Total CHECK (TotalMarks > 0)
);

CREATE TABLE Marks (
    MarkId        INT IDENTITY(1,1) PRIMARY KEY,
    StudentId     INT NOT NULL CONSTRAINT FK_Marks_Student REFERENCES Students(StudentId),
    ExaminationId INT NOT NULL CONSTRAINT FK_Marks_Exam REFERENCES Examinations(ExaminationId),
    MarksObtained DECIMAL(8,2) NOT NULL CONSTRAINT CK_Marks_Obtained CHECK (MarksObtained >= 0),
    CONSTRAINT UQ_Marks UNIQUE (StudentId, ExaminationId)
);

CREATE TABLE Timetable (
    TimetableId INT IDENTITY(1,1) PRIMARY KEY,
    StudentId   INT NOT NULL CONSTRAINT FK_TT_Student REFERENCES Students(StudentId),
    TeacherId   INT NOT NULL CONSTRAINT FK_TT_Teacher REFERENCES Teachers(TeacherId),
    SubjectId   INT NOT NULL CONSTRAINT FK_TT_Subject REFERENCES Subjects(SubjectId),
    DayOfWeek   NVARCHAR(10) NOT NULL,
    StartTime   TIME NOT NULL,
    EndTime     TIME NOT NULL,
    CONSTRAINT CK_TT_Time CHECK (EndTime > StartTime)
);
GO
