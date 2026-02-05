using Microsoft.AspNetCore.Mvc;
using Practica1PrograWebAvanzada.BLL.Interfaces;
using Practica1PrograWebAvanzada.Entities;
using Practica1PrograWebAvanzada.Web.ViewModels;

namespace Practica1PrograWebAvanzada.Web.Controllers
{
    public class ClientesController : Controller
    {
        private readonly IClienteService _service;

        public ClientesController(IClienteService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var clientes = _service.GetAll();
            return View(clientes);
        }

        public IActionResult Details(int id)
        {
            var cliente = _service.GetById(id);
            if (cliente == null) return NotFound();

            return View(cliente);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var vm = new ClienteFormVM
            {
                Telefonos = new List<TelefonoVM> { new TelefonoVM() }
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ClienteFormVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            try
            {
                var entity = MapToEntity(vm);
                _service.Add(entity);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(vm);
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var cliente = _service.GetById(id);
            if (cliente == null) return NotFound();

            var vm = MapToVM(cliente);

            if (vm.Telefonos.Count == 0)
                vm.Telefonos.Add(new TelefonoVM());

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, ClienteFormVM vm)
        {
            if (id != vm.Id) return BadRequest();
            if (!ModelState.IsValid) return View(vm);

            try
            {
                var entity = MapToEntity(vm);
                var ok = _service.Update(entity);

                if (!ok) return NotFound();

                return RedirectToAction(nameof(Details), new { id = vm.Id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(vm);
            }
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var cliente = _service.GetById(id);
            if (cliente == null) return NotFound();

            return View(cliente);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var ok = _service.Delete(id);
            if (!ok) return NotFound();

            return RedirectToAction(nameof(Index));
        }

        private static Cliente MapToEntity(ClienteFormVM vm)
        {
            return new Cliente
            {
                Id = vm.Id,
                Cedula = vm.Cedula ?? "",
                Nombre = vm.Nombre ?? "",
                Correo = vm.Correo ?? "",
                Telefonos = (vm.Telefonos ?? new List<TelefonoVM>())
                    .Where(t => t != null)
                    .Select(t => new Telefono
                    {
                        Id = t.Id,
                        Numero = t.Numero ?? ""
                    })
                    .ToList()
            };
        }

        private static ClienteFormVM MapToVM(Cliente c)
        {
            return new ClienteFormVM
            {
                Id = c.Id,
                Cedula = c.Cedula,
                Nombre = c.Nombre,
                Correo = c.Correo,
                Telefonos = (c.Telefonos ?? new List<Telefono>())
                    .Select(t => new TelefonoVM
                    {
                        Id = t.Id,
                        Numero = t.Numero
                    })
                    .ToList()
            };
        }
    }
}
