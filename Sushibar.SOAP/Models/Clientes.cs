// Models/Cliente.cs
using System;
using System.Runtime.Serialization;

namespace Sushibar.SOAP.Models
{
    [DataContract]
    public class Cliente
    {
        [DataMember]
        public int Id { get; set; }

        [DataMember]
        public string Nombre { get; set; }

        [DataMember]
        public string Apellido { get; set; }

        [DataMember]
        public string Email { get; set; }

        [DataMember]
        public string Telefono { get; set; }
    }


    public class TipoServicio
    {
        [DataMember]
        public int Id { get; set; }

        [DataMember]
        public string Nombre { get; set; }

        [DataMember]
        public string Descripcion { get; set; }
    }



    public class ImagenServicio
    {
        [DataMember]
        public int Id { get; set; }

        [DataMember]
        public int ServicioId { get; set; }

        [DataMember]
        public string Url { get; set; }
    }



    public class Reserva
    {
        [DataMember]
        public int Id { get; set; }

        [DataMember]
        public int ClienteId { get; set; }

        [DataMember]
        public DateTime FechaReserva { get; set; }

        [DataMember]
        public string Estado { get; set; } // CONFIRMADA, PENDIENTE, CANCELADA
    }


    public class DetalleReserva
    {
        [DataMember]
        public int Id { get; set; }

        [DataMember]
        public int ReservaId { get; set; }

        [DataMember]
        public string Descripcion { get; set; }

        [DataMember]
        public int Cantidad { get; set; }
    }

    public class Pago
    {
        [DataMember]
        public int Id { get; set; }

        [DataMember]
        public int ReservaId { get; set; }

        [DataMember]
        public decimal Monto { get; set; }

        [DataMember]
        public string Estado { get; set; } // AUTORIZADO, CAPTURADO, CANCELADO
    }
}
