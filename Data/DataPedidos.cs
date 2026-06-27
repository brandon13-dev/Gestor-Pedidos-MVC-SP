using Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    public class DataPedidos
    {
        private PedidosClientesEntities _db = new PedidosClientesEntities();

        // Metodo para obtener todos los pedidos
        public List<Pedidos> Obtener()
        {
            List<Pedidos> listaPedidos = new List<Pedidos>();
            List<obtener_pedidos_Result> listaPedidosSP = new List<obtener_pedidos_Result>();
            listaPedidosSP = _db.obtener_pedidos().ToList();

            // Mapeamos
            foreach(obtener_pedidos_Result pedidoSP in listaPedidosSP)
            {
                Pedidos pedido = new Pedidos();
                Clientes cliente = new Clientes();

                pedido.PedidoId = pedidoSP.PedidoId;
                pedido.Fecha = pedidoSP.Fecha;
                pedido.Total = pedidoSP.Total;
                pedido.Descripcion = pedidoSP.Descripcion;
                pedido.ClientesId = pedidoSP.ClientesId;

                cliente.ClientesId = pedidoSP.ClientesId.Value;
                cliente.Nombre = pedidoSP.Nombre;
                cliente.Ciudad = pedidoSP.Ciudad;
                cliente.Estatus = pedidoSP.Estatus;

                pedido.Clientes = cliente;

                listaPedidos.Add(pedido);
            }
            return listaPedidos;
        }

        // Metodo para obtener un pedido por id
        public Pedidos Obtener(int id)
        {
            Pedidos pedido = new Pedidos();
            Clientes cliente = new Clientes();
            obtener_pedido_por_id_Result pedidoSP = new obtener_pedido_por_id_Result();
            pedidoSP = _db.obtener_pedido_por_id(id).FirstOrDefault();

            // Mapeamos
            pedido.PedidoId = pedidoSP.PedidoId;
            pedido.Fecha = pedidoSP.Fecha;
            pedido.Total = pedidoSP.Total;
            pedido.Descripcion = pedidoSP.Descripcion;
            pedido.ClientesId = pedidoSP.ClientesId;

            cliente.ClientesId = pedidoSP.ClientesId.Value;
            cliente.Nombre = pedidoSP.Nombre;
            cliente.Ciudad = pedidoSP.Ciudad;
            cliente.Estatus = pedidoSP.Estatus;

            pedido.Clientes = cliente;

            return pedido;
        }

        // Metodo para agregar un cliente
        public int Agregar(Pedidos pedido)
        {
            try
            {
                int filas = _db.agregar_pedido(pedido.Fecha, pedido.Total, pedido.Descripcion, pedido.ClientesId);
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
        public int Editar(Pedidos pedido)
        {
            try
            {
                int filas = _db.editar_pedido(pedido.PedidoId, pedido.Fecha, pedido.Total, pedido.Descripcion, pedido.ClientesId);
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

        // Metodo para eliminar un cliente
        public int Eliminar(int id)
        {
            try
            {
                int filas = _db.eliminar_pedido(id);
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

        // Metodo para buscar un pedido
        public List<Pedidos> Buscar(string busqueda)
        {
            List<Pedidos> listaPedidos = new List<Pedidos>();
            List<buscar_pedido_Result> listaPedidosSP = new List<buscar_pedido_Result>();
            listaPedidosSP = _db.buscar_pedido(busqueda).ToList();

            // Mapeamos
            foreach (buscar_pedido_Result pedidoSP in listaPedidosSP)
            {
                Pedidos pedido = new Pedidos();
                Clientes cliente = new Clientes();

                pedido.PedidoId = pedidoSP.PedidoId;
                pedido.Fecha = pedidoSP.Fecha;
                pedido.Total = pedidoSP.Total;
                pedido.Descripcion = pedidoSP.Descripcion;
                pedido.ClientesId = pedidoSP.ClientesId;

                cliente.ClientesId = pedidoSP.ClientesId.Value;
                cliente.Nombre = pedidoSP.Nombre;
                cliente.Ciudad = pedidoSP.Ciudad;
                cliente.Estatus = pedidoSP.Estatus;

                pedido.Clientes = cliente;

                listaPedidos.Add(pedido);
            }
            return listaPedidos;
        }

        // Metodo para generar reporte
        public List<Pedidos> Reporte(DateTime fechaInicial, DateTime fechaFinal)
        {
            try
            {
                List<Pedidos> listaPedidos = new List<Pedidos>();
                List<generar_reporte_Result> listaPedidosSP = new List<generar_reporte_Result>();
                listaPedidosSP = _db.generar_reporte(fechaInicial, fechaFinal).ToList();

                // Mapeamos
                foreach (generar_reporte_Result pedidoSP in listaPedidosSP)
                {
                    Pedidos pedido = new Pedidos();
                    Clientes cliente = new Clientes();

                    pedido.PedidoId = pedidoSP.PedidoId;
                    pedido.Fecha = pedidoSP.Fecha;
                    pedido.Total = pedidoSP.Total;
                    pedido.Descripcion = pedidoSP.Descripcion;
                    pedido.ClientesId = pedidoSP.ClientesId;

                    cliente.ClientesId = pedidoSP.ClientesId.Value;
                    cliente.Nombre = pedidoSP.Nombre;
                    cliente.Ciudad = pedidoSP.Ciudad;
                    cliente.Estatus = pedidoSP.Estatus;

                    pedido.Clientes = cliente;

                    listaPedidos.Add(pedido);
                }
                return listaPedidos;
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
    } 
}
