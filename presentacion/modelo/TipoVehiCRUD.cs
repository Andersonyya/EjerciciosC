using System;
using System.Data.SqlClient;
using System.Data;

namespace modelo
{
    internal class TipoVehiCRUD
    {
        public static SqlCommand CrearComandoListar()
        {
            string _cadenaConexion = Configuracion.CadenaConexion;
            SqlConnection _conexion = new SqlConnection();
            _conexion.ConnectionString = _cadenaConexion;
            SqlCommand _comando = new SqlCommand();
            _comando = _conexion.CreateCommand(); 
            _comando.CommandType= CommandType.Text;
            return _comando;
        }
        
        public static DataTable EjecutarComandoSelect(SqlCommand comando)
        {
            DataTable _tabla = new DataTable();
            try
            {
                comando.Connection.Open();
                SqlDataAdapter adaptador = new SqlDataAdapter();
                adaptador.SelectCommand = comando;
                adaptador.Fill(_tabla);
            }
            catch(Exception ex)
            {
                throw ex;
            }
            finally
            {
                comando.Connection.Close();
            }return _tabla;
        }



    }
}
