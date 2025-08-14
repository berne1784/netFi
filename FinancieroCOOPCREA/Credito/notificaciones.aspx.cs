using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosCredito;
using System.Data;
using CapaDeDatos;
using Neodynamic.SDK.Web;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.Net;
using System.IO;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sError, PVError, sExtension, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "D4_F_CRE_NOTIF";

    protected void Page_Load(object sender, EventArgs e)
    {
        preparaImpresionNeo();

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            DataTable dtNotNorm = new DataTable();
            DataTable dtNotJud = new DataTable();
            DataRow drNorm, drJud;
            
            dtNotNorm.Columns.Add(new DataColumn("codigo_notificacion", typeof(Int32)));
            dtNotNorm.Columns.Add(new DataColumn("descripcion", typeof(string)));

            dtNotJud.Columns.Add(new DataColumn("codigo_notificacion", typeof(string)));
            dtNotJud.Columns.Add(new DataColumn("descripcion", typeof(string)));

            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaTiposNotificaValor(out sError);

            for (int j = 0; j < dt.Tables[0].Rows.Count; j++)
            {
                if (dt.Tables[0].Rows[j]["codigo_notificacion"].Equals("3") || dt.Tables[0].Rows[j]["codigo_notificacion"].Equals("4") ||
                    dt.Tables[0].Rows[j]["codigo_notificacion"].Equals("7") || dt.Tables[0].Rows[j]["codigo_notificacion"].Equals("8"))
                {
                    drNorm = dtNotNorm.NewRow();
                    drNorm[0] = dt.Tables[0].Rows[j]["codigo_notificacion"];
                    drNorm[1] = dt.Tables[0].Rows[j]["descripcion"];
                    dtNotNorm.Rows.Add(drNorm);

                }

                if (dt.Tables[0].Rows[j]["codigo_notificacion"].Equals("J1") || dt.Tables[0].Rows[j]["codigo_notificacion"].Equals("J2") ||
                    dt.Tables[0].Rows[j]["codigo_notificacion"].Equals("J3") || dt.Tables[0].Rows[j]["codigo_notificacion"].Equals("J4") ||
                    dt.Tables[0].Rows[j]["codigo_notificacion"].Equals("J5") || dt.Tables[0].Rows[j]["codigo_notificacion"].Equals("J6") ||
                    dt.Tables[0].Rows[j]["codigo_notificacion"].Equals("J7") )
                {
                    drJud = dtNotJud.NewRow();
                    drJud[0] = dt.Tables[0].Rows[j]["codigo_notificacion"];
                    drJud[1] = dt.Tables[0].Rows[j]["descripcion"];
                    dtNotJud.Rows.Add(drJud);

                }
            }

            cmbTiposNotificaciones.DataTextField = "descripcion";
            cmbTiposNotificaciones.DataValueField = "codigo_notificacion";
            cmbTiposNotificaciones.DataSource = dtNotNorm;
            cmbTiposNotificaciones.DataBind();
            cmbTiposNotificaciones_SelectedIndexChanged(null, null);

            cmbTiposNotificacionesExJud.DataTextField = "descripcion";
            cmbTiposNotificacionesExJud.DataValueField = "codigo_notificacion";
            cmbTiposNotificacionesExJud.DataSource = dtNotJud;
            cmbTiposNotificacionesExJud.DataBind();
            cmbTiposNotificacionesExJud_SelectedIndexChanged(null, null);

            lblIP.Text = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
            txtFechaI_CalendarExtender.SelectedDate = DateTime.Today;
            cmdImprimir.Enabled = false;
            cmdImprimirExJud.Enabled = false;

            //for (int j = 0; j < dt.Tables[0].Rows.Count; j++)
            //{

            //    if (txtCodTipoNotifica.Text.Trim().Equals(dt.Tables[0].Rows[j]["codigo_notificacion"]))
            //    {
            //        txtValor.Text = dt.Tables[0].Rows[j]["valor"].ToString();
            //    }
            //}



            //txtNotificacion.Text.Trim().Length == 0 

        }
    }

    void CargarNumerosTelefonicos()
    {
        DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargarNumTelefonicos(txtCodigoSocio.Text, lblIP.Text, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoEmp, out sExtension, out PVError, out sError);
        if (sError.Length == 0)
        {
            if (PVError.Length == 0)
            {
                grdNumTelSocioGaran.DataSource = dt.Tables[0];
                grdNumTelSocioGaran.DataBind();

                lblExtension.Text = sExtension;

            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR NUMEROS TELEFONICOS ", PVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR NUMEROS TELEFONICOS ");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR NUMEROS TELEFONICOS ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR NUMEROS TELEFONICOS ");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    void CargarNumerosTelefonicosNotJud()
    {
        DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargarNumTelefonicos(txtCodigoSocioExJud.Text, lblIPExJud.Text, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoEmp, out sExtension, out PVError, out sError);
        if (sError.Length == 0)
        {
            if (PVError.Length == 0)
            {
                grdNumTelSocioGaranExJud.DataSource = dt.Tables[0];
                grdNumTelSocioGaranExJud.DataBind();

                lblExtensionExJud.Text = sExtension;

            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR NUMEROS TELEFONICOS ", PVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR NUMEROS TELEFONICOS ");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR NUMEROS TELEFONICOS ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR NUMEROS TELEFONICOS ");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void cmdBuscaCredito_Click(object sender, EventArgs e)
    {
        try
        {
            string sNotificacion, sEstadoNot;
            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_DATOS_SOCIO(((objUsario)Session["usuarios"]).SCodigoEmp,
                                    txtNumeroCredito.Text, ((objUsario)Session["usuarios"]).SCodigoUser, out sNotificacion, out sEstadoNot, out sError);
            if (sError.Length == 0)
            {
                txtFecha.Text = dt.Tables[0].Rows[0]["fecha"].ToString();
                txtProducto.Text = dt.Tables[0].Rows[0]["codigo_producto"].ToString();
                txtNombreProducto.Text = dt.Tables[0].Rows[0]["producto"].ToString();
                txtMoneda.Text = dt.Tables[0].Rows[0]["codigo_moneda"].ToString();
                txtNomMoneda.Text = dt.Tables[0].Rows[0]["moneda"].ToString();
                txtCodigoSocio.Text = dt.Tables[0].Rows[0]["codigo_socio"].ToString();
                txtNombreSocio.Text = dt.Tables[0].Rows[0]["socio"].ToString();
                txtNumArchivo.Text = dt.Tables[0].Rows[0]["SECUENCIA_ARCH_SOLI"].ToString();
                txtDireccion.Text = dt.Tables[0].Rows[0]["direccion"].ToString();
                txtCelular.Text = dt.Tables[0].Rows[0]["telefono"].ToString();
                txtCedula.Text = dt.Tables[0].Rows[0]["cedula"].ToString();
                txtCapitaMora.Text = dt.Tables[0].Rows[0]["cap_mora"].ToString();
                txtValorCapital.Text = dt.Tables[0].Rows[0]["CANT_SOLI"].ToString();
                txtSaldoCapital.Text = dt.Tables[0].Rows[0]["sal_cap"].ToString();
                txtValorMora.Text = dt.Tables[0].Rows[0]["mora"].ToString();
                txtDiasMora.Text = dt.Tables[0].Rows[0]["dias"].ToString();
                txtCostosJudiciales.Text = dt.Tables[0].Rows[0]["COSTO_JUDICIAL"].ToString();
                txtNombreUsuario.Text = dt.Tables[0].Rows[0]["usuario_nombres"].ToString();

                txtNumNot.Text = sNotificacion;
                //cmbEstado.SelectedValue = sEstadoNot;

                grdGarantes.DataSource = dt.Tables[1];
                grdGarantes.DataBind();
                grdNotificaciones.DataSource = dt.Tables[2];
                grdNotificaciones.DataBind();

                CargarNumerosTelefonicos();
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, txtNumeroCredito.Text, "0", "ERROR : CARGAR DATOS SOCIO ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS SOCIO ");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, txtNumeroCredito.Text, "0", "Exception : CARGAR DATOS SOCIO ", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS SOCIO ");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void cmdBusEstado_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (txtNumeroCredito.Text.Length > 0)
        {
            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_NOTIF_PENDIENTES_RECIBIDAS(txtNumeroCredito.Text, cmdBusEstado.SelectedValue.ToString(), out sError);
            grdNotificaciones.DataSource = dt.Tables[0];
            grdNotificaciones.DataBind();
        }
        else
        {
            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_NOTIF_PENDIENTES_RECIBIDAS(txtNumeroCreditoExjud.Text, cmdBusEstado.SelectedValue.ToString(), out sError);
            grdNotificaciones.DataSource = dt.Tables[0];
            grdNotificaciones.DataBind();

        }
    }
    protected void grdNotificaciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                string sCodigo = ((Label)grdNotificaciones.Rows[rowNum].FindControl("lblNot")).Text;

                if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).GrabarP_ELIMINA_NOTIFICACION(txtNumeroCredito.Text, ((objUsario)Session["usuarios"]).SCodigoUser,sCodigo, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, out PVError, out sError))
                {

                    if (PVError.Length == 0)
                    {
                        //cmdBuscaCredito_Click(null, null);
                        //lblMensaje.Text = "Elimino Satisfactoriamente";
                        cmdBusEstado_SelectedIndexChanged(null, null);
                        OKMessageBox1.ShowMessage("Se Elimino Satisfactoriamente...");
                    }
                    else
                    {
                       
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELIMINA NOTIFICACION", PVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELIMINA NOTIFICACION ");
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
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINA NOTIFICACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINA NOTIFICACION ");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINA NOTIFICACION", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINA NOTIFICACION ");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

        }
        if (e.CommandName == "seleccionar")
        {
            try
            {
                string sValor;
                int rowNum = int.Parse(e.CommandArgument.ToString());
                txtNotificacion.Text = ((Label)grdNotificaciones.Rows[rowNum].FindControl("lblNot")).Text;
                //cmbTiposNotificaciones.SelectedValue = ((Label)grdNotificaciones.Rows[rowNum].FindControl("lblTipo")).Text;
                cmbTiposNotificaciones.SelectedValue = ((Label)grdNotificaciones.Rows[rowNum].FindControl("lblCodNotifGRD")).Text;
                cmbTiposNotificaciones_SelectedIndexChanged(null, null);
                //cmbNotificacion.SelectedValue = ((Label)grdNotificaciones.Rows[rowNum].FindControl("lblTipo")).Text;
                sValor = ((Label)grdNotificaciones.Rows[rowNum].FindControl("lblValor")).Text;
                txtValor.Text = Convert.ToDecimal(sValor.ToString()).ToString("###,##0.00");
                txtFechComproPago.Text = ((Label)grdNotificaciones.Rows[rowNum].FindControl("lblFechaCompPago")).Text;
                txtObservaciones.Text = ((Label)grdNotificaciones.Rows[rowNum].FindControl("lblObserR")).Text;

                cmdImprimir.Enabled = true;
            }
            catch (Exception ex)
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINA NOTIFICACION", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINA NOTIFICACION ");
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
    protected void cmdGrabar_Click(object sender, EventArgs e)
    {
        string numNoti = "";
        //string StipoNotificacion="";

        //if (txtCodTipoNotifica.Text != "3" && txtCodTipoNotifica.Text != "4" && txtCodTipoNotifica.Text != "5" && txtCodTipoNotifica.Text != "7")
        //{
        //    StipoNotificacion = "T";
        //}
        //else
        //{
        //    StipoNotificacion = "E";
        //}
        try
        {
            cmdGrabar.Enabled = true;
            string FechaNoti;
            if (txtFechComproPago.Text.Length == 0)
            {
                FechaNoti = "01/01/1900";
            }
            else
            {
                FechaNoti = txtFechComproPago.Text;
            }
            //if (txtFechComproPago.Text.Length != 0)
            //{

            lblfechaCompromiso.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            //if (Convert.ToDateTime(txtFechComproPago.Text) < Convert.ToDateTime(lblfechaCompromiso.Text))
            //{
            //    OKMessageBox1.ShowMessage("Fecha de Compromiso de Pago Ingresada no puede ser menor a la fecha actual..");
            //    return;
            //}

            if (txtNotificacion.Text.Trim().Length == 0 && txtValor.Text.Trim().Length > 0)
            {
                if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).GrabarP_GRABAR_NOTIFICACION(txtNumeroCredito.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, txtValor.Text,
                                txtObservaciones.Text, ((objUsario)Session["usuarios"]).SCodigoUser, txtCapitaMora.Text, txtValorMora.Text, txtDiasMora.Text, cmbEstado.SelectedValue.ToString(),
                                cmbTiposNotificaciones.SelectedValue.ToString(), FechaNoti, out numNoti, out PVError, out sError))
                //              cmbNotificacion.SelectedValue.ToString(), out numNoti, out sError))
                {
                    if (PVError.Length == 0)
                    {
                        cmdBuscaCredito_Click(null, null);
                        //lblMensaje.Text = "Grabo Satisfactoriamente Satisfactoriamente";
                        OKMessageBox1.ShowMessage("Grabo Satisfactoriamente...");
                        txtNotificacion.Text = numNoti;
                        cmdGrabar.Enabled = false;
                        cmdImprimir.Enabled = true;
                        //cmdImprimir_Click(null, null);
                    }
                    else
                    {
                       
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GRABAR NOTIFICACION", PVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GRABAR NOTIFICACION ");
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
                    lblMensaje.Text = sError;
                   // OKMessageBox1.ShowMessage(sError);
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABAR NOTIFICACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR NOTIFICACION ");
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
                //lblMensaje.Text = "Tiene Que Realizar Nueva Notificacion...";
                OKMessageBox1.ShowMessage("Tiene Que Realizar Nueva Notificacion...");
            }
            //}
            //else
            //{
            //    OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha de Compromiso de Pago...");
            //}
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }

    }
    protected void cmdNueva_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Credito/notificaciones.aspx");
        //txtNotificacion.Text = "";
        ////cmbTiposNotificaciones.SelectedValue = "1";
        ////cmbNotificacion.SelectedValue="E1";
        //txtValor.Text = "";
        //txtObservaciones.Text = "";
    }

    #region impresion

    private void preparaImpresionNeo()
    {
        if (WebClientPrint.ProcessPrintJob(Request))
        {
            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);
            string sUser = ((objUsario)Session["usuarios"]).SCodigoUser;
            //full path of the txt file to be printed
            string sIP = Request.UserHostAddress;
            string txtFilePath = r.pathTemp + @"Credito\temp\notie1_" + sIP + ".doc";
            //create a temp file name for our txt file...
            string fileName = Guid.NewGuid().ToString("N") + System.IO.Path.GetExtension(txtFilePath);
            //Create a PrintFile object with the txt file
            PrintFile file = new PrintFile(txtFilePath, fileName);
            //Create a ClientPrintJob and send it back to the client!  
            ClientPrintJob cpj = new ClientPrintJob();
            //set file to print...
            //cpj.BinaryPrinterCommands = System.IO.File.ReadAllBytes(txtFilePath);//para imp.matriciales
            cpj.PrintFile = file;//para todas
            //set client printer...
            if (useDefaultPrinter || printerName == "null")
                cpj.ClientPrinter = new DefaultPrinter();
            else
                cpj.ClientPrinter = new InstalledPrinter(printerName);
            //send it...
            cpj.SendToClient(Response);
        }
    }

    r2d2 r = new r2d2();

    private void agregarTexto(List<string> L, bool q)
    {
        string sIP = Request.UserHostAddress;
        string fic = r.pathTemp + @"Credito\temp\notie1_" + sIP + ".doc";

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
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);
        }
        else
        {
            try
            {
                Response.ContentType = "Application/msword";
                fic = "temp/" + "notie1_" + sIP + ".doc";
                Response.Redirect(fic);
            }
            catch { }
        }
    }

    private void imprimir1()
    {//
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            clsTexto t = new clsTexto();

            DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad from sifv_sucursales where codigo_sucursal =" + objUse.SCodSuc, out sError));
            string ciudad = d1.Tables[0].Rows[0][0].ToString().Trim();

            string sNotificacion = "";
            string sEstadoNot = "";

            DataSet dt1 = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_DATOS_SOCIO(((objUsario)Session["usuarios"]).SCodigoEmp,
                                txtNumeroCredito.Text, ((objUsario)Session["usuarios"]).SCodigoUser, out sNotificacion, out sEstadoNot, out sError);


            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).p_imp_notificaciones(objUse.SCodigoEmp, txtNumeroCredito.Text, txtCodigoSocio.Text, txtNotificacion.Text, out sError);

            t.fTahoma("");

            t.negrita("");
            t.centro("PRIMERA NOTIFICACIÓN AL SOCIO EN MORA");
            t.salto();
            t.titulo(objUse.SNomEmp);

            t.negrita("");
            t.derecha("FECHA NOTIFICACIÓN: " + ciudad + ", " + System.DateTime.Now.ToShortDateString());
            t.salto();
            t.salto();

            t.subtitulo("");

            t.normal("");
            t.normal("SOCIO: " + dt.Tables[0].Rows[0]["SOCIO_NOMBRE"].ToString() + "        CÓDIGO SOCIO: " + dt.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString());
            t.salto();

            t.normal(" CODIGO CRÉDITO: " + dt.Tables[0].Rows[0]["NUMERO_CREDITO"].ToString() + "      ARCHIVO: " + dt.Tables[0].Rows[0]["SECU_ARCH_SOLICITUD"].ToString());
            t.salto();

            t.normal(" DIRECCIÓN: " + dt.Tables[0].Rows[0]["direccion"].ToString());
            t.salto();
            t.salto();

            t.bloque("Notificamos a usted que su crédito se encuentra en mora, y a su vez le hacemos saber que nuestra institución reporta todos los créditos vencidos o en mora a la CENTRAL DE RIESGOS, lo cual le sirve de antecedente para cualquier institución financiera, especialmente en la nuestra para adquirir otro préstamo posterior, ante esta circunstancia hemos tenido que notificar a sus garantes el incumplimiento de su obligación.");

            t.bloque("Si después de transcurrido el plazo de 4 días a partir de esta fecha no se acerca nos veremos obligados a realizar el cobro via judicial a los que incrementamos obviamente las tasas y gastos que ocasione este cobro a nuestros abogados.");

            t.bloque("Le comunicamos también que por resolución del Consejo de Administración de la Cooperativa cada notificación por escrito tiene un valor de $" + dt.Tables[1].Rows[0]["VALOR"].ToString());

            t.bloque("Los valores adeudados a la fecha de generación de esta notificación son los siguientes: ");

            t.grilla("");

            t.fConsolas("");



            t.normal(t.igualaDer(" ", 20) + t.igualaDer("DÍAS MORA:", 5) + dt.Tables[0].Rows[0]["DIAS_MORA"].ToString());
            t.salto();
            t.normal(t.igualaDer(" ", 20) + t.igualaDer("Capital Vencido:", 25) + t.igualaIzq(r.solo(dt.Tables[1].Rows[0]["CAPITAL_VENCIDO"].ToString(), "."), 12));
            t.salto();
            t.normal(t.igualaDer(" ", 20) + t.igualaDer("Interés:", 25) + t.igualaIzq(r.solo(dt.Tables[1].Rows[0]["INTERES"].ToString(), "."), 12));
            t.salto();
            t.normal(t.igualaDer(" ", 20) + t.igualaDer("Mora:", 25) + t.igualaIzq(r.solo(dt.Tables[1].Rows[0]["MORA"].ToString(), "."), 12));
            t.salto();
            t.normal(t.igualaDer(" ", 20) + t.igualaDer("Rubros:", 25) + t.igualaIzq(r.solo(dt.Tables[1].Rows[0]["RUBROS"].ToString(), "."), 12));
            t.salto();
            t.normal(t.igualaDer(" ", 20) + t.igualaDer("Costo Notificación:", 25) + t.igualaIzq(r.solo(dt.Tables[1].Rows[0]["valor"].ToString(), "."), 12));
            t.salto();
            t.normal(t.igualaDer(" ", 20) + t.igualaDer("Gestión Cobro:", 25) + t.igualaIzq(r.solo(dt.Tables[1].Rows[0]["GESTION_COBRO"].ToString(), "."), 12));
            t.salto();
            t.normal(t.igualaDer(" ", 40) + "__________________________");
            t.salto();

            decimal d = Convert.ToDecimal(dt.Tables[1].Rows[0]["CAPITAL_VENCIDO"]) + Convert.ToDecimal(dt.Tables[1].Rows[0]["INTERES"]) +
                Convert.ToDecimal(dt.Tables[1].Rows[0]["MORA"]) + Convert.ToDecimal(dt.Tables[1].Rows[0]["RUBROS"]) + Convert.ToDecimal(dt.Tables[1].Rows[0]["valor"]) +
                Convert.ToDecimal(dt.Tables[1].Rows[0]["GESTION_COBRO"]);

            t.normal(t.igualaDer(" ", 20) + t.igualaDer("Total:", 25) + t.igualaIzq(r.solo(d.ToString(), "."), 12));
            t.salto();
            t.salto();
            t.salto();

            t.normal("Atentamente:");
            t.salto();
            t.salto();
            t.salto();
            t.salto();

            t.normal("     ___________________________                  ___________________________");
            t.salto();

            t.normal("        " + objUse.SNomEmp + "                    RECIBIDO:");

            t.cierra();

            agregarTexto(t.L, !chkWord.Checked);
        }
        catch (Exception ex)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + ex.Message + "');", true);
        }
    }

    /***********************************************************************************************************************************************
     * ********************************************NOTIFICACIONES CREA*******************************************************************************
     * **********************************************************************************************************************************************/
    //----------1RA NOTIFICACION DEUDOR------------------------
    private void Imprime1raNotDeudor(string NumNotificacion)
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            clsTexto t = new clsTexto();

            DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad from sifv_sucursales where codigo_sucursal =" + objUse.SCodSuc, out sError));
            string ciudad = d1.Tables[0].Rows[0][0].ToString().Trim();

            string sNotificacion = "";
            string sEstadoNot = "";

            DataSet dt1 = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_DATOS_SOCIO(((objUsario)Session["usuarios"]).SCodigoEmp,
                                txtNumeroCredito.Text, ((objUsario)Session["usuarios"]).SCodigoUser, out sNotificacion, out sEstadoNot, out sError);


            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).p_imp_notificaciones(objUse.SCodigoEmp, txtNumeroCredito.Text, txtCodigoSocio.Text, NumNotificacion, out sError);//

            t.fCentury("");
            t.TL11("");
            //t.derecha(ciudad + ", " + System.DateTime.Now.ToString("dd"+"de"+" MMM"+"del"+"yyyy"));//"{0:ddd, MMM d, yyyy}"System.DateTime.Now.ToShortDateString()
            //t.derecha(ciudad + ", " + System.DateTime.Now.ToLongDateString());
            t.derecha(ciudad + ", " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " del " + System.DateTime.Now.Year);
            t.salto();
            t.salto();

            t.subtitulo("");

            t.normal("");
            t.TL11("SOCIO (A)");
            t.salto();
            t.negritaTL11(dt.Tables[0].Rows[0]["SOCIO_NOMBRE"].ToString());
            t.salto();
            t.TL11("DIRECCIÓN:");
            t.negritaTL11(dt.Tables[0].Rows[0]["direccion"].ToString());
            t.salto();
            t.TL11("REFERENCIA:");
            t.negritaTL11(dt.Tables[0].Rows[0]["REFERENCIA"].ToString());
            t.salto();
            t.TL11(t.igualaDer("TELEFONO:" + dt.Tables[0].Rows[0]["TELEFONO"].ToString(), 30) + "CELULAR:" + dt.Tables[0].Rows[0]["CELULAR"].ToString());

            t.salto();
            t.salto();
            t.TL11("");
            t.bloque("De mis consideraciones:");

            t.bloque("La Cooperativa de Ahorro y Crédito CREA Ltda. en razón de la mora generada por Usted al no pagar el crédito concedido por nuestra institución el cual esta vencido por un valor de  " + dt.Tables[1].Rows[0]["MORA"].ToString() + "  DOLARES AMERICANOS, con " + dt.Tables[0].Rows[0]["DIAS_MORA"].ToString() + " DIAS DE ATRASO; me permito invitarle a cancelar lo adeudado más el costo de $8,00 de esta notificación, pago que debe ser realizado en el plazo de CUARENTA Y OCHO HORAS.");

            t.bloque("De no ocurrir lo solicitado, nos veremos obligados a iniciar el proceso pre-judicial respectivo, el mismo que puede dar las pautas para que su crédito sea declarado en vencimiento total; la Cooperativa no quiere causarle molestias, por lo que esperamos su comprensión y de esta manera evitar gastos e inconvenientes.");

            t.bloque("Este documento será enviado a su garante, para conocimiento de su situación actual.");

            t.centro("Atentamente.");

            t.salto();
            t.salto();
            t.salto();
            t.negritaTL11("");
            t.centro("Proceso de Cobranzas");
            t.salto();
            t.negritaTL11("");
            t.centro("COAC CREA");
            t.salto();
            t.salto();
            t.salto();

            t.TL11("");
            t.bloque("C/C Asesor Legal					1RA. NOTIFICACION ESCRITA");

            t.TL8("");
            t.negritaTL8("P.D. Recordamos que luego de 45 días de vencida una cuota, se da inicio a instancia judicial de recuperación, que generara costos y tiempo, tanto para su persona como para su garante.");
            t.salto();
            t.negritaTL8("Para contacto inmediato solicitamos comunicarse con el Eco. Pablo Álvarez A. #0981865193");

            t.cierra();

            agregarTexto(t.L, !chkWord.Checked);

        }
        catch (Exception ex)
        {

        }
    }

    //-------------1RA NOTIFICACION GARANATE-------
    private void Imp1raNotiGarante(List<string> socio, List<string> direcc, List<string> telef, string garanteDe, string NumNotificacion)
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            clsTexto t = new clsTexto();

            DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad from sifv_sucursales where codigo_sucursal =" + objUse.SCodSuc, out sError));
            string ciudad = d1.Tables[0].Rows[0][0].ToString().Trim();

            /*string sNotificacion = "";
            string sEstadoNot = "";

            DataSet dt1 = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_DATOS_SOCIO(((objUsario)Session["usuarios"]).SCodigoEmp,
                                txtNumeroCredito.Text, ((objUsario)Session["usuarios"]).SCodigoUser, out sNotificacion, out sEstadoNot, out sError);*/


            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).p_imp_notificaciones(objUse.SCodigoEmp, txtNumeroCredito.Text, txtCodigoSocio.Text, NumNotificacion, out sError);
            //socio.Count
            for (int i = 0; i < 2; i++)
            {
                t.fCentury("");

                t.TL11("");
                // t.derecha(ciudad + ", " + System.DateTime.Now.ToString("dd/MM/yyyy"));//"{0:ddd, MMM d, yyyy}"System.DateTime.Now.ToShortDateString()
                t.derecha(ciudad + ", " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " del " + System.DateTime.Now.Year);
                t.salto();
                t.salto();

                t.subtitulo("");

                t.normal("");
                t.TL11("GARANTE:");
                t.salto();
                //t.negritaTL11("" + i);
                t.negritaTL11("" + socio[i]);
                t.salto();
                t.TL11("GARANTE DE:");
                t.negritaTL11("" + garanteDe);
                t.salto();
                //t.TL11("DIRECCION:");
                t.negritaTL11("" + direcc[i]);
                t.negritaTL11("" + i);
                t.salto();
                //t.TL11("TELEFONO:");
                t.negritaTL11("" + telef[i]);
                t.negritaTL11("" + i);

                t.salto();
                t.salto();
                t.TL11("");
                t.bloque("Estimado(a) Socio(a):");
                //“CREA”

                t.bloque("La Cooperativa de Ahorro y Crédito CREA, una cooperativa social y solidaria, responsable en el control de parámetros e indicadores, busca mantener un eficiente control en sus procesos crediticios, y para tal efecto requiere de sus socios el fiel cumplimiento de sus obligaciones.");

                t.bloque("En esta ocasión nos dirigimos hacia Usted con el penoso objetivo de comunicarle que a pesar de los intentos realizados por nuestra parte SU GARANTIZADO NO SE ENCUENTRA AL DÍA EN SUS PAGOS, registrado hasta la fecha una valor pendiente de " + dt.Tables[1].Rows[0]["MORA"].ToString() + " DOLARES AMERICANOS, con " + dt.Tables[0].Rows[0]["DIAS_MORA"].ToString() + " DÍAS DE ATRASO, debiendo tomar en cuenta que esta notificación tiene un costo de $6,00.");

                t.bloque("Le solicitamos de la manera más comedida ponerse al día en sus obligaciones. Le recordamos que para mantener el apoyo de la Cooperativa con nuevos créditos es necesario mantener un historial sin retrasos.");

                t.bloque("En caso de no cumplir lo solicitado nos veremos en la obligación de buscar alternativas de cobro por medio de nuestro proceso de cobranza, los mismos pueden ser evitados si se acoge a la recomendación de pago inmediato de la obligación pendiente.");

                t.centro("Atentamente.");

                t.salto();
                t.salto();
                t.negritaTL11("");
                t.centro("Proceso de Cobranzas");
                t.salto();
                t.negritaTL11("");
                t.centro("COAC CREA");
                t.salto();
                t.salto();
                t.salto();

                t.TL11("");
                t.bloque("C/C Jefe de Negocios  				1RA NOTIFICACION ESCRITA");
                t.NegritaCentroTL8("P.D. Recordamos que luego de 45 días de vencida una cuota, se da inicio a instancia judicial de recuperación, que generara costos y tiempo, tanto para su persona como para su garante.");
                t.fCentury("");
                string s2 = @"\tab \par \page";
                t.TL11(s2);
            }
            t.cierra();


            agregarTexto(t.L, !chkWord.Checked);
        }
        catch { }

    }
    //--------2DA NOTIFICACION DEUDOR---------------------
    private void Imp2DANotDeudor(string NumNotificacion)
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            clsTexto t = new clsTexto();

            DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad from sifv_sucursales where codigo_sucursal =" + objUse.SCodSuc, out sError));
            string ciudad = d1.Tables[0].Rows[0][0].ToString().Trim();

            string sNotificacion = "";
            string sEstadoNot = "";

            DataSet dt1 = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_DATOS_SOCIO(((objUsario)Session["usuarios"]).SCodigoEmp,
                                txtNumeroCredito.Text, ((objUsario)Session["usuarios"]).SCodigoUser, out sNotificacion, out sEstadoNot, out sError);


            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).p_imp_notificaciones(objUse.SCodigoEmp, txtNumeroCredito.Text, txtCodigoSocio.Text, NumNotificacion, out sError);//

            t.fCentury("");
            t.TL11("");
            //t.derecha(ciudad + ", " + System.DateTime.Now.ToString("dd/MM/yyyy"));//"{0:ddd, MMM d, yyyy}"System.DateTime.Now.ToShortDateString()
            t.derecha(ciudad + ", " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " del " + System.DateTime.Now.Year);
            t.salto();
            t.salto();

            t.subtitulo("");

            t.normal("");
            t.TL11("SOCIO (A)");
            t.salto();
            t.negritaTL11(dt.Tables[0].Rows[0]["SOCIO_NOMBRE"].ToString());
            t.salto();
            t.TL11("DIRECCIÓN:");
            t.negritaTL11(dt.Tables[0].Rows[0]["direccion"].ToString());
            t.salto();
            t.TL11("REFERENCIA:");
            t.negritaTL11(dt.Tables[0].Rows[0]["REFERENCIA"].ToString());
            t.salto();
            t.TL11(t.igualaDer("TELEFONO:" + dt.Tables[0].Rows[0]["TELEFONO"].ToString(), 30) + "CELULAR:" + dt.Tables[0].Rows[0]["CELULAR"].ToString());

            t.salto();
            t.salto();
            t.TL11("");
            t.bloque("De mis consideraciones:");

            t.bloque("La Cooperativa de Ahorro y Crédito CREA Ltda. en razón de la mora generada por Usted al no pagar el crédito concedido por nuestra institución el cual esta vencido por un valor de  " + dt.Tables[1].Rows[0]["MORA"].ToString() + "  DOLARES AMERICANOS, con " + dt.Tables[0].Rows[0]["DIAS_MORA"].ToString() + " DIAS DE ATRASO; me permito invitarle a cancelar lo adeudado más el costo de $8,00 de esta notificación, pago que debe ser realizado en el plazo de CUARENTA Y OCHO HORAS.");

            t.bloque("De no ocurrir lo solicitado, nos veremos obligados a iniciar el proceso pre-judicial respectivo, el mismo que puede dar las pautas para que su crédito sea declarado en vencimiento total; la Cooperativa no quiere causarle molestias, por lo que esperamos su comprensión y de esta manera evitar gastos e inconvenientes.");

            t.bloque("Este documento será enviado a su garante, para conocimiento de su situación actual.");

            t.centro("Atentamente.");
            t.salto();
            t.salto();
            t.negritaTL11("");
            t.centro("Proceso de Cobranzas");
            t.salto();
            t.centro("COAC CREA");
            t.salto();
            t.salto();
            t.salto();

            t.bloque("C/C Asesor Legal					2DA. NOTIFICACION ESCRITA");
            t.negritaTL8("");
            t.negritaTL8("P.D. Recordamos que luego de 45 días de vencida una cuota, se da inicio a instancia judicial de recuperación, que generara costos y tiempo, tanto para su persona como para su garante.");
            t.salto();
            t.negritaTL8("Para contacto inmediato solicitamos comunicarse con el Eco. Pablo Álvarez A. #0981865193");
            t.cierra();

            agregarTexto(t.L, !chkWord.Checked);
        }
        catch { }

    }


    //------------2DA NOTIFICACION GARANTES-------

    private void Imp2DANotGarantes(List<string> socio, List<string> direcc, List<string> telef, string garanteDe, string NumNotificacion)
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            clsTexto t = new clsTexto();

            DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad from sifv_sucursales where codigo_sucursal =" + objUse.SCodSuc, out sError));
            string ciudad = d1.Tables[0].Rows[0][0].ToString().Trim();

            /*string sNotificacion = "";
            string sEstadoNot = "";

            DataSet dt1 = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_DATOS_SOCIO(((objUsario)Session["usuarios"]).SCodigoEmp,
                                txtNumeroCredito.Text, ((objUsario)Session["usuarios"]).SCodigoUser, out sNotificacion, out sEstadoNot, out sError);*/


            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).p_imp_notificaciones(objUse.SCodigoEmp, txtNumeroCredito.Text, txtCodigoSocio.Text, NumNotificacion, out sError);
            //socio.Count
            for (int i = 0; i < 2; i++)
            {
                t.fCentury("");
                t.TL11("");

                //t.derecha(ciudad + ", " + System.DateTime.Now.ToString("dd/MM/yyyy"));//"{0:ddd, MMM d, yyyy}"System.DateTime.Now.ToShortDateString()
                t.derecha(ciudad + ", " + System.DateTime.Now.Day + " de " + System.DateTime.Now.ToString("MMMM") + " del " + System.DateTime.Now.Year);
                t.salto();
                t.salto();

                t.subtitulo("");

                t.normal("");
                //t.TL11("SOCIO(A)");
                t.TL11("GARANTE:");
                t.salto();
                //t.negritaTL11("" + i);
                t.negritaTL11("" + socio[i]);
                t.salto();
                t.TL11("GARANTE DE:");
                t.negritaTL11("" + garanteDe);
                t.salto();
                t.TL11("DIRECCION:");
                //t.negritaTL11("" + i);
                t.negritaTL11("" + direcc[i]);
                t.salto();
                t.TL11("TELEFONO:");
                //t.negritaTL11("" + i);
                t.negritaTL11("" + telef[i]);

                t.salto();
                t.salto();
                t.TL11("");
                t.bloque("De mis consideraciones:");

                t.bloque("La Cooperativa de Ahorro y Crédito CREA Ltda. en razón de la mora generada por SU GARANTIZADO al no pagar el crédito concedido por nuestra institución, el cual esta vencido por un valor de " + dt.Tables[1].Rows[0]["MORA"].ToString() + " DOLARES AMERICANOS, con " + dt.Tables[0].Rows[0]["DIAS_MORA"].ToString() + " DIAS DE ATRASO; me permito invitarle a cancelar lo adeudado más el costo de $6,00, pago que debe ser realizado en el plazo de CUARENTA Y OCHO HORAS a partir de la recepción de esta notificación.");

                t.bloque("De no ocurrir lo solicitado, nos veremos obligados a iniciar el proceso pre-judicial respectivo, el mismo que puede dar las pautas para que su crédito sea declarado en vencimiento total; la Cooperativa no quiere causarle molestias, por lo que esperamos su comprensión y de esta manera evitar gastos e inconvenientes.");

                t.bloque("Este documento está en pleno conocimiento de su GARANTIZADO.");

                t.centro("Atentamente.");
                t.salto();
                t.salto();

                t.negritaTL11("");
                t.centro("Proceso de Cobranzas");
                t.salto();
                t.centro("COAC CREA");
                t.salto();
                t.salto();
                t.salto();

                t.bloque("C/C Asesor Legal					2DA. NOTIFICACION ESCRITA");
                t.negritaTL8("");
                t.negritaTL8("P.D. Recordamos que luego de 45 días de vencida una cuota, se da inicio a instancia judicial de recuperación, que generara costos y tiempo, tanto para su persona como para su garante.");
                t.salto();
                t.negritaTL8("Para contacto inmediato solicitamos comunicarse con el Eco. Pablo Álvarez #0981865193");

                string s2 = @"\tab \par \page";
                t.TL11(s2);


            }
            t.cierra();
            agregarTexto(t.L, !chkWord.Checked);
        }
        catch (Exception ex)
        {

        }
    }


    /***************************************************************************************************************************************************
     * *************************************************************************************************************************************************/

    protected void Button2_Click(object sender, EventArgs e)
    {
        imprimir1();
    }

    private void imprimir2(List<string> socio, List<string> direcc, List<string> telef, string garanteDe)
    {//
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            clsTexto t = new clsTexto();

            DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad from sifv_sucursales where codigo_sucursal =" + objUse.SCodSuc, out sError));
            string ciudad = d1.Tables[0].Rows[0][0].ToString().Trim();

            for (int i = 0; i < socio.Count; i++)
            {
                t.fTahoma("");

                t.negrita("");
                t.centro("SEGUNDA NOTIFICACIÓN ESCRITA: A GARANTES DE SOCIO EN MORA ");
                t.salto();
                t.titulo(objUse.SNomEmp);

                t.negrita("");
                t.derecha("FECHA NOTIFICACIÓN: " + ciudad + ", " + System.DateTime.Now.ToShortDateString());
                t.salto();
                t.salto();

                t.subtitulo("");

                t.normal("");
                t.normal("SOCIO(A): " + socio[i]);
                t.salto();

                t.normal(" GARANTE DE: " + garanteDe);
                t.salto();

                t.normal(" DIRECCIÓN: " + direcc[i]);
                t.salto();

                t.normal(" TELÉFONO: " + telef[i]);
                t.salto();
                t.salto();

                t.normal("De mis consideraciones :");
                t.salto();
                t.salto();

                t.bloque("El departamento de Cobranza y Legal de la " + objUse.SNomEmp + " en razón de la mora generada por su garantizado, al no pagar puntualmente las cuotas del crédito concedido por nuestra institución esta vencido. SE LE CITA de manera (urgente) extraordinaria hacia (a) las instalaciones de la institución el día __________________________________________ para llegar a consensos puntuales acerca de los problemas generados en la cancelación irregular de estas cuotas.");

                t.bloque("De no ocurrir lo solicitado nos veremos obligados a continuar el proceso judicial respectivo, lo que conlleva a la cancelación total del crédito; la Cooperativa no quiere causarle molestias, ni gastos innecesarios, por lo que esperamos su comprensión y de esta manera evitar gastos e inconvenientes.");
                t.salto();

                t.normal("Atentamente:");
                t.salto();
                t.salto();
                t.salto();

                t.normal(objUse.SNomApe);
                t.salto();

                t.normal("DEPARTAMENTO DE COBRANZAS");
                t.salto();
                t.salto();
                t.salto();
                t.salto();
                t.salto();
                t.salto();
                t.salto();
                t.salto();
                t.salto();
                t.salto();
                t.salto();

            }

            t.cierra();

            agregarTexto(t.L, !chkWord.Checked);
        }
        catch (Exception ex)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + ex.Message + "');", true);
        }
    }


    #endregion


    protected void cmdImprimir_Click(object sender, EventArgs e)
    {
        //if (cmbTiposNotificaciones.SelectedValue.Equals("E1"))
        //    // (cmbNotificacion.SelectedValue.Equals("E1"))
        //    imprimir1();
        //else if (cmbTiposNotificaciones.SelectedValue.Equals("E2"))
        //    //(cmbNotificacion.SelectedValue.Equals("E2"))
        //{
        //    List<string> socios = new List<string>();
        //    List<string> direcc = new List<string>();
        //    List<string> telef = new List<string>();

        //    for (int i = 0; i < grdGarantes.Rows.Count; i++)
        //    {
        //        socios.Add(grdGarantes.Rows[i].Cells[2].Text);
        //        direcc.Add(grdGarantes.Rows[i].Cells[3].Text);
        //        telef.Add(grdGarantes.Rows[i].Cells[4].Text);
        //    }

        //    imprimir2(socios, direcc, telef, txtNombreSocio.Text);
        //}

        if (cmbTiposNotificaciones.SelectedValue.Equals("4"))//SON SOLO AL DEUDOR
            //imprimir1();
            Imprime1raNotDeudor(txtNotificacion.Text);
        else if (cmbTiposNotificaciones.SelectedValue.Equals("5"))
        {

            List<string> socios = new List<string>();
            List<string> direcc = new List<string>();
            List<string> telef = new List<string>();

            for (int i = 0; i < grdGarantes.Rows.Count; i++)
            {
                socios.Add(grdGarantes.Rows[i].Cells[2].Text);
                direcc.Add(grdGarantes.Rows[i].Cells[3].Text);
                telef.Add(grdGarantes.Rows[i].Cells[4].Text);
            }
            Imp1raNotiGarante(socios, direcc, telef, txtNombreSocio.Text, txtNotificacion.Text);
            /*imprimir2(socios, direcc, telef, txtNombreSocio.Text);*/
        }

        else if (cmbTiposNotificaciones.SelectedValue.Equals("10"))
        {
            Imp2DANotDeudor(txtNotificacion.Text);
        }
        else if (cmbTiposNotificaciones.SelectedValue.Equals("6"))
        {
            List<string> socios = new List<string>();
            List<string> direcc = new List<string>();
            List<string> telef = new List<string>();

            for (int i = 0; i < grdGarantes.Rows.Count; i++)
            {
                socios.Add(grdGarantes.Rows[i].Cells[2].Text);
                direcc.Add(grdGarantes.Rows[i].Cells[3].Text);
                telef.Add(grdGarantes.Rows[i].Cells[4].Text);
            }

            Imp2DANotGarantes(socios, direcc, telef, txtNombreSocio.Text, txtNotificacion.Text);
        }

    }
    protected void txtCodTipoNotifica_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbTiposNotificaciones.SelectedValue = txtCodTipoNotifica.Text;
            cmbTiposNotificaciones_SelectedIndexChanged(null, null);
        }
        catch
        {
            txtCodTipoNotifica.Text = "";
        }
    }


    protected void cmbTiposNotificaciones_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sValor;
        txtCodTipoNotifica.Text = cmbTiposNotificaciones.SelectedValue;

        DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaTiposNotificaValor(out sError);
        //T o P SON ENTREGADOS
        //E SON PENDIENTES
        for (int j = 0; j < dt.Tables[0].Rows.Count; j++)
        {
            if (txtCodTipoNotifica.Text.Trim().Equals(dt.Tables[0].Rows[j]["codigo_notificacion"]))
            {
                sValor = dt.Tables[0].Rows[j]["valor"].ToString();
                txtValor.Text = Convert.ToDecimal(sValor.ToString()).ToString("###,##0.00");

                lblTipoNotifi.Text = dt.Tables[0].Rows[j]["TIPO"].ToString();

                cmbEstado_SelectedIndexChanged(null, null);
            }
        }


    }
    protected void txtValor_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbTiposNotificaciones.SelectedValue = txtValor.Text;
            cmbTiposNotificaciones_SelectedIndexChanged(null, null);
        }
        catch
        {
            txtValor.Text = "";
        }
    }
    protected void cmbEstado_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (lblTipoNotifi.Text == "T" || lblTipoNotifi.Text == "P")
        {
            cmbEstado.SelectedValue = "R";
        }

        if (lblTipoNotifi.Text == "E")
        {
            cmbEstado.SelectedValue = "P";
        }
    }
    protected void grdNumTelSocioGaran_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            grdNumTelSocioGaran.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

            lblNumTel.Text = ((Label)grdNumTelSocioGaran.SelectedRow.FindControl("lblNumeroGRD")).Text;
            //192.168.0.251/clicktocall/index.php?targetNum=numeroalquesellama&sourceNum=numerodeextension
            lblDireccion.Text = "http://192.168.0.251/clicktocall/index.php?targetNum=" + lblNumTel.Text + "&sourceNum=" + lblExtension.Text;
            lnkDireccion.Text = lblDireccion.Text;
            //Response.Redirect(lblDireccion.Text);
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }
    }
    protected void lnkDireccion_Click(object sender, EventArgs e)
    {
        Response.Redirect(lblDireccion.Text);
    }

    protected void cmdImprimirCuadre_Click(object sender, EventArgs e)
    {
        try
        {
            string FechaCuadre = System.DateTime.Now.ToString("dd/MM/yyyy");
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsInformacion(objGen)).CargarDatosSql("select c.numero_credito, c.codigo_socio, nc.usuario_e, "
                                                                      + "(select f_nombre_socio(c.codigo_socio) from dual) nombres, "
                                                                      + "(select descripcion from sifv_sucursales "
                                                                      + "where codigo_sucursal = c.codigo_sucursal) sucursal, "
                                                                      + "(select descripcion from cred_tipos_notificaciones "
                                                                      + "where codigo_notificacion = nc.codigo_notificacion) as tipo_notifi, "
                                                                      + "to_char(nc.fecha_comp_pago,'dd/MM/yyyy') as fecha_comp_pago, nc.observaciones_e as observaciones_e "
                                                                      + "from cred_notificaciones_credito nc, cred_creditos c "
                                                                      + "where nc.numero_credito = c.numero_credito "
                                                                      + "and nc.usuario_e = " + objUse.SCodigoUser
                                                                      + "and trunc(nc.fecha) = '" + txtFechaI.Text + "'", out sError)); //to_date('01/07/2019','dd/mm/yyyy')"






            /*DataSet ds1 = ((new clsInformacion(objGen)).CargarDatosSql("SELECT USU_NOMBRES|| ' ' || USU_APELLIDOS  AS COORDINADOR "
                                                                      + "FROM SIFV_USUARIOS_SISTEMA "
                                                                      + "WHERE CODIGO_CARGO  = 44 AND ESTADO = 'A' AND ROWNUM=1", out sError));*/
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\GestionConbranzaNotif_" + sIP + ".pdf";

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

            PdfPTable tpag1 = new PdfPTable(7);
            tpag1.WidthPercentage = 100;
            tpag1.HorizontalAlignment = 0;
            float[] widthstpag1 = new float[] { .1f, .1f, .3f, .1f, .4f, .1f, .1f };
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

            PdfPTable tDetCert = new PdfPTable(7);
            tDetCert.WidthPercentage = 100;
            tDetCert.HorizontalAlignment = 0;
            float[] widthstDetCert = new float[] { .1f, .1f, .3f, .1f, .4f, .1f, .1f };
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

            PdfPCell celd = new PdfPCell(new Phrase("CUADRE DIARIO DE GESTION COBRANZA ", letratitulos));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 3;
            tcab.AddCell(celd);

            PdfPCell celd1 = new PdfPCell(new Phrase("Usuario :    " + objUse.SNomApe, letraFirmas));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_LEFT;
            celd1.Colspan = 3;
            tcab.AddCell(celd1);

            PdfPCell celd2 = new PdfPCell(new Phrase("Fecha Cuadre : " + Convert.ToDateTime(txtFechaI.Text).ToString("dd") + " de " + Convert.ToDateTime(txtFechaI.Text).ToString("MMMM") + " de " + Convert.ToDateTime(txtFechaI.Text).ToString("yyyy") + "\n\n\n", letraFirmas));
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

            PdfPCell celd10 = new PdfPCell(new Phrase("F.Compromiso", letraTabla));
            celd10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd10.HorizontalAlignment = Element.ALIGN_CENTER;
            tpag1.AddCell(celd10);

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

                    PdfPCell celDetCert1 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["NOMBRES"].ToString(), letravalor));
                    celDetCert1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCert1.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celDetCert2 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["SUCURSAL"].ToString(), letravalor));
                    celDetCert2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCert2.HorizontalAlignment = Element.ALIGN_CENTER;

                    PdfPCell celDetCert3 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["observaciones_e"].ToString(), letravalor));
                    celDetCert3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCert3.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celDetCert4 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["TIPO_NOTIFI"].ToString(), letravalor));
                    celDetCert4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCert4.HorizontalAlignment = Element.ALIGN_CENTER;

                    PdfPCell celDetCert5 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["fecha_comp_pago"].ToString(), letravalor));
                    celDetCert5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celDetCert5.HorizontalAlignment = Element.ALIGN_CENTER;

                    tDetCert.AddCell(celDetCert);
                    tDetCert.AddCell(celDetCertCta);
                    tDetCert.AddCell(celDetCert1);
                    tDetCert.AddCell(celDetCert2);
                    tDetCert.AddCell(celDetCert3);
                    tDetCert.AddCell(celDetCert4);
                    tDetCert.AddCell(celDetCert5);

                }

                PdfPCell celda = new PdfPCell((tDetCert));
                celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celda.HorizontalAlignment = Element.ALIGN_CENTER;
                celda.BorderWidth = 1f;
                celda.Colspan = 5;
                tRecuadro.AddCell(celda);

                Doc.Add(tRecuadro);

                /*if (((objUsario)Session["usuarios"]).SCodigoUser == "682" || ((objUsario)Session["usuarios"]).SCodigoUser == "872" ||
                    ((objUsario)Session["usuarios"]).SCodigoUser == "816" || ((objUsario)Session["usuarios"]).SCodigoUser == "1101" ||
                    ((objUsario)Session["usuarios"]).SCodigoUser == "1132" || ((objUsario)Session["usuarios"]).SCodigoUser == "1065" ||
                    ((objUsario)Session["usuarios"]).SCodigoUser == "1021" || ((objUsario)Session["usuarios"]).SCodigoUser == "1023" ||
                    ((objUsario)Session["usuarios"]).SCodigoUser == "970")*/

                if (((objUsario)Session["usuarios"]).SCodigoUser == "682" || ((objUsario)Session["usuarios"]).SCodigoUser == "1132" ||
                    ((objUsario)Session["usuarios"]).SCodigoUser == "1101" || ((objUsario)Session["usuarios"]).SCodigoUser == "1253" ||
                    ((objUsario)Session["usuarios"]).SCodigoUser == "1275" || ((objUsario)Session["usuarios"]).SCodigoUser == "1324")
                {
                    PdfPCell celda1 = new PdfPCell(new Phrase("\n___________________________________\n\n"
                        + "Usuario Asistente Contac Center\n"
                    + objUse.SNomApe, letraFirmas));
                    celda1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celda1.HorizontalAlignment = Element.ALIGN_CENTER;
                    tpag3.AddCell(celda1);

                    PdfPCell celda2 = new PdfPCell(new Phrase(" ", letraFirmas));
                    celda2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celda2.HorizontalAlignment = Element.ALIGN_LEFT;
                    tpag3.AddCell(celda2);

                    PdfPCell celda3 = new PdfPCell(new Phrase("\n___________________________________\n\n"
                        + "Supervisor de Contac Center\n"
                    + "Vasquez Alvarez Monica Andrea", letraFirmas));
                    celda3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celda3.HorizontalAlignment = Element.ALIGN_CENTER;
                    tpag3.AddCell(celda3);
                }
                else
                {
                    DataSet ds1 = ((new clsInformacion(objGen)).CargarDatosSql(@"select * from(
                                                                                select us.codigo_usuario, us.usu_apellidos || ' ' || us.usu_nombres usuario, 'ALVARADO GRANDA FERNANDO' COORDINADOR, 'PREJUDICIAL' TIPO_USUARIO
                                                                                from coopcrea.sifv_usuarios_sistema us
                                                                                where us.codigo_usuario in (120,748 ,1218  ,873 ,1001  ,1229  ,1208  ,1186  ,876 ,173 ,770 ,726 ,1287  ,
                                                                                849 ,750 ,769 ,766 ,702 ,1197  ,1067  ,779 ,1209  ,1124  ,754 ,1231  ,1185  ,763 ,768 ,161, 1319)

                                                                                union

                                                                                select us.codigo_usuario, us.usu_apellidos || ' ' || us.usu_nombres usuario, 'JARAMILLO MACANCELA FELIPE' COORDINADOR, 'JUDICIAL' TIPO_USUARIO
                                                                                from coopcrea.sifv_usuarios_sistema us
                                                                                where us.codigo_usuario in (1098, 1020, 1087, 1228, 1047, 1188, 544, 1304,1400)
                                                                                ) tab where codigo_usuario = " + objUse.SCodigoUser, out sError));
                    if (ds1.Tables[0].Rows.Count == 0)
                    {
                        Doc.Close();
                        OKMessageBox1.ShowMessage("Error : No existe cargo de Supervisor de Cobranzas");
                        return;
                    }

                    PdfPCell celda1 = new PdfPCell(new Phrase("\n___________________________________\n\n"
                        + "Usuario Ejecutivo de Cobranzas\n"
                    + objUse.SNomApe, letraFirmas));
                    celda1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celda1.HorizontalAlignment = Element.ALIGN_CENTER;
                    tpag3.AddCell(celda1);

                    PdfPCell celda2 = new PdfPCell(new Phrase(" ", letraFirmas));
                    celda2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celda2.HorizontalAlignment = Element.ALIGN_LEFT;
                    tpag3.AddCell(celda2);

                    PdfPCell celda3 = new PdfPCell(new Phrase("\n___________________________________\n\n"
                    + "Coordinador de Cobranzas\n"
                    + ds1.Tables[0].Rows[0]["COORDINADOR"].ToString(), letraFirmas));
                    celda3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celda3.HorizontalAlignment = Element.ALIGN_CENTER;
                    tpag3.AddCell(celda3);
                }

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
            OKMessageBox1.ShowMessage("No se puede ejecutar la impresión de este Documento, revise los datos ingresados. " + ex);
        }

    }
    protected void txtFechComproPago_TextChanged(object sender, EventArgs e)
	{
        lblfechaCompromiso.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        //if (Convert.ToDateTime(txtFechComproPago.Text) < Convert.ToDateTime(lblfechaCompromiso.Text))
        //{
        //    txtFechComproPago.Text = "";
        //    txtFechComproPago.Focus();
        //    OKMessageBox1.ShowMessage("Fecha Ingresada no puede ser menor a la fecha actual..");
        //    return;
        //}

    }

	protected void txtValorExJud_TextChanged(object sender, EventArgs e)
	{
        try
        {
            cmbTiposNotificacionesExJud.SelectedValue = txtValor.Text;
            cmbTiposNotificacionesExJud_SelectedIndexChanged(null, null);
        }
        catch
        {
            txtValor.Text = "";
        }
    }

	protected void txtCodTipoNotificaExJud_TextChanged(object sender, EventArgs e)
	{
        try
        {
            cmbTiposNotificacionesExJud.SelectedValue = txtCodTipoNotifica.Text;
            cmbTiposNotificacionesExJud_SelectedIndexChanged(null, null);
        }
        catch
        {
            txtCodTipoNotificaExJud.Text = "";
        }
    }

	protected void cmbTiposNotificacionesExJud_SelectedIndexChanged(object sender, EventArgs e)
	{
        string sValor;
        txtCodTipoNotificaExJud.Text = cmbTiposNotificacionesExJud.SelectedValue;

		DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaTiposNotificaValor(out sError);
		//T o P SON ENTREGADOS
		//E SON PENDIENTES
		for (int j = 0; j < dt.Tables[0].Rows.Count; j++)
		{
			if (txtCodTipoNotificaExJud.Text.Trim().Equals(dt.Tables[0].Rows[j]["codigo_notificacion"]))
			{
				sValor = dt.Tables[0].Rows[j]["valor"].ToString();
				txtValorExJud.Text = Convert.ToDecimal(sValor.ToString()).ToString("###,##0.00");

				lblTipoNotifiExJud.Text = dt.Tables[0].Rows[j]["TIPO"].ToString();

				cmbEstadoExJud_SelectedIndexChanged(null, null);
			}
		}
	}

	protected void txtFechComproPagoExJud_TextChanged(object sender, EventArgs e)
	{
        lblfechaCompromisoExJud.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        //if (Convert.ToDateTime(txtFechComproPagoExJud.Text) < Convert.ToDateTime(lblfechaCompromisoExJud.Text))
        //{
        //    txtFechComproPagoExJud.Text = "";
        //    txtFechComproPagoExJud.Focus();
        //    OKMessageBox1.ShowMessage("Fecha Ingresada no puede ser menor a la fecha actual..");
        //    return;
        //}
    }

    protected void cmbEstadoExJud_SelectedIndexChanged(object sender, EventArgs e)
	{
        if (lblTipoNotifiExJud.Text == "T" || lblTipoNotifiExJud.Text == "P" || lblTipoNotifiExJud.Text == "E")
        {
            cmbEstadoExJud.SelectedValue = "R";
        }

        //if (lblTipoNotifiExJud.Text == "E")
        //{
        //    cmbEstadoExJud.SelectedValue = "P";
        //}
    }

	protected void grdNumTelSocioGaranExJud_SelectedIndexChanged(object sender, EventArgs e)
	{
        try
        {
            grdNumTelSocioGaranExJud.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

            lblNumTelExJud.Text = ((Label)grdNumTelSocioGaranExJud.SelectedRow.FindControl("lblNumeroGRD")).Text;
            //192.168.0.251/clicktocall/index.php?targetNum=numeroalquesellama&sourceNum=numerodeextension
            lblDireccionExJud.Text = "http://192.168.0.251/clicktocall/index.php?targetNum=" + lblNumTelExJud.Text + "&sourceNum=" + lblExtensionExJud.Text;
            lnkDireccionExJud.Text = lblDireccionExJud.Text;
            //Response.Redirect(lblDireccion.Text);
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }

    }

    protected void lnkDireccionExJud_Click(object sender, EventArgs e)
	{
        Response.Redirect(lblDireccionExJud.Text);
    }

	protected void cmdNuevaExJud_Click(object sender, EventArgs e)
	{
        Response.Redirect("~/Credito/notificaciones.aspx");
        //txtNotificacion.Text = "";
        ////cmbTiposNotificaciones.SelectedValue = "1";
        ////cmbNotificacion.SelectedValue="E1";
        //txtValor.Text = "";
        //txtObservaciones.Text = "";

    }

    protected void cmdGrabarExJud_Click(object sender, EventArgs e)
	{
        string numNoti = "";
        try
        {
            cmdGrabar.Enabled = true;
            string FechaNoti;
            if (txtFechComproPagoExJud.Text.Length == 0)
            {
                FechaNoti = "01/01/1900";
            }
            else
            {
                FechaNoti = txtFechComproPagoExJud.Text;
            }
            //if (txtFechComproPagoExJud.Text.Length != 0)
            //{

            lblfechaCompromisoExJud.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

			//if (Convert.ToDateTime(txtFechComproPagoExJud.Text) < Convert.ToDateTime(lblfechaCompromisoExJud.Text))
			//{
			//	OKMessageBox1.ShowMessage("Fecha de Compromiso de Pago Ingresada no puede ser menor a la fecha actual..");
			//	return;
			//}

			if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).GrabarP_GRABAR_NOTIFICACION(txtNumeroCreditoExjud.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, txtValorExJud.Text,
							txtObservacionesExJud.Text, ((objUsario)Session["usuarios"]).SCodigoUser, txtCapitaMoraExJud.Text, txtValorMoraExJud.Text, txtDiasMoraExJud.Text, "R",
							cmbTiposNotificacionesExJud.SelectedValue.ToString(), FechaNoti, out numNoti, out PVError, out sError))
			{
				if (PVError.Length == 0)
				{
					cmdBuscaCreditoExJud_Click(null, null);
					OKMessageBox1.ShowMessage("Grabo Satisfactoriamente...");
					txtNotificacionExJud.Text = numNoti;
					cmdGrabarExJud.Enabled = false;
					cmdImprimirExJud.Enabled = true;
				}
				else
				{
					
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GRABAR NOTIFICACION", PVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GRABAR NOTIFICACION ");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABAR NOTIFICACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR NOTIFICACION ");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
			//}
			//else
			//{
			//    OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha de Compromiso de Pago...");
			//}
		}
		catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRABAR NOTIFICACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GRABAR NOTIFICACION ");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    protected void cmdImprimirExJud_Click(object sender, EventArgs e)
	{
        //if (cmbTiposNotificaciones.SelectedValue.Equals("E1"))
        //    // (cmbNotificacion.SelectedValue.Equals("E1"))
        //    imprimir1();
        //else if (cmbTiposNotificaciones.SelectedValue.Equals("E2"))
        //    //(cmbNotificacion.SelectedValue.Equals("E2"))
        //{
        //    List<string> socios = new List<string>();
        //    List<string> direcc = new List<string>();
        //    List<string> telef = new List<string>();

        //    for (int i = 0; i < grdGarantes.Rows.Count; i++)
        //    {
        //        socios.Add(grdGarantes.Rows[i].Cells[2].Text);
        //        direcc.Add(grdGarantes.Rows[i].Cells[3].Text);
        //        telef.Add(grdGarantes.Rows[i].Cells[4].Text);
        //    }

        //    imprimir2(socios, direcc, telef, txtNombreSocio.Text);
        //}

        if (cmbTiposNotificacionesExJud.SelectedValue.Equals("4"))//SON SOLO AL DEUDOR
            //imprimir1();
            Imprime1raNotDeudor(txtNotificacionExJud.Text);
        else if (cmbTiposNotificacionesExJud.SelectedValue.Equals("5"))
        {

            List<string> socios = new List<string>();
            List<string> direcc = new List<string>();
            List<string> telef = new List<string>();

            for (int i = 0; i < grdGarantesExJud.Rows.Count; i++)
            {
                socios.Add(grdGarantesExJud.Rows[i].Cells[2].Text);
                direcc.Add(grdGarantesExJud.Rows[i].Cells[3].Text);
                telef.Add(grdGarantesExJud.Rows[i].Cells[4].Text);
            }
            Imp1raNotiGarante(socios, direcc, telef, txtNombreSocioExJud.Text, txtNotificacionExJud.Text);
            /*imprimir2(socios, direcc, telef, txtNombreSocio.Text);*/
        }

        else if (cmbTiposNotificacionesExJud.SelectedValue.Equals("10"))
        {
            Imp2DANotDeudor(txtNotificacionExJud.Text);
        }
        else if (cmbTiposNotificacionesExJud.SelectedValue.Equals("6"))
        {
            List<string> socios = new List<string>();
            List<string> direcc = new List<string>();
            List<string> telef = new List<string>();

            for (int i = 0; i < grdGarantesExJud.Rows.Count; i++)
            {
                socios.Add(grdGarantesExJud.Rows[i].Cells[2].Text);
                direcc.Add(grdGarantesExJud.Rows[i].Cells[3].Text);
                telef.Add(grdGarantesExJud.Rows[i].Cells[4].Text);
            }

            Imp2DANotGarantes(socios, direcc, telef, txtNombreSocioExJud.Text, txtNotificacionExJud.Text);
        }

    }

    protected void cmdBuscaCreditoExJud_Click(object sender, EventArgs e)
	{
        try
        {
            string sNotificacion, sEstadoNot;
            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_DATOS_SOCIO(((objUsario)Session["usuarios"]).SCodigoEmp,
                                    txtNumeroCreditoExjud.Text, ((objUsario)Session["usuarios"]).SCodigoUser, out sNotificacion, out sEstadoNot, out sError);
            if (sError.Length == 0)
            {
                txtFechaExJud.Text = dt.Tables[0].Rows[0]["fecha"].ToString();
                txtProductoExJud.Text = dt.Tables[0].Rows[0]["codigo_producto"].ToString();
                txtNombreProductoExJud.Text = dt.Tables[0].Rows[0]["producto"].ToString();
                txtMonedaExJud.Text = dt.Tables[0].Rows[0]["codigo_moneda"].ToString();
                txtNomMonedaExJud.Text = dt.Tables[0].Rows[0]["moneda"].ToString();
                txtCodigoSocioExJud.Text = dt.Tables[0].Rows[0]["codigo_socio"].ToString();
                txtNombreSocioExJud.Text = dt.Tables[0].Rows[0]["socio"].ToString();
                txtNumArchivoExJud.Text = dt.Tables[0].Rows[0]["SECUENCIA_ARCH_SOLI"].ToString();
                txtDireccionExJud.Text = dt.Tables[0].Rows[0]["direccion"].ToString();
                txtCelularExJud.Text = dt.Tables[0].Rows[0]["telefono"].ToString();
                txtCedulaExJud.Text = dt.Tables[0].Rows[0]["cedula"].ToString();
                txtCapitaMoraExJud.Text = dt.Tables[0].Rows[0]["cap_mora"].ToString();
                txtValorCapitalExJud.Text = dt.Tables[0].Rows[0]["CANT_SOLI"].ToString();
                txtSaldoCapitalExJud.Text = dt.Tables[0].Rows[0]["sal_cap"].ToString();
                txtValorMoraExJud.Text = dt.Tables[0].Rows[0]["mora"].ToString();
                txtDiasMoraExJud.Text = dt.Tables[0].Rows[0]["dias"].ToString();
                txtCostosJudicialesExJud.Text = dt.Tables[0].Rows[0]["COSTO_JUDICIAL"].ToString();
                txtNombreUsuarioExJud.Text = dt.Tables[0].Rows[0]["usuario_nombres"].ToString();

                txtNumNot.Text = sNotificacion;
                //cmbEstado.SelectedValue = sEstadoNot;

                grdGarantesExJud.DataSource = dt.Tables[1];
                grdGarantesExJud.DataBind();
                grdNotificaciones.DataSource = dt.Tables[2];
                grdNotificaciones.DataBind();

                CargarNumerosTelefonicosNotJud();
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS SOCIO ");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS SOCIO ");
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