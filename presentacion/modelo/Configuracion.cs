using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace modelo
{
    public class Configuracion
    {

        static string cadenaConexion = @"Data Source=DESKTOP-CADTPS4\SQLEXPRESS; Initial Catalog=gestion_vehiculos; Trusted_Connection=true";
        public static string CadenaConexion {
        get { return cadenaConexion; }
        }
    }
}
