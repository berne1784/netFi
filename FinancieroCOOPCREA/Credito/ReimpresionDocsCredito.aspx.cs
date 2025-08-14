using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosCredito;
using CapaDeValidacion;
using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class Credito_ReimpresionDocsCredito : System.Web.UI.Page
{
    string sError, sPVError, sPV_Error, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    int sGarante = 0;
    string sDiasVista = "";
    decimal sValorTitular = 0;
    decimal sValorGarante = 0;
    const string CODIGO_OPCION = "CRED_REIMP_DOCUMENTOS";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            TabContainer2.ActiveTabIndex = 2;

            string sMensajeError, sEtiqueta;
            DataSet ds = null;
            ListaCreditos("T", "01/01/1900", "01/01/1900", out ds, out sMensajeError, out sEtiqueta);

            txtFechaIniLiq.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinalLiq.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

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

    public void ListaCreditos(string sEstadoVisualiza, string sFechaInicial, string sFechaFinal, out DataSet dsOUT, out string sMensajeError, out string sEtiqueta)
    {
        string sMensajeErrorFechas;
        sEtiqueta = "";
        sMensajeError = "";
        dsOUT = null;

        if (sFechaInicial.Length != 0 && sFechaFinal.Length != 0)
        {
            string sValidaFechas = (new clsValidacion()).ValidaFecha("2", sFechaInicial, sFechaFinal, out sMensajeErrorFechas);
            if (sMensajeErrorFechas.Length != 0)
            {
                sEtiqueta = "ERROR : VALIDA FECHAS";
                sMensajeError = sMensajeErrorFechas;
                return;
            }
        }
        else
        {
            sMensajeError = "Tiene que Ingresar la Fecha Incial y la Fecha Final...";
            return;
        }


        try
        {
            DataSet ds = (new clsSolicitudCredito((objGeneral)Session["servidor"])).ListaBandejasCredito(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, sEstadoVisualiza, sFechaInicial, sFechaFinal, out sError);
            if (sError.Length == 0)
            {
                dsOUT = ds;
            }
            else
            {
                sEtiqueta = "ERROR : LISTA BANDEJAS DE CREDITO";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTA BANDEJAS DE CREDITO";
            sMensajeError = "" + ex;
        }
    }



    public void ValidaObsSeleccionado(GridView grd, string sNomddl, string sValueddl, string sNomTextBox, out string val, out string error)
    {
        val = "";
        error = "";
        try
        {
            for (int i = 0; i < grd.Rows.Count; i++)
            {
                if (((DropDownList)grd.Rows[i].FindControl("" + sNomddl + "")).SelectedValue == "" + sValueddl + "" && ((TextBox)grd.Rows[i].FindControl("" + sNomTextBox + "")).Text.Length == 0)
                {
                    val = "0";
                    grd.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#FA5858");
                }
            }
            return;
        }
        catch (Exception ex)
        {
            error = "Exception : VALIDAR OBS. SELECCIONADA <br>" + ex;
            return;
        }
    }

    private void GenerarExcel(string sFechaIncial, string sFechaFinal, string sTitulo, string sNombreHoja, string sNombreArchivoExcel, DataTable dt, out string sMensajeErrorExcel, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeErrorExcel = "";

        try
        {
            string ruta = @"C:\REPORTES_BANDEJA";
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
                ColumnWidth = RetornaColumnName(CW);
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void cmdActualizarCampos_Click(object sender, EventArgs e)
    {
        string sPv_Error;

        DataTable dt = new DataTable("flujoefectivo");

        dt.Columns.Add("Pn_numero_credito");
        dt.Columns.Add("Pn_estado_cred");

        DataTable dtActCred = new DataTable("ActCred");

        dtActCred.Columns.Add("Pn_Numero_credito");
        dtActCred.Columns.Add("Pv_estado_cred");
        dtActCred.Columns.Add("Pv_observaciones");
        dtActCred.Columns.Add("Pv_estado_nuevo");

    }
    protected void cmbEstado_SelectedIndexChanged(object sdocandoender, EventArgs e)
    {

    }

    protected void grdDatos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "NumCredito")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string id = ((LinkButton)row.FindControl("lnkNumCreditoGRDDAT")).Text;
                string sCodProducto = ((Label)row.FindControl("lblCodigoProductoGRDDAT")).Text;
                string sCodSocio = ((LinkButton)row.FindControl("lnkCodigoSocioGRDDATOS")).Text;

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "CREDITO", "NuevaPestanaCredito('" + id + "','" + sCodProducto + "','" + sCodSocio + "');", true);
            }
            catch (Exception ex)
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR NUMERO DE CREDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR NUMERO DE CREDITO");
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
                string sCodSocio = ((LinkButton)row.FindControl("lnkCodigoSocioGRDDATOS")).Text;

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "INFORMACION_SOCIO", "NuevaPestanaInfoSocio('" + sCodSocio + "');", true);
            }
            catch (Exception ex)
            {
                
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

        //if (e.CommandName == "ListaExcepciones")
        //{
        //    try
        //    {
        //        GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
        //        string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDDAT")).Text;
        //        string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDDAT")).Text;

        //        IframeEx.Attributes["src"] = "PopupListaExcepcionesCreditos.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
        //        ModalPopupExtenderEx.Show();
        //    }
        //    catch (Exception ex)
        //    {
        //        OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR EXCEPCIONES CRÉDITO");
        //    }
        //}


        //if (e.CommandName == "valor_cred")
        //{
        //    try
        //    {
        //        GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
        //        string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDDAT")).Text;
        //        string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDDAT")).Text;

        //        IframeEx.Attributes["src"] = "PopupEstadosCredito.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
        //        ModalPopupExtenderEx.Show();
        //    }
        //    catch (Exception ex)
        //    {
        //        OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR VALOR CRÉDITO REVISIÓN");
        //    }
        //}

        //if (e.CommandName == "ObsCreditoREV")
        //{
        //    try
        //    {
        //        GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
        //        string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDDAT")).Text;
        //        string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDDAT")).Text;

        //        IframeOBS.Attributes["src"] = "PopupObservacionesCreditosBandeja.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
        //        ModalPopupExtenderOBS.Show();
        //    }
        //    catch (Exception ex)
        //    {
        //        OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR OBSERVACIONES CRÉDITO REVISIÓN");
        //    }
        //}
    }

    protected void grdCreditoTecnicoAprob_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "NumCredito")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string id = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDTECAPRO")).Text;
                string sCodProducto = ((Label)row.FindControl("lblCodigoProductoGRDCREDTECAPRO")).Text;
                string sCodSocio = ((LinkButton)row.FindControl("lnkCodigoSocioGRDCREDTECAPRO")).Text;

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "CREDITO", "NuevaPestanaCredito('" + id + "','" + sCodProducto + "','" + sCodSocio + "');", true);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR NUMERO DE CREDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR NUMERO DE CREDITO");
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
                string sCodSocio = ((LinkButton)row.FindControl("lnkCodigoSocioGRDCREDTECAPRO")).Text;

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "INFORMACION_SOCIO", "NuevaPestanaInfoSocio('" + sCodSocio + "');", true);
            }
            catch (Exception ex)
            {
               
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

        //if (e.CommandName == "valor_credito")
        //{
        //    try
        //    {
        //        GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
        //        string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDTECAPRO")).Text;
        //        string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDCREDPEN")).Text;

        //        IframeEx.Attributes["src"] = "PopupEstadosCredito.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
        //        ModalPopupExtenderEx.Show();
        //    }
        //    catch (Exception ex)
        //    {
        //        OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR VALOR CRÉDITO REVISIÓN");
        //    }
        //}

        //if (e.CommandName == "ObsCreditoTEC")
        //{
        //    try
        //    {
        //        GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
        //        string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDTECAPRO")).Text;
        //        string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDCREDPEN")).Text;

        //        IframeOBS.Attributes["src"] = "PopupObservacionesCreditosBandeja.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
        //        ModalPopupExtenderOBS.Show();
        //    }
        //    catch (Exception ex)
        //    {
        //        OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR OBSERVACIONES CRÉDITO REVISIÓN");
        //    }
        //}
    }

    protected void grdCreditosPendientes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "NumCredito")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string id = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDPEN")).Text;
                string sCodProducto = ((Label)row.FindControl("lblCodigoProductoGRDCREDPEN")).Text;
                string sCodSocio = ((LinkButton)row.FindControl("lnkCodigoSocioGRDCREDPEN")).Text;

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "CREDITO", "NuevaPestanaCredito('" + id + "','" + sCodProducto + "','" + sCodSocio + "');", true);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR NUMERO DE CREDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR NUMERO DE CREDITO");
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
                string sCodSocio = ((LinkButton)row.FindControl("lnkCodigoSocioGRDCREDPEN")).Text;

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "INFORMACION_SOCIO", "NuevaPestanaInfoSocio('" + sCodSocio + "');", true);
            }
            catch (Exception ex)
            {
                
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

        //if (e.CommandName == "valor_credito_pend")
        //{
        //    try
        //    {
        //        GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
        //        string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDPEN")).Text;
        //        string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDCREDPEN")).Text;

        //        IframeEx.Attributes["src"] = "PopupEstadosCredito.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
        //        ModalPopupExtenderEx.Show();
        //    }
        //    catch (Exception ex)
        //    {
        //        OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR VALOR CRÉDITO PENDIENTES");
        //    }
        //}

        //if (e.CommandName == "ObsCreditoPEN")
        //{
        //    try
        //    {
        //        GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
        //        string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDPEN")).Text;
        //        string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDCREDPEN")).Text;

        //        IframeOBS.Attributes["src"] = "PopupObservacionesCreditosBandeja.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
        //        ModalPopupExtenderOBS.Show();
        //    }
        //    catch (Exception ex)
        //    {
        //        OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR VALOR CRÉDITO PENDIENTES");
        //    }
        //}
    }

    protected void btnBuscarCredLiq_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds = null;
        ListaCreditos("L", txtFechaIniLiq.Text, txtFechaFinalLiq.Text, out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            grdCreditosLiquidados.DataSource = ds.Tables[0];
            grdCreditosLiquidados.DataBind();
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

    protected void grdCreditosApro_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "NumCredito")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string id = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDAPRO")).Text;
                string sCodProducto = ((Label)row.FindControl("lblCodigoProductoGRDCREDAPRO")).Text;
                string sCodSocio = ((LinkButton)row.FindControl("lnkCodigoSocioGRDCREDAPRO")).Text;

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "CREDITO", "NuevaPestanaCredito('" + id + "','" + sCodProducto + "','" + sCodSocio + "');", true);
            }
            catch (Exception ex)
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR NUMERO DE CREDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR NUMERO DE CREDITO");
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
                string sCodSocio = ((LinkButton)row.FindControl("lnkCodigoSocioGRDCREDAPRO")).Text;

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "INFORMACION_SOCIO", "NuevaPestanaInfoSocio('" + sCodSocio + "');", true);
            }
            catch (Exception ex)
            {
                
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

        //if (e.CommandName == "valor_credito")
        //{
        //    try
        //    {
        //        GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
        //        string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDAPRO")).Text;
        //        string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDCREDAPRO")).Text;

        //        IframeEx.Attributes["src"] = "PopupEstadosCredito.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
        //        ModalPopupExtenderEx.Show();
        //    }
        //    catch (Exception ex)
        //    {
        //        OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR VALOR CRÉDITOS APROBADOS");
        //    }
        //}

        //if (e.CommandName == "ObsCreditoAPRO")
        //{
        //    try
        //    {
        //        GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
        //        string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDAPRO")).Text;
        //        string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDCREDAPRO")).Text;

        //        IframeOBS.Attributes["src"] = "PopupObservacionesCreditosBandeja.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
        //        ModalPopupExtenderOBS.Show();
        //    }
        //    catch (Exception ex)
        //    {
        //        OKMessageBox1.ShowMessage("" + ex, "Exception : OBSERVACIONES CRÉDITOS APROBADOS");
        //    }
        //}
    }

    protected void grdCreditosLiquidados_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        if (e.CommandName == "DocPdfPagare")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                string sNumeroCredito = ((Label)grdCreditosLiquidados.Rows[rowNum].FindControl("lnkNumCreditoGRDCREDALIQ")).Text;
                string sCodigoSocio = ((Label)grdCreditosLiquidados.Rows[rowNum].FindControl("lnkCodigoSocioGRDCREDALIQ")).Text;
                string sOficial = ((Label)grdCreditosLiquidados.Rows[rowNum].FindControl("lblNomOficialCreditoGRDCREDALIQ")).Text;
                string sProducto = ((Label)grdCreditosLiquidados.Rows[rowNum].FindControl("lblCodigoProductoGRDCREDALIQ")).Text;

                IframeDOCUPDF.Attributes["src"] = "PopUpDocCred.aspx?sNumeroCredito=" + sNumeroCredito + "&sCodigoSocio=" + sCodigoSocio + "&sTipoDocumento=PG" + "&sOficial=" + sOficial + "&sProducto=" + sProducto;
                ModalPopupExtender_DOCUPDF.Show();

                //ImpPagarePDF(sNumeroCredito, sCodigoSocio);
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

              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VISUALIZAR PDF CONSULTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VISUALIZAR PDF CONSULTAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }


        if (e.CommandName == "DocPdfTabAmort")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                string sNumeroCredito = ((Label)grdCreditosLiquidados.Rows[rowNum].FindControl("lnkNumCreditoGRDCREDALIQ")).Text;
                string sCodigoSocio = ((Label)grdCreditosLiquidados.Rows[rowNum].FindControl("lnkCodigoSocioGRDCREDALIQ")).Text;
                string sOficial = ((Label)grdCreditosLiquidados.Rows[rowNum].FindControl("lblNomOficialCreditoGRDCREDALIQ")).Text;
                string sProducto = ((Label)grdCreditosLiquidados.Rows[rowNum].FindControl("lblCodigoProductoGRDCREDALIQ")).Text;

                IframeDOCUPDF.Attributes["src"] = "PopUpDocCred.aspx?sNumeroCredito=" + sNumeroCredito + "&sCodigoSocio=" + sCodigoSocio + "&sTipoDocumento=TA" + "&sOficial=" + sOficial + "&sProducto=" + sProducto;
                ModalPopupExtender_DOCUPDF.Show();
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

            
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VISUALIZAR PDF CONSULTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VISUALIZAR PDF CONSULTAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "DocPdfLiq")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                string sNumeroCredito = ((Label)grdCreditosLiquidados.Rows[rowNum].FindControl("lnkNumCreditoGRDCREDALIQ")).Text;
                string sCodigoSocio = ((Label)grdCreditosLiquidados.Rows[rowNum].FindControl("lnkCodigoSocioGRDCREDALIQ")).Text;
                string sOficial = ((Label)grdCreditosLiquidados.Rows[rowNum].FindControl("lblNomOficialCreditoGRDCREDALIQ")).Text;
                string sProducto = ((Label)grdCreditosLiquidados.Rows[rowNum].FindControl("lblCodigoProductoGRDCREDALIQ")).Text;

                IframeDOCUPDF.Attributes["src"] = "PopUpDocCred.aspx?sNumeroCredito=" + sNumeroCredito + "&sCodigoSocio=" + sCodigoSocio + "&sTipoDocumento=LQ" + "&sOficial=" + sOficial + "&sProducto=" + sProducto;
                ModalPopupExtender_DOCUPDF.Show();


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

   
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VISUALIZAR PDF CONSULTAS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VISUALIZAR PDF CONSULTAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        //if (e.CommandName == "NumCredito")
        //{
        //    try
        //    {
        //        GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
        //        string id = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDALIQ")).Text;
        //        string sCodProducto = ((Label)row.FindControl("lblCodigoProductoGRDCREDALIQ")).Text;
        //        string sCodSocio = ((LinkButton)row.FindControl("lnkCodigoSocioGRDCREDALIQ")).Text;

        //        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "CREDITO", "NuevaPestanaCredito('" + id + "','" + sCodProducto + "','" + sCodSocio + "');", true);
        //    }
        //    catch (Exception ex)
        //    {
        //        OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR NUMERO DE CREDITO");
        //    }
        //}

        //if (e.CommandName == "CodigoSocio")
        //{
        //    try
        //    {
        //        GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
        //        string sCodSocio = ((LinkButton)row.FindControl("lnkCodigoSocioGRDCREDALIQ")).Text;

        //        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "INFORMACION_SOCIO", "NuevaPestanaInfoSocio('" + sCodSocio + "');", true);
        //    }
        //    catch (Exception ex)
        //    {
        //        OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR CODIGO DEL SOCIO");
        //    }
        //}

        //if (e.CommandName == "valor_credito")
        //{
        //    try
        //    {
        //        GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
        //        string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDALIQ")).Text;
        //        string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDCREDALIQ")).Text;

        //        IframeEx.Attributes["src"] = "PopupEstadosCredito.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
        //        ModalPopupExtenderEx.Show();
        //    }
        //    catch (Exception ex)
        //    {
        //        OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR VAALOR CRÉDITOS LIQUIDADOS");
        //    }
        //}

        //if (e.CommandName == "ObsCredito")
        //{
        //    try
        //    {
        //        GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
        //        string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDALIQ")).Text;
        //        string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDCREDALIQ")).Text;

        //        IframeOBS.Attributes["src"] = "PopupObservacionesCreditosBandeja.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
        //        ModalPopupExtenderOBS.Show();
        //    }
        //    catch (Exception ex)
        //    {
        //        OKMessageBox1.ShowMessage("" + ex, "Exception : OBSERVACIONES CRÉDITOS LIQUIDADOS");
        //    }
        //}
    }

    protected void btnExcelCredTec_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        DataSet ds = null;
        DataTable dt = null;
        ListaCreditos("T", "01/01/1900", "01/01/1900", out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            dt = ds.Tables[1];
            GenerarExcel("", "", "LISTA DE CRÉDITOS EN TÉCNICO APROBADO", "CRÉDITOS EN TÉCNICO APROBADO", "Creditos_Tecnico_Aprobado", dt, out sMensajeError, out sEtiqueta);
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
    protected void btnExcelCredPend_Click(object sender, EventArgs e)
    {
        DataSet ds = null;
        DataTable dt = null;
        string sMensajeError, sEtiqueta;
        try
        {
            ds = (new clsSolicitudCredito((objGeneral)Session["servidor"])).ListaCreditosPendientes(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, out sError);
            if (sError.Length != 0)
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : INFORMACIÓN CRÉDITOS PENDIENTES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : INFORMACIÓN CRÉDITOS PENDIENTES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            dt = ds.Tables[0];
            GenerarExcel("", "", "LISTA DE CRÉDITOS EN PROCESO O EN ESTADO PENDIENTES", "CRÉDITOS PENDIENTES", "Creditos_Pendientes", dt, out sMensajeError, out sEtiqueta);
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

       
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR EXCEL", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exeption : GENERAR EXCEL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }


    r2d2 r = new r2d2();
    private void ImpPagarePDF(string sNumeroCredito, string  sCodigoSocio)
    {
        try
        {
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\Pagare_" + sIP + ".pdf";
            lblRutasArchivos.Text = fic;

            string sPatrimonio;
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            //DATOS DEL CREDITO 
            DataSet dtDatos = ((new clsInformacion(objGen)).CargarDatosSql("select * from v_datos_socios  WHERE CODIGO_SOCIO=" + sCodigoSocio, out sError));
            //----DATOS SOCIOS PAGARE--
            DataSet dti = (new clsSolicitudCredito(objGen)).DatosSocioImpPag(sCodigoSocio, sNumeroCredito, objUse.SCodigoEmp, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS SOCIO PAGARE", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS SOCIO PAGARE");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SOCIO PAGARE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS SOCIO PAGARE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            DataSet diasVista = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select max(trunc(t.fecha)) - min(trunc(c.fecha_credito)) as dias_vista, min(trunc(t.fecha)) as fecha_inicio "
                     + "from cred_tabla_amortiza_contratada t, cred_creditos c "
                     + "where t.numero_credito = c.numero_credito "
                     + "and   c.numero_credito = " + sNumeroCredito, out sError));
            if (diasVista.Tables[0].Rows.Count != 0)
            {
                sDiasVista = diasVista.Tables[0].Rows[0]["dias_vista"].ToString().Trim();
            }
            else
            {
                sDiasVista = "0";
            }


            //----DATOS DEL CRÉDITO PAGARE
            DataSet d1 = ((new clsSolicitudCredito(objGen)).DatosImpresionPagare(sNumeroCredito, sCodigoSocio, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS CRÉDITO PAGARE", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS CRÉDITO PAGARE");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS CRÉDITO PAGARE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS CRÉDITO PAGARE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            //-----DATOS GARANTES PAGARE---
            DataSet dsGar = (new clsSolicitudCredito((objGeneral)Session["servidor"])).DatosGarantesImpPag(((objUsario)Session["usuarios"]).SCodigoEmp, sNumeroCredito,
                                                                                                         out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS GARANTES PAGARE", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS GARANTES PAGARE");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS GARANTES PAGARE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS GARANTES PAGARE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            //----DATOS DEL CRÉDITO CODEUDOR
            DataSet dCod = ((new clsGarantias(objGen)).ComprobarCodeudor(sNumeroCredito, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS CREDITO CODEUDOR", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS CREDITO CODEUDOR");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS CREDITO CODEUDOR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS CREDITO CODEUDOR");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            DataSet dtSuc = ((new clsInformacion(objGen)).CargarDatosSql("select * from sifv_sucursales where codigo_sucursal = " + ((objUsario)Session["usuarios"]).SCodSuc, out sError));
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SUCURSAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS SUCURSAL");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            string porpagar = "";
            string NumCuotas = "";
            string fecha_credito = "";
            string ciudad = "";
            string sCiudad = "";
            string sTasaInteres = "";

            if (d1.Tables[0].Rows.Count != 0)
            {
                porpagar = d1.Tables[0].Rows[0]["MONTO_REAL"].ToString();
                NumCuotas = d1.Tables[0].Rows[0]["NUM_CUOTAS"].ToString();
                fecha_credito = d1.Tables[0].Rows[0]["fecha_credito"].ToString();
                ciudad = d1.Tables[0].Rows[0]["DESCRIPCION_DIR_SOCIO"].ToString().Trim();
                sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString().Trim();
                sTasaInteres = d1.Tables[0].Rows[0]["tasa_interes"].ToString().Trim();
            }

            /**************************PASAR DE NUMEROS A LETRAS*****************************/
            string sLec = "";
            string sTo = "";
            double dH = 0;

            dH = Convert.ToDouble(porpagar);

            try
            {
                //string sSep = new CultureInfo("es-ES").NumberFormat.NumberDecimalSeparator;
                Numalet let = new Numalet();
                let.MascaraSalidaDecimal = "00/100";
                let.ConvertirDecimales = false;
                let.Decimales = 0;
                let.ApocoparUnoParteEntera = true;
                sLec = let.ToCustomString(dH.ToString()).ToUpper();
                if (Math.Round((dH - Math.Truncate(dH)), 2) > 0)
                {
                    sTo = Math.Round((dH - Math.Truncate(dH)), 2).ToString().Substring(2, Math.Round((dH - Math.Truncate(dH)), 2).ToString().Length - 2);
                    if (sTo.Length == 1)
                        sTo += "0/100";
                    else
                        sTo += "/100";
                }
                else
                    sTo = "00/100";
            }
            catch (Exception ex)
            {
                sLec = ex.Message;
            }

            sLec += " " + sTo;
            /**************************FIN PASAR DE NUMEROS A LETRAS*****************************/


            clsTexto t = new clsTexto();

            //--------------INICIO PDF----------------
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Juan Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

            Doc.SetMargins(30, 30, 35, 18); // izq, der  / arriba, abajo
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 
            PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();


            PdfPTable tFirmasP = new PdfPTable(2);
            tFirmasP.WidthPercentage = 100;
            tFirmasP.TotalWidth = page.Width - 90;
            tFirmasP.HorizontalAlignment = 0;
            //float[] widthstChec1 = new float[] { .02f, .3f, .02f, .3f };
            float[] widthstFirmasP = new float[] { .4f, .4f };
            tFirmasP.SetWidths(widthstFirmasP);

            PdfPTable tFirmasG = new PdfPTable(2);
            tFirmasG.WidthPercentage = 100;
            tFirmasG.TotalWidth = page.Width - 90;
            tFirmasG.HorizontalAlignment = 0;
            //float[] widthstChec1 = new float[] { .02f, .3f, .02f, .3f };
            float[] widthstFirmasG = new float[] { .4f, .4f };
            tFirmasP.SetWidths(widthstFirmasG);

            PdfPTable tParrafos = new PdfPTable(3);
            tParrafos.WidthPercentage = 100;
            tParrafos.TotalWidth = page.Width - 90;
            tParrafos.HorizontalAlignment = 0;
            //float[] widthstChec1 = new float[] { .02f, .3f, .02f, .3f };
            float[] widthstParrafos = new float[] { .3f, .3f, .3f };
            tParrafos.SetWidths(widthstParrafos);


            PdfPTable tParrafos1 = new PdfPTable(3);
            tParrafos1.WidthPercentage = 100;
            tParrafos1.TotalWidth = page.Width - 90;
            tParrafos1.HorizontalAlignment = 0;
            //float[] widthstChec1 = new float[] { .02f, .3f, .02f, .3f };
            float[] widthstParrafos1 = new float[] { .3f, .3f, .3f };
            tParrafos1.SetWidths(widthstParrafos1);


            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letravalor1 = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);
            Font letraNroCred = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);

            //------TITULO--------------
            iTextSharp.text.Chunk c = new iTextSharp.text.Chunk
            ("\n\nNo.   " + sNumeroCredito + "\n\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 10, iTextSharp.text.Font.BOLD));
            iTextSharp.text.Paragraph p = new iTextSharp.text.Paragraph();
            p.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
            p.Font.IsBold();
            p.Add(c);
            
            BaseFont bfTimes = BaseFont.CreateFont(BaseFont.TIMES_ROMAN, BaseFont.CP1252, false);
            iTextSharp.text.Chunk c1 = new iTextSharp.text.Chunk
            ("Debo(emos) y pagaré(mos) solidaria e incondicionalmente, a " + sDiasVista + " días vista, en la ciudad de " + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() + " o en el lugar que fuera demandado o solicitado a la orden de la "
              + " COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " la suma de: " + porpagar + " (" + sLec + ")" + " dólares de los Estados Unidos de América,  por concepto de capital, "
              + "la misma será cancelada mediante vencimientos sucesivos, que tienen los plazos de vista que se adjunta en la tabla de amortización "
              + "al presente documento, en dinero en efectivo y a mí (nuestra) entera satisfacción." + "\n"

              + "Dejo(amos) expresa constancia de que este crédito lo he (mos) recibido con el interés anual del " + sTasaInteres + " % durante el plazo convenido, siendo de mi (nuestra) cuenta"
              + " todos los impuestos, tasas y comisiones que cause el cobro de este documento. En caso de mora pagaré(mos) adicionalmente el interés  de moratoria vigente a la fecha del vencimiento de esta"
              + " obligación, calculando de acuerdo con lo dispuesto en las regulaciones de la Junta de Regulación Monetaria y Financiera, sobre los dividendos atrasados y el valor del capital vencido y no pagado hasta la total"
              + " cancelación del crédito." + "\n"

              + "En caso de incurrir en mora en el pago de uno o más dividendos o parte de ellos, convengo expresamente con el acreedor la aceleración de los " +
              "pagos no vencidos aún; por cuyo motivo, el acreedor unilateralmente y con su sola aseveración, sin que medie notificación o formalidad alguna " +
              "podrá declarar de plazo vencido toda la obligación y entonces se considerarán de plazo vencido todas las obligaciones cuyos vencimientos se hubieran " +
              "anticipado como consecuencia de la aplicación de esta cláusula de aceleración de pagos pactada." + "\n"

              + "Autorizo para que en caso de mora disponga de los valores que en mi (nuestra) cuenta mantengo(amos) en la  COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " o provenientes de documentos entregados para el cobro e impute tales valores al pago total o parcial de este pagaré, intereses y los gastos ocasionados por la mora, sin que deba para esto la "
              + " COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " dar aviso alguno ni reciba nueva autorización." + "\n"

              + "Asimismo, me(nos) obligo(amos) a pagar todos los gastos judiciales, así como los honorarios profesionales que ocasione su cobro, siendo suficiente prueba de los gastos la mera aseveración del acreedor. El pago no podrá "
              + "hacerse por partes ni aún por mis (nuestros) herederos o sucesores." + "\n"

              + "En caso de juicio, renuncio(amos) fuero, domicilio y, en todo lo relativo a este instrumento, expresamente quedo(amos) sometido(s) a los jueces competentes a elección del acreedor y, a la vía ejecutiva o procedimiento que corresponda, obligándome (nos), irrevocablemente, al fiel cumplimiento de lo aquí estipulado." + "\n"

              + "Para efectos de citación electrónica, telemática o notificación judicial o extrajudicial, autorizo (amos) de manera expresa y acepto (amos) que se realice a mi(s) correo(s) electrónico(s) registrado(s) en conformidad con el artículo 55.1 del Código Orgánico General de Procesos, o mediante cualquier otro medio de notificación que, " +
                "a su discreción, la entidad considere apropiado. Declaro(amos) que el(los) medio(s) elegido(s) por la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + ", serán plenamente válidos y suficientes.\n"

              + "Sin protesto, eximiendo a la Cooperativa acreedora de presentación para el pago y aviso por falta del mismo." + "\n\n"

              + "Para constancia firmamos en la ciudad de " + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() + ", " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + ".\n\n", letravalor1);
            //+ "Para constacia firmamos en la ciudad de " + d1.Tables[0].Rows[0]["CIUDAD"].ToString() + " " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + "\n\n\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 9));
            //System.DateTime.Now.ToString("dd/MM/yyyy")
            iTextSharp.text.Paragraph p1 = new iTextSharp.text.Paragraph();
            p1.Alignment = iTextSharp.text.Element.ALIGN_JUSTIFIED;
            p1.Font.IsBold();
            p1.Add(c1);
            Doc.Add(p);
            Doc.Add(p1);

            string s = "";
            string sSocio = "";
            string sCedSocio = "";
            string nomConyug = "";
            string cedCon = "";
            string nomCodeud = "";
            string cedCodeud = "";

            if (dti.Tables[0].Rows.Count != 0)
            {   
                s = dti.Tables[0].Rows[0]["SING_ESTADO_CIVIL"].ToString().Trim();
            }

            /*if (dti.Tables[0].Rows.Count != 0)
            {
                sSocio = dti.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString().Trim() + " " + 
                         dti.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString().Trim() + " " + 
                         dti.Tables[0].Rows[0]["SING_NOMBRES"].ToString().Trim();//
                sCedSocio = txtNorIdentificacion.Text;
            }*/

            sSocio = sCodigoSocio;
            sCedSocio = "";// txtNorIdentificacion.Text;

            if (dti.Tables[0].Rows.Count != 0)
            {
                nomConyug = dti.Tables[0].Rows[0]["SING_APELLIDO_PATERNO_CONYUGE"].ToString().Trim() + " " +
                            dti.Tables[0].Rows[0]["SING_APELLIDO_MATERNO_CONYUGE"].ToString().Trim() + " " +
                            dti.Tables[0].Rows[0]["SING_NOMBRES_CONYUGE"].ToString().Trim();
                cedCon = dti.Tables[0].Rows[0]["SING_CEDULA_CONYUGE"].ToString().Trim();
            }

            bool tieneConyuge = false;
            bool sFirmaConyuge = false;
            bool tieneCodeudor = false;
            bool sFirmaCodeudor = false;

            if (s.Equals("1") || s.Equals("5"))
                tieneConyuge = true;

            if (dti.Tables[0].Rows.Count != 0)
            {
                if (dti.Tables[0].Rows[0]["FIRMA_CONYUGE_SOCIO"].ToString() == "S")//***VERIFICAMOS SI FIRMA EL CONYUGE DEL SOCIO
                    sFirmaConyuge = true;
            }

            if (dCod.Tables[0].Rows.Count != 0)
            {
                tieneCodeudor = true;
                sFirmaCodeudor = true;
                nomCodeud = dCod.Tables[0].Rows[0]["NOMBRE"].ToString();
                cedCodeud = dCod.Tables[0].Rows[0]["NUMERO_IDENTIFICACION"].ToString();
            }


            if (tieneConyuge && sFirmaConyuge)//****VALIDA SI TIENE Y FIRMA EL CONYUGE
            {

                PdfPCell celd = new PdfPCell(new Phrase("       f.) __________________________________________\n\n"
                + "Socio: " + sSocio + "\n"
                + "CI:      " + sCedSocio, letravalor));
                celd.HorizontalAlignment = Element.ALIGN_LEFT;
                celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tFirmasP.AddCell(celd);

                PdfPCell celd1 = new PdfPCell(new Phrase("            f.) __________________________________________\n\n"
                + "Codeudor: " + nomConyug + "\n"
                + "CI:            " + cedCon, letravalor));
                celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                tFirmasP.AddCell(celd1);


                PdfPCell celd2 = new PdfPCell(new Phrase("\n\nVISTO BUENO   "
                + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() + ", " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + ".\n\n\n", letravalor));
                celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.Colspan = 2;
                tFirmasP.AddCell(celd2);

                tFirmasP.AddCell(celd);
                tFirmasP.AddCell(celd1);
                Doc.Add(tFirmasP);
            }
            else
            {
                if (dtDatos.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString() == "2")
                {

                    PdfPCell celd = new PdfPCell(new Phrase("       f.) __________________________________________\n"
                    + "DEUDOR: " + sSocio + "\n"
                    + "RUC:       " + sCedSocio + "\n"
                    + "COMPARECIENTE : " + dtDatos.Tables[0].Rows[0]["MCLI_NOMBRE_REPRES1"].ToString() + " " + dtDatos.Tables[0].Rows[0]["MCLI_APELLIDO_REPRES1"].ToString() + "\n"
                    + "CI:             " + dtDatos.Tables[0].Rows[0]["REP1CED"].ToString() + "\n", letravalor));
                    celd.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd.Colspan = 2;
                    tFirmasP.AddCell(celd);

                    PdfPCell celd2 = new PdfPCell(new Phrase("\n\nVISTO BUENO  "
                    + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() + ", " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + ".\n\n\n", letravalor));
                    celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2.Colspan = 2;
                    tFirmasP.AddCell(celd2);

                    tFirmasP.AddCell(celd);
                    Doc.Add(tFirmasP);

                }
                else
                {
                    if (dtDatos.Tables[0].Rows[0]["APODERADO"].ToString() == "3")//--Si tiene apoderado
                    {
                        if (tieneCodeudor && sFirmaCodeudor)//--Si tiene codeudor
                        {
                            PdfPCell celd = new PdfPCell(new Phrase("       f.) __________________________________________\n\n"
                            + "Compareciente: " + sSocio + "\n"
                            + "CI:       " + sCedSocio + "\n"
                            + "APODERADO DEL DEUDOR : " + dtDatos.Tables[0].Rows[0]["APONOM"].ToString() + "\n"
                            + "CI:       " + dtDatos.Tables[0].Rows[0]["APONUMID"].ToString(), letravalor));
                            celd.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            tFirmasP.AddCell(celd);
                            //---

                            //---
                            PdfPCell celd1 = new PdfPCell(new Phrase("       f.) __________________________________________\n\n"
                            + "Codeudor: " + nomCodeud + "\n"
                            + "CI:            " + cedCodeud, letravalor));
                            celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            tFirmasP.AddCell(celd1);

                            PdfPCell celd2 = new PdfPCell(new Phrase("\n\nVISTO BUENO  "
                            + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() + ", " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + ".\n\n\n", letravalor));
                            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd2.Colspan = 2;
                            tFirmasP.AddCell(celd2);

                            tFirmasP.AddCell(celd);
                            Doc.Add(tFirmasP);
                        }
                        else
                        {
                            PdfPCell celd = new PdfPCell(new Phrase("       f.) __________________________________________\n\n"
                             + "Compareciente: " + sSocio + "\n"
                             + "CI:       " + sCedSocio + "\n"
                             + "APODERADO DEL DEUDOR : " + dtDatos.Tables[0].Rows[0]["APONOM"].ToString() + "\n"
                             + "CI:       " + dtDatos.Tables[0].Rows[0]["APONUMID"].ToString(), letravalor));
                            celd.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd.Colspan = 2;
                            tFirmasP.AddCell(celd);

                            PdfPCell celd2 = new PdfPCell(new Phrase("\n\nVISTO BUENO  "
                            + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() + ", " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + ".\n\n\n", letravalor));
                            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd2.Colspan = 2;
                            tFirmasP.AddCell(celd2);

                            tFirmasP.AddCell(celd);
                            Doc.Add(tFirmasP);
                        }
                    }
                    else
                    {
                        if (tieneCodeudor && sFirmaCodeudor)
                        {
                            PdfPCell celd = new PdfPCell(new Phrase("       f.) __________________________________________\n\n"
                            + "Socio: " + sSocio + "\n"
                            + "CI:       " + sCedSocio + "\n\n", letravalor));
                            celd.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            tFirmasP.AddCell(celd);
                            //---

                            //---
                            PdfPCell celd1 = new PdfPCell(new Phrase("       f.) __________________________________________\n\n"
                            + "Codeudor: " + nomCodeud + "\n"
                            + "CI:            " + cedCodeud, letravalor));
                            celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            tFirmasP.AddCell(celd1);

                            PdfPCell celd2 = new PdfPCell(new Phrase("\n\nVISTO BUENO  "
                            + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() + ", " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + ".\n\n\n", letravalor));
                            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd2.Colspan = 2;
                            tFirmasP.AddCell(celd2);

                            tFirmasP.AddCell(celd);
                            Doc.Add(tFirmasP);
                        }
                        else
                        {
                            PdfPCell celd = new PdfPCell(new Phrase("       f.) __________________________________________\n\n"
                            + "Socio: " + sSocio + "\n"
                            + "CI:       " + sCedSocio + "\n\n", letravalor));
                            celd.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd.Colspan = 2;
                            tFirmasP.AddCell(celd);

                            PdfPCell celd2 = new PdfPCell(new Phrase("\n\nVISTO BUENO  "
                            + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() + ", " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + ".\n\n\n", letravalor));
                            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd2.Colspan = 2;
                            tFirmasP.AddCell(celd2);

                            tFirmasP.AddCell(celd);
                            Doc.Add(tFirmasP);
                        }
                    }
                }
            }


            // t.SaltoPag("");


            if (tieneConyuge && sFirmaConyuge)//******VALIDA SI TIENE CONYUGE Y SI FIRMA
            {
                Doc.NewPage();

                if (dsGar.Tables[0].Rows.Count > 0)//****VERIFICA SI EXISTEN GARANTES
                {
                    PdfPCell celdaP6 = new PdfPCell(new Phrase("En los mismos términos y condiciones del documento que precede, me (nos) constituyo (imos) aval (es)codeudor (res) solidario(s) de las obligaciones contraídas por "
                + sSocio + " y " + nomConyug + " mediante este pagaré, con la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " Quedando autorizada la acreedora para que "
                + "debite de mí (nuestra) cuenta (s) cualquier valor que tuviera (mos) y aplique al pago total o parcial de esta obligación, sin que para esto tenga (s) que recibir "
                + " aviso alguno ni otorgar nueva autorización. Renunciamos a los beneficios de domicilio, fuero, orden o exclusión (de bienes) y quedamos sometidos al lugar en el que demande el acreedor. Sin Protesto.", letravalor1));
                    celdaP6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdaP6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    celdaP6.Colspan = 3;
                    //tParrafos1.AddCell(celdaP6);

                    iTextSharp.text.Chunk c4 = new iTextSharp.text.Chunk
                        ("En los mismos términos y condiciones del documento que precede, me (nos) constituyo (imos) aval (es)codeudor (res) solidario(s) de las obligaciones contraídas por "
                          + sSocio + " y " + nomConyug + " mediante este pagaré, con la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " Quedando autorizada la acreedora para que"
                          + " debite de mí (nuestra) cuenta (s) cualquier valor que tuviera (mos) y aplique al pago total o parcial de esta obligación, sin que para esto tenga (s) que recibir"
                          + " aviso alguno ni otorgar nueva autorización. Renunciamos a los beneficios de domicilio, fuero, orden o exclusión (de bienes) y quedamos sometidos al lugar en el "
                          + "que demande el acreedor." + "\n\n"

                          + "Para efectos de citación electrónica, telemática o notificación judicial o extrajudicial, autorizo (amos) de manera expresa " +
                            "y acepto (amos) que se realice a mi(s) correo(s) electrónico(s) registrado(s) en conformidad con el artículo 55.1 del Código " +
                            "Orgánico General de Procesos, o mediante cualquier otro medio de notificación que, a su discreción, la entidad considere " +
                            "apropiado. Declaro(amos) que el(los) medio(s) elegido(s) por la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + ", serán plenamente " +
                            "válidos y suficientes.", letravalor1);

                    iTextSharp.text.Paragraph p4 = new iTextSharp.text.Paragraph();
                    p4.Alignment = iTextSharp.text.Element.ALIGN_JUSTIFIED;

                    p4.Add(c4);
                    Doc.Add(p4);
                }

            }
            else
            {
                Doc.NewPage();

                if (dsGar.Tables[0].Rows.Count > 0)//****VERIFICA SI EXISTEN GARANTES
                {
                    PdfPCell celdaP6 = new PdfPCell(new Phrase("En los mismos términos y condiciones del documento que precede, me (nos) constituyo (imos) aval (es)codeudor (res) solidario(s) de las obligaciones contraídas por "
                + sSocio + " mediante este pagaré, con la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " Quedando autorizada la acreedora para que "
                + "debite de mí (nuestra) cuenta (s) cualquier valor que tuviera (mos) y aplique al pago total o parcial de esta obligación, sin que para esto tenga (s) que recibir "
                + "aviso alguno ni otorgar nueva autorización. Renunciamos a los beneficios de domicilio, fuero, orden o exclusión (de bienes). Sin Protesto.\n\n", letravalor1));
                    celdaP6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdaP6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    celdaP6.Colspan = 3;
                    //tParrafos1.AddCell(celdaP6);

                    iTextSharp.text.Chunk c5 = new iTextSharp.text.Chunk
                       ("En los mismos términos y condiciones del documento que precede, me (nos) constituyo (imos) aval (es)codeudor (res) solidario(s) de las obligaciones contraídas por "
                         + sSocio + " mediante este pagaré, con la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " Quedando autorizada la acreedora para que"
                         + " debite de mí (nuestra) cuenta (s) cualquier valor que tuviera (mos) y aplique al pago total o parcial de esta obligación, sin que para esto tenga (s) que recibir"
                         + " aviso alguno ni otorgar nueva autorización. Renunciamos a los beneficios de domicilio, fuero, orden o exclusión (de bienes) y quedamos sometidos al "
                         + "lugar en el que demande el acreedor." + "\n\n"

                         + "Para efectos de citación electrónica, telemática o notificación judicial o extrajudicial, autorizo (amos) de manera expresa y " +
                         "acepto (amos) que se realice a mi(s) correo(s) electrónico(s) registrado(s) en conformidad con el artículo 55.1 del Código Orgánico " +
                         "General de Procesos, o mediante cualquier otro medio de notificación que, a su discreción, la entidad considere apropiado. " +
                         "Declaro(amos) que el(los) medio(s) elegido(s) por la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + ", serán plenamente válidos y suficientes.", letravalor1);

                    iTextSharp.text.Paragraph p5 = new iTextSharp.text.Paragraph();
                    p5.Alignment = iTextSharp.text.Element.ALIGN_JUSTIFIED;

                    p5.Add(c5);
                    Doc.Add(p5);
                }

            }

            if (dsGar.Tables[0].Rows.Count > 0)//****VERIFICA SI EXISTEN GARANTES
            {
                PdfPCell celdaP7 = new PdfPCell(new Phrase("Exímase de presentación para el pago, así como de avisos por falta del mismo.\n\n"
            + "En Cuenca, " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + "\n", letravalor1));
                celdaP7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaP7.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdaP7.Colspan = 3;
                //tParrafos1.AddCell(celdaP7);

                iTextSharp.text.Chunk c22 = new iTextSharp.text.Chunk
               ("Sin Protesto. Exímase de presentación para el pago así como de avisos por falta del mismo." + "\n\n"
                + "En " + dtSuc.Tables[0].Rows[0]["Ciudad"].ToString() + ", " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " de " + System.DateTime.Now.Year + "\n", letravalor1);

                iTextSharp.text.Paragraph p22 = new iTextSharp.text.Paragraph();
                p22.Add(c22);
                Doc.Add(p22);
            }


            Doc.Add(tParrafos1);


            //****************FIRMAS GARANTES****************

            if (dsGar.Tables[0].Rows.Count > 0)//****VERIFICA SI EXISTEN GARANTES
            {
                for (int i = 0; i < dsGar.Tables[0].Rows.Count; i++)
                {
                    //*****CUANDO EL ESTADO CIVIL DEL GARANTE ES CASADO O UNION LIBRE
                    if (dsGar.Tables[0].Rows[i]["CODIGO_ESTADO_CIVIL"].ToString().Trim().Equals("1") || dsGar.Tables[0].Rows[i]["CODIGO_ESTADO_CIVIL"].ToString().Trim().Equals("5"))
                    {
                        if (dsGar.Tables[0].Rows[i]["FIRMA_CONY_GARANTE"].ToString() == "S")//****VALIDA SI FIRMA EL COYUGE DEL GARANTE
                        {

                            PdfPCell celdG = new PdfPCell(new Phrase("\n\n\n       f.) __________________________________________\n\n"
                            + "Garante: " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n"
                            + "CI:      " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim(), letravalor));
                            celdG.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdG.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            tFirmasG.AddCell(celdG);

                            PdfPCell celdG1 = new PdfPCell(new Phrase("\n\n\n            f.) __________________________________________\n\n"
                            + "Cónyuge: " + dsGar.Tables[0].Rows[i]["NOMBRES_APELLIDOS_CONY"].ToString().Trim() + "\n"
                            + "CI:            " + dsGar.Tables[0].Rows[i]["CEDULA_GARANTE_CONY"].ToString().Trim(), letravalor));
                            celdG1.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdG1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            tFirmasG.AddCell(celdG1);

                        }
                        else
                        {
                            if (dsGar.Tables[0].Rows[i]["APODERADO_GAR"].ToString().Trim() == "3")
                            {
                                PdfPCell celdG3 = new PdfPCell(new Phrase("\n\n\n       f.) __________________________________________\n\n"
                                + "Compareciente: " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n"
                                + "CI:      " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim() + "\n"
                                + "APODERADO DEL GARANTE: " + dsGar.Tables[0].Rows[i]["APONOM_GAR"].ToString().Trim() + "\n"
                                + "CI:      " + dsGar.Tables[0].Rows[i]["APONUMID_GAR"].ToString().Trim(), letravalor));
                                celdG3.HorizontalAlignment = Element.ALIGN_LEFT;
                                celdG3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdG3.Colspan = 2;
                                tFirmasG.AddCell(celdG3);
                            }
                            else
                            {
                                PdfPCell celdG3 = new PdfPCell(new Phrase("\n\n\n       f.) __________________________________________\n\n"
                               + "Garante: " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n"
                               + "CI:      " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim(), letravalor));
                                celdG3.HorizontalAlignment = Element.ALIGN_LEFT;
                                celdG3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celdG3.Colspan = 2;
                                tFirmasG.AddCell(celdG3);
                            }
                        }
                    }
                    else
                    {
                        if (dsGar.Tables[0].Rows[i]["APODERADO_GAR"].ToString().Trim() == "3")
                        {
                            PdfPCell celdG5 = new PdfPCell(new Phrase("\n\n\n       f.) __________________________________________\n\n"
                            + "Compareciente: " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n"
                            + "CI:      " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim() + "\n"
                            + "APODERADO DEL GARANTE: " + dsGar.Tables[0].Rows[i]["APONOM_GAR"].ToString().Trim() + "\n"
                            + "CI:      " + dsGar.Tables[0].Rows[i]["APONUMID_GAR"].ToString().Trim(), letravalor));
                            celdG5.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdG5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdG5.Colspan = 2;
                            tFirmasG.AddCell(celdG5);
                        }
                        else
                        {
                            PdfPCell celdG5 = new PdfPCell(new Phrase("\n\n\n       f.) __________________________________________\n\n"
                            + "Garante: " + dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim() + "\n"
                            + "CI:      " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim(), letravalor));
                            celdG5.HorizontalAlignment = Element.ALIGN_LEFT;
                            celdG5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celdG5.Colspan = 2;
                            tFirmasG.AddCell(celdG5);
                        }

                        t.salto();
                    }

                }

                Doc.Add(tFirmasG);
            }
            else
            {
                /*PdfPCell celdG7 = new PdfPCell(new Phrase("\n\n\n       f.) __________________________________________\n\n"
                + "Garante: " + "\n"
                + "CI:      " + "\n", letravalor));
                celdG7.HorizontalAlignment = Element.ALIGN_LEFT;
                celdG7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdG7.Colspan = 2;
                tFirmasG.AddCell(celdG7);

                Doc.Add(tFirmasG);*/
            }
            //********************FIN FIRMAS GARANTES****************************


            //---NUEVA PAGINA


            //Doc.NewPage();
            //-------------
            iTextSharp.text.Chunk c28 = new iTextSharp.text.Chunk
             ("AUTORIZACION Y SOLICITUD", iTextSharp.text.FontFactory.GetFont("Tahoma", 14, iTextSharp.text.Font.BOLD));

            iTextSharp.text.Paragraph p28 = new iTextSharp.text.Paragraph();
            p28.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
            p28.Add(c28);
            //Doc.Add(p28);


            iTextSharp.text.Chunk c29 = new iTextSharp.text.Chunk
            ("Declaro (amos) que la información que he suministrado es verídica y doy (damos) mi (nuestros) consentimiento(s) expreso(s) e irrevocable(s)"
            + " a la vez que solicito a la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " O a quien sea en el futuro el acreedor del crédito solicitado para:" + "\n"


            + "          a) Consultar en cualquier tiempo, en los buros de crédito autorizado por la SEPS, toda la información relevante para conocer mi desempeño como deudor"
            + ", mi capacidad de pago o para valorar el riesgo futuro de concederme un crédito." + "\n"


            + "          b) Reportar a los buros de créditos autorizado por, la SEPS, La información crediticia, tanto sobre el cumplimiento oportuno como sobre el incumplimiento"
            + " si lo hubiere, de mis obligaciones crediticias, de tal forma que estas presenten una información veraz, pertinente, completa, actualizada y exacta "
            + "de mi desempeño como deudor después de haber cruzado y procesado diversos datos útiles para obtener una información significativa." + "\n"

            + "          c) Conservar, tanto por la COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + " Como por los Buros de Créditos Autorizados por las SIBS la información crediticia, "
            + "con las debidas actualizaciones y durante el periodo necesario señalado en sus reglamentos a la información indicada en los literales b) y d) de esta autorización y solicitud." + "\n"


            + "          d) Suministrar a los Buros de Créditos Autorizado por la SIBS datos relativos a mis solicitudes de crédito, así como otros atinentes a mis relaciones comerciales, financieras y en general "
            + "socioeconómicas que yo haya entregado o que consten en registros públicos, bases de datos públicas o documentos públicos." + "\n"


            + "La presente autorización y solicitud no me (nos) impedirá ejercer mí (nuestros) derecho(s) a corroborar en cualquier tiempo que la información suministrada es veraz, completa, exacta"
            + " y actualizada, y en caso de que no lo sea, a que se informe sobre las correcciones efectuadas." + "\n"

            + "Declaro (amos) haber leído cuidadosamente el contenido de , la presente autorización y solicitud, además haber comprendido a cabalidad, razón por la cual entiendo (demos) sus alcances y sus implicación. \n\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 10));

            iTextSharp.text.Paragraph p29 = new iTextSharp.text.Paragraph();
            p29.Alignment = iTextSharp.text.Element.ALIGN_JUSTIFIED;
            p29.Add(c29);
            //Doc.Add(c29);


            if (tieneConyuge && sFirmaConyuge)//***VALIDA SI TIENE CONYUGE Y SI FIRMA
            {

                iTextSharp.text.Chunk c30 = new iTextSharp.text.Chunk
                ("       f.) ___________________________                     f.) ___________________________" + "\n");

                iTextSharp.text.Chunk c31 = new iTextSharp.text.Chunk
                ("Socio: ", iTextSharp.text.FontFactory.GetFont("Tahoma", 8, iTextSharp.text.Font.BOLD));

                iTextSharp.text.Chunk c32 = new iTextSharp.text.Chunk
                (t.igualaDer(sSocio.Trim(), 53), iTextSharp.text.FontFactory.GetFont("Tahoma", 8));

                iTextSharp.text.Chunk c33 = new iTextSharp.text.Chunk
                ("Codeudor: ", iTextSharp.text.FontFactory.GetFont("Tahoma", 8, iTextSharp.text.Font.BOLD));

                iTextSharp.text.Chunk c34 = new iTextSharp.text.Chunk
                (t.igualaDer(nomConyug.Trim(), 53) + "\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 8));

                iTextSharp.text.Chunk c35 = new iTextSharp.text.Chunk
                ("CI:       ", iTextSharp.text.FontFactory.GetFont("Tahoma", 8, iTextSharp.text.Font.BOLD));

                iTextSharp.text.Chunk c36 = new iTextSharp.text.Chunk
                (t.igualaDer(sCedSocio.Trim(), 70), iTextSharp.text.FontFactory.GetFont("Tahoma", 8));

                iTextSharp.text.Chunk c37 = new iTextSharp.text.Chunk
                ("CI:            ", iTextSharp.text.FontFactory.GetFont("Tahoma", 8, iTextSharp.text.Font.BOLD));

                iTextSharp.text.Chunk c38 = new iTextSharp.text.Chunk
                (t.igualaDer(cedCon.Trim(), 20) + "\n\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 8));


                iTextSharp.text.Paragraph p30 = new iTextSharp.text.Paragraph();
                p30.Alignment = iTextSharp.text.Element.ALIGN_LEFT;

                //p30.Add(c30); p30.Add(c31); p30.Add(c32); p30.Add(c33); p30.Add(c34); p30.Add(c35); p30.Add(c36); p30.Add(c37); p30.Add(c38);

                //Doc.Add(p30);
            }
            else
            {

                iTextSharp.text.Chunk c39 = new iTextSharp.text.Chunk
                ("\n\n" + "   f.)___________________________" + "\n");

                iTextSharp.text.Chunk c40 = new iTextSharp.text.Chunk
                ("Socio: ", iTextSharp.text.FontFactory.GetFont("Tahoma", 8, iTextSharp.text.Font.BOLD));

                iTextSharp.text.Chunk c41 = new iTextSharp.text.Chunk
                (t.igualaDer(sSocio.Trim(), 63) + "\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 8));

                iTextSharp.text.Chunk c42 = new iTextSharp.text.Chunk
                ("CI:       ", iTextSharp.text.FontFactory.GetFont("Tahoma", 8, iTextSharp.text.Font.BOLD));

                iTextSharp.text.Chunk c42_1 = new iTextSharp.text.Chunk
                (t.igualaDer(sCedSocio.Trim(), 20) + "\n\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 8));

                iTextSharp.text.Paragraph p39 = new iTextSharp.text.Paragraph();
                p39.Alignment = iTextSharp.text.Element.ALIGN_LEFT;

                //p39.Add(c39); p39.Add(c40); p39.Add(c41); p39.Add(c42); p39.Add(c42_1);

                //Doc.Add(p39);

            }


            //******************FIRMAS GARANTES******************
            if (dsGar.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < dsGar.Tables[0].Rows.Count; i++)
                {
                    if (dsGar.Tables[0].Rows[i]["CODIGO_ESTADO_CIVIL"].ToString().Trim().Equals("1") || dsGar.Tables[0].Rows[i]["CODIGO_ESTADO_CIVIL"].ToString().Trim().Equals("5"))
                    {
                        if (dsGar.Tables[0].Rows[i]["FIRMA_CONY_GARANTE"].ToString() == "S")//****VALIDA SI FIRMA EL CONYUGE DEL GARANTE
                        {
                            iTextSharp.text.Chunk c43 = new iTextSharp.text.Chunk
                            ("\n\n" + "         f.) ___________________________                                        f.) ___________________________ \n" +
                             "Garante: " + t.igualaDer(dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim(), 67) + "Cónyuge: " + dsGar.Tables[0].Rows[i]["NOMBRES_APELLIDOS_CONY"].ToString().Trim() + "\n", iTextSharp.text.FontFactory.GetFont("Tahoma", 8));

                            iTextSharp.text.Chunk cc44 = new iTextSharp.text.Chunk
                            (t.igualaDer("CI:          " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim(), 84) + "CI:           " + dsGar.Tables[0].Rows[0]["CEDULA_GARANTE_CONY"].ToString().Trim() + "\n\n\n\nFECHA :" + System.DateTime.Now.ToString("dd/MM/yyyy"), iTextSharp.text.FontFactory.GetFont("Tahoma", 8));//Convert.ToDateTime(fecha_credito).ToString("dd/MM/yyyy")

                            iTextSharp.text.Paragraph p40 = new iTextSharp.text.Paragraph(); p40.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                            p40.Add(c43);
                            //Doc.Add(p40);

                            iTextSharp.text.Paragraph pCI = new iTextSharp.text.Paragraph();
                            pCI.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                            pCI.Add(cc44);
                            //Doc.Add(pCI);
                        }
                        else
                        {
                            iTextSharp.text.Chunk c45 = new iTextSharp.text.Chunk
                            ("\n" + "         f.) ___________________________          \n"
                            + "Garante: " + t.igualaDer(dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim(), 50) + "\n" +
                            "CI:          " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim() + "\n\n\n\nFECHA :" + System.DateTime.Now.ToString("dd/MM/yyyy"), iTextSharp.text.FontFactory.GetFont("Tahoma", 8));//Convert.ToDateTime(fecha_credito).ToString("dd/MM/yyyy")

                            iTextSharp.text.Paragraph p45 = new iTextSharp.text.Paragraph();
                            p45.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                            p45.Add(c45);
                            //Doc.Add(p45);
                        }
                    }
                    else
                    {

                        iTextSharp.text.Chunk c45 = new iTextSharp.text.Chunk
                        ("\n" + "         f.) ___________________________          \n"
                        + "Garante: " + t.igualaDer(dsGar.Tables[0].Rows[i]["APELLIDO_NOMBRE_GARANTE"].ToString().Trim(), 50) + "\n" +
                        "CI:          " + dsGar.Tables[0].Rows[i]["CODIGO_NUMERO_ID"].ToString().Trim() + "\n\n\n\nFECHA :" + System.DateTime.Now.ToString("dd/MM/yyyy"), iTextSharp.text.FontFactory.GetFont("Tahoma", 8));//Convert.ToDateTime(fecha_credito).ToString("dd/MM/yyyy")

                        iTextSharp.text.Paragraph p45 = new iTextSharp.text.Paragraph();
                        p45.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                        p45.Add(c45);
                        //Doc.Add(p45);
                    }
                }
            }

            else
            {
                iTextSharp.text.Chunk c46 = new iTextSharp.text.Chunk
                ("\n" + "  ___________________________" + "\n"
                            + "             GARANTE" + "\n\n\n\nFECHA :" + System.DateTime.Now.ToString("dd/MM/yyyy"), iTextSharp.text.FontFactory.GetFont("Tahoma", 8));//Convert.ToDateTime(fecha_credito).ToString("dd/MM/yyyy")

                iTextSharp.text.Paragraph p46 = new iTextSharp.text.Paragraph();
                p46.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                p46.Add(c46);
                //Doc.Add(p46);
            }

            //****Guardar datos Pagare
            try
            {
                if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).GuardarAudiImpresionPagare(((objUsario)Session["usuarios"]).SCodigoEmp, sNumeroCredito, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina, out sPV_Error, out sError))
                {
                    if (sPV_Error.Length != 0)
                    {
                        
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DATOS PAGARÉ", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR DATOS PAGARÉ");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR DATOS PAGARÉ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR DATOS PAGARÉ");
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR DATOS PAGARÉ", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR DATOS PAGARÉ");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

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
        catch (Exception ex)
        {
            //OKMessageBox1.ShowMessage("No se puede ejecutar la impresión de este crédito, revise los datos ingresados. " + ex, "Exception : IMPRIMIR PAGARE");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR PAGARE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR PAGARE");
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