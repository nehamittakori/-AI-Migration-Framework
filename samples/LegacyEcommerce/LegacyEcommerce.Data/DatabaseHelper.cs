using System.Data;
using System.Data.SqlClient;
using LegacyEcommerce.Utilities;

namespace LegacyEcommerce.Data
{
    // LEGACY PATTERN: Static database helper shared globally instead of using injected abstractions.
    public static class DatabaseHelper
    {
        public static SqlConnection GetConnection()
        {
            // LEGACY PATTERN: Connection string pulled from a static helper at call time.
            return new SqlConnection(ConfigHelper.GetConnectionString());
        }

        public static DataTable ExecuteQuery(string query)
        {
            // LEGACY PATTERN: Raw SQL text is executed without parameterization.
            var dataTable = new DataTable();

            using (var connection = GetConnection())
            using (var command = new SqlCommand(query, connection))
            using (var adapter = new SqlDataAdapter(command))
            {
                connection.Open();
                adapter.Fill(dataTable);
            }

            return dataTable;
        }

        public static DataTable ExecuteStoredProcedure(string procName, params SqlParameter[] parameters)
        {
            // LEGACY PATTERN: Stored procedure execution hidden behind a static helper.
            var dataTable = new DataTable();

            using (var connection = GetConnection())
            using (var command = new SqlCommand(procName, connection))
            using (var adapter = new SqlDataAdapter(command))
            {
                command.CommandType = CommandType.StoredProcedure;

                if (parameters != null && parameters.Length > 0)
                {
                    command.Parameters.AddRange(parameters);
                }

                connection.Open();
                adapter.Fill(dataTable);
            }

            return dataTable;
        }

        public static int ExecuteNonQuery(string query)
        {
            // LEGACY PATTERN: Inline SQL is passed straight through to ExecuteNonQuery.
            using (var connection = GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string query)
        {
            using (var connection = GetConnection())
            using (var command = new SqlCommand(query, connection))
            {
                connection.Open();
                return command.ExecuteScalar();
            }
        }

        /// <summary>
        /// Executes a parameterized SQL query and returns the results as a DataTable.
        /// </summary>
        public static DataTable ExecuteParameterizedQuery(string query, params SqlParameter[] parameters)
        {
            var dataTable = new DataTable();

            using (var connection = GetConnection())
            using (var command = new SqlCommand(query, connection))
            using (var adapter = new SqlDataAdapter(command))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    command.Parameters.AddRange(parameters);
                }

                connection.Open();
                adapter.Fill(dataTable);
            }

            return dataTable;
        }

        /// <summary>
        /// Alias for ExecuteParameterizedQuery for use in repository code replacing inline SQL.
        /// </summary>
        public static DataTable ExecuteStoredProcedureWithParams(string query, params SqlParameter[] parameters)
        {
            return ExecuteParameterizedQuery(query, parameters);
        }
    }
}
