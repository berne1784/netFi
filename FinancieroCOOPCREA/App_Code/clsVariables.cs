using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for clsVariables
/// </summary>
public class clsVariables
{
    static string sFormatoFecha = "dd/MM/yyyy";

    public static string SFormatoFecha
    {
        get { return clsVariables.sFormatoFecha; }
        set { clsVariables.sFormatoFecha = value; }
    }

	public clsVariables()
	{
		//
		// TODO: Add constructor logic here
		//
	}
}