using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosCompras;


public partial class Compras_lstOtegresos : System.Web.UI.Page
{
    string sError;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
        }

    }

    protected void grdDatosDocs_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigo = ((Label)grdDatosDocs.Rows[rowNum].FindControl("lblCodigo")).Text;
            string sTipoDoc = ((Label)grdDatosDocs.Rows[rowNum].FindControl("lblTipoDoc")).Text;
            string sDescDoc = ((Label)grdDatosDocs.Rows[rowNum].FindControl("lblDescDoc")).Text;
            string mensaje = sCodigo;
            string mensaje2 = sTipoDoc;
            string mensaje3 = sDescDoc;

            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + mensaje + "','" + mensaje2 + " ','" + mensaje3 + " ');</script>", false);
        }

    }

    protected void cmdBuscar_Click(object sender, EventArgs e)
    {
        DataSet dt = (new clsCompras((objGeneral)Session["servidor"])).P_OBTIENE_DOCS_OTROS_EGR(txtCodDoc.Text, out sError);
        //tb.Visible = true;
        grdDatosDocs.DataSource = dt.Tables[0];
        grdDatosDocs.DataBind();
    }
    protected void grdDatosDocs_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}