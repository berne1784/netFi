using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDatosFacturacion;
using System.Data;
using CapaDeValidacion;

public partial class ListadoSocio : System.Web.UI.Page
{
    string sError, sProd, sMoneda, sTipoPersona, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ListadoSocioPopupIngre";


    protected void Page_Load(object sender, EventArgs e)
    {
        txtFiltro.Focus();

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        try
        {
            if (Request["tipo"].ToString().Equals("1"))
                MultiView1.SetActiveView(View1);
            else if (Request["tipo"].ToString().Equals("0"))
            {
                MultiView1.SetActiveView(View2);
               
            }
            else
                MultiView1.SetActiveView(View3);
        }
        catch 
        {
            MultiView1.SetActiveView(View1);
        }
        txtFiltro.Focus();
       

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        if (txtFiltro.Text.Trim().Length > 0)
        {
            try
            {
                objUsario objUse = (objUsario)Session["usuarios"];
                if (Request["tipo"].ToString().Equals("1"))
                {
                    if (rnom.Checked)
                    {
                        objGeneral objGen = (objGeneral)Session["servidor"];
                        DataSet dt1 = (new clsInformacion(objGen)).p_obtiene_socios(objUse.SCodigoEmp, "0", txtFiltro.Text.ToUpper(), "", ddlTipo.SelectedValue.ToString(), out sError);
                        if (sError.Length == 0)
                        {
                            GridView1.DataSource = dt1.Tables[0];
                            GridView1.DataBind();
                        }
                        else
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR 1", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR 1");
                                return;
                            }
                            else
                            {
                                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                return;
                            }
                        }
                    }

                    if (rcod.Checked)
                    {
                        objGeneral objGen = (objGeneral)Session["servidor"];
                        DataSet dt1 = (new clsInformacion(objGen)).p_obtiene_socios(objUse.SCodigoEmp, txtFiltro.Text, "", "", ddlTipo.SelectedValue.ToString(), out sError);
                        if (sError.Length == 0)
                        {
                            GridView1.DataSource = dt1.Tables[0];
                            GridView1.DataBind();
                        }
                        else
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR 2", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR 2");
                                return;
                            }
                            else
                            {
                                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                return;
                            }
                        }
                    }

                    if (rced.Checked)
                    {
                        objGeneral objGen = (objGeneral)Session["servidor"];
                        DataSet dt1 = (new clsInformacion(objGen)).p_obtiene_socios(objUse.SCodigoEmp, "0", "", txtFiltro.Text, ddlTipo.SelectedValue.ToString(), out sError);
                        if (sError.Length == 0)
                        {
                            GridView1.DataSource = dt1.Tables[0];
                            GridView1.DataBind();
                        }
                        else
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR 2", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR 2");
                                return;
                            }
                            else
                            {
                                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                return;
                            }
                        }
                    }
                }

                else if (Request["tipo"].ToString().Equals("0"))
                {

                    //if (rnom.Checked)
                    //{
                    //    objGeneral objGen = (objGeneral)Session["servidor"]; DataSet dt1 = (new clsInformacion(objGen)).
                    //                CargarP_Cuentas_Socios(sProd, sMoneda, sTipoPersona, objUse.SCodigoEmp, txtFiltro.Text, "", out sError);
                    //    GridView2.DataSource = dt1.Tables[0];
                    //    GridView2.DataBind();
                    //}
                    //else
                    //{
                    //    objGeneral objGen = (objGeneral)Session["servidor"]; DataSet dt1 = (new clsInformacion(objGen)).
                    //                                   CargarP_Cuentas_Socios(sProd, sMoneda, sTipoPersona, objUse.SCodigoEmp, "", txtFiltro.Text, out sError);
                    //    GridView2.DataSource = dt1.Tables[0];
                    //    GridView2.DataBind();
                    //}
                    //if (GridView2.Rows.Count==0)
                    //    lblmensa.Text = " No encontrado";
                }
                else
                {//auqi halla socio de ahorro
                    //objGeneral objGen = (objGeneral)Session["servidor"];
                    //DataSet dt1 = (new clsInformacion(objGen)).cargarSocioAhorro(objUse.SCodigoEmp, sMoneda, sTipoPersona, txtFiltro.Text, out sError);
                    //GridView3.DataSource = dt1.Tables[0];
                    //GridView3.DataBind();
                }
                
            }
            catch(Exception ex)
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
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
            string mensaje = sCodigo + "^" + ddlTipo.SelectedValue.ToString();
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

    protected void GridView3_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());             
            string mensaje = GridView3.Rows[rowNum].Cells[1].Text;
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script2", "<script>javascript:mostrarMensaje('" + mensaje + "');</script>", false);
        }
    }


}