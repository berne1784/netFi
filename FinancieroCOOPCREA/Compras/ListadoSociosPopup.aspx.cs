using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosCredito;
using System.Data;
using CapaDeDatos;
using CapaDeDatosCompras;

public partial class ListadoSocio : System.Web.UI.Page
{
    string sError;
    protected void Page_Load(object sender, EventArgs e)
    {
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        DataSet dti = (new clsCompras((objGeneral)Session["servidor"])).CargarP_CUENTAS_SOCIOS_PROVEEEDOR(((objUsario)Session["usuarios"]).SCodigoEmp,"", txtFiltro.Text, out sError);
        grdProveedor.DataSource = dti.Tables[0];
        grdProveedor.DataBind();
    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {

    }

    protected void grdProveedor_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigo = ((Label)grdProveedor.Rows[rowNum].FindControl("lblCodigo")).Text;
            string mensaje = sCodigo;
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + mensaje + "');</script>", false);
        }
    }
}