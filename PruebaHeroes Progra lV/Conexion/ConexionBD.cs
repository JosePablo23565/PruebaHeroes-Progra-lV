using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Data.SqlClient;

namespace PruebaHeroes_Progra_lV.Conexion
{
    public class ConexionBD
    {
        private string cadena = "Server=LAPTOP-P917HAPJ;Database=SuperHeroesDB;Integrated Security=True;TrustServerCertificate=True;";

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadena);
        }
    }
}
