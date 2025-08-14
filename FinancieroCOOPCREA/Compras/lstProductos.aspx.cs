using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosCompras;


public partial class listados_listadoProductos : System.Web.UI.Page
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
    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigo = GridView1.Rows[rowNum].Cells[0].Text;
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + sCodigo + "','" + Request["textoretorno"].ToString() + "');</script>", false);
        }
    }
    protected void cmdBuscar_Click(object sender, EventArgs e)
    {
        DataSet dt = (new clsCompras((objGeneral)Session["servidor"])).p_obtiene_producto(txtCodigoProducto.Text.Trim().Length == 0 ? "0" : txtCodigoProducto.Text,
                                            txtFiltro.Text, out sError);
        //tb.Visible = true;
        GridView1.DataSource = dt.Tables[0];
        GridView1.DataBind();
    }
}