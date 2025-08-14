using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatosCaja;

public partial class Caja_PopupExcepcionesPolizas : System.Web.UI.Page
{
    string sPV_Error, sError;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            lblCodigoPlazo.Text = Request.QueryString["sCodigoPlazo"];
            lblCodigoSucursal.Text = Request.QueryString["sCodigoSucursal"];

            ListaExcepciones();
        }
    }

    private void ListaExcepciones()
    {
        try
        {
            DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).PolizasException(((objUsario)Session["usuarios"]).SCodigoEmp,lblCodigoSucursal.Text,lblCodigoPlazo.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdExcepciones.DataSource = ds.Tables[0];
                    grdExcepciones.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : LISTA EXCEPCIONES");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : LISTA EXCEPCIONES");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTA EXCEPCIONES");
        }
    }
}