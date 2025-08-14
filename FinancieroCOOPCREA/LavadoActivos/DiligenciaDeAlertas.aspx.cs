using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Data;
using System.Diagnostics;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosLavadoActivos;
using System.IO;
using ClosedXML.Excel;
using CapaDeValidacion;

public partial class LavadoActivos_DiligenciaDeAlertas : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    string sCodigoOpcion = "DILIGENCIA_ALERTAS";
    string sSubCodigo = "DILIGENCIA_ALERTAS";
    const string CODIGO_OPCION = "DILIGENCIA_ALERTAS";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            TabContainer2.ActiveTabIndex = 0;

            TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            txtFechaIniDiligencia.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinDiligencia.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        }
    }

    private void ListaBuscaAlertas(string sFechaInicial, string sFechaFinal, out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        ds = null;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            ds = (new clsLavadoActivos((objGeneral)Session["servidor"])).ConsultaRegistroAlertas(sFechaInicial, sFechaFinal, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : BUSCA ALERTAS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : BUSCA ALERTAS";
                sMensajeError = sError;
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

            sEtiqueta = "Exception : BUSCA ALERTAS";
            sMensajeError = "Ha ocurrido un error al momento de cargar el listado de las alertas." + " <br/> " +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void GuardarDiligencias(string sCodigoUsuario, DataTable dt, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        
        try
        {
            if ((new clsLavadoActivos((objGeneral)Session["servidor"])).GuardarDiligencias(sCodigoUsuario, dt, out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR ELIMINAR DILIGENCIAS";
                    sMensajeError = "";
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR ELIMINAR DILIGENCIAS";
                sMensajeError = sError;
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

            sEtiqueta = "Exception : GUARDAR ELIMINAR DILIGENCIAS";
            sMensajeError = "Ha ocurrido un error al momento de procesar las alertas." + " <br/> " +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void ListaBuscaDiligencias(string sFechaInicial, string sFechaFinal, out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        ds = null;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            ds = (new clsLavadoActivos((objGeneral)Session["servidor"])).ConsultaAlertasDiligenciadas(sFechaInicial, sFechaFinal, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : BUSCA ALERTAS DILIGENCIADAS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : BUSCA ALERTAS DILIGENCIADAS";
                sMensajeError = sError;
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

            sEtiqueta = "Exception : BUSCA ALERTAS DILIGENCIADAS";
            sMensajeError = "Ha ocurrido un error al momento de cargar el listado de las alertas diligenciadas." + " <br/> " +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void GenerarExcel(string sFechaIncial, string sFechaFinal, string sTitulo, string sNombreHoja, string sNombreArchivoExcel, DataTable dt, out string sMensajeErrorExcel, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeErrorExcel = "";

        try
        {
            string ruta = @"C:\temp_DiligenciasAlertas";
            string sFile = "";

            Directory.CreateDirectory(ruta);

            var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add(sNombreHoja);

            int aux1 = 1;

            if (sTitulo.Length != 0)
            {
                worksheet.Cell("D" + aux1).SetValue(sTitulo).Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
                worksheet.Range("D" + aux1, "Q" + aux1).Merge();
                aux1++;
            }

            if (sFechaIncial.Length != 0)
            {
                worksheet.Cell("D" + aux1).SetValue("Fecha inicial : " + sFechaIncial).Style.Font.SetFontSize(12).Font.SetBold(true).Font.FontName = "Arial";
                worksheet.Range("D" + aux1, "Q" + aux1).Merge();
                aux1++;
            }

            if (sFechaFinal.Length != 0)
            {
                worksheet.Cell("D" + aux1).SetValue("Fecha final : " + sFechaFinal).Style.Font.SetFontSize(12).Font.SetBold(true).Font.FontName = "Arial";
                worksheet.Range("D" + aux1, "Q" + aux1).Merge();
                aux1++;
            }

            //*******************INSERTA EL ENCABEZADO***********************************
            string ColumnWidth;
            int CW = 0;
            int cab = 0;
            int Columnas1 = dt.Columns.Count;
            for (int k = 0; k < dt.Columns.Count; k++)
            {
                CW = k + 1;
                ColumnWidth = (new clsValidacion()).RetornaColumnNameExcel(CW);
                var Columnas = worksheet.Column(ColumnWidth).Width = dt.Columns[k].ToString().Length + 5;

                worksheet.Cell(aux1, 1 + k).SetValue(dt.Columns[k]).Style.Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                Border.SetOutsideBorder(XLBorderStyleValues.Thin).Fill.SetBackgroundColor(XLColor.Yellow).Font.FontName = "Cambria"; //FromHtml("#FFFF99")
                cab++;
            }

            worksheet.Cell("A" + (aux1 + 1)).Value = dt.AsEnumerable();

            workbook.SaveAs(@"" + ruta + "\\" + sNombreArchivoExcel + ".xlsx");
            sFile = @"" + ruta + "\\" + sNombreArchivoExcel + ".xlsx";

            Response.Redirect("~/printxls.aspx?archivo=" + ruta + "\\" + sNombreArchivoExcel + ".xlsx", false);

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

            sEtiqueta = "Exception : GENERAR ARCHIVO EXCEL";
            sMensajeErrorExcel = "Ha ocurrido un error al momento generar el archivo excel..." + "<br>" +
                                 "Mensaje de Error: " + ex.Message + "<br>" +
                                 "Numero Linea: " + linea + "<br>" +
                                 "Nombre del Archivo: " + fileName;
        }
    }

    protected void btBuscarAlertas_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds;

        ListaBuscaAlertas(TxtFechaInicial.Text, txtFechaFinal.Text, out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            grdBuscaAlertas.DataSource = ds.Tables[0];
            grdBuscaAlertas.DataBind();
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void btnBuscaAlertas_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds;

        ListaBuscaDiligencias(txtFechaIniDiligencia.Text, txtFechaFinDiligencia.Text, out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            grdAlertasDiligenciadas.DataSource = ds.Tables[0];
            grdAlertasDiligenciadas.DataBind();
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void chkSeleccionaGRDBUSALERTA_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            for (int i = 0; i < grdBuscaAlertas.Rows.Count; i++)
            {
                if (((CheckBox)grdBuscaAlertas.Rows[i].FindControl("chkSeleccionaGRDBUSALERTA")).Checked == true)
                {
                    ((TextBox)grdBuscaAlertas.Rows[i].FindControl("txtDiligenciaGRDBUSALERTA")).Enabled = true;
                    grdBuscaAlertas.Rows[i].BackColor = System.Drawing.Color.Yellow;
                }
                else
                {
                    ((TextBox)grdBuscaAlertas.Rows[i].FindControl("txtDiligenciaGRDBUSALERTA")).Enabled = false;
                    grdBuscaAlertas.Rows[i].BackColor = System.Drawing.Color.White;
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR REGISTRO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR REGISTRO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnGuardarDiligencias_Click(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta, sDiligencias = "";
            DataSet ds;
            DataTable dt = new DataTable("Diligencias");

            dt.Columns.Add("pn_numero_alerta");
            dt.Columns.Add("Pv_observac_diligencia");

            for (int i = 0; i < grdBuscaAlertas.Rows.Count; i++)
            {
                if (((CheckBox)grdBuscaAlertas.Rows[i].FindControl("chkSeleccionaGRDBUSALERTA")).Checked == true)
                {
                    if (((TextBox)grdBuscaAlertas.Rows[i].FindControl("txtDiligenciaGRDBUSALERTA")).Text.Length != 0)
                    {
                        DataRow dw = dt.NewRow();

                        dw["pn_numero_alerta"] = ((Label)grdBuscaAlertas.Rows[i].FindControl("lblNumeroAlertaGRDBUSALERTA")).Text;
                        dw["Pv_observac_diligencia"] = ((TextBox)grdBuscaAlertas.Rows[i].FindControl("txtDiligenciaGRDBUSALERTA")).Text;

                        dt.Rows.Add(dw);
                    }
                    else
                    {
                        sDiligencias = sDiligencias + "# Alerta: " + ((Label)grdBuscaAlertas.Rows[i].FindControl("lblNumeroAlertaGRDBUSALERTA")).Text + "<br>" +
                                                      "ID: " + ((Label)grdBuscaAlertas.Rows[i].FindControl("lblNumeroIdGRDBUSALERTA")).Text + "<br>" + 
                                                      "Nombre: " + ((Label)grdBuscaAlertas.Rows[i].FindControl("lblNombreSocioGRDBUSALERTA")).Text + "<br><br>";
                    }
                }
            }

            if (sDiligencias.Trim().Length != 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones de las siguientes registros " + "<br>" +
                                          sDiligencias);
                return;
            }

            if (dt.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No se ha seleccinado ningun registro para guardar la diligencia.");
                return;
            }

            GuardarDiligencias(((objUsario)Session["usuarios"]).SCodigoUser, dt, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                OKMessageBox1.ShowMessage("Los datos se guardaron exitosamente.");

                ListaBuscaAlertas(TxtFechaInicial.Text, txtFechaFinal.Text, out ds, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    grdBuscaAlertas.DataSource = ds.Tables[0];
                    grdBuscaAlertas.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR DILIGENCIAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR DILIGENCIAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdAlertasDiligenciadas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Digit")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                int rowNum = int.Parse(row.DataItemIndex.ToString());

                string sNumeroAlerta = ((Label)grdAlertasDiligenciadas.Rows[rowNum].FindControl("lblNumeroAlertaGRDBUSALERTADI")).Text;
                string sCodigoSocio = ((Label)grdAlertasDiligenciadas.Rows[rowNum].FindControl("lblCodigosSocioGRDBUSALERTADI")).Text;

                string sActiva = "A";
                IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + sCodigoSocio + "&NUMERO_OPERACION=" + sNumeroAlerta + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + sNumeroAlerta;
                ModalPopupExtender_DOCUFIN.Show();
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DIGITALIZAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DIGITALIZAR");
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

    protected void btnExcel_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds;

        ListaBuscaDiligencias(txtFechaIniDiligencia.Text, txtFechaFinDiligencia.Text, out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
        
        GenerarExcel(txtFechaIniDiligencia.Text, txtFechaFinDiligencia.Text, "ALERTAS DILIGENCIADAS", "Alertas Diligenciadas", "Alertar_Diligenciadas", ds.Tables[0], out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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