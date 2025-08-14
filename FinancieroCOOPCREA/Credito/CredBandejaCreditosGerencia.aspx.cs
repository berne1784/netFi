using AjaxControlToolkit;
using CapaDatosObjetos;
using CapaDeDatosCredito;
using CapaDeValidacion;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;
using System.Globalization;
using CapaDeDatosFirmaDigital;

public partial class Credito_CredBandejaCreditosGerencia : System.Web.UI.Page
{
    r2d2 r = new r2d2();
    clsFirmaDigital firmaDigital = new clsFirmaDigital();
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CRED_BAN_CRED_GER";
    const string FIRMA = "FG";
    const string TIPO_FIRMA = "F1";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb2_OkButtonPressed);

        if (!IsPostBack)
        {
            if (((objUsario)Session["usuarios"]).SCodigoRol != "GERENCIA")
            {
                OKMessageBox2.ShowMessage("Usuario no autorizado.");
                return;
            }

            string mensajeError, etiqueta;

            TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            TabContainer2.ActiveTabIndex = 0;
            listaCreditosGerencia(out mensajeError, out etiqueta);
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

            btnImprimirPDFActa.Enabled = false;

            btnFirmarActa.Enabled = false;
            btnImPDFActa.Enabled = false;
            btnGuardarCredActas.Enabled = false;

            rblTipoBusqueda_SelectedIndexChanged(null, null);
            rblTipoBusActas_SelectedIndexChanged(null, null);
        }
    }

    void omb2_OkButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/Default2.aspx");
    }

    private void listaCreditosGerencia(out string mensajeError, out string etiqueta)
    {
        string sPV_Error = "";

        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = (new clsBandejasCreditos((objGeneral)Session["servidor"])).listaCreditosBandejas("BG", ((objUsario)Session["usuarios"]).SCodigoEmp, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdCreditoGerencia.DataSource = ds.Tables[0];
                    grdCreditoGerencia.DataBind();
                }
                else
                {
                    etiqueta = "MENSAJE_BD: CREDITOS BANDEJA GERENCIA";
                    mensajeError = sPV_Error;
                }
            }
            else
            {
                etiqueta = "ERROR: CREDITOS BANDEJA GERENCIA";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "ERROR: CREDITOS BANDEJA GERENCIA";
            mensajeError = "" + ex;
        }
    }

    protected void grdCreditoGerencia_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        string sPV_Error = "";

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onclick", "myButton_onclick(" + e.Row.RowIndex + ")");

            try
            {
                DataSet ds = ((new clsBandejasCreditos((objGeneral)Session["servidor"])).listaEstadosBandejas("BG", out sPV_Error, out sError));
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

    protected void grdCreditoGerencia_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ListaObservaciones")
        {
            try
            {
                for (int i = 0; i < grdCreditoGerencia.Rows.Count; i++)
                    grdCreditoGerencia.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdCreditoGerencia.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                string sNumeroCredito = ((Label)grdCreditoGerencia.Rows[rowNum].FindControl("lblNumCreditoGRDDAT")).Text;

                IframeObs.Attributes["src"] = "PopupCredObsBandejas.aspx?sNumeroCredito=" + sNumeroCredito;
                ModalPopupExtenderObs.Show();
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR OBSERVACIONES CRÉDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR OBSERVACIONES CRÉDITO");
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

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable("flujoefectivo");
        string sPv_Error = "", mensajeError, etiqueta;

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

            for (int i = 0; i < grdCreditoGerencia.Rows.Count; i++)
            {
                if (((CheckBox)grdCreditoGerencia.Rows[i].FindControl("chkSeleccionaGRDDAT")).Checked == true)
                {
                    DataRow dw = dt.NewRow();
                    dw["Pn_numero_credito"] = ((Label)grdCreditoGerencia.Rows[i].FindControl("lblNumCreditoGRDDAT")).Text;
                    dw["Pn_estado_cred"] = ((DropDownList)grdCreditoGerencia.Rows[i].FindControl("cmbEstado")).SelectedValue.ToString();

                    dt.Rows.Add(dw);

                    if (((DropDownList)grdCreditoGerencia.Rows[i].FindControl("cmbEstado")).SelectedValue == "RS" ||
                        ((DropDownList)grdCreditoGerencia.Rows[i].FindControl("cmbEstado")).SelectedValue == "RF")
                    {
                        OKMessageBox1.ShowMessage("Solo puede APROBAR o NEGAR los créditos, por favor revise la información.");
                        return;
                    }


                    if (String.IsNullOrEmpty(((TextBox)grdCreditoGerencia.Rows[i].FindControl("txtObservacionesGRDDAT")).Text))
                    {
                        OKMessageBox1.ShowMessage("Es obligatorio ingresar Observaciones para el crédito " + ((Label)grdCreditoGerencia.Rows[i].FindControl("lblNumCreditoGRDDAT")).Text, "Información");
                        return;
                    }

                    DataRow drAC = dtActCred.NewRow();
                    drAC["Pn_Numero_credito"] = ((Label)grdCreditoGerencia.Rows[i].FindControl("lblNumCreditoGRDDAT")).Text;
                    drAC["Pv_estado_cred"] = "R";
                    drAC["Pv_observaciones"] = ((TextBox)grdCreditoGerencia.Rows[i].FindControl("txtObservacionesGRDDAT")).Text;
                    drAC["Pv_estado_nuevo"] = ((DropDownList)grdCreditoGerencia.Rows[i].FindControl("cmbEstado")).SelectedValue.ToString();
                    drAC["pd_fecha_tent_liquidacion"] = "01/01/1900";

                    dtActCred.Rows.Add(drAC);
                }
            }

            if (dt.Rows.Count == 0 || dtActCred.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado ningun credito, por favor verifique la información.");
                return;
            }

            if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).GrabarP_ACTUALIZA_APROBCRED(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                ((objUsario)Session["usuarios"]).SNombreMaquina, dt, dtActCred, "GRABAR", "BG", ((objUsario)Session["usuarios"]).SCodAge,
                                                out sPv_Error, out sError))
            {
                if (sPv_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Se Grabo Correctamente");

                    listaCreditosGerencia(out mensajeError, out etiqueta);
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void chkSeleccionaGRDDAT_CheckedChanged(object sender, EventArgs e)
    {
        int i = int.Parse(txtNumeroRegistro.Text);

        if (((CheckBox)grdCreditoGerencia.Rows[i].FindControl("chkSeleccionaGRDDAT")).Checked == true)
        {
            ((DropDownList)grdCreditoGerencia.Rows[i].FindControl("cmbEstado")).Enabled = true;
            ((TextBox)grdCreditoGerencia.Rows[i].FindControl("txtObservacionesGRDDAT")).Enabled = true;
        }
        else
        {
            ((DropDownList)grdCreditoGerencia.Rows[i].FindControl("cmbEstado")).Enabled = false;
            ((DropDownList)grdCreditoGerencia.Rows[i].FindControl("cmbEstado")).SelectedValue = ((Label)grdCreditoGerencia.Rows[i].FindControl("lblEstadoCreditoGRDDAT")).Text;
            ((TextBox)grdCreditoGerencia.Rows[i].FindControl("txtObservacionesGRDDAT")).Enabled = false;
            ((TextBox)grdCreditoGerencia.Rows[i].FindControl("txtObservacionesGRDDAT")).Text = "";
        }
    }

    #region FIRMA DE ACTAS
    private void recuperaFirma(out string sFirma, out string sPassword, out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error, sError;

        sFirma = "";
        sEtiqueta = "";
        sMensajeError = "";
        sPassword = "";

        try
        {
            DataSet ds = (new clsBandejasCreditos((objGeneral)Session["servidor"])).buscaCertificadosUsuarios(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodSuc, FIRMA, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    //C:\Firmas\firma_digital_luis.p12
                    string sNombreArchivoPDF = "FirmaUsuario_" + ((objUsario)Session["usuarios"]).SCodigoUser;
                    string sUnidad = "C", //***Nombre de la Unidad en donde se va almacenar los archivos descargado
                                           sNombreDirectorio = "temFirmas", //****nombre de la carpeta en donde se va guardar los archivos.
                                           sNombreArchivo = sNombreArchivoPDF + "_" + DateTime.Now.Ticks;//***nombre del archivo
                    string rutaPrin = sUnidad + @":\" + sNombreDirectorio;
                    Directory.CreateDirectory(rutaPrin);

                    string sFile = rutaPrin + @"\" + sNombreArchivo + ".p12";

                    File.Delete(sFile);//***Eliminamos el Archivo 
                    byte[] bits = ((byte[])(ds.Tables[0].Rows[0].ItemArray[0]));
                    //byte[] bytes = Convert.FromBase64String(ds.Tables[0].Rows[0]["ARCHIVO_FIRMA"].ToString());
                    File.WriteAllBytes(rutaPrin + @"\" + sNombreArchivo + ".p12", bits);

                    sFirma = sFile;
                    sPassword = clsEncryptAES.DecryptStringAES(ds.Tables[0].Rows[0]["CLAVE"].ToString());
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DOCUMENTOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DOCUMENTOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : DOCUMENTOS";
            sMensajeError = "" + ex;
        }
    }

    private void generaFirmaActa(string codigoActa, out string mensajeError, out string etiqueta)
    {
        string sError = "", sPV_Error = "", rutaPDF = "", nombreArchivo = "", cerficado, password, sRutaDestino, rutaArchivoFirmado;
        sRutaDestino = @"\tempDocumentoFirmaCampos";
        Directory.CreateDirectory(sRutaDestino);
        rutaArchivoFirmado = @"\tempDocumentoFirmados";
        Directory.CreateDirectory(rutaArchivoFirmado);

        mensajeError = "";
        etiqueta = "";

        try
        {
            ImprimirActas(codigoActa, "N", out nombreArchivo, out rutaPDF, out mensajeError, out etiqueta);
            if (mensajeError.Length != 0)
                return;

            recuperaFirma(out cerficado, out password, out mensajeError, out etiqueta);
            if (mensajeError.Length != 0)
                return;

            firmaDigital.crearCamposFirmas(rutaPDF, TIPO_FIRMA, sRutaDestino + @"\" + nombreArchivo, 210, 70, 40, 40, out mensajeError, out etiqueta);
            if (mensajeError.Length != 0)
            {
                mensajeError = mensajeError + " RUTA: " + rutaPDF;
                return;
            }

            firmaDigital.SignPDF(cerficado, password, PdfSignatureAppearance.CERTIFIED_FORM_FILLING, sRutaDestino + @"\" + nombreArchivo, TIPO_FIRMA, rutaArchivoFirmado + @"\" + nombreArchivo, out mensajeError, out etiqueta);
            if (mensajeError.Length == 0)
            {
                Byte[] bytes = File.ReadAllBytes(rutaArchivoFirmado + @"\" + nombreArchivo);
                String file = Convert.ToBase64String(bytes);

                if ((new clsBandejasCreditos((objGeneral)Session["servidor"])).guardarActasFirmadas("GRABAR", codigoActa, FIRMA, file,
                                                                                 ((objUsario)Session["usuarios"]).SCodigoRol, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                 ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                 ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                 "A", out sPV_Error, out sError))
                {
                    if (sPV_Error.Length != 0)
                    {
                        etiqueta = "MENSAJE_BD : GUARDAR DOCUMENTO FIRMADO";
                        mensajeError = sPV_Error;
                    }
                }
                else
                {
                    etiqueta = "ERROR : GUARDAR DOCUMENTO FIRMADO";
                    mensajeError = sError;
                }
            }
            else
            {
                return;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception : GENERA FIRMA";
            mensajeError = "" + ex + sPV_Error + sError;
        }
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sPV_Error = "";
        try
        {
            DataSet ds = (new clsBandejasCreditos((objGeneral)Session["servidor"])).listaCreditosAprobados("FE", ((objUsario)Session["usuarios"]).SCodigoUser,TxtFechaInicial.Text, TxtFechaInicial.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdCreditosAprobados.DataSource = ds.Tables[0];
                    grdCreditosAprobados.DataBind();

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        btnFirmarActa.Enabled = true;
                        btnImPDFActa.Enabled = true;
                        btnGuardarCredActas.Enabled = true;
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSQUEDA CREDITOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSQUEDA CREDITOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSQUEDA CREDITOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSQUEDA CREDITOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSQUEDA CREDITOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSQUEDA CREDITOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnGuardarCredActas_Click(object sender, EventArgs e)
    {
        string outCodigoActa, sPV_Error, sError, outCodActaGer;
        DataTable dt = new DataTable();
        dt.Columns.Add("NUMERO_CREDITO");
        try
        {
            if (txtObservacionesActa.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones.");
                return;
            }

            for (int i = 0; i < grdCreditosAprobados.Rows.Count; i++)
            {
                DataRow dw = dt.NewRow();
                dw["NUMERO_CREDITO"] = ((Label)grdCreditosAprobados.Rows[i].FindControl("lblNroCreditoGRDCREDAPROB")).Text;
                dt.Rows.Add(dw);
            }

            if (dt.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No existe ningun crédito, por favor revise la información.");
                return;
            }


            if ((new clsBandejasCreditos((objGeneral)Session["servidor"])).guardarActas("GRABAR", txtObservacionesActa.Text,
                                                                             "A", ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodAge,
                                                                             ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                             ((objUsario)Session["usuarios"]).SNombreMaquina, lblCodigoActa.Text, lblCodActaGer.Text, dt, TxtFechaInicial.Text,
                                                                             out outCodigoActa, out outCodActaGer, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    lblCodigoActa.Text = outCodigoActa;
                    lblCodActaGer.Text = outCodActaGer;
                    btnGuardar.Enabled = false;
                    btnFirmarActa.Enabled = true;

                    OKMessageBox1.ShowMessage("La información se guardó exitosamente...");
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR ACTAS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR ACTAS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR ACTAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR ACTAS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR ACTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR ACTAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnImPDFActa_Click(object sender, EventArgs e)
    {
        string nombreArchivo, ruta, mensajeError, etiqueta, outExisteActa, sPV_Error, rutaDocFirma, nombreActa;


        DataSet ds = (new clsBandejasCreditos((objGeneral)Session["servidor"])).buscaDocumentosFirmados(lblCodigoActa.Text, FIRMA, out outExisteActa, out sPV_Error, out sError);
        if (sError.Length == 0)
        {
            if (sPV_Error.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: VERIFICA DOCUMENTO FIRMADO", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: VERIFICA DOCUMENTO FIRMADO");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: VERIFICA DOCUMENTO FIRMADO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: VERIFICA DOCUMENTO FIRMADO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        if (outExisteActa == "0")
        {
            ImprimirActas(lblCodigoActa.Text, "S", out nombreArchivo, out ruta, out mensajeError, out etiqueta);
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
            if (lblCodigoActa.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado ningun registro para la impresión.");
                return;
            }

            recuperaDocumentos(lblCodigoActa.Text, out rutaDocFirma, out nombreActa, out mensajeError, out etiqueta);
            if (mensajeError.Length == 0)
            {
                if (Directory.Exists(rutaDocFirma))
                {
                    Directory.Delete(rutaDocFirma, true);
                }

                string path = rutaDocFirma;
                WebClient client = new WebClient();
                Byte[] buffer = client.DownloadData(path);
                if (buffer != null)
                {
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("Content-Disposition", "attachment;filename=" + path);
                    Response.TransmitFile(path);
                    Response.Flush();
                    Response.End();
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(mensajeError, etiqueta);
            }
        }
    }

    protected void btnFirmarActa_Click(object sender, EventArgs e)
    {
        string mensajeError, etiqueta;

        if (lblCodigoActa.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el código del acta, por favor revise la información.");
            return;
        }

        generaFirmaActa(lblCodigoActa.Text, out mensajeError, out etiqueta);
        if (mensajeError.Length == 0)
        {
            OKMessageBox1.ShowMessage("El documento se firmo correctamente.");
            btnFirmarActa.Enabled = false;
        }
        else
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
    #endregion

    #region BUSQUEDA DE ACTAS
    private void busquedaActasCreditos(string tipoBusqueda, string fechaInicial, string fechaFinal, string codigoActa, string firma, string firmaCompletaout, out DataSet ds, out string mensajeError, out string etiqueta)
    {
        string sPV_Error = "";

        etiqueta = "";
        mensajeError = "";
        ds = null;

        try
        {
            ds = (new clsBandejasCreditos((objGeneral)Session["servidor"])).busquedaActas(tipoBusqueda, fechaInicial, fechaFinal, codigoActa, firma, firmaCompletaout, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    etiqueta = "MENSAJE_BD: BUSQUEDA ACTAS CREDITOS";
                    mensajeError = sPV_Error;
                }
            }
            else
            {
                etiqueta = "ERROR: BUSQUEDA ACTAS CREDITOS";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: BUSQUEDA ACTAS CREDITOS";
            mensajeError = "" + ex;
        }
    }

    private void ImprimirActas(string codigoActa, string sImprime, out string sNombreArchvio, out string sRuta, out string mensajeError, out string etiqueta)
    {
        etiqueta = "";
        mensajeError = "";
        sRuta = "";
        sNombreArchvio = "";

        try
        {
            if (codigoActa.Length == 0)
            {
                mensajeError = "No existe el código del acta, por favor revise la información.";
                return;
            }

            string pathV = r.pathTemp;
            string sIP = Request.UserHostAddress;
            string filePdf = "ActaGerencia_" + DateTime.Now.Ticks + ".pdf";
            sNombreArchvio = "ActaGerencia_" + DateTime.Now.Ticks + "F.pdf";

            string rutaPrin;
            DataSet ds = null;
            rutaPrin = @"C:\tempFirmasActasCreditos";
            Directory.CreateDirectory(rutaPrin);
            string fic = rutaPrin + @"\" + filePdf;

            busquedaActasCreditos("DET", "01/01/1900", "01/01/1900", codigoActa, "", "", out ds, out mensajeError, out etiqueta);
            if (mensajeError.Length != 0)
                return;

            Document document = new Document(iTextSharp.text.PageSize.LETTER);
            document.SetMargins(40.0f, 35.0f, 95.0f, 60f);
            iTextSharp.text.Rectangle page = document.PageSize;
            document.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

            PdfWriter writer = PdfWriter.GetInstance(document, new System.IO.FileStream(fic, System.IO.FileMode.Create));
            writer.PageEvent = new PDFFooter();   ///funcion para numeros de pagina
            document.Open();
            PdfContentByte cb = writer.DirectContent;

            Font LetTitulos = FontFactory.GetFont(FontFactory.TIMES, 14, Font.BOLD);
            Font LetSubt = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
            Font fontTextHead = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

            Font letraTablaCab = FontFactory.GetFont(FontFactory.TIMES, 5, Font.BOLD, BaseColor.WHITE);
            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 16, Font.BOLD);
            Font letravalorencabeza = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraestado = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);

            Font SubtitulosCabDet = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.WHITE);

            PdfPTable tcab = new PdfPTable(1);
            tcab.WidthPercentage = 100;
            //tcab.TotalWidth = page.Width - 120;
            tcab.HorizontalAlignment = 0;
            float[] widthstcab = new float[] { .3f };
            tcab.SetWidths(widthstcab);
            tcab.SpacingBefore = 5;
            tcab.SpacingAfter = 5;

            iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(pathV + @"imagenes\CreaLogo.png");
            imagen.BorderWidth = 0;
            imagen.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
            //float percentage = 0.0f;
            //percentage = 50 / imagen.Width;
            imagen.ScalePercent(0.9f * 100);
            //imagen.ScaleAbsolute(imagen.Width, imagen.Height);

            //--TITULO--
            PdfPCell titulo = new PdfPCell(new Phrase("ACTA DE CREDITOS APROBADOS\n\n", LetTitulos));
            titulo.BorderColor = iTextSharp.text.BaseColor.WHITE;
            titulo.HorizontalAlignment = Element.ALIGN_CENTER;
            tcab.AddCell(titulo);

            PdfPCell NumAct = new PdfPCell(new Phrase("ACTA DE APROBACIÓN Nro. " + ds.Tables[0].Rows[0]["codigo_acta_ger"].ToString() + " DE LA COOPERATIVA DE AHORRO Y CRÉDITO CREA LTDA.", LetSubt));
            NumAct.BorderColor = iTextSharp.text.BaseColor.WHITE;
            NumAct.HorizontalAlignment = Element.ALIGN_CENTER;
            tcab.AddCell(NumAct);

            PdfPCell cel = new PdfPCell(new Phrase("\n" + "En la Agencia Matriz de la Cooperativa de Ahorro y Crédito \"CREA\" con base al procedimiento de  revisión  de la Gerencia, " +
                "se procede  a  considerar  los  créditos  con el afán de revisar y aprobar las   solicitudes  de  crédito de los siguientes socios mismos que una vez  que  han sido analizadas y " +
                "firmadas se dará por entendido que han cumplido con todos los requisitos necesarios para su aprobación:", fontTextHead));
            cel.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            cel.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tcab.AddCell(cel);

            //System.IO.StringWriter sw = new System.IO.StringWriter();
            //string html = sw.ToString();
            document.Add(tcab);


            PdfPTable DatDet = new PdfPTable(12);
            DatDet.WidthPercentage = 100;
            DatDet.TotalWidth = page.Width - 70;
            DatDet.LockedWidth = true;
            DatDet.HorizontalAlignment = 0;
            float[] widthstDatCred = new float[] { .05f, .1f, .3f, .1f, .1f, .1f, .1f, .1f, .1f, .3f, .1f, .2f };
            DatDet.SetWidths(widthstDatCred);
            DatDet.SpacingBefore = 10f;

            PdfPCell celd10 = new PdfPCell(new Phrase(("Nro"), letraTablaCab));
            celd10.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd10.BackgroundColor = new BaseColor(0, 100, 191, 1);
            celd10.HorizontalAlignment = Element.ALIGN_CENTER;
            DatDet.AddCell(celd10);

            PdfPCell celd101 = new PdfPCell(new Phrase(("FECHA APROB."), letraTablaCab));
            celd101.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd101.BackgroundColor = new BaseColor(0, 100, 191, 1);
            celd101.HorizontalAlignment = Element.ALIGN_CENTER;
            DatDet.AddCell(celd101);

            PdfPCell celd15 = new PdfPCell(new Phrase(("NOMBRE SOCIO"), letraTablaCab));
            celd15.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd15.BackgroundColor = new BaseColor(0, 100, 191, 1);
            celd15.HorizontalAlignment = Element.ALIGN_CENTER;
            DatDet.AddCell(celd15);

            PdfPCell celd12 = new PdfPCell(new Phrase(("NRO. SOLICITUD DE CRÉDITO"), letraTablaCab));
            celd12.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd12.BackgroundColor = new BaseColor(0, 100, 191, 1);
            celd12.HorizontalAlignment = Element.ALIGN_CENTER;
            DatDet.AddCell(celd12);

            PdfPCell celd16 = new PdfPCell(new Phrase(("AGENCIA"), letraTablaCab));
            celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd16.BackgroundColor = new BaseColor(0, 100, 191, 1);
            celd16.HorizontalAlignment = Element.ALIGN_CENTER;
            DatDet.AddCell(celd16);

            PdfPCell celd13 = new PdfPCell(new Phrase(("TIPO CRÉDITO"), letraTablaCab));
            celd13.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd13.BackgroundColor = new BaseColor(0, 100, 191, 1);
            celd13.HorizontalAlignment = Element.ALIGN_CENTER;
            DatDet.AddCell(celd13);

            PdfPCell celd14 = new PdfPCell(new Phrase(("MONTO SOLICITADO"), letraTablaCab));
            celd14.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd14.BackgroundColor = new BaseColor(0, 100, 191, 1);
            celd14.HorizontalAlignment = Element.ALIGN_CENTER;
            DatDet.AddCell(celd14);

            PdfPCell celd11 = new PdfPCell(new Phrase(("MONTO APROBADO"), letraTablaCab));
            celd11.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd11.BackgroundColor = new BaseColor(0, 100, 191, 1);
            celd11.HorizontalAlignment = Element.ALIGN_CENTER;
            DatDet.AddCell(celd11);

            PdfPCell celd17 = new PdfPCell(new Phrase(("PLAZO"), letraTablaCab));
            celd17.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd17.BackgroundColor = new BaseColor(0, 100, 191, 1);
            celd17.HorizontalAlignment = Element.ALIGN_CENTER;
            DatDet.AddCell(celd17);

            PdfPCell celd18 = new PdfPCell(new Phrase(("OBSERVACIONES"), letraTablaCab));
            celd18.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd18.BackgroundColor = new BaseColor(0, 100, 191, 1);
            celd18.HorizontalAlignment = Element.ALIGN_CENTER;
            DatDet.AddCell(celd18);

            PdfPCell celd19 = new PdfPCell(new Phrase(("SCORE"), letraTablaCab));
            celd19.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd19.BackgroundColor = new BaseColor(0, 100, 191, 1);
            celd19.HorizontalAlignment = Element.ALIGN_CENTER;
            DatDet.AddCell(celd19);

            PdfPCell celd20 = new PdfPCell(new Phrase(("OFICIAL DE CREDITO"), letraTablaCab));
            celd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd20.BackgroundColor = new BaseColor(0, 100, 191, 1);
            celd20.HorizontalAlignment = Element.ALIGN_CENTER;
            DatDet.AddCell(celd20);
            int aux = 1;
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                PdfPCell celdd20 = new PdfPCell(new Phrase(("" + aux), letravalor));
                celdd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdd20.HorizontalAlignment = Element.ALIGN_LEFT;
                DatDet.AddCell(celdd20);

                PdfPCell celdd201 = new PdfPCell(new Phrase((Convert.ToDateTime(ds.Tables[0].Rows[i]["fecha_acta"].ToString()).ToString("dd/MM/yyyy")), letravalor));
                celdd201.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdd201.HorizontalAlignment = Element.ALIGN_LEFT;
                DatDet.AddCell(celdd201);

                PdfPCell celd21 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["nombre_socio"].ToString()), letravalor));
                celd21.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd21.HorizontalAlignment = Element.ALIGN_LEFT;
                DatDet.AddCell(celd21);

                PdfPCell celd22 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["numero_credito"].ToString()), letravalor));
                celd22.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd22.HorizontalAlignment = Element.ALIGN_LEFT;
                DatDet.AddCell(celd22);

                PdfPCell celd23 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["sucursal"].ToString()), letravalor));
                celd23.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd23.HorizontalAlignment = Element.ALIGN_LEFT;
                DatDet.AddCell(celd23);

                PdfPCell celd24 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["tipo_credito"].ToString()), letravalor));
                celd24.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd24.HorizontalAlignment = Element.ALIGN_LEFT;
                DatDet.AddCell(celd24);

                PdfPCell celd25 = new PdfPCell(new Phrase(("$ " + ds.Tables[0].Rows[i]["cant_soli"].ToString()), letravalor));
                celd25.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd25.HorizontalAlignment = Element.ALIGN_RIGHT;
                DatDet.AddCell(celd25);

                PdfPCell celd26 = new PdfPCell(new Phrase(("$ " + ds.Tables[0].Rows[i]["cant_soli"].ToString()), letravalor));
                celd26.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd26.HorizontalAlignment = Element.ALIGN_RIGHT;
                DatDet.AddCell(celd26);

                PdfPCell celd27 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["num_cuotas"].ToString() + " " + ds.Tables[0].Rows[i]["descripcion_periodo"].ToString()), letravalor));
                celd27.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd27.HorizontalAlignment = Element.ALIGN_LEFT;
                DatDet.AddCell(celd27);

                PdfPCell celd28 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["observaciones_cab"].ToString()), letravalor));
                celd28.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd28.HorizontalAlignment = Element.ALIGN_LEFT;
                DatDet.AddCell(celd28);

                PdfPCell celd29 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["calificacion"].ToString()), letravalor));
                celd29.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd29.HorizontalAlignment = Element.ALIGN_LEFT;
                DatDet.AddCell(celd29);

                PdfPCell celd30 = new PdfPCell(new Phrase((ds.Tables[0].Rows[i]["nombre_ofi_cred"].ToString()), letravalor));
                celd30.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd30.HorizontalAlignment = Element.ALIGN_LEFT;
                DatDet.AddCell(celd30);

                aux++;
            }

            document.Add(DatDet);
            document.Close();

            if (sImprime == "S")
            {
                string path = fic;
                WebClient client = new WebClient();
                Byte[] buffer = client.DownloadData(path);
                if (buffer != null)
                {
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("Content-Disposition", "attachment;filename=" + path);
                    Response.TransmitFile(path);
                    Response.Flush();
                    Response.End();
                }
            }
            else
                sRuta = fic;
        }
        catch (Exception ex)
        {
            etiqueta = "Exception : IMPRIMIR";
            mensajeError = "" + ex;
        }
    }

    public string gen_Digits(int length)
    {
        var rndDigits = new System.Text.StringBuilder().Insert(0, "0123456789", length).ToString().ToCharArray();
        return string.Join("", rndDigits.OrderBy(o => Guid.NewGuid()).Take(length));
    }

    private void recuperaDocumentos(string codigoActa, out string sRutaDocFirma, out string sNombreActa, out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error, sError, outExisteActa;

        sNombreActa = "";
        sEtiqueta = "";
        sMensajeError = "";
        sRutaDocFirma = "";

        try
        {
            DataSet ds = (new clsBandejasCreditos((objGeneral)Session["servidor"])).buscaDocumentosFirmados(codigoActa, FIRMA, out outExisteActa, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    string sNombreArchivoPDF = "Acta_";
                    string sUnidad = "C", //***Nombre de la Unidad en donde se va almacenar los archivos descargado
                                           sNombreDirectorio = "temActasFirmadas", //****nombre de la carpeta en donde se va guardar los archivos.
                                           sNombreArchivo = sNombreArchivoPDF + "_" + gen_Digits(5) + "_" + DateTime.Now.Ticks + "_" + ((objUsario)Session["usuarios"]).SCodigoUser;//***nombre del archivo
                    string rutaPrin = sUnidad + @":\" + sNombreDirectorio;
                    Directory.CreateDirectory(rutaPrin);

                    string sFile = rutaPrin + @"\" + sNombreArchivo + ".pdf";

                    File.Delete(sFile);//***Eliminamos el Archivo 

                    byte[] bytes = Convert.FromBase64String(ds.Tables[0].Rows[0]["DOCUMENTO"].ToString());
                    File.WriteAllBytes(rutaPrin + @"\" + sNombreArchivo + ".pdf", bytes);

                    sRutaDocFirma = sFile;
                    sNombreActa = sNombreArchivo + "F.pdf";
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DOCUMENTOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DOCUMENTOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : DOCUMENTOS";
            sMensajeError = "" + ex;
        }
    }

    public class PDFFooter : PdfPageEventHelper
    {
        // This is the contentbyte object of the writer
        PdfContentByte cb;
        // we will put the final number of pages in a template
        PdfTemplate template;
        // this is the BaseFont we are going to use for the header / footer
        BaseFont bf = null;
        // This keeps track of the creation time
        DateTime PrintTime = DateTime.Now;
        #region Properties
        private string _Title;
        public string Title
        {
            get { return _Title; }
            set { _Title = value; }
        }

        private string _HeaderLeft;
        public string HeaderLeft
        {
            get { return _HeaderLeft; }
            set { _HeaderLeft = value; }
        }
        private string _HeaderRight;
        public string HeaderRight
        {
            get { return _HeaderRight; }
            set { _HeaderRight = value; }
        }
        private Font _HeaderFont;
        public Font HeaderFont
        {
            get { return _HeaderFont; }
            set { _HeaderFont = value; }
        }
        private Font _FooterFont;
        public Font FooterFont
        {
            get { return _FooterFont; }
            set { _FooterFont = value; }
        }

        #endregion

        // write on top of document
        public override void OnOpenDocument(PdfWriter writer, Document document)
        {
            try
            {
                PrintTime = DateTime.Now;
                bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                cb = writer.DirectContent;
                template = cb.CreateTemplate(50, 50);
            }
            catch (DocumentException de)
            {
            }
            catch (System.IO.IOException ioe)
            {
            }

        }

        // write on start of each page
        public override void OnStartPage(PdfWriter writer, Document Doc)
        {

            base.OnStartPage(writer, Doc);
            Rectangle pageSize = Doc.PageSize;

            if (HeaderLeft + HeaderRight != string.Empty)
            {
                PdfPTable HeaderTable = new PdfPTable(0);
                HeaderTable.DefaultCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                HeaderTable.TotalWidth = pageSize.Width - 80;
                HeaderTable.SetWidthPercentage(new float[] { 45, 45 }, pageSize);

                PdfPCell HeaderLeftCell = new PdfPCell(new Phrase(8, HeaderLeft, HeaderFont));
                HeaderLeftCell.Padding = 5;
                HeaderLeftCell.PaddingBottom = 8;
                HeaderLeftCell.BorderWidthRight = 0;
                HeaderTable.AddCell(HeaderLeftCell);
                PdfPCell HeaderRightCell = new PdfPCell(new Phrase(8, HeaderRight, HeaderFont));
                HeaderRightCell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                HeaderRightCell.Padding = 5;
                HeaderRightCell.PaddingBottom = 8;
                HeaderRightCell.BorderWidthLeft = 0;
                HeaderTable.AddCell(HeaderRightCell);
                cb.SetRGBColorFill(0, 0, 0);
                HeaderTable.WriteSelectedRows(0, -1, pageSize.GetLeft(20), pageSize.GetTop(30), cb);
            }
        }

        // write on end of each page
        int cont, suma;

        public override void OnEndPage(PdfWriter writer, Document Doc)
        {

            base.OnEndPage(writer, Doc);
            int pageN = writer.PageNumber;
            String text = "Pagina " + pageN + " de ";
            float len = bf.GetWidthPoint(text, 8);
            Rectangle pageSize = Doc.PageSize;
            cb.SetRGBColorFill(100, 100, 100);
            cb.BeginText();
            cb.SetFontAndSize(bf, 8);
            cb.SetTextMatrix(pageSize.GetRight(100), pageSize.GetBottom(30));
            cb.ShowText(text);
            cb.EndText();
            cb.AddTemplate(template, pageSize.GetRight(100) + len, pageSize.GetBottom(30));

            ///   PARA IMAGEN EN CABECERA
            Rectangle page = Doc.PageSize;
            // Step 2 - create two column table;
            PdfPTable head = new PdfPTable(1);
            head.TotalWidth = page.Width / 8;

            // add header image; PdfPCell() overload sizes image to fit cell
            //  PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(@"C:\vimasistem\COOP_CREA_VERSION2\financiero\imagenes\LogoCrea.jpg"), true);
            //PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(@"C:\server\financieroAlterno\imagenes\LogoCrea.jpg"), true);
            //imghead.HorizontalAlignment = Element.ALIGN_RIGHT;
            //imghead.Border = Rectangle.NO_BORDER;
            //head.AddCell(imghead);

            head.WriteSelectedRows(0, -1, page.Width / 8, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);
        }

        //write on close of document
        public override void OnCloseDocument(PdfWriter writer, Document document)
        {
            //base.OnCloseDocument(writer, document);
            base.OnCloseDocument(writer, document);
            template.BeginText();
            template.SetFontAndSize(bf, 8);
            template.SetTextMatrix(0, 0);
            template.ShowText("" + (writer.PageNumber - 1));
            template.EndText();

        }
    }

    protected void rblTipoBusActas_SelectedIndexChanged(object sender, EventArgs e)
    {
        btnGenerarFirma.Enabled = false;
        btnImprimirPDFActa.Enabled = false;
        lblCodActaBusca.Text = "";


        grdListaCreditoActa.DataSource = null;
        grdListaCreditoActa.DataBind();
        
        grdActasCab.DataSource = null;
        grdActasCab.DataBind();
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        divCodActaBusca.Visible = false;
        divBusquedaFechas.Visible = false;

        txtCodigoActaBusca.Text = "";

        txtFechaIniBusca.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinBusca.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        if (rblTipoBusqueda.SelectedValue == "FEC")
            divBusquedaFechas.Visible = true;

        if (rblTipoBusqueda.SelectedValue == "ACT")
            divCodActaBusca.Visible = true;
    }

    protected void btnBuscarActas_Click(object sender, EventArgs e)
    {
        string mensajeError, etiqueta;

        DataSet ds = new DataSet();

        busquedaActasCreditos(rblTipoBusqueda.SelectedValue, txtFechaIniBusca.Text, txtFechaFinBusca.Text, txtCodigoActaBusca.Text.Length == 0 ? "0" : txtCodigoActaBusca.Text, FIRMA, rblTipoBusActas.SelectedValue, out ds, out mensajeError, out etiqueta);
        if (mensajeError.Length == 0)
        {
            grdActasCab.DataSource = ds.Tables[0];
            grdActasCab.DataBind();

            if (ds.Tables[0].Rows.Count != 0)
            {
                btnGenerarFirma.Enabled = false;
                if (rblTipoBusActas.SelectedValue == "N")
                    btnGenerarFirma.Enabled = true;
            }
        }
        else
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

    protected void btnGenerarFirma_Click(object sender, EventArgs e)
    {
        string mensajeError, etiqueta;

        if (lblCodActaBusca.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el código del acta, por favor revise la información.");
            return;
        }

        generaFirmaActa(lblCodActaBusca.Text, out mensajeError, out etiqueta);
        if (mensajeError.Length == 0)
        {
            OKMessageBox1.ShowMessage("El documento se firmo correctamente.");
            btnFirmarActa.Enabled = false;
            lblExisteFirmaBusca.Text = "1";
        }
        else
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

    protected void btnImprimirPDFActa_Click(object sender, EventArgs e)
    {
        string nombreArchivo, ruta, mensajeError, etiqueta, rutaDocFirma, nombreActa;

        if (lblExisteFirmaBusca.Text == "0")
        {
            ImprimirActas(lblCodActaBusca.Text, "S", out nombreArchivo, out ruta, out mensajeError, out etiqueta);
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
            if (lblCodActaBusca.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado ningun registro para la impresión.");
                return;
            }

            recuperaDocumentos(lblCodActaBusca.Text, out rutaDocFirma, out nombreActa, out mensajeError, out etiqueta);
            if (mensajeError.Length == 0)
            {
                if (Directory.Exists(rutaDocFirma))
                {
                    Directory.Delete(rutaDocFirma, true);
                }

                string path = rutaDocFirma;
                WebClient client = new WebClient();
                Byte[] buffer = client.DownloadData(path);
                if (buffer != null)
                {
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("Content-Disposition", "attachment;filename=" + path);
                    Response.TransmitFile(path);
                    Response.Flush();
                    Response.End();
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(mensajeError, etiqueta);
            }
        }
    }

    protected void grdActasCab_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "detalle")
        {
            DataSet ds = null;
            string mensajeError, etiqueta;

            try
            {
                for (int i = 0; i < grdActasCab.Rows.Count; i++)
                    grdActasCab.Rows[i].BackColor = System.Drawing.Color.White;


                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdActasCab.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodActaBusca.Text = ((Label)grdActasCab.Rows[rowNum].FindControl("lblCodigoActaGRDCAB")).Text;
                lblCodActaGerBusca.Text = ((Label)grdActasCab.Rows[rowNum].FindControl("lblCodigoActaGRDCAB")).Text;
                lblExisteFirmaBusca.Text = ((Label)grdActasCab.Rows[rowNum].FindControl("lblExisteFirmaGRDCAB")).Text;

                busquedaActasCreditos("DET", "01/01/1900", "01/01/1900", lblCodActaBusca.Text, "", "", out ds, out mensajeError, out etiqueta);
                if (mensajeError.Length == 0)
                {
                    btnImprimirPDFActa.Enabled = true;
                    grdListaCreditoActa.DataSource = ds.Tables[0];
                    grdListaCreditoActa.DataBind();
                }
                else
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
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLE");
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