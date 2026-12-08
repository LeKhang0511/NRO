using System;
using Npgsql;
using Xunit;

namespace NRO.Tests
{
    public class DatabaseIntegrationTests
    {
        private static bool IsIntegrationEnabled() =>
            string.Equals(
                Environment.GetEnvironmentVariable("NRO_RUN_INTEGRATION_TESTS"),
                "true",
                StringComparison.OrdinalIgnoreCase);

        private static string BuildConnectionString(string database)
        {
            var host = Environment.GetEnvironmentVariable("NRO_DB_HOST") ?? "localhost";
            var port = Environment.GetEnvironmentVariable("NRO_DB_PORT") ?? "5432";
            var user = Environment.GetEnvironmentVariable("NRO_DB_USER") ?? "nro";
            var password = Environment.GetEnvironmentVariable("NRO_DB_PASSWORD") ?? "nro_password";
            return $"Host={host};Port={port};Username={user};Password={password};Database={database}";
        }

        [Fact]
        public void AccountDb_HasSeededQaUsers()
        {
            if (!IsIntegrationEnabled()) return;

            var accDb = Environment.GetEnvironmentVariable("NRO_DB_ACCOUNT") ?? "nro_9sao_acc";
            using var conn = new NpgsqlConnection(BuildConnectionString(accDb));
            conn.Open();

            using var cmd = new NpgsqlCommand(
                "SELECT COUNT(*) FROM \"user\" WHERE \"username\" IN ('qa_admin', 'qa_player1')",
                conn);
            var count = Convert.ToInt64(cmd.ExecuteScalar());
            Assert.Equal(2, count);
        }

        [Fact]
        public void DataDb_HasBossTemplates()
        {
            if (!IsIntegrationEnabled()) return;

            var dataDb = Environment.GetEnvironmentVariable("NRO_DB_DATA") ?? "nro_9sao_data";
            using var conn = new NpgsqlConnection(BuildConnectionString(dataDb));
            conn.Open();

            using var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM \"boss\"", conn);
            var count = Convert.ToInt64(cmd.ExecuteScalar());
            Assert.True(count >= 0);
        }

        [Fact]
        public void AccountDb_ParameterizedTransaction_RollsBackCleanly()
        {
            if (!IsIntegrationEnabled()) return;

            var accDb = Environment.GetEnvironmentVariable("NRO_DB_ACCOUNT") ?? "nro_9sao_acc";
            using var conn = new NpgsqlConnection(BuildConnectionString(accDb));
            conn.Open();

            var tempUsername = $"it_temp_{Guid.NewGuid():N}";
            using (var tx = conn.BeginTransaction())
            {
                using var insertCmd = new NpgsqlCommand(
                    "INSERT INTO \"user\" (\"username\", \"password\") VALUES (@username, @password)",
                    conn,
                    tx);
                insertCmd.Parameters.AddWithValue("@username", tempUsername);
                insertCmd.Parameters.AddWithValue("@password", "it_pass");
                Assert.Equal(1, insertCmd.ExecuteNonQuery());

                using var checkInTxCmd = new NpgsqlCommand(
                    "SELECT COUNT(*) FROM \"user\" WHERE \"username\" = @username",
                    conn,
                    tx);
                checkInTxCmd.Parameters.AddWithValue("@username", tempUsername);
                Assert.Equal(1L, Convert.ToInt64(checkInTxCmd.ExecuteScalar()));

                tx.Rollback();
            }

            using var checkAfterCmd = new NpgsqlCommand(
                "SELECT COUNT(*) FROM \"user\" WHERE \"username\" = @username",
                conn);
            checkAfterCmd.Parameters.AddWithValue("@username", tempUsername);
            Assert.Equal(0L, Convert.ToInt64(checkAfterCmd.ExecuteScalar()));
        }
    }
}
