using Microsoft.Data.SqlClient;
using MvcCoreLinqToSql.Models;
using System.Data;

namespace MvcCoreLinqToSql.Repositories
{
    public class RepositoryEmpleados
    {
        // Solo tendremos una tabla a nivel de clase para nuestras consultas
        private DataTable tablaEmpleados;
        
        public RepositoryEmpleados()
        {
            string connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=SA;Encrypt=True;Trust Server Certificate=True";
            string sql = "select * from EMP";
            // Creamos el adaptador puente entre SQL Server y LINQ
            SqlDataAdapter ad = new SqlDataAdapter(sql, connectionString);
            this.tablaEmpleados = new DataTable();
            // Traemos los datos para LINQ
            ad.Fill(this.tablaEmpleados);
        }

        // Método para recuperar todos los empleados
        public List<Empleado> GetEmpleados()
        {
            // Las consultas se almacenan en genericos (var)
            var consulta = from datos in this.tablaEmpleados.AsEnumerable()
                           select datos;
            // Ahora mismo tenemos dentro de consulta la información de los empleados
            // Los datos vienen en formato tabla, cada elemento de una tabla es una fila. (DataRow)
            // Debemos recorrer las filas, extraerlas y convertirlas a nuestro model Empleado
            List<Empleado> empleados = new List<Empleado>();
            // Recorremos cada fila de la consulta
            foreach (var row in consulta)
            {
                // Para extrar datos de un DatoRow
                // DataRow.Field<tipodato>("COLUMNA")
                Empleado emp = new Empleado();
                emp.IdEmpleado = row.Field<int>("EMP_NO");
                emp.Apellido = row.Field<string>("APELLIDO");
                emp.Oficio = row.Field<string>("OFICIO");
                emp.Salario = row.Field<int>("SALARIO");
                emp.IdDepartamento = row.Field<int>("DEPT_NO");
                empleados.Add(emp);
            }
            return empleados;
        }

        public Empleado FindEmpleado(int idEmpleado)
        {
            // Filtramos nuestra columna
            var consulta = from datos in this.tablaEmpleados.AsEnumerable()
                           where datos.Field<int>("EMP_NO") == idEmpleado
                           select datos;
            // Nosotros sabemos que esta consulta devuelve una fila, pero LINQ siempre devuelve un conjunto
            // Dentro de este conjunto tenemos metodos lambda para hacer cositas
            // Por ejemplo, podriamos contar, podriamos saber el máximo o recuperar el primer elemento del conjunto
            var row = consulta.First();
            Empleado empleado = new Empleado();
            empleado.IdEmpleado = row.Field<int>("EMP_NO");
            empleado.Apellido = row.Field<string>("APELLIDO");
            empleado.Oficio = row.Field<string>("OFICIO");
            empleado.Salario = row.Field<int>("SALARIO");
            empleado.IdDepartamento = row.Field<int>("DEPT_NO");

            return empleado;
        }
    }
}
