using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosCaja;
using CapaDatosObjetos;

public partial class Caja_PopupPolizasRenovadas : System.Web.UI.Page
{
    string sPV_Error, sError;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            lblNumeroPoliza.Text = Request.QueryString["sCodigoPlazo"];
            lblCodigoSocio.Text = Request.QueryString["sCodioSocio"];
            lblNombreSocio.Text = Request.QueryString["sNombreSocio"];

            ListaExcepciones();
        }
    }

    private void ListaExcepciones()
    {
        try
        {
            DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).ListaPolizasRenovadas(((objUsario)Session["usuarios"]).SCodigoEmp,lblNumeroPoliza.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdPolizasRenovadas.DataSource = ds.Tables[0];
                    grdPolizasRenovadas.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : LISTA POLIZAS RENOVADAS");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : LISTA POLIZAS RENOVADAS");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTA POLIZAS RENOVADAS");
        }
    }
}