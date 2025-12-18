using System.Data;
using Dapper;
using Npgsql;
using NpgsqlTypes;
using UserManagement.Domain.Entities;
using UserManagement.Domain.Interfaces;
using UserManagement.Infrastructure.Data;

namespace UserManagement.Infrastructure.Repositories;


public class ParametricRepository : IParametricRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public ParametricRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public async Task<IEnumerable<Country>> GetCountriesAsync()
    {
        var connection = (NpgsqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync();
        
        using var transaction = await connection.BeginTransactionAsync();

        using var cmd = new NpgsqlCommand("CALL sp_get_countries(@p_cursor)", connection, transaction);
        var cursorParam = new NpgsqlParameter("p_cursor", NpgsqlDbType.Refcursor) 
        { 
            Direction = ParameterDirection.InputOutput, 
            Value = "countries_cursor" 
        };
        cmd.Parameters.Add(cursorParam);
        await cmd.ExecuteNonQueryAsync();

        var resultados = await connection.QueryAsync<PaisDb>(
            "FETCH ALL IN \"countries_cursor\"",
            transaction: transaction,
            commandType: CommandType.Text
        );

        await transaction.CommitAsync();
        await connection.CloseAsync();

        return resultados.Select(p => new Country
        {
            CountryId = p.country_id,
            CountryName = p.country_name,
            IsoCode = p.iso_code
        }).ToList();
    }

    public async Task<IEnumerable<State>> GetStatesByCountryAsync(int CountryId)
    {
        var connection = (NpgsqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync();
        
        using var transaction = await connection.BeginTransactionAsync();

        using var cmd = new NpgsqlCommand("CALL sp_get_states_by_country(@p_country_id, @p_cursor)", connection, transaction);
        cmd.Parameters.AddWithValue("p_country_id", CountryId);
        var cursorParam = new NpgsqlParameter("p_cursor", NpgsqlDbType.Refcursor) 
        { 
            Direction = ParameterDirection.InputOutput, 
            Value = "states_cursor" 
        };
        cmd.Parameters.Add(cursorParam);
        await cmd.ExecuteNonQueryAsync();

        var resultados = await connection.QueryAsync<DepartamentoDb>(
            "FETCH ALL IN \"states_cursor\"",
            transaction: transaction,
            commandType: CommandType.Text
        );

        await transaction.CommitAsync();
        await connection.CloseAsync();

        return resultados.Select(d => new State
        {
            StateId = d.state_id,
            StateName = d.state_name,
            StateCode = d.state_code
        }).ToList();
    }

    public async Task<IEnumerable<City>> GetCitiesByStateAsync(int StateId)
    {
        var connection = (NpgsqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync();
        
        using var transaction = await connection.BeginTransactionAsync();

        using var cmd = new NpgsqlCommand("CALL sp_get_cities_by_state(@p_state_id, @p_cursor)", connection, transaction);
        cmd.Parameters.AddWithValue("p_state_id", StateId);
        var cursorParam = new NpgsqlParameter("p_cursor", NpgsqlDbType.Refcursor) 
        { 
            Direction = ParameterDirection.InputOutput, 
            Value = "cities_cursor" 
        };
        cmd.Parameters.Add(cursorParam);
        await cmd.ExecuteNonQueryAsync();

        var resultados = await connection.QueryAsync<MunicipioDb>(
            "FETCH ALL IN \"cities_cursor\"",
            transaction: transaction,
            commandType: CommandType.Text
        );

        await transaction.CommitAsync();
        await connection.CloseAsync();

        return resultados.Select(m => new City
        {
            CityId = m.city_id,
            CityName = m.city_name,
            CityCode = m.city_code
        }).ToList();
    }

    private class PaisDb
    {
        public int country_id { get; set; }
        public string country_name { get; set; } = string.Empty;
        public string iso_code { get; set; } = string.Empty;
    }

    private class DepartamentoDb
    {
        public int state_id { get; set; }
        public string state_name { get; set; } = string.Empty;
        public string? state_code { get; set; }
    }

    private class MunicipioDb
    {
        public int city_id { get; set; }
        public string city_name { get; set; } = string.Empty;
        public string? city_code { get; set; }
    }
}
