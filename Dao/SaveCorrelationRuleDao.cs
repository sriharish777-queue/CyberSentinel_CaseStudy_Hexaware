using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Entity;
using Util;

namespace Dao
{
    public class SaveCorrelationRuleDao
    {
        public void SaveCorrelationRule(
            CorrelationRule rule)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"

                IF EXISTS
                (
                    SELECT 1
                    FROM CorrelationRule
                    WHERE RuleID = @RuleId
                )
                BEGIN

                    UPDATE CorrelationRule

                    SET RuleName = @RuleName,
                        PatternDescription = @Description,
                        WindowSeconds = @WindowSeconds,
                        Active = @Active,
                        RuleType = @RuleType,
                        EventType = @EventType,
                        Threshold = @Threshold,
                        EventSequence = @EventSequence

                    WHERE RuleID = @RuleId;

                    SELECT @RuleId;

                END

                ELSE
                BEGIN

                    INSERT INTO CorrelationRule
                    (
                        RuleName,
                        PatternDescription,
                        WindowSeconds,
                        Active,
                        RuleType,
                        EventType,
                        Threshold,
                        EventSequence
                    )

                    OUTPUT INSERTED.RuleID

                    VALUES
                    (
                        @RuleName,
                        @Description,
                        @WindowSeconds,
                        @Active,
                        @RuleType,
                        @EventType,
                        @Threshold,
                        @EventSequence
                    );

                END";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@RuleId", rule.RuleId);

            cmd.Parameters.AddWithValue(
                "@RuleName", rule.RuleName);

            cmd.Parameters.AddWithValue(
                "@Description", rule.PatternDescription);

            cmd.Parameters.AddWithValue(
                "@WindowSeconds", rule.WindowSeconds);

            cmd.Parameters.AddWithValue(
                "@Active", rule.Active);

            if (rule is ThresholdRule thresholdRule)
            {
                cmd.Parameters.AddWithValue(
                    "@RuleType", "Threshold");

                cmd.Parameters.AddWithValue(
                    "@EventType", thresholdRule.EventType);

                cmd.Parameters.AddWithValue(
                    "@Threshold",
                    thresholdRule.Threshold);

                cmd.Parameters.AddWithValue(
                    "@EventSequence", DBNull.Value);
            }

            else if (rule is SequenceRule sequenceRule)
            {
                cmd.Parameters.AddWithValue(
                    "@RuleType", "Sequence");

                cmd.Parameters.AddWithValue(
                    "@EventType", DBNull.Value);

                cmd.Parameters.AddWithValue(
                    "@Threshold", DBNull.Value);

                string sequence = JsonSerializer.Serialize(
                    sequenceRule.EventSequence);

                cmd.Parameters.AddWithValue(
                    "@EventSequence", sequence);
            }

            else
            {
                throw new NotSupportedException(
                    "Unsupported correlation rule type");
            }

            rule.RuleId =
                Convert.ToInt32(cmd.ExecuteScalar());
        }
    }
}