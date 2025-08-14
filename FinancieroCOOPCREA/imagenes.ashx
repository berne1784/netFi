<%@ WebHandler Language="C#" Class="imagenes" %>

using System;
using System.Web;
using System.Data;
using System.Configuration;
using CapaDatosObjetos;
using CapaDeDatos;

public class imagenes : IHttpHandler {

    public void ProcessRequest(HttpContext context)
    {
        string sError;
        objGeneral objGen = new objGeneral("IMAGENES", "IMAGENES", "OFICINA");
        //context.Session.Add("servidor", objGen);
        string imageid = context.Request.QueryString["ID"];
        string sCampo = context.Request.QueryString["CAMPO"];
        DataSet dt = (new clsInformacion(objGen)).CargarDatosSql("select t." + sCampo + " Imagen from FOTOS_FIRMAS_SOCIOS t where t.identificacion='" + imageid + "'", out sError);
        try
        {
            context.Response.BinaryWrite((byte[])dt.Tables[0].Rows[0]["Imagen"]);
        }
        catch { }
        context.Response.End();
    }
 
    public bool IsReusable {
        get {
            return false;
        }
    }

}