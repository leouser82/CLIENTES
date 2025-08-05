using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Mvc;
using WebClientes.Models;
using WebClientes.Services;

namespace WebClientes.Controllers
{
    public class ClienteController : Controller
    {
        private readonly ClienteApiService _clienteApiService;

        public ClienteController()
        {
            _clienteApiService = new ClienteApiService();
        }

        // GET: Cliente
        public async Task<ActionResult> Index()
        {
            try
            {
                var clientes = await _clienteApiService.GetAllClientesAsync();
                return View(clientes);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error al obtener los clientes: " + ex.Message;
                return View(new List<Cliente>());
            }
        }

        // GET: Cliente/Details/5
        public async Task<ActionResult> Details(int id)
        {
            try
            {
                var cliente = await _clienteApiService.GetClienteByIdAsync(id);
                if (cliente == null)
                {
                    return HttpNotFound();
                }
                return View(cliente);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error al obtener el cliente: " + ex.Message;
                return View();
            }
        }

        // GET: Cliente/Create
        public ActionResult Create()
        {
            return View(new ClienteCreateModel());
        }

        // POST: Cliente/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(ClienteCreateModel cliente)
        {
            if (!ModelState.IsValid)
            {
                return View(cliente);
            }

            try
            {
                var nuevoCliente = await _clienteApiService.CreateClienteAsync(cliente);
                if (nuevoCliente != null)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("", "Error al crear el cliente. Puede que ya exista un cliente con ese DNI.");
                    return View(cliente);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al crear el cliente: " + ex.Message);
                return View(cliente);
            }
        }

        // GET: Cliente/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            try
            {
                var cliente = await _clienteApiService.GetClienteByIdAsync(id);
                if (cliente == null)
                {
                    return HttpNotFound();
                }

                var editModel = new ClienteCreateModel
                {
                    Nombre = cliente.Nombre,
                    Apellido = cliente.Apellido,
                    DNI = cliente.DNI,
                    Email = cliente.Email,
                    Telefono = cliente.Telefono,
                    Direccion = cliente.Direccion
                };

                return View(editModel);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error al obtener el cliente: " + ex.Message;
                return View();
            }
        }

        // POST: Cliente/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, ClienteCreateModel cliente)
        {
            if (!ModelState.IsValid)
            {
                return View(cliente);
            }

            try
            {
                var clienteActualizado = await _clienteApiService.UpdateClienteAsync(id, cliente);
                if (clienteActualizado != null)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("", "Error al actualizar el cliente. Puede que ya exista un cliente con ese DNI.");
                    return View(cliente);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al actualizar el cliente: " + ex.Message);
                return View(cliente);
            }
        }

        // GET: Cliente/Delete/5
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var cliente = await _clienteApiService.GetClienteByIdAsync(id);
                if (cliente == null)
                {
                    return HttpNotFound();
                }
                return View(cliente);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error al obtener el cliente: " + ex.Message;
                return View();
            }
        }

        // POST: Cliente/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var result = await _clienteApiService.DeleteClienteAsync(id);
                if (result)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("", "Error al eliminar el cliente.");
                    var cliente = await _clienteApiService.GetClienteByIdAsync(id);
                    return View("Delete", cliente);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al eliminar el cliente: " + ex.Message);
                var cliente = await _clienteApiService.GetClienteByIdAsync(id);
                return View("Delete", cliente);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _clienteApiService?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
} 