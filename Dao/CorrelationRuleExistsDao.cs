using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Entity;
using Util;

namespace Dao
{
    public class CorrelationRuleExistsDao
    {
        public bool CorrelationRuleExists(int ruleId)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"SELECT COUNT(*)
                             FROM CorrelationRule
                             WHERE RuleID = @RuleId";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@RuleId", ruleId);

            return Convert.ToInt32(
                cmd.ExecuteScalar()) > 0;
        }
    }
}
