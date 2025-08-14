<%@ WebHandler Language="C#" Class="ImagenesDeudorGarante" %>

using System;
using System.Web;
using System.Data;
using CapaDeDatosCredito;
using CapaDatosObjetos;

public class ImagenesDeudorGarante : IHttpHandler
{

    public void ProcessRequest(HttpContext context)
    {
        objGeneral objGen = new objGeneral("IMAGENES", "IMAGENES", "CREA");

        string sPV_Error, sError;

        string sNumeroCredito = context.Request.QueryString["sNumeroCredito"];
        string sNumeroIdentificacion = context.Request.QueryString["sNumeroIdentificacion"];
        string sNumeroImagen = context.Request.QueryString["sNumeroImagen"];
        string sCodigoEmpresa = context.Request.QueryString["sCodigoEmpresa"];
        string sDeudorGarante = context.Request.QueryString["sDeudorGarante"];


        if (sDeudorGarante == "S")
        {
            DataSet ds = (new clsInformacionInSitu(objGen)).ImagenesInSituDeudor(sNumeroCredito, sNumeroIdentificacion, 
                                                                                 sNumeroImagen, sCodigoEmpresa, out sPV_Error, out sError);
            try
            {
                if (sPV_Error.Length == 0)
                {
                    context.Response.BinaryWrite((byte[])ds.Tables[0].Rows[0]["IMAGEN"]);
                }
            }
            catch { }
            context.Response.End();
        }

        if (sDeudorGarante == "G")
        {
            DataSet ds = (new clsInformacionInSitu(objGen)).ImagenesInSituGarante(sNumeroCredito, sNumeroIdentificacion, 
                                                                                  sNumeroImagen, sCodigoEmpresa, out sPV_Error, out sError);
            try
            {
                if (sPV_Error.Length == 0)
                {
                    context.Response.BinaryWrite((byte[])ds.Tables[0].Rows[0]["IMAGEN"]);
                }
            }
            catch { }
            context.Response.End();
        }
    }


    public bool IsReusable
    {
        get
        {
            return false;
        }
    }

}