using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Entity;
using Util;

namespace Dao
{
    public class GetAllAnalystsDao
    {
        public List<Analyst> GetAllAnalysts()
        {
            List<Analyst> analysts =
                new List<Analyst>();

            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = "SELECT * FROM Analyst";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            using SqlDataReader reader =
                cmd.ExecuteReader();

            while (reader.Read())
            {
                Analyst analyst = new Analyst
                {
                    AnalystId =
                        Convert.ToInt32(reader["AnalystID"]),

                    FirstName =
                        reader["FirstName"].ToString()!,

                    LastName =
                        reader["LastName"].ToString()!,

                    Email =
                        reader["Email"].ToString()!
                };

                analysts.Add(analyst);
            }

            return analysts;
        }
    }
}
