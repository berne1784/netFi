using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosCredito;
using System.Data;
using System.Diagnostics;
using CapaDeValidacion;

public partial class Credito_resumenflujo : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;

    const string CODIGO_OPCION = "resumenflujo";


    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                lblMoneda.Text = Request["moneda"].ToString();
                lblNumCredito.Text = Request["numcredito"].ToString();
                lblCodigoCliente.Text = Request["codigosocio"].ToString();
                lblCantSolicitada.Text = Request["cantidadsolicitada"].ToString();
                if (lblMoneda.Text.Trim().Length > 0 && lblNumCredito.Text.Trim().Length > 0 && lblCodigoCliente.Text.Trim().Length > 0)
                {
                    DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_GENERA_FLUJO_INGRESOS(((objUsario)Session["usuarios"]).SCodigoEmp, lblMoneda.Text, lblNumCredito.Text, lblCodigoCliente.Text, out sError);
                    if (sError.Length == 0)
                    {
                        try
                        {
                            grdResumeFlujoIngresos.DataSource = dt.Tables[0];
                            grdResumeFlujoIngresos.DataBind();
                            grdTablaAmortizacionModificada.DataSource = dt.Tables[1];
                            grdTablaAmortizacionModificada.DataBind();

                            lblTotalCapital.Text = dt.Tables[1].Compute("Sum(capital)", "").ToString();
                            lblTotalInteres.Text = dt.Tables[1].Compute("Sum(interes)", "").ToString();
                            lblTotalRubros.Text = dt.Tables[1].Compute("Sum(rubros)", "").ToString();
                            lblTotalTotal.Text = dt.Tables[1].Compute("Sum(total)", "").ToString();
                        }
                        catch
                        {
                            return;
                        }
                    }
                    else
                    {
                       
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS FLUJO DE INGRESOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS FLUJO DE INGRESOS");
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
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS FLUJO DE INGRESOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS FLUJO DE INGRESOS");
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

    protected void grdResumeFlujoIngresos_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                Label Lbl1 = (Label)e.Row.Cells[3].FindControl("lblUtilOp");
                TextBox Txt1 = (TextBox)e.Row.Cells[4].FindControl("txtIngFin");
                TextBox Txt2 = (TextBox)e.Row.Cells[5].FindControl("txtEgrFin");
                Label Lbl2 = (Label)e.Row.Cells[6].FindControl("lblUtilNegFlujo");
                Txt1.Attributes["onkeyup"] = "DoCalculation('" + Lbl1.ClientID + "','" + Txt1.ClientID + "','" + Txt2.ClientID + "','" + Lbl2.ClientID + "');";
                Txt2.Attributes["onkeyup"] = "DoCalculation('" + Lbl1.ClientID + "','" + Txt1.ClientID + "','" + Txt2.ClientID + "','" + Lbl2.ClientID + "');";
                Label Lbl11 = (Label)e.Row.Cells[6].FindControl("lblUtilNegFlujo");
                TextBox Txt11 = (TextBox)e.Row.Cells[7].FindControl("txtIngUF");
                TextBox Txt22 = (TextBox)e.Row.Cells[8].FindControl("txtGtoUF");
                Label Lbl22 = (Label)e.Row.Cells[9].FindControl("lblDispo");
                Label Lbl33 = (Label)e.Row.Cells[10].FindControl("lblCapcPag");
                TextBox Txt33 = txtCastigo;

                Txt11.Attributes["onkeyup"] = "DoCalculationuf('" + Lbl11.ClientID + "','" + Txt11.ClientID + "','" + Txt22.ClientID + "','" + Lbl22.ClientID + "','" + Txt33.ClientID + "','" + Lbl33.ClientID + "');";
                Txt22.Attributes["onkeyup"] = "DoCalculationuf('" + Lbl11.ClientID + "','" + Txt11.ClientID + "','" + Txt22.ClientID + "','" + Lbl22.ClientID + "','" + Txt33.ClientID + "','" + Lbl33.ClientID + "');";
            }
            catch(Exception ee)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : FLUJO DE INGRESOS", "" + ee, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : FLUJO DE INGRESOS");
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
    protected void cmdRefrescarDatos_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_REGENERA_FLUJO_PRODUCCION(((objUsario)Session["usuarios"]).SCodigoEmp, lblMoneda.Text, lblNumCredito.Text, lblCodigoCliente.Text, out sError);
            if (sError.Length == 0)
            {
                grdResumeFlujoIngresos.DataSource = dt.Tables[0];
                grdResumeFlujoIngresos.DataBind();
            }
            else
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS FLUJO DE PRODUCCIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS FLUJO DE PRODUCCIÓN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();
     
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS FLUJO DE PRODUCCIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS FLUJO DE PRODUCCIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        for (int i = 0; i < grdResumeFlujoIngresos.Rows.Count; i++)
        {
            Label Lbl22 = (Label)grdResumeFlujoIngresos.Rows[i].Cells[9].FindControl("lblDispo");
            Label Lbl33 = (Label)grdResumeFlujoIngresos.Rows[i].Cells[10].FindControl("lblCapcPag");
            TextBox Txt33 = txtCastigo;
            Lbl33.Text= (Convert.ToDecimal(Lbl22.Text) * (100 * Convert.ToInt32(Txt33.Text)) / 100).ToString();
        }
    }
    protected void cmdCargartablaOriginal_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_CARGA_TABLA_ORIGINAL(((objUsario)Session["usuarios"]).SCodigoEmp, lblNumCredito.Text, out sError);
            if (sError.Length == 0)
            {
                grdTablaAmortizacionModificada.DataSource = dt.Tables[0];
                grdTablaAmortizacionModificada.DataBind();
                lblTotalCapital.Text = dt.Tables[0].Compute("Sum(capital)", "").ToString();
                lblTotalInteres.Text = dt.Tables[0].Compute("Sum(interes)", "").ToString();
                lblTotalRubros.Text = dt.Tables[0].Compute("Sum(rubros)", "").ToString();
                lblTotalTotal.Text = dt.Tables[0].Compute("Sum(total)", "").ToString();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : TABLA ORIGINAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : TABLA ORIGINAL");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();
        
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TABLA ORIGINAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TABLA ORIGINAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void cmdGrabartablaModificada_Click(object sender, EventArgs e)
    {
        try
        {
            string sPVError;
            DataTable dt = new DataTable("flujoefectivo");
            dt.Columns.Add("Pn_Orden");
            dt.Columns.Add("Pd_Fecha");
            dt.Columns.Add("Pn_Saldo");
            dt.Columns.Add("Pn_Capital");
            dt.Columns.Add("Pn_Interes");
            dt.Columns.Add("Pn_Rubros");
            dt.Columns.Add("Pn_Total");

            for (int i = 0; i < grdTablaAmortizacionModificada.Rows.Count; i++)
            {
                DataRow dw = dt.NewRow();
                dw["Pn_Orden"] = ((Label)grdTablaAmortizacionModificada.Rows[i].Cells[0].FindControl("lblCodigo")).Text;
                dw["Pd_Fecha"] = ((Label)grdTablaAmortizacionModificada.Rows[i].Cells[1].FindControl("lblFecha")).Text;
                dw["Pn_Saldo"] = ((Label)grdTablaAmortizacionModificada.Rows[i].Cells[3].FindControl("lblSaldo")).Text;
                dw["Pn_Capital"] = ((Label)grdTablaAmortizacionModificada.Rows[i].Cells[4].FindControl("lblCapital")).Text;
                dw["Pn_Interes"] = ((Label)grdTablaAmortizacionModificada.Rows[i].Cells[5].FindControl("lblInteres")).Text;
                dw["Pn_Rubros"] = ((Label)grdTablaAmortizacionModificada.Rows[i].Cells[6].FindControl("lblRubros")).Text;
                dw["Pn_Total"] = ((TextBox)grdTablaAmortizacionModificada.Rows[i].Cells[7].FindControl("txtTotal")).Text;
                dt.Rows.Add(dw);
            }

            if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).GrabarP_GRABA_TABAMORT_FLUJOS(((objUsario)Session["usuarios"]).SCodigoEmp, lblNumCredito.Text,
                                                                                lblCantSolicitada.Text, lblTotalCapital.Text, dt, out sPVError, out sError))
            {
                if (sPVError.Trim().Length == 0)
                    OKMessageBox1.ShowMessage("Se Grabo Correctamente");
                else
                   
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR TABLA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR TABLA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR TABLA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR TABLA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }

            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();
         

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR TABLA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR TABLA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }


        }
    }
    protected void grdTablaAmortizacionModificada_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}
