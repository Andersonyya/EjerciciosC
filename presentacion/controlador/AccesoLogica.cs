using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// using System.Data;
using modelo;

namespace controlador
{
    public class AccesoLogica
    {

        public static DataTable ObtenerTiposVehiculos()
        { 
            return AccesoDatos.obtenerTiposVehi();
        }
    }
}
