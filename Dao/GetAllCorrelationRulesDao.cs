using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Entity;
using Util;

namespace Dao
{
    public class GetAllCorrelationRulesDao
    {
        public List<CorrelationRule>
            GetAllCorrelationRules()
        {
            List<CorrelationRule> rules =
                new List<CorrelationRule>();

            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query =
                "SELECT * FROM CorrelationRule";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            using SqlDataReader reader =
                cmd.ExecuteReader();

            while (reader.Read())
            {
                int ruleId =
                    Convert.ToInt32(reader["RuleID"]);

                string ruleName =
                    reader["RuleName"].ToString()!;

                string description =
                    reader["PatternDescription"].ToString()!;

                int windowSeconds =
                    Convert.ToInt32(reader["WindowSeconds"]);

                bool active =
                    Convert.ToBoolean(reader["Active"]);

                string ruleType =
                    reader["RuleType"].ToString()!;

                if (ruleType == "Threshold")
                {
                    string eventType =
                        reader["EventType"].ToString()!;

                    int thresholdCount =
                        Convert.ToInt32(
                            reader["Threshold"]);

                    ThresholdRule rule =
                        new ThresholdRule(
                            ruleId,
                            ruleName,
                            description,
                            windowSeconds,
                            active,
                            eventType,
                            thresholdCount);

                    rules.Add(rule);
                }

                else if (ruleType == "Sequence")
                {
                    string sequence =
                        reader["EventSequence"].ToString()!;

                    List<string> eventSequence =
                        JsonSerializer.Deserialize<List<string>>(
                            sequence)
                        ?? throw new InvalidOperationException(
                            "Invalid event sequence");

                    SequenceRule rule =
                        new SequenceRule(
                            ruleId,
                            ruleName,
                            description,
                            windowSeconds,
                            active,
                            eventSequence);

                    rules.Add(rule);
                }

                else
                {
                    throw new InvalidOperationException(
                        $"Rule {ruleId} has missing or invalid rule type");
                }
            }

            return rules;
        }
    }
}

