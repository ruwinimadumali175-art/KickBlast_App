-- 1. TrainingPlan lookup table
CREATE TABLE TrainingPlan (
    plan_id INT IDENTITY(1,1) PRIMARY KEY,
    plan_code NVARCHAR(20) NOT NULL UNIQUE CHECK (plan_code IN ('Beginner', 'Intermediate', 'Elite')),
    monthly_base_fee DECIMAL(8,2) NOT NULL
);

-- Insert default plans
INSERT INTO TrainingPlan (plan_code, monthly_base_fee)
VALUES 
    ('Beginner', 250.00),
    ('Intermediate', 300.00),
    ('Elite', 350.00);

-- 2. WeightCategory lookup table
CREATE TABLE WeightCategory (
    category_id INT IDENTITY(1,1) PRIMARY KEY,
    category_code NVARCHAR(30) NOT NULL UNIQUE,
    min_weight_kg DECIMAL(5,2),
    max_weight_kg DECIMAL(5,2)
);

-- Insert standard judo categories (adjust as needed)
INSERT INTO WeightCategory (category_code, min_weight_kg, max_weight_kg)
VALUES
    ('Flyweight', 0.00, 66.00),
    ('Lightweight', 66.01, 73.00),
    ('LightMiddleweight', 73.01, 81.00),
    ('Middleweight', 81.01, 90.00),
    ('LightHeavyweight', 90.01, 100.00),
    ('Heavyweight', 100.01, 999.99);

-- 3. Athlete master table (with soft delete)
CREATE TABLE Athlete (
    athlete_id INT IDENTITY(1,1) PRIMARY KEY,
    full_name NVARCHAR(100) NOT NULL,
    contact_number NVARCHAR(20),
    plan_id INT NOT NULL,
    current_weight_kg DECIMAL(5,2) NOT NULL,
    category_id INT NOT NULL,
    join_competition BIT NOT NULL DEFAULT 0,
    private_coaching_hrs_per_week INT NOT NULL 
        CHECK (private_coaching_hrs_per_week BETWEEN 0 AND 5),
    is_deleted BIT NOT NULL DEFAULT 0,
    
    FOREIGN KEY (plan_id) REFERENCES TrainingPlan(plan_id),
    FOREIGN KEY (category_id) REFERENCES WeightCategory(category_id)
);

-- 4. MonthlyPayment: one record per athlete per billing month
CREATE TABLE MonthlyPayment (
    athlete_id INT NOT NULL,
    billing_month CHAR(7) NOT NULL,  -- Format: 'YYYY-MM'

    -- Snapshot of athlete state at calculation time
    plan_id INT NOT NULL,
    category_id INT NOT NULL,
    private_coaching_hrs_per_week INT NOT NULL,
    join_competition BIT NOT NULL,

    -- Calculated fees
    training_fee_amount DECIMAL(8,2) NOT NULL,
    private_coaching_fee_amount DECIMAL(8,2) NOT NULL,
    competition_fee_amount DECIMAL(8,2) NOT NULL,
    total_fee_amount DECIMAL(10,2) NOT NULL,

    calculated_timestamp DATETIME2 NOT NULL DEFAULT GETDATE(),

    -- Constraints
    PRIMARY KEY (athlete_id, billing_month),
    FOREIGN KEY (athlete_id) REFERENCES Athlete(athlete_id) ON DELETE CASCADE,
    FOREIGN KEY (plan_id) REFERENCES TrainingPlan(plan_id),
    FOREIGN KEY (category_id) REFERENCES WeightCategory(category_id)
);