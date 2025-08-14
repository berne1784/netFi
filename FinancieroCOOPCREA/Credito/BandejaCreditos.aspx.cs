using CapaDatosObjetos;
using CapaDeDatosCompras;
using CapaDeDatosCredito;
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

public partial class Credito_BandejaCreditos : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "BANDEJA_CREDITOS";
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
            if (sMensajeError.Length == 0)
            {
                grdDatos.DataSource = ds.Tables[0];
                grdDatos.DataBind();

                grdCreditoTecnicoAprob.DataSource = ds.Tables[1];
                grdCreditoTecnicoAprob.DataBind();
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

            TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            txtFechaIniLiq.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinalLiq.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            txtfechaIniCancelacion.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtfechaFinCancelacion.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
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
                sEtiqueta = "VALIDA FECHAS";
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

    public void ListaCreditosPendientes(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        try
        {
            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).ListaCreditosPendientes(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, out sError);
            if (sError.Length == 0)
            {
                grdCreditosPendientes.DataSource = dt.Tables[0];
                grdCreditosPendientes.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CREDITOS PENDIENTES";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTA CREDITOS PENDIENTES";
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VALIDAR OBS. SELECCIONADA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VALIDAR OBS. SELECCIONADA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void GenerarExcel(string sFechaIncial, string sFechaFinal,string sTitulo, string sNombreHoja, string sNombreArchivoExcel, DataTable dt, out string sMensajeErrorExcel, out string sEtiqueta)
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

        try
        {
            dt.Columns.Add("Pn_numero_credito");
            dt.Columns.Add("Pn_estado_cred");

            DataTable dtActCred = new DataTable("ActCred");

            dtActCred.Columns.Add("Pn_Numero_credito");
            dtActCred.Columns.Add("Pv_estado_cred");
            dtActCred.Columns.Add("Pv_observaciones");
            dtActCred.Columns.Add("Pv_estado_nuevo");
            dtActCred.Columns.Add("pd_fecha_tent_liquidacion");

            for (int i = 0; i < grdDatos.Rows.Count; i++)
            {
                #region VINCULADOS RIESGOS
                string sEstado = ((DropDownList)grdDatos.Rows[i].Cells[9].FindControl("cmbEstado")).SelectedValue.ToString();
                if (sEstado == "V" && ((Label)grdDatos.Rows[i].Cells[7].FindControl("lblCodigoVinculadoGRD")).Text == "NV")
                {
                    ((DropDownList)grdDatos.Rows[i].Cells[9].FindControl("cmbEstado")).SelectedValue = "R";
                    OKMessageBox1.ShowMessage("Ud no puede VINCULAR un crédito normal.");
                    return;
                }
                #endregion

                DataRow dw = dt.NewRow();
                dw["Pn_numero_credito"] = ((LinkButton)grdDatos.Rows[i].FindControl("lnkNumCreditoGRDDAT")).Text;
                dw["Pn_estado_cred"] = ((DropDownList)grdDatos.Rows[i].FindControl("cmbEstado")).SelectedValue.ToString();

                dt.Rows.Add(dw);

                if (((DropDownList)grdDatos.Rows[i].FindControl("cmbEstado")).SelectedValue != "R")
                {
                    if (String.IsNullOrEmpty(((TextBox)grdDatos.Rows[i].FindControl("txtObservacionesGRDDAT")).Text))
                    {
                        OKMessageBox1.ShowMessage("Es obligatorio ingresar Observaciones para el crédito "+ ((LinkButton)grdDatos.Rows[i].FindControl("lnkNumCreditoGRDDAT")).Text , "Información");
                        return;
                    }

                    DataRow drAC = dtActCred.NewRow();
                    drAC["Pn_Numero_credito"] = ((LinkButton)grdDatos.Rows[i].FindControl("lnkNumCreditoGRDDAT")).Text;
                    drAC["Pv_estado_cred"] = "R";
                    drAC["Pv_observaciones"] = ((TextBox)grdDatos.Rows[i].FindControl("txtObservacionesGRDDAT")).Text;
                    drAC["Pv_estado_nuevo"] = ((DropDownList)grdDatos.Rows[i].FindControl("cmbEstado")).SelectedValue.ToString();
                    drAC["pd_fecha_tent_liquidacion"] = ((TextBox)grdDatos.Rows[i].FindControl("txtFechaTentativaLiquidacionGRDDAT")).Text.Length == 0 ? "01/01/1900" : ((TextBox)grdDatos.Rows[i].FindControl("txtFechaTentativaLiquidacionGRDDAT")).Text;

                    dtActCred.Rows.Add(drAC);
                }
            }

            if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).GrabarP_ACTUALIZA_APROBCRED(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                ((objUsario)Session["usuarios"]).SNombreMaquina, dt, dtActCred, "GRABAR", "BA", ((objUsario)Session["usuarios"]).SCodAge,
                                                out sPv_Error, out sError))
            {
                if (sPv_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Se Grabo Correctamente");
                    DataSet dt1 = (new clsSolicitudCredito((objGeneral)Session["servidor"])).ListaBandejasCredito(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, "T", "01/01/900", "01/01/900", out sError);
                    if (sError.Length == 0)
                    {
                        grdDatos.DataSource = dt1.Tables[0];
                        grdDatos.DataBind();
                    }
                    else
                    {

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA BANDEJA CREDITOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA BANDEJA CREDITOS");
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

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR BANDEJA", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR BANDEJA");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR BANDEJA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR BANDEJA");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR BANDEJA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR BANDEJA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void cmbEstado_SelectedIndexChanged(object sdocandoender, EventArgs e)
    {
        txtNumCredAprobados.Text = "0";
        txtTotalCredAprobados.Text = "0";

        for (int i = 0; i < grdDatos.Rows.Count; i++)
        {
            string sEstado = ((DropDownList)grdDatos.Rows[i].FindControl("cmbEstado")).SelectedValue.ToString();
            string sValor = ((LinkButton)grdDatos.Rows[i].FindControl("lnkValorGRDDAT")).Text;
            if (sEstado.Equals("A"))
            {
                grdDatos.Rows[i].BackColor = System.Drawing.Color.LightGreen;

                txtTotalCredAprobados.Text = (Convert.ToDecimal(txtTotalCredAprobados.Text) + Convert.ToDecimal(sValor)).ToString();
                txtNumCredAprobados.Text = (Convert.ToDecimal(txtNumCredAprobados.Text) + 1).ToString();
            }

            if (sEstado.Equals("N"))
            {
                grdDatos.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#FA5858");
            }

            if (sEstado == "P" || sEstado == "T")
            {
                grdDatos.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#F4FA58");
            }
        }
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
                string sCodSocio = ((Label)row.FindControl("lnkCodigoSocioGRDDATOS")).Text;

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "CREDITO", "NuevaPestanaCredito('" + id + "','" + sCodProducto + "','" + sCodSocio + "');", true);
            }
            catch (Exception ex)
            {
                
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

        if (e.CommandName == "ListaExcepciones")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDDAT")).Text;
                string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDDAT")).Text;

                IframeEx.Attributes["src"] = "PopupListaExcepcionesCreditos.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
                ModalPopupExtenderEx.Show();
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR EXCEPCIONES CRÉDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR EXCEPCIONES CRÉDITO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }


        if (e.CommandName == "valor_cred")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDDAT")).Text;
                string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDDAT")).Text;

                IframeEx.Attributes["src"] = "PopupEstadosCredito.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
                ModalPopupExtenderEx.Show();
            }
            catch (Exception ex)
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR VALOR CRÉDITO REVISIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR VALOR CRÉDITO REVISIÓN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "ObsCreditoREV")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDDAT")).Text;
                string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDDAT")).Text;

                IframeOBS.Attributes["src"] = "PopupObservacionesCreditosBandeja.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
                ModalPopupExtenderOBS.Show();
            }
            catch (Exception ex)
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR OBSERVACIONES CRÉDITO REVISIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR OBSERVACIONES CRÉDITO REVISIÓN");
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

    protected void grdCreditoTecnicoAprob_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "NumCredito")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string id = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDTECAPRO")).Text;
                string sCodProducto = ((Label)row.FindControl("lblCodigoProductoGRDCREDTECAPRO")).Text;
                //string sCodSocio = ((LinkButton)row.FindControl("lnkCodigoSocioGRDCREDTECAPRO")).Text;
                string sCodSocio = ((Label)row.FindControl("lnkCodigoSocioGRDCREDTECAPRO")).Text;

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

        if (e.CommandName == "valor_credito")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDTECAPRO")).Text;
                string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDCREDPEN")).Text;

                IframeEx.Attributes["src"] = "PopupEstadosCredito.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
                ModalPopupExtenderEx.Show();
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR VALOR CRÉDITO REVISIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR VALOR CRÉDITO REVISIÓN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "ObsCreditoTEC")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDTECAPRO")).Text;
                string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDCREDPEN")).Text;

                IframeOBS.Attributes["src"] = "PopupObservacionesCreditosBandeja.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
                ModalPopupExtenderOBS.Show();
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR OBSERVACIONES CRÉDITO REVISIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR OBSERVACIONES CRÉDITO REVISIÓN");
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

    protected void grdCreditosPendientes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "NumCredito")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string id = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDPEN")).Text;
                string sCodProducto = ((Label)row.FindControl("lblCodigoProductoGRDCREDPEN")).Text;
                //string sCodSocio = ((LinkButton)row.FindControl("lnkCodigoSocioGRDCREDPEN")).Text;
                string sCodSocio = ((Label)row.FindControl("lnkCodigoSocioGRDCREDPEN")).Text;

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

        if (e.CommandName == "valor_credito_pend")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDPEN")).Text;
                string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDCREDPEN")).Text;

                IframeEx.Attributes["src"] = "PopupEstadosCredito.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
                ModalPopupExtenderEx.Show();
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR VALOR CRÉDITO PENDIENTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR VALOR CRÉDITO PENDIENTES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "ObsCreditoPEN")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDPEN")).Text;
                string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDCREDPEN")).Text;

                IframeOBS.Attributes["src"] = "PopupObservacionesCreditosBandeja.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
                ModalPopupExtenderOBS.Show();
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR VALOR CRÉDITO PENDIENTES", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR VALOR CRÉDITO PENDIENTES");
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

    protected void btnGuardarTecAprob_Click(object sender, EventArgs e)
    {
        string sVal, sErrorVal, sPv_Error;
        try
        {
            ValidaObsSeleccionado(grdCreditoTecnicoAprob, "cmbEstadoGRDCREDTECAPRO", "V", "txtObservacionesGRDCREDTECAPRO", out sVal, out sErrorVal);
            if (sErrorVal.Length == 0)
            {
                if (sVal != "0")
                {
                    for (int i = 0; i < grdCreditoTecnicoAprob.Rows.Count; i++)
                    {
                        if (((DropDownList)grdCreditoTecnicoAprob.Rows[i].FindControl("cmbEstadoGRDCREDTECAPRO")).SelectedValue == "V") 
                        {
                            if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).GuardarCedTecnicoApro(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                                 ((LinkButton)grdCreditoTecnicoAprob.Rows[i].FindControl("lnkNumCreditoGRDCREDTECAPRO")).Text,
                                                                                                                 ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                                                 "T", ((DropDownList)grdCreditoTecnicoAprob.Rows[i].FindControl("cmbEstadoGRDCREDTECAPRO")).SelectedValue,
                                                                                                                 ((TextBox)grdCreditoTecnicoAprob.Rows[i].FindControl("txtObservacionesGRDCREDTECAPRO")).Text,
                                                                                                                  ((objUsario)Session["usuarios"]).SNombreMaquina, out sPv_Error, out sError))
                            {
                                if (sPv_Error.Length != 0)
                                {
                                    lblMensajeTecAprob.Text = lblMensajeTecAprob.Text + "MENSAJE_BD : GUARDAR CREDITOS <br>" + "Num. Credito: " + ((LinkButton)grdCreditoTecnicoAprob.Rows[i].FindControl("lnkNumCreditoGRDCREDTECAPRO")).Text + "<br>" + sPv_Error + "<br>";
                                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR CREDITOS", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                    if (sMensajeErrorAUDI.Length == 0)
                                    {
                                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR CREDITOS");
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
                                lblMensajeTecAprob.Text = lblMensajeTecAprob.Text + "ERROR : GUARDAR CREDITOS <br>" + "Num. Credito: " + ((LinkButton)grdCreditoTecnicoAprob.Rows[i].FindControl("lnkNumCreditoGRDCREDTECAPRO")).Text + "<br>" + sError + "<br>";
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR CREDITOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR CREDITOS");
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
                {
                    OKMessageBox1.ShowMessage("Tiene que Ingresar las Observaciones...", "CREDITOS TECNOCO APROBADO");
                }
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA OBSERVACIONES", sErrorVal, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA OBSERVACIONES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            string sMensajeError, sEtiqueta;
            DataSet ds = null;
            ListaCreditos("T", "01/01/1900", "01/01/1900", out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                grdDatos.DataSource = ds.Tables[0];
                grdDatos.DataBind();

                grdCreditoTecnicoAprob.DataSource = ds.Tables[1];
                grdCreditoTecnicoAprob.DataBind();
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


            if (lblMensajeTecAprob.Text.Length != 0)
            {
                OKMessageBox1.ShowMessage(lblMensajeTecAprob.Text);
            }
            else
            {
                OKMessageBox1.ShowMessage("Los Creditos se Actualizaron Exitosamente...", "CREDITOS TECNICO APROBADO");
            }
        }
        catch (Exception ex)
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR CREDITOS TECNICO APROBADO", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR CREDITOS TECNICO APROBADO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void cmbEstadoGRDCREDTECAPRO_SelectedIndexChanged(object sdocandoender, EventArgs e)
    {
        for (int i = 0; i < grdCreditoTecnicoAprob.Rows.Count; i++)
        {
            if (((DropDownList)grdCreditoTecnicoAprob.Rows[i].FindControl("cmbEstadoGRDCREDTECAPRO")).SelectedValue == "V")
            {
                grdCreditoTecnicoAprob.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#F4FA58");
            }
            else
            {
                grdCreditoTecnicoAprob.Rows[i].BackColor = System.Drawing.Color.White;
            }
        }
    }

    protected void btnGuardarCredPendientes_Click(object sender, EventArgs e)
    {
        string sVal, sErrorVal, sPv_Error;
        try
        {
            ValidaObsSeleccionado(grdCreditosPendientes, "cmbEstadoGRDCREDPEN", "V", "txtObservacionesGRDCREDPEN", out sVal, out sErrorVal);
            if (sErrorVal.Length == 0)
            {
                if (sVal != "0")
                {
                    for (int i = 0; i < grdCreditosPendientes.Rows.Count; i++)
                    {
                        if (((DropDownList)grdCreditosPendientes.Rows[i].FindControl("cmbEstadoGRDCREDPEN")).SelectedValue == "V")//
                        {
                            if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).GuardarCedTecnicoApro(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                                 ((LinkButton)grdCreditosPendientes.Rows[i].FindControl("lnkNumCreditoGRDCREDPEN")).Text,
                                                                                                                 ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                                                 "P", ((DropDownList)grdCreditosPendientes.Rows[i].FindControl("cmbEstadoGRDCREDPEN")).SelectedValue,
                                                                                                                 ((TextBox)grdCreditosPendientes.Rows[i].FindControl("txtObservacionesGRDCREDPEN")).Text,
                                                                                                                  ((objUsario)Session["usuarios"]).SNombreMaquina, out sPv_Error, out sError))
                            {
                                if (sPv_Error.Length != 0)
                                {
                                    lblMensajeCredPendientes.Text = lblMensajeCredPendientes.Text + "MESNAJE_BD : GUARDAR CREDITOS <br>" + "Num. Credito: " + ((LinkButton)grdCreditosPendientes.Rows[i].FindControl("lnkNumCreditoGRDCREDPEN")).Text + "<br>" + sPv_Error + "<br>";
                                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR CREDITOS", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                    if (sMensajeErrorAUDI.Length == 0)
                                    {
                                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR CREDITOS");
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
                                lblMensajeCredPendientes.Text = lblMensajeCredPendientes.Text + "ERROR : GUARDAR CREDITOS <br>" + "Num. Credito: " + ((LinkButton)grdCreditosPendientes.Rows[i].FindControl("lnkNumCreditoGRDCREDPEN")).Text + "<br>" + sError + "<br>";
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR CREDITOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR CREDITOS");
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
                {
                    OKMessageBox1.ShowMessage("Tiene que Ingresar las Observaciones...", "CREDITOS PENDIENTES");
                }
            }
            else
            {
               // OKMessageBox1.ShowMessage(sErrorVal, "VALIDA OBSERVACIONES");
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA OBSERVACIONES", sErrorVal, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA OBSERVACIONES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            string sMensajeError, sEtiqueta;

            ListaCreditosPendientes(out sMensajeError, out sEtiqueta);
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


            if (lblMensajeCredPendientes.Text.Length != 0)
            {
                OKMessageBox1.ShowMessage(lblMensajeCredPendientes.Text);
            }
            else
            {
                OKMessageBox1.ShowMessage("Los Creditos se Actualizaron Exitosamente...", "CREDITOS PENDIENTES");
            }
        }
        catch (Exception ex)
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR CREDITO PENDIENTES", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR CREDITO PENDIENTES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void cmbEstadoGRDCREDPEN_SelectedIndexChanged(object sdocandoender, EventArgs e)
    {
        for (int i = 0; i < grdCreditosPendientes.Rows.Count; i++)
        {
            if (((DropDownList)grdCreditosPendientes.Rows[i].FindControl("cmbEstadoGRDCREDPEN")).SelectedValue == "V")
            {
                grdCreditosPendientes.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#F4FA58");
            }
            else
            {
                grdCreditosPendientes.Rows[i].BackColor = System.Drawing.Color.White;
            }
        }
    }

    protected void btnCargarCredPendientes_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        ListaCreditosPendientes(out sMensajeError, out sEtiqueta);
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

    protected void btnBuscarCredAprob_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds = null;
        ListaCreditos("A", TxtFechaInicial.Text, txtFechaFinal.Text, out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            grdCreditosApro.DataSource = ds.Tables[0];
            grdCreditosApro.DataBind();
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
                //string sCodSocio = ((LinkButton)row.FindControl("lnkCodigoSocioGRDCREDAPRO")).Text;
                string sCodSocio = ((Label)row.FindControl("lnkCodigoSocioGRDCREDAPRO")).Text;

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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR CODIGO DEL SOCIO", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

        if (e.CommandName == "mensaje")
        {
            string sPV_Error;
            try
            {
                for (int i = 0; i < grdCreditosApro.Rows.Count; i++)
                    grdCreditosApro.Rows[i].BackColor = System.Drawing.Color.White;


                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdCreditosApro.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
                string sMensaje, sCodigoUsuario = "";

                sMensaje = "Estimado(a) " + ((Label)grdCreditosApro.Rows[rowNum].FindControl("lblNomOficialCreditoGRDCREDAPRO")).Text + ", el crédito num.: " + ((LinkButton)grdCreditosApro.Rows[rowNum].FindControl("lnkNumCreditoGRDCREDAPRO")).Text + " esta en espera de ser LIQUIDADO.";

                sCodigoUsuario = ((Label)grdCreditosApro.Rows[rowNum].FindControl("lblOficialCreditoGRDCREDAPRO")).Text;

                DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).sMensajeBandeja(sCodigoUsuario, sMensaje, out sPV_Error, out sError);
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Mensaje enviado exitosamente...");
                    }
                    else
                    {
                        
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ENVIAR MENSAJE", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ENVIAR MENSAJE");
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
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ENVIAR MENSAJE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ENVIAR MENSAJE");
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
                // Los datos separados de nuestra excepción 
                // se encuentran en la variable frame.

                //Obtener el nombre de archivo
                string fileName = frame.GetFileName();

                //Obtener el nombre del método
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;

                //Obtener el número de línea
                int linea = frame.GetFileLineNumber();

                //Obtener el número de columna
                int columna = frame.GetFileColumnNumber();

                //Obtener código del error
                int codigo = frame.GetHashCode();

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ENVIAR MENSAJE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ENVIAR MENSAJE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "valor_credito")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDAPRO")).Text;
                string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDCREDAPRO")).Text;

                IframeEx.Attributes["src"] = "PopupEstadosCredito.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
                ModalPopupExtenderEx.Show();
            }
            catch (Exception ex)
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR VALOR CRÉDITOS APROBADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR VALOR CRÉDITOS APROBADOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "ObsCreditoAPRO")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDAPRO")).Text;
                string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDCREDAPRO")).Text;

                IframeOBS.Attributes["src"] = "PopupObservacionesCreditosBandeja.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
                ModalPopupExtenderOBS.Show();
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : OBSERVACIONES CRÉDITOS APROBADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : OBSERVACIONES CRÉDITOS APROBADOS");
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

    protected void grdCreditosLiquidados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "NumCredito")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string id = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDALIQ")).Text;
                string sCodProducto = ((Label)row.FindControl("lblCodigoProductoGRDCREDALIQ")).Text;
                //string sCodSocio = ((LinkButton)row.FindControl("lnkCodigoSocioGRDCREDALIQ")).Text;
                string sCodSocio = ((Label)row.FindControl("lnkCodigoSocioGRDCREDALIQ")).Text;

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
                string sCodSocio = ((Label)row.FindControl("lnkCodigoSocioGRDCREDALIQ")).Text;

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

        if (e.CommandName == "valor_credito")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDALIQ")).Text;
                string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDCREDALIQ")).Text;

                IframeEx.Attributes["src"] = "PopupEstadosCredito.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
                ModalPopupExtenderEx.Show();
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR VALOR CRÉDITOS LIQUIDADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR VALOR CRÉDITOS LIQUIDADOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "ObsCredito")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDALIQ")).Text;
                string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDCREDALIQ")).Text;

                IframeOBS.Attributes["src"] = "PopupObservacionesCreditosBandeja.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
                ModalPopupExtenderOBS.Show();
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : OBSERVACIONES CRÉDITOS LIQUIDADOS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : OBSERVACIONES CRÉDITOS LIQUIDADOS");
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

    protected void btnActualizarInfo_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds = null;
        ListaCreditos("T", "01/01/1900", "01/01/1900", out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            grdDatos.DataSource = ds.Tables[0];
            grdDatos.DataBind();

            grdCreditoTecnicoAprob.DataSource = ds.Tables[1];
            grdCreditoTecnicoAprob.DataBind();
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

    protected void brnCredCancelados_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds = null;
        ListaCreditos("C", txtfechaIniCancelacion.Text, txtfechaFinCancelacion.Text, out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            grdCredCancelados.DataSource = ds.Tables[2];
            grdCredCancelados.DataBind();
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

    protected void grdCredCancelados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "NumCredito")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string id = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDCANCEL")).Text;
                string sCodProducto = ((Label)row.FindControl("lblCodigoProductoGRDCREDCANCEL")).Text;
                string sCodSocio = ((LinkButton)row.FindControl("lnkCodigoSocioGRDCREDCANCEL")).Text;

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
                string sCodSocio = ((LinkButton)row.FindControl("lnkCodigoSocioGRDCREDCANCEL")).Text;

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

        if (e.CommandName == "valor_credito")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDCANCEL")).Text;
                string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDCREDCANCEL")).Text;

                IframeEx.Attributes["src"] = "PopupEstadosCredito.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
                ModalPopupExtenderEx.Show();
            }
            catch (Exception ex)
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR VALOR CRÉDITOS LIQUIDADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR VALOR CRÉDITOS LIQUIDADOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "ObsCreditoCAN")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string sNumeroCredito = ((LinkButton)row.FindControl("lnkNumCreditoGRDCREDCANCEL")).Text;
                string sNombreSocio = ((Label)row.FindControl("lblNombreSocioGRDCREDCANCEL")).Text;

                IframeOBS.Attributes["src"] = "PopupObservacionesCreditosBandeja.aspx?sNumeroCredito=" + sNumeroCredito + "&sNombreSocio=" + sNombreSocio;
                ModalPopupExtenderOBS.Show();
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR OBSERVACIONES CRÉDITOS CANCELADOS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR OBSERVACIONES CRÉDITOS CANCELADOS");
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

    protected void btnExportarExcel_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        DataSet ds = null;
        DataTable dt = null;
        ListaCreditos("L", txtFechaIniLiq.Text, txtFechaFinalLiq.Text, out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            dt = ds.Tables[0];
            GenerarExcel(txtFechaIniLiq.Text, txtFechaFinalLiq.Text, "LISTA DE CRÉDITOS LIQUIDADOS","CRÉDITOS LIQUIDADOS", "Creditos_Liquidados", dt, out sMensajeError, out sEtiqueta);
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

    protected void btnExcelCredAprob_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        DataSet ds = null;
        DataTable dt = null;
        ListaCreditos("A", TxtFechaInicial.Text, txtFechaFinal.Text, out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            dt = ds.Tables[0];
            GenerarExcel(TxtFechaInicial.Text, txtFechaFinal.Text, "LISTA DE CRÉDITOS APROBADOS", "CRÉDITOS APROBADOS", "Creditos_Aprobados", dt, out sMensajeError, out sEtiqueta);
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

    protected void btnExcelCredRevision_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        DataSet ds = null;
        DataTable dt = null;
        ListaCreditos("T", "01/01/1900", "01/01/1900", out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            dt = ds.Tables[0];
            GenerarExcel("", "", "LISTA DE CRÉDITOS EN REVISIÓN", "CRÉDITOS EN REVISIÓN", "Creditos_Revision", dt, out sMensajeError, out sEtiqueta);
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

          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERA ARCHIVO EXCEL", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERA ARCHIVO EXCEL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnExcelCredCancel_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        DataSet ds = null;
        DataTable dt = null;
        ListaCreditos("C", txtfechaIniCancelacion.Text, txtfechaFinCancelacion.Text, out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            dt = ds.Tables[2];
            GenerarExcel(txtfechaIniCancelacion.Text, txtfechaFinCancelacion.Text, "LISTA DE CRÉDITOS CANCELADOS", "CRÉDITOS CANCELADOS", "Creditos_Cancelados", dt, out sMensajeError, out sEtiqueta);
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

    #region REQ_3372_ALCANCE REQUERIMIENTO DE BANDEJAS
    protected void grdDatos_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        string sPV_Error = "";

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                DataSet ds = ((new clsBandejasCreditos((objGeneral)Session["servidor"])).listaEstadosBandejas("BA", out sPV_Error, out sError));
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("cmbEstado");
                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "descripcion";
                        DropDownList1.DataValueField = "codigo_est_ban";
                        DropDownList1.DataBind();

                        DropDownList1.SelectedValue = ((Label)e.Row.FindControl("lblEstadoCreditoGRDDAT")).Text;
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: CARGA ESTADOS CREDITOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: CARGA ESTADOS CREDITOS");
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

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: CARGA ESTADOS CREDITOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: CARGA ESTADOS CREDITOS");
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


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  CARGA ESTADOS CREDITOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CARGA ESTADOS CREDITOS");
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
    #endregion
}