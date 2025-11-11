using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Bliblioteca
{
    internal class conexion
    {
        private static string servidor = "Bliblioteca";
        private static string dataBase = "LAB03-DS-EQ04\\SQLEXPRESS";

        public static SqlConnection conectar()
        {
            string cadena = $"Data source = {servidor};Initial Catalog = {dataBase};Integrated Security = true;";
            SqlConnection conexion = new SqlConnection(cadena);
            conexion.Open();
            return conexion;
        }

    }
}
