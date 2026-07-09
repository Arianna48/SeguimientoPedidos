using MySql.Data.MySqlClient;

namespace SeguimientoPedidos
{
    class Conexion
    {
        public static MySqlConnection ObtenerConexion()
        {
            MySqlConnection conexion = new MySqlConnection(
                "server=localhost;database=SeguimientoPedidos;uid=root;pwd=;"
            );

            conexion.Open();

            return conexion;
        }
    }
}
