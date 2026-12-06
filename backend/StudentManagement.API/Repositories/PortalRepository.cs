using System.Data;
using Microsoft.Data.SqlClient;
using StudentManagement.API.Data;
using StudentManagement.API.DTOs;
using StudentManagement.API.Interfaces;

namespace StudentManagement.API.Repositories
{
    /// <summary>
    /// ADO.NET queries for the profile, overview and search pages.
    /// Uses SqlDataReader (connected) and SqlDataAdapter + DataSet (disconnected).
    /// </summary>
    public class PortalRepository : IPortalRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;

        private const string ProfileSelect = @"
            SELECT u.UserId, u.Name, u.DOB, u.Email, u.Role,
                   s.StudentId, s.RegisterNumber, s.Department AS StudentDepartment, s.[Year] AS StudentYear,
                   t.TeacherId, t.EmployeeNumber, t.Department AS TeacherDepartment
            FROM Users u
            LEFT JOIN Students s ON s.UserId = u.UserId
            LEFT JOIN Teachers t ON t.UserId = u.UserId ";

        public PortalRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // ------------------------------------------------------------ profile

        public Task<UserProfileDto?> GetProfileByUserIdAsync(int userId)
            => QueryProfileAsync("WHERE u.UserId = @Id;", userId);

        public Task<UserProfileDto?> GetStudentProfileAsync(int studentId)
            => QueryProfileAsync("WHERE s.StudentId = @Id;", studentId);

        public Task<UserProfileDto?> GetTeacherProfileAsync(int teacherId)
            => QueryProfileAsync("WHERE t.TeacherId = @Id;", teacherId);

        private async Task<UserProfileDto?> QueryProfileAsync(string whereClause, int id)
        {
            using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            using SqlCommand command = new SqlCommand(ProfileSelect + whereClause, connection);
            command.Parameters.AddWithValue("@Id", id);

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            var profile = new UserProfileDto
            {
                UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                DOB = reader.GetDateTime(reader.GetOrdinal("DOB")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                Role = reader.GetString(reader.GetOrdinal("Role"))
            };

            int studentIdCol = reader.GetOrdinal("StudentId");
            if (!reader.IsDBNull(studentIdCol))
            {
                profile.StudentId = reader.GetInt32(studentIdCol);
                profile.RegisterNumber = reader.GetString(reader.GetOrdinal("RegisterNumber"));
                profile.Department = reader.GetString(reader.GetOrdinal("StudentDepartment"));
                profile.Year = reader.GetInt32(reader.GetOrdinal("StudentYear"));
            }

            int teacherIdCol = reader.GetOrdinal("TeacherId");
            if (!reader.IsDBNull(teacherIdCol))
            {
                profile.TeacherId = reader.GetInt32(teacherIdCol);
                profile.EmployeeNumber = reader.GetString(reader.GetOrdinal("EmployeeNumber"));
                profile.Department = reader.GetString(reader.GetOrdinal("TeacherDepartment"));
            }

            return profile;
        }

        // ------------------------------------------------------------ subjects

        public Task<List<SubjectBriefDto>> GetStudentSubjectsAsync(int studentId)
            => QuerySubjectsAsync(@"
                SELECT su.SubjectId, su.SubjectCode, su.SubjectName, su.Department, su.Semester
                FROM StudentSubjects ss
                INNER JOIN Subjects su ON su.SubjectId = ss.SubjectId
                WHERE ss.StudentId = @Id
                ORDER BY su.Semester, su.SubjectCode;", studentId);

        public Task<List<SubjectBriefDto>> GetTeacherSubjectsAsync(int teacherId)
            => QuerySubjectsAsync(@"
                SELECT su.SubjectId, su.SubjectCode, su.SubjectName, su.Department, su.Semester
                FROM TeacherSubjects ts
                INNER JOIN Subjects su ON su.SubjectId = ts.SubjectId
                WHERE ts.TeacherId = @Id
                ORDER BY su.Semester, su.SubjectCode;", teacherId);

        private async Task<List<SubjectBriefDto>> QuerySubjectsAsync(string query, int id)
        {
            var list = new List<SubjectBriefDto>();

            using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new SubjectBriefDto
                {
                    SubjectId = reader.GetInt32(0),
                    SubjectCode = reader.GetString(1),
                    SubjectName = reader.GetString(2),
                    Department = reader.GetString(3),
                    Semester = reader.GetInt32(4)
                });
            }

            return list;
        }

        // ------------------------------------------------------------ mentors

        public Task<List<PersonBriefDto>> GetMentorsOfStudentAsync(int studentId)
            => QueryPeopleAsync(@"
                SELECT t.TeacherId, u.Name, u.Email, t.Department, t.EmployeeNumber
                FROM StudentTeacherAssignments a
                INNER JOIN Teachers t ON t.TeacherId = a.TeacherId
                INNER JOIN Users u ON u.UserId = t.UserId
                WHERE a.StudentId = @Id
                ORDER BY u.Name;", studentId);

        public Task<List<PersonBriefDto>> GetMenteesOfTeacherAsync(int teacherId)
            => QueryPeopleAsync(@"
                SELECT s.StudentId, u.Name, u.Email, s.Department, s.RegisterNumber
                FROM StudentTeacherAssignments a
                INNER JOIN Students s ON s.StudentId = a.StudentId
                INNER JOIN Users u ON u.UserId = s.UserId
                WHERE a.TeacherId = @Id
                ORDER BY u.Name;", teacherId);

        private async Task<List<PersonBriefDto>> QueryPeopleAsync(string query, int id)
        {
            var list = new List<PersonBriefDto>();

            using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new PersonBriefDto
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Email = reader.GetString(2),
                    Department = reader.GetString(3),
                    Number = reader.GetString(4)
                });
            }

            return list;
        }

        // ------------------------------------------------------------ overview
        // Disconnected access: one SqlDataAdapter call fills a DataSet with several tables.

        public Task<OverviewDto> GetOverviewAsync()
        {
            const string query = @"
                SELECT (SELECT COUNT(*) FROM Students)     AS TotalStudents,
                       (SELECT COUNT(*) FROM Teachers)     AS TotalTeachers,
                       (SELECT COUNT(*) FROM Subjects)     AS TotalSubjects,
                       (SELECT COUNT(*) FROM Examinations) AS TotalExaminations;

                SELECT Department AS Name, COUNT(*) AS Value
                FROM Students
                GROUP BY Department
                ORDER BY Department;

                SELECT su.SubjectName AS Name,
                       AVG(m.MarksObtained * 100.0 / e.TotalMarks) AS Value
                FROM Marks m
                INNER JOIN Examinations e ON e.ExaminationId = m.ExaminationId
                INNER JOIN Subjects su ON su.SubjectId = e.SubjectId
                WHERE e.TotalMarks > 0
                GROUP BY su.SubjectName
                ORDER BY su.SubjectName;

                SELECT AVG(m.MarksObtained * 100.0 / e.TotalMarks) AS Value
                FROM Marks m
                INNER JOIN Examinations e ON e.ExaminationId = m.ExaminationId
                WHERE e.TotalMarks > 0;

                SELECT COUNT(*) AS Total,
                       SUM(CASE WHEN Status IN ('Present', 'Late') THEN 1 ELSE 0 END) AS Attended
                FROM Attendance;";

            using SqlConnection connection = _connectionFactory.CreateConnection();
            using var adapter = new SqlDataAdapter(query, connection);
            var dataSet = new DataSet();

            adapter.Fill(dataSet);   // opens and closes the connection itself

            var totals = dataSet.Tables[0].Rows[0];

            var overview = new OverviewDto
            {
                TotalStudents = Convert.ToInt32(totals["TotalStudents"]),
                TotalTeachers = Convert.ToInt32(totals["TotalTeachers"]),
                TotalSubjects = Convert.ToInt32(totals["TotalSubjects"]),
                TotalExaminations = Convert.ToInt32(totals["TotalExaminations"]),
                StudentsByDepartment = ReadNamedValues(dataSet.Tables[1]),
                AverageMarksBySubject = ReadNamedValues(dataSet.Tables[2]),
                AverageMarksPercentage = ToDecimal(dataSet.Tables[3].Rows[0]["Value"])
            };

            var attendance = dataSet.Tables[4].Rows[0];
            decimal totalRecords = ToDecimal(attendance["Total"]);
            decimal attended = ToDecimal(attendance["Attended"]);

            overview.AttendancePercentage = totalRecords == 0
                ? 0
                : Math.Round(attended * 100m / totalRecords, 1);

            return Task.FromResult(overview);
        }

        private static List<NamedValueDto> ReadNamedValues(DataTable table)
        {
            var list = new List<NamedValueDto>();

            foreach (DataRow row in table.Rows)
            {
                list.Add(new NamedValueDto
                {
                    Name = Convert.ToString(row["Name"]) ?? string.Empty,
                    Value = ToDecimal(row["Value"])
                });
            }

            return list;
        }

        private static decimal ToDecimal(object? value)
            => value == null || value == DBNull.Value
                ? 0m
                : Math.Round(Convert.ToDecimal(value), 1);

        // ------------------------------------------------------------ search

        public async Task<List<SearchHitDto>> SearchAsync(string term)
        {
            var hits = new List<SearchHitDto>();

            const string query = @"
                SELECT TOP 50 [Type], Id, Title, Subtitle
                FROM (
                    SELECT 'Student' AS [Type], s.StudentId AS Id, u.Name AS Title,
                           s.RegisterNumber + ' - ' + s.Department AS Subtitle
                    FROM Students s
                    INNER JOIN Users u ON u.UserId = s.UserId
                    WHERE u.Name LIKE @Term ESCAPE '\'
                       OR u.Email LIKE @Term ESCAPE '\'
                       OR s.RegisterNumber LIKE @Term ESCAPE '\'
                       OR s.Department LIKE @Term ESCAPE '\'
                    UNION ALL
                    SELECT 'Teacher', t.TeacherId, u.Name,
                           t.EmployeeNumber + ' - ' + t.Department
                    FROM Teachers t
                    INNER JOIN Users u ON u.UserId = t.UserId
                    WHERE u.Name LIKE @Term ESCAPE '\'
                       OR u.Email LIKE @Term ESCAPE '\'
                       OR t.EmployeeNumber LIKE @Term ESCAPE '\'
                       OR t.Department LIKE @Term ESCAPE '\'
                    UNION ALL
                    SELECT 'Subject', SubjectId, SubjectName,
                           SubjectCode + ' - ' + Department
                    FROM Subjects
                    WHERE SubjectName LIKE @Term ESCAPE '\'
                       OR SubjectCode LIKE @Term ESCAPE '\'
                       OR Department LIKE @Term ESCAPE '\'
                ) AS results
                ORDER BY [Type], Title;";

            using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            using SqlCommand command = new SqlCommand(query, connection);

            // Parameterized, and LIKE wildcards typed by the user are escaped
            command.Parameters.Add("@Term", SqlDbType.NVarChar, 210).Value =
                "%" + EscapeLike(term) + "%";

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                hits.Add(new SearchHitDto
                {
                    Type = reader.GetString(0),
                    Id = reader.GetInt32(1),
                    Title = reader.GetString(2),
                    Subtitle = reader.GetString(3)
                });
            }

            return hits;
        }

        private static string EscapeLike(string value)
            => value.Replace("\\", "\\\\")
                    .Replace("%", "\\%")
                    .Replace("_", "\\_")
                    .Replace("[", "\\[");
    }
}
