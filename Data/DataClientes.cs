using Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    public class DataClientes
    {
        private PedidosClientesEntities _db = new PedidosClientesEntities();

        // Metodo para obtener todos los clientes
        public List<Clientes> Obtener()
        {
            List<Clientes> listaClientes = new List<Clientes>();
            List<obtener_clientes_Result> listaClientesSp = new List<obtener_clientes_Result>();
            listaClientesSp = _db.obtener_clientes().ToList();

            // Mapeamos
            foreach (obtener_clientes_Result clienteSP in listaClientesSp)
            {
                Clientes cliente = new Clientes();
                cliente.ClientesId = clienteSP.ClientesId;
                cliente.Nombre = clienteSP.Nombre;
                cliente.Ciudad = clienteSP.Ciudad;
                cliente.Estatus = clienteSP.Estatus;

                listaClientes.Add(cliente);
            }

            return listaClientes;
        }

        // Metodo para obtener un cliente por id
        public Clientes Obtener(int id)
        {
            Clientes cliente = new Clientes();
            obtener_cliente_por_id_Result clienteSP = new obtener_cliente_por_id_Result();
            clienteSP = _db.obtener_cliente_por_id(id).FirstOrDefault();

            // Mapeamos
            cliente.ClientesId = clienteSP.ClientesId;
            cliente.Nombre = clienteSP.Nombre;
            cliente.Ciudad = clienteSP.Ciudad;
            cliente.Estatus = clienteSP.Estatus;

            return cliente;
        }

        // Metodo para agregar un cliente
        public int Agregar(Clientes cliente)
        {
            try
            {
                int filas = _db.agregar_cliente(cliente.Nombre, cliente.Ciudad, true);
                return filas;
            } 
            catch (Exception)
            {
                throw;
            }
            finally
            {
                _db.Dispose();
            }
        }

        // Metodo para editar un cliente
        public int Editar(Clientes cliente)
        {
            try
            {
                int filas = _db.editar_cliente(cliente.ClientesId, cliente.Nombre, cliente.Ciudad, cliente.Estatus);
                return filas;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                _db.Dispose();
            }
        }

        // Metodo para buscar clientes
        public List<Clientes> Buscar(string busqueda)
        {
            List<Clientes> listaClientes = new List<Clientes>();
            List<buscar_cliente_Result> listaClientesSP = new List<buscar_cliente_Result>();
            listaClientesSP = _db.buscar_cliente(busqueda).ToList();

            // Mapeamos
            foreach(buscar_cliente_Result clienteSP in listaClientesSP)
            {
                Clientes cliente = new Clientes();
                cliente.ClientesId = clienteSP.ClientesId;
                cliente.Nombre = clienteSP.Nombre;
                cliente.Ciudad = clienteSP.Ciudad;
                cliente.Estatus = clienteSP.Estatus;

                listaClientes.Add(cliente);
            }

            return listaClientes;
        }
    }
}
