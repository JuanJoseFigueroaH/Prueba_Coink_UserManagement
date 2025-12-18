using System.Data;

namespace UserManagement.Infrastructure.Data;


public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}
