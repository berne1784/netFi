using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosCredito;
using System.Data;


public partial class configuraciones_ListaSociosPopupGrupos : System.Web.UI.Page
{
    string sError, sProd, sMoneda, sTipoPersona;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            MultiView1.SetActiveView(View1);
        }
        /*if (Request["tipo"].ToString().Equals("1"))
            MultiView1.SetActiveView(View1);*/
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtFiltro.Text.Trim().Length >= 0)
            {
                objUsario objUse = (objUsario)Session["usuarios"];

                objGeneral objGen = (objGeneral)Session["servidor"]; DataSet dt1 = (new clsSolicitudCredito(objGen)).
                            CargaP_OBTIENE_SOCIO(objUse.SCodigoEmp, txtFiltro.Text, out sError);
                GridView1.DataSource = dt1.Tables[0];
                GridView1.DataBind();
            }
        }
        catch (Exception ex)
        {
            lblMensaje.Text = "Exception: BUSCAR SOCIOS: <br>" + ex;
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
            string sCodigo = ((TextBox)GridView1.Rows[rowNum].FindControl("txtNumCuenta")).Text;
            string mensaje = ((Label)GridView1.Rows[rowNum].FindControl("lblNombreSocioGRD")).Text;
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + sCodigo + "','" + mensaje + "','" + Request["codigo"] + "','" + Request["nombre"] + "');</script>", false);
            //ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + mensaje + "');</script>", false);
        }
    }
}