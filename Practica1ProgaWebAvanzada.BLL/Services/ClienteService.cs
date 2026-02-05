using Practica1PrograWebAvanzada.BLL.Interfaces;
using Practica1PrograWebAvanzada.DAL.Interfaces;
using Practica1PrograWebAvanzada.Entities;

namespace Practica1PrograWebAvanzada.BLL.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _repo;

        public ClienteService(IClienteRepository repo)
        {
            _repo = repo;
        }

        public List<Cliente> GetAll()
        {
            return _repo.GetAll();
        }

        public Cliente? GetById(int id)
        {
            return _repo.GetById(id);
        }

        public void Add(Cliente cliente)
        {
            ValidarCliente(cliente);
            LimpiarTelefonos(cliente);
            _repo.Add(cliente);
        }

        public bool Update(Cliente cliente)
        {
            ValidarCliente(cliente);
            LimpiarTelefonos(cliente);
            return _repo.Update(cliente);
        }

        public bool Delete(int id)
        {
            return _repo.Delete(id);
        }

        private static void ValidarCliente(Cliente cliente)
        {
            if (cliente == null) throw new ArgumentNullException(nameof(cliente));

            if (string.IsNullOrWhiteSpace(cliente.Nombre))
                throw new Exception("El nombre es obligatorio.");

            if (string.IsNullOrWhiteSpace(cliente.Cedula))
                throw new Exception("La cedula es obligatoria.");

            if (cliente.Telefonos == null)
                cliente.Telefonos = new List<Telefono>();

            //valida telefonos vacios
            foreach (var t in cliente.Telefonos)
            {
                if (t == null) throw new Exception("Hay un telefono invalido.");
                if (string.IsNullOrWhiteSpace(t.Numero))
                    throw new Exception("No se permiten telefonos vacios.");
            }

            //opcional: evitar duplicados dentro del mismo cliente
            var duplicados = cliente.Telefonos
                .Select(t => (t.Numero ?? "").Trim())
                .Where(n => n.Length > 0)
                .GroupBy(n => n)
                .Any(g => g.Count() > 1);

            if (duplicados)
                throw new Exception("No se permiten telefonos duplicados para el mismo cliente.");
        }

        private static void LimpiarTelefonos(Cliente cliente)
        {
            cliente.Telefonos ??= new List<Telefono>();

            //quita filas vacias (por si el form manda inputs sin usar)
            cliente.Telefonos = cliente.Telefonos
                .Where(t => t != null && !string.IsNullOrWhiteSpace(t.Numero))
                .Select(t => new Telefono
                {
                    Id = t.Id,
                    ClienteId = t.ClienteId,
                    Numero = t.Numero.Trim()
                })
                .ToList();
        }
    }
}

