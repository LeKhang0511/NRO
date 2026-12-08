using System;
using System.Data;
using Microsoft.Extensions.Configuration;
using Npgsql;
using NRO_Server.Application.Threading;

namespace NRO_Server.DatabaseManager
{
    public class DbContext
    {
        private static DbContext Instance;
        private NpgsqlConnectionStringBuilder _stringBuilder;
        public NpgsqlConnection Connection;

        public DbContext()
        {
            _stringBuilder = new NpgsqlConnectionStringBuilder();
            _stringBuilder.Host = Manager.gI().MySqlHost;
            _stringBuilder.Port = Manager.gI().MySqlPort;
            _stringBuilder.Username = Manager.gI().MySqlUsername;
            _stringBuilder.Password = Manager.gI().MySqlPassword;
        }

        public static DbContext gI()
        {
            if (Instance == null) Instance = new DbContext();
            return Instance;
        }

        public void ConnectToData()
        {
            Connection?.Close();
            _stringBuilder.Database = Manager.gI().MySqlDBData;
            Connection = new NpgsqlConnection(_stringBuilder.ToString());
            Connection.Open();
        }

        public void ConnectToAccount()
        {
            Connection?.Close();
            _stringBuilder.Database = Manager.gI().MySqlDBAccount;
            Connection = new NpgsqlConnection(_stringBuilder.ToString());
            Connection.Open();
        }

        public void CloseConnect()
        {
            Connection?.Close();
        }
    }
}