using MediatR;
using SYSCH.Application.Contract.Persistences;
using SYSCH.Domain;
using SYSCH.Domain.Turno.DTO;

namespace SYSCH.Application.Features.Turno.Query;

#region Query
public record GetAllTurnoQuery : IRequest<DtoResponse<IEnumerable<DtoConsulTurno>>>;

#endregion

#region Handler

public class GetAllTurnoQueryHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetAllTurnoQuery, DtoResponse<IEnumerable<DtoConsulTurno>>>
{
    public async Task<DtoResponse<IEnumerable<DtoConsulTurno>>> Handle(GetAllTurnoQuery request, CancellationToken cancellationToken)
    {
        IEnumerable<DtoConsulTurno> enuDatos = await _unitOfWork.TurnoRepository.GetAllTurnos();
        DtoResponse<IEnumerable<DtoConsulTurno>> rsp = new();

        if (enuDatos.Any())
        {
            rsp.Status = true;
            rsp.Value = enuDatos;
        }
        else
        {
            rsp.Status = false;
            rsp.Msg = "No se encontro información";
        }

        return rsp;
    }
}

#endregion