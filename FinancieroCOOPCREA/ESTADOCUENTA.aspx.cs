using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using System.Web;
using System.Web.Services;
using System.Text;
using Neodynamic.SDK.Web;
using System.Collections.Specialized;
using System.IO;

using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.xml;
using iTextSharp.text.html.simpleparser;
using System.Diagnostics;
using System.ComponentModel;
using System.Text;
using System.Configuration;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Xml;
using System.Net;
using System.Data.SqlClient;
using System.Net;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "C9_F_CAJ07_EC";
    protected void Page_Load(object sender, EventArgs e)
    {
        preparaImpresionNeo();

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            cmdVerDetalleCheques.Enabled = false;
            cmdVerDetalleBloqueo.Enabled = false;
            cmdImprime.Enabled = false;
            cmdEstCuePdf.Enabled = false;
            btnProcesar.Enabled = false;

            Button1.Style.Add("display", "none");
            Panel2.Style.Add("display", "none");
            Panel3.Style.Add("display", "none");
            txtFechaInicio.Attributes.Add("readonly", "readonly");
            txtFechaFinal.Attributes.Add("readonly", "readonly");

            DataSet dt1 = (new clsInformacion(objGen)).CargarMoneda(objUse.SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                cmbMoneda.DataTextField = "descripcion_moneda";
                cmbMoneda.DataValueField = "codigo_moneda";
                cmbMoneda.DataSource = dt1.Tables[0];
                cmbMoneda.DataBind();
                cmbMoneda_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: CARGAR MONEDA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: MONEDA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            DataSet dt = (new clsInformacion(objGen)).CargarProducto_estcue(objUse.SCodigoUser, txtMoneda.Text, "1", objUse.SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                cmbProducto.DataTextField = "descripcion";
                cmbProducto.DataValueField = "codigo_producto";
                cmbProducto.DataSource = dt.Tables[0];
                cmbProducto.DataBind();

                cmbProducto_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: CARGAR PRODUCTO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: PRODUCTO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            txtMoneda.Focus();

            txtDisponible.Attributes.Add("style", "TEXT-ALIGN: right");
            txtBloqueado.Attributes.Add("style", "TEXT-ALIGN: right");
            txtSaldoTotal.Attributes.Add("style", "TEXT-ALIGN: right");
            txtTotalInicial.Attributes.Add("style", "TEXT-ALIGN: right");

            txtNumeroCuenta.Text = Request.QueryString["codSocio"];

            if (txtNumeroCuenta.Text.Trim().Length != 0)
                Button1_Click(null, null);
 
        }

        /*/////////////////////////////////////////////////////////////////////////////////////
 //////////////////////////////CODIGO AGREGADO//////////////////////////////////////////////////////*/
        lblCU.Text = Request.QueryString["valor3"];
        if (Page.Request.QueryString["valor3"] != null && !Page.IsPostBack)
        {
            txtProducto.Text = Request.QueryString["valor1"];
            txtNumeroCuenta.Text = Request.QueryString["valor2"];
            txtCodigoSocio.Text = Request.QueryString["valor4"];
            if (Page.Request.QueryString["valor3"] == "1")
            {
                btnRegEstEcono.Text = "Reg.Est.Economico";
            }
            else
            {
                btnRegEstEcono.Text = "Reg.Cambio Sucursal";
            }
            btnRegEstEcono.Visible = true;
            try
            {
                cmbProducto.SelectedValue = txtProducto.Text;
            }
            catch
            {
                cmbProducto.SelectedIndex = 0;
                txtProducto_TextChanged(null, null);
            }
            CargarDatos();

        }
        /*//////////////////////////////////////////////////////////////////////////////////
         ////////////////////////////////////////////////////////////////////////////////////
         ///////////////////////////////////////////////////////////////////////////////////*/
       
        
    }

    /*/////////////////////////////////////////////////////////////////////////////////////
 //////////////////////////////CODIGO PARA CARGAR LOS DATOS///////////////////////////////
     /////////////////////////////////////////////////////////////////////////////////////*/

   private void CargarDatos()
    {
        string sMensajes, sMensajesSocio = "", sMensajeActDat = "";

        Panel2.Style.Add("display", "none");
        Panel3.Style.Add("display", "none");
        txtNumeroCuenta.Style.Add("display", "none");
        btnBuscaCuenta.Style.Add("display", "none");
        DataSet dt = (new clsEstadoCuenta((objGeneral)Session["servidor"])).CargarDatosSocios(((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text, 
                                                                                              "1", txtProducto.Text, txtNumeroCuenta.Text, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                              ((objUsario)Session["usuarios"]).SNombreMaquina,out sMensajes, out sError);

        #region Validar formulario Actualizacion de datos 

        string sEstaActulizaForm = "";

        ValidaActualizacionFormulario(dt.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString(), out sEstaActulizaForm);
        ValidaActualizacionCampos(dt.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString(), out sMensajeActDat);

        if (Convert.ToDecimal(sEstaActulizaForm) > 0 || sMensajeActDat.Length > 0)
        {
            OKMessageBox1.ShowMessage(" LA PERSONA DEBE ACTUALIZAR SU INFORMACIÓN. " + "<br>" + sMensajeActDat.Replace("||", "<br>"));
            limpiarCampos();
            return;
        }

        #endregion

        try
        {
            if (sError.Length == 0)
            {
                txtNombreCuenta.Text = dt.Tables[0].Rows[0]["CUEN_NOMBRE"].ToString();
                txtCodigoSucursal.Text = dt.Tables[0].Rows[0]["CODIGO_SUCURSAL"].ToString();
                txtNombreSucursal.Text = dt.Tables[0].Rows[0]["DESC_SUCURSAL"].ToString();
                txtCodigoAgencia.Text = dt.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString();
                txtNombreAgencia.Text = dt.Tables[0].Rows[0]["DESC_AGENCIA"].ToString();
                lblCanal.Text = dt.Tables[0].Rows[0]["DESCRIPCION_CANAL"].ToString();

                try
                {
                    txtFechaInicio_CalendarExtender.SelectedDate = Convert.ToDateTime(dt.Tables[0].Rows[0]["FECHA_INICIAL"].ToString());
                }
                catch { }

                txtFechaFinal_CalendarExtender.SelectedDate = Convert.ToDateTime(dt.Tables[0].Rows[0]["FECHA_FINAL"].ToString());
                txtCodigoSocio.Text = dt.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString();
                txtNombreSocio.Text = dt.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString();
                txtCedulaSocio.Text = dt.Tables[0].Rows[0]["IDENTIFICACION_SOCIO"].ToString();
                txtNombreCuenta1.Text = dt.Tables[0].Rows[0]["CUEN_NOMBRE"].ToString();
                txtCedulaBeneficiario.Text = dt.Tables[0].Rows[0]["CUEN_CEDULA_BENE"].ToString();
                txtNombreBeneficiario.Text = dt.Tables[0].Rows[0]["CUEN_NOMBRE_BENE"].ToString();
                txtNumLibreta.Text = dt.Tables[0].Rows[0]["CUEN_NUMERO_LIBRETA"].ToString();
                txtCodigoEstado.Text = dt.Tables[0].Rows[0]["CODIGO_ESTADO"].ToString();
                txtNombreEstado.Text = dt.Tables[0].Rows[0]["DESC_ESTCTA"].ToString();
                txtDisponible.Text = r.solo(dt.Tables[0].Rows[0]["SALDO_DISPONIBLE"].ToString(), ".");
                txtBloqueado.Text = r.solo(dt.Tables[0].Rows[0]["SALDO_BLOQUEADO"].ToString(), ".");
                txtSaldoTotal.Text = r.solo(dt.Tables[0].Rows[0]["SALDO_TOTAL"].ToString(), ".");
                txtTotalInicial.Text = "";

                cmdVerDetalleCheques.Enabled = true;
                cmdVerDetalleBloqueo.Enabled = true;
                cmdImprime.Enabled = true;
                cmdEstCuePdf.Enabled = true;
                btnProcesar.Enabled = true;

                if (dt.Tables[0].Rows[0]["CANAL"].ToString() == "T")
                {
                    divCanal.Attributes.Add("style", "background-color: #b6f75d");
                    cmdImprime.Enabled = true;
                    cmdEstCuePdf.Enabled = true;
                }
                else
                {
                    divCanal.Attributes.Add("style", "background-color:#f7e55d");
                    cmdImprime.Enabled = true;
                    cmdEstCuePdf.Enabled = true;
                }

                if (sMensajes.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajes, "MENSAJERIA");
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: DATOS SOCIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: DATOS SOCIOS");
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
            txtNombreCuenta.Text = "";
            txtCodigoSucursal.Text = "";
            txtNombreSucursal.Text = "";
            txtCodigoAgencia.Text = "";
            txtNombreAgencia.Text = "";
            txtFechaInicio_CalendarExtender.SelectedDate = System.DateTime.Today;
            txtFechaFinal_CalendarExtender.SelectedDate = DateTime.Today;
            txtCodigoSocio.Text = "";
            txtNombreSocio.Text = "";
            txtCedulaSocio.Text = "";
            txtNombreCuenta1.Text = "";
            txtCedulaBeneficiario.Text = "";
            txtNombreBeneficiario.Text = "";
            txtNumLibreta.Text = "";
            txtCodigoEstado.Text = "";
            txtNombreEstado.Text = "";
            txtDisponible.Text = "";
            txtBloqueado.Text = "";
            txtSaldoTotal.Text = "";
            txtTotalInicial.Text = "";

            cmdVerDetalleCheques.Enabled = false;
            cmdVerDetalleBloqueo.Enabled = false;
            cmdImprime.Enabled = false;
            btnProcesar.Enabled = false;

            OKMessageBox1.ShowMessage("" + ex.Message + "<br>" + sMensajes, "Exception : MENSAJERIA");

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: DATOS SOCIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                /*OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: DATOS SOCIOS");
                return;*/
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
        txtNumeroCuenta.Style.Add("display", "");
        btnBuscaCuenta.Style.Add("display", "");
    }
    
    private void limpiarCampos()
    {
        txtNumeroCuenta.Text = "";
        txtNombreCuenta.Text = "";
        txtCodigoSucursal.Text = "";
        txtNombreSucursal.Text = "";
        txtCodigoAgencia.Text = "";
        txtNombreAgencia.Text = "";
        txtFechaInicio_CalendarExtender.SelectedDate = System.DateTime.Today;
        txtFechaFinal_CalendarExtender.SelectedDate = DateTime.Today;
        txtCodigoSocio.Text = "";
        txtNombreSocio.Text = "";
        txtCedulaSocio.Text = "";
        txtNombreCuenta1.Text = "";
        txtCedulaBeneficiario.Text = "";
        txtNombreBeneficiario.Text = "";
        txtNumLibreta.Text = "";
        txtCodigoEstado.Text = "";
        txtNombreEstado.Text = "";
        txtDisponible.Text = "";
        txtBloqueado.Text = "";
        txtSaldoTotal.Text = "";
        txtTotalInicial.Text = "";

        cmdVerDetalleCheques.Enabled = false;
        cmdVerDetalleBloqueo.Enabled = false;
        cmdImprime.Enabled = false;
        btnProcesar.Enabled = false;
        txtNumeroCuenta.Style.Add("display", "");
        btnBuscaCuenta.Style.Add("display", "");
    }    

   /*//////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////*/   
    protected void cmbMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtMoneda.Text = cmbMoneda.SelectedValue;
    }
    protected void txtMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbMoneda.SelectedValue = txtMoneda.Text;
        }
        catch
        {
            cmbMoneda.SelectedIndex = 0;
            txtMoneda_TextChanged(null, null);
        }
    }
    protected void cmbProducto_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtProducto.Text = cmbProducto.SelectedValue;
    }
    protected void txtProducto_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbProducto.SelectedValue = txtProducto.Text;
        }
        catch
        {
            cmbProducto.SelectedIndex = 0;
            txtProducto_TextChanged(null, null);
        }
    }

    r2d2 r = new r2d2();

    protected void Button1_Click(object sender, EventArgs e)
    {
        CargarDatos();
       
    }

    [System.Web.Services.WebMethodAttribute(),
    System.Web.Script.Services.ScriptMethodAttribute()]
    public static string GetDynamicContent(string contextKey)
    {
        StringBuilder sTemp = new StringBuilder();
        int iInicio = 0;
        int iPos = contextKey.IndexOf("$");
        string sFechaSistema = contextKey.Substring(iInicio, iPos);
        iInicio = iPos;
        iPos = contextKey.IndexOf("$", iPos + 1);
        string sUsuario = contextKey.Substring(iInicio + 1, iPos - iInicio - 1);
        iInicio = iPos;
        iPos = contextKey.IndexOf("$", iPos + 1);
        string sTerminal = contextKey.Substring(iInicio + 1, iPos - iInicio - 1);
        iInicio = iPos;
        iPos = contextKey.IndexOf("$", iPos + 1);
        string sAgencia = contextKey.Substring(iInicio + 1, iPos - iInicio - 1);
        sTemp.Append("<table>");
        sTemp.Append("<tbody align='left'>");
        sTemp.Append("<tr><td rowspan='2'>&nbsp;&nbsp;</td><td><b>Fecha Sistema: </b>" + sFechaSistema + "</td><td rowspan='2'>&nbsp;&nbsp;</td></tr>");
        sTemp.Append("<tr><td><b>Usuario: </b>" + sUsuario + "</td></tr>");
        sTemp.Append("<tr><td rowspan='2'>&nbsp;&nbsp;</td><td><b>Terminal: </b>" + sTerminal + "</td><td rowspan='2'>&nbsp;&nbsp;</td></tr>");
        sTemp.Append("<tr><td><b>Agencia: </b>" + sAgencia + "</td></tr>");
        sTemp.Append("</tbody>");
        sTemp.Append("</table>");
        return sTemp.ToString();
    }

    [System.Web.Services.WebMethodAttribute(),
    System.Web.Script.Services.ScriptMethodAttribute()]
    public static string GetDynamicContentTarjeta(string contextKey)
    {
        StringBuilder sTemp = new StringBuilder();
        int iInicio = 0;
        int iPos = contextKey.IndexOf("$");
        string sReferencia = contextKey.Substring(iInicio, iPos);
        iInicio = iPos;
        iPos = contextKey.IndexOf("$", iPos + 1);
        string sEstablecimiento = contextKey.Substring(iInicio + 1, iPos - iInicio - 1);
        sTemp.Append("<table>");
        sTemp.Append("<tbody align='left'>");
        sTemp.Append("<tr><td colspan='2'>&nbsp;&nbsp;<b>Datos Tarjeta</b></td></tr>");
        sTemp.Append("<tr><td rowspan='2'>&nbsp;&nbsp;</td><td><b>Referencia: </b>" + sReferencia + "</td><td rowspan='2'>&nbsp;&nbsp;</td></tr>");
        sTemp.Append("<tr><td><b>Establecimiento: </b>" + sEstablecimiento + "</td></tr>");        
        sTemp.Append("</tbody>");
        sTemp.Append("</table>");
        return sTemp.ToString();
    }

    protected void dtLstTransaccion_ItemDataBound(object sender, DataListItemEventArgs e)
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

            // Lupa tarjetas
            AjaxControlToolkit.PopupControlExtender pcedt = (AjaxControlToolkit.PopupControlExtender)e.Item.FindControl("PopupTarjeta");
            string behaviorIDt = "pcet" + e.Item.ItemIndex;
            pcedt.BehaviorID = behaviorIDt;
            System.Web.UI.WebControls.Image it = (System.Web.UI.WebControls.Image)e.Item.FindControl("ImageButtonDetTarjeta");
            string OnMouseOverScriptT = String.Format("$find('{0}').showPopup();", behaviorIDt);
            string OnMouseOutScriptT = String.Format("$find('{0}').hidePopup();", behaviorIDt);
            it.Attributes.Add("onmouseover", OnMouseOverScriptT);
            it.Attributes.Add("onmouseout", OnMouseOutScriptT);
        }
    }
    protected void cmdVerDetalleCheques_Click(object sender, EventArgs e)
    {
        optPendientes.Checked = true;
        optPendientes_CheckedChanged(null, null);
    }
    protected void optPendientes_CheckedChanged(object sender, EventArgs e)
    {
        string sTotal;
        DataSet dt = (new clsEstadoCuenta((objGeneral)Session["servidor"])).CargarDatosCheques( ((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text,
                                                "1", txtProducto.Text,txtNumeroCuenta.Text,"P", out sTotal, out sError);
        grdDetalleCheques.DataSource = dt.Tables[0];
        grdDetalleCheques.DataBind();
        lblTotalDetCheq.Text = sTotal;
        ModalPopupExtender2.Show();
    }
    protected void optTodos_CheckedChanged(object sender, EventArgs e)
    {
        string sTotal;
        DataSet dt = (new clsEstadoCuenta((objGeneral)Session["servidor"])).CargarDatosCheques(((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text,
                                                "1", txtProducto.Text, txtNumeroCuenta.Text, "T", out sTotal, out sError);
        grdDetalleCheques.DataSource = dt.Tables[0];
        grdDetalleCheques.DataBind();
        lblTotalDetCheq.Text = sTotal;
        ModalPopupExtender2.Show();
    }
    protected void optEfectivizados_CheckedChanged(object sender, EventArgs e)
    {
        string sTotal;
        DataSet dt = (new clsEstadoCuenta((objGeneral)Session["servidor"])).CargarDatosCheques(((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text,
                                                "1", txtProducto.Text, txtNumeroCuenta.Text, "E", out sTotal, out sError);
        grdDetalleCheques.DataSource = dt.Tables[0];
        grdDetalleCheques.DataBind();
        lblTotalDetCheq.Text = sTotal;
        ModalPopupExtender2.Show();
    }
    protected void cmdVerDetalleBloqueo_Click(object sender, EventArgs e)
    {
        string sTotal;
        txtFechaInicio_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaInicio.Text);
        DataSet dt = (new clsEstadoCuenta((objGeneral)Session["servidor"])).CargarDatosBloqueos(txtNumeroCuenta.Text,
                    txtProducto.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text, "1",
                    txtFechaFinal_CalendarExtender.SelectedDate.Value.ToString(clsVariables.SFormatoFecha), out sTotal,
                    out sError);
        grdBloqueos.DataSource = dt.Tables[0];
        grdBloqueos.DataBind();
        lblValorBloqueo.Text = sTotal;
        ModalPopupExtender3.Show();
    }

    //******************************************************************************

    private void preparaImpresionNeo()
    {

        if (WebClientPrint.ProcessPrintJob(Request))
        {

            //agregarTexto();

            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);

            //full path of the txt file to be printed



            string sIP = Request["id"]; //  Request.UserHostAddress;
            string txtFilePath = @"c:\tmpo\EstCta_" + sIP + ".txt";

            //create a temp file name for our txt file...
            string fileName = Guid.NewGuid().ToString("N") + System.IO.Path.GetExtension(txtFilePath);



            //Create a PrintFile object with the txt file
            PrintFile file = new PrintFile(txtFilePath, fileName);
            //Create a ClientPrintJob and send it back to the client!  


            ClientPrintJob cpj = new ClientPrintJob();
            //set file to print...

            cpj.BinaryPrinterCommands = System.IO.File.ReadAllBytes(txtFilePath);

            //cpj.PrintFile = file;

            //set client printer...
            if (useDefaultPrinter || printerName == "null")
                cpj.ClientPrinter = new DefaultPrinter();
            else
                cpj.ClientPrinter = new InstalledPrinter(printerName);
            //send it...
            cpj.SendToClient(Response);

        }
    }

    private void agregarTexto(List<string> L, bool q)
    {
        r2d2 r = new r2d2();

        string sIP = Guid.NewGuid().ToString();// Request.UserHostAddress;
        string fic = @"c:\tmpo\EstCta_" + sIP + ".txt";

        try
        {
            System.IO.File.Delete(fic);
        }
        catch { }

        string texto = "";

        System.IO.StreamWriter sw = new System.IO.StreamWriter(fic, true);
        for (int i = 0; i < L.Count; i++)
        {
            texto = L[i];
            sw.WriteLine(texto);
        }

        sw.Close();

        if (q)
        {
            //ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val() + '&id=" + sIP + "');</script>", false);
        }
        else
        {
            try
            {
                Response.ContentType = "text/plain";
                //fic = "temp/" + "rtrn_" + sIP + ".txt";
                //Response.Redirect(fic);
                FileInfo file = new FileInfo(fic); // full file path on disk
                Response.ClearContent(); // neded to clear previous (if any) written content
                Response.AddHeader("Content-Disposition",
                    "attachment; filename=" + file.Name);
                Response.AddHeader("Content-Length", file.Length.ToString());

                Response.TransmitFile(file.FullName);
                Response.End();

            }
            catch { }
        }
    }


    //private void agregarTexto(List<string> L)
    //{
    //    string sIP = Request.UserHostAddress;
    //    string fic = @"c:\tmpo\estc_" + sIP + ".txt";

    //    try
    //    {
    //        System.IO.File.Delete(fic);
    //    }
    //    catch { }

    //    string texto = "";



    //    System.IO.StreamWriter sw = new System.IO.StreamWriter(fic, true);
    //    for (int i = 0; i < L.Count; i++)
    //    {
    //        texto = L[i];
    //        sw.WriteLine(texto);
    //    }
    //    sw.Close();

    //    ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);

    //}

    private string chr(int n)
    {
        char character = (char)n;
        string text = character.ToString();
        return text;
    }


    protected void cmdImprime_Click(object sender, EventArgs e)
    {//lógica de impresión
        //objUsario obj = (objUsario)Session["usuarios"];
        //r2d2 r2d2 = new r2d2();
        ////EstadoCuentas?parametros={impresora=^Producto=1^Cuenta=1^FechaIni=12/01/2012^FechaFin=12/01/2013}

        //string sParametros = "{impresora=" + obj.SImpresora + "^Producto=" + txtProducto.Text + "^Cuenta=" + txtNumeroCuenta.Text + "^FechaIni=" +
        //    Convert.ToDateTime(txtFechaInicio.Text).ToShortDateString() + "^FechaFin=" + Convert.ToDateTime(txtFechaFinal.Text).ToShortDateString() + "}";

        //ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:ImpReporte('http://" + r2d2.c3p0() + "/WebReport/EstadoCuentas?parametros=" + sParametros + "');</script>", false);               
        

        try
        {
           
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            int pagn = 1;
           
            string s;
            List<string> L = new List<string>();
            clsTexto t = new clsTexto();
            DataTable dt = (DataTable)ViewState["transacciones"];

            if (dt.Rows.Count == 0)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + "No se han encontrado transacciones " + "');", true);
                return;
            }

            for (int i = 0; i < dt.Rows.Count; i++)//for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (i == 0 || i == 50 || i == 100 || i == 150 || i == 200 || i == 250)
                {
                    if (i != 0)
                    {
                        s = "";
                        L.Add(s);

                        s = @"" + chr(27) + @"" + chr(64);
                        L.Add(s);
                        s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
                        L.Add(s);
                    }

                    s = @"" + chr(27) + @"" + "c0" + @"" + chr(4);
                    L.Add(s);
                    s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);
                    L.Add(s);

                    s = ("                                                                                              pagina: " + pagn.ToString());
                    L.Add(s);
                    pagn++;

                    s = ("          " + txtNombreCuenta.Text);
                    L.Add(s);

                    s = ("Socios: " + txtCodigoSocio.Text + "  " + txtNombreSocio.Text + "     " + "Cuenta: " + txtNumeroCuenta.Text);
                    L.Add(s);

                    s = "Fecha desde: " + txtFechaInicio.Text + "      Fecha hasta: " + txtFechaFinal.Text;
                    L.Add(s);

                    s = "Saldo Disponible: " + txtDisponible.Text + "     Saldo Bloqueado: " + txtBloqueado.Text + "     Saldo Total: " + txtSaldoTotal.Text;
                    L.Add(s);

                    s = "Fecha Impresion: " + System.DateTime.Now.ToLongDateString();
                    L.Add(s);

                    s = "============================================================================================================================";
                    L.Add(s);

                    s = "                                  INGRESO             EGRESO";
                    L.Add(s);
                    s = t.igualaDer("Ord.", 7) + t.igualaDer("Fecha", 14) + t.igualaDer("Abreviado", 11) + t.igualaDer("Efectivo", 10) + t.igualaDer("Cheques", 10) +
                        t.igualaDer("Efectivo", 10) + t.igualaDer("Cheques", 10) + t.igualaDer("Total", 10) + t.igualaDer("Saldo", 10) + "Descripcion";
                    L.Add(s);
                    s = "============================================================================================================================";
                    L.Add(s);
                }

                s = t.igualaDer((i + 1).ToString(), 7) + t.igualaDer(dt.Rows[i]["FECHA_TRANSA"].ToString(), 14) + t.igualaDer(dt.Rows[i]["ABREVIADO"].ToString(), 11) + t.igualaDer(dt.Rows[i]["EFECTIVO_INGRESO"].ToString(), 10) + t.igualaDer(dt.Rows[i]["CHEQUE_INGRESO"].ToString(), 10) +
                 t.igualaDer(dt.Rows[i]["EFECTIVO_EGRESO"].ToString(), 10) + t.igualaDer(dt.Rows[i]["CHEQUE_EGRESO"].ToString(), 10) + t.igualaDer(dt.Rows[i]["TOTAL"].ToString(), 10) + t.igualaDer(dt.Rows[i]["SALDO"].ToString(), 10) + t.igualaDer(dt.Rows[i]["OBSERVACIONES"].ToString(), 30);
                                
                L.Add(s);
            }
            //t.saltopagina();

            s = @"" + chr(27) + @"" + chr(64);
            L.Add(s);
            s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
            L.Add(s);

            //agregarTexto(L);
            agregarTexto(L,chkImpD.Checked);
            
        }
        catch(Exception ex)
        {
            //ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + "Error: " +ex.Message + "');", true);
              ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + ex.Message + "');", true);

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: IMPRESION DIRECTA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: DATOS SOCIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }


    }

    /*/////////////////////////////////////////////////////////////////////////////////////////////////////
     /////////////////////////////////PERMITE REGRESAR AL ESTADO ECOCNOMICO///////////////////////////////
     ////////////////////////////////////////////////////////////////////////////////////////////////////*/
    protected void btnRegEstEcono_Click(object sender, EventArgs e)
    {
        if (lblCU.Text == "1")
        {
            Response.Redirect("estadoEconomico.aspx?valor1=" + lblCU.Text + "&valor2=" + txtCodigoSocio.Text);
        }
        else
        {
            Response.Redirect("CambioSucursal.aspx?valor1=" + lblCU.Text + "&valor2=" + txtCodigoSocio.Text);
        }
    }
    /*////////////////////////////////////////////////////////////////////////////////////////////////////
    ////////////////////////////////////////////////////////////////////////////////////////////////////*/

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
                PdfPTable HeaderTable = new PdfPTable(2);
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
                HeaderTable.WriteSelectedRows(0, -1, pageSize.GetLeft(40), pageSize.GetTop(50), cb);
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
            /*Rectangle page = Doc.PageSize;
            // Step 2 - create two column table;
            PdfPTable head = new PdfPTable(1);
            head.TotalWidth = page.Width / 8;

            // add header image; PdfPCell() overload sizes image to fit cell
            //PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(@"C:\vimasistem\COOP_CREA_NET\financiero\imagenes\CreaLogo.png"), true); 
            PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(@"C:\server\financiero\imagenes\CreaLogo.png"), true);
            imghead.HorizontalAlignment = Element.ALIGN_RIGHT;
            imghead.Border = Rectangle.NO_BORDER;
            head.AddCell(imghead);

            head.WriteSelectedRows(0, -1, page.Width / 8, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);*/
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
 
    protected void cmdEstCuePdf_Click(object sender, EventArgs e)
    {
        try
        {
            clsTexto t = new clsTexto();
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\EstCuen_" + DateTime.Now.Ticks + ".pdf";

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(30.0f, 30.0f, 10.0f, 30f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            writer.PageEvent = new PDFFooter();

            Doc.Open();

            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 8, Font.BOLDITALIC);
            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);

            PdfPTable tTitulos = new PdfPTable(4);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tTitulos.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            //tcab.TotalWidth = page.Width - 120;                 //Le damos el tamaño de la tabla
            // tcab.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tTitulos.HorizontalAlignment = 0;
            float[] widthstTitulos = new float[] { .08f, .2f, .1f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tTitulos.SetWidths(widthstTitulos);                            //Agregamos los anchos a nuestra tabla
            tTitulos.SpacingBefore = 5f;
            tTitulos.SpacingAfter = 5f;

            //table = new PdfPTable(1);


            PdfPTable tcab = new PdfPTable(4);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tcab.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            //tcab.TotalWidth = page.Width - 120;                 //Le damos el tamaño de la tabla
           // tcab.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tcab.HorizontalAlignment = 0;
            float[] widthstcab = new float[] { .08f, .2f, .1f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tcab.SetWidths(widthstcab);                            //Agregamos los anchos a nuestra tabla
            tcab.SpacingBefore = 05f;
            //tfinf.SpacingAfter = 30f;

            PdfPTable tcab1 = new PdfPTable(6);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tcab1.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            //tcab.TotalWidth = page.Width - 120;                 //Le damos el tamaño de la tabla
            // tcab.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tcab1.HorizontalAlignment = 0;
            float[] widthstcab1 = new float[] { .08f, .08f, .08f, .08f, .08f, .08f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tcab1.SetWidths(widthstcab1);                            //Agregamos los anchos a nuestra tabla
            tcab1.SpacingBefore = 05f;
            tcab1.SpacingAfter = 03f;
            

            PdfPTable tCabCal = new PdfPTable(9);
            tCabCal.WidthPercentage = 100;
            tCabCal.TotalWidth = page.Width - 90;
         //   tCabCal.LockedWidth = true;
            tCabCal.HorizontalAlignment = 0;
            float[] widths = new float[] { .05f, .08f, .1f, .1f, .3f, .1f, .09f, .1f, .3f };
            tCabCal.SetWidths(widths);

            PdfPTable tDetCal = new PdfPTable(9);
            tDetCal.WidthPercentage = 100;
            tDetCal.TotalWidth = page.Width - 90;
          //  tDetCal.LockedWidth = true;
            tDetCal.HorizontalAlignment = 0;
            float[] widthstDetCal = new float[] { .05f, .08f, .1f, .1f, .3f, .1f, .09f, .1f, .3f };
            tDetCal.SetWidths(widthstDetCal);
            tDetCal.SpacingBefore = 1f;

            PdfPTable ttotales = new PdfPTable(7);
            ttotales.WidthPercentage = 100;
            ttotales.TotalWidth = page.Width - 90;
          //  ttotales.LockedWidth = true;
            ttotales.HorizontalAlignment = 0;
            float[] widthsttotales = new float[] { .05f, .08f, .1f, .3f, .1f, .09f, .1f };
            ttotales.SetWidths(widthsttotales);
            tDetCal.SpacingAfter = 10f;
            tDetCal.SpacingBefore = 10f;

            PdfPTable tpie = new PdfPTable(3);
            tpie.WidthPercentage = 100;
            tpie.TotalWidth = page.Width - 120;
            tpie.LockedWidth = true;
            tpie.HorizontalAlignment = 0;
            float[] widthstpie = new float[] { .2f, .3f, .1f };
            tpie.SetWidths(widthstpie);
            tpie.SpacingBefore = 10f;
            //tfinf.SpacingAfter = 30f;



            PdfPTable tRecuadro = new PdfPTable(2);
            tRecuadro.WidthPercentage = 100;
            tRecuadro.TotalWidth = page.Width - 90;
            float[] widthstRecuadro = new float[] { .4f, .1f };
            tRecuadro.SetWidths(widthstRecuadro);

            PdfPTable tRecuadro1 = new PdfPTable(2);
            tRecuadro1.WidthPercentage = 100;
            tRecuadro1.TotalWidth = page.Width - 90;
            float[] widthstRecuadro1 = new float[] { .4f, .1f };
            tRecuadro1.SetWidths(widthstRecuadro1);

            #region CABECERA LOGOS
            PdfPTable tTit1 = new PdfPTable(2);
            tTit1.WidthPercentage = 80;
            tTit1.TotalWidth = page.Width - 90;
            tTit1.LockedWidth = true;
            tTit1.HorizontalAlignment = 1;
            float[] widthstTit1 = new float[] { .6f, .3f };
            tTit1.SetWidths(widthstTit1);

            PdfPTable tRecuadro2 = new PdfPTable(1);
            tRecuadro2.WidthPercentage = 100;
            tRecuadro2.TotalWidth = page.Width - 90;
            float[] widthstRecuadro2 = new float[] { .10f };
            tRecuadro2.SetWidths(widthstRecuadro2);
            tRecuadro2.SpacingAfter = 3;
            tRecuadro2.SpacingBefore = 3;

            iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\CreaLogo.png");
            imagen.BorderWidth = 0.0f;
            imagen.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
            float percentage = 0.1f;
            percentage = 100 / imagen.Width;
            imagen.ScalePercent(percentage * 100);
            //imagen.ScaleAbsolute(150, 70);
            imagen.ScaleAbsolute(100, 60f);

            iTextSharp.text.Image imagen2;

            imagen2 = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\logoCosede.png");
            imagen2.BorderWidth = 0.0f;
            imagen2.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
            float percentage2 = 0.1f;
            percentage2 = 100 / imagen2.Width;
            imagen2.ScalePercent(percentage2 * 100);
            imagen2.ScaleAbsolute(150f, 60f);
            //imagen2.ScaleAbsolute(180, 50f);

            PdfPCell cTA1 = new PdfPCell((imagen));
            cTA1.HorizontalAlignment = Element.ALIGN_LEFT;
            cTA1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tTit1.AddCell(cTA1);

            PdfPCell cTA2 = new PdfPCell((imagen2));
            cTA2.HorizontalAlignment = Element.ALIGN_RIGHT;
            cTA2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tTit1.AddCell(cTA2);

            PdfPCell celdaVacia0 = new PdfPCell((tTit1));
            celdaVacia0.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdaVacia0.HorizontalAlignment = Element.ALIGN_CENTER;
            celdaVacia0.BorderWidth = 1f;
            celdaVacia0.Padding = 1;
            celdaVacia0.PaddingTop = 1;
            celdaVacia0.HorizontalAlignment = Element.ALIGN_CENTER;
            tRecuadro2.AddCell(celdaVacia0);

            Doc.Add(tRecuadro2);
            #endregion

            /////**************INICIO CABECERA******************************

            PdfPCell celd = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp, letravalorPat));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 4;

            PdfPCell celd1 = new PdfPCell(new Phrase("ESTADO DE CUENTA \n", letravalorPat));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_CENTER;
            celd1.Colspan = 4;

            PdfPCell celd1a = new PdfPCell(new Phrase("PRODUCTO: ", letravalorPat));
            celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1a.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd1b = new PdfPCell(new Phrase(cmbProducto.SelectedItem.ToString(), letravalorPat));
            celd1b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1b.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd1c = new PdfPCell(new Phrase("CUENTA: ", letravalorPat));
            celd1c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1c.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd1d = new PdfPCell(new Phrase(txtNumeroCuenta.Text, letravalorPat));
            celd1d.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1d.HorizontalAlignment = Element.ALIGN_LEFT;


            PdfPCell celd2 = new PdfPCell(new Phrase("Socio(a) : ", letravalor));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
            //celd2.Colspan = 3;

            PdfPCell celd3 = new PdfPCell(new Phrase(txtCodigoSocio.Text +" - " +txtNombreSocio.Text , letravalor));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_LEFT;
           // celd3.Colspan = 3;

            PdfPCell celd4 = new PdfPCell(new Phrase("C.I. / RUC: " , letravalor));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_LEFT;
           // celd4.Colspan = 3;

            PdfPCell celd5 = new PdfPCell(new Phrase(txtCedulaSocio.Text, letravalor));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_LEFT;
            //celd5.Colspan = 3;

            PdfPCell celd6 = new PdfPCell(new Phrase("Fecha desde: ", letravalor));
            celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd6.HorizontalAlignment = Element.ALIGN_LEFT;
            //celd2.Colspan = 3;

            PdfPCell celd7 = new PdfPCell(new Phrase(txtFechaInicio.Text, letravalor));
            celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd7.HorizontalAlignment = Element.ALIGN_LEFT;
            // celd3.Colspan = 3;

            PdfPCell celd8 = new PdfPCell(new Phrase("Fecha hasta: ", letravalor));
            celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd8.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell celd9 = new PdfPCell(new Phrase(txtFechaFinal.Text, letravalor));
            celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd9.HorizontalAlignment = Element.ALIGN_LEFT;
            //celd5.Colspan = 3;


            PdfPCell celd10 = new PdfPCell(new Phrase("Saldo Disponible: ", letravalor));
            celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd10.HorizontalAlignment = Element.ALIGN_LEFT;
            // celd4.Colspan = 3;

            PdfPCell celd11 = new PdfPCell(new Phrase(txtDisponible.Text, letravalor));
            celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd11.HorizontalAlignment = Element.ALIGN_LEFT;
            //celd5.Colspan = 3;

            PdfPCell celd12 = new PdfPCell(new Phrase("Saldo Bloqueado: ", letravalor));
            celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd12.HorizontalAlignment = Element.ALIGN_LEFT;
            //celd12.Colspan = 4;

            PdfPCell celd13 = new PdfPCell(new Phrase(txtBloqueado.Text, letravalor));
            celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd13.HorizontalAlignment = Element.ALIGN_LEFT;
            //celd13.Colspan = 1;

            PdfPCell celd14 = new PdfPCell(new Phrase("Saldo Total:" , letravalor));
            celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd14.HorizontalAlignment = Element.ALIGN_LEFT;
          //  celd14.Colspan = 4;

            PdfPCell celd14a = new PdfPCell(new Phrase( txtSaldoTotal.Text, letravalor));
            celd14a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd14a.HorizontalAlignment = Element.ALIGN_LEFT;
            //celd14a.Colspan = 4;

            PdfPCell celd14b = new PdfPCell(new Phrase("Saldo Inicial:  "  + txtTotalInicial.Text, letravalorPat));
            celd14b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd14b.HorizontalAlignment = Element.ALIGN_RIGHT;
            celd14b.Colspan = 6;

            PdfPCell celd14c = new PdfPCell(new Phrase("DETALLE DE MOVIMIENTOS", letraDetalle));
            celd14c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd14c.HorizontalAlignment = Element.ALIGN_CENTER;
            celd14c.Colspan = 6;

            tTitulos.AddCell(celd);
            tTitulos.AddCell(celd1);
            tTitulos.AddCell(celd1a);
            tTitulos.AddCell(celd1b);
            tTitulos.AddCell(celd1c);
            tTitulos.AddCell(celd1d);
            Doc.Add(tTitulos);

            tcab.AddCell(celd2);
            tcab.AddCell(celd3);
            tcab.AddCell(celd4);
            tcab.AddCell(celd5);
            tcab.AddCell(celd6);
            tcab.AddCell(celd7);
            tcab.AddCell(celd8);
            tcab.AddCell(celd9);


            PdfPCell celVacia = new PdfPCell((tcab));
            celVacia.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celVacia.HorizontalAlignment = Element.ALIGN_CENTER;
            celVacia.BorderWidth = 1f;
            celVacia.Padding = 1;
            celVacia.PaddingTop = 1;
            celVacia.HorizontalAlignment = Element.ALIGN_CENTER;
            celVacia.Colspan = 2;
            tRecuadro.AddCell(celVacia);
            Doc.Add(tRecuadro);

            tcab1.AddCell(celd10);
            tcab1.AddCell(celd11);
            tcab1.AddCell(celd12);
            tcab1.AddCell(celd13);
            tcab1.AddCell(celd14);
            tcab1.AddCell(celd14a);
            tcab1.AddCell(celd14b);
            tcab1.AddCell(celd14c);
            
            Doc.Add(tcab1);
            /////************** FIN CABECERA ******************************

            /////**************INICIO DETALLE ******************************

            PdfPCell celd15 = new PdfPCell(new Phrase("Orden", letravalor));
            celd15.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd15.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd15.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd16 = new PdfPCell(new Phrase("Fecha", letravalor));
            celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd16.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd16.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd17 = new PdfPCell(new Phrase("Nro.Doc", letravalor));
            celd17.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd17.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd17.HorizontalAlignment = Element.ALIGN_CENTER;
            #region ESTADO CUENTA
            PdfPCell celdNC = new PdfPCell(new Phrase("Nro.Comp", letravalor));
            celdNC.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celdNC.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celdNC.HorizontalAlignment = Element.ALIGN_CENTER;
            #endregion
            PdfPCell celd18 = new PdfPCell(new Phrase("Descripción", letravalor));
            celd18.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd18.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd18.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd19 = new PdfPCell(new Phrase("Depósitos", letravalor));
            celd19.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd19.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd19.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd20 = new PdfPCell(new Phrase("Retiros", letravalor));
            celd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd20.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd20.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd21 = new PdfPCell(new Phrase("Saldos", letravalor));
            celd21.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd21.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd21.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd21a = new PdfPCell(new Phrase("Observaciones", letravalor));
            celd21a.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd21a.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd21a.HorizontalAlignment = Element.ALIGN_CENTER;

            tCabCal.AddCell(celd15);
            tCabCal.AddCell(celd16);
            tCabCal.AddCell(celd17);
            tCabCal.AddCell(celdNC);
            tCabCal.AddCell(celd18);
            tCabCal.AddCell(celd19);
            tCabCal.AddCell(celd20);
            tCabCal.AddCell(celd21);
            tCabCal.AddCell(celd21a);
            Doc.Add(tCabCal);

            DataTable dt = (DataTable)ViewState["transacciones"];

            //********************INICIO DETALLE*****************************

            decimal v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0;

            for (int i = 0; i < dt.Rows.Count; i++)//for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (i == 0 || i == 50 || i == 100 || i == 150 || i == 200 || i == 250)
                {
                    //if (i != 0)
                    //{
                    //    s = "";
                    //    L.Add(s);

                    //    s = @"" + chr(27) + @"" + chr(64);
                    //    L.Add(s);
                    //    s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
                    //    L.Add(s);
                    //}
                   // Doc.NewPage();

                }

                PdfPCell celd22 = new PdfPCell(new Phrase((i + 1).ToString(), letravalor));
                celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd22.HorizontalAlignment = Element.ALIGN_CENTER;
                
                PdfPCell celd23 = new PdfPCell(new Phrase(Convert.ToDateTime(dt.Rows[i]["fecha_transa"].ToString()).ToShortDateString(), letravalor));
                celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd23.HorizontalAlignment = Element.ALIGN_LEFT;
                
                PdfPCell celd24 = new PdfPCell(new Phrase(dt.Rows[i]["num_movimiento"].ToString().PadLeft(3, ' '), letravalor));
                celd24.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd24.HorizontalAlignment = Element.ALIGN_LEFT;

                #region ESTADO CUENTA
                PdfPCell celdEC = new PdfPCell(new Phrase(dt.Rows[i]["Comprobante"].ToString(), letravalor));
                celdEC.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdEC.HorizontalAlignment = Element.ALIGN_LEFT;
                #endregion

                PdfPCell celd28 = new PdfPCell(new Phrase(dt.Rows[i]["concepto"].ToString(), letravalor));
                celd28.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd28.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd25 = new PdfPCell(new Phrase((Convert.ToDecimal(dt.Rows[i]["deposito"].ToString()).ToString("###,##0.00")).PadLeft(6, ' '), letravalor));
                celd25.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd25.HorizontalAlignment = Element.ALIGN_RIGHT;
                
                PdfPCell celd26 = new PdfPCell(new Phrase((Convert.ToDecimal(dt.Rows[i]["retiro"].ToString()).ToString("###,##0.00")).PadLeft(6, ' '), letravalor));
                celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd26.HorizontalAlignment = Element.ALIGN_RIGHT;
                
                PdfPCell celd27 = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Rows[i]["saldo"].ToString()).ToString("###,##0.00"), letravalor));
                celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd27.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd27a = new PdfPCell(new Phrase(dt.Rows[i]["observaciones"].ToString(), letravalor));
                celd27a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd27a.PaddingLeft = 10;
                celd27a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;

                tDetCal.AddCell(celd22);
                tDetCal.AddCell(celd23);
                tDetCal.AddCell(celd24);
                tDetCal.AddCell(celdEC);
                tDetCal.AddCell(celd28);
                tDetCal.AddCell(celd25);
                tDetCal.AddCell(celd26);
                tDetCal.AddCell(celd27);
                tDetCal.AddCell(celd27a);


            }


            //for (int i = 0; i < dt.Rows.Count; i++)
            //{



            //    try
            //    {
            //        v1 = v1 + Convert.ToDecimal(dt.Rows[i][3].ToString());//CAPITAL
            //        v2 = v2 + Convert.ToDecimal(dt.Rows[i][5].ToString());//INTERES
            //        v3 = v3 + Convert.ToDecimal(dt.Rows[i][6].ToString());//PAGO
            //        v4 = v4 + Convert.ToDecimal(dt.Rows[i][7].ToString());//RUBROS
            //        v5 = v5 + Convert.ToDecimal(dt.Rows[i][8].ToString());//TOTAL


            //    }
            //    catch { }

            //}

            PdfPCell celVacia1 = new PdfPCell((tDetCal));
            celVacia1.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celVacia1.HorizontalAlignment = Element.ALIGN_CENTER;
            celVacia1.BorderWidth = 1;
            celVacia1.Padding = 1;
            celVacia1.PaddingTop = 1;
            celVacia1.HorizontalAlignment = Element.ALIGN_CENTER;
            celVacia1.Colspan = 2;
            tRecuadro1.AddCell(celVacia1);
            Doc.Add(tRecuadro1);
          //  Doc.Add(tDetCal);
            //********************FIN DETALLE*****************************

            v1 = Convert.ToDecimal(lblTotEfecIngresos.Text) + Convert.ToDecimal(lblTotCheqIngresos.Text);
            v2 = Convert.ToDecimal(lblTotEfecEgresos.Text) + Convert.ToDecimal(lblTotCheqEgresos.Text);

            //**********************INICIO PIE DE PAGINA********************

            PdfPCell celd29 = new PdfPCell(new Phrase(" ", letravalorTot));
            celd29.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd29.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd30 = new PdfPCell(new Phrase(" ", letravalorTot));
            celd30.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd30.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd34 = new PdfPCell(new Phrase(" ", letravalorTot));
            celd34.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd34.HorizontalAlignment = Element.ALIGN_RIGHT;


            PdfPCell celd31 = new PdfPCell(new Phrase("TOTALES: ", letravalorTot));
            celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd31.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd32 = new PdfPCell(new Phrase(Convert.ToDecimal(v1).ToString("###,##0.00").PadLeft(10, ' '), letravalorTot));
            celd32.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd32.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd33 = new PdfPCell(new Phrase(Convert.ToDecimal(v2).ToString("###,##0.00"), letravalorTot));
            celd33.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd33.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd35 = new PdfPCell(new Phrase(" ", letravalorTot));
            celd35.BorderColor = iTextSharp.text.BaseColor.BLACK;
            celd35.HorizontalAlignment = Element.ALIGN_RIGHT;



            ttotales.AddCell(celd29);
            ttotales.AddCell(celd30);
            ttotales.AddCell(celd34);
            ttotales.AddCell(celd31);
            ttotales.AddCell(celd32);
            ttotales.AddCell(celd33);
            ttotales.AddCell(celd35);
            //ttotales.AddCell(celd36);
            //ttotales.AddCell(celd37);
            Doc.Add(ttotales);


            //PdfPCell celd36 = new PdfPCell(new Phrase("\n\n\n\n" + "______________________________\n\n"
            //    + "Por la Cooperativa\n"
            //    + ((objUsario)Session["usuarios"]).SNomApe, letraTabla));
            //celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //celd36.HorizontalAlignment = Element.ALIGN_LEFT;
            //celd36.Colspan = 3;

            //PdfPCell celd37 = new PdfPCell(new Phrase("\n\n\n\n"
            //    + "\n Nota: Los Valores Calculados en esta Tabla son Generados hasta la Fecha de Impresión de este Documento", letraTabla));
            //celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //celd37.HorizontalAlignment = Element.ALIGN_LEFT;
            //celd37.Colspan = 3;

            //PdfPCell celd38 = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomApe, letraTabla));
            //celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //celd38.HorizontalAlignment = Element.ALIGN_LEFT;
            //celd38.Colspan = 3;

            //tpie.AddCell(celd36);
            //tpie.AddCell(celd37);
            //// tpie.AddCell(celd38);
            //Doc.Add(tpie);

            //**********************FIN PIE DE PAGINA********************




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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: ESTADO CUENTA SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: ESTADO CUENTA SOCIO");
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
        try
        {
            if (txtFechaInicio.Text.Trim().Length == 0 || txtFechaFinal.Text.Trim().Length == 0)
                return;
            Panel2.Style.Add("display", "");
            Panel3.Style.Add("display", "");
            txtFechaInicio_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaInicio.Text);
            txtFechaFinal_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaFinal.Text);
            DataSet dt = (new clsEstadoCuenta((objGeneral)Session["servidor"])).CargarDatosMovimientosSocios(
                        ((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text, "1", txtProducto.Text, txtNumeroCuenta.Text,
                        txtFechaInicio_CalendarExtender.SelectedDate.Value.ToString(clsVariables.SFormatoFecha),
                        txtFechaFinal_CalendarExtender.SelectedDate.Value.ToString(clsVariables.SFormatoFecha), out sError);
            if (sError.Length == 0)
            {
                dtLstTransaccion.DataSource = dt.Tables[1];
                dtLstTransaccion.DataBind();

                ViewState["transacciones"] = dt.Tables[1];

                lblTotEfecIngresos.Text = r.solo(dt.Tables[0].Rows[0]["totefectivoingreso"].ToString(), ".");
                lblTotEfecEgresos.Text = r.solo(dt.Tables[0].Rows[0]["totefectivoegreso"].ToString(), ".");
                lblTotCheqIngresos.Text = r.solo(dt.Tables[0].Rows[0]["totchequeingreso"].ToString(), ".");
                lblTotCheqEgresos.Text = r.solo(dt.Tables[0].Rows[0]["totchequeegreso"].ToString(), ".");
                txtDisponible.Text = r.solo(dt.Tables[0].Rows[0]["SALDO_DISPONIBLE"].ToString(), ".");
                txtBloqueado.Text = r.solo(dt.Tables[0].Rows[0]["SALDO_BLOQUEADO"].ToString(), ".");
                txtSaldoTotal.Text = r.solo(dt.Tables[0].Rows[0]["SALDO_TOTAL"].ToString(), ".");
                txtTotalInicial.Text = r.solo(dt.Tables[0].Rows[0]["SALDOINCIAL"].ToString(), ".");
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: MOVIMIENTOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: MOVIMIENTOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: MOVIMIENTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: MOVIMIENTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void ValidaActualizacionFormulario(string sCodigoSocio, out string sActFormulario)
    {
        sActFormulario = "";
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        string Mensaje = "";
        DataSet dt1 = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_RECUPERA_SOCIOS(sCodigoSocio, objUse.SCodigoEmp, out Mensaje, out sError);
        if (sError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sError, "ERROR: DATOS SOCIOS");
            return;
        }
        try
        {
            sActFormulario = dt1.Tables[0].Rows[0]["ACTUALIZA_FORMULARIO"].ToString();
        }
        catch
        {
            sActFormulario = "0";
        }
    }

    /*private void ValidaActualizacionCampos(string sCodigoSocio, out string sDatosPers)
    {
        sDatosPers = "";
        DataSet dsActDatosPers = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT vimacoop.f_validar_actualizacion_datos(" + sCodigoSocio + ") as act_datospers FROM dual", out sError));
        sDatosPers = dsActDatosPers.Tables[0].Rows[0]["act_datospers"].ToString();
    }*/

    private void ValidaActualizacionCampos(string sCodigoSocio, out string sDatosPers)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        var codUser = objUse.SCodigoUser;
        sDatosPers = "";
        DataSet dsActDatosPers = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT vimacoop.f_validar_actualizacion_datos(" + sCodigoSocio + "," + codUser + ") as act_datospers FROM dual", out sError));
        sDatosPers = dsActDatosPers.Tables[0].Rows[0]["act_datospers"].ToString();
    }

}