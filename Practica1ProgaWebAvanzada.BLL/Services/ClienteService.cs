using Practica1PrograWebAvanzada.BLL.Interfaces;
using Practica1PrograWebAvanzada.DAL.Interfaces;
using Practica1PrograWebAvanzada.Entities;

namespace Practica1PrograWebAvanzada.BLL.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _repo;

    public ClienteService(IClienteRepository repo)
    {
        _repo = repo;
    }

    public List<Cliente> GetAll() => _repo.GetAll();

    public Cliente? GetById(int id) => _repo.GetById(id);

    public void Add(Cliente cliente)
    {
        ValidarCliente(cliente);
        cliente.Telefonos = LimpiarYNormalizarTelefonos(cliente.Telefonos);
        _repo.Add(cliente);
    }

    public bool Update(Cliente cliente)
    {
        ValidarCliente(cliente);
        cliente.Telefonos = LimpiarYNormalizarTelefonos(cliente.Telefonos);
        return _repo.Update(cliente);
    }

    public bool Delete(int id) => _repo.Delete(id);

    private static void ValidarCliente(Cliente? cliente)
    {
        if (cliente is null)
        {
            throw new ArgumentNullException(nameof(cliente));
        }

        if (string.IsNullOrWhiteSpace(cliente.Cedula))
        {
            throw new InvalidOperationException("La cédula es obligatoria.");
        }

        if (string.IsNullOrWhiteSpace(cliente.Nombre))
        {
            throw new InvalidOperationException("El nombre es obligatorio.");
        }

        var telefonos = cliente.Telefonos ?? [];
        if (telefonos.Any(t => t is null || string.IsNullOrWhiteSpace(t.Numero)))
        {
            throw new InvalidOperationException("No se permiten teléfonos vacíos.");
        }

        var numerosDuplicados = telefonos
            .Select(t => t.Numero.Trim())
            .GroupBy(n => n, StringComparer.OrdinalIgnoreCase)
            .Any(g => g.Count() > 1);

        if (numerosDuplicados)
        {
            throw new InvalidOperationException("No se permiten teléfonos duplicados para el mismo cliente.");
        }
    }

    private static List<Telefono> LimpiarYNormalizarTelefonos(List<Telefono>? telefonos)
    {
        return (telefonos ?? [])
            .Where(t => t is not null && !string.IsNullOrWhiteSpace(t.Numero))
            .Select(t => new Telefono
            {
                Id = t.Id,
                ClienteId = t.ClienteId,
                Numero = t.Numero.Trim()
            })
            .ToList();
    }
}
