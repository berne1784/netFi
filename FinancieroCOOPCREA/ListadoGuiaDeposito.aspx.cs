using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;

public partial class ListadoSocio : System.Web.UI.Page
{
    string sError, sBanco, sMoneda, sFecha;
    protected void Page_Load(object sender, EventArgs e)
    {
        txtFiltro.Text = System.DateTime.Now.ToShortDateString();

        txtFiltro.Focus();
    }
    protected void Button1_Click(object sender, EventArgs e)
    {

        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        sBanco = Request["banco"].ToString();
        sMoneda = Request["moneda"].ToString();

        sFecha = txtFiltro.Text;

        //DataSet ds = (new clsInformacion(objGen)).p_busqueda_guia_deposito(objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, sMoneda, objUse.SCodigoUser, sBanco, out sFecha, out sError);
        //GridView1.DataSource=ds


        //if (txtFiltro.Text.Trim().Length > 2)
        //{
        //    sProd = Request["producto"].ToString();
        //    sMoneda = Request["moneda"].ToString();
        //    sTipoPersona = Request["tipopersona"].ToString(); 
        //    objUsario objUse = (objUsario)Session["usuarios"];
        //    objGeneral objGen = (objGeneral)Session["servidor"]; DataSet dt1 = (new clsInformacion(objGen)).
        //                CargarP_Cuentas_Socios(sProd, sMoneda, sTipoPersona, objUse.SCodigoEmp, txtFiltro.Text, "", out sError);
        //    GridView1.DataSource = dt1.Tables[0];
        //    GridView1.DataBind();
        //}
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
            string mensaje = sCodigo;
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + mensaje + "');</script>", false);
        }
    }
}