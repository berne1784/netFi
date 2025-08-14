using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using CapaDeDatosCompras;

public partial class ListadoSocio : System.Web.UI.Page
{

    string sError;

    protected void Page_Load(object sender, EventArgs e)
    {
        //lógica de inicio
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel2, GetType(), "TABLA FIJA", "tablaFija();", true);
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        if (txtFiltro.Text.Trim().Length > 2)
        {
            try
            {
                objGeneral objGen = (objGeneral)Session["servidor"]; DataSet dt1 = (new clsInformacion(objGen)).
                            devuelveLugaresIngresoSocio(txtFiltro.Text, out sError);
                GridView1.DataSource = dt1.Tables[0];
                GridView1.DataBind();
            }
            catch { }
        }
    }
    
    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigo = ((TextBox)GridView1.Rows[rowNum].FindControl("txtNumCuenta")).Text;
            string mensaje = Server.HtmlEncode(sCodigo + anombre(rowNum));
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + mensaje + "');</script>", false);
        }
    }

    private string anombre(int f)
    {
        string s = GridView1.Rows[f].Cells[1].Text;
        s = s.Replace("- ", "");       
        return "^" + s;
    }

    protected void LinkButton1_Click(object sender, EventArgs e)
    {

    }
   
}