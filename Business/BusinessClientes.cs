using Data;
using Entity.Models;
using System;
using System.Collections.Generic;

namespace Business
{
    public class BusinessClientes
    {
        DataClientes _data = new DataClientes();

        // Obtenemos todos los clientes
        public List<Clientes> Obtener()
        {
            return _data.Obtener();
        }

        // Obtenemos un cliente por id
        public Clientes Obtener(int id)
        {
            return _data.Obtener(id);
        }

        // Agregar Cliente
        public string Agregar(Clientes cliente)
        {
            string errores = ValidarCliente(cliente);
            if (!string.IsNullOrEmpty(errores))
            {
                throw new ArgumentException(errores);
            }

            int filas = _data.Agregar(cliente);
            if (filas != 1)
            {
                throw new Exception("Error al agregar el cliente");
            }

            return $"Se agrego correctamente el cliente: {cliente.Nombre}";
        }

        // Editar Cliente
        public string Editar(Clientes cliente)
        {
            string errores = ValidarCliente(cliente);
            if (!string.IsNullOrEmpty(errores))
            {
                throw new ArgumentException(errores);
            }

            int filas = _data.Editar(cliente);
            if (filas != 1 && filas != 0)
            {
                throw new Exception("Error al editar el cliente");
            }

            return $"Se edito correctamente el cliente {cliente.Nombre}";
        }

        // Buscar un cliente
        public List<Clientes> Buscar(string busqueda)
        {
            if (string.IsNullOrEmpty(busqueda))
            {
                return Obtener();
            }
            return _data.Buscar(busqueda);
        }

        // Metodo auxiliar para validar que el cliente no tenga nulos
        public string ValidarCliente(Clientes cliente)
        {
            string errores = "";
            if (string.IsNullOrEmpty(cliente.Nombre))
            {
                errores += "El nombre del cliente es obligatorio.<br />";
            }
            if (string.IsNullOrEmpty(cliente.Ciudad))
            {
                errores += "La ciudad del cliente es obligatoria.<br />";
            }
            if (!cliente.Estatus.HasValue)
            {
                errores += "El nombre del cliente es obligatorio.<br />";
            }
            return errores;
        }
    }
}
