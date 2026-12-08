using System;
using NRO_Server.DatabaseManager;
using Xunit;

namespace NRO.Tests
{
    public class DatabaseConfigTests : IDisposable
    {
        private readonly string? _origHost;
        private readonly string? _origPort;
        private readonly string? _origUser;
        private readonly string? _origPass;
        private readonly string? _origData;
        private readonly string? _origAccount;

        public DatabaseConfigTests()
        {
            _origHost = Environment.GetEnvironmentVariable("NRO_DB_HOST");
            _origPort = Environment.GetEnvironmentVariable("NRO_DB_PORT");
            _origUser = Environment.GetEnvironmentVariable("NRO_DB_USER");
            _origPass = Environment.GetEnvironmentVariable("NRO_DB_PASSWORD");
            _origData = Environment.GetEnvironmentVariable("NRO_DB_DATA");
            _origAccount = Environment.GetEnvironmentVariable("NRO_DB_ACCOUNT");
        }

        public void Dispose()
        {
            Environment.SetEnvironmentVariable("NRO_DB_HOST", _origHost);
            Environment.SetEnvironmentVariable("NRO_DB_PORT", _origPort);
            Environment.SetEnvironmentVariable("NRO_DB_USER", _origUser);
            Environment.SetEnvironmentVariable("NRO_DB_PASSWORD", _origPass);
            Environment.SetEnvironmentVariable("NRO_DB_DATA", _origData);
            Environment.SetEnvironmentVariable("NRO_DB_ACCOUNT", _origAccount);
        }

        [Fact]
        public void GetEnvOrDefault_ReturnsFallback_WhenEnvUnset()
        {
            Environment.SetEnvironmentVariable("NRO_DB_HOST", null);
            var result = Manager.GetEnvOrDefault("NRO_DB_HOST", "postgres");
            Assert.Equal("postgres", result);
        }

        [Fact]
        public void GetEnvOrDefault_ReturnsFallback_WhenEnvWhitespace()
        {
            Environment.SetEnvironmentVariable("NRO_DB_HOST", "   ");
            var result = Manager.GetEnvOrDefault("NRO_DB_HOST", "postgres");
            Assert.Equal("postgres", result);
        }

        [Fact]
        public void GetEnvOrDefault_ReturnsTrimmedValue_WhenEnvSet()
        {
            Environment.SetEnvironmentVariable("NRO_DB_HOST", "  localhost  ");
            var result = Manager.GetEnvOrDefault("NRO_DB_HOST", "postgres");
            Assert.Equal("localhost", result);
        }

        [Fact]
        public void ApplyDatabaseEnvOverrides_OverridesAllFields_WhenEnvVarsSet()
        {
            Manager.MySqlHost = "postgres";
            Manager.MySqlPort = 5432;
            Manager.MySqlUsername = "nro";
            Manager.MySqlPassword = "nro_password";
            Manager.MySqlDBData = "nro_9sao_data";
            Manager.MySqlDBAccount = "nro_9sao_acc";

            Environment.SetEnvironmentVariable("NRO_DB_HOST", "127.0.0.1");
            Environment.SetEnvironmentVariable("NRO_DB_PORT", "5433");
            Environment.SetEnvironmentVariable("NRO_DB_USER", "custom_user");
            Environment.SetEnvironmentVariable("NRO_DB_PASSWORD", "custom_pass");
            Environment.SetEnvironmentVariable("NRO_DB_DATA", "custom_data");
            Environment.SetEnvironmentVariable("NRO_DB_ACCOUNT", "custom_acc");

            Manager.ApplyDatabaseEnvOverrides();

            Assert.Equal("127.0.0.1", Manager.MySqlHost);
            Assert.Equal(5433, Manager.MySqlPort);
            Assert.Equal("custom_user", Manager.MySqlUsername);
            Assert.Equal("custom_pass", Manager.MySqlPassword);
            Assert.Equal("custom_data", Manager.MySqlDBData);
            Assert.Equal("custom_acc", Manager.MySqlDBAccount);
        }

        [Fact]
        public void ApplyDatabaseEnvOverrides_KeepsExistingPort_WhenEnvPortInvalid()
        {
            Manager.MySqlPort = 5432;
            Environment.SetEnvironmentVariable("NRO_DB_PORT", "not_a_number");

            Manager.ApplyDatabaseEnvOverrides();

            Assert.Equal(5432, Manager.MySqlPort);
        }
    }
}
