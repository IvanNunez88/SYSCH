using MediatR;
using SYSCH.Application.Contract.Persistences;
using SYSCH.Domain;
using SYSCH.Domain.Turno.DTO;

namespace SYSCH.Application.Features.Turno.Query;

#region Query
public class GetAllCatTurnoQuery : IRequest<DtoResponse<IEnumerable<DtoCatTurno>>>;

#endregion

#region Handler

public class GetAllCatTurnoQueryHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetAllCatTurnoQuery, DtoResponse<IEnumerable<DtoCatTurno>>>
{
    public async Task<DtoResponse<IEnumerable<DtoCatTurno>>> Handle(GetAllCatTurnoQuery request, CancellationToken cancellationToken)
    {
        IEnumerable<DtoCatTurno> enuDatos = await _unitOfWork.TurnoRepository.GetCatTurnos();
        DtoResponse<IEnumerable<DtoCatTurno>> rsp = new();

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