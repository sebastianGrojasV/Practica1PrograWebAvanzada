using Practica1PrograWebAvanzada.DAL.Interfaces;
using Practica1PrograWebAvanzada.Entities;

namespace Practica1PrograWebAvanzada.DAL.Repositories;

public class ClienteRepository : IClienteRepository
{
    private static readonly object Sync = new();
    private static readonly List<Cliente> Clientes = [];

    private static int _nextClienteId = 1;
    private static int _nextTelefonoId = 1;

    public List<Cliente> GetAll()
    {
        lock (Sync)
        {
            return Clientes.Select(CloneCliente).ToList();
        }
    }

    public Cliente? GetById(int id)
    {
        lock (Sync)
        {
            var cliente = Clientes.FirstOrDefault(c => c.Id == id);
            return cliente is null ? null : CloneCliente(cliente);
        }
    }

    public void Add(Cliente cliente)
    {
        lock (Sync)
        {
            var nuevoCliente = CloneCliente(cliente);
            nuevoCliente.Id = _nextClienteId++;
            nuevoCliente.Telefonos ??= [];

            foreach (var telefono in nuevoCliente.Telefonos)
            {
                telefono.Id = _nextTelefonoId++;
                telefono.ClienteId = nuevoCliente.Id;
            }

            Clientes.Add(nuevoCliente);
        }
    }

    public bool Update(Cliente cliente)
    {
        lock (Sync)
        {
            var clienteActual = Clientes.FirstOrDefault(c => c.Id == cliente.Id);
            if (clienteActual is null)
            {
                return false;
            }

            clienteActual.Cedula = cliente.Cedula;
            clienteActual.Nombre = cliente.Nombre;
            clienteActual.Correo = cliente.Correo;

            clienteActual.Telefonos ??= [];
            var telefonosEntrantes = (cliente.Telefonos ?? []).Select(CloneTelefono).ToList();

            var idsEntrantes = telefonosEntrantes
                .Where(t => t.Id > 0)
                .Select(t => t.Id)
                .ToHashSet();

            clienteActual.Telefonos.RemoveAll(t => t.Id > 0 && !idsEntrantes.Contains(t.Id));

            foreach (var telefono in telefonosEntrantes)
            {
                if (telefono.Id > 0)
                {
                    var existente = clienteActual.Telefonos.FirstOrDefault(t => t.Id == telefono.Id);
                    if (existente is not null)
                    {
                        existente.Numero = telefono.Numero;
                        existente.ClienteId = clienteActual.Id;
                    }

                    continue;
                }

                telefono.Id = _nextTelefonoId++;
                telefono.ClienteId = clienteActual.Id;
                clienteActual.Telefonos.Add(telefono);
            }

            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (Sync)
        {
            var removed = Clientes.RemoveAll(c => c.Id == id);
            return removed > 0;
        }
    }

    private static Cliente CloneCliente(Cliente cliente)
    {
        return new Cliente
        {
            Id = cliente.Id,
            Cedula = cliente.Cedula,
            Nombre = cliente.Nombre,
            Correo = cliente.Correo,
            Telefonos = (cliente.Telefonos ?? []).Select(CloneTelefono).ToList()
        };
    }

    private static Telefono CloneTelefono(Telefono telefono)
    {
        return new Telefono
        {
            Id = telefono.Id,
            ClienteId = telefono.ClienteId,
            Numero = telefono.Numero
        };
    }
}
