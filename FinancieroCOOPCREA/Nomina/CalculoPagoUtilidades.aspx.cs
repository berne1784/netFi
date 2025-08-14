using CapaDatosObjetos;
using CapaDeDatosNomina;
using CapaDeValidacion;
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Nomina_CalculoPagoUtilidades : System.Web.UI.Page
{
    string sPVError, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    string sMensaje, sEtiqueta;
    const string CODIGO_OPCION = "NOM_CALC_PAG_UTIL";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            btnLimpiar_Click(null, null);
            CargarPeriodos(out sMensaje, out sEtiqueta);
            if(sMensaje.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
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

    protected void CargarPeriodos(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = ""; sEtiqueta = "";
        try
        {
            var objGen = (objGeneral)Session["servidor"];
            var objUser = (objUsario)Session["usuarios"];

            DataSet ds = (new clsNomina(objGen)).ListarPeriodos(objUser.SCodigoEmp, out sError);

            if(sError.Length == 0)
            {
                cmbPeriodo.DataTextField = "per_codigo";
                cmbPeriodo.DataValueField = "per_codigo";
                cmbPeriodo.DataSource = ds.Tables[0];
                cmbPeriodo.DataBind();                
            }
            else
            {
                sEtiqueta = "ERROR: CARGAR PERIODOS";
                sMensaje = sError;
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

            sEtiqueta = "Exception : CARGAR PERIODOS";
            sMensaje = "Ha ocurrido un error al momento de cargar los periodos..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void btnLimpiar_Click(object sender, EventArgs e)
    {
        txtValGeneralUtilidades.Text = "";
        btnRevisionReporte.Enabled = false;
        btnAcreditar.Enabled = false;
    }

    protected void btnCalcular_Click(object sender, EventArgs e)
    {
        try
        {
            if (Convert.ToDecimal(txtValGeneralUtilidades.Text) <= 0)
            {
                OKMessageBox1.ShowMessage("El valor general de utilidades tiene que ser mayor a cero");
                return;
            }
        }         
        catch(Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VALOR GENERAL DEBE SER NUMERICO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VALOR GENERAL DEBE SER NUMERICO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        try
        {
            var objGen = (objGeneral)Session["servidor"];
            var objUser = (objUsario)Session["usuarios"];

            bool calcular = (new clsNomina(objGen)).CalculoUtilidades(objUser.SCodigoEmp, objUser.SCodigoUser, out sPVError, out sError);

            if(calcular && sError.Length == 0)
            {
                if(sPVError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Calculo realizado satisfactoriamente.");
                    btnRevisionReporte.Enabled = true;
                    btnAcreditar.Enabled = false;
                }
                else
                {
                    btnRevisionReporte.Enabled = false;
                    btnAcreditar.Enabled = false;
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CALCULO UTILIDADES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CALCULO UTILIDADES");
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
                btnRevisionReporte.Enabled = false;
                btnAcreditar.Enabled = false;
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CALCULO UTILIDADES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CALCULO UTILIDADES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch(Exception ex)
        {
            btnRevisionReporte.Enabled = false;
            btnAcreditar.Enabled = false;

            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            string sEtiqueta = "Exception : CALCULO UTILIDADES";
            string sMensaje = "Ha ocurrido un error al momento de realizar el calculo de utilidades..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }


    }    

    protected void btnRevisionReporte_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ResportePagoUtilidades(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length != 0)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR INFORMACIÓN REPORTE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR INFORMACIÓN REPORTE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            string ruta = @"C:\temReporteUtilidades";
            string subruta = @"" + ruta + "\\ReporteUtilidades";
            Directory.CreateDirectory(subruta);

            Directory.CreateDirectory(ruta);

            var workbook = new XLWorkbook(XLEventTracking.Disabled);
            var worksheet = workbook.Worksheets.Add("REPORTE_UTILIDADES");

            int aux1 = 1;

            worksheet.Cell("A" + aux1).SetValue("REPORTE DE UTILIDADES").Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
            worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            aux1++;

            worksheet.Cell("A" + aux1).InsertTable(ds.Tables[0].AsEnumerable());
            worksheet.Columns().AdjustToContents();
            workbook.SaveAs(@"" + ruta + "\\ReporteUtilidades.xlsx");
            
            Response.Redirect("~/printxls.aspx?archivo=" + ruta + "\\ReporteUtilidades.xlsx", false);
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR REPORTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR REPORTE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        btnAcreditar.Enabled = true;
    }

    protected void btnAcreditar_Click(object sender, EventArgs e)
    {
        try
        {
            if (Convert.ToDecimal(txtValGeneralUtilidades.Text) <= 0)
            {
                OKMessageBox1.ShowMessage("El valor general de utilidades tiene que ser mayor a cero");
                return;
            }
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VALOR DEBE SER NUMERICO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VALOR DEBE SER NUMERICO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        try
        {
            var objGen = (objGeneral)Session["servidor"];
            var objUser = (objUsario)Session["usuarios"];

            bool acreditar = (new clsNomina(objGen)).AcreditarCuentas(objUser.SCodigoEmp, objUser.SCodigoUser, out sPVError, out sError);

            if (acreditar && sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Se han acreditado los valores satisfactoriamente.");
                    btnLimpiar_Click(null, null);
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ACREDITACION CUENTAS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ACREDITACION CUENTAS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ACREDITACION CUENTAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ACREDITACION CUENTAS");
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

            string sEtiqueta = "Exception : ACREDITACION CUENTAS";
            string sMensaje = "Ha ocurrido un error al momento de realizar la acreditacion de cuentas..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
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