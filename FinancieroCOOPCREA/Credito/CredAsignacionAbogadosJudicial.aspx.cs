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
using CapaDatosExtremeMediator.Modelos;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Runtime.Remoting;

public partial class Credito_CredAsignacionAbogadosJudicial : System.Web.UI.Page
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
                            "Numero Linea: " + linea;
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

                ddlAbogadoDestino.DataValueField = "ABO_CODIGO";
                ddlAbogadoDestino.DataTextField = "ABO_NOMBRE";
                ddlAbogadoDestino.DataSource = dt.Tables[1];
                ddlAbogadoDestino.DataBind();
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

    private void ListaCreditosJudiciales(string sEstadoJudicial, string sFechaIncial, string sFechaFinal, string sFechaCorte, string sTodos, string sCodigoAbogado, string sTodosAbogados,
                                         out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error = "";
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsConsultas((objGeneral)Session["servidor"])).creditosJudiciales(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                    ((objUsario)Session["usuarios"]).SCodigoUser, sEstadoJudicial, sFechaIncial, sFechaFinal, sFechaCorte,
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
                                                                                       ((objUsario)Session["usuarios"]).SCodigoUser, "1",
                                                                                       txtFechaInicial.Text, txtFechaFinal.Text, txtFechaCorte.Text, "S", ddlAbogados.SelectedValue, "N", out sPV_Error, out sError);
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

    protected void btnProcesar_Click(object sender, EventArgs e)
    {
        busquedaFiltros();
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

        ListaCreditosJudiciales(ddlCostosJudiciales.SelectedValue, txtFechaInicial.Text, txtFechaFinal.Text, txtFechaCorte.Text,
                                chkTodos.Checked ? "S" : "N", ddlAbogados.SelectedValue, "N",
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
                       "<td align=" + "right" + "><b>" + sDiasMora + "</b></td>" +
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
        sTemp.Append("<tr>" +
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
            //else
            //{
            //    txtCodSocioFiltro.Text = null;
            //    OKMessageBox1.ShowMessage(sError);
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR NOMBRE SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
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
        catch (Exception ex)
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

    protected void chkSeleccionarTodos_CheckedChanged(object sender, EventArgs e)
    {
        if (chkSeleccionarTodos.Checked == true)
        {
            for (int i = 0; i < grdCreditosCostosJudi.Rows.Count; i++)
                ((CheckBox)grdCreditosCostosJudi.Rows[i].FindControl("chkSeleccionaPend")).Checked = true;

        }
        else
        {
            for (int i = 0; i < grdCreditosCostosJudi.Rows.Count; i++)
                ((CheckBox)grdCreditosCostosJudi.Rows[i].FindControl("chkSeleccionaPend")).Checked = false;
        }
    }

    protected void ddlAbogadoDestino_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlAbogadoDestino.SelectedValue == ddlAbogados.SelectedValue)
        {
            ddlAbogadoDestino.SelectedValue = "0";
            OKMessageBox1.ShowMessage("El abogado destino no puede ser igual al abogado origen.");
            return;
        }
    }

    private void secuencial(out string secuencia, out string mensajeError, out string etiqueta)
    {
        string sPVError;
        secuencia = "";
        mensajeError = "";
        etiqueta = "";

        try
        {
            DataSet ds = (new clsConsultas((objGeneral)Session["servidor"])).secuenciaCargaCambioAbogado(out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    secuencia = ds.Tables[0].Rows[0]["SECUENCIA"].ToString();
                }
                else
                {
                    etiqueta = "MENSAJE_BD: SECUENCIA";
                    mensajeError = sPVError;
                }
            }
            else
            {
                etiqueta = "ERROR : SECUENCIA";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception BD : SECUENCIA";
            mensajeError = "" + ex;
        }
    }

    protected void btnGenCambioAbogado_Click(object sender, EventArgs e)
    {
        string sPvError = "", secuencia, mensajeError, etiqueta;

        try
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("CJ_CODIGO");
            dt.Columns.Add("OPCION");
            dt.Columns.Add("NUMERO_CREDITO");
            dt.Columns.Add("CODIGO_USUARIO");
            dt.Columns.Add("CJ_MOTIVO");
            dt.Columns.Add("CJ_RECIBO");
            dt.Columns.Add("CJ_VALOR");
            dt.Columns.Add("ESTADO");
            dt.Columns.Add("ABO_CODIGO");
            dt.Columns.Add("CJ_NUMERO");
            dt.Columns.Add("COD_CAUTELAR");
            dt.Columns.Add("COD_TRAMITE");
            dt.Columns.Add("NRO_JUCIO");
            dt.Columns.Add("NRO_JUZGADO");
            dt.Columns.Add("CUANTIA");
            dt.Columns.Add("A_QUIEN");
            dt.Columns.Add("ESTADO_PROCESO");
            dt.Columns.Add("CIUDAD_DEMANDA");
            dt.Columns.Add("MEDIDA_CAUTELAR");

            for (int i = 0; i < grdCreditosCostosJudi.Rows.Count; i++)
            {
                if (((CheckBox)grdCreditosCostosJudi.Rows[i].FindControl("chkSeleccionaPend")).Checked == true)
                {
                    DataRow dw = dt.NewRow();

                    dw["CJ_CODIGO"] = ((Label)grdCreditosCostosJudi.Rows[i].FindControl("lblCostoCtoJuGRDCREDCOSTJU")).Text;
                    dw["OPCION"] = "NEW";
                    dw["NUMERO_CREDITO"] = ((Label)grdCreditosCostosJudi.Rows[i].FindControl("lblNumCreditoGRDCREDCOSTJU")).Text;
                    dw["CODIGO_USUARIO"] = ((objUsario)Session["usuarios"]).SCodigoUser;
                    dw["CJ_MOTIVO"] = txtMotivo.Text;
                    dw["CJ_RECIBO"] = ((Label)grdCreditosCostosJudi.Rows[i].FindControl("lblRecibidoGRDCREDCOSTJU")).Text;
                    dw["CJ_VALOR"] = "0";//((Label)grdCreditosCostosJudi.Rows[i].FindControl("lblValorGRDCREDCOSTJU")).Text.Trim().Length == 0 ? "0" : ((Label)grdCreditosCostosJudi.Rows[i].FindControl("lblValorGRDCREDCOSTJU")).Text.Trim();
                    dw["ESTADO"] = "P";
                    dw["ABO_CODIGO"] = ddlAbogadoDestino.SelectedValue;
                    dw["CJ_NUMERO"] = "";
                    dw["COD_CAUTELAR"] = ((Label)grdCreditosCostosJudi.Rows[i].FindControl("lblCodCautelarGRDCREDCOSTJU")).Text;
                    dw["COD_TRAMITE"] = ((Label)grdCreditosCostosJudi.Rows[i].FindControl("lblCodTramiteGRDCREDCOSTJU")).Text;
                    dw["NRO_JUCIO"] = ((Label)grdCreditosCostosJudi.Rows[i].FindControl("lblNumoerJuicioGRDCREDCOSTJU")).Text;
                    dw["NRO_JUZGADO"] = ((Label)grdCreditosCostosJudi.Rows[i].FindControl("lblNumeroJuzgadoGRDCREDCOSTJU")).Text;
                    dw["CUANTIA"] = ((Label)grdCreditosCostosJudi.Rows[i].FindControl("lblCuantiaGRDCREDCOSTJU")).Text;
                    dw["A_QUIEN"] = ((Label)grdCreditosCostosJudi.Rows[i].FindControl("lblAquienGRDCREDCOSTJU")).Text;
                    dw["ESTADO_PROCESO"] = ((Label)grdCreditosCostosJudi.Rows[i].FindControl("lblEstadoProcesoGRDCREDCOSTJU")).Text;
                    dw["CIUDAD_DEMANDA"] = ((Label)grdCreditosCostosJudi.Rows[i].FindControl("lblCiudadDemandaGRDCREDCOSTJU")).Text;
                    dw["MEDIDA_CAUTELAR"] = ((Label)grdCreditosCostosJudi.Rows[i].FindControl("lblMenCautelarGRDCREDCOSTJU")).Text;

                    dt.Rows.Add(dw);
                }
            }

            if (dt.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar por lo menos un crédito para generar el proceso");
                return;
            }

            secuencial(out secuencia, out mensajeError, out etiqueta);
            if (mensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, etiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            if ((new clsConsultas((objGeneral)Session["servidor"])).guardarCambioAbogado(secuencia, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                            dt, out sPvError, out sError))
            {
                if (sPvError.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Se Grabo Exitosamente", "GENERAR CAMBIO");

                    ListaCreditosJudiciales(ddlCostosJudiciales.SelectedValue, txtFechaInicial.Text, txtFechaFinal.Text, txtFechaCorte.Text,
                                chkTodos.Checked ? "S" : "N", ddlAbogados.SelectedValue, "N",
                                out mensajeError, out etiqueta);
                    if (mensajeError.Length != 0)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, etiqueta);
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR CAMBIO", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR CAMBIO");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR CAMBIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR CAMBIO");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR CAMBIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR CAMBIO");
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

    protected void ddlCostosJudiciales_SelectedIndexChanged(object sender, EventArgs e)
    {
        chkTodos.Checked = false;
    }
}