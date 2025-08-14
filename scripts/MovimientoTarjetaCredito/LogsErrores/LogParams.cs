using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de LogParams
/// </summary>
public class LogParams
{
	public string CodigoSocio { get; set; }
	public string Forma { get; set; }
	public string Mensaje { get; set; }
	public string IdDispositivo { get; set; }
	public string Plataforma { get; set; }
	public string Params { get; set; }
}

public class ErrorParams : LogParams
{
	public string Error { get; set; }
}

public class ExceptionParams : LogParams
{
    public Exception Ex { get; set; }
}