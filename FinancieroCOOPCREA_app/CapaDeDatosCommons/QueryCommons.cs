using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosCommons
{
    public static class QueryCommons
    {

        public static String SQL_CREDENCIALES_PRODUCTO = @"SELECT
																*
															FROM
																coopcrea.productos_credenciales
															WHERE
																	id_producto = :producto
																AND ambiente = :ambiente
															ORDER BY
																id_credenciales";

    }
}
