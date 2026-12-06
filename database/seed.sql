/* Sample reference data. User accounts are NOT seeded here because passwords must be
   BCrypt-hashed by the API: create them with the Register page (or POST /api/auth/register). */
USE StudentManagement_ADO;
GO

INSERT INTO Subjects (SubjectCode, SubjectName, Department, Semester) VALUES
 ('CS101', 'Programming Fundamentals', 'CSE', 1),
 ('CS201', 'Data Structures',          'CSE', 3),
 ('CS301', 'Database Systems',         'CSE', 5),
 ('MA101', 'Engineering Mathematics',  'General', 1);
GO
