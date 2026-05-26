using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace ScienceResearchSystem
{
    public static class DatabaseHelper
    {
        // Строка подключения с поддержкой UTF-8
        private static string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=ScienceDB;Trusted_Connection=True;";

        public static DataRow CurrentUser { get; private set; }

        public static void InitializeDatabase()
        {
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    var checkTableCmd = new SqlCommand("SELECT COUNT(*) FROM sys.tables WHERE name='Users'", conn);
                    int tableExists = (int)checkTableCmd.ExecuteScalar();
                    if (tableExists == 0)
                    {
                        string createScript = @"
CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(200) NOT NULL,
    Email NVARCHAR(200) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(256) NOT NULL,
    Role NVARCHAR(50) NOT NULL CHECK (Role IN ('Scientist', 'Head', 'Financier')),
    Department NVARCHAR(200) NULL,
    CreatedAt DATETIME DEFAULT GETDATE()
);

CREATE TABLE Publications (
    PublicationId INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(500) NOT NULL,
    Abstract NVARCHAR(MAX) NULL,
    JournalName NVARCHAR(300) NULL,
    PublicationDate DATE NOT NULL,
    Doi NVARCHAR(100) NULL,
    AuthorUserId INT NOT NULL,
    CONSTRAINT FK_Publications_User FOREIGN KEY (AuthorUserId) REFERENCES Users(UserId) ON DELETE CASCADE
);

CREATE TABLE Patents (
    PatentId INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(500) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    PatentNumber NVARCHAR(100) UNIQUE NOT NULL,
    RegistrationDate DATE NOT NULL,
    InventorUserId INT NOT NULL,
    CONSTRAINT FK_Patents_User FOREIGN KEY (InventorUserId) REFERENCES Users(UserId) ON DELETE CASCADE
);

CREATE TABLE GrantApplications (
    ApplicationId INT IDENTITY(1,1) PRIMARY KEY,
    ProjectTitle NVARCHAR(500) NOT NULL,
    Summary NVARCHAR(MAX) NOT NULL,
    RequestedAmount DECIMAL(18,2) NOT NULL,
    SubmissionDate DATE NOT NULL,
    Status NVARCHAR(50) DEFAULT 'Submitted' CHECK (Status IN ('Submitted', 'UnderReview', 'Approved', 'Rejected')),
    ApplicantUserId INT NOT NULL,
    CONSTRAINT FK_GrantApplications_User FOREIGN KEY (ApplicantUserId) REFERENCES Users(UserId) ON DELETE CASCADE
);

CREATE TABLE FundingDecisions (
    DecisionId INT IDENTITY(1,1) PRIMARY KEY,
    ApplicationId INT NOT NULL UNIQUE,
    DecisionDate DATE NOT NULL,
    ApprovedAmount DECIMAL(18,2) NULL,
    Comments NVARCHAR(MAX) NULL,
    DecidedByUserId INT NOT NULL,
    CONSTRAINT FK_Decision_Application FOREIGN KEY (ApplicationId) REFERENCES GrantApplications(ApplicationId) ON DELETE CASCADE,
    CONSTRAINT FK_Decision_User FOREIGN KEY (DecidedByUserId) REFERENCES Users(UserId)
);

CREATE INDEX IX_Publications_AuthorUserId ON Publications(AuthorUserId);
CREATE INDEX IX_Publications_PublicationDate ON Publications(PublicationDate);
CREATE INDEX IX_Patents_InventorUserId ON Patents(InventorUserId);
CREATE INDEX IX_GrantApplications_ApplicantUserId ON GrantApplications(ApplicantUserId);
CREATE INDEX IX_GrantApplications_Status ON GrantApplications(Status);

-- ВСТАВКА ПОЛЬЗОВАТЕЛЕЙ (с префиксом N!)
INSERT INTO Users (FullName, Email, PasswordHash, Role, Department) VALUES
(N'Иванов Иван Иванович', N'ivan@science.ru', '123', 'Scientist', N'Лаборатория физики'),
(N'Петрова Мария Сергеевна', N'maria@science.ru', '123', 'Scientist', N'Лаборатория химии'),
(N'Сидоров Алексей Петрович', N'alex@science.ru', '123', 'Head', N'Отдел инноваций'),
(N'Кузнецова Елена Викторовна', N'elena@science.ru', '123', 'Financier', N'Финансовый отдел');

-- ПУБЛИКАЦИИ
INSERT INTO Publications (Title, Abstract, JournalName, PublicationDate, Doi, AuthorUserId) VALUES
(N'Квантовые вычисления в материаловедении', N'Исследованы новые подходы к квантовому моделированию...', N'Nature Physics', '2024-01-15', '10.1234/abcd', 1),
(N'Катализаторы для водородной энергетики', N'Разработаны наночастицы на основе платины...', N'Journal of Catalysis', '2024-02-10', '10.5678/efgh', 2);

-- ПАТЕНТЫ
INSERT INTO Patents (Title, Description, PatentNumber, RegistrationDate, InventorUserId) VALUES
(N'Способ получения графена', N'Электрохимический способ получения графена из графита', 'RU 2678912', '2023-11-20', 1),
(N'Устройство для очистки воды', N'Мембранный фильтр с нанопокрытием', 'RU 2681234', '2024-01-05', 2);

-- ЗАЯВКИ НА ГРАНТЫ
INSERT INTO GrantApplications (ProjectTitle, Summary, RequestedAmount, SubmissionDate, Status, ApplicantUserId) VALUES
(N'Разработка квантового симулятора', N'Создание прототипа квантового симулятора на 50 кубитах', 2500000.00, '2024-02-01', 'Submitted', 1),
(N'Новые мембранные технологии', N'Очистка сточных вод с помощью нанофильтрации', 1800000.00, '2024-02-15', 'UnderReview', 2);

-- РЕШЕНИЕ ПО ГРАНТУ (одобрена вторая заявка)
INSERT INTO FundingDecisions (ApplicationId, DecisionDate, ApprovedAmount, Comments, DecidedByUserId) VALUES
(2, '2024-03-01', 1800000.00, N'Одобрено с полным финансированием', 3);
";
                        var cmd = new SqlCommand(createScript, conn);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка БД: {ex.Message}");
            }
        }

        public static bool Login(string email, string password)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                var adapter = new SqlDataAdapter("SELECT * FROM Users WHERE Email=@Email AND PasswordHash=@Password", conn);
                adapter.SelectCommand.Parameters.AddWithValue("@Email", email);
                adapter.SelectCommand.Parameters.AddWithValue("@Password", password);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                if (dt.Rows.Count == 1)
                {
                    CurrentUser = dt.Rows[0];
                    return true;
                }
                return false;
            }
        }

        public static DataTable GetPublications()
        {
            bool isScientist = CurrentUser["Role"].ToString() == "Scientist";
            string query = isScientist ?
                "SELECT p.PublicationId, p.Title, p.JournalName, p.PublicationDate, p.Doi, u.FullName AS Author FROM Publications p INNER JOIN Users u ON p.AuthorUserId = u.UserId WHERE p.AuthorUserId = @UserId" :
                "SELECT p.PublicationId, p.Title, p.JournalName, p.PublicationDate, p.Doi, u.FullName AS Author FROM Publications p INNER JOIN Users u ON p.AuthorUserId = u.UserId";
            var adapter = new SqlDataAdapter(query, connectionString);
            if (isScientist) adapter.SelectCommand.Parameters.AddWithValue("@UserId", CurrentUser["UserId"]);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        public static DataTable GetPatents()
        {
            bool isScientist = CurrentUser["Role"].ToString() == "Scientist";
            string query = isScientist ?
                "SELECT p.PatentId, p.Title, p.PatentNumber, p.RegistrationDate, u.FullName AS Inventor FROM Patents p INNER JOIN Users u ON p.InventorUserId = u.UserId WHERE p.InventorUserId = @UserId" :
                "SELECT p.PatentId, p.Title, p.PatentNumber, p.RegistrationDate, u.FullName AS Inventor FROM Patents p INNER JOIN Users u ON p.InventorUserId = u.UserId";
            var adapter = new SqlDataAdapter(query, connectionString);
            if (isScientist) adapter.SelectCommand.Parameters.AddWithValue("@UserId", CurrentUser["UserId"]);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        public static DataTable GetGrantApplications()
        {
            bool isScientist = CurrentUser["Role"].ToString() == "Scientist";
            string query = isScientist ?
                @"SELECT g.ApplicationId, g.ProjectTitle, g.RequestedAmount, g.SubmissionDate, g.Status, u.FullName AS Applicant, ISNULL(f.ApprovedAmount,0) AS ApprovedAmount, f.Comments 
                  FROM GrantApplications g INNER JOIN Users u ON g.ApplicantUserId = u.UserId LEFT JOIN FundingDecisions f ON g.ApplicationId = f.ApplicationId WHERE g.ApplicantUserId = @UserId" :
                @"SELECT g.ApplicationId, g.ProjectTitle, g.RequestedAmount, g.SubmissionDate, g.Status, u.FullName AS Applicant, ISNULL(f.ApprovedAmount,0) AS ApprovedAmount, f.Comments 
                  FROM GrantApplications g INNER JOIN Users u ON g.ApplicantUserId = u.UserId LEFT JOIN FundingDecisions f ON g.ApplicationId = f.ApplicationId";
            var adapter = new SqlDataAdapter(query, connectionString);
            if (isScientist) adapter.SelectCommand.Parameters.AddWithValue("@UserId", CurrentUser["UserId"]);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        public static void AddPublication(string title, string abstractText, string journal, DateTime pubDate, string doi)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                var cmd = new SqlCommand("INSERT INTO Publications (Title, Abstract, JournalName, PublicationDate, Doi, AuthorUserId) VALUES (@Title, @Abstract, @Journal, @PubDate, @Doi, @UserId)", conn);
                cmd.Parameters.AddWithValue("@Title", title);
                cmd.Parameters.AddWithValue("@Abstract", (object)abstractText ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Journal", (object)journal ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PubDate", pubDate);
                cmd.Parameters.AddWithValue("@Doi", (object)doi ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UserId", CurrentUser["UserId"]);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void AddPatent(string title, string description, string patentNumber, DateTime regDate)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                var cmd = new SqlCommand("INSERT INTO Patents (Title, Description, PatentNumber, RegistrationDate, InventorUserId) VALUES (@Title, @Desc, @PatentNumber, @RegDate, @UserId)", conn);
                cmd.Parameters.AddWithValue("@Title", title);
                cmd.Parameters.AddWithValue("@Desc", (object)description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PatentNumber", patentNumber);
                cmd.Parameters.AddWithValue("@RegDate", regDate);
                cmd.Parameters.AddWithValue("@UserId", CurrentUser["UserId"]);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void AddGrantApplication(string projectTitle, string summary, decimal amount, DateTime submitDate)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                var cmd = new SqlCommand("INSERT INTO GrantApplications (ProjectTitle, Summary, RequestedAmount, SubmissionDate, Status, ApplicantUserId) VALUES (@Title, @Summary, @Amount, @SubmitDate, 'Submitted', @UserId)", conn);
                cmd.Parameters.AddWithValue("@Title", projectTitle);
                cmd.Parameters.AddWithValue("@Summary", summary);
                cmd.Parameters.AddWithValue("@Amount", amount);
                cmd.Parameters.AddWithValue("@SubmitDate", submitDate);
                cmd.Parameters.AddWithValue("@UserId", CurrentUser["UserId"]);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void ApproveGrant(int applicationId, decimal approvedAmount, string comments, int decidedByUserId)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    new SqlCommand("UPDATE GrantApplications SET Status='Approved' WHERE ApplicationId=@AppId", conn, tx) { Parameters = { new SqlParameter("@AppId", applicationId) } }.ExecuteNonQuery();
                    var cmd = new SqlCommand("INSERT INTO FundingDecisions (ApplicationId, DecisionDate, ApprovedAmount, Comments, DecidedByUserId) VALUES (@AppId, GETDATE(), @Amount, @Comments, @DecidedBy)", conn, tx);
                    cmd.Parameters.AddWithValue("@AppId", applicationId);
                    cmd.Parameters.AddWithValue("@Amount", approvedAmount);
                    cmd.Parameters.AddWithValue("@Comments", (object)comments ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@DecidedBy", decidedByUserId);
                    cmd.ExecuteNonQuery();
                    tx.Commit();
                }
            }
        }

        public static void RejectGrant(int applicationId, string comments, int decidedByUserId)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    new SqlCommand("UPDATE GrantApplications SET Status='Rejected' WHERE ApplicationId=@AppId", conn, tx) { Parameters = { new SqlParameter("@AppId", applicationId) } }.ExecuteNonQuery();
                    var cmd = new SqlCommand("INSERT INTO FundingDecisions (ApplicationId, DecisionDate, ApprovedAmount, Comments, DecidedByUserId) VALUES (@AppId, GETDATE(), NULL, @Comments, @DecidedBy)", conn, tx);
                    cmd.Parameters.AddWithValue("@AppId", applicationId);
                    cmd.Parameters.AddWithValue("@Comments", (object)comments ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@DecidedBy", decidedByUserId);
                    cmd.ExecuteNonQuery();
                    tx.Commit();
                }
            }
        }

        public static DataTable GlobalSearch(string keyword)
        {
            string query = @"
                SELECT 'Публикация' AS Type, Title AS Name, PublicationDate AS Date, JournalName AS Extra, Doi AS Identifier FROM Publications WHERE Title LIKE @kw OR Abstract LIKE @kw
                UNION
                SELECT 'Патент', Title, RegistrationDate, PatentNumber, NULL FROM Patents WHERE Title LIKE @kw OR Description LIKE @kw
                UNION
                SELECT 'Заявка на грант', ProjectTitle, SubmissionDate, RequestedAmount, Status FROM GrantApplications WHERE ProjectTitle LIKE @kw OR Summary LIKE @kw";
            var adapter = new SqlDataAdapter(query, connectionString);
            adapter.SelectCommand.Parameters.AddWithValue("@kw", $"%{keyword}%");
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }
    }
}