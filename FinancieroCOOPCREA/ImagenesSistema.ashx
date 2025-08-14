<%@ WebHandler Language="C#" Class="ImagenesSistema" %>

using System;
using System.Web;
using System.Data;
using System.Configuration;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosDocumentologia;

public class ImagenesSistema : IHttpHandler
{

    public void ProcessRequest(HttpContext context)
    {
        string sError, sPV_Error;
        objGeneral objGen = new objGeneral("IMAGENES", "IMAGENES", "CREA");

        string sCodigoOpcion = context.Request.QueryString["sCodigoOpcion"];
        string sCodigoSubOpcion = context.Request.QueryString["sCodigoSubOpcion"];
        string sCodigoGrupo = context.Request.QueryString["sCodigoGrupo"];
        string sCodigoDocumento = context.Request.QueryString["sCodigoDocumento"];
        string sCodigoSocio = context.Request.QueryString["sCodigoSocio"];
        string sNumeroOperacion = context.Request.QueryString["sNumeroOperacion"];
        string sCodigoEmpresa = context.Request.QueryString["sCodigoEmpresa"];
        string sCodigoUsuario = context.Request.QueryString["sCodigoUsuario"];
        string sNumeroImagen= context.Request.QueryString["sNumeroImagen"];


        DataSet ds = (new clsDocumentologia(objGen)).VerDocumentos(sCodigoOpcion, sCodigoSubOpcion,
                                                                                 sCodigoGrupo, sCodigoDocumento, sCodigoSocio,
                                                                                 sNumeroOperacion,sCodigoEmpresa ,
                                                                                 sCodigoUsuario, sNumeroImagen,"0",out sPV_Error, out sError);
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

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }

}