using GestionEventosUniversidad.Data;
using GestionEventosUniversidad.Models;
using GestionEventosUniversidad.ViewModels;

namespace GestionEventosUniversidad.Services;

public interface IEventoService
{
    Task<IReadOnlyList<Evento>> ListarAsync(int? usuarioId, string? categoria, string? buscar, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Evento>> ProximosAsync(int? usuarioId, int cantidad, CancellationToken cancellationToken = default);
    Task<Evento?> ObtenerAsync(int eventoId, int? usuarioId, CancellationToken cancellationToken = default);
    Task<int> PublicarAsync(int administradorId, EventoFormViewModel modelo, CancellationToken cancellationToken = default);
    Task ActualizarAsync(int administradorId, int eventoId, EventoFormViewModel modelo, CancellationToken cancellationToken = default);
    Task RetirarAsync(int administradorId, int eventoId, CancellationToken cancellationToken = default);

    Task RegistrarInteresAsync(int usuarioId, int eventoId, CancellationToken cancellationToken = default);
    Task CancelarRegistroAsync(int usuarioId, int eventoId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RegistroEvento>> MisRegistrosAsync(int usuarioId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ReporteEventoItem>> ReporteAsync(CancellationToken cancellationToken = default);
    Task<ResumenPortada> ResumenAsync(CancellationToken cancellationToken = default);
    Task<CalendarioViewModel> ObtenerCalendarioAsync(int? anio, int? mes, int? usuarioId, CancellationToken cancellationToken = default);
}

/// <summary>Reglas de negocio de eventos: el servicio decide qué se puede hacer; la base es la última línea.</summary>
public sealed class EventoService : IEventoService
{
    private readonly IEventoRepository _repository;

    public EventoService(IEventoRepository repository) => _repository = repository;

    public Task<IReadOnlyList<Evento>> ListarAsync(int? usuarioId, string? categoria, string? buscar, CancellationToken cancellationToken = default) =>
        _repository.ListarAsync(usuarioId, Limpiar(categoria), Limpiar(buscar), false, null, cancellationToken);

    public Task<IReadOnlyList<Evento>> ProximosAsync(int? usuarioId, int cantidad, CancellationToken cancellationToken = default) =>
        _repository.ListarAsync(usuarioId, null, null, true, cantidad, cancellationToken);

    public Task<Evento?> ObtenerAsync(int eventoId, int? usuarioId, CancellationToken cancellationToken = default)
    {
        if (eventoId <= 0)
        {
            return Task.FromResult<Evento?>(null);
        }

        return _repository.ObtenerPorIdAsync(eventoId, usuarioId, cancellationToken);
    }

    public async Task<int> PublicarAsync(int administradorId, EventoFormViewModel modelo, CancellationToken cancellationToken = default)
    {
        ValidarId(administradorId, nameof(administradorId));

        if (modelo.FechaHora is null || modelo.FechaHora.Value <= DateTime.Now)
        {
            throw new ReglaNegocioException("La fecha y hora del evento debe ser posterior al momento actual.");
        }

        await ValidarHorarioLibreAsync(modelo.FechaHora.Value, null, cancellationToken);

        return await _repository.CrearAsync(
            administradorId,
            modelo.Nombre.Trim(),
            modelo.Descripcion.Trim(),
            modelo.FechaHora.Value,
            modelo.Lugar.Trim(),
            modelo.Organizador.Trim(),
            modelo.Categoria.Trim(),
            cancellationToken);
    }

    public async Task ActualizarAsync(int administradorId, int eventoId, EventoFormViewModel modelo, CancellationToken cancellationToken = default)
    {
        ValidarId(administradorId, nameof(administradorId));
        ValidarId(eventoId, nameof(eventoId));

        if (modelo.FechaHora is null)
        {
            throw new ReglaNegocioException("Indica la fecha y hora del evento.");
        }

        await ValidarHorarioLibreAsync(modelo.FechaHora.Value, eventoId, cancellationToken);

        // La regla "fecha futura solo si la fecha cambió" la aplica el procedimiento.
        await _repository.ActualizarAsync(
            administradorId,
            eventoId,
            modelo.Nombre.Trim(),
            modelo.Descripcion.Trim(),
            modelo.FechaHora.Value,
            modelo.Lugar.Trim(),
            modelo.Organizador.Trim(),
            modelo.Categoria.Trim(),
            cancellationToken);
    }

    public Task RetirarAsync(int administradorId, int eventoId, CancellationToken cancellationToken = default)
    {
        ValidarId(administradorId, nameof(administradorId));
        ValidarId(eventoId, nameof(eventoId));
        return _repository.RetirarAsync(administradorId, eventoId, cancellationToken);
    }

    public Task RegistrarInteresAsync(int usuarioId, int eventoId, CancellationToken cancellationToken = default)
    {
        ValidarId(usuarioId, nameof(usuarioId));
        ValidarId(eventoId, nameof(eventoId));
        return _repository.RegistrarInteresAsync(usuarioId, eventoId, cancellationToken);
    }

    public Task CancelarRegistroAsync(int usuarioId, int eventoId, CancellationToken cancellationToken = default)
    {
        ValidarId(usuarioId, nameof(usuarioId));
        ValidarId(eventoId, nameof(eventoId));
        return _repository.CancelarRegistroAsync(usuarioId, eventoId, cancellationToken);
    }

    public Task<IReadOnlyList<RegistroEvento>> MisRegistrosAsync(int usuarioId, CancellationToken cancellationToken = default)
    {
        ValidarId(usuarioId, nameof(usuarioId));
        return _repository.ListarRegistrosUsuarioAsync(usuarioId, cancellationToken);
    }

    public Task<IReadOnlyList<ReporteEventoItem>> ReporteAsync(CancellationToken cancellationToken = default) =>
        _repository.ReporteAsync(cancellationToken);

    public Task<ResumenPortada> ResumenAsync(CancellationToken cancellationToken = default) =>
        _repository.ResumenPortadaAsync(cancellationToken);

    /// <summary>Arma la cuadrícula del mes (semanas de lunes a domingo) con los eventos de cada día.</summary>
    public async Task<CalendarioViewModel> ObtenerCalendarioAsync(int? anio, int? mes, int? usuarioId, CancellationToken cancellationToken = default)
    {
        var hoy = DateTime.Today;
        var anioValido = anio is >= 2000 and <= 2100 ? anio.Value : hoy.Year;
        var mesValido = mes is >= 1 and <= 12 ? mes.Value : hoy.Month;

        var primero = new DateTime(anioValido, mesValido, 1);
        var desfase = ((int)primero.DayOfWeek + 6) % 7; // lunes = 0
        var inicioCuadricula = primero.AddDays(-desfase);
        var semanas = (int)Math.Ceiling((desfase + DateTime.DaysInMonth(anioValido, mesValido)) / 7.0);
        var finCuadricula = inicioCuadricula.AddDays(semanas * 7);

        var eventos = await _repository.ListarPorRangoAsync(inicioCuadricula, finCuadricula, usuarioId, cancellationToken);
        var porDia = eventos.GroupBy(e => e.FechaHora.Date).ToDictionary(g => g.Key, g => g.OrderBy(e => e.FechaHora).ToList());

        var modelo = new CalendarioViewModel
        {
            Primero = primero,
            EventosDelMes = eventos.Count(e => e.FechaHora.Year == anioValido && e.FechaHora.Month == mesValido)
        };

        for (var semana = 0; semana < semanas; semana++)
        {
            var fila = new List<DiaCalendario>();
            for (var dia = 0; dia < 7; dia++)
            {
                var fecha = inicioCuadricula.AddDays(semana * 7 + dia);
                fila.Add(new DiaCalendario
                {
                    Fecha = fecha,
                    EsMesActual = fecha.Month == mesValido,
                    EsHoy = fecha == hoy,
                    Eventos = porDia.TryGetValue(fecha, out var lista) ? lista : new List<Evento>()
                });
            }

            modelo.Semanas.Add(fila);
        }

        return modelo;
    }

    /// <summary>No permite dos eventos en el mismo día y hora (minuto). Al editar se ignora el propio evento.</summary>
    private async Task ValidarHorarioLibreAsync(DateTime fechaHora, int? eventoIdExcluido, CancellationToken cancellationToken)
    {
        var inicioDia = fechaHora.Date;
        var eventosDelDia = await _repository.ListarPorRangoAsync(inicioDia, inicioDia.AddDays(1), null, cancellationToken);

        var minuto = RedondearAlMinuto(fechaHora);
        var ocupado = eventosDelDia.Any(e => e.EventoID != eventoIdExcluido && RedondearAlMinuto(e.FechaHora) == minuto);

        if (ocupado)
        {
            throw new ReglaNegocioException("Ya hay un evento publicado en esa fecha y hora. Elige otro horario.");
        }
    }

    private static DateTime RedondearAlMinuto(DateTime fecha) =>
        new(fecha.Ticks - fecha.Ticks % TimeSpan.TicksPerMinute, fecha.Kind);

    private static string? Limpiar(string? texto) => string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();

    private static void ValidarId(int id, string nombre)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nombre);
        }
    }
}
