namespace SYSCH.Domain.Turno.DTO;

public sealed record DtoConsulTurno
(
    byte IdTurno,
    string Turno,
    TimeSpan HInicio,
    TimeSpan HFin
);
