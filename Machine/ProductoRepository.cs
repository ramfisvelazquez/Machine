using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Machine
{
    public class ProductoRepository
    {
        private readonly Conexion conexion;

        public ProductoRepository()
        {
            conexion = new Conexion();
        }

        public List<Producto> ObtenerTodos()
        {
            var productos = new List<Producto>();
            using (var conn = conexion.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT Id, Nombre, Precio, Stock, Imagen FROM Productos", conn);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    productos.Add(new Producto
                    {
                        Id = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        Precio = reader.GetDecimal(2),
                        Stock = reader.GetInt32(3),
                        Imagen = reader.IsDBNull(4) ? null : reader.GetString(4)
                    });
                }
            }
            return productos;
        }

        public void Insertar(Producto producto)
        {
            using (var conn = conexion.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("INSERT INTO Productos (Nombre, Precio, Stock, Imagen) VALUES (@Nombre, @Precio, @Stock, @Imagen)", conn);
                cmd.Parameters.AddWithValue("@Nombre", producto.Nombre);
                cmd.Parameters.AddWithValue("@Precio", producto.Precio);
                cmd.Parameters.AddWithValue("@Stock", producto.Stock);
                cmd.Parameters.AddWithValue("@Imagen", (object)producto.Imagen ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public void ActualizarStock(int id, int nuevoStock)
        {
            using (var conn = conexion.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("UPDATE Productos SET Stock = @Stock WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Stock", nuevoStock);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
