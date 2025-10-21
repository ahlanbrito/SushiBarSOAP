using System.Collections.Generic;
using System.ServiceModel;
using Sushibar.SOAP.Models;

namespace Sushibar.SOAP
{
    [ServiceContract]
    public interface IService1
    {
        // --- Clientes ---
        [OperationContract]
        List<Cliente> ObtenerClientes();

        [OperationContract]
        Cliente ObtenerClientePorID(int idCliente);

        [OperationContract]
        Cliente CrearCliente(Cliente cliente);

        [OperationContract]
        Cliente ActualizarCliente(Cliente cliente);

        [OperationContract]
        bool EliminarCliente(int idCliente);

        // --- Tipos de servicio ---
        [OperationContract]
        List<TipoServicio> ObtenerTiposServicio();

        [OperationContract]
        TipoServicio ObtenerTipoServicioPorId(int id);

        [OperationContract]
        int CrearTipoServicio(TipoServicio tipo);

        [OperationContract]
        TipoServicio ActualizarTipoServicio(int id, TipoServicio tipo);

        [OperationContract]
        bool EliminarTipoServicio(int id);

        // --- Imágenes de servicio ---
        [OperationContract]
        List<ImagenServicio> ObtenerImagenesServicio(int idServicio);

        [OperationContract]
        int AgregarImagenServicio(ImagenServicio imagen);

        [OperationContract]
        bool EliminarImagenServicio(int idImagen);

        // --- Reservas ---
        [OperationContract]
        List<Reserva> ObtenerReservas();

        [OperationContract]
        Reserva ObtenerReservaPorId(int id);

        [OperationContract]
        int CrearReserva(Reserva reserva);

        [OperationContract]
        Reserva ActualizarReserva(int id, Reserva reserva);

        [OperationContract]
        bool CancelarReserva(int id);

        [OperationContract]
        List<DetalleReserva> ObtenerDetallesReserva(int idReserva);

        [OperationContract]
        int AgregarDetalleReserva(DetalleReserva detalle);

        [OperationContract]
        DetalleReserva ActualizarDetalleReserva(DetalleReserva detalle);

        [OperationContract]
        bool EliminarDetalleReserva(int idDetalle);

        // --- Pagos ---
        [OperationContract]
        List<Pago> ObtenerPagos();

        [OperationContract]
        Pago ObtenerPagoPorId(int id);

        [OperationContract]
        int CrearPago(Pago pago);

        [OperationContract]
        Pago ActualizarPago(Pago pago);

        [OperationContract]
        bool EliminarPago(int id);
    }
}
