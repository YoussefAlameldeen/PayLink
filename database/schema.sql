-- PayLink Database Schema
-- Simple tables, simple names, only the columns we actually need.

CREATE TABLE Customers (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(150) NOT NULL,
    Phone NVARCHAR(20) NOT NULL UNIQUE,
    VerificationLevel NVARCHAR(20) NOT NULL DEFAULT 'Basic', -- 'Basic' or 'Verified'
    IsBlocked BIT NOT NULL DEFAULT 0,
    BlockedUntil DATETIME2 NULL
);

CREATE TABLE Agents (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(150) NOT NULL,
    Phone NVARCHAR(20) NOT NULL UNIQUE,
    IsActive BIT NOT NULL DEFAULT 1
);

CREATE TABLE Wallets (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL UNIQUE REFERENCES Customers(Id)
);

-- Every top-up, hold, payment and refund is one row here.
-- The balance is never stored directly, it is always SUM(Amount).
CREATE TABLE Transactions (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    WalletId INT NOT NULL REFERENCES Wallets(Id),
    Type NVARCHAR(20) NOT NULL,     -- 'Available' or 'Held'
    Amount DECIMAL(18,2) NOT NULL,  -- positive = in, negative = out
    PaymentId BIGINT NULL,
    Date DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME() -- needed for the daily limit check
);

CREATE TABLE Billers (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1
);

CREATE TABLE Services (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    BillerId INT NOT NULL REFERENCES Billers(Id),
    Name NVARCHAR(100) NOT NULL,
    RequiredField NVARCHAR(50) NOT NULL, -- 'MeterNumber' or 'PhoneNumber'
    MinAmount DECIMAL(18,2) NOT NULL,
    MaxAmount DECIMAL(18,2) NOT NULL
);

CREATE TABLE Fees (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ServiceId INT NOT NULL REFERENCES Services(Id),
    Type NVARCHAR(20) NOT NULL,         -- 'Fixed', 'Percentage', 'Tiered'
    Amount DECIMAL(18,2) NULL,          -- used when Type = 'Fixed'; also the tier amount below TierThreshold when Type = 'Tiered'
    Percentage DECIMAL(5,2) NULL,       -- used when Type = 'Percentage'
    MinimumFee DECIMAL(18,2) NULL,      -- used when Type = 'Percentage', e.g. "at least 1 EGP"
    TierThreshold DECIMAL(18,2) NULL,   -- used when Type = 'Tiered'
    TierAmountAbove DECIMAL(18,2) NULL, -- used when Type = 'Tiered', the fee above TierThreshold
    PromoStart DATETIME2 NULL,          -- fee is 0 between PromoStart and PromoEnd
    PromoEnd DATETIME2 NULL
);

-- All the numbers from section 2.6 of the brief, so they are not hard-coded.
CREATE TABLE Settings (
    SettingKey NVARCHAR(100) PRIMARY KEY,
    SettingValue NVARCHAR(100) NOT NULL
);

CREATE TABLE Payments (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    IdempotencyKey NVARCHAR(100) NOT NULL UNIQUE,
    CustomerId INT NOT NULL REFERENCES Customers(Id),
    WalletId INT NOT NULL REFERENCES Wallets(Id),
    AgentId INT NULL REFERENCES Agents(Id),
    ServiceId INT NOT NULL REFERENCES Services(Id),
    AmountDue DECIMAL(18,2) NOT NULL,
    Fee DECIMAL(18,2) NOT NULL,
    Total DECIMAL(18,2) NOT NULL,
    Status NVARCHAR(20) NOT NULL, -- Initiated, FundsHeld, SentToBiller, Completed, Failed, Rejected, Unknown, Refunded
    BillerReference NVARCHAR(100) NULL,
    Date DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME() -- needed for the daily limit and the velocity rule
);

-- Every status change of a payment, so support can see the full history.
CREATE TABLE PaymentHistory (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    PaymentId BIGINT NOT NULL REFERENCES Payments(Id),
    Status NVARCHAR(20) NOT NULL,
    Reason NVARCHAR(300) NULL,
    Date DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

CREATE TABLE Commissions (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    PaymentId BIGINT NOT NULL UNIQUE REFERENCES Payments(Id),
    AgentId INT NOT NULL REFERENCES Agents(Id),
    Amount DECIMAL(18,2) NOT NULL
);

CREATE TABLE Notifications (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL REFERENCES Customers(Id),
    PaymentId BIGINT NULL REFERENCES Payments(Id),
    Channel NVARCHAR(20) NOT NULL, -- 'Sms', 'Email', 'Push'
    Message NVARCHAR(500) NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Pending', -- Pending, Sent, Failed, Undelivered
    RetryCount INT NOT NULL DEFAULT 0
);

-- Who did what, when - required by the brief for every money movement and admin action.
CREATE TABLE AuditLogs (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    Entity NVARCHAR(50) NOT NULL,
    EntityId NVARCHAR(50) NOT NULL,
    Action NVARCHAR(50) NOT NULL,
    PerformedBy NVARCHAR(100) NOT NULL,
    Date DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

-- One row per daily settlement file a biller sends us.
CREATE TABLE Settlements (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    BillerId INT NOT NULL REFERENCES Billers(Id),
    Date DATE NOT NULL
);

-- One row per line in that file, matched (or not) to one of our payments.
CREATE TABLE SettlementItems (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    SettlementId BIGINT NOT NULL REFERENCES Settlements(Id),
    BillerReference NVARCHAR(100) NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    MatchedPaymentId BIGINT NULL REFERENCES Payments(Id),
    IsFlagged BIT NOT NULL DEFAULT 0
);

-- Starter settings from section 2.6 of the brief.
INSERT INTO Settings (SettingKey, SettingValue) VALUES
    ('BasicDailyLimit', '5000'),
    ('VerifiedDailyLimit', '30000'),
    ('MinPaymentAmount', '5'),
    ('MaxPaymentAmount', '10000'),
    ('VelocityMaxPayments', '5'),
    ('VelocityWindowSeconds', '60'),
    ('VelocityBlockMinutes', '10'),
    ('BillerTimeoutSeconds', '10'),
    ('NotificationMaxRetries', '3');
