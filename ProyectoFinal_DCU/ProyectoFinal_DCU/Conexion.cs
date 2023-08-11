using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace ProyectoFinal_DCU
{
   class Conexion
    {
        public static SqlConnection Conectar()
        {
            SqlConnection cn = new SqlConnection("data source=DESKTOP-57KNNVT;initial catalog= DCU_PF;Integrated Security=true;Encrypt=false;TrustServerCertificate=true;MultipleActiveResultSets=true");
            cn.Open();
            return cn;
        }

    }
}
