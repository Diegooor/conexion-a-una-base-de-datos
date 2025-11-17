using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conexion_a_una_base_de_datos.Entidades
{
    public class Empleados
    {

        //la region de atributos contiene las propiedades de la clase Empleados
        #region atributos
        public int idempleado { get; set; }
        public string apellido { get; set; }
        public string nombre { get; set; }
        public string direccion { get; set; }
        public string email { get; set; }
        #endregion
    }
}
