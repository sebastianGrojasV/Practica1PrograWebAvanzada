using Microsoft.AspNetCore.Mvc;
using Practica1PrograWebAvanzada.BLL.Interfaces;
using Practica1PrograWebAvanzada.Entities;
using Practica1PrograWebAvanzada.Web.ViewModels;

namespace Practica1PrograWebAvanzada.Web.Controllers;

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
        return cliente is null ? NotFound() : View(cliente);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new ClienteFormVM
        {
            Telefonos = [new TelefonoVM()]
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(ClienteFormVM vm)
    {
        if (!ModelState.IsValid)
        {
            EnsureTelefonoRows(vm);
            return View(vm);
        }

        try
        {
            _service.Add(MapToEntity(vm));
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            EnsureTelefonoRows(vm);
            return View(vm);
        }
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var cliente = _service.GetById(id);
        if (cliente is null)
        {
            return NotFound();
        }

        var vm = MapToVM(cliente);
        EnsureTelefonoRows(vm);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, ClienteFormVM vm)
    {
        if (id != vm.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            EnsureTelefonoRows(vm);
            return View(vm);
        }

        try
        {
            var ok = _service.Update(MapToEntity(vm));
            if (!ok)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Details), new { id = vm.Id });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            EnsureTelefonoRows(vm);
            return View(vm);
        }
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var cliente = _service.GetById(id);
        return cliente is null ? NotFound() : View(cliente);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeletePost(int id)
    {
        var ok = _service.Delete(id);
        return ok ? RedirectToAction(nameof(Index)) : NotFound();
    }

    private static void EnsureTelefonoRows(ClienteFormVM vm)
    {
        vm.Telefonos ??= [];
        if (vm.Telefonos.Count == 0)
        {
            vm.Telefonos.Add(new TelefonoVM());
        }
    }

    private static Cliente MapToEntity(ClienteFormVM vm)
    {
        return new Cliente
        {
            Id = vm.Id,
            Cedula = vm.Cedula?.Trim() ?? string.Empty,
            Nombre = vm.Nombre?.Trim() ?? string.Empty,
            Correo = vm.Correo?.Trim() ?? string.Empty,
            Telefonos = (vm.Telefonos ?? [])
                .Where(t => t is not null)
                .Select(t => new Telefono
                {
                    Id = t.Id,
                    Numero = t.Numero?.Trim() ?? string.Empty
                })
                .ToList()
        };
    }

    private static ClienteFormVM MapToVM(Cliente cliente)
    {
        return new ClienteFormVM
        {
            Id = cliente.Id,
            Cedula = cliente.Cedula,
            Nombre = cliente.Nombre,
            Correo = cliente.Correo,
            Telefonos = (cliente.Telefonos ?? [])
                .Select(t => new TelefonoVM
                {
                    Id = t.Id,
                    Numero = t.Numero
                })
                .ToList()
        };
    }
}
