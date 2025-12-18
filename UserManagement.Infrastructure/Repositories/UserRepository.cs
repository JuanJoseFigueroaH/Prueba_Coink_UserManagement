using System.Data;
using Dapper;
using Npgsql;
using NpgsqlTypes;
using UserManagement.Domain.Entities;
using UserManagement.Domain.Interfaces;
using UserManagement.Infrastructure.Data;

namespace UserManagement.Infrastructure.Repositories;


public class UserRepository : IUserRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public UserRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public async Task<(int UserId, string Message, int ResultCode)> RegisterUserAsync(
        string Name,
        string Phone,
        int CountryId,
        int StateId,
        int CityId,
        string Address)
    {
        using var connection = _connectionFactory.CreateConnection();
        
        var parameters = new DynamicParameters();
        parameters.Add("p_name", Name);
        parameters.Add("p_phone", Phone);
        parameters.Add("p_country_id", CountryId);
        parameters.Add("p_state_id", StateId);
        parameters.Add("p_city_id", CityId);
        parameters.Add("p_address", Address);
        parameters.Add("p_user_id", dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
        parameters.Add("p_mensaje", dbType: DbType.String, size: 500, direction: ParameterDirection.InputOutput);
        parameters.Add("p_codigo_resultado", dbType: DbType.Int32, direction: ParameterDirection.InputOutput);

        await connection.ExecuteAsync(
            "CALL sp_register_user(@p_name, @p_phone, @p_country_id, @p_state_id, @p_city_id, @p_address, @p_user_id, @p_mensaje, @p_codigo_resultado)",
            parameters,
            commandType: CommandType.Text
        );

        return (
            parameters.Get<int>("p_user_id"),
            parameters.Get<string>("p_mensaje") ?? "Error desconocido",
            parameters.Get<int>("p_codigo_resultado")
        );
    }

    public async Task<User?> GetUserByIdAsync(int UserId)
    {
        var connection = (NpgsqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync();
        
        using var transaction = await connection.BeginTransactionAsync();

        using var cmd = new NpgsqlCommand("CALL sp_get_user_by_id(@p_user_id, @p_cursor)", connection, transaction);
        cmd.Parameters.AddWithValue("p_user_id", UserId);
        var cursorParam = new NpgsqlParameter("p_cursor", NpgsqlDbType.Refcursor) 
        { 
            Direction = ParameterDirection.InputOutput, 
            Value = "user_cursor" 
        };
        cmd.Parameters.Add(cursorParam);
        await cmd.ExecuteNonQueryAsync();

        var resultado = await connection.QueryFirstOrDefaultAsync<UsuarioDb>(
            "FETCH ALL IN \"user_cursor\"",
            transaction: transaction,
            commandType: CommandType.Text
        );

        await transaction.CommitAsync();
        await connection.CloseAsync();

        if (resultado == null)
            return null;

        return MapearUsuarioDbAEntidad(resultado);
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        var connection = (NpgsqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync();
        
        using var transaction = await connection.BeginTransactionAsync();

        using var cmd = new NpgsqlCommand("CALL sp_get_all_users(@p_cursor)", connection, transaction);
        var cursorParam = new NpgsqlParameter("p_cursor", NpgsqlDbType.Refcursor) 
        { 
            Direction = ParameterDirection.InputOutput, 
            Value = "users_cursor" 
        };
        cmd.Parameters.Add(cursorParam);
        await cmd.ExecuteNonQueryAsync();

        var resultados = await connection.QueryAsync<UsuarioDb>(
            "FETCH ALL IN \"users_cursor\"",
            transaction: transaction,
            commandType: CommandType.Text
        );

        await transaction.CommitAsync();
        await connection.CloseAsync();

        return resultados.Select(MapearUsuarioDbAEntidad).ToList();
    }

    public async Task<(string Message, int ResultCode)> UpdateUserAsync(
        int UserId,
        string Name,
        string Phone,
        int CountryId,
        int StateId,
        int CityId,
        string Address)
    {
        using var connection = _connectionFactory.CreateConnection();
        
        var parameters = new DynamicParameters();
        parameters.Add("p_user_id", UserId);
        parameters.Add("p_name", Name);
        parameters.Add("p_phone", Phone);
        parameters.Add("p_country_id", CountryId);
        parameters.Add("p_state_id", StateId);
        parameters.Add("p_city_id", CityId);
        parameters.Add("p_address", Address);
        parameters.Add("p_mensaje", dbType: DbType.String, size: 500, direction: ParameterDirection.InputOutput);
        parameters.Add("p_codigo_resultado", dbType: DbType.Int32, direction: ParameterDirection.InputOutput);

        await connection.ExecuteAsync(
            "CALL sp_update_user(@p_user_id, @p_name, @p_phone, @p_country_id, @p_state_id, @p_city_id, @p_address, @p_mensaje, @p_codigo_resultado)",
            parameters,
            commandType: CommandType.Text
        );

        return (
            parameters.Get<string>("p_mensaje") ?? "Error desconocido",
            parameters.Get<int>("p_codigo_resultado")
        );
    }

    public async Task<(string Message, int ResultCode)> DeleteUserAsync(int UserId)
    {
        using var connection = _connectionFactory.CreateConnection();
        
        var parameters = new DynamicParameters();
        parameters.Add("p_user_id", UserId);
        parameters.Add("p_mensaje", dbType: DbType.String, size: 500, direction: ParameterDirection.InputOutput);
        parameters.Add("p_codigo_resultado", dbType: DbType.Int32, direction: ParameterDirection.InputOutput);

        await connection.ExecuteAsync(
            "CALL sp_delete_user(@p_user_id, @p_mensaje, @p_codigo_resultado)",
            parameters,
            commandType: CommandType.Text
        );

        return (
            parameters.Get<string>("p_mensaje") ?? "Error desconocido",
            parameters.Get<int>("p_codigo_resultado")
        );
    }

    private User MapearUsuarioDbAEntidad(UsuarioDb usuarioDb)
    {
        return new User
        {
            UserId = usuarioDb.user_id,
            Name = usuarioDb.name,
            Phone = usuarioDb.phone,
            CountryId = usuarioDb.country_id,
            CountryName = usuarioDb.country_name,
            StateId = usuarioDb.state_id,
            StateName = usuarioDb.state_name,
            CityId = usuarioDb.city_id,
            CityName = usuarioDb.city_name,
            Address = usuarioDb.address,
            Active = usuarioDb.active,
            CreatedAt = usuarioDb.created_at,
            UpdatedAt = usuarioDb.updated_at
        };
    }

    private class UsuarioDb
    {
        public int user_id { get; set; }
        public string name { get; set; } = string.Empty;
        public string phone { get; set; } = string.Empty;
        public int country_id { get; set; }
        public string country_name { get; set; } = string.Empty;
        public int state_id { get; set; }
        public string state_name { get; set; } = string.Empty;
        public int city_id { get; set; }
        public string city_name { get; set; } = string.Empty;
        public string address { get; set; } = string.Empty;
        public bool active { get; set; }
        public DateTime created_at { get; set; }
        public DateTime updated_at { get; set; }
    }
}
