using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using CapaDeDatosCobranzas;

public partial class ListadoSocioCobranzas : System.Web.UI.Page
{
    string sError, sProd, sMoneda, sTipoPersona;
    protected void Page_Load(object sender, EventArgs e)
    {
        txtFiltro.Focus();

        try
        {
            if (Request["tipo"].ToString().Equals("1"))
                MultiView1.SetActiveView(View1);
        }
        catch
        {
            MultiView1.SetActiveView(View1);
        }
        txtFiltro.Focus();


    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        if (txtFiltro.Text.Trim().Length > 2)
        {
            try
            {
                sProd = Request["producto"].ToString();
                sMoneda = Request["moneda"].ToString();
                sTipoPersona = Request["tipopersona"].ToString();
                objUsario objUse = (objUsario)Session["usuarios"];
                if (Request["tipo"].ToString().Equals("1"))
                {
                    if (rnom.Checked)
                    {
                        objGeneral objGen = (objGeneral)Session["servidor"];

                        DataSet dt1 = (new clsProcedimientosCobranzas(objGen)).ObtenerDatosSocioTC("NOM", txtFiltro.Text, out sError);
                        GridView1.DataSource = dt1.Tables[0];
                        GridView1.DataBind();
                    }
                    if (rced.Checked)
                    {
                        objGeneral objGen = (objGeneral)Session["servidor"]; DataSet dt1 = (new clsProcedimientosCobranzas(objGen)).
                                    ObtenerDatosSocioTC("CED", txtFiltro.Text, out sError);
                        GridView1.DataSource = dt1.Tables[0];
                        GridView1.DataBind();
                    }
                    if (rcod.Checked)
                    {
                        objGeneral objGen = (objGeneral)Session["servidor"]; DataSet dt1 = (new clsProcedimientosCobranzas(objGen)).
                                    ObtenerDatosSocioTC("COD_SOCIO", txtFiltro.Text, out sError);
                        GridView1.DataSource = dt1.Tables[0];
                        GridView1.DataBind();
                    }
                    if (GridView1.Rows.Count == 0)
                        OKMessageBox1.ShowMessage(" No encontrado");
                }
            }
            catch
            {
                OKMessageBox1.ShowMessage(" No encontrado");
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
            string sCodigo = ((TextBox)GridView1.Rows[rowNum].FindControl("txtIdTarjeta")).Text;
            string mensaje = sCodigo;
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + mensaje + "');</script>", false);
        }
    }
}