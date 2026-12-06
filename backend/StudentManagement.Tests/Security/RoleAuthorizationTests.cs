using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using StudentManagement.API.Controllers;

namespace StudentManagement.Tests.Security
{
    /// <summary>
    /// Role-based access rules from the assignment:
    ///   Student = read only, Teacher = full CRUD.
    /// Verified by reflecting over the [Authorize] / [Http*] attributes.
    /// </summary>
    public class RoleAuthorizationTests
    {
        public static IEnumerable<object[]> CrudControllers => new[]
        {
            new object[] { typeof(StudentController) },
            new object[] { typeof(TeacherController) },
            new object[] { typeof(SubjectsController) },
            new object[] { typeof(ExaminationsController) }
        };

        // Teachers manage students, subjects and exams. Managing Teacher accounts is Admin-only.
        public static IEnumerable<object[]> TeacherWritableControllers => new[]
        {
            new object[] { typeof(StudentController) },
            new object[] { typeof(SubjectsController) },
            new object[] { typeof(ExaminationsController) }
        };

        private static string[] RolesOf(MethodInfo method)
            => method.GetCustomAttributes<AuthorizeAttribute>()
                     .Where(a => !string.IsNullOrEmpty(a.Roles))
                     .SelectMany(a => a.Roles!.Split(','))
                     .Select(r => r.Trim())
                     .ToArray();

        private static IEnumerable<(MethodInfo Method, string Verb)> Actions(Type controller)
            => controller
                .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .SelectMany(m => m.GetCustomAttributes<HttpMethodAttribute>()
                                  .SelectMany(a => a.HttpMethods)
                                  .Select(v => (m, v)));

        [Theory]
        [MemberData(nameof(CrudControllers))]
        public void ClassLevelAuthorize_MustNotRestrictRoles(Type controller)
        {
            // Multiple [Authorize] attributes are ANDed, so a class-level Roles
            // list would silently block Students on every GET action.
            var classAttrs = controller.GetCustomAttributes<AuthorizeAttribute>();

            Assert.All(classAttrs, a => Assert.True(string.IsNullOrEmpty(a.Roles)));
            Assert.Contains(classAttrs, a => a.Policy == "PasswordChanged");
        }

        [Theory]
        [MemberData(nameof(CrudControllers))]
        public void GetActions_AreReadableByStudents(Type controller)
        {
            var gets = Actions(controller).Where(a => a.Verb == "GET").ToList();
            Assert.NotEmpty(gets);

            foreach (var (method, _) in gets)
            {
                var roles = RolesOf(method);
                Assert.Contains("Student", roles);
                Assert.Contains("Teacher", roles);
            }
        }

        [Theory]
        [MemberData(nameof(CrudControllers))]
        public void WriteActions_AreBlockedForStudents(Type controller)
        {
            var writes = Actions(controller).Where(a => a.Verb != "GET").ToList();
            Assert.NotEmpty(writes);

            foreach (var (method, _) in writes)
            {
                var roles = RolesOf(method);
                Assert.NotEmpty(roles);
                Assert.DoesNotContain("Student", roles);
            }
        }

        [Theory]
        [MemberData(nameof(TeacherWritableControllers))]
        public void TeacherCanPerformCreateUpdateDelete(Type controller)
        {
            foreach (var verb in new[] { "POST", "PUT", "DELETE" })
            {
                // admin-only helper endpoints (e.g. admin-create) are excluded
                var teacherActions = Actions(controller)
                    .Where(a => a.Verb == verb && RolesOf(a.Method).Contains("Teacher"))
                    .ToList();

                Assert.NotEmpty(teacherActions);
            }
        }

        [Fact]
        public void TeacherController_WriteActions_AreAdminOnly_TeachersCannotEditTeachers()
        {
            var writes = Actions(typeof(TeacherController)).Where(a => a.Verb != "GET").ToList();
            Assert.NotEmpty(writes);

            foreach (var (method, _) in writes)
            {
                Assert.Equal(new[] { "Admin" }, RolesOf(method));
            }
        }

        [Fact]
        public void TeacherController_ReadActions_AreOpenToAllRoles()
        {
            var reads = Actions(typeof(TeacherController)).Where(a => a.Verb == "GET").ToList();
            Assert.NotEmpty(reads);

            foreach (var (method, _) in reads)
            {
                Assert.Contains("Student", RolesOf(method));
                Assert.Contains("Teacher", RolesOf(method));
            }
        }

        [Fact]
        public void PortalEndpoints_AreAvailableToAllLoggedInRoles()
        {
            var methods = new[]
            {
                typeof(ProfileController).GetMethod(nameof(ProfileController.GetMe))!,
                typeof(ProfileController).GetMethod(nameof(ProfileController.GetStudent))!,
                typeof(ProfileController).GetMethod(nameof(ProfileController.GetTeacher))!,
                typeof(OverviewController).GetMethod(nameof(OverviewController.Get))!,
                typeof(SearchController).GetMethod(nameof(SearchController.Search))!
            };

            foreach (var method in methods)
            {
                var roles = RolesOf(method);
                Assert.Contains("Student", roles);
                Assert.Contains("Teacher", roles);
                Assert.Contains("Admin", roles);
            }
        }

        [Fact]
        public void AdminCreateEndpoints_AreAdminOnly()
        {
            var student = typeof(StudentController).GetMethod(nameof(StudentController.CreateStudentByAdmin))!;
            var teacher = typeof(TeacherController).GetMethod(nameof(TeacherController.CreateTeacherByAdmin))!;

            Assert.Equal(new[] { "Admin" }, RolesOf(student));
            Assert.Equal(new[] { "Admin" }, RolesOf(teacher));
        }

        [Fact]
        public void Register_And_Login_AreAnonymous()
        {
            foreach (var name in new[] { nameof(AuthController.Login), nameof(AuthController.Register) })
            {
                var method = typeof(AuthController).GetMethod(name)!;
                Assert.NotNull(method.GetCustomAttribute<AllowAnonymousAttribute>());
            }
        }

        [Fact]
        public void ForgotPassword_And_ResetPassword_AreAnonymous()
        {
            foreach (var name in new[] { nameof(AuthController.ForgotPassword), nameof(AuthController.ResetPassword) })
            {
                var method = typeof(AuthController).GetMethod(name)!;
                Assert.NotNull(method.GetCustomAttribute<AllowAnonymousAttribute>());
            }
        }

        [Fact]
        public void MarksAndAttendanceListings_AreNotOpenToStudents()
        {
            // Students may read only their own records via /student/{id}
            var marksAll = typeof(MarksController).GetMethod(nameof(MarksController.GetAll))!;
            var attendanceAll = typeof(AttendanceController).GetMethod(nameof(AttendanceController.GetAllAttendance))!;

            Assert.DoesNotContain("Student", RolesOf(marksAll));
            Assert.DoesNotContain("Student", RolesOf(attendanceAll));
        }
    }
}
