using System.Data.SqlClient;

namespace Machine
{
    public class Conexion
    {
        private readonly string connectionString;

        public Conexion()
        {
            connectionString = @"Server=DESKTOP-60TAGNT\SQLEXPRESS;Database=InventarioProductos;Trusted_Connection=True;";
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}