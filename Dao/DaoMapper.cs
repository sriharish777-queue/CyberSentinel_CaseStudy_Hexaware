using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Entity;
using Util;

namespace Dao
{
    internal static class DaoMapper
    {
        internal static LogSource ReadLogSource(
            SqlDataReader reader)
        {
            return new LogSource
            {
                SourceId =
                    Convert.ToInt32(reader["SourceID"]),

                ClientId =
                    Convert.ToInt32(reader["ClientID"]),

                SourceName =
                    reader["SourceName"].ToString()!,

                SourceType =
                    reader["SourceType"].ToString()!,

                Status =
                    reader["Status"].ToString()!
            };
        }


        internal static Incident ReadIncident(
            SqlDataReader reader)
        {
            return new Incident
            {
                IncidentId =
                    Convert.ToInt32(reader["IncidentID"]),

                ClientId =
                    Convert.ToInt32(reader["ClientID"]),

                RuleId =
                    Convert.ToInt32(reader["RuleID"]),

                Severity =
                    reader["Severity"].ToString()!,

                RaisedAt =
                    Convert.ToDateTime(reader["RaisedAt"]),

                Status =
                    reader["Status"].ToString()!,

                AssignedAnalystId =
                    reader["AssignedAnalystID"] == DBNull.Value

                    ? null

                    : Convert.ToInt32(
                        reader["AssignedAnalystID"])
            };
        }
    }
}
