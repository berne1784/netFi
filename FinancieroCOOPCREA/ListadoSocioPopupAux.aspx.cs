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
    string sError, sProd, sMoneda, sTipoPersona;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request["tipo"].ToString().Equals("1"))
            MultiView1.SetActiveView(View1);
        else
            MultiView1.SetActiveView(View2);

        txtFiltro.Focus();

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        if (txtFiltro.Text.Trim().Length > 2)
        {
            sProd = Request["producto"].ToString();
            sMoneda = Request["moneda"].ToString();
            sTipoPersona = Request["tipopersona"].ToString(); 
            objUsario objUse = (objUsario)Session["usuarios"];
            if (Request["tipo"].ToString().Equals("1"))
            {
                if (rnom.Checked)
                {
                    objGeneral objGen = (objGeneral)Session["servidor"]; DataSet dt1 = (new clsInformacion(objGen)).
                                CargarP_Certificados_Socios(objUse.SCodigoEmp, txtFiltro.Text, "","", out sError);
                    GridView1.DataSource = dt1.Tables[0];
                    GridView1.DataBind();
                }

                if (rced.Checked)
                {
                    objGeneral objGen = (objGeneral)Session["servidor"]; DataSet dt1 = (new clsInformacion(objGen)).
                                                   CargarP_Certificados_Socios(objUse.SCodigoEmp, "", txtFiltro.Text, "",out sError);
                    GridView1.DataSource = dt1.Tables[0];
                    GridView1.DataBind();
                }

                if (rcod.Checked)
                {
                    objGeneral objGen = (objGeneral)Session["servidor"]; DataSet dt1 = (new clsInformacion(objGen)).
                                                   CargarP_Certificados_Socios(objUse.SCodigoEmp, "", "", txtFiltro.Text, out sError);
                    GridView1.DataSource = dt1.Tables[0];
                    GridView1.DataBind();
                }

            }
            else
            {
                if (rnom.Checked)
                {
                    objGeneral objGen = (objGeneral)Session["servidor"]; DataSet dt1 = (new clsInformacion(objGen)).
                                CargarP_Cuentas_Socios(sProd, sMoneda, sTipoPersona, objUse.SCodigoEmp, txtFiltro.Text, "","", out sError);
                    GridView2.DataSource = dt1.Tables[0];
                    GridView2.DataBind();
                }
                if (rced.Checked)
                {
                    objGeneral objGen = (objGeneral)Session["servidor"]; DataSet dt1 = (new clsInformacion(objGen)).
                                CargarP_Cuentas_Socios(sProd, sMoneda, sTipoPersona, objUse.SCodigoEmp, "", txtFiltro.Text,"", out sError);
                    GridView2.DataSource = dt1.Tables[0];
                    GridView2.DataBind();
                }
                if (rcod.Checked)
                {
                    objGeneral objGen = (objGeneral)Session["servidor"]; DataSet dt1 = (new clsInformacion(objGen)).
                                CargarP_Cuentas_Socios(sProd, sMoneda, sTipoPersona, objUse.SCodigoEmp, "", "", txtFiltro.Text, out sError);
                    GridView2.DataSource = dt1.Tables[0];
                    GridView2.DataBind();
                }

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
            string sCodigo = ((TextBox)GridView1.Rows[rowNum].FindControl("txtNumCuenta")).Text;
            string mensaje = sCodigo;
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + mensaje + "');</script>", false);
        }
    }
    protected void GridView2_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigo = ((TextBox)GridView2.Rows[rowNum].FindControl("txtNumCuenta0")).Text;
            string mensaje = sCodigo;
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + mensaje + "');</script>", false);
        }
    }
}