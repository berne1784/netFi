using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;
using CapaDeDatosCompras;

public partial class listados_listadoPlanCuentas : System.Web.UI.Page
{
    string sError;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            txtNumCuentaBus.Text = Request["codigocuenta"].ToString();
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
    protected void cmdBuscar_Click(object sender, EventArgs e)
    {
        string sTipo = Request["tipoCuenta"].ToString();
        string sCodigoMoneda = Request["codigomoneda"].ToString();
        string sCuenta = Request["codigocuenta"].ToString();
        if (sCuenta.Trim().Length > 0)
        {
            /*if (!txtNumCuentaBus.Text.Substring(0, sCuenta.Length).Equals(sCuenta))
                return;*/
        }
        if (!sTipo.Equals("-1"))
        {
            DataSet dt = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosPlancuentasNormal(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                ((objUsario)Session["usuarios"]).SCodSuc,sCodigoMoneda, sTipo, txtNumCuentaBus.Text, txtNombreCuentaBus.Text, 
                                                                                                optOpciones.SelectedValue, out sError);
            grdPlanCuentas.DataSource = dt.Tables[0];
            grdPlanCuentas.DataBind();
        }

    }
}