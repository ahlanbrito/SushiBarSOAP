using System.Collections.Generic;
using Sushibar.SOAP.Models;

namespace Sushibar.SOAP
{
    public class ServiceBooking : IService1
    {
        // --- Clientes ---
        public List<Cliente> ObtenerClientes() => new List<Cliente>();
        public Cliente ObtenerClientePorID(int idCliente) => new Cliente();
        public Cliente CrearCliente(Cliente cliente) => cliente;
        public Cliente ActualizarCliente(Cliente cliente) => cliente;
        public bool EliminarCliente(int idCliente) => true;

        // --- Tipos de servicio ---
        public List<TipoServicio> ObtenerTiposServicio() => new List<TipoServicio>();
        public TipoServicio ObtenerTipoServicioPorId(int id) => new TipoServicio();
        public int CrearTipoServicio(TipoServicio tipo) => 1;
        public TipoServicio ActualizarTipoServicio(int id, TipoServicio tipo) => tipo;
        public bool EliminarTipoServicio(int id) => true;

        // --- Imágenes de servicio ---
        public List<ImagenServicio> ObtenerImagenesServicio(int idServicio) => new List<ImagenServicio>();
        public int AgregarImagenServicio(ImagenServicio imagen) => 1;
        public bool EliminarImagenServicio(int idImagen) => true;

        // --- Reservas ---
        public List<Reserva> ObtenerReservas() => new List<Reserva>();
        public Reserva ObtenerReservaPorId(int id) => new Reserva();
        public int CrearReserva(Reserva reserva) => 1;
        public Reserva ActualizarReserva(int id, Reserva reserva) => reserva;
        public bool CancelarReserva(int id) => true;
        public List<DetalleReserva> ObtenerDetallesReserva(int idReserva) => new List<DetalleReserva>();
        public int AgregarDetalleReserva(DetalleReserva detalle) => 1;
        public DetalleReserva ActualizarDetalleReserva(DetalleReserva detalle) => detalle;
        public bool EliminarDetalleReserva(int idDetalle) => true;

        // --- Pagos ---
        public List<Pago> ObtenerPagos() => new List<Pago>();
        public Pago ObtenerPagoPorId(int id) => new Pago();
        public int CrearPago(Pago pago) => 1;
        public Pago ActualizarPago(Pago pago) => pago;
        public bool EliminarPago(int id) => true;
    }
}
