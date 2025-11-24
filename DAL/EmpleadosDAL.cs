using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using System.Data.SqlClient;
using AdminEmpleados.BLL;
using System.Windows.Forms;

namespace AdminEmpleados.DAL
{
    internal class EmpleadosDAL
    {

        ConexionDAL conexion;
        public EmpleadosDAL()
        {
            conexion = new ConexionDAL();

        }

        public bool Agregar(EmpleadosBLL oEmpleadosBLL)
        {
            string query = "INSERT INTO empleados (idempleado, apellido, nombre, direccion, email) " +
                       "VALUES (@Cedula, @Apellido, @Nombre, @Direccion, @Correo)";

            SqlParameter[] parametros = new SqlParameter[]
            {
                new SqlParameter("@Cedula", oEmpleadosBLL.Cedula),
                new SqlParameter("@Apellido", oEmpleadosBLL.Apellido),
                new SqlParameter("@Nombre", oEmpleadosBLL.Nombre),
                new SqlParameter("@Direccion", oEmpleadosBLL.Direccion),
                new SqlParameter("@Correo", oEmpleadosBLL.Correo)
            };

            return conexion.EjecutarComando(query, parametros);
        }

        public bool Eliminar(EmpleadosBLL oEmpleadosBLL)
        {
            string query = "DELETE FROM empleados WHERE idempleado = @Cedula";

            SqlParameter[] parametros =
            {
                new SqlParameter("@Cedula", oEmpleadosBLL.Cedula)
            };

            return conexion.EjecutarComando(query, parametros);
        }

        public bool Modificar(EmpleadosBLL oEmpleadosBLL)
        {
            string query = "UPDATE empleados SET apellido = @Apellido, nombre = @Nombre, direccion = @Direccion, email = @Correo " +
                       "WHERE idempleado = @Cedula";

            SqlParameter[] parametros = new SqlParameter[]
            {
                new SqlParameter("@Cedula", oEmpleadosBLL.Cedula),
                new SqlParameter("@Apellido", oEmpleadosBLL.Apellido),
                new SqlParameter("@Nombre", oEmpleadosBLL.Nombre),
                new SqlParameter("@Direccion", oEmpleadosBLL.Direccion),
                new SqlParameter("@Correo", oEmpleadosBLL.Correo)
            };

            return conexion.EjecutarComando(query, parametros);
        }

        public DataSet MostrarEmpleados()
        {
            string query = "SELECT * FROM empleados";
            return conexion.EjecutarConsulta(query);
        }     
    }
}
