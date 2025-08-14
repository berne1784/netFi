using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;
using CapaDeDatosInversiones;

public partial class listados_listadoPlanCuentas : System.Web.UI.Page
{
    string sError;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dtinv = (new clsInversiones(objGen)).ListaPF(objUse.SCodigoEmp, out sError);

            grdBuscaInversiones.DataSource = dtinv.Tables[0];
            grdBuscaInversiones.DataBind();
        }
        catch(Exception ex)
        {
            OKMessageBox1.ShowMessage("Error al Mostrar lista: " + ex);            
        }

    }

    protected void grdBuscaInversiones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigo = grdBuscaInversiones.Rows[rowNum].Cells[0].Text; ;
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + sCodigo + "');</script>", false);
        }

    }
}