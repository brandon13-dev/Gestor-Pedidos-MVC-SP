using Business;
using Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Gestor_Pedidos_SP.Controllers
{
    public class ClientesController : Controller
    {
        BusinessClientes businessClientes = new BusinessClientes();
        public ActionResult Index()
        {
            List<Clientes> listaClientes = new List<Clientes>();
            try
            {
                listaClientes = businessClientes.Obtener();
            }
            catch (Exception ex)
            {
                TempData["error"] = ex.Message;
            }
            return View("Index", listaClientes);
        }

        public ActionResult Create()
        {
            try
            {
                Clientes cliente = new Clientes();
                return View("Create", cliente);
            }
            catch (Exception ex)
            {
                TempData["error"] = ex.Message;
                return RedirectToAction("Index");
            }
        }

        // Crear clientepost
        public ActionResult CreatePost(Clientes cliente)
        {
            try
            {
                TempData["success"] = businessClientes.Agregar(cliente);
                return RedirectToAction("Index");
            }
            catch (ArgumentException ex)
            {
                TempData["error"] = ex.Message;
                return View("Create", cliente);
            }
            catch (Exception)
            {
                TempData["error"] = "Ocurrio un error inesperado.";
                return RedirectToAction("Index");
            }
        }

        // Editar Cliente
        public ActionResult Edit(int id)
        {
            try
            {
                Clientes cliente = new Clientes();
                cliente = businessClientes.Obtener(id);
                return View("Edit", cliente);
            }
            catch (Exception ex)
            {
                TempData["error"] = ex.Message;
                return RedirectToAction("Index");
            }
        }

        // Editar Cliente POST
        public ActionResult EditPost(Clientes cliente)
        {
            try
            {
                TempData["success"] = businessClientes.Editar(cliente);
                return RedirectToAction("Index");
            }
            catch (ArgumentException ex)
            {
                TempData["error"] = ex.Message;
                return View("Edit", cliente);
            }
            catch (Exception)
            {
                TempData["error"] = "Ocurrio un error inesperado";
                return View("Index");
            }
        }

        // Buscar Cliente
        public ActionResult Buscar(string busqueda)
        {
            List<Clientes> clientes = new List<Clientes>();
            try
            {
                clientes = businessClientes.Buscar(busqueda);
                TempData["busqueda"] = busqueda;
            }
            catch (Exception ex)
            {
                TempData["error"] = ex.Message;
            }
            return View("Index", clientes);
        }
    }
}