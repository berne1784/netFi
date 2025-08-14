using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de clsFechasPagoPlazoJSON
/// </summary>
public class clsFechasPagoPlazoJSON
{
    public clsFechasPagoPlazoJSON()
    {
    }

    public List<Payload> sPayload { get; set; }
    public clsRespuestasJSON sRespuesta { get; set; }
}

public class Payload
{
    public string id { get; set; }
    public string fecha { get; set; }
}