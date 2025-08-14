using CapaDatosObjetos;
using CapaDeDatosSeguridades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Documentologia_PruebasGRD : System.Web.UI.Page
{
    string sError;
    protected void Page_Load(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        if (!IsPostBack)
        {
            CargarSucursales(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                
            }            
        }
    }

    private void CargarSucursales(out string sMensajeError, out string sEtiqueta)
    {
        sMensajeError = "";
        sEtiqueta = "";

        string PV_Error;
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).CargarDatosSucursal(out PV_Error, out sError);
            if (PV_Error.Length == 0)
            {
                if (sError.Length == 0)
                {
                    grdSucursales.DataSource = dt.Tables[0];
                    grdSucursales.DataBind();
                }
                else
                {
                    sEtiqueta = "ERROR : CARGAR SUCURSALES";
                    sMensajeError = sError;
                }
            }
            else
            {
                sEtiqueta = "MENSAJE BD : CARGAR SUCURSALES";
                sMensajeError = PV_Error;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : CARGAR SUCURSALES";
            sMensajeError = "" + ex;
        }
    }

    protected void grdSucursales_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        string PV_Error;
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            
                int rowNum = int.Parse(e.Row.RowIndex.ToString());

            string pub_id = grdSucursales.DataKeys[e.Row.RowIndex].Value.ToString();
            Label sCod = (Label)e.Row.FindControl("lblCodSucursalGRDSUCUR");
            string sValor= sCod.Text;
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).CargarDatosSucursal(out PV_Error, out sError);
            GridView pubTitle = (GridView)e.Row.FindControl("GridView2");
            pubTitle.DataSource = dt.Tables[0];
            pubTitle.DataBind();
        }

        /*string pub_id = GridView1.DataKeys[e.Row.RowIndex].Value.ToString();
        string sql = "SELECT pub_id, title, type,price FROM titles  WHERE pub_id='" + pub_id + "'";
        GridView pubTitle = (GridView)e.Row.FindControl("GridView2");
        pubTitle.DataSource = getData(sql);
        pubTitle.DataBind();*/
    }
}