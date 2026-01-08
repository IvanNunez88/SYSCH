using SYSCH.Application.Contract.Persistences;
using SYSCH.Application.Data;

namespace SYSCH.Infrastructure.Repository;

public class UnitOfWork(ISqlDbConnection sqlDbConnection) : IUnitOfWork
{
    private readonly ISqlDbConnection _sqlDbConnection = sqlDbConnection;

    private ITurnoRepository? _turnoRepository;

    public ITurnoRepository TurnoRepository => _turnoRepository ??= new TurnoRepository(_sqlDbConnection);
}
