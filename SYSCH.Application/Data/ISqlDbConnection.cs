using System.Data;

namespace SYSCH.Application.Data;

public interface ISqlDbConnection
{
    IDbConnection GetDbConnection();
}
