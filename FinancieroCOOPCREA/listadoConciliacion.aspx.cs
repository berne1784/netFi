using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;

public partial class listados_listadoPlanCuentas : System.Web.UI.Page
{
    string sError, sMensaje;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            DataSet dt = (new clsConciliacion((objGeneral)Session["servidor"])).CargaP_LISTA_CONCILIACION(out sMensaje, out sError);
            grdPlanCuentas.DataSource = dt.Tables[0];
            grdPlanCuentas.DataBind();
        }
    }
    protected void grdPlanCuentas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigo = ((Label)grdPlanCuentas.Rows[rowNum].FindControl("txtNumCuenta")).Text;
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + sCodigo + "','" + Request["textoretorno"].ToString() + "');</script>", false);
        }
    }
}