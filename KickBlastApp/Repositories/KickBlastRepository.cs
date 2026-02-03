using KickBlast.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;

public class KickBlastRepository
{
    private readonly string _connectionString;

    public KickBlastRepository()
    {
        _connectionString = ConfigurationManager.ConnectionStrings["MyDBConnection"].ConnectionString;
    }

    // ===== ATHLETE OPERATIONS =====

    public List<Athlete> GetAllActiveAthletes()
    {
        var athletes = new List<Athlete>();
        const string query = @"
            SELECT athlete_id, full_name, contact_number, plan_id, current_weight_kg, 
                   category_id, join_competition, private_coaching_hrs_per_week, is_deleted
            FROM Athlete 
            WHERE is_deleted = 0";

        using (var conn = new SqlConnection(_connectionString))
        using (var cmd = new SqlCommand(query, conn))
        {
            conn.Open();
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    athletes.Add(new Athlete
                    {
                        AthleteId = reader.GetInt32(reader.GetOrdinal("athlete_id")),
                        FullName = reader.GetString(reader.GetOrdinal("full_name")),
                        ContactNumber = reader.IsDBNull(reader.GetOrdinal("contact_number")) ? "" : reader.GetString(reader.GetOrdinal("contact_number")),
                        PlanId = reader.GetInt32(reader.GetOrdinal("plan_id")),
                        CurrentWeightKg = reader.GetDecimal(reader.GetOrdinal("current_weight_kg")),
                        CategoryId = reader.GetInt32(reader.GetOrdinal("category_id")),
                        JoinCompetition = reader.GetBoolean(reader.GetOrdinal("join_competition")),
                        PrivateCoachingHrsPerWeek = reader.GetInt32(reader.GetOrdinal("private_coaching_hrs_per_week")),
                        IsDeleted = reader.GetBoolean(reader.GetOrdinal("is_deleted"))
                    });
                }
            }
        }
        return athletes;
    }

    public Athlete? GetAthleteById(int athleteId)
    {
        const string query = @"
            SELECT athlete_id, full_name, contact_number, plan_id, current_weight_kg, 
                   category_id, join_competition, private_coaching_hrs_per_week, is_deleted
            FROM Athlete 
            WHERE athlete_id = @AthleteId";

        using (var conn = new SqlConnection(_connectionString))
        using (var cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@AthleteId", athleteId);
            conn.Open();
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    return new Athlete
                    {
                        AthleteId = reader.GetInt32(reader.GetOrdinal("athlete_id")),
                        FullName = reader.GetString(reader.GetOrdinal("full_name")),
                        ContactNumber = reader.IsDBNull(reader.GetOrdinal("contact_number")) ? "" : reader.GetString(reader.GetOrdinal("contact_number")),
                        PlanId = reader.GetInt32(reader.GetOrdinal("plan_id")),
                        CurrentWeightKg = reader.GetDecimal(reader.GetOrdinal("current_weight_kg")),
                        CategoryId = reader.GetInt32(reader.GetOrdinal("category_id")),
                        JoinCompetition = reader.GetBoolean(reader.GetOrdinal("join_competition")),
                        PrivateCoachingHrsPerWeek = reader.GetInt32(reader.GetOrdinal("private_coaching_hrs_per_week")),
                        IsDeleted = reader.GetBoolean(reader.GetOrdinal("is_deleted"))
                    };
                }
            }
        }
        return null;
    }

    public void SaveAthlete(Athlete athlete)
    {
        if (athlete.AthleteId == 0)
        {
            // INSERT
            const string query = @"
                INSERT INTO Athlete (full_name, contact_number, plan_id, current_weight_kg, 
                                    category_id, join_competition, private_coaching_hrs_per_week, is_deleted)
                VALUES (@FullName, @ContactNumber, @PlanId, @CurrentWeightKg, 
                        @CategoryId, @JoinCompetition, @PrivateCoachingHrsPerWeek, @IsDeleted)";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@FullName", athlete.FullName);
                cmd.Parameters.AddWithValue("@ContactNumber", athlete.ContactNumber);
                cmd.Parameters.AddWithValue("@PlanId", athlete.PlanId);
                cmd.Parameters.AddWithValue("@CurrentWeightKg", athlete.CurrentWeightKg);
                cmd.Parameters.AddWithValue("@CategoryId", athlete.CategoryId);
                cmd.Parameters.AddWithValue("@JoinCompetition", athlete.JoinCompetition);
                cmd.Parameters.AddWithValue("@PrivateCoachingHrsPerWeek", athlete.PrivateCoachingHrsPerWeek);
                cmd.Parameters.AddWithValue("@IsDeleted", athlete.IsDeleted);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        else
        {
            // UPDATE
            const string query = @"
                UPDATE Athlete 
                SET full_name = @FullName, contact_number = @ContactNumber, plan_id = @PlanId,
                    current_weight_kg = @CurrentWeightKg, category_id = @CategoryId,
                    join_competition = @JoinCompetition, 
                    private_coaching_hrs_per_week = @PrivateCoachingHrsPerWeek,
                    is_deleted = @IsDeleted
                WHERE athlete_id = @AthleteId";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@AthleteId", athlete.AthleteId);
                cmd.Parameters.AddWithValue("@FullName", athlete.FullName);
                cmd.Parameters.AddWithValue("@ContactNumber", athlete.ContactNumber);
                cmd.Parameters.AddWithValue("@PlanId", athlete.PlanId);
                cmd.Parameters.AddWithValue("@CurrentWeightKg", athlete.CurrentWeightKg);
                cmd.Parameters.AddWithValue("@CategoryId", athlete.CategoryId);
                cmd.Parameters.AddWithValue("@JoinCompetition", athlete.JoinCompetition);
                cmd.Parameters.AddWithValue("@PrivateCoachingHrsPerWeek", athlete.PrivateCoachingHrsPerWeek);
                cmd.Parameters.AddWithValue("@IsDeleted", athlete.IsDeleted);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }

    public void SoftDeleteAthlete(int athleteId)
    {
        const string query = "UPDATE Athlete SET is_deleted = 1 WHERE athlete_id = @AthleteId";
        using (var conn = new SqlConnection(_connectionString))
        using (var cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@AthleteId", athleteId);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    // ===== LOOKUP TABLES =====

    public List<TrainingPlan> GetAllTrainingPlans()
    {
        var plans = new List<TrainingPlan>();
        const string query = "SELECT plan_id, plan_code, monthly_base_fee FROM TrainingPlan";
        using (var conn = new SqlConnection(_connectionString))
        using (var cmd = new SqlCommand(query, conn))
        {
            conn.Open();
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    plans.Add(new TrainingPlan
                    {
                        PlanId = reader.GetInt32(reader.GetOrdinal("plan_id")),
                        PlanCode = reader.GetString(reader.GetOrdinal("plan_code")),
                        MonthlyBaseFee = reader.GetDecimal(reader.GetOrdinal("monthly_base_fee"))
                    });
                }
            }
        }
        return plans;
    }
    public TrainingPlan? GetTrainingPlanByID(int planID)
    {
        TrainingPlan plans=null;
        const string query = "SELECT plan_id, plan_code, monthly_base_fee FROM TrainingPlan WHERE plan_id=@id";
        using (var conn = new SqlConnection(_connectionString))
        using (var cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@id", planID);
            conn.Open();
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    plans=new TrainingPlan
                    {
                        PlanId = reader.GetInt32(reader.GetOrdinal("plan_id")),
                        PlanCode = reader.GetString(reader.GetOrdinal("plan_code")),
                        MonthlyBaseFee = reader.GetDecimal(reader.GetOrdinal("monthly_base_fee"))
                    };
                }
            }
        }
        return plans;
    }

    public List<WeightCategory> GetAllWeightCategories()
    {
        var categories = new List<WeightCategory>();
        const string query = "SELECT category_id, category_code, min_weight_kg, max_weight_kg FROM WeightCategory";
        using (var conn = new SqlConnection(_connectionString))
        using (var cmd = new SqlCommand(query, conn))
        {
            conn.Open();
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    categories.Add(new WeightCategory
                    {
                        CategoryId = reader.GetInt32(reader.GetOrdinal("category_id")),
                        CategoryCode = reader.GetString(reader.GetOrdinal("category_code")),
                        MinWeightKg = reader.IsDBNull(reader.GetOrdinal("min_weight_kg")) ? null : (decimal?)reader.GetDecimal(reader.GetOrdinal("min_weight_kg")),
                        MaxWeightKg = reader.IsDBNull(reader.GetOrdinal("max_weight_kg")) ? null : (decimal?)reader.GetDecimal(reader.GetOrdinal("max_weight_kg"))
                    });
                }
            }
        }
        return categories;
    }
    public WeightCategory GetWeightCategoryById(int Id)
    {
        WeightCategory categories = null;
        const string query = "SELECT category_id, category_code, min_weight_kg, max_weight_kg FROM WeightCategory WHERE category_id=@id";
        using (var conn = new SqlConnection(_connectionString))
        using (var cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@id", Id);
            conn.Open();
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    categories=new WeightCategory
                    {
                        CategoryId = reader.GetInt32(reader.GetOrdinal("category_id")),
                        CategoryCode = reader.GetString(reader.GetOrdinal("category_code")),
                        MinWeightKg = reader.IsDBNull(reader.GetOrdinal("min_weight_kg")) ? null : (decimal?)reader.GetDecimal(reader.GetOrdinal("min_weight_kg")),
                        MaxWeightKg = reader.IsDBNull(reader.GetOrdinal("max_weight_kg")) ? null : (decimal?)reader.GetDecimal(reader.GetOrdinal("max_weight_kg"))
                    };
                }
            }
        }
        return categories;
    }

    // ===== MONTHLY PAYMENT OPERATIONS =====

    public MonthlyPayment? GetMonthlyPayment(int athleteId, string billingMonth)
    {
        const string query = @"
            SELECT athlete_id, billing_month, plan_id, category_id, 
                   private_coaching_hrs_per_week, join_competition,
                   training_fee_amount, private_coaching_fee_amount, 
                   competition_fee_amount, total_fee_amount, calculated_timestamp
            FROM MonthlyPayment
            WHERE athlete_id = @AthleteId AND billing_month = @BillingMonth";

        using (var conn = new SqlConnection(_connectionString))
        using (var cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@AthleteId", athleteId);
            cmd.Parameters.AddWithValue("@BillingMonth", billingMonth);
            conn.Open();
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    return new MonthlyPayment
                    {
                        AthleteId = reader.GetInt32(reader.GetOrdinal("athlete_id")),
                        BillingMonth = reader.GetString(reader.GetOrdinal("billing_month")),
                        PlanId = reader.GetInt32(reader.GetOrdinal("plan_id")),
                        CategoryId = reader.GetInt32(reader.GetOrdinal("category_id")),
                        PrivateCoachingHrsPerWeek = reader.GetInt32(reader.GetOrdinal("private_coaching_hrs_per_week")),
                        JoinCompetition = reader.GetBoolean(reader.GetOrdinal("join_competition")),
                        TrainingFeeAmount = reader.GetDecimal(reader.GetOrdinal("training_fee_amount")),
                        PrivateCoachingFeeAmount = reader.GetDecimal(reader.GetOrdinal("private_coaching_fee_amount")),
                        CompetitionFeeAmount = reader.GetDecimal(reader.GetOrdinal("competition_fee_amount")),
                        TotalFeeAmount = reader.GetDecimal(reader.GetOrdinal("total_fee_amount")),
                        CalculatedTimestamp = reader.GetDateTime(reader.GetOrdinal("calculated_timestamp"))
                    };
                }
            }
        }
        return null;
    }

    public void SaveMonthlyPayment(MonthlyPayment payment)
    {
        // Use MERGE for upsert
        const string mergeQuery = @"
            MERGE MonthlyPayment AS target
            USING (VALUES (
                @AthleteId, @BillingMonth, @PlanId, @CategoryId,
                @PrivateCoachingHrsPerWeek, @JoinCompetition,
                @TrainingFeeAmount, @PrivateCoachingFeeAmount,
                @CompetitionFeeAmount, @TotalFeeAmount
            )) AS source (
                athlete_id, billing_month, plan_id, category_id,
                private_coaching_hrs_per_week, join_competition,
                training_fee_amount, private_coaching_fee_amount,
                competition_fee_amount, total_fee_amount
            )
            ON target.athlete_id = source.athlete_id 
               AND target.billing_month = source.billing_month
            WHEN MATCHED THEN
                UPDATE SET
                    plan_id = source.plan_id,
                    category_id = source.category_id,
                    private_coaching_hrs_per_week = source.private_coaching_hrs_per_week,
                    join_competition = source.join_competition,
                    training_fee_amount = source.training_fee_amount,
                    private_coaching_fee_amount = source.private_coaching_fee_amount,
                    competition_fee_amount = source.competition_fee_amount,
                    total_fee_amount = source.total_fee_amount,
                    calculated_timestamp = GETDATE()
            WHEN NOT MATCHED THEN
                INSERT (
                    athlete_id, billing_month, plan_id, category_id,
                    private_coaching_hrs_per_week, join_competition,
                    training_fee_amount, private_coaching_fee_amount,
                    competition_fee_amount, total_fee_amount, calculated_timestamp
                )
                VALUES (
                    source.athlete_id, source.billing_month, source.plan_id, source.category_id,
                    source.private_coaching_hrs_per_week, source.join_competition,
                    source.training_fee_amount, source.private_coaching_fee_amount,
                    source.competition_fee_amount, source.total_fee_amount, GETDATE()
                );";

        using (var conn = new SqlConnection(_connectionString))
        using (var cmd = new SqlCommand(mergeQuery, conn))
        {
            cmd.Parameters.AddWithValue("@AthleteId", payment.AthleteId);
            cmd.Parameters.AddWithValue("@BillingMonth", payment.BillingMonth);
            cmd.Parameters.AddWithValue("@PlanId", payment.PlanId);
            cmd.Parameters.AddWithValue("@CategoryId", payment.CategoryId);
            cmd.Parameters.AddWithValue("@PrivateCoachingHrsPerWeek", payment.PrivateCoachingHrsPerWeek);
            cmd.Parameters.AddWithValue("@JoinCompetition", payment.JoinCompetition);
            cmd.Parameters.AddWithValue("@TrainingFeeAmount", payment.TrainingFeeAmount);
            cmd.Parameters.AddWithValue("@PrivateCoachingFeeAmount", payment.PrivateCoachingFeeAmount);
            cmd.Parameters.AddWithValue("@CompetitionFeeAmount", payment.CompetitionFeeAmount);
            cmd.Parameters.AddWithValue("@TotalFeeAmount", payment.TotalFeeAmount);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    public List<MonthlyPayment> GetMonthlyPaymentsByMonth(string billingMonth)
    {
        var payments = new List<MonthlyPayment>();
        const string query = @"
            SELECT mp.athlete_id, mp.billing_month, mp.plan_id, mp.category_id,
                   mp.private_coaching_hrs_per_week, mp.join_competition,
                   mp.training_fee_amount, mp.private_coaching_fee_amount,
                   mp.competition_fee_amount, mp.total_fee_amount, mp.calculated_timestamp,
                   a.full_name
            FROM MonthlyPayment mp
            INNER JOIN Athlete a ON mp.athlete_id = a.athlete_id
            WHERE mp.billing_month = @BillingMonth AND a.is_deleted = 0
            ORDER BY a.full_name";

        using (var conn = new SqlConnection(_connectionString))
        using (var cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@BillingMonth", billingMonth);
            conn.Open();
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    payments.Add(new MonthlyPayment
                    {
                        AthleteId = reader.GetInt32(reader.GetOrdinal("athlete_id")),
                        BillingMonth = reader.GetString(reader.GetOrdinal("billing_month")),
                        PlanId = reader.GetInt32(reader.GetOrdinal("plan_id")),
                        CategoryId = reader.GetInt32(reader.GetOrdinal("category_id")),
                        PrivateCoachingHrsPerWeek = reader.GetInt32(reader.GetOrdinal("private_coaching_hrs_per_week")),
                        JoinCompetition = reader.GetBoolean(reader.GetOrdinal("join_competition")),
                        TrainingFeeAmount = reader.GetDecimal(reader.GetOrdinal("training_fee_amount")),
                        PrivateCoachingFeeAmount = reader.GetDecimal(reader.GetOrdinal("private_coaching_fee_amount")),
                        CompetitionFeeAmount = reader.GetDecimal(reader.GetOrdinal("competition_fee_amount")),
                        TotalFeeAmount = reader.GetDecimal(reader.GetOrdinal("total_fee_amount")),
                        CalculatedTimestamp = reader.GetDateTime(reader.GetOrdinal("calculated_timestamp"))
                    });
                }
            }
        }
        return payments;
    }


    public class MonthlyReportItem
    {
        public string AthleteName { get; set; } = string.Empty;
        public string TrainingPlan { get; set; } = string.Empty;
        public string WeightCategory { get; set; } = string.Empty;
        public decimal CurrentWeightKg { get; set; }
        public string BillingMonth { get; set; } = "0000-00";
        public decimal TrainingFee { get; set; }
        public decimal CoachingFee { get; set; }
        public decimal CompetitionFee { get; set; }
        public decimal TotalFee { get; set; }
        public DateTime CalculatedOn { get; set; }
    }

    public List<MonthlyReportItem> GetMonthlyReport(string? searchTerm = null, string? billingMonthFilter = null)
    {
        const string query = @"
        SELECT 
            a.full_name AS AthleteName,
            tp.plan_code AS TrainingPlan,
            wc.category_code AS WeightCategory,
            a.current_weight_kg AS CurrentWeightKg,
            mp.billing_month AS BillingMonth,
            mp.training_fee_amount AS TrainingFee,
            mp.private_coaching_fee_amount AS CoachingFee,
            mp.competition_fee_amount AS CompetitionFee,
            mp.total_fee_amount AS TotalFee,
            mp.calculated_timestamp AS CalculatedOn
        FROM MonthlyPayment mp
        INNER JOIN Athlete a ON mp.athlete_id = a.athlete_id
        INNER JOIN TrainingPlan tp ON mp.plan_id = tp.plan_id
        INNER JOIN WeightCategory wc ON mp.category_id = wc.category_id
        WHERE 
            a.is_deleted = 0
            AND (@SearchTerm IS NULL OR a.full_name LIKE '%' + @SearchTerm + '%')
            AND (@BillingMonth IS NULL OR mp.billing_month = @BillingMonth)
        ORDER BY mp.billing_month DESC, a.full_name";

        var items = new List<MonthlyReportItem>();
        using (var conn = new SqlConnection(_connectionString))
        using (var cmd = new SqlCommand(query, conn))
        {
            // Add parameters safely
            cmd.Parameters.AddWithValue("@SearchTerm",
                (object?)searchTerm ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@BillingMonth",
                (object?)billingMonthFilter ?? DBNull.Value);

            conn.Open();
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    items.Add(new MonthlyReportItem
                    {
                        AthleteName = reader.GetString("AthleteName"),
                        TrainingPlan = reader.GetString("TrainingPlan"),
                        WeightCategory = reader.GetString("WeightCategory"),
                        CurrentWeightKg = reader.GetDecimal("CurrentWeightKg"),
                        BillingMonth = reader.GetString("BillingMonth"),
                        TrainingFee = reader.GetDecimal("TrainingFee"),
                        CoachingFee = reader.GetDecimal("CoachingFee"),
                        CompetitionFee = reader.GetDecimal("CompetitionFee"),
                        TotalFee = reader.GetDecimal("TotalFee"),
                        CalculatedOn = reader.GetDateTime("CalculatedOn")
                    });
                }
            }
        }
        return items;
    }
}