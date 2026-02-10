using SYSCH.Domain.Turno.DTO;

namespace SYSCH.Application.Contract.Persistences;

public interface ITurnoRepository
{
    public Task<bool> Add();
    public Task<bool> Update();
    public Task<IEnumerable<DtoConsulTurno>> GetAllTurnos();
    public Task<IEnumerable<DtoCatTurno>> GetCatTurnos();
}
