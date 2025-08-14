using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using System.Diagnostics;
using CapaDeValidacion;

public partial class ListadoSocio : System.Web.UI.Page
{
    string sError, sProd, sMoneda, sTipoPersona, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ListadoSocioPopup";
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

                        DataSet dt1 = (new clsInformacion(objGen)).CargarP_Certificados_Socios(objUse.SCodigoEmp, txtFiltro.Text, "","", out sError);
                        if (sError.Length == 0)
                        {
                            GridView1.DataSource = dt1.Tables[0];
                            GridView1.DataBind();
                        }
                        else
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CERTIFICADOS SOCIOS NOMBRES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CERTIFICADOS SOCIOS NOMBRES");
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
                        objGeneral objGen = (objGeneral)Session["servidor"]; DataSet dt1 = (new clsInformacion(objGen)). CargarP_Certificados_Socios(objUse.SCodigoEmp, "", txtFiltro.Text, "",out sError);
                        if (sError.Length == 0)
                        {
                            GridView1.DataSource = dt1.Tables[0];
                            GridView1.DataBind();
                        }
                        else
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CERTIFICADOS SOCIOS CÉDULA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CERTIFICADOS SOCIOS CÉDULA");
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
                        objGeneral objGen = (objGeneral)Session["servidor"]; DataSet dt1 = (new clsInformacion(objGen)).CargarP_Certificados_Socios(objUse.SCodigoEmp, "", "", txtFiltro.Text, out sError);
                        if (sError.Length == 0)
                        {
                            GridView1.DataSource = dt1.Tables[0];
                            GridView1.DataBind();
                        }
                        else
                        {
                            
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CERTIFICADOS SOCIOS CÉDULA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CERTIFICADOS SOCIOS CÉDULA");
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

                    if (rnom.Checked)
                    {
                        objGeneral objGen = (objGeneral)Session["servidor"]; DataSet dt1 = (new clsInformacion(objGen)).CargarP_Cuentas_Socios(sProd, sMoneda, "1", objUse.SCodigoEmp, txtFiltro.Text, "", "", out sError);
                        if (sError.Length == 0)
                        {
                            GridView2.DataSource = dt1.Tables[0];
                            GridView2.DataBind();
                        }
                        else
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CUENTAS SOCIOS NOMBRES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CUENTAS SOCIOS NOMBRES");
                                return;
                            }
                            else
                            {
                                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                return;
                            }
                        }
                    }
                    else
                    {
                        if (rmen.Checked)
                        {

                            objGeneral objGen = (objGeneral)Session["servidor"]; DataSet dt1 = (new clsInformacion(objGen)).CargarPCuentasMenores(sProd, sMoneda, "1", objUse.SCodigoEmp, txtFiltro.Text, out sError);
                            if (sError.Length == 0)
                            {
                                GridView2.DataSource = dt1.Tables[0];
                                GridView2.DataBind();
                            }
                            else
                            {
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CUENTAS SOCIOS CÉDULA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CUENTAS SOCIOS CÉDULA");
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
                            objGeneral objGen = (objGeneral)Session["servidor"]; DataSet dt1 = (new clsInformacion(objGen)).CargarP_Cuentas_Socios(sProd, sMoneda, "1", objUse.SCodigoEmp, "", txtFiltro.Text, "", out sError);
                            if (sError.Length == 0)
                            {
                                GridView2.DataSource = dt1.Tables[0];
                                GridView2.DataBind();
                            }
                            else
                            {
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CUENTAS SOCIOS CÉDULA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CUENTAS SOCIOS CÉDULA");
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
                            objGeneral objGen = (objGeneral)Session["servidor"]; DataSet dt1 = (new clsInformacion(objGen)).CargarP_Cuentas_Socios(sProd, sMoneda, "1", objUse.SCodigoEmp, "", "",txtFiltro.Text, out sError);
                            if (sError.Length == 0)
                            {
                                GridView2.DataSource = dt1.Tables[0];
                                GridView2.DataBind();
                            }
                            else
                            {
                    
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CUENTAS SOCIOS CÉDULA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CUENTAS SOCIOS CÉDULA");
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
                }
                else
                {//auqi halla socio de ahorro
                    objGeneral objGen = (objGeneral)Session["servidor"];
                    DataSet dt1 = (new clsInformacion(objGen)).cargarSocioAhorro(objUse.SCodigoEmp, sMoneda, sTipoPersona, txtFiltro.Text, out sError);
                    if (sError.Length == 0)
                    {
                        GridView3.DataSource = dt1.Tables[0];
                        GridView3.DataBind();
                    }
                    else
                    {
                
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : AHORROS SOCIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : AHORROS SOCIOS");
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
            catch(Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();
                
      

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS SOCIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS SOCIOS");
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

            //string sCodigo = GridView2.Rows[rowNum].Cells[2].Text;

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