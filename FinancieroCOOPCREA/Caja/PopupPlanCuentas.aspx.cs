using CapaDatosObjetos;
using CapaDeDatosContabilidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Contabilidad_PopupPlanCuentas : System.Web.UI.Page
{
    String sError;
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void grdPlanCuentas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string estado = e.CommandName;
            if (estado == "salir")
            {
                for (int i = 0; i < grdPlanCuentas.Rows.Count; i++)
                    grdPlanCuentas.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());
                grdPlanCuentas.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdPlanCuentas.Rows[index];
                string cod_prod = ((Label)row.FindControl("txtNumCuenta")).Text;
                string mensaje = ((Label)row.FindControl("txtNomCuenta")).Text;
                ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + cod_prod + "','" + mensaje + "','" + Request["codigo"] + "','" + Request["nombre"] + "');</script>", false);
            }

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Error: " + ex);
        }
    }

    protected void cmdBuscar_Click(object sender, EventArgs e)
    {
        try
        {
            string sTipo = Request["tipoCuenta"].ToString();
            if (!sTipo.Equals("-1"))
            {
                DataSet dt = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosPlancuentasNormal(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                    ((objUsario)Session["usuarios"]).SCodSuc, "1", sTipo, txtNumCuentaBus.Text, txtNombreCuentaBus.Text,
                                                                                                    optOpciones.SelectedValue, out sError);
                if (sError.Length == 0)
                {
                    grdPlanCuentas.DataSource = dt.Tables[0];
                    grdPlanCuentas.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : BUSCAR DATOS PLAN CUENTAS");
                }
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : BUSCAR DATOS PLAN CUENTAS");
        }
    }
}