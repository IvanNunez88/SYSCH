using System.Collections.Specialized;
using System.Data;
using Dapper;
using SYSCH.Application.Contract.Persistences;
using SYSCH.Application.Data;
using SYSCH.Domain.Turno.DTO;

namespace SYSCH.Infrastructure.Repository;

public class TurnoRepository(ISqlDbConnection sqlDbConnection) : ITurnoRepository
{

    private static readonly string DefaultCatalog = "[SELECCIONAR]";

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

    public async Task<IEnumerable<DtoCatTurno>> GetCatTurnos()
    {
        List<DtoCatTurno> lstDatos = [new DtoCatTurno(IdTurno: 0, Turno: DefaultCatalog)];

        const string SQLscript = @"SELECT IdTurno,
                                        CONCAT(Descrip, ' ', CONVERT(VARCHAR(20),CONVERT(datetime,HInicio),108), ' - ', CONVERT(VARCHAR(20),CONVERT(datetime,HFin),108)) AS Turno
                                  FROM TURNO";

        using var conn = sqlDbConnection.GetDbConnection();

        IEnumerable<DtoCatTurno> enuDatos = await conn.QueryAsync<DtoCatTurno>(SQLscript, null, commandType: CommandType.Text);

        lstDatos.AddRange(enuDatos);

        return lstDatos;
    }

    public Task<bool> Update()
    {
        throw new NotImplementedException();
    }
}
