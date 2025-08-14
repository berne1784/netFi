using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using System.Data;
using CapaDeDatosColegios;

public partial class ListadoLugaresPopup : System.Web.UI.Page
{
    string sError, sProd, sMoneda, sTipoPersona, sPVError;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            MultiView1.SetActiveView(View1);
            lblCodInstitucion.Text = Request["CodigoInstitucion"].ToString();
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        if (txtFiltro.Text.Trim().Length >= 0)
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            if (rdCod.Checked)
            {
                DataSet dt1 = (new clsColegios(objGen)).ListarAlumnos("C", txtFiltro.Text, lblCodInstitucion.Text, out sError, out sPVError);
                GridView1.DataSource = dt1.Tables[0];
                GridView1.DataBind();
            }

            if (rdId.Checked)
            {
                DataSet dt1 = (new clsColegios(objGen)).ListarAlumnos("I", txtFiltro.Text, lblCodInstitucion.Text, out sError, out sPVError);
                GridView1.DataSource = dt1.Tables[0];
                GridView1.DataBind();
            }

            if (rdNom.Checked)
            {
                DataSet dt1 = (new clsColegios(objGen)).ListarAlumnos("N", txtFiltro.Text, lblCodInstitucion.Text, out sError, out sPVError);
                GridView1.DataSource = dt1.Tables[0];
                GridView1.DataBind();
            }

        }
    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {

    }
    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigo = ((Label)GridView1.Rows[rowNum].FindControl("lblCodAl")).Text;
            string mensaje = ((Label)GridView1.Rows[rowNum].FindControl("lblCodInst")).Text;
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + sCodigo + "','" + mensaje + "');</script>", false);
        }
    }
}