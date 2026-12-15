using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppUTN.Entidades
{
    public class Factura
    {
        [Key]
        public int Id { get; set; }
        public String NumFactura { get; set; }
        public String Autorizacion { get; set; }
        public String ClaveAcceso { get; set; }
        public DateTime FechaEmision { get; set; }
        public double SubTotal { get; set; }
        public double IVA { get; set; }
        public double Total {  get; set; }

        // Claves Foráneas 
        
        public int ProveedorId { get; set; } //FK
        public int ClienteId { get; set; } // FK
        public Proveedor? Proveedor { get; set; } // Navegation Propety Objetos de navegacion
        public Cliente? Cliente { get; set; }

        // devolver los objetos de navegacion

        public List<FacturaDetalle>? FacturaDetalles { get; set; } // Lista de detalles de factura
    }
}
