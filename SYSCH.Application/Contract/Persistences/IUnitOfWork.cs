namespace SYSCH.Application.Contract.Persistences;

public interface IUnitOfWork
{
    ITurnoRepository TurnoRepository { get; }
}
