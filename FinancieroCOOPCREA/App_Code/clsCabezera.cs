using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for clsCabezera
/// </summary>
public class clsCabezera
{
     public string cod_Entidad;
        public string total_Reg;
        public clsCabezera(string uCod_Entidad, string uTotal_Reg)
	{

        cod_Entidad = uCod_Entidad;
        total_Reg = uTotal_Reg;
	}
}