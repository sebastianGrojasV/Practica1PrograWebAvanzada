using Practica1PrograWebAvanzada.Entities;
using Practica1PrograWebAvanzada.DAL.Interfaces;

namespace Practica1PrograWebAvanzada.DAL.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private static readonly object _lock = new();
        private static readonly List<Cliente> _clientes = new();

        private static int _nextClienteId = 1;
        private static int _nextTelefonoId = 1;

        public List<Cliente> GetAll()
        {
            lock (_lock)
            {
                return _clientes.Select(CloneCliente).ToList();
            }
        }

        public Cliente? GetById(int id)
        {
            lock (_lock)
            {
                var cli = _clientes.FirstOrDefault(x => x.Id == id);
                return cli == null ? null : CloneCliente(cli);
            }
        }

        public void Add(Cliente cliente)
        {
            lock (_lock)
            {
                cliente.Id = _nextClienteId++;

                if (cliente.Telefonos != null)
                {
                    foreach (var tel in cliente.Telefonos)
                    {
                        tel.Id = _nextTelefonoId++;
                        tel.ClienteId = cliente.Id;
                    }
                }
                else
                {
                    cliente.Telefonos = new List<Telefono>();
                }

                _clientes.Add(CloneCliente(cliente));
            }
        }

        public bool Update(Cliente cliente)
        {
            lock (_lock)
            {
                var index = _clientes.FindIndex(x => x.Id == cliente.Id);
                if (index < 0) return false;

                var actual = _clientes[index];

                actual.Nombre = cliente.Nombre;
                actual.Cedula = cliente.Cedula;
                actual.Correo = cliente.Correo;

                actual.Telefonos ??= new List<Telefono>();
                cliente.Telefonos ??= new List<Telefono>();

                var idsRecibidos = cliente.Telefonos.Where(t => t.Id > 0).Select(t => t.Id).ToHashSet();
                actual.Telefonos.RemoveAll(t => t.Id > 0 && !idsRecibidos.Contains(t.Id));

                foreach (var tel in cliente.Telefonos)
                {
                    if (tel.Id > 0)
                    {
                        var existente = actual.Telefonos.FirstOrDefault(t => t.Id == tel.Id);
                        if (existente != null)
                        {
                            existente.Numero = tel.Numero;
                        }
                    }
                    else
                    {
                        var nuevo = new Telefono
                        {
                            Id = _nextTelefonoId++,
                            ClienteId = actual.Id,
                            Numero = tel.Numero
                        };
                        actual.Telefonos.Add(nuevo);
                    }
                }

                return true;
            }
        }

        public bool Delete(int id)
        {
            lock (_lock)
            {
                var index = _clientes.FindIndex(x => x.Id == id);
                if (index < 0) return false;

                _clientes.RemoveAt(index);
                return true;
            }
        }

        private static Cliente CloneCliente(Cliente c)
        {
            return new Cliente
            {
                Id = c.Id,
                Cedula = c.Cedula,
                Nombre = c.Nombre,
                Correo = c.Correo,
                Telefonos = c.Telefonos?.Select(t => new Telefono
                {
                    Id = t.Id,
                    ClienteId = t.ClienteId,
                    Numero = t.Numero
                }).ToList() ?? new List<Telefono>()
            };
        }
    }
}
