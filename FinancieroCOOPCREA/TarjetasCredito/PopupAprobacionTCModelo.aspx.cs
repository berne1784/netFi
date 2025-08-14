using CapaDatosObjetos;
using CapaDeDatosCredito;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TarjetasCredito_PopupAprobacionTCModelo : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "PopupPlanCuentasFlujoCaja"; 
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        string cupoSolicitado = Request["cupo"].ToString();
        lblTexto.Text = cupoSolicitado;

        if (!IsPostBack)
        {
            
            //lblTexto.Text = "1";


        }
    }

    protected void Cerrar_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje();</script>", false);
    }

}