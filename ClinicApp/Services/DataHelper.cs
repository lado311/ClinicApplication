using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace ClinicApp.Services
{
    internal static class DataHelper
    {
        private static readonly string _connectionString;

        static DataHelper()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["connection"].ConnectionString;
        }

        public static SqlConnection GetConnection() => new SqlConnection(_connectionString);


        // getting datas into DataTable using Stored Procedure
        public static DataTable ExecuteDataTable(string procedureName)
        {
            var table = new DataTable();

            using (SqlConnection conn = GetConnection())
            using (SqlDataAdapter da = new SqlDataAdapter(procedureName, conn))
            {
                da.SelectCommand.CommandType = CommandType.StoredProcedure;

                conn.Open();
                da.Fill(table);
            }

            return table;
        }

        // executing non-query stored procedures, for (INSERT, UPDATE, DELETE)
        public static int ExecuteNonQuery(string procedureName, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(procedureName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
