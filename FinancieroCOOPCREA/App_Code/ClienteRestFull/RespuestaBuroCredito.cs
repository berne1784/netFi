using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de ConsultaEquifax360
/// </summary>
public class RespuestaBuroCredito
{
    public RespuestaBuroCredito()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

    public string codResultadoEva { get; set; }
    public string resultadoEvualuacion { get; set; }
    public string modelo { get; set; }
    public string segmentacion { get; set; }
    public double ingresos { get; set; }
    public double restaGastoFinanciero { get; set; }
    public string scoreDeudor { get; set; }
    public string scoreSobreendeudamiento { get; set; }
    public double incomePredictor { get; set; }
    public string nivelIngreso { get; set; }
    public string ingresoValidado { get; set; }
    public double capacidadPago { get; set; }
    public string tipoProducto { get; set; }
    public string plazo { get; set; }
    public double cupoSugerido { get; set; }
    public double gastoFinanciero { get; set; }
    public string sCodigoConsulta { get; set; }
    public string sNumeroIdConsultada { get; set; }
}

public class JsonParamsConsultaEqui360
{
    public string codigoSocio { get; set; }
    public string cedulaSocio { get; set; }
    public int codigoCanal { get; set; }
    public string nombreDispositivo { get; set; }
    public string usuario { get; set; }
    public string esSocio { get; set; }
    public string tipoIdentificacion { get; set; }
}