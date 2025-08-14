using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de clsRequestResponseApiModeloTC
/// </summary>
public class clsRequestResponseApiModeloTC
{
    public clsRequestResponseApiModeloTC()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }
}

public class Request
{
    public long codigoSocio { get; set; }
    public int canal { get; set; }
    public string cedula { get; set; }
    public long usuario { get; set; }
    public string numeroSolicitud { get; set; }
    public string terminal { get; set; }
}

public class ResponseModeloTC
{
    public string res_id { get; set; }
    public List<DetailsResponseModeloTC> details { get; set; }
    //public string date { get; set; }
}

public class DetailsResponseModeloTC
{
    //public string codigo_socio { get; set; }
    //public string codigo_equifax { get; set; }
    public int score { get; set; }
    public decimal monto { get; set; }
    //public string observacion { get; set; }
    public string rating { get; set; }
    public int rating_code { get; set; }
}
