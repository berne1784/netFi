using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de clsRespMovimientosTC
/// </summary>
public class clsRespMovimientosTC
{
    public clsRespMovimientosTC()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

    public string ftransaccion { get; set; }
    public string debitocredito { get; set; }
    public string descripcion { get; set; }
    public double valor { get; set; }
    public string lote { get; set; }
    public string secuencia { get; set; }
}