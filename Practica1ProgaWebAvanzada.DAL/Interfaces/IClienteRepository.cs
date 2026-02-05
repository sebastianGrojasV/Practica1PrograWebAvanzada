using Practica1PrograWebAvanzada.Entities;

namespace Practica1PrograWebAvanzada.DAL.Interfaces
{
    public interface IClienteRepository
    {
        List<Cliente> GetAll();
        Cliente? GetById(int id);
        void Add(Cliente cliente);
        bool Update(Cliente cliente);
        bool Delete(int id);
    }
}

