using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;

public partial class BuscaCierres : System.Web.UI.Page
{
    string sError;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dti = (new clsInformacion(objGen)).CargarMonedaTipo(objUse.SCodigoEmp, out sError);

            txtUsuarioBus.Text = objUse.SCodigoUser;
            txtFechaBus.Text = System.DateTime.Now.ToShortDateString();

            ddlMonedaBus.DataSource = dti.Tables[0];
            ddlMonedaBus.DataTextField = "descripcion_moneda";
            ddlMonedaBus.DataValueField = "CODIGO_MONEDA";
            ddlMonedaBus.DataBind();
            ddlMonedaBus_TextChanged(null, null);
            txtSecuenciaBus.Focus();
        }
    }

    protected void ddlMonedaBus_TextChanged(object sender, EventArgs e)
    {
        try
        {
            txtMoneda0Bus.Text = ddlMonedaBus.SelectedValue.ToString();
        }
        catch
        {
            txtMoneda0Bus.Focus();
        }
    }

    protected void txtMoneda0Bus_TextChanged(object sender, EventArgs e)
    {
        try
        {
            ddlMonedaBus.SelectedValue = txtMoneda0Bus.Text;
        }
        catch
        {
            txtMoneda0Bus.Focus();
        }
    }

    protected void btnBuscarTRx_Click(object sender, EventArgs e)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            DataSet dt1 = (new clsInformacion(objGen)).devuelveTransaccionesCierre(objUse.SCodigoEmp, txtMoneda0Bus.Text, txtUsuarioBus.Text, txtFechaBus.Text, out sError);
            grdBuscaCierres.DataSource = dt1.Tables[0];
            grdBuscaCierres.DataBind();
            lblBusqueda.Text = "";
        }
        catch
        {
            lblBusqueda.Text = "No se han hallado datos con estos parámetros";
        }       
    }
    
    protected void grdBuscaCierres_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string mensaje = grdBuscaCierres.Rows[rowNum].Cells[0].Text + "^" + grdBuscaCierres.Rows[rowNum].Cells[5].Text + "^" + grdBuscaCierres.Rows[rowNum].Cells[6].Text + "^" + grdBuscaCierres.Rows[rowNum].Cells[7].Text;
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script2", "<script>javascript:mostrarMensaje('" + mensaje + "');</script>", false);
        }
    }
    protected void grdBuscaCierres_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}