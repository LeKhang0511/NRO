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
            var manager = (Manager)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(Manager));
            manager.MySqlHost = "postgres";
            manager.MySqlPort = 5432;
            manager.MySqlUsername = "nro";
            manager.MySqlPassword = "nro_password";
            manager.MySqlDBData = "nro_9sao_data";
            manager.MySqlDBAccount = "nro_9sao_acc";

            Environment.SetEnvironmentVariable("NRO_DB_HOST", "127.0.0.1");
            Environment.SetEnvironmentVariable("NRO_DB_PORT", "5433");
            Environment.SetEnvironmentVariable("NRO_DB_USER", "custom_user");
            Environment.SetEnvironmentVariable("NRO_DB_PASSWORD", "custom_pass");
            Environment.SetEnvironmentVariable("NRO_DB_DATA", "custom_data");
            Environment.SetEnvironmentVariable("NRO_DB_ACCOUNT", "custom_acc");

            manager.ApplyDatabaseEnvOverrides();

            Assert.Equal("127.0.0.1", manager.MySqlHost);
            Assert.Equal(5433, manager.MySqlPort);
            Assert.Equal("custom_user", manager.MySqlUsername);
            Assert.Equal("custom_pass", manager.MySqlPassword);
            Assert.Equal("custom_data", manager.MySqlDBData);
            Assert.Equal("custom_acc", manager.MySqlDBAccount);
        }

        [Fact]
        public void ApplyDatabaseEnvOverrides_KeepsExistingPort_WhenEnvPortInvalid()
        {
            var manager = (Manager)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(Manager));
            manager.MySqlPort = 5432;
            Environment.SetEnvironmentVariable("NRO_DB_PORT", "not_a_number");

            manager.ApplyDatabaseEnvOverrides();

            Assert.Equal(5432, manager.MySqlPort);
        }
    }
}
