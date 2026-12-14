using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Entity;
using Util;

namespace Dao
{
    public class GetAllClientsDao
    {
        public List<Client> GetAllClients()
        {
            List<Client> clients = new List<Client>();

            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = "SELECT * FROM Client";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            using SqlDataReader reader =
                cmd.ExecuteReader();

            while (reader.Read())
            {
                Client client = new Client
                {
                    ClientId =
                        Convert.ToInt32(reader["ClientID"]),

                    CompanyName =
                        reader["CompanyName"].ToString()!
                };

                clients.Add(client);
            }

            return clients;
        }
    }
}