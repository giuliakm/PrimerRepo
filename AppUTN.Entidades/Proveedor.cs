using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppUTN.Entidades
{
    public class Proveedor
    {
        [Key]
        public int Id { get; set; }
        public string RazonSocial { get; set; }
        public String Email { get; set; }
        public String Telefono { get; set; }
        public String Direccion { get; set; }
        public String CedulaRuc { get; set; }
    }
}
