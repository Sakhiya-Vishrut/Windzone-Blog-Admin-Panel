using Npgsql;
using System;
using MetacortexITAdminPanel.Common;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetacortexITAdminPanel.Data.Repository
{
    public interface IDapperService
    {
        object ExecuteScalar(string commandText, object? param = null, NpgsqlTransaction? transaction = null, int? commandTimeout = null, string connectionString = "");

        IEnumerable<T> ExecuteQuery<T>(string query, object? param = null, string connectionString = "");
        object Execute(string commandText, object? param = null, NpgsqlTransaction? transaction = null, int? commandTimeout = null, string connectionString = "");
    }
}
