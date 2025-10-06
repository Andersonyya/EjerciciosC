using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace modelo
{
    public class AccesoDatos
    {
       public static DataTable obtenerTiposVehi()
        {
            SqlCommand _comando = TipoVehiCRUD.CrearComandoListar();
            _comando.CommandText = "SELECT * FROM tipo_vehiculo";
            return TipoVehiCRUD.EjecutarComandoSelect(_comando);
        }






    }
}
