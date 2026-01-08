using System.Data;
using Dapper;
using SYSCH.Application.Contract.Persistences;
using SYSCH.Application.Data;
using SYSCH.Domain.Turno.DTO;

namespace SYSCH.Infrastructure.Repository;

public class TurnoRepository(ISqlDbConnection sqlDbConnection) : ITurnoRepository
{
    public Task<bool> Add()
    {
        throw new NotImplementedException();
    }

    public async Task<IEnumerable<DtoConsulTurno>> GetAllTurnos()
    {
        const string SQLScript = @"SELECT IdTurno,
                                          UPPER(Descrip) AS Turno,
                                          HInicio,
                                          HFin
                                   FROM TURNO";

        using var conn = sqlDbConnection.GetDbConnection();

        IEnumerable<DtoConsulTurno> enuDatos = (await conn.QueryAsync<DtoConsulTurno>(SQLScript, null, commandType: CommandType.Text)).OrderBy(x => x.HInicio);

        return enuDatos;
    }

    public Task<bool> Update()
    {
        throw new NotImplementedException();
    }
}
