using GestionEventosUniversidad.Data;
using GestionEventosUniversidad.Models;
using GestionEventosUniversidad.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace GestionEventosUniversidad.Services;

/// <summary>Datos mínimos de la sesión que viajan dentro de la cookie.</summary>
public sealed record UsuarioSesion(int Id, string Nombre, string Correo, string Rol);

public interface IUsuarioService
{
    Task RegistrarAsync(RegistroViewModel modelo, CancellationToken cancellationToken = default);
    Task<UsuarioSesion?> AutenticarAsync(string correo, string password, CancellationToken cancellationToken = default);
    Task<string?> ObtenerCarreraAsync(int usuarioId, CancellationToken cancellationToken = default);
    Task RegistrarOrganizadorAsync(OrganizadorViewModel modelo, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Administrador>> ListarOrganizadoresAsync(CancellationToken cancellationToken = default);
}

public sealed class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepository _repository;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public UsuarioService(IUsuarioRepository repository, IPasswordHasher<Usuario> passwordHasher)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
    }

    public async Task RegistrarAsync(RegistroViewModel modelo, CancellationToken cancellationToken = default)
    {
        var nombre = modelo.NombreCompleto.Trim();
        var correo = NormalizarCorreo(modelo.CorreoElectronico);
        var carrera = string.IsNullOrWhiteSpace(modelo.CarreraDepartamento) ? null : modelo.CarreraDepartamento.Trim();

        // El servidor cifra la contraseña y el SP fuerza el rol Alumno: el cliente no decide privilegios.
        var usuario = new Usuario { NombreCompleto = nombre, CorreoElectronico = correo };
        var passwordHash = _passwordHasher.HashPassword(usuario, modelo.Password);

        await _repository.RegistrarAsync(nombre, correo, passwordHash, carrera, cancellationToken);
    }

    public async Task<UsuarioSesion?> AutenticarAsync(string correo, string password, CancellationToken cancellationToken = default)
    {
        var correoNormalizado = NormalizarCorreo(correo);
        var cuenta = await _repository.ObtenerParaAccesoAsync(correoNormalizado, cancellationToken);
        if (cuenta is null || !cuenta.Activo)
        {
            return null;
        }

        var referencia = new Usuario { UsuarioID = cuenta.Id, NombreCompleto = cuenta.Nombre, CorreoElectronico = cuenta.Correo };
        var resultado = _passwordHasher.VerifyHashedPassword(referencia, cuenta.Hash, password);

        if (resultado == PasswordVerificationResult.Failed)
        {
            return null;
        }

        // Si la política de hash mejoró, se recalcula en este mismo acceso sin que la persona lo note.
        if (resultado == PasswordVerificationResult.SuccessRehashNeeded)
        {
            var nuevoHash = _passwordHasher.HashPassword(referencia, password);
            await _repository.ActualizarHashAsync(cuenta.Id, cuenta.Rol, nuevoHash, cancellationToken);
        }

        return new UsuarioSesion(cuenta.Id, cuenta.Nombre, cuenta.Correo, cuenta.Rol);
    }

    public async Task<string?> ObtenerCarreraAsync(int usuarioId, CancellationToken cancellationToken = default)
    {
        var usuario = await _repository.ObtenerPorIdAsync(usuarioId, cancellationToken);
        return usuario?.CarreraDepartamento;
    }

    public async Task RegistrarOrganizadorAsync(OrganizadorViewModel modelo, CancellationToken cancellationToken = default)
    {
        var nombre = modelo.Nombre.Trim();
        var correo = NormalizarCorreo(modelo.CorreoElectronico);
        var hash = _passwordHasher.HashPassword(new Usuario { NombreCompleto = nombre, CorreoElectronico = correo }, modelo.Password);
        await _repository.RegistrarAdministradorAsync(nombre, correo, hash, cancellationToken);
    }

    public Task<IReadOnlyList<Administrador>> ListarOrganizadoresAsync(CancellationToken cancellationToken = default) =>
        _repository.ListarAdministradoresAsync(cancellationToken);

    private static string NormalizarCorreo(string correo) => correo.Trim().ToLowerInvariant();
}
