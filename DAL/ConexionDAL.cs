using System;
using System.Data;
using System.Data.SqlClient;

internal class ConexionDAL
{
    //por favor modificar esta cadena de conexion con los datos correspondientes a su servidor SQL Server
    //en source colocar el nombre de su servidor
    //en initial catalog colocar el nombre de la base de datos que se va a utilizar
    //lo otro es tal cual se compartio en el ejercicio de clase ATT: Estiven
    private readonly string cadenaConexion =
        "Data Source=DESKTOP-TUL6SGR\\SQLEXPRESS;Initial Catalog=BD_Empleados;Integrated Security=True";

    /* INSERT, UPDATE, DELETE */
    public bool EjecutarComando(string query, SqlParameter[] parametros = null)
    {
        try
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            using (SqlCommand comando = new SqlCommand(query, conexion))
            {
                if (parametros != null)
                    comando.Parameters.AddRange(parametros);

                conexion.Open();
                int filas = comando.ExecuteNonQuery();
                return filas > 0;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error en EjecutarComando: " + ex.Message);
            return false;
        }
    }

    /* Método para ejecutar SELECT y devolver un DataSet */
    public DataSet EjecutarConsulta(string query, SqlParameter[] parametros = null)
    {
        DataSet ds = new DataSet();

        try
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            using (SqlCommand comando = new SqlCommand(query, conexion))
            using (SqlDataAdapter adaptador = new SqlDataAdapter(comando))
            {
                if (parametros != null)
                    comando.Parameters.AddRange(parametros);

                adaptador.Fill(ds);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error en EjecutarConsulta: " + ex.Message);
        }

        return ds;
    }
}