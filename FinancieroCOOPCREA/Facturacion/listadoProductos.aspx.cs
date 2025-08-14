using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDatosFacturacion;

public partial class listados_listadoPlanCuentas : System.Web.UI.Page
{
    string sError;
    protected void Page_Load(object sender, EventArgs e)
    {

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
    }
    
    protected void cmdBuscar_Click(object sender, EventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dt = (new clsFacturacion(objGen)).ObtineProductos(objUse.SCodigoEmp, objUse.SCodAge, objUse.SCodSuc,txtCodProd.Text, 
                                                                     txtDescProd.Text, out sError);
            grdProductos.DataSource = dt.Tables[0];
            grdProductos.DataBind();

    }
    protected void grdProductos_RowCommand1(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigo = ((Label)grdProductos.Rows[rowNum].FindControl("txtCodProd")).Text;
            string mensaje = sCodigo;
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + mensaje + "');</script>", false);

        }

    }
}