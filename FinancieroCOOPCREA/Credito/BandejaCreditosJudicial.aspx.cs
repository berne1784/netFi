using CapaDatosObjetos;
using CapaDeDatosCredito;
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
using CapaDeValidacion;
using System.Text;
using CapaDeDatos;
using System.Net;
using iTextSharp.text.pdf;
using iTextSharp.text;

public partial class Credito_BandejaCreditosJudicial : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "BANDEJA_CRED_JUDICIAL";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;
            txtFechaCorte.Text = System.DateTime.Now.AddDays(-1).ToString("dd/MM/yyyy");

            txtFechaInicial.Text = "01/01/2000";//System.DateTime.Now.AddYears(-5).ToString();
            txtFechaFinal.Text = System.DateTime.Now.ToShortDateString();

            ListaCostosJudiciales(out sMensajeError, out sEtiqueta);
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

            Abogados(out sMensajeError, out sEtiqueta);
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

            chkTodos.Checked = true;
            chkTodosAbogados.Checked = true;
        }
    }


    private void Abogados(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsConsultas((objGeneral)Session["servidor"])).CargarDatosP_CLIENTES_COSJUD_ABOGADOS(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlAbogados.DataValueField = "ABO_CODIGO";
                ddlAbogados.DataTextField = "ABO_NOMBRE";
                ddlAbogados.DataSource = dt.Tables[1];
                ddlAbogados.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTA ABOGADOS";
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

            sEtiqueta = "Exception : LISTA ABOGADOS";
            sMensajeError = "Ha ocurrido un error al momento de cargar los abogados..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }
    private void ListaCostosJudiciales(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsConsultas((objGeneral)Session["servidor"])).CargarDatosP_CLIENTES_COSJUD_ABOGADOS(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlCostosJudiciales.DataValueField = "CJ_CODIGO";
                ddlCostosJudiciales.DataTextField = "CJ_DESCRIPCION";
                ddlCostosJudiciales.DataSource = dt.Tables[0];
                ddlCostosJudiciales.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTA COSTOS JUDICIALES";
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

            sEtiqueta = "Exception : LISTA COSTOS JUDICIALES";
            sMensajeError = "Ha ocurrido un error al momento de Listar los Costos Judiciales..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void ListaCreditosJudiciales(string sEstadoJudicial, string sFechaIncial, string sFechaFinal, string sFechaCorte, string sTodos, string sCodigoAbogado, string sTodosAbogados,
                                         out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error = "";
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsParCostoJudicial((objGeneral)Session["servidor"])).ListaBandejaJudicial(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                    ((objUsario)Session["usuarios"]).SCodigoUser, sEstadoJudicial, sFechaIncial, sFechaFinal,sFechaCorte,
                                                                                    sTodos, sCodigoAbogado, sTodosAbogados, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdCreditosCostosJudi.DataSource = dt.Tables[0];
                    grdCreditosCostosJudi.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA CREDITOS JUDICIALES";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CREDITOS JUDICIALES";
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

            sEtiqueta = "Exception : LISTA CREDITOS JUDICIALES";
            sMensajeError = "Ha ocurrido un error al momento de Listar los Créditos de Costos Judiciales..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private string RetornaColumnName(int columnNumber)
    {
        int dividend = columnNumber;
        string columnName = String.Empty;
        int modulo;
        while (dividend > 0)
        {
            modulo = (dividend - 1) % 26;
            columnName = Convert.ToChar(65 + modulo).ToString() + columnName;
            dividend = (int)((dividend - modulo) / 26);
        }
        return columnName;

    }

    protected void grdCreditosCostosJudi_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "costojudicial")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);

                int rowNum = int.Parse(row.DataItemIndex.ToString());

                grdCreditosCostosJudi.Rows[int.Parse(lblRowsGRDCRED.Text)].BackColor = System.Drawing.Color.White;

                row.BackColor = System.Drawing.Color.Yellow;

                lblRowsGRDCRED.Text = rowNum.ToString();

                string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDCOSTJU")).Text;
                string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDCREDCOSTJU")).Text;

                IframeEx.Attributes["src"] = "PopupDetalleCostoJudicial.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
                ModalPopupExtenderEx.Show();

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

                

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VER DETALLE COSTO JUDICIAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VER DETALLE COSTO JUDICIAL");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "NumCredito")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);

                int rowNum = int.Parse(row.DataItemIndex.ToString());

                grdCreditosCostosJudi.Rows[int.Parse(lblRowsGRDCRED.Text)].BackColor = System.Drawing.Color.White;

                row.BackColor = System.Drawing.Color.Yellow;

                lblRowsGRDCRED.Text = rowNum.ToString();

                string id = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDCOSTJU")).Text;
                string sCodProducto = ((Label)row.FindControl("lblCodigoProductoGRDCREDCOSTJU")).Text;
                string sCodSocio = ((LinkButton)row.FindControl("lnkCodigoSocioGRDCREDCOSTJU")).Text;

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "CREDITO", "NuevaPestanaCredito('" + id + "','" + sCodProducto + "','" + sCodSocio + "');", true);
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

           

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR NUMERO DE CRÉDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR NUMERO DE CRÉDITO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }

            }
        }

        if (e.CommandName == "CodigoSocio")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);

                int rowNum = int.Parse(row.DataItemIndex.ToString());

                grdCreditosCostosJudi.Rows[int.Parse(lblRowsGRDCRED.Text)].BackColor = System.Drawing.Color.White;

                row.BackColor = System.Drawing.Color.Yellow;

                lblRowsGRDCRED.Text = rowNum.ToString();

                string sCodSocio = ((LinkButton)row.FindControl("lnkCodigoSocioGRDCREDCOSTJU")).Text;

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "INFORMACION_SOCIO", "NuevaPestanaInfoSocio('" + sCodSocio + "');", true);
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

              

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR CODIGO DEL SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR CODIGO DEL SOCIO");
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
        try
        {
            lblRowsGRDCRED.Text = "0";
            string sPV_Error = "";
            DataSet ds = null;
            string sFile = "", sMensajeError;
            string ruta = @"C:\REPORTE_COSTO_JUDICIAL";

            /*if (lblCodigoCostoJudicial.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar uno de los Procesos Judiciales para generar el reporte...");
                return;
            }*/

            if (txtFechaInicial.Text.Length != 0 && txtFechaFinal.Text.Length != 0)
            {
                string sValidaFechas = (new clsValidacion()).ValidaFecha("2", txtFechaInicial.Text, txtFechaFinal.Text, out sMensajeError);
                if (sMensajeError.Length != 0)
                {
                   // OKMessageBox1.ShowMessage(sMensajeError, "VALIDA FECHAS");
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA FECHAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA FECHAS");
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
                OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Incial y la Fecha Final...");
                return;
            }

            try

            {
                ds = (new clsParCostoJudicial((objGeneral)Session["servidor"])).ListaBandejaJudicial(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                       ((objUsario)Session["usuarios"]).SCodigoUser, lblCodigoCostoJudicial.Text,
                                                                                       txtFechaInicial.Text, txtFechaFinal.Text, txtFechaCorte.Text,chkTodos.Checked ? "S" : "N", ddlAbogados.SelectedValue, chkTodosAbogados.Checked ? "S" : "N", out sPV_Error, out sError);
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length != 0)
                    {
                        
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : EXPORTAR EXCEL DATOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : EXPORTAR EXCEL DATOS");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : EXPORTAR EXCEL DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : EXPORTAR EXCEL DATOS");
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

           
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : EXPORTAR EXCEL DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : EXPORTAR EXCEL DATOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            if (ds.Tables[0].Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No existen registros para Exportar a Excel....");
                return;
            }

            ds.Tables[0].Columns.Remove("ESTADO_CRED");
            ds.Tables[0].Columns.Remove("CODIGO_SUCURSAL");
            ds.Tables[0].Columns.Remove("CODIGO_MONEDA");
            ds.Tables[0].Columns.Remove("DESCRIPCION_MONEDA");
            ds.Tables[0].Columns.Remove("CODIGO_PRODUCTO");
            ds.Tables[0].Columns.Remove("cedula_socio");
            ds.Tables[0].Columns.Remove("PERIODICIDAD");
            ds.Tables[0].Columns.Remove("OFICRE");
            ds.Tables[0].Columns.Remove("OFICIAL_CREDITO");
            ds.Tables[0].Columns.Remove("OBS");
            ds.Tables[0].Columns.Remove("cod_cautelar");
            ds.Tables[0].Columns.Remove("abo_codigo");
            ds.Tables[0].Columns.Remove("cj_codigo");

            Directory.CreateDirectory(ruta);

            var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("CREDITOS EN JUDICIAL");

            int aux1 = 1;

            worksheet.Cell("D" + aux1).SetValue("TIPO DE PROCESOS JUDICIAL: " + lblNombreProcesoJudicial.Text).Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
            worksheet.Range("D" + aux1, "Q" + aux1).Merge();
            aux1++;

            worksheet.Cell("D" + aux1).SetValue("FECHA INCIAL: " + txtFechaInicial.Text).Style.Font.SetFontSize(12).Font.SetBold(true).Font.FontName = "Arial";
            worksheet.Range("D" + aux1, "Q" + aux1).Merge();
            aux1++;

            worksheet.Cell("D" + aux1).SetValue("FECHA FINAL: " + txtFechaFinal.Text).Style.Font.SetFontSize(12).Font.SetBold(true).Font.FontName = "Arial";
            worksheet.Range("D" + aux1, "Q" + aux1).Merge();
            aux1++;

            //*******************INSERTA EL ENCABEZADO***********************************
            string ColumnWidth;
            int CW = 0;
            int cab = 0;
            int Columnas1 = ds.Tables[0].Columns.Count;
            for (int k = 0; k < ds.Tables[0].Columns.Count; k++)
            {
                CW = k + 1;
                ColumnWidth = RetornaColumnName(CW);
                var Columnas = worksheet.Column(ColumnWidth).Width = ds.Tables[0].Columns[k].ToString().Length + 5;

                worksheet.Cell(aux1, 1 + k).SetValue(ds.Tables[0].Columns[k]).Style.Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                Border.SetOutsideBorder(XLBorderStyleValues.Thin).Fill.SetBackgroundColor(XLColor.Yellow).Font.FontName = "Cambria"; //FromHtml("#FFFF99")
                cab++;
            }

            worksheet.Cell("A" + (aux1 + 1)).Value = ds.Tables[0].AsEnumerable();

            workbook.SaveAs(@"" + ruta + "\\Reporte.xlsx");
            sFile = @"" + ruta + "\\Reporte.xlsx";

            Response.Redirect("~/printxls.aspx?archivo=" + ruta + "\\Reporte.xlsx", false);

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

          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : EXPORTAR EXCEL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : EXPORTAR EXCEL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void chkTodos_CheckedChanged(object sender, EventArgs e)
    {
        if (chkTodos.Checked == false)
        {
            grdCreditosCostosJudi.DataSource = null;
            grdCreditosCostosJudi.DataBind();
            return;
        }
    }

    protected void chkTodosAbogados_CheckedChanged(object sender, EventArgs e)
    {
        ddlAbogados.SelectedIndex = 0;
    }

    protected void ddlAbogados_SelectedIndexChanged(object sender, EventArgs e)
    {
        chkTodosAbogados.Checked = false;
    }

    protected void btnProcesar_Click(object sender, EventArgs e)
    {
        if (rdFiltros.Checked)
        {
            busquedaFiltros();
        }
        else if (rdConsulta.Checked)
        {
            if (rdNumJuicio.Checked)
            {
                if (txtNumJuicioFiltro.Text.Length != 0)
                    BusquedaConsultas(txtNumJuicioFiltro.Text, "0");
                else
                    OKMessageBox1.ShowMessage("Tiene que ingresar le número de juicio.");
            }
            else if (rdCodSocio.Checked)
            {
                if (txtCodSocioFiltro.Text.Length != 0)
                    BusquedaConsultas("", txtCodSocioFiltro.Text);
                else
                    OKMessageBox1.ShowMessage("Tiene que ingresar el código del socio.");
            }
        }
    }

    void busquedaFiltros()
    {
        string sMensajeError, sEtiqueta;

        lblRowsGRDCRED.Text = "0";

        if (txtFechaInicial.Text.Length != 0 && txtFechaFinal.Text.Length != 0)
        {
            string sValidaFechas = (new clsValidacion()).ValidaFecha("2", txtFechaInicial.Text, txtFechaFinal.Text, out sMensajeError);
            if (sMensajeError.Length != 0)
            {
               // OKMessageBox1.ShowMessage(sMensajeError, "VALIDA FECHAS");
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA FECHAS", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA FECHAS");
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
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Incial y la Fecha Final...");
            return;
        }

        ListaCreditosJudiciales(lblCodigoCostoJudicial.Text, txtFechaInicial.Text, txtFechaFinal.Text, txtFechaCorte.Text,
                                chkTodos.Checked ? "S" : "N", ddlAbogados.SelectedValue, chkTodosAbogados.Checked ? "S" : "N",
                                out sMensajeError, out sEtiqueta);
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

    [System.Web.Services.WebMethodAttribute(),
    System.Web.Script.Services.ScriptMethodAttribute()]
    public static string GetDynamicContent(string contextKey)
    {
        StringBuilder sTemp = new StringBuilder();
        int iInicio = 0;
        int iPos = contextKey.IndexOf("$");
        string sDiasMora = contextKey.Substring(iInicio, iPos);

        iInicio = iPos;
        iPos = contextKey.IndexOf("$", iPos + 1);
        string sDeudaCapital = contextKey.Substring(iInicio + 1, iPos - iInicio - 1);

        iInicio = iPos;
        iPos = contextKey.IndexOf("$", iPos + 1);
        string sDeudaInteres = contextKey.Substring(iInicio + 1, iPos - iInicio - 1);

        iInicio = iPos;
        iPos = contextKey.IndexOf("$", iPos + 1);
        string sDeudaMora = contextKey.Substring(iInicio + 1, iPos - iInicio - 1);

        iInicio = iPos;
        iPos = contextKey.IndexOf("$", iPos + 1);
        string sNotificaciones = contextKey.Substring(iInicio + 1, iPos - iInicio - 1);

        iInicio = iPos;
        iPos = contextKey.IndexOf("$", iPos + 1);
        string sDeudaGestionCob = contextKey.Substring(iInicio + 1, iPos - iInicio - 1);


        sTemp.Append("<table>");
        sTemp.Append("<tbody align='left'>");
        sTemp.Append("<tr>" +
                       "<td rowspan='2'>&nbsp;&nbsp;</td>" +
                       "<td><b>Días Mora: </b></td>" +
                       "<td align="+"right"+"><b>" + sDiasMora + "</b></td>" +
                       "<td rowspan='2'>&nbsp;&nbsp;</td>" +
                     "</tr>");
        sTemp.Append("<tr>" + 
                     "<td><b>Deuda Capital: </b></td>" +
                     "<td align=" + "right" + "><b>" + sDeudaCapital + "</b></td>" +
                     "</tr>");
        sTemp.Append("<tr>" + 
                     "<td rowspan='2'>&nbsp;&nbsp;</td>" + 
                     "<td><b>Deuda Interes: </b></td>" +
                     "<td align=" + "right" + "><b>" + sDeudaInteres + "</b></td>" +
                     "<td rowspan='2'>&nbsp;&nbsp;</td></tr>");
        sTemp.Append("<tr>" + 
                     "<td><b>Deuda Mora: </b></td>" +
                     "<td align=" + "right" + "><b>" + sDeudaMora + "</b></td>" +
                     "</tr>");
        sTemp.Append("<tr>"+ 
                      "<td rowspan='2'>&nbsp;&nbsp;</td>" + 
                      "<td><b>Notificaciones: </b></td>" +
                      "<td align=" + "right" + "><b>" + sNotificaciones + "</b></td>" +
                      "<td rowspan='2'>&nbsp;&nbsp;</td>" +
                     "</tr>");
        sTemp.Append("<tr><td><b>Deuda Gestion Cob.: </b></td>" +
                     "<td align=" + "right" + "><b>" + sDeudaGestionCob + "</b></td>" +
                     "</tr>");
        sTemp.Append("</tbody>");
        sTemp.Append("</table>");
        return sTemp.ToString();
    }

    protected void dlCreditosJudiciales_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            AjaxControlToolkit.PopupControlExtender pce = (AjaxControlToolkit.PopupControlExtender)e.Item.FindControl("PopupDetalles");
            string behaviorID = "pce" + e.Item.ItemIndex;
            pce.BehaviorID = behaviorID;
            System.Web.UI.WebControls.Image i = (System.Web.UI.WebControls.Image)e.Item.FindControl("ImageButtonDetalles");
            string OnMouseOverScript = String.Format("$find('{0}').showPopup();", behaviorID);
            string OnMouseOutScript = String.Format("$find('{0}').hidePopup();", behaviorID);
            i.Attributes.Add("onmouseover", OnMouseOverScript);
            i.Attributes.Add("onmouseout", OnMouseOutScript);
        }
    }   

    protected void dataListTab1_ItemCommand(object source, DataListCommandEventArgs e)
    {
        if (e.CommandName == "costojudicial")
        {
         
            int rowNum = int.Parse(e.Item.ItemIndex.ToString());

            string sNom = ((Label)e.CommandSource).Text;
            e.Item.DataItem.ToString();
            //row.BackColor = System.Drawing.Color.Yellow;

            //lblRowsGRDCRED.Text = rowNum.ToString();

            //string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDDET")).Text;
            //string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDDET")).Text;

            //IframeEx.Attributes["src"] = "PopupDetalleCostoJudicial.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
            //ModalPopupExtenderEx.Show();
        }
    }

    protected void grdCreditosCostosJudi_Init(object sender, EventArgs e)
    {
        /*if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            AjaxControlToolkit.PopupControlExtender pce = (AjaxControlToolkit.PopupControlExtender)e.Item.FindControl("PopupDetalles");
            string behaviorID = "pce" + e.Item.ItemIndex;
            pce.BehaviorID = behaviorID;
            System.Web.UI.WebControls.Image i = (System.Web.UI.WebControls.Image)e.Item.FindControl("ImageButtonDetalles");
            string OnMouseOverScript = String.Format("$find('{0}').showPopup();", behaviorID);
            string OnMouseOutScript = String.Format("$find('{0}').hidePopup();", behaviorID);
            i.Attributes.Add("onmouseover", OnMouseOverScript);
            i.Attributes.Add("onmouseout", OnMouseOutScript);
        }*/
    }

    protected void ddlCostosJudiciales_SelectedIndexChanged(object sender, EventArgs e)
    {
        chkTodos.Checked = false;
        lblCodigoCostoJudicial.Text = ddlCostosJudiciales.SelectedValue;
        lblNombreProcesoJudicial.Text = ddlCostosJudiciales.SelectedItem.ToString();
    }

    protected void rdFiltros_CheckedChanged(object sender, EventArgs e)
    {
        if (rdFiltros.Checked)
        {
            FiltrosDiv.Visible = true;
            ConsultasDiv.Visible = false;
        }
    }

    protected void rdConsulta_CheckedChanged(object sender, EventArgs e)
    {
        if (rdConsulta.Checked)
        {
            ConsultasDiv.Visible = true;
            FiltrosDiv.Visible = false;
        }
    }

    protected void rdNumJuicio_CheckedChanged(object sender, EventArgs e)
    {
        if (rdNumJuicio.Checked)
        {
            NumJuicioDiv.Visible = true;
            CodSocioDiv.Visible = false;
        }
    }

    protected void lnkSocio0_Click(object sender, EventArgs e)
    {
        lnkSocio0_ModalPopupExtender.Show();
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        cargarNombreSocio();
    }

    void cargarNombreSocio()
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            txtSocio.Text = null;

            //DataSet dt1 = ((new clsInformacion(objGen)).CargarDatosSql("select MCLI_NUMERO_ID, CODIGO_SOCIO, MCLI_APELLIDO_MAT, MCLI_APELLIDO_PAT, MCLI_NOMBRES from socios WHERE CODIGO_SOCIO=" + txtCodSocioFiltro.Text, out sError));
            //if (sError.Trim().Length == 0)
            //{
            //    if (dt1.Tables[0].Rows.Count != 0)
            //    {
            //        txtSocio.Text = dt1.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString().Trim() + " " + dt1.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString().Trim() + " " + dt1.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString().Trim();
            //    }
            //    else
            //    {
            //        txtCodSocioFiltro.Text = null;
            //        OKMessageBox1.ShowMessage("No existe ningun socio con el codigo ingresado...");
            //    }
            //}
            DataSet dt1 = ((new clsInformacion(objGen)).CargarDatosSql("select vds.mcli_numero_id, vds.codigo_socio, vds.nombres_socio from v_datos_socios vds where codigo_socio = " + txtCodSocioFiltro.Text, out sError));
            if (sError.Trim().Length == 0)
            {
                if (dt1.Tables[0].Rows.Count != 0)
                {
                    txtSocio.Text = dt1.Tables[0].Rows[0]["nombres_socio"].ToString().Trim();
                }
                else
                {
                    txtCodSocioFiltro.Text = null;
                    OKMessageBox1.ShowMessage("No existe ningun socio con el codigo ingresado...");
                }
            }
            else
            {
                txtCodSocioFiltro.Text = null;
                OKMessageBox1.ShowMessage(sError);
            }
        }
        catch (Exception ex)
        {
            txtCodSocioFiltro.Text = null;
            //OKMessageBox1.ShowMessage(ex + "", "No se ha podido cargar el nombre del socio.");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR NOMBRE SOCIO", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR NOMBRE SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void rdCodSocio_CheckedChanged(object sender, EventArgs e)
    {
        if (rdCodSocio.Checked)
        {
            NumJuicioDiv.Visible = false;
            CodSocioDiv.Visible = true;
        }
    }

    protected void txtCodSocioFiltro_TextChanged(object sender, EventArgs e)
    {
        cargarNombreSocio();
    }

    void BusquedaConsultas(string NumJuicio, string CodSocio)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        string sPVError, sError;

        try
        {
            DataSet ds = (new clsAbogados(objGen)).CargarCreditosJudiciales(objUse.SCodigoEmp, objUse.SCodigoUser, NumJuicio, CodSocio, out sPVError, out sError);
            if(sError.Trim().Length == 0)
            {
                if(sPVError.Trim().Length == 0)
                {
                    grdCreditosCostosJudi.DataSource = ds.Tables[0];
                    grdCreditosCostosJudi.DataBind();
                }
                else
                {
           
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSQUEDA CONSULTAS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSQUEDA CONSULTAS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSQUEDA CONSULTAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSQUEDA CONSULTAS");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSQUEDA CONSULTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSQUEDA CONSULTAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdCreditosCostosJudi_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            String sColor = ((Label)e.Row.FindControl("lblColorGRDCREDCOSTJU")).Text;

            e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml(sColor);
        }
    }

    r2d2 r = new r2d2();
    protected void cmimprimir_Click(object sender, EventArgs e)
    {
        string FechaCuadre = System.DateTime.Now.ToString("dd/MM/yyyy");
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        //DataSet ds = ((new clsInformacion(objGen)).CargarDatosSql("SELECT 'MOD' OPCION, TO_CHAR(DCJ.CJ_CODIGO) CJ_CODIGO, TO_CHAR(DCJ.ABO_CODIGO) ABO_CODIGO, "
        //                                                              + "(SELECT CJ_DESCRIPCION FROM CRED_PARAMETROS_COSTO_JUDICIAL WHERE CJ_CODIGO = DCJ.CJ_CODIGO)AS DESCRIP_COSTO_JUDICIAL, "
        //                                                              + "(SELECT ABO_NOMBRE  FROM ABOGADOS WHERE ABO_CODIGO = DCJ.ABO_CODIGO) AS ABOGADO, "
        //                                                              + "TO_CHAR(CCJ.CJ_FECHA, 'DD/MM/YYYY') CJ_FECHA, TO_CHAR(CCJ.CJ_NUMERO) CJ_NUMERO, TO_CHAR(CCJ.CODIGO_USUARIO) CODIGO_USUARIO, "
        //                                                              + "(SELECT USU_APELLIDOS || ' ' || USU_NOMBRES FROM SIFV_USUARIOS_SISTEMA WHERE CODIGO_USUARIO = CCJ.CODIGO_USUARIO) AS NOMBRES_USUARIO, "
        //                                                              + "TO_CHAR(CCJ.NUMERO_CREDITO)NUMERO_CREDITO, DCJ.CJ_MOTIVO, DCJ.CJ_RECIBO, TO_CHAR(DCJ.CJ_VALOR) CJ_VALOR, DCJ.ESTADO, "
        //                                                              + "CASE WHEN DCJ.ESTADO = 'P' THEN  'PENDIENTE' WHEN DCJ.ESTADO = 'E' THEN 'ELIMINADO' ELSE 'CANCELADO' END AS NOMBRE_ESTADO, TO_CHAR(COD_TRAMITE) COD_TRAMITE, "
        //                                                              + "(SELECT NOMBRETRAMITE FROM CRED_TRAMITE_JUDICIAL WHERE COD_TRAMITE = DCJ.COD_TRAMITE) NOMBRE_TRAMITE, CIUDAD_DEMANDA, "
        //                                                              + "(SELECT DESCRIPCION FROM SIFV_CIUDADES D WHERE D.CODIGO_PAIS = TO_NUMBER(SUBSTR(DCJ.CIUDAD_DEMANDA, 1, 2)) AND D.CODIGO_PROVINCIA = TO_NUMBER(SUBSTR(DCJ.CIUDAD_DEMANDA, 3, 2)) "
        //                                                              + "AND D.CODIGO_CIUDAD = TO_NUMBER(SUBSTR(DCJ.CIUDAD_DEMANDA, 5, 2))) CUIDAD_NOMBRE, "
        //                                                              + "TO_CHAR(COD_CAUTELAR) COD_CAUTELAR, (SELECT DESCRIPCION FROM CRED_MEDIDA_CAUTELAR WHERE COD_CAUTELAR = DCJ.COD_CAUTELAR) NOM_CAUTELAR, "
        //                                                              + "TO_CHAR(CUANTIA) CUANTIA,A_QUIEN,ESTADO_PROCESO,(SELECT CJ_CODIGO|| ' ' ||CJ_DESCRIPCION FROM CRED_PARAMETROS_COSTO_JUDICIAL WHERE CJ_CODIGO = DCJ.CJ_CODIGO) NOM_PROCESO, NRO_JUCIO, NRO_JUZGADO, "
        //                                                              + "(select (select f_nombre_socio(c.codigo_socio) from dual) "
        //                                                              + "from cred_creditos c where numero_credito = ccj.numero_credito) nombre_socio, "
        //                                                              + "(select codigo_socio from cred_creditos c where numero_credito = ccj.numero_credito) codigo_socio, "
        //                                                              + "(select (select descripcion from sifv_sucursales where codigo_sucursal=c.codigo_sucursal)  from cred_creditos c where numero_credito = ccj.numero_credito) sucursal "
        //                                                          + "FROM CRED_DETALLE_COSTOS_JUDICIALES DCJ, CRED_CAB_COSTOS_JUDICIALES CCJ "
        //                                                          + "WHERE CCJ.CJ_NUMERO = DCJ.CJ_NUMERO AND trunc(CCJ.CJ_FECHA) = '" + txtFechaCorte.Text+ "' "
        //                                                          + "AND CCJ.CODIGO_USUARIO = " + objUse.SCodigoUser
        //                                                         + " ORDER BY TO_DATE(CJ_FECHA, 'DD/MM/YYYY') DESC,TO_NUMBER(CJ_NUMERO) DESC ", out sError)); 
        DataSet ds = ((new clsInformacion(objGen)).CargarDatosSql("SELECT 'MOD' OPCION, TO_CHAR(DCJ.CJ_CODIGO) CJ_CODIGO, TO_CHAR(DCJ.ABO_CODIGO) ABO_CODIGO, "
                                                                      + "(SELECT CJ_DESCRIPCION FROM CRED_PARAMETROS_COSTO_JUDICIAL WHERE CJ_CODIGO = DCJ.CJ_CODIGO)AS DESCRIP_COSTO_JUDICIAL, "
                                                                      + "(SELECT ABO_NOMBRE  FROM ABOGADOS WHERE ABO_CODIGO = DCJ.ABO_CODIGO) AS ABOGADO, "
                                                                      + "TO_CHAR(CCJ.CJ_FECHA, 'DD/MM/YYYY') CJ_FECHA, TO_CHAR(CCJ.CJ_NUMERO) CJ_NUMERO, TO_CHAR(CCJ.CODIGO_USUARIO) CODIGO_USUARIO, "
                                                                      + "(SELECT USU_APELLIDOS || ' ' || USU_NOMBRES FROM SIFV_USUARIOS_SISTEMA WHERE CODIGO_USUARIO = CCJ.CODIGO_USUARIO) AS NOMBRES_USUARIO, "
                                                                      + "TO_CHAR(CCJ.NUMERO_CREDITO)NUMERO_CREDITO, DCJ.CJ_MOTIVO, DCJ.CJ_RECIBO, TO_CHAR(DCJ.CJ_VALOR) CJ_VALOR, DCJ.ESTADO, "
                                                                      + "CASE WHEN DCJ.ESTADO = 'P' THEN  'PENDIENTE' WHEN DCJ.ESTADO = 'E' THEN 'ELIMINADO' ELSE 'CANCELADO' END AS NOMBRE_ESTADO, TO_CHAR(COD_TRAMITE) COD_TRAMITE, "
                                                                      + "(SELECT NOMBRETRAMITE FROM CRED_TRAMITE_JUDICIAL WHERE COD_TRAMITE = DCJ.COD_TRAMITE) NOMBRE_TRAMITE, CIUDAD_DEMANDA, "
                                                                      + "(SELECT DESCRIPCION FROM SIFV_CIUDADES D WHERE D.CODIGO_PAIS = TO_NUMBER(SUBSTR(DCJ.CIUDAD_DEMANDA, 1, 2)) AND D.CODIGO_PROVINCIA = TO_NUMBER(SUBSTR(DCJ.CIUDAD_DEMANDA, 3, 2)) "
                                                                      + "AND D.CODIGO_CIUDAD = TO_NUMBER(SUBSTR(DCJ.CIUDAD_DEMANDA, 5, 2))) CUIDAD_NOMBRE, "
                                                                      + "TO_CHAR(COD_CAUTELAR) COD_CAUTELAR, (SELECT DESCRIPCION FROM CRED_MEDIDA_CAUTELAR WHERE COD_CAUTELAR = DCJ.COD_CAUTELAR) NOM_CAUTELAR, "
                                                                      + "TO_CHAR(CUANTIA) CUANTIA,A_QUIEN,ESTADO_PROCESO,(SELECT CJ_CODIGO|| ' ' ||CJ_DESCRIPCION FROM CRED_PARAMETROS_COSTO_JUDICIAL WHERE CJ_CODIGO = DCJ.CJ_CODIGO) NOM_PROCESO, NRO_JUCIO, NRO_JUZGADO, "
                                                                      + "(select (select f_nombre_socio(c.codigo_socio) from dual) "
                                                                      + "from cred_creditos c where numero_credito = ccj.numero_credito) nombre_socio, "
                                                                      + "(select codigo_socio from cred_creditos c where numero_credito = ccj.numero_credito) codigo_socio, "
                                                                      + "(select (select ag.nombre_agencia from VIMACOOP.sifv_agencias ag where ag.codigo_agencia = c.codigo_sucursal)  from cred_creditos c where numero_credito = ccj.numero_credito) sucursal "
                                                                  + "FROM CRED_DETALLE_COSTOS_JUDICIALES DCJ, CRED_CAB_COSTOS_JUDICIALES CCJ "
                                                                  + "WHERE CCJ.CJ_NUMERO = DCJ.CJ_NUMERO AND trunc(CCJ.CJ_FECHA) = '" + txtFechaCorte.Text+ "' "
                                                                  + "AND CCJ.CODIGO_USUARIO = " + objUse.SCodigoUser
                                                                 + " ORDER BY TO_DATE(CJ_FECHA, 'DD/MM/YYYY') DESC,TO_NUMBER(CJ_NUMERO) DESC ", out sError)); 

        
        DataSet ds1 = ((new clsInformacion(objGen)).CargarDatosSql("SELECT USU_NOMBRES|| ' ' || USU_APELLIDOS  AS COORDINADOR "
                                                                  + "FROM SIFV_USUARIOS_SISTEMA "
                                                                  + "WHERE TRIM(USU_CARGO) = 'Coordinador de Cobranzas' AND ESTADO = 'A' AND ROWNUM=1", out sError));
        if (sError.Length == 0)
        {
            if (ds1.Tables[0].Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("Error, No existe Coordinador de Cobranzas");
                return;

            }
        }
        else
        {
          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS Coordinador de Cobranzas", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS Coordinador de Cobranzas");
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
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\BandejaCreditoCuadre_" + sIP + ".pdf";

            string sOutMeses, sOutDias;

            clsTexto t = new clsTexto();

            //--------------INICIO PDF----------------

            //Document Doc = new Document(iTextSharp.text.PageSize.A4);
            //Doc.AddAuthor("Juancar Barrera");
            //Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            //Doc.SetMargins( 15.0f, 05.0f, 10.0f, 50);

            //Doc.SetMargins(25, 30, 05, 05);

            //  PdfWriter.GetInstance(Doc, new FileStream(fics, FileMode.Create));

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            //iTextSharp.text.Document Doc = new iTextSharp.text.Document();
            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(45, 40, 45, 18);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();
            //iTextSharp.text.FontFactory.GetFont("Consolas", 9, iTextSharp.text.Font.NORMAL)
            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 07, Font.BOLD);
            Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
            Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 07, Font.NORMAL);
            Font letratitulos = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL);

            PdfPTable tfinf = new PdfPTable(8);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tfinf.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tfinf.TotalWidth = page.Width - 90;                 //Le damos el tamaño de la tabla
            tfinf.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tfinf.HorizontalAlignment = 0;
            float[] widths = new float[] { .1f, .2f, .1f, .1f, .1f, .1f, .1f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tfinf.SetWidths(widths);                            //Agregamos los anchos a nuestra tabla

            PdfPTable tcab = new PdfPTable(3);
            tcab.WidthPercentage = 100;
            tcab.TotalWidth = page.Width - 90;
            tcab.LockedWidth = true;
            tcab.HorizontalAlignment = 0;
            float[] widthsCab = new float[] { .3f, .5f, .3f };
            tcab.SetWidths(widthsCab);
            tcab.SpacingBefore = 10f;

            PdfPTable tpag1 = new PdfPTable(6);
            tpag1.WidthPercentage = 100;
            tpag1.HorizontalAlignment = 0;
            float[] widthstpag1 = new float[] { .1f, .1f, .3f, .1f, .4f, .1f };
            tpag1.SetWidths(widthstpag1);

            PdfPTable tpag2 = new PdfPTable(3);
            tpag2.WidthPercentage = 100;
            tpag2.HorizontalAlignment = 0;
            float[] widthstpag2 = new float[] { .1f, .2f, .1f };
            tpag2.SetWidths(widthstpag2);

            PdfPTable tpag3 = new PdfPTable(3);
            tpag3.WidthPercentage = 100;
            tpag3.HorizontalAlignment = 0;
            float[] widthstpag3 = new float[] { .3f, .3f, .3f };
            tpag3.SetWidths(widthstpag3);

            PdfPTable tTitCert = new PdfPTable(6);
            tTitCert.WidthPercentage = 100;
            tTitCert.TotalWidth = page.Width - 90;
            tTitCert.HorizontalAlignment = 0;
            float[] widthstTitCert = new float[] { 0.25f, .1f, .1f, 0.18f, .1f, .1f };
            tTitCert.SetWidths(widthstTitCert);

            PdfPTable tDetCert = new PdfPTable(6);
            tDetCert.WidthPercentage = 100;
            tDetCert.HorizontalAlignment = 0;
            float[] widthstDetCert = new float[] { .1f, .1f, .3f, .1f, .4f, .1f };
            tDetCert.SetWidths(widthstDetCert);
            //tDetComp.SpacingAfter = 01f;

            PdfPTable tTitCertDep = new PdfPTable(5);
            tTitCertDep.WidthPercentage = 100;
            tTitCertDep.TotalWidth = page.Width - 90;
            tTitCertDep.HorizontalAlignment = 0;
            float[] widthstTitCertDep = new float[] { 0.25f, .1f, 0.18f, .1f, .1f };
            tTitCertDep.SetWidths(widthstTitCertDep);



            PdfPTable tDetCertDep = new PdfPTable(5);
            tDetCertDep.WidthPercentage = 100;
            tDetCertDep.TotalWidth = page.Width - 90;
            tDetCertDep.HorizontalAlignment = 0;
            float[] widthstDetCertDep = new float[] { 0.25f, .1f, 0.18f, .1f, .1f };
            tDetCertDep.SetWidths(widthstDetCertDep);

            PdfPTable tRecuadro = new PdfPTable(5);
            tRecuadro.WidthPercentage = 100;
            tRecuadro.TotalWidth = page.Width - 90;
            float[] widthstRecuadro = new float[] { .3f, .1f, .1f, .1f, .1f };
            tRecuadro.SpacingAfter = 30f;
            // tRecuadro.SpacingBefore = 30f;


            PdfPTable tRecuadro1 = new PdfPTable(5);
            tRecuadro1.WidthPercentage = 100;
            tRecuadro1.TotalWidth = page.Width - 90;
            float[] widthstRecuadro1 = new float[] { .3f, .1f, .1f, .1f, .1f };

            PdfPCell celd = new PdfPCell(new Phrase("CUADRE DIARIO DE GESTION LEGAL", letratitulos));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 3;
            tcab.AddCell(celd);

            PdfPCell celd1 = new PdfPCell(new Phrase("Usuario :    " + objUse.SNomApe, letraFirmas));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_LEFT;
            celd1.Colspan = 3;
            tcab.AddCell(celd1);

            PdfPCell celd2 = new PdfPCell(new Phrase("Fecha Corte : " + Convert.ToDateTime(txtFechaCorte.Text).ToString("dd") + " de " + Convert.ToDateTime(txtFechaCorte.Text).ToString("MMMM") + " de " + Convert.ToDateTime(txtFechaCorte.Text).ToString("yyyy") + "\n\n\n", letraFirmas));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
            celd2.Colspan = 3;
            tcab.AddCell(celd2);

            Doc.Add(tcab);


            PdfPCell celd4 = new PdfPCell(new Phrase("# Credito", letraTabla));
            celd4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd4.HorizontalAlignment = Element.ALIGN_CENTER;
            tpag1.AddCell(celd4);

            PdfPCell celd5 = new PdfPCell(new Phrase("Cod. Socio", letraTabla));
            celd5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd5.HorizontalAlignment = Element.ALIGN_CENTER;
            tpag1.AddCell(celd5);

            PdfPCell celd6 = new PdfPCell(new Phrase("Nomb. Socio", letraTabla));
            celd6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd6.HorizontalAlignment = Element.ALIGN_CENTER;
            tpag1.AddCell(celd6);

            PdfPCell celd7 = new PdfPCell(new Phrase("Sucursal", letraTabla));
            celd7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd7.HorizontalAlignment = Element.ALIGN_CENTER;
            tpag1.AddCell(celd7);

            PdfPCell celd8 = new PdfPCell(new Phrase("Observacion", letraTabla));
            celd8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd8.HorizontalAlignment = Element.ALIGN_CENTER;
            tpag1.AddCell(celd8);

            PdfPCell celd9 = new PdfPCell(new Phrase("Tipo Proceso", letraTabla));
            celd9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd9.HorizontalAlignment = Element.ALIGN_CENTER;
            tpag1.AddCell(celd9);

            Doc.Add(tpag1);


            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {

                    PdfPCell celDetCert = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["NUMERO_CREDITO"].ToString(), letravalor));
                    celDetCert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCert.HorizontalAlignment = Element.ALIGN_CENTER;

                    PdfPCell celDetCertCta = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["CODIGO_SOCIO"].ToString(), letravalor));
                    celDetCertCta.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCertCta.HorizontalAlignment = Element.ALIGN_CENTER;

                    PdfPCell celDetCert1 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["nombre_socio"].ToString(), letravalor));
                    celDetCert1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCert1.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celDetCert2 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["sucursal"].ToString(), letravalor));
                    celDetCert2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCert2.HorizontalAlignment = Element.ALIGN_CENTER;

                    PdfPCell celDetCert3 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["DESCRIP_COSTO_JUDICIAL"].ToString(), letravalor));
                    celDetCert3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCert3.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celDetCert4 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["NOM_PROCESO"].ToString(), letravalor));
                    celDetCert4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCert4.HorizontalAlignment = Element.ALIGN_CENTER;

                    tDetCert.AddCell(celDetCert);
                    tDetCert.AddCell(celDetCertCta);
                    tDetCert.AddCell(celDetCert1);
                    tDetCert.AddCell(celDetCert2);
                    tDetCert.AddCell(celDetCert3);
                    tDetCert.AddCell(celDetCert4);

                }

                PdfPCell celda = new PdfPCell((tDetCert));
                celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celda.HorizontalAlignment = Element.ALIGN_CENTER;
                celda.BorderWidth = 1f;
                celda.Colspan = 5;
                tRecuadro.AddCell(celda);

                Doc.Add(tRecuadro);


                PdfPCell celda1 = new PdfPCell(new Phrase("\n___________________________________\n\n"
                + objUse.SNomApe, letraFirmas));
                celda1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celda1.HorizontalAlignment = Element.ALIGN_CENTER;

                PdfPCell celda2 = new PdfPCell(new Phrase(" ", letraFirmas));
                celda2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celda2.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celda3 = new PdfPCell(new Phrase("\n___________________________________\n\n"
                + ds1.Tables[0].Rows[0]["COORDINADOR"].ToString(), letraFirmas));
                celda3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celda3.HorizontalAlignment = Element.ALIGN_CENTER;

                tpag3.AddCell(celda1);
                tpag3.AddCell(celda2);
                tpag3.AddCell(celda3);
                Doc.Add(tpag3);


                System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new StringReader(html));

                Doc.Close();
                string path = fic;
                WebClient client = new WebClient();
                Byte[] buffer = client.DownloadData(path);

                if (buffer != null)
                {
                    Response.ContentType = "application/pdf";

                    Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                    Response.TransmitFile(path);
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("No existe registros para esta fecha");
                return;
            }
        }
        catch (Exception ex)
        {
           // OKMessageBox1.ShowMessage("No se puede ejecutar la impresión de este Documento, revise los datos ingresados. " + ex);
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRESION DOCUMENTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRESION DOCUMENTO");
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