using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de MovimientosCicloDiferir
/// </summary>
[Serializable]
public class MovimientosCicloDiferir
{
    public MovimientosCicloDiferir()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

    public string Fecha { get; set; }
    public string Comercio { get; set; }
    public string ValorTotal { get; set; }
    public string ValorNoPagado { get; set; }
    public string Lote { get; set; }
    public string Secuencia { get; set; }
    public string CodigoTipoTrx { get; set; }
    public bool isSelected { get; set; }
    public bool ActualizoMovimiento { get; set; }
    public string MensajeActualizaMovimiento { get; set; }
}

public class RequestActualizaMovimientoCiclo
{
    public string codigoSocio { get; set; }
    public string idTarjeta { get; set; }
    public List<MovimientosCicloDiferir> lista { get; set; }
}