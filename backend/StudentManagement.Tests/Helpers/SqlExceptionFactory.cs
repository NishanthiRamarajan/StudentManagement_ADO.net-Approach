using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Data.SqlClient;

namespace StudentManagement.Tests.Helpers
{
    /// <summary>
    /// SqlException has no public constructor, so tests build one with reflection.
    /// Common numbers: 2601/2627 = duplicate key, 547 = FK violation, 50001 = custom THROW.
    /// </summary>
    public static class SqlExceptionFactory
    {
        public static SqlException Create(int number, string message = "SQL error")
        {
            const BindingFlags all =
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

            var exception = (SqlException)RuntimeHelpers.GetUninitializedObject(
                typeof(SqlException));

            var collectionCtor = typeof(SqlErrorCollection)
                .GetConstructor(all, null, Type.EmptyTypes, null)
                ?? throw new InvalidOperationException(
                    "SqlErrorCollection constructor not found.");

            var collection = (SqlErrorCollection)collectionCtor.Invoke(null);

            var errorCtor = typeof(SqlError)
                .GetConstructors(all)
                .OrderByDescending(c => c.GetParameters().Length)
                .First();

            bool numberAssigned = false;
            var args = errorCtor.GetParameters().Select(p =>
            {
                var type = p.ParameterType;

                if (type == typeof(int) && !numberAssigned)
                {
                    numberAssigned = true;
                    return (object?)number;
                }

                if (type == typeof(string))
                    return message;

                if (type.IsValueType)
                    return Activator.CreateInstance(type);

                return null;
            }).ToArray();

            var error = (SqlError)errorCtor.Invoke(args);

            var addMethod = typeof(SqlErrorCollection)
                .GetMethod("Add", all, null, new[] { typeof(SqlError) }, null)
                ?? throw new InvalidOperationException(
                    "SqlErrorCollection.Add not found.");

            addMethod.Invoke(collection, new object[] { error });

            var errorsField = typeof(SqlException)
                .GetFields(BindingFlags.Instance | BindingFlags.NonPublic)
                .First(f => f.FieldType == typeof(SqlErrorCollection));

            errorsField.SetValue(exception, collection);

            return exception;
        }
    }
}
