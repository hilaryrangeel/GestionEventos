using GestionEventosUniversidad.Data;
using GestionEventosUniversidad.Models;
using GestionEventosUniversidad.ViewModels;

namespace GestionEventosUniversidad.Services;

public interface IProyectoService
{
    Task<IReadOnlyList<Proyecto>> ListarAsync(string? buscar, int? cantidad, CancellationToken cancellationToken = default);
    Task<Proyecto?> ObtenerAsync(int proyectoId, CancellationToken cancellationToken = default);
    Task<Proyecto?> ObtenerParaEditarAsync(int usuarioId, int proyectoId, CancellationToken cancellationToken = default);
    Task<int> PublicarAsync(int usuarioId, ProyectoFormViewModel modelo, CancellationToken cancellationToken = default);
    Task ActualizarAsync(int usuarioId, int proyectoId, ProyectoFormViewModel modelo, CancellationToken cancellationToken = default);
    Task RetirarAsync(int cuentaId, bool esAdministrador, int proyectoId, CancellationToken cancellationToken = default);
}

public sealed class ProyectoService : IProyectoService
{
    private readonly IProyectoRepository _repository;

    public ProyectoService(IProyectoRepository repository) => _repository = repository;

    public Task<IReadOnlyList<Proyecto>> ListarAsync(string? buscar, int? cantidad, CancellationToken cancellationToken = default) =>
        _repository.ListarAsync(string.IsNullOrWhiteSpace(buscar) ? null : buscar.Trim(), cantidad, cancellationToken);

    public Task<Proyecto?> ObtenerAsync(int proyectoId, CancellationToken cancellationToken = default)
    {
        if (proyectoId <= 0)
        {
            return Task.FromResult<Proyecto?>(null);
        }

        return _repository.ObtenerPorIdAsync(proyectoId, cancellationToken);
    }

    /// <summary>Devuelve el proyecto solo si pertenece a la persona (el servicio verifica propiedad; el SP también).</summary>
    public async Task<Proyecto?> ObtenerParaEditarAsync(int usuarioId, int proyectoId, CancellationToken cancellationToken = default)
    {
        var proyecto = await ObtenerAsync(proyectoId, cancellationToken);
        return proyecto is not null && proyecto.UsuarioID == usuarioId ? proyecto : null;
    }

    public Task<int> PublicarAsync(int usuarioId, ProyectoFormViewModel modelo, CancellationToken cancellationToken = default)
    {
        ValidarId(usuarioId);
        return _repository.PublicarAsync(
            usuarioId,
            modelo.Nombre.Trim(),
            modelo.Descripcion.Trim(),
            modelo.CarreraDepartamento.Trim(),
            cancellationToken);
    }

    public Task ActualizarAsync(int usuarioId, int proyectoId, ProyectoFormViewModel modelo, CancellationToken cancellationToken = default)
    {
        ValidarId(usuarioId);
        ValidarId(proyectoId);
        return _repository.ActualizarAsync(
            usuarioId,
            proyectoId,
            modelo.Nombre.Trim(),
            modelo.Descripcion.Trim(),
            modelo.CarreraDepartamento.Trim(),
            cancellationToken);
    }

    public Task RetirarAsync(int cuentaId, bool esAdministrador, int proyectoId, CancellationToken cancellationToken = default)
    {
        ValidarId(cuentaId);
        ValidarId(proyectoId);
        return _repository.RetirarAsync(cuentaId, esAdministrador, proyectoId, cancellationToken);
    }

    private static void ValidarId(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id));
        }
    }
}
