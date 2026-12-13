
using System;
using System.Data;
using System.Data.SqlClient;

namespace LibraryMgtSystem
{
	internal class DBAccess
	{
	
		// Connection string for  SQL Server database.
		private static string connectionString =
			@"Server=.\SQLEXPRESS;
              Initial Catalog=LibraryManagementSystem;
              Integrated Security=True";

		// Method 1: Execute INSERT, UPDATE or DELETE procedures
		public static int ExecuteProcedure(
			string procedureName,
			params SqlParameter[] parameters)
		{
			// Create a new database connection.
			using (SqlConnection con =
				new SqlConnection(connectionString))
			{
				// Tell SQL Server which procedure to execute.
				using (SqlCommand cmd =
					new SqlCommand(procedureName, con))
				{
					cmd.CommandType = CommandType.StoredProcedure;

					// Add procedure parameters.
					if (parameters != null)
					{
						cmd.Parameters.AddRange(parameters);
					}

					// Open database connection.
					con.Open();

					// Execute the procedure.
					return cmd.ExecuteNonQuery();
				}
			}
		}

		// Method 2: Get records from a procedure.
		public static DataTable GetProcedureData(
			string procedureName,
			params SqlParameter[] parameters)
		{
			// DataTable stores the returned records.
			DataTable dt = new DataTable();

			using (SqlConnection con =
				new SqlConnection(connectionString))
			{
				using (SqlCommand cmd =
					new SqlCommand(procedureName, con))
				{
					cmd.CommandType = CommandType.StoredProcedure;

					// Add procedure parameters.
					if (parameters != null)
					{
						cmd.Parameters.AddRange(parameters);
					}

					// Adapter fills the DataTable with results.
					using (SqlDataAdapter adapter =
						new SqlDataAdapter(cmd))
					{
						adapter.Fill(dt);
					}
				}
			}

			return dt;
		}

		// Method 3: Get one value, such as a new ID.
		public static object GetProcedureValue(
			string procedureName,
			params SqlParameter[] parameters)
		{
			using (SqlConnection con =
				new SqlConnection(connectionString))
			{
				using (SqlCommand cmd =
					new SqlCommand(procedureName, con))
				{
					cmd.CommandType = CommandType.StoredProcedure;

					// Add procedure parameters.
					if (parameters != null)
					{
						cmd.Parameters.AddRange(parameters);
					}

					con.Open();

					// Return the first value from the result.
					return cmd.ExecuteScalar();
				}
			}
		}

		// Method 4: Execute a normal SQL query.
		// We will use this later for database functions.
		public static DataTable GetData(string query)
		{
			DataTable dt = new DataTable();

			using (SqlConnection con =
				new SqlConnection(connectionString))
			{
				using (SqlCommand cmd =
					new SqlCommand(query, con))
				{
					using (SqlDataAdapter adapter =
						new SqlDataAdapter(cmd))
					{
						adapter.Fill(dt);
					}
				}
			}

			return dt;
		}

		// Method 5: Get one value from a normal SQL query.
		public static object GetValue(string query)
		{
			using (SqlConnection con =
				new SqlConnection(connectionString))
			{
				using (SqlCommand cmd =
					new SqlCommand(query, con))
				{
					con.Open();

					return cmd.ExecuteScalar();
				}
			}
		}
	}
}
