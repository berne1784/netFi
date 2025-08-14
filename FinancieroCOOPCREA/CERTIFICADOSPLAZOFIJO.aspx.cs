using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using Neodynamic.SDK.Web;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Diagnostics;
using System.Net;
using CapaDeDatosCaja;
using CapaDeDatosSeguridades;
using CapaWebServicesREGCIVIL;
using CapaDeDatosSuministros;
using CapaDeValidacion;
using System.Text.RegularExpressions;
using CapaDatosWhatsApp;
using System.Runtime.Remoting;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sPvError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    string sCodigoOpcion = "C5_F_CAJ04_CD";
    string sSubCodigo = "CERTIFICADO_PLAZO_FIJO";
    string sMensaje;
    const string CLASE_POLIZA = "N";
    const string CODIGO_OPCION = "C5_F_CAJ04_CD";


    clsRegistroCivil ClaseRegistroCIVIL = new clsRegistroCivil();

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    protected void Page_Load(object sender, EventArgs e)
    {
        preparaImpresionNeo();

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");


        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb2_OkButtonPressed);
        OKMessageBox3.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb3_OkButtonPressed);
        OKMessageBox4.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb4_OkButtonPressed);
        OKMessageBox5.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb5_OkButtonPressed);
        OKMessageBox6.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb6_OkButtonPressed);

        SINOMessageBox3.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI3ButtonPressed);
        SINOMessageBox3.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO3ButtonPressed);

        SINOMessageBox4.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI4ButtonPressed);
        SINOMessageBox4.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO4ButtonPressed);



        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            //chkModificarTasa.Visible = false;
            chkRenovacion.Visible = false;
            div_Exception.Visible = false;
            divAutorizacionNuevo.Visible = false;

            txtCodigoPolizaCancelada.Enabled = false;
            txtCoditoTipoPoliza.Enabled = false;
            ddlTpoPoliza.Enabled = false;
            TabContainer1.ActiveTabIndex = 0;
            optNoSocio.Visible = false;
            divObsTasa.Visible = false;
            btnDocumentos.Enabled = false;
            txtCodRef.Enabled = false;
            //cmbUsuarios.Enabled = false;

            DataSet dt1 = (new clsInformacion((objGeneral)Session["servidor"])).CargarMoneda(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            lstMoneda.DataTextField = "descripcion_moneda";
            lstMoneda.DataValueField = "codigo_moneda";
            lstMoneda.DataSource = dt1.Tables[0];
            lstMoneda.DataBind();
            lstMoneda_SelectedIndexChanged(null, null);
            txtFechaCaptacion.Text = System.DateTime.Now.ToString();
            txtFechaCesion.Attributes.Add("readonly", "readonly");
            txtFechaCesionNoCliente.Attributes.Add("readonly", "readonly");
            cmdNuevoCertificado_Click(null, null);

            txtCapital.Attributes.Add("style", "TEXT-ALIGN: right");
            txtDiasPlazo.Attributes.Add("style", "TEXT-ALIGN: right");
            txtTazaInteres.Attributes.Add("style", "TEXT-ALIGN: right");
            txtTotalInteres.Attributes.Add("style", "TEXT-ALIGN: right");
            txtTotalRetImpPagoInt.Attributes.Add("style", "TEXT-ALIGN: right");
            txtTotalTotal.Attributes.Add("style", "TEXT-ALIGN: right");
            txtTotalIntMensual.Attributes.Add("style", "TEXT-ALIGN: right");
            txtCertAportacion.Attributes.Add("style", "TEXT-ALIGN: right");

            string sCodigoS = ((objUsario)Session["usuarios"]).SCodSuc;
            string sCodigoE = ((objUsario)Session["usuarios"]).SCodigoEmp;

            DataSet dt = (new clsCaja((objGeneral)Session["servidor"])).ListaAsesoresPoliza(sCodigoE, sCodigoS, out sPvError, out sError);
            if (sError.Length == 0)
            {
                if (sPvError.Length == 0)
                {
                    cmbUsuarios.DataTextField = "nombres";
                    cmbUsuarios.DataValueField = "codigo_usuario";
                    cmbUsuarios.DataSource = dt.Tables[0];
                    cmbUsuarios.DataBind();

                    txtCodRef.Text = cmbUsuarios.SelectedValue.ToString();
                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTA ASESORES", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTA ASESORES");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA ASESORES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA ASESORES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            TipoPoliza(out sMensajeError, out sEtiqueta);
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

            ConsultaPermisosUsuarios(out sMensajeError, out sEtiqueta);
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

            PermisosAccionesUsuarios(out sMensajeError, out sEtiqueta);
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

            Parentesco(out sMensajeError, out sEtiqueta);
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

            //dtInfoSocio.PlazoFijoBeneficiariosDataTable dtDetalle = new dtInfoSocio.PlazoFijoBeneficiariosDataTable();
            //ViewState.Add("detalle", dtDetalle);

            lblCedula.Visible = false;
            lblBeneficiario.Visible = false;
            lblParentesco.Visible = false;
            txtCedulaRucRC.Visible = false;
            ddlParentesco.Visible = false;
            btnAgregar.Visible = false;
            lblModificaBeneficiario.Text = "n";

            dtInfoSocio.PlazoFijoBeneficiariosDataTable dtDetalle = new dtInfoSocio.PlazoFijoBeneficiariosDataTable();
            ViewState.Add("detalle", dtDetalle);
            Session["Habilita"] = null;
        }

        /*/////////////////////////////////////////////////////////////////////////////////////
        //////////////////////////////CODIGO AGREGADO//////////////////////////////////////////
         * ////////////////////////////////////////////////////////////////////////////////////*/
        lblCU.Text = Request.QueryString["valor1"];
        if (Page.Request.QueryString["valor1"] != null && !Page.IsPostBack)
        {
            txtSocio.Text = Request.QueryString["valor2"];
            btnRegEstEcono.Visible = true;
            if (txtSocio.Text.Trim().Length == 0)
            {
                limpia();
                return;
            }
            try
            {
                if (txtSecuencial.Text.Trim().Length == 0)
                {
                    cmbTipo.SelectedIndex = 0;
                    DataSet dt1 = (new clsInformacion((objGeneral)Session["servidor"])).Cargar_Cuenta_Socio_Certificados(((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text, txtSocio.Text, ((objUsario)Session["usuarios"]).SCodigoUser, out sPvError, out sError);
                    if (sError.Length == 0)
                    {
                        if (sPvError.Length == 0)
                        {
                            if (dt1.Tables[0].Rows.Count == 0)
                            {
                                txtSocio.Text = "";
                                txtNombreSocio.Text = "";
                                txtNumeroID.Text = "";
                                grdCuentas.DataSource = null;
                                grdCuentas.DataBind();
                                Panel2.Style.Add("display", "none");
                                sHabilitaBotones(false);
                                OKMessageBox1.ShowMessage("El socio no tiene ninguna cuenta asignada...");
                                return;
                            }

                            ddlTpoPoliza.SelectedValue = dt1.Tables[1].Rows[0]["tipo_poliza"].ToString();
                            ddlTpoPoliza_SelectedIndexChanged(null, null);

                            cmbUsuarios.SelectedValue = dt1.Tables[1].Rows[0]["usuario_asesor"].ToString();
                            cmbUsuarios_TextChanged(null, null);

                            txtTipoPersona.Text = dt1.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString();
                            txtNombreSocio.Text = dt1.Tables[1].Rows[0]["NOMBRES"].ToString();
                            txtNumeroID.Text = dt1.Tables[1].Rows[0]["MCLI_NUMERO_ID"].ToString();
                            grdCuentas.DataSource = dt1.Tables[0];
                            grdCuentas.DataBind();
                            Panel2.Style.Add("display", "");
                            sHabilitaBotones(true);

                            if (txtTipoPersona.Text.Trim().Equals("2"))
                            {
                                lblPorcentajes.Visible = true;
                                txtCodPorcentaje.Visible = true;
                                cmbPorcentajes.Visible = true;

                                DataSet dtPorcentaje = (new clsCertificados((objGeneral)Session["servidor"])).PorcentajeImpRenta(((objUsario)Session["usuarios"]).SCodigoEmp, CLASE_POLIZA, out sError);
                                cmbPorcentajes.DataSource = dtPorcentaje.Tables[0];
                                cmbPorcentajes.DataTextField = "DESCRIPCION";
                                cmbPorcentajes.DataValueField = "PORCENTAJE";
                                cmbPorcentajes.DataBind();

                                txtCodPorcentaje.Text = cmbPorcentajes.SelectedValue.ToString();

                            }
                            else
                            {
                                txtCodPorcentaje.Text = "2";
                                lblPorcentajes.Visible = false;
                                txtCodPorcentaje.Visible = false;
                                cmbPorcentajes.Visible = false;

                            }


                            //SetInitialRow();
                            txtCapital.Focus();
                        }
                        else
                        {
                            txtSocio.Text = "";
                            txtNombreSocio.Text = "";
                            txtNumeroID.Text = "";
                            grdCuentas.DataSource = null;
                            grdCuentas.DataBind();
                            Panel2.Style.Add("display", "none");
                            sHabilitaBotones(false);

                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS DEL SOCIO OTRAS FORMAS", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR DATOS DEL SOCIO OTRAS FORMAS");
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
                        txtSocio.Text = "";
                        txtNombreSocio.Text = "";
                        txtNumeroID.Text = "";
                        grdCuentas.DataSource = null;
                        grdCuentas.DataBind();
                        Panel2.Style.Add("display", "none");
                        sHabilitaBotones(false);

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS DEL SOCIO OTRAS FORMAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS DEL SOCIO OTRAS FORMAS");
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
                txtSocio.Text = "";
                txtNombreSocio.Text = "";
                txtNumeroID.Text = "";
                grdCuentas.DataSource = null;
                grdCuentas.DataBind();
                Panel2.Style.Add("display", "none");
                sHabilitaBotones(false);

                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS DEL SOCIO OTRAS FORMAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS DEL SOCIO OTRAS FORMAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            cmdCesionCertificado.Style.Add("display", "");
            cmdGrabarCertificado.Style.Add("display", "none");
            txtCapital.Style.Add("readonly", "readonly");
            txtDiasPlazo.Style.Add("readonly", "readonly");
            cmdReasignacion.Style.Add("display", "none");
            txtTazaInteres.Attributes.Add("readonly", "readonly");
            txtMoneda.Attributes.Add("readonly", "readonly");
            lstMoneda.Enabled = false;
            cmbTipo.Attributes.Add("display", "");
            lbltipo.Visible = true;
            cmbTipo.Enabled = false;
            //grdBeneficiario.Enabled = false;
            grdCuentas.Enabled = false;

            txtSecuencial.Text = Request.QueryString["valor3"];
            DataSet dt = (new clsCertificados((objGeneral)Session["servidor"])).CargarCertificado(
                                   ((objUsario)Session["usuarios"]).SCodigoEmp, txtSecuencial.Text, CLASE_POLIZA, out sError);


            txtSecuencial.Text = dt.Tables[0].Rows[0]["codigo_plazo"].ToString();
            txtCodigoCertificado.Text = dt.Tables[0].Rows[0]["numero_certificado"].ToString();
            txtMoneda.Text = dt.Tables[0].Rows[0]["codigo_moneda"].ToString();
            txtMoneda_TextChanged(null, null);

            cmbUsuarios.SelectedValue = dt.Tables[0].Rows[0]["codigo_usuario_asesor"].ToString();
            cmbUsuarios_TextChanged(null, null);

            txtSocio.Text = dt.Tables[0].Rows[0]["codigo_socio"].ToString();
            txtNombreSocio.Text = dt.Tables[0].Rows[0]["nombres"].ToString();
            txtNumeroID.Text = dt.Tables[0].Rows[0]["identificacion"].ToString();
            txtCapital.Text = dt.Tables[0].Rows[0]["capital"].ToString();
            txtDiasPlazo.Text = dt.Tables[0].Rows[0]["diasplazo"].ToString();
            cmbTipo.SelectedValue = dt.Tables[0].Rows[0]["forma_pago_interes"].ToString();
            txtTazaInteres.Text = dt.Tables[0].Rows[0]["tasa_interes"].ToString();
            chkRetencion.Checked = dt.Tables[0].Rows[0]["tiene_retencion"].ToString().Equals("N") ? false : true;
            chkRenovacion.Checked = dt.Tables[0].Rows[0]["renovacion"].ToString().Equals("N") ? false : true;
            txtTotalInteres.Text = dt.Tables[0].Rows[0]["interes"].ToString();
            txtTotalRetImpPagoInt.Text = dt.Tables[0].Rows[0]["retencion_imp_renta"].ToString();
            txtTotalTotal.Text = dt.Tables[0].Rows[0]["total"].ToString();
            txtTotalIntMensual.Text = dt.Tables[0].Rows[0]["interes_mensual"].ToString();
            txtFechaCaptacion.Text = dt.Tables[0].Rows[0]["fecha_captacion"].ToString();
            txtFechaVencimiento.Text = Convert.ToDateTime(dt.Tables[0].Rows[0]["fecha_vencimiento"].ToString()).ToShortDateString();
            lnkEstado.Text = dt.Tables[0].Rows[0]["estado"].ToString();
            grdCuentas.DataSource = dt.Tables[1];
            grdCuentas.DataBind();
            //SetInitialRow();

            //DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
            //DataRow drCurrentRow = null;
            //for (int i = 0; i < dt.Tables[2].Rows.Count; i++)
            //{
            //    drCurrentRow = dtCurrentTable.NewRow();
            //    drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
            //    dtCurrentTable.Rows[i]["nombre"] = dt.Tables[2].Rows[i]["nombres"].ToString();
            //    dtCurrentTable.Rows[i]["cedula"] = dt.Tables[2].Rows[i]["cedula"].ToString();
            //    dtCurrentTable.Rows[i]["parentesco"] = dt.Tables[2].Rows[i]["parentesco"].ToString();
            //    dtCurrentTable.Rows.Add(drCurrentRow);
            //}
            //grdBeneficiario.DataSource = dtCurrentTable;
            //grdBeneficiario.DataBind();

            grdbeneficiarios.DataSource = dt.Tables[2];
            grdbeneficiarios.DataBind();

            //SetPreviousData();
            cmdBuscarCertificado.Focus();



        }
        /*//////////////////////////////////////////////////////////////////////////////////
         ///////////////////////////////////////////////////////////////////////////////////
         ///////////////////////////////////////////////////////////////////////////////////*/
    }



    r2d2 r = new r2d2();
    private void preparaImpresionNeo()
    {
        if (WebClientPrint.ProcessPrintJob(Request))
        {
            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);
            string sUser = ((objUsario)Session["usuarios"]).SCodigoUser;
            //full path of the txt file to be printed
            string sIP = Request.UserHostAddress;
            string txtFilePath = r.pathTemp + @"temp\CertDepPf_" + sIP + ".doc";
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
    private void agregarTexto(List<string> L, bool q)
    {
        string sIP = Request.UserHostAddress;
        string fic = r.pathTemp + @"temp\CertDep_" + sIP + ".doc";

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
                Response.ContentType = "Application/doc";
                fic = "temp/" + "CertDep_" + sIP + ".doc";
                Response.Redirect(fic);
            }
            catch { }
        }
    }

    //private void SetInitialRow()
    //{
    //    DataTable dt = new DataTable();
    //    DataRow dr = null;

    //    //Define the Columns
    //    dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
    //    dt.Columns.Add(new DataColumn("nombre", typeof(string)));
    //    dt.Columns.Add(new DataColumn("cedula", typeof(string)));
    //    dt.Columns.Add(new DataColumn("parentesco", typeof(string)));

    //    //Add a Dummy Data on Initial Load
    //    dr = dt.NewRow();
    //    dr["RowNumber"] = 1;
    //    dt.Rows.Add(dr);

    //    //Store the DataTable in ViewState
    //    ViewState["CurrentTable"] = dt;
    //    //Bind the DataTable to the Grid
    //    //grdBeneficiario.DataSource = dt;
    //    //grdBeneficiario.DataBind();

    //}
    //private void AddNewRowToGrid()
    //{

    //    if (ViewState["CurrentTable"] != null)
    //    {
    //        DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
    //        DataRow drCurrentRow = null;

    //        if (dtCurrentTable.Rows.Count > 0)
    //        {
    //            drCurrentRow = dtCurrentTable.NewRow();
    //            drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
    //            //add new row to DataTable
    //            dtCurrentTable.Rows.Add(drCurrentRow);
    //            //Store the current data to ViewState
    //            ViewState["CurrentTable"] = dtCurrentTable;

    //            for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
    //            {
    //                //extract the DropDownList Selected Items
    //                TextBox box2 = (TextBox)grdBeneficiario.Rows[i].Cells[2].FindControl("txtNombreBeneficiario");
    //                TextBox box3 = (TextBox)grdBeneficiario.Rows[i].Cells[1].FindControl("txtCedula");
    //                TextBox box4 = (TextBox)grdBeneficiario.Rows[i].Cells[2].FindControl("txtParentesco");

    //                // Update the DataRow with the DDL Selected Items
    //                dtCurrentTable.Rows[i]["nombre"] = box2.Text;
    //                dtCurrentTable.Rows[i]["cedula"] = box3.Text;
    //                dtCurrentTable.Rows[i]["parentesco"] = box4.Text;

    //            }

    //            //Rebind the Grid with the current data
    //            grdBeneficiario.DataSource = dtCurrentTable;
    //            grdBeneficiario.DataBind();
    //        }
    //    }
    //    else
    //    {
    //        Response.Write("ViewState is null");
    //    }

    //    //Set Previous Data on Postbacks
    //    SetPreviousData();
    //}
    //private void SetPreviousData()
    //{
    //    int rowIndex = 0;
    //    if (ViewState["CurrentTable"] != null)
    //    {
    //        DataTable dt = (DataTable)ViewState["CurrentTable"];
    //        if (dt.Rows.Count > 0)
    //        {
    //            for (int i = 0; i < dt.Rows.Count; i++)
    //            {
    //                //Set the Previous Selected Items on Each DropDownList on Postbacks
    //                TextBox box2 = (TextBox)grdBeneficiario.Rows[i].Cells[2].FindControl("txtNombreBeneficiario");
    //                TextBox box3 = (TextBox)grdBeneficiario.Rows[i].Cells[1].FindControl("txtCedula");
    //                TextBox box4 = (TextBox)grdBeneficiario.Rows[i].Cells[2].FindControl("txtParentesco");


    //                if (i < dt.Rows.Count - 1)
    //                {
    //                    box2.Text = dt.Rows[i]["nombre"].ToString();
    //                    box3.Text = dt.Rows[i]["cedula"].ToString();
    //                    box4.Text = dt.Rows[i]["parentesco"].ToString();
    //                }

    //                rowIndex++;
    //            }
    //        }
    //    }
    //}

    private void TipoExcepciones(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).ListaTipoExcepciones(out sError);
            if (sError.Length == 0)
            {
                ddlExcepciones.DataValueField = "CODIGO_EXCEPCION";
                ddlExcepciones.DataTextField = "DESCRIPCION";

                ddlExcepciones.DataSource = ds.Tables[0];
                ddlExcepciones.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTA EXCEPCIONES";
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

            sEtiqueta = "Exception : LISTA EXCEPCIONES";
            sMensajeError = "Ha ocurrido un error al momento de listar las excepciones..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }


    private void TipoPoliza(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).ListaTipoPoliza(out sError);
            if (sError.Length == 0)
            {
                ddlTpoPoliza.DataValueField = "CODIGO";
                ddlTpoPoliza.DataTextField = "DESCRIPCION";

                ddlTpoPoliza.DataSource = ds.Tables[0];
                ddlTpoPoliza.DataBind();

                ddlTpoPoliza_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTA EXCEPCIONES";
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

            sEtiqueta = "Exception : LISTA EXCEPCIONES";
            sMensajeError = "Ha ocurrido un error al momento de listar las excepciones..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void ListaPolizaCanceladas(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            if (txtSocio.Text.Length == 0)
            {
                sEtiqueta = "MENSAJE";
                sMensajeError = "No se puede cargar las polizas canceladas porque no existe el código del socio...";
                return;
            }

            DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).ListaPolizasCanceladas(((objUsario)Session["usuarios"]).SCodigoEmp, txtSocio.Text, out sError);
            if (sError.Length == 0)
            {
                grdPolizasCanceladas.DataSource = ds.Tables[0];
                grdPolizasCanceladas.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTA POLIZAS CACELADAS";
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

            sEtiqueta = "Exception : POLIZAS CACELADAS";
            sMensajeError = "Ha ocurrido un error al momento de listar las polizas canceladas del socio..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void BuscarCertificado()
    {
        string mensajeError, etiqueta;

        if (txtSocio.Text.Trim().Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que Elegir el Socio Primero", "Menssage");
            return;
        }

        (new clsValidacion()).guardaInfoSistema((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], "0", "0", txtSocio.Text, CODIGO_OPCION, "0", "BUSQUEDA_SESION", out mensajeError, out etiqueta);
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

        DataSet dt = (new clsCertificados((objGeneral)Session["servidor"])).CargarListaCertificados(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                txtSocio.Text, CLASE_POLIZA, out sError);
        grdBusqueda.DataSource = dt.Tables[0];
        grdBusqueda.DataBind();
        ModalPopupExtender3.Show();
        lblCopia.Text = "COPIA";
    }

    public void ConsultaPermisosUsuarios(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";
        string PV_Error;
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ConsultaUsuariosPermisos(((objUsario)Session["usuarios"]).SCodigoUser, sCodigoOpcion, out sError, out PV_Error);
            if (sError.Length == 0)
            {
                if (PV_Error.Length == 0)
                {
                    if (dt.Tables[0].Rows.Count != 0)
                    {
                        if (dt.Tables[0].Rows[0]["habilitar"].ToString() == "S")
                            divAutorizacionNuevo.Visible = true;
                        else
                            divAutorizacionNuevo.Visible = false;
                    }
                    else
                    {
                        divAutorizacionNuevo.Visible = false;
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : USUARIOS PERMISOS";
                    sMensaje = PV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : USUARIOS PERMISOS";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception: USUARIOS PERMISOS";
            sMensaje = "" + ex + "<br>ERROR : <br>" + sError;
        }
    }

    private void PermisosAccionesUsuarios(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";
        string PV_Error;
        try
        {
            DataSet ds = (new clsSeguridad((objGeneral)Session["servidor"])).PermisosAccionesUsuarios(sCodigoOpcion, ((objUsario)Session["usuarios"]).SCodigoUser, out sError, out PV_Error);
            if (sError.Length == 0)
            {
                if (PV_Error.Length == 0)
                {
                    DataRow[] resulta = ds.Tables[0].Select("CODIGO_ACCION='" + "5" + "'");//-- 5 REASIGNACION NRO DOCUMENTO
                    if (resulta.Length != 0)
                        lblAccionNroDocumento.Text = "S";
                    else
                        lblAccionNroDocumento.Text = "N";
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : PERMISOS ACCIONES";
                    sMensaje = PV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : PERMISOS ACCIONES";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception: PERMISOS ACCIONES";
            sMensaje = "" + ex + "<br>ERROR : <br>" + sError;
        }
    }

    private void ValidaPremios(string sNumeroTransaccion, out string sValida, out string sMensaje, out string sMensajeError, out string sEtiqueta)
    {
        sValida = "";
        sMensajeError = "";
        sEtiqueta = "";
        sMensaje = "";

        string PV_Error;
        try
        {
            if ((new clsKits((objGeneral)Session["servidor"])).ValidarPremios(sNumeroTransaccion, "1", ((objUsario)Session["usuarios"]).SCodSuc,
                                                            ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodAge,
                                                            ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                            out sValida, out sMensaje, out sError, out PV_Error))
            {
                if (PV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : VALIDA PREMIOS";
                    sMensaje = PV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : VALIDA PREMIOS";
                sMensaje = sError;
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

            sEtiqueta = "Exception : VALIDA PREMIOS";
            sMensajeError = "Ha ocurrido un error al momento de validar la información..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void txtMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            lstMoneda.SelectedValue = txtMoneda.Text;
            lstMoneda_SelectedIndexChanged(null, null);
        }
        catch
        {
            txtMoneda.Text = "";
        }
    }
    protected void lstMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            txtMoneda.Text = lstMoneda.SelectedValue;

            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarActividadProductoEmpresa(
                                ((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text, out sError);
            txtActividad.Text = dt.Tables[0].Rows[0]["codigo_act_financiera"].ToString();
            txtNombreActividad.Text = dt.Tables[0].Rows[0]["descripcion"].ToString();
            txtProducto.Text = dt.Tables[0].Rows[0]["codigo_producto"].ToString();
            txtNombreProducto.Text = dt.Tables[0].Rows[0]["descripcion_producto"].ToString();
            cmbTipo.DataValueField = "CODIGO";
            cmbTipo.DataTextField = "DESCRIPCION";
            cmbTipo.DataSource = dt.Tables[1];
            cmbTipo.DataBind();
            txtSocio.Focus();
        }
        catch
        {
            txtNombreActividad.Text = "No encontrado";
            txtActividad.Text = "";
            txtNombreProducto.Text = "No encontrado";
            txtProducto.Text = "";
            limpia();

        }
    }

    void sHabilitaBotones(bool TrueFalse)
    {
        pnlBtnGuardar.Enabled = TrueFalse;
        cmdBuscarCertificado.Enabled = TrueFalse;
        cmdCesionCertificado.Enabled = TrueFalse;
        cmdTablaAmort.Enabled = TrueFalse;
        ImpCertPdf.Enabled = TrueFalse;
        cmdImprimirCertificado.Enabled = TrueFalse;
        ImpCertPdfTabla.Enabled = TrueFalse;
        ImpPapeletaDebitoPdf.Enabled = TrueFalse;
    }

    private void limpia()
    {
        txtSocio.Text = "";
        txtNombreSocio.Text = "";
        txtNumeroID.Text = "";
        grdCuentas.DataSource = null;
        grdCuentas.DataBind();
        Panel2.Style.Add("display", "none");
        sHabilitaBotones(false);
    }

    void Mensajes()
    {
        string sMensajes = (new clsCertificados((objGeneral)Session["servidor"])).MensajesSocios(((objUsario)Session["usuarios"]).SCodigoEmp, txtSocio.Text, out sError).Trim();
        if (sError.Length == 0)
        {
            if (sMensajes.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajes);
            }
        }
        else
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : MENSAJERIA TRANSACCIONAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : MENSAJERIA TRANSACCIONAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb2_OkButtonPressed(object sender, EventArgs args)
    {
        if (lblTieneLicitud.Text == "S")
            OKMessageBox3.ShowMessage("Tiene Licitud de Fondos...", "ATENCIÓN");
        /* try
         {

             string sPV_Error, sLicitud;

             if (txtCoditoTipoPoliza.Text != "2")
             {
                 DataSet d = ((new clsCaja((objGeneral)Session["servidor"])).LicitudFondos(txtSocio.Text, lblCodProdSelec.Text, txtMoneda.Text, lblNumeroCuenta.Text,
                                                                                              ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                              ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                              System.DateTime.Now.ToString("MM"), ((objUsario)Session["usuarios"]).SCodigoPer, "POLIZA",
                                                                                              out sLicitud, out sPV_Error, out sError));
                 if (sError.Length == 0)
                 {
                     if (sPV_Error.Length == 0)
                     {
                         if (sLicitud == "S")
                         {
                             OKMessageBox3.ShowMessage("Tiene Licitud de Fondos...", "ATENCIÓN");
                         }
                     }
                     else
                     {
                         OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : LICITUD DE FONDOS");
                     }


                 }
                 else
                 {
                     OKMessageBox1.ShowMessage(sError, "ERROR : LICITUD DE FONDOS");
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

             OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de verificar la licitud de fondos..." + "<br>" +
                                       "Mensaje de Error: " + ex.Message + "<br>" +
                                       "Número Línea: " + linea + "<br>" +
                                       "Nombre del Archivo: " + fileName, "Exception : LICITUD DE FONDOS");
         } */
        Session["Habilita"] = null;
    }

    void omb3_OkButtonPressed(object sender, EventArgs args)
    {
        string sEfectivo = "S", sCheque = "N";
        IframeLICIFONDOS.Attributes.Add("src", "Impresiones/rptImprConcep.aspx?sNumC=" + lblNumeroCuenta.Text + "&sProd=" + lblCodProdSelec.Text + "&sMod=" + txtMoneda.Text + "&sCodSocio=" + txtSocio.Text + "&sSaldoTransa=" + txtCapital.Text + "&sConcepto=" + "POLIZA" + "&sCodTransa=D" + "&sEfectivo=" + sEfectivo + "&sCheque=" + sCheque + "&sSecuenciaLicitud=" + lblSecuenciaLicitud.Text);
        ModalPopupExtenderLICIFONDOS.Show();


        //lblSemillas.Text = "";
        //VerificarSemillas(t.Text, sNumTrans, "1", out sValidaEntregada, out sMensajeError, out sEtiqueta);
        //if (sMensajeError.Length != 0)
        //{
        //    OKMessageBox10.ShowMessage(sMensajeError, sEtiqueta);
        //    return;
        //}

    }



    protected void Button1_Click(object sender, EventArgs e)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        string sMensaje, spverr, mensajeError, etiqueta;

        string sPV_Error;
        if (txtSocio.Text.Trim().Length == 0)
        {
            limpia();
            return;
        }

        //bool b = (new clsInformacion(objGen)).ValidaIDIngresoSocio("", "", objUse.SCodigoEmp, out sMensaje, out spverr, out sError);
        //if (b && spverr.Trim().Length == 0 && sError.Trim().Length == 0)
        //{

        //    if (sMensaje.Length != 0)
        //    {
        //        OKMessageBox1.ShowMessage(sMensaje, "MENSAJE");
        //        return;
        //    }
        //}
        try
        {
            if (txtSecuencial.Text.Trim().Length == 0)
            {
                cmbTipo.SelectedIndex = 1;

                txtCapital.Text = "";
                txtDiasPlazo.Text = "";
                txtTazaInteres.Text = "";
                txtTotalInteres.Text = "";
                txtTotalRetImpPagoInt.Text = "";
                txtTotalTotal.Text = "";
                txtTotalIntMensual.Text = "";

                (new clsValidacion()).guardaInfoSistema((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], "0", "0", txtSocio.Text, CODIGO_OPCION, "0", "BUSQUEDA", out mensajeError, out etiqueta);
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

                DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).Cargar_Cuenta_Socio_Certificados(((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text, txtSocio.Text, ((objUsario)Session["usuarios"]).SCodigoUser, out sPV_Error, out sError);
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        //inversion posible socio
                        if (sPV_Error.Length == 0)
                        {
                            DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select codigo_usuario, usu_apellidos || ' ' || usu_nombres nombre_usr from sifv_usuarios_sistema where codigo_usuario=" + dt.Tables[1].Rows[0]["usuario_asesor"].ToString(), out sError));
                            if (d1.Tables[0].Rows[0]["codigo_usuario"].ToString() != objUse.SCodigoUser)
                            {
                                OKMessageBox6.ShowMessage("Este socio tiene un Pre Ingreso de INVERSION en curso realizado por el Oficial " + d1.Tables[0].Rows[0]["nombre_usr"].ToString() + " no puede continuar con el proceso..");
                                Panel2.Enabled = false;
                                sHabilitaBotones(true);
                                cmdGrabarCertificado.Enabled = false;
                            }
                            else
                            {
                                Panel2.Enabled = true;
                                sHabilitaBotones(true);
                            }

                            //if (Convert.ToDateTime(dt.Tables[1].Rows[0]["fecha_tope_edad"].ToString()) >= DateTime.Now.AddMonths(-3))
                            //{
                            //    OKMessageBox6.ShowMessage("Póliza no puede ser grabada, menor de edad próximo a cumplir mayoria de edad.. <br> "+ Convert.ToDateTime(dt.Tables[1].Rows[0]["fecha_tope_edad"].ToString()).ToShortDateString());
                            //    return;
                            //}
                        }

                        if (dt.Tables[0].Rows.Count == 0)
                        {
                            txtSocio.Text = "";
                            txtNombreSocio.Text = "";
                            txtNumeroID.Text = "";
                            txtinstitucionfinanciera.Text = "";
                            grdCuentas.DataSource = null;
                            grdCuentas.DataBind();
                            Panel2.Style.Add("display", "none");
                            sHabilitaBotones(false);
                            OKMessageBox1.ShowMessage("El socio no tiene ninguna cuenta asignada...");
                            return;
                        }

                        ddlTpoPoliza.SelectedValue = dt.Tables[1].Rows[0]["tipo_poliza"].ToString();
                        ddlTpoPoliza_SelectedIndexChanged(null, null);

                        cmbUsuarios.SelectedValue = dt.Tables[1].Rows[0]["usuario_asesor"].ToString();
                        cmbUsuarios_TextChanged(null, null);

                        txtTipoPersona.Text = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString();
                        txtNombreSocio.Text = dt.Tables[1].Rows[0]["NOMBRES"].ToString();
                        txtNumeroID.Text = dt.Tables[1].Rows[0]["MCLI_NUMERO_ID"].ToString();
                        grdCuentas.DataSource = dt.Tables[0];
                        grdCuentas.DataBind();
                        Panel2.Style.Add("display", "");

                        txtinstitucionfinanciera.Text = dt.Tables[1].Rows[0]["ES_FINANCIERA"].ToString();

                        if (txtTipoPersona.Text.Trim().Equals("2"))
                        {
                            lblPorcentajes.Visible = true;
                            txtCodPorcentaje.Visible = true;
                            cmbPorcentajes.Visible = true;
                            cmbPorcentajes.Enabled = false;

                            DataSet dtPorcentaje = (new clsCertificados((objGeneral)Session["servidor"])).PorcentajeImpRenta(
                                        ((objUsario)Session["usuarios"]).SCodigoEmp, CLASE_POLIZA, out sError);
                            cmbPorcentajes.DataSource = dtPorcentaje.Tables[0];
                            cmbPorcentajes.DataTextField = "DESCRIPCION";
                            cmbPorcentajes.DataValueField = "PORCENTAJE";
                            cmbPorcentajes.DataBind();


                            if (dt.Tables[1].Rows[0]["ES_FINANCIERA"].ToString() == "S")
                            {
                                cmbPorcentajes.SelectedValue = "1";
                                lblInsFinan.Text = "1";
                                txtCodPorcentaje.Text = cmbPorcentajes.SelectedValue.ToString();
                            }
                            else
                            {
                                lblInsFinan.Text = "2";
                                cmbPorcentajes.SelectedValue = "2";
                                txtCodPorcentaje.Text = cmbPorcentajes.SelectedValue.ToString();
                            }
                        }
                        else
                        {
                            txtCodPorcentaje.Text = "2";
                            lblPorcentajes.Visible = false;
                            txtCodPorcentaje.Visible = false;
                            cmbPorcentajes.Visible = false;

                        }


                        //SetInitialRow();
                        txtCapital.Focus();

                        //Mensajes();
                    }
                    else
                    {
                        txtSocio.Text = "";
                        txtNombreSocio.Text = "";
                        txtNumeroID.Text = "";
                        grdCuentas.DataSource = null;
                        grdCuentas.DataBind();
                        Panel2.Style.Add("display", "none");
                        sHabilitaBotones(false);

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS DEL SOCIO CUENTAS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR DATOS DEL SOCIO");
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
                    txtSocio.Text = "";
                    txtNombreSocio.Text = "";
                    txtNumeroID.Text = "";
                    grdCuentas.DataSource = null;
                    grdCuentas.DataBind();
                    Panel2.Style.Add("display", "none");
                    sHabilitaBotones(false);

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS DEL SOCIO CUENTAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS DEL SOCIO");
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
            txtSocio.Text = "";
            txtNombreSocio.Text = "";
            txtNumeroID.Text = "";
            grdCuentas.DataSource = null;
            grdCuentas.DataBind();
            Panel2.Style.Add("display", "none");
            sHabilitaBotones(false);

            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS DEL SOCIO CUENTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS DEL SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void Button2_Click(object sender, EventArgs e) //sesion poliza
    {
        ModalPopupExtender2.Show();
        if (txtSocioCesion.Text.Trim().Length == 0)
        {
            txtSocioCesion.Text = "";
            txtNombreSocioCesion.Text = "";
            txtNumeroIDSecion.Text = "";
            grdCuentas0.DataSource = null;
            grdCuentas0.DataBind();
            return;
        }
        try
        {
            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).Cargar_Cuenta_Socio_Certificados(((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text, txtSocioCesion.Text, ((objUsario)Session["usuarios"]).SCodigoUser, out sPvError, out sError);
            if (sError.Length == 0)
            {
                if (sPvError.Length == 0)
                {
                    ddlTpoPoliza.SelectedValue = dt.Tables[1].Rows[0]["tipo_poliza"].ToString();
                    ddlTpoPoliza_SelectedIndexChanged(null, null);

                    cmbUsuarios.SelectedValue = dt.Tables[1].Rows[0]["usuario_asesor"].ToString();
                    cmbUsuarios_TextChanged(null, null);

                    txtTipoPersona.Text = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString();
                    txtNombreSocioCesion.Text = dt.Tables[1].Rows[0]["NOMBRES"].ToString();
                    txtNumeroIDSecion.Text = dt.Tables[1].Rows[0]["MCLI_NUMERO_ID"].ToString();
                    grdCuentas0.DataSource = dt.Tables[0];
                    grdCuentas0.DataBind();
                }
                else
                {
                    txtSocioCesion.Text = "";
                    txtNombreSocioCesion.Text = "";
                    txtNumeroIDSecion.Text = "";
                    grdCuentas0.DataSource = null;
                    grdCuentas0.DataBind();

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS DEL SOCIO CUENTAS", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR DATOS DEL SOCIO CUENTAS");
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
                txtSocioCesion.Text = "";
                txtNombreSocioCesion.Text = "";
                txtNumeroIDSecion.Text = "";
                grdCuentas0.DataSource = null;
                grdCuentas0.DataBind();

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS DEL SOCIO CUENTAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS DEL SOCIO CUENTAS");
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
            txtSocioCesion.Text = "";
            txtNombreSocioCesion.Text = "";
            txtNumeroIDSecion.Text = "";
            grdCuentas0.DataSource = null;
            grdCuentas0.DataBind();

            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS DEL SOCIO CUENTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS DEL SOCIO CUENTAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void cmdGrabarCertificado_Click(object sender, EventArgs e)
    {
        if (txtCapital.Text.Length != 0)
        {
            if (Convert.ToDecimal(txtCapital.Text) < 300)
            {
                OKMessageBox1.ShowMessage("El valor minimo para la poliza es de $300.00", "Información");
                txtDiasPlazo.Enabled = false;
                return;
            }
        }

        string sPVError = "", sValida, sMensajeValPremios, sMensajeError, sEtiqueta, sOUTLicitud, sMsgError;
        try
        {
            #region REQ 2185
            btnDocumentos.Enabled = false;
            #endregion
            string sTasaInteresParametro = "", sDevCodigoPlazo, sDevNumCert;

            #region Valida la informacion del Socio para continuar con el proceso
            //Se valida que el socio tenga registrado el número de celular, para notificaciones por MARI.
            DataSet dtInfoSocio = null;
            clsEjecutaProcedimientosMari ejecutaProcedimientosMari = new clsEjecutaProcedimientosMari();
            bool flagSendNotificacionMari = false;
            string codSocioMari = txtSocio.Text.ToString();

            //Obtiene Datos del Socio
            dtInfoSocio = ejecutaProcedimientosMari.getDataSociosMari("CODIGO_SOCIO", codSocioMari, out sEtiqueta, out sMensajeError, (objGeneral)Session["servidor"]);

            if (sMensajeError.Length == 0)
            {
                string msgValidacionCelular = "Para continuar con el registro del contrato de PDF se necesita actualizar el número de celular del socio...";
                if (dtInfoSocio.Tables[0].Rows.Count == 0)
                {
                    if (ejecutaProcedimientosMari.InsertAuditMari("I", 4, int.Parse(codSocioMari), "", "", "", "", "DPF", "SD", out sEtiqueta, out sMensajeError, (objGeneral)Session["servidor"]))
                    {
                        log.Info("Auditoria Notificaciones MARI: " + sEtiqueta + " >>> " + sMensajeError);
                    }
                    else
                    {
                        log.Info("Auditoria Notificaciones MARI: " + sEtiqueta + " >>> " + sMensajeError);
                        OKMessageBox1.ShowMessage("Error al guardar los datos de la auditoria por notificaciones Mari", "Auditoria Mari");
                        return;
                    }
                    OKMessageBox1.ShowMessage(msgValidacionCelular, "Datos Socio");
                    return;
                }
                else
                {
                    if (dtInfoSocio.Tables[0].Rows[0]["celular"].ToString().Length != 10)
                    {
                        if (ejecutaProcedimientosMari.InsertAuditMari("I", 4, int.Parse(codSocioMari), dtInfoSocio.Tables[0].Rows[0]["celular"].ToString(), "", "", "", "DPF", "DE", out sEtiqueta, out sMensajeError, (objGeneral)Session["servidor"]))
                        {
                            log.Info("Auditoria Notificaciones MARI: " + sEtiqueta + " >>> " + sMensajeError);
                        }
                        else
                        {
                            log.Info("Auditoria Notificaciones MARI: " + sEtiqueta + " >>> " + sMensajeError);
                            OKMessageBox1.ShowMessage("Error al guardar los datos de la auditoria por notificaciones Mari", "Auditoria Mari");
                            return;
                        }
                        OKMessageBox1.ShowMessage(msgValidacionCelular, "Datos Socio");
                        return;
                    }
                }
                flagSendNotificacionMari = true;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
            #endregion

            if (txtCapital.Text.Trim().Length == 0)
                return;
            if (txtDiasPlazo.Text.Trim().Length == 0)
            {
                cmbTipo.Style.Add("display", "none");
                lbltipo.Visible = false;
                return;
            }
            string sRet = "", sRnov = "", sNumCut = "", sCodProd = "";
            if (chkRetencion.Checked)
                sRet = "S";
            else
                sRet = "N";
            if (chkRenovacion.Checked)
                sRnov = "S";
            else
                sRnov = "N";
            for (int i = 0; i < grdCuentas.Rows.Count; i++)
            {
                if (((RadioButton)grdCuentas.Rows[i].FindControl("optSeleccionar")).Checked)
                {
                    sNumCut = ((TextBox)grdCuentas.Rows[i].FindControl("txtNumCuenta")).Text;
                    sCodProd = ((TextBox)grdCuentas.Rows[i].FindControl("txtCodProd")).Text;
                    lblNumeroCuenta.Text = ((TextBox)grdCuentas.Rows[i].FindControl("txtNumCuenta")).Text;
                    lblCodProdSelec.Text = ((TextBox)grdCuentas.Rows[i].FindControl("txtCodProd")).Text;
                }
            }

            //DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
            //DataRow drCurrentRow = null;
            //for (int i = 0; i < grdBeneficiario.Rows.Count; i++)
            //{
            //    dtCurrentTable.Rows[i]["nombre"] = ((TextBox)grdBeneficiario.Rows[i].FindControl("txtNombreBeneficiario")).Text;
            //    dtCurrentTable.Rows[i]["cedula"] = ((TextBox)grdBeneficiario.Rows[i].FindControl("txtCedula")).Text;
            //    dtCurrentTable.Rows[i]["parentesco"] = ((TextBox)grdBeneficiario.Rows[i].FindControl("txtParentesco")).Text;
            //}

            DataTable dtDetalle = (DataTable)ViewState["detalle"];
            DataRow drCurrentRow = null;
            for (int i = 0; i < grdbeneficiarios.Rows.Count; i++)
            {

                dtDetalle.Rows[i]["cedula"] = ((Label)grdbeneficiarios.Rows[i].FindControl("lblCedula")).Text;
                dtDetalle.Rows[i]["nombres"] = ((Label)grdbeneficiarios.Rows[i].FindControl("lblNombres")).Text;
                dtDetalle.Rows[i]["parentesco"] = ((Label)grdbeneficiarios.Rows[i].FindControl("lblParentesco")).Text;
                dtDetalle.Rows[i]["cod_parentesco"] = ((Label)grdbeneficiarios.Rows[i].FindControl("lblCodigoParentesco")).Text;

            }

            if (sNumCut.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("Seleccione una Cuenta", "Exitosamente");
                return;
            }

            for (int i = 0; i < grdParametros.Rows.Count; i++)
            {
                if (grdParametros.Rows[i].Cells[0].Text == "1")
                {
                    sTasaInteresParametro = grdParametros.Rows[i].Cells[2].Text;
                }
            }

            if (chkModificarTasa.Checked == true)
            {
                if (txtObservacionesCambioTasa.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones del cambio de tase de interes...");
                    return;
                }

                if (Convert.ToDecimal(txtTazaInteres.Text) == Convert.ToDecimal(sTasaInteresParametro))
                {
                    OKMessageBox1.ShowMessage("La Tasa ingresada no pude ser igual a la tasa parametrizada.<br>" +
                                              "Po favor ingresar una tasa diferente o quitar el Check del campo Modifica tasa.");
                    return;
                }

                if (lblCambiaTasa.Text.Equals("0"))
                {
                    if (Convert.ToDecimal(txtTazaInteres.Text) != Convert.ToDecimal(sTasaInteresParametro))
                    {
                        OKMessageBox1.ShowMessage("La Tasa ingresada no pude ser superior o inferior a la tasa parametrizada.");
                        return;
                    }
                }
            }


            if (ddlExcepciones.SelectedValue.Length != 0)
            {
                if (ddlExcepciones.SelectedValue == "99")
                {
                    if (txtObservacionesCambioTasa.Text.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones del cambio de tase de interes...");
                        return;
                    }
                }
            }

            if (ddlTpoPoliza.SelectedValue != "1")
            {
                txtCodigoPolizaCancelada.BorderColor = System.Drawing.Color.DarkGreen;
                if (txtCodigoPolizaCancelada.Text.Length == 0)
                {
                    txtCodigoPolizaCancelada.BorderColor = System.Drawing.Color.DarkRed;
                    OKMessageBox1.ShowMessage("Tiene que seleccionar una de las pólizas canceladas del socio...");
                    return;
                }
            }

            DataTable dt = new DataTable("Polizas");

            dt.Columns.Add("PN_POLIZA_RENOVADA");
            dt.Columns.Add("PN_CAPITAL_POLIZA_RENOVA");

            for (int i = 0; i < grdPolizasCanceladas.Rows.Count; i++)
            {
                if (((CheckBox)grdPolizasCanceladas.Rows[i].FindControl("chkSelec")).Checked == true)
                {
                    DataRow dw = dt.NewRow();

                    dw["PN_POLIZA_RENOVADA"] = ((Label)grdPolizasCanceladas.Rows[i].FindControl("lblCodigoPlazoGRDPC")).Text;
                    dw["PN_CAPITAL_POLIZA_RENOVA"] = ((Label)grdPolizasCanceladas.Rows[i].FindControl("lblCapitalGRDPC")).Text;

                    dt.Rows.Add(dw);
                }
            }

            if (ddlTpoPoliza.SelectedValue == "2")
            {
                txtCodRef.Text = lblCodigoUsuarioAsesor.Text;
            }

            if ((new clsCertificados((objGeneral)Session["servidor"])).GrabarCertificadoLargoPlazo(((objUsario)Session["usuarios"]).SCodigoEmp,
                                            ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, txtMoneda.Text,
                                            txtActividad.Text, txtProducto.Text, "1", txtSocio.Text, sCodProd, sNumCut,
                                            ((objUsario)Session["usuarios"]).SCodigoUser, txtCapital.Text, txtDiasPlazo.Text,
                                            txtTazaInteres.Text.Replace(",","."), sTasaInteresParametro, sRet, sRnov, cmbTipo.SelectedValue.ToString(),
                                            ((objUsario)Session["usuarios"]).SNombreMaquina, txtCodRef.Text, txtCodPorcentaje.Text, ddlExcepciones.SelectedValue,
                                            txtObservacionesCambioTasa.Text, ddlTpoPoliza.SelectedValue, txtCodigoPolizaCancelada.Text, (DataTable)ViewState["detalle"],
                                            dt, txtSecuencial.Text, txtCodigoCertificado.Text, ddlTipoBeneficiario.SelectedValue, CLASE_POLIZA, "",
                                            out sDevCodigoPlazo, out sDevNumCert, out sOUTLicitud, out sPVError, out sError))
            {
                if (sPVError.Trim().Length == 0)
                {
                    txtSecuencial.Text = sDevCodigoPlazo;
                    txtCodigoCertificado.Text = sDevNumCert;
                    lblOriginal.Text = "ORIGINAL";
                    #region REQ 2185
                    btnDocumentos.Enabled = true;
                    #endregion

                    ValidaPremios(sDevCodigoPlazo, out sValida, out sMensajeValPremios, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length == 0)
                    {
                        if (sValida == "S")
                        {
                            OKMessageBox2.ShowMessage("Grabado Exitosamente. <br> " + sMensajeValPremios);
                            return;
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

                    #region Envio mensaje a Whatsapp con MARI una vez se guarda el certificado a largo plazo.
                    //if (flagSendNotificacionMari == true)
                    //{
                    //    /// Variables para el proveedor
                    //    List<clsVariablesWh> sVariablesProvee = new List<clsVariablesWh>();

                    //    //Preparo las variables (campos dinamicos) que requiere la plantilla para el envio del mensaje
                    //    sVariablesProvee.Add(new clsVariablesWh()
                    //    {
                    //        text = dtInfoSocio.Tables[0].Rows[0]["nombre_socio"].ToString(), //Nombre del Socio,
                    //    });

                    //    //Envio el mensaje WhatsApp
                    //    string template = "liquidacion_menu";
                    //    string numCelular = dtInfoSocio.Tables[0].Rows[0]["celular"].ToString();
                    //    string sRequest = "";
                    //    string sResponse = "";
                    //    clsRespuestaAPI respApi = new clsRespuestaAPI();
                    //    /*(new clsEnviaMensajeWhatsApp()).enviaMensaje(template, numCelular, sVariablesProvee, out sMsgError, out sRequest, out sResponse, out respApi);
                    //    if (sMsgError.Length != 0)
                    //    {                           
                    //        log.Info("Error al enviar el mensaje WhatsApp >>> "+sMsgError);
                    //    }
                        
                    //    if(respApi.contacts == null)
                    //    {
                    //        if (ejecutaProcedimientosMari.InsertAuditMari("I", 4, int.Parse(codSocioMari), numCelular, sRequest, sResponse, template, "DPF", "NE", out sEtiqueta, out sMensajeError, (objGeneral)Session["servidor"]))
                    //        {
                    //            log.Info("Auditoria Notificaciones MARI: " + sEtiqueta + " >>> " + sMensajeError);
                    //        }
                    //        else
                    //        {
                    //            log.Info("Auditoria Notificaciones MARI: " + sEtiqueta + " >>> " + sMensajeError);
                    //            OKMessageBox1.ShowMessage("Error al guardar los datos de la auditoria por notificaciones Mari", "Auditoria Mari");
                                
                    //        }
                    //    }
                    //    else
                    //    {
                    //        if (ejecutaProcedimientosMari.InsertAuditMari("I", 4, int.Parse(codSocioMari), numCelular, sRequest, sResponse, template, "DPF", "EN", out sEtiqueta, out sMensajeError, (objGeneral)Session["servidor"]))
                    //        {
                    //            log.Info("Auditoria Notificaciones MARI: " + sEtiqueta + " >>> " + sMensajeError);
                    //        }
                    //        else
                    //        {
                    //            log.Info("Auditoria Notificaciones MARI: " + sEtiqueta + " >>> " + sMensajeError);
                    //            OKMessageBox1.ShowMessage("Error al guardar los datos de la auditoria por notificaciones Mari", "Auditoria Mari");
                                
                    //        }
                    //    }*/


                    //    flagSendNotificacionMari = false;
                    //}
                    #endregion

                    OKMessageBox2.ShowMessage("Grabado Exitosamente" + "<br>" + " Puede imprimir Autorización de Débito..", "Exitosamente");
                    //BuscaMovimiento(sDevCodigoPlazo);
                    try
                    {
                        lblTieneLicitud.Text = sOUTLicitud.ToString().Substring(0, 1);
                        lblSecuenciaLicitud.Text = sOUTLicitud.ToString().Substring(1, sOUTLicitud.Length - 1);
                    }
                    catch (Exception ex)
                    {
                        lblTieneLicitud.Text = "N";
                        lblSecuenciaLicitud.Text = "0";
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GRABAR CERTIFICADO LARGO PLAZO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GRABAR CERTIFICADO LARGO PLAZO");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABAR CERTIFICADO LARGO PLAZO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR CERTIFICADO LARGO PLAZO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            cmdGrabarCertificado.Style.Add("display", "none");
            txtCapital.Style.Add("readonly", "readonly");
            txtDiasPlazo.Style.Add("readonly", "readonly");
            txtSocio.Style.Add("display", "none");
            lnkSocio.Style.Add("display", "none");

            if (lblAccionNroDocumento.Text == "S")
                cmdReasignacion.Style.Add("display", "");
            else
                cmdReasignacion.Style.Add("display", "none");

            cmbTipo.Enabled = false;
            //grdBeneficiario.Enabled = false;
            grdCuentas.Enabled = false;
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


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR POLIZA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR POLIZA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    #region  ///   --Validaciones Semillas
    private void BuscaMovimiento(string sDevCodigoPlazo)
    {
        string sValidaEntregada, sMensajeError, sEtiqueta;

        DataSet dtMovPlaz = (new clsCertificados((objGeneral)Session["servidor"])).BuscaMoviPlazoFijo(((objUsario)Session["usuarios"]).SCodigoEmp, sDevCodigoPlazo, out sError);

        lblCodigoMovimiento.Text = dtMovPlaz.Tables[0].Rows[0]["CODIGO_MOVIMIENTO"].ToString();

        lblSemillas.Text = "";
        VerificarSemillas(txtSocio.Text, lblCodigoMovimiento.Text, "1", out sValidaEntregada, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox4.ShowMessage(sMensajeError, sEtiqueta);
            return;
        }

        lblValidaSemillas.Text = sValidaEntregada;

        if (sValidaEntregada == "S")
        {
            lblSemillas.Text = "A";
            SINOMessageBox4.ShowMessage("El socio(a) " + txtNombreSocio.Text + " ha sido acreedor a una semilla. ¿Desea recibir el Producto?");
        }
        else
        {
            OKMessageBox2.ShowMessage("Grabado Exitosamente", "Exitosamente");

        }

    }

    private void VerificarSemillas(string sCodigoSocio, string sCodigoMovimiento, string sCodigoProducto, out string sValidaEntrega, out string sMensajeError, out string sEtiqueta)
    {
        sValidaEntrega = "";
        sEtiqueta = "";
        sMensajeError = "";
        string sPv_Error;

        try
        {
            DataSet dt = (new clsSuministros((objGeneral)Session["servidor"])).ValidaEntregarSemillas(sCodigoSocio, sCodigoMovimiento, sCodigoProducto,
                                                                               ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                               out sValidaEntrega, out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE BD : VERIFICA SEMILLAS";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : VERIFICA SEMILLAS";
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

            sEtiqueta = "Exception : VERIFICA SEMILLAS";
            sMensajeError = "Ha ocurrido un error al momento de verficar la validación de las semillas..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }


    }


    private void omb4_OkButtonPressed(object sender, EventArgs args)
    {
        if (lblValidaSemillas.Text == "A")
        {
            lblSemillas.Text = "A";
            SINOMessageBox4.ShowMessage("El socio(a) " + txtNombreSocio.Text + " ha sido acreedor a una semilla. ¿Desea recibir el Producto?");

        }
    }

    void omb_SI4ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;
        GuardaSemillas(out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            OKMessageBox5.ShowMessage("Producto recibido exitosamente ", "Inversiones");
        }
        else
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
        }
    }

    void omb_NO4ButtonPressed(object sender, EventArgs args)
    {
        OKMessageBox2.ShowMessage("Grabado Exitosamente", "Exitosamente");
    }

    private void omb5_OkButtonPressed(object sender, EventArgs args)
    {
        OKMessageBox2.ShowMessage("Grabado Exitosamente", "Exitosamente");
    }

    private void omb6_OkButtonPressed(object sender, EventArgs args)
    {
        Mensajes();
    }


    public void GuardaSemillas(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sPv_Error = "";
        try
        {
            if ((new clsSuministros((objGeneral)Session["servidor"])).GuardarSemillaSocios(txtSocio.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, lblCodigoMovimiento.Text, out sPv_Error, out sError))
            {
                if (sPv_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE BD : GUARDAR SEMILLA";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR SEMILLA";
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

            sEtiqueta = "Exception : GUARDAR SEMILLA";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información ..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    #endregion

    protected void cmdNuevoRegistro_Click(object sender, EventArgs e)
    {
        //string sBene = ((TextBox)grdBeneficiario.Rows[grdBeneficiario.Rows.Count - 1].FindControl("txtNombreBeneficiario")).Text;
        //string sCed = ((TextBox)grdBeneficiario.Rows[grdBeneficiario.Rows.Count - 1].FindControl("txtCedula")).Text;
        //string sParen = ((TextBox)grdBeneficiario.Rows[grdBeneficiario.Rows.Count - 1].FindControl("txtParentesco")).Text;
        //if (sBene.Trim().Length == 0 || sCed.Trim().Length == 0 || sParen.Trim().Length == 0)
        //    return;
        //AddNewRowToGrid();
    }
    protected void cmdNuevoCertificado_Click(object sender, EventArgs e)
    {
        Panel2.Style.Add("display", "none");
        sHabilitaBotones(false);
        Button1.Style.Add("display", "none");
        cmbTipo.Style.Add("display", "none");
        lbltipo.Visible = false;
        txtSecuencial.Text = "";
        txtCodigoCertificado.Text = "";
        txtSocio.Text = "";
        txtNombreSocio.Text = "";
        txtNumeroID.Text = "";
        txtinstitucionfinanciera.Text = "";
        grdCuentas.DataSource = null;
        grdCuentas.DataBind();
        grdParametros.DataSource = null;
        grdParametros.DataBind();
        //SetInitialRow();
        txtCapital.Text = "";
        txtDiasPlazo.Text = "";
        txtTazaInteres.Text = "";
        txtTotalInteres.Text = "";
        txtTotalRetImpPagoInt.Text = "";
        txtTotalTotal.Text = "";
        txtTotalIntMensual.Text = "";
        txtFechaVencimiento.Text = "";
        txtFechaCaptacion.Text = DateTime.Now.ToString();
        cmdReasignacion.Style.Add("display", "none");
        cmdCesionCertificado.Style.Add("display", "");
        cmdGrabarCertificado.Style.Add("display", "");
        txtCapital.Style.Add("readonly", "");
        txtDiasPlazo.Style.Add("readonly", "");
        txtSocio.Style.Add("display", "");
        lnkSocio.Style.Add("display", "");
        txtTazaInteres.Attributes.Add("readonly", "readonly");
        cmbTipo.Enabled = true;
        //grdBeneficiario.Enabled = true;
        grdCuentas.Enabled = true;
        lstLista.Visible = false;
        Label1Rea.Visible = false;
        lstMoneda.SelectedIndex = 0;
        lstMoneda_SelectedIndexChanged(null, null);
        cmbTipo.Attributes.Add("display", "none");
        lbltipo.Visible = false;
        txtSocio.Focus();

        TabContainer1.ActiveTabIndex = 0;
        chkModificarTasa.Checked = false;
        try
        {
            ddlExcepciones.SelectedIndex = 0;
        }
        catch (Exception ex) { }

        //chkModificarTasa_CheckedChanged(null, null);
        chkModificarTasa.Checked = false;
        grdbeneficiarios.DataSource = null;
        grdbeneficiarios.DataBind();
        ddlTipoBeneficiario.SelectedValue = "99";
        txtCedulaRucRC.Text = "";
        lblNombresBeneficiario.Text = "";
        ddlTipoBeneficiario_SelectedIndexChanged(null, null);
        dtInfoSocio.PlazoFijoBeneficiariosDataTable dtDetalle = new dtInfoSocio.PlazoFijoBeneficiariosDataTable();
        ViewState.Add("detalle", dtDetalle);
    }
    protected void chkRetencion_CheckedChanged(object sender, EventArgs e)
    {
        if (txtTipoPersona.Text.Trim().Equals("1"))
        {
            txtCodPorcentaje.Text = "2";

        }
        else
        {
            if (txtinstitucionfinanciera.Text == "S")
            {
                txtCodPorcentaje.Text = "1";
            }
            else
            {
                txtCodPorcentaje.Text = "2";
            }
        }



        if (txtCapital.Text.Trim().Length == 0)
            return;
        if (txtDiasPlazo.Text.Trim().Length == 0)
        {
            cmbTipo.Style.Add("display", "none");
            lbltipo.Visible = false;
            return;
        }

        string sRet = "";
        //busca si tiene retencion
        try
        {
            System.Collections.ArrayList arr1 = new System.Collections.ArrayList();
            DataSet dt = (new clsCaja((objGeneral)Session["servidor"])).CargarP_Certificados_ParamCambiaTasaInt(txtMoneda.Text,
                                    txtActividad.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, txtProducto.Text, "1",
                                    ((objUsario)Session["usuarios"]).SCodigoUser, (txtCapital.Text), (txtDiasPlazo.Text),
                                    cmbTipo.SelectedValue.ToString(), txtCodPorcentaje.Text, txtTazaInteres.Text, txtSocio.Text, CLASE_POLIZA, out arr1, out sError);

            if (arr1[0].ToString().Equals("S"))
                chkRetencion.Checked = true;

            else
                chkRetencion.Checked = false;

        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RECUPERA RETENCION INTERES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RECUPERA RETENCION INTERES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }



        if (chkRetencion.Checked)
            sRet = "S";
        else
            sRet = "N";
        System.Collections.ArrayList arr = new System.Collections.ArrayList();
        arr = (new clsCaja((objGeneral)Session["servidor"])).CargarCambio_Retencion(
                        txtActividad.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, txtProducto.Text,
                        "1", txtCapital.Text, txtDiasPlazo.Text, txtTazaInteres.Text, sRet,
                        cmbTipo.SelectedValue.ToString(), txtCodPorcentaje.Text, txtSocio.Text, out sError);
        txtTotalInteres.Text = arr[0].ToString();
        txtTotalIntMensual.Text = arr[1].ToString();
        txtTotalRetImpPagoInt.Text = arr[2].ToString();
        if (txtTotalIntMensual.Text.Trim().Equals("0"))
        {
            txtTotalIntMensual.Style.Add("display", "none");
            lblIntMensual.Style.Add("display", "none");
        }
        else
        {
            txtTotalIntMensual.Style.Add("display", "display");
            lblIntMensual.Style.Add("display", "display");
        }
        txtTotalTotal.Text = arr[3].ToString();
    }
    protected void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
    {
        chkRetencion.Enabled = false;
        if (cmbTipo.SelectedValue == "ME")
        {
            chkRetencion.Checked = true;
            chkRetencion_CheckedChanged(null, null);
        }

        if (cmbTipo.SelectedValue == "VC" && int.Parse(txtDiasPlazo.Text) > 180)
        {
            //chkRetencion.Checked = false;
            chkRetencion_CheckedChanged(null, null);
        }

        if (cmbTipo.SelectedValue == "VC" && int.Parse(txtDiasPlazo.Text) < 180)
        {
            //chkRetencion.Checked = true;
            chkRetencion_CheckedChanged(null, null);
        }
    }

    protected void cmdReasignacion_Click(object sender, EventArgs e)
    {
        if (txtCodigoCertificado.Text.Trim().Length == 0)
            return;
        cmdReasignacion.Style.Add("display", "none");
        lstLista.Visible = true;
        Label1Rea.Visible = true;
        DataSet dt = (new clsCertificados((objGeneral)Session["servidor"])).CargarP_DOCUMENTOS(((objUsario)Session["usuarios"]).SCodigoEmp,
                                            ((objUsario)Session["usuarios"]).SCodSuc, out sError);
        lstLista.DataValueField = "NUMERO_CERTIFICADO";
        lstLista.DataTextField = "NUMERO_CERTIFICADO";
        lstLista.DataSource = dt.Tables[0];
        lstLista.DataBind();
    }
    protected void lstLista_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sAux = txtCodigoCertificado.Text;
        string sPVError;
        txtCodigoCertificado.Text = lstLista.SelectedItem.Text;
        if ((new clsCertificados((objGeneral)Session["servidor"])).GrabarActualizarCertificado(
                        sAux, txtCodigoCertificado.Text, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser,
                        out sPVError, out sError))
        {
            if (sPVError.Trim().Length == 0)
            {
                if (lblAccionNroDocumento.Text == "S")
                    cmdReasignacion.Style.Add("display", "");
                else
                    cmdReasignacion.Style.Add("display", "none");

                lstLista.Visible = false;
                Label1Rea.Visible = false;
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GRABAR CERTIFICADO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GRABAR CERTIFICADO");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CONSULTA ADMINISTRADOR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CONSULTA ADMINISTRADOR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void cmdBuscarCertificado_Click(object sender, EventArgs e)
    {
        lblOriginal.Text = "";
        lblPagCopia.Text = "";
        BuscarCertificado();
    }
    protected void cmdCesionCertificado_Click(object sender, EventArgs e)
    {
        if (txtSecuencial.Text.Trim().Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que Elegir un Certificado Primero", "Menssage");
            return;
        }
        DataSet dt = (new clsCertificados((objGeneral)Session["servidor"])).CargarCertificadoCesion(((objUsario)Session["usuarios"]).SCodigoEmp, txtSecuencial.Text, out sError);
        if (dt.Tables.Count > 0 && dt.Tables[1].Rows.Count > 0)
        {
            if (dt.Tables[1].Rows[0]["tipo_comprador"].ToString().Equals("S"))
            {
                txtSocioCesion.Text = dt.Tables[1].Rows[0]["codigo_socio"].ToString();
                txtNombreSocioCesion.Text = dt.Tables[1].Rows[0]["nombres"].ToString();
                txtNumeroIDSecion.Text = dt.Tables[1].Rows[0]["num_identificacion"].ToString();
                txtFechaCesion_CalendarExtender.SelectedDate = Convert.ToDateTime(dt.Tables[1].Rows[0]["fecha_venta"].ToString());
                grdCuentas0.DataSource = dt.Tables[0];
                grdCuentas0.DataBind();
                cmdGrabar.Enabled = false;
                optSocio_CheckedChanged(null, null);
            }
            else
            {
                txtNombreSocioNoCesion.Text = dt.Tables[1].Rows[0]["nombres"].ToString();
                txtIdSocioNoCesion.Text = dt.Tables[1].Rows[0]["num_identificacion"].ToString();
                txtDireccionSocioNoCesion.Text = dt.Tables[1].Rows[0]["direccion"].ToString();
                txtTelefonoSocioNoCesion.Text = dt.Tables[1].Rows[0]["telefono"].ToString();
                txtFechaCesionNoCliente_CalendarExtender.SelectedDate = Convert.ToDateTime(dt.Tables[1].Rows[0]["fecha_venta"].ToString());
                cmdGrabar.Enabled = false;
                optNoSocio_CheckedChanged(null, null);
            }
        }
        else
        {
            cmdGrabar.Enabled = true;
            optSocio.Checked = true;
            optNoSocio.Checked = false;
            txtSocioCesion.Text = "";
            txtNombreSocioCesion.Text = "";
            txtNumeroIDSecion.Text = "";
            txtFechaCesion_CalendarExtender.SelectedDate = System.DateTime.Today;
            grdCuentas0.DataSource = null;
            grdCuentas0.DataBind();
            txtNombreSocioNoCesion.Text = "";
            txtIdSocioNoCesion.Text = "";
            txtDireccionSocioNoCesion.Text = "";
            txtTelefonoSocioNoCesion.Text = "";
            txtFechaCesionNoCliente_CalendarExtender.SelectedDate = System.DateTime.Today;
            optSocio_CheckedChanged(null, null);
        }
        ModalPopupExtender2.Show();
    }
    protected void LinkButton4_Click(object sender, EventArgs e)
    {
        ModalPopupExtender2.Hide();
        ModalPopupExtender4.Show();
    }
    protected void optSocio_CheckedChanged(object sender, EventArgs e)
    {
        pnlSocio.Style.Add("display", "");
        pnlNoSocio.Style.Add("display", "none");
        ModalPopupExtender2.Show();
    }
    protected void optNoSocio_CheckedChanged(object sender, EventArgs e)
    {
        pnlSocio.Style.Add("display", "none");
        pnlNoSocio.Style.Add("display", "");
        ModalPopupExtender2.Show();
    }
    protected void grdBusqueda_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sMensajeError, sEtiqueta;

        if (e.CommandName == "salir")
        {
            string mensajeError, etiqueta;

            try
            {
                pnlConfigTasas.Enabled = true;
                lnkEstadoAtoriza.Text = "";
                lblEstadAutorizaAux.Text = "";

                decimal sTasaParametriza = 0;

                int rowNum = int.Parse(e.CommandArgument.ToString());
                string sCodigo = ((TextBox)grdBusqueda.Rows[rowNum].FindControl("txtCodigoPlazo")).Text;
                string sEstado = ((TextBox)grdBusqueda.Rows[rowNum].FindControl("txtEstado")).Text;
                lblEstadAutorizaAux.Text = ((Label)grdBusqueda.Rows[rowNum].FindControl("lblEstadoAutorizaGRD")).Text;

                lblObservacionesAuto.Text = ((Label)grdBusqueda.Rows[rowNum].FindControl("lblObservacionesAutoGRD")).Text;
                lblObservacionesException.Text = ((Label)grdBusqueda.Rows[rowNum].FindControl("lblObservacionesExcepGRD")).Text;

                (new clsValidacion()).guardaInfoSistema((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], "0", "0", txtSocio.Text, CODIGO_OPCION, sCodigo, "BUSQUEDA_DPF", out mensajeError, out etiqueta);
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

                if (!sEstado.Equals("PENDIENTE"))
                {
                    cmdCesionCertificado.Style.Add("display", "none");
                }

                if (lblEstadAutorizaAux.Text == "V")
                {
                    lnkEstadoAtoriza.Text = "AUTORIZADO";
                    cmdGrabarCertificado.Style.Add("display", "");
                }
                else
                {
                    cmdGrabarCertificado.Style.Add("display", "none");
                }



                if (sEstado == "EXCEPCION")
                {
                    //grdBeneficiario.Enabled = true;
                    grdCuentas.Enabled = true;
                    pnlConfigTasas.Enabled = false;
                }
                else
                {
                    //grdBeneficiario.Enabled = false;
                    grdCuentas.Enabled = false;
                }

                cmdCesionCertificado.Style.Add("display", "");

                txtCapital.Style.Add("readonly", "readonly");
                txtDiasPlazo.Style.Add("readonly", "readonly");
                cmdReasignacion.Style.Add("display", "none");

                txtTazaInteres.Attributes.Add("readonly", "readonly");
                txtMoneda.Attributes.Add("readonly", "readonly");
                lstMoneda.Enabled = false;
                cmbTipo.Attributes.Add("display", "");
                lbltipo.Visible = true;
                cmbTipo.Enabled = false;

                if (sEstado.Equals("PENDIENTE"))
                {
                    if (lblAccionNroDocumento.Text == "S")
                        cmdReasignacion.Style.Add("display", "");
                    else
                        cmdReasignacion.Style.Add("display", "none");
                }

                DataSet dt = (new clsCertificados((objGeneral)Session["servidor"])).CargarCertificado(((objUsario)Session["usuarios"]).SCodigoEmp, sCodigo, CLASE_POLIZA, out sError);
                if (sError.Length == 0)
                {
                    txtSecuencial.Text = dt.Tables[0].Rows[0]["codigo_plazo"].ToString();
                    txtCodigoCertificado.Text = dt.Tables[0].Rows[0]["numero_certificado"].ToString();
                    txtMoneda.Text = dt.Tables[0].Rows[0]["codigo_moneda"].ToString();
                    txtMoneda_TextChanged(null, null);
                    txtSocio.Text = dt.Tables[0].Rows[0]["codigo_socio"].ToString();

                    try
                    {
                        cmbUsuarios.SelectedValue = dt.Tables[0].Rows[0]["codigo_usuario_asesor"].ToString();
                        cmbUsuarios_TextChanged(null, null);
                    }
                    catch (Exception ex)
                    {
                        cmbUsuarios.SelectedIndex = 0;
                    }
                    //necesario para nueva condicion de valor certificados de aportacion solo es modificaion en pantalla
                    decimal dValCertAportacion = Convert.ToDecimal(dt.Tables[0].Rows[0]["total"].ToString()) - Convert.ToDecimal(dt.Tables[0].Rows[0]["valor_capitaliza"].ToString());

                    txtNombreSocio.Text = dt.Tables[0].Rows[0]["nombres"].ToString();
                    txtNumeroID.Text = dt.Tables[0].Rows[0]["identificacion"].ToString();
                    txtCapital.Text = dt.Tables[0].Rows[0]["capital"].ToString();
                    txtDiasPlazo.Text = dt.Tables[0].Rows[0]["diasplazo"].ToString();
                    cmbTipo.SelectedValue = dt.Tables[0].Rows[0]["forma_pago_interes"].ToString();
                    txtTazaInteres.Text = dt.Tables[0].Rows[0]["tasa_interes"].ToString();
                    chkRetencion.Checked = dt.Tables[0].Rows[0]["tiene_retencion"].ToString().Equals("N") ? false : true;
                    chkRenovacion.Checked = dt.Tables[0].Rows[0]["renovacion"].ToString().Equals("N") ? false : true;
                    txtTotalInteres.Text = dt.Tables[0].Rows[0]["interes"].ToString();
                    txtTotalRetImpPagoInt.Text = dt.Tables[0].Rows[0]["retencion_imp_renta"].ToString();
                    //necesario para nueva condicion de valor certificados de aportacion solo es modificaion en pantalla
                    txtTotalTotal.Text = Convert.ToString(dValCertAportacion);
                    txtTotalIntMensual.Text = dt.Tables[0].Rows[0]["interes_mensual"].ToString();
                    txtFechaCaptacion.Text = dt.Tables[0].Rows[0]["fecha_captacion"].ToString();
                    txtFechaVencimiento.Text = Convert.ToDateTime(dt.Tables[0].Rows[0]["fecha_vencimiento"].ToString()).ToShortDateString();
                    lnkEstado.Text = dt.Tables[0].Rows[0]["estado"].ToString();
                    txtCodPorcentaje.Text = dt.Tables[0].Rows[0]["PORCENTAJE_IMPUESTO_RENTA"].ToString();
                    //necesario para nueva condicion de valor certificados de aportacion 
                    //txtCertAportacion.BorderColor = System.Drawing.Color.FromArgb(69, 170, 242);
                    //txtCertAportacion.BackColor = System.Drawing.Color.FromArgb(255, 255, 102);
                    txtCertAportacion.Text = dt.Tables[0].Rows[0]["valor_capitaliza"].ToString();

                    ddlTpoPoliza.SelectedValue = dt.Tables[0].Rows[0]["TIPO_POLIZA"].ToString();
                    ddlTpoPoliza_SelectedIndexChanged(null, null);
                    txtCodigoPolizaCancelada.Text = dt.Tables[0].Rows[0]["poliza_renovada"].ToString();
                    grdCuentas.DataSource = dt.Tables[1];
                    grdCuentas.DataBind();


                    dtInfoSocio.PlazoFijoBeneficiariosDataTable dtDetalle = new dtInfoSocio.PlazoFijoBeneficiariosDataTable();
                    dtDetalle.Merge(dt.Tables[2], true, MissingSchemaAction.Ignore);
                    ViewState.Add("detalle", dtDetalle);


                    grdbeneficiarios.DataSource = dtDetalle;
                    grdbeneficiarios.DataBind();


                    try
                    {
                        ddlTipoBeneficiario.SelectedValue = dt.Tables[0].Rows[0]["tipo_beneficiario"].ToString();
                        ddlTipoBeneficiario_SelectedIndexChanged(null, null);
                    }
                    catch
                    {
                        ddlTipoBeneficiario.SelectedValue = "99";
                    }


                    cmdBuscarCertificado.Focus();

                    grdParametros.DataSource = dt.Tables[3];
                    grdParametros.DataBind();
                    try
                    {
                        ((RadioButton)grdCuentas.Rows[0].FindControl("optSeleccionar")).Checked = true;
                    }
                    catch
                    { }

                    for (int i = 0; i < grdParametros.Rows.Count; i++)
                    {
                        if (grdParametros.Rows[i].Cells[0].Text == "1")
                        {
                            sTasaParametriza = Convert.ToDecimal(grdParametros.Rows[i].Cells[2].Text);
                        }
                    }

                    #region REQ 2185
                    btnDocumentos.Enabled = true;
                    /*if (Convert.ToDecimal(txtTazaInteres.Text) != sTasaParametriza)
                        btnDocumentos.Enabled = true;
                    else
                        btnDocumentos.Enabled = false;*/
                    #endregion

                    divObsTasa.Visible = false;
                    div_Exception.Visible = false;
                    chkModificarTasa.Checked = false;
                    txtObservacionesCambioTasa.Text = null;
                    if (dt.Tables[4].Rows.Count != 0)
                    {
                        txtObservacionesCambioTasa.Text = dt.Tables[4].Rows[0]["observac_excepcion"].ToString();

                        for (int i = 0; i < grdParametros.Rows.Count; i++)
                        {
                            if (grdParametros.Rows[i].Cells[0].Text == "1")
                            {
                                if (Convert.ToDecimal(txtTazaInteres.Text) > Convert.ToDecimal(grdParametros.Rows[i].Cells[2].Text))
                                {
                                    TipoExcepciones(out sMensajeError, out sEtiqueta);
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
                                    chkModificarTasa.Checked = true;
                                    divObsTasa.Visible = true;
                                    div_Exception.Visible = true;
                                    ddlExcepciones.SelectedValue = dt.Tables[4].Rows[0]["codigo_excepcion"].ToString();
                                }
                            }
                        }
                    }
                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RECUPERAR CERTIFICADO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RECUPERAR CERTIFICADO");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR CERTIFICADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR CERTIFICADO");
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
        string sTipoComprador = "", sNombres = "", sId = "", sNumCut = "", sFecha = "", sPVError, mensaje;
        if (optSocio.Checked)
        {
            sTipoComprador = "S";
            sNombres = txtNombreSocioCesion.Text;
            sId = txtNumeroIDSecion.Text;
            txtFechaCesion_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaCesion.Text);
            sFecha = txtFechaCesion_CalendarExtender.SelectedDate.Value.ToString(clsVariables.SFormatoFecha);
        }
        else
        {
            sTipoComprador = "N";
            sNombres = txtNombreSocioNoCesion.Text;
            sId = txtIdSocioNoCesion.Text;
            sNumCut = "0";
            txtSocioCesion.Text = "0";
            txtFechaCesionNoCliente_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaCesionNoCliente.Text);
            sFecha = txtFechaCesionNoCliente_CalendarExtender.SelectedDate.Value.ToString(clsVariables.SFormatoFecha);
        }
        if (sTipoComprador == "S")
        {
            for (int i = 0; i < grdCuentas0.Rows.Count; i++)
            {
                if (((RadioButton)grdCuentas0.Rows[i].FindControl("optSeleccionar0")).Checked)
                {
                    sNumCut = ((TextBox)grdCuentas0.Rows[i].FindControl("txtNumCuenta0")).Text;
                }
            }
            if (sNumCut.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("Seleccione una Cuenta", "Exitosamente");
                return;
            }
        }

        Boolean respuesta = (new clsCertificados((objGeneral)Session["servidor"])).verificarCesionUsuarioRol(((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                                              txtSocioCesion.Text,
                                                                                                              ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                              ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                                              out sPVError,
                                                                                                              out sError,
                                                                                                              out mensaje
                                                                                                              );

        if (sError.Trim().Length > 0)
        {
            OKMessageBox1.ShowMessage(sError, "Error");
            return;
        }

        if (sPVError.Trim().Length > 0)
        {
            OKMessageBox1.ShowMessage(sPVError, "Error");
            return;
        }

        if (mensaje.Trim().Length > 0)
        {
            OKMessageBox1.ShowMessage(mensaje, "Atención");
            return;
        }


        if ((new clsCertificados((objGeneral)Session["servidor"])).GrabarDatosCession(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                ((objUsario)Session["usuarios"]).SCodAge, txtSecuencial.Text, sTipoComprador, txtSocioCesion.Text,
                                                                                sNombres, sId, sNumCut, ((objUsario)Session["usuarios"]).SCodigoUser, txtDireccionSocioNoCesion.Text,
                                                                                txtTelefonoSocioNoCesion.Text, sFecha, out sPVError, out sError))
        {
            if (sPVError.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("Grabado Exitosamente", "Exitosamente");
                ModalPopupExtender2.Hide();
            }
            else
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GRABAR DATOS SESION", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GRABAR DATOS SESION");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABAR DATOS SESION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR DATOS SESION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void Button3_Click(object sender, EventArgs e)// txtDiasPlazo dias plazo
    {
        //chkModificarTasa.Checked = false;
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        chkRetencion.Enabled = false;

        if (txtCapital.Text.Trim().Length == 0)
        {
            return;
        }
        if (txtDiasPlazo.Text.Trim().Length == 0)
        {
            txtDiasPlazo.Focus();
            cmbTipo.Style.Add("display", "none");
            return;
        }
        try
        {

            cmbTipo.Enabled = true;
            cmbTipo.SelectedIndex = 0;
            System.Collections.ArrayList arr = new System.Collections.ArrayList();
            DataSet dt = (new clsCaja((objGeneral)Session["servidor"])).CargarP_Certificados_Parametros(txtMoneda.Text,
                                    txtActividad.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, txtProducto.Text, "1",
                                    ((objUsario)Session["usuarios"]).SCodigoUser, (txtCapital.Text), (txtDiasPlazo.Text),
                                    cmbTipo.SelectedValue.ToString(), txtCodPorcentaje.Text, txtSocio.Text, CLASE_POLIZA, out arr, out sPvError, out sError);
            if (sError.Length != 0)
            {
                cmbTipo.Style.Add("display", "none");
                txtTazaInteres.Text = "";
                txtTotalInteres.Text = "";
                txtTotalRetImpPagoInt.Text = "";
                txtTotalTotal.Text = "";
                txtTotalIntMensual.Text = "";
                txtFechaVencimiento.Text = "";
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR PARAMETROS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR PARAMETROS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            if (sPvError.Length != 0)
            {
                cmbTipo.Style.Add("display", "none");
                txtTazaInteres.Text = "";
                txtTotalInteres.Text = "";
                txtTotalRetImpPagoInt.Text = "";
                txtTotalTotal.Text = "";
                txtTotalIntMensual.Text = "";
                txtFechaVencimiento.Text = "";

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR PARAMETROS", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR PARAMETROS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            grdParametros.DataSource = dt.Tables[0];
            grdParametros.DataBind();
            //txtCertAportacion.BorderColor = System.Drawing.Color.FromArgb(69, 170, 242);
            //txtCertAportacion.BackColor = System.Drawing.Color.FromArgb(255, 255, 102);

            lblCambiaTasa.Text = Convert.ToString(arr[0].ToString());
            txtTazaInteres.Attributes.Add("readonly", "readonly");
            if (arr[0].ToString().Equals("0"))
            {
                chkModificarTasa.Visible = true;
                //txtTazaInteres.Attributes.Add("readonly", "readonly");
            }
            else
            {
                chkModificarTasa.Visible = true;
                //txtTazaInteres.Attributes.Remove("readonly");
            }

            if (arr[1].ToString().Equals("S"))
                chkRetencion.Checked = true;
            else
                chkRetencion.Checked = false;
            try
            {
                txtTazaInteres.Text = arr[2].ToString().Replace(",", ".");
                txtTotalInteres.Text = arr[3].ToString().Replace(",", ".");
                txtTotalIntMensual.Text = Convert.ToDecimal(arr[4].ToString()).ToString("###,##0.00");
                txtTotalRetImpPagoInt.Text = Convert.ToDecimal(arr[5].ToString().Replace(",",".")).ToString("###,##0.00");
            }
            catch { }
            if (txtTotalIntMensual.Text.Trim().Equals("0"))
            {
                txtTotalIntMensual.Style.Add("display", "none");
                lblIntMensual.Style.Add("display", "none");
                lbltipo.Visible = false;
            }
            txtTotalTotal.Text = arr[6].ToString().Replace(",", ".");
            txtFechaVencimiento.Text = Convert.ToDateTime(arr[7].ToString()).ToShortDateString();

            lblDia.Text = arr[8].ToString();

            DataSet dtferiados = ((new clsInformacion(objGen)).CargarDatosSql("select nombre_feriado from sifv_feriados_ec where trunc(fecha)=  to_date('" + txtFechaVencimiento.Text + "','dd/mm/yyyy') ", out sError));

            if (dtferiados.Tables[0].Rows.Count != 0)
            {
                OKMessageBox1.ShowMessage("No puede realizar un DPF la fecha de vencimiento es un día Feriado " + dtferiados.Tables[0].Rows[0]["nombre_feriado"].ToString(), "Atención");
                return;
            }

            if (lblDia.Text.Trim() == "SÁBADO" || lblDia.Text.Trim() == "DOMINGO")
            {
                cmbTipo.Style.Add("display", "none");
                txtTazaInteres.Text = "";
                txtTotalInteres.Text = "";
                txtTotalRetImpPagoInt.Text = "";
                txtTotalTotal.Text = "";
                txtTotalIntMensual.Text = "";
                txtFechaVencimiento.Text = "";

                OKMessageBox1.ShowMessage("No puede realizar un DPF ya que su fecha de vencimiento es el día  " + lblDia.Text.Trim(), "Atención");
                return;
            }

            #region Validar fechas de precancelacion
            DateTime fecha = new DateTime();
            if (DateTime.TryParseExact(txtFechaVencimiento.Text, "dd/MM/yyyy",
                           System.Globalization.CultureInfo.InvariantCulture,
                           System.Globalization.DateTimeStyles.None,
                           out fecha))
            {

                //fecha = fecha.AddDays(1);

                //if (fecha.DayOfWeek == DayOfWeek.Saturday || fecha.DayOfWeek == DayOfWeek.Sunday)
                //{
                //    OKMessageBox1.ShowMessage("PRECANCELACIÓN ES UN DÍA SABADO O DOMINGO NO PROCEDE", "ERROR EN FECHA DE PRECANCELACION");
                //    return;
                //}

                if (fecha.Day >= 25)
                {
                    OKMessageBox1.ShowMessage("Estimado usuario no puede realizar DPF con fecha de vencimiento " + Convert.ToDateTime(txtFechaVencimiento.Text).ToString("dd/MM/yyyy") + 
                        "<br>" + "Por favor incremente o disminuya los Días Plazo.", "CERTIFICADO PLAZO FIJO");
                    return;
                }

            }
            else
            {
                OKMessageBox1.ShowMessage("El formato de la fecha es invalido", "Atención");
                return;
            }
            #endregion

            cmbTipo.Style.Add("display", "");
            lbltipo.Visible = true;

            txtCertAportacion.Text = Convert.ToDecimal(arr[9].ToString()).ToString("###,##0.00");




        }
        catch (Exception ee)
        {
            cmbTipo.Style.Add("display", "none");
            txtTazaInteres.Text = "";
            txtTotalInteres.Text = "";
            txtTotalRetImpPagoInt.Text = "";
            txtTotalTotal.Text = "";
            txtTotalIntMensual.Text = "";
            txtFechaVencimiento.Text = "";
        }
    }
    protected void cmdImprimirCertificado_Click(object sender, EventArgs e)
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            clsTexto t = new clsTexto();

            string sCantletr = "";

            DataSet ds = (new clsInformacion((objGeneral)Session["servidor"])).p_plazo_fijo(objUse.SCodigoEmp, txtSocio.Text, txtSecuencial.Text, out sCantletr, out sError);

            if (ds.Tables[0].Rows.Count == 0)
                ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + "Nada que imprimir.." + "');", true);

            // t.fConsolas("");
            t.centro("");
            // t.grande("");
            t.negrita("COOPERATIVA DE AHORRO Y CREDITO " + objUse.SNomEmp);
            t.salto();

            t.negrita("CERTIFICADO DE DEPOSITO # " + txtCodigoCertificado.Text);
            t.salto();
            t.grilla("");

            t.fConsolas("");
            t.negrita(t.igualaDer("DOCUMENTO FISICO Nro.      ", 26) + txtSecuencial.Text);
            t.salto();
            t.negrita(t.igualaDer("BENEFICIARIO:              ", 26) + txtNumeroID.Text + "    " + txtNombreSocio.Text);
            t.salto();
            t.negrita(t.igualaDer("VALOR DEL DEPOSITO:        ", 26) + ds.Tables[0].Rows[0]["TOTAL"].ToString() + "  " + sCantletr);
            t.salto();
            t.negrita(t.igualaDer("TASA NOMINAL ANUAL:        ", 26) + ds.Tables[0].Rows[0]["TASA_INTERES"].ToString());
            t.salto();
            t.negrita(t.igualaDer("PLAZO NEGOCIADO:           ", 26) + ds.Tables[0].Rows[0]["DIASPLAZO"].ToString() + " días");
            t.salto();
            t.negrita(t.igualaDer("FECHA DE EMISION:          ", 26) + ds.Tables[0].Rows[0]["FECHA_EMISION"].ToString());
            t.salto();
            t.negrita(t.igualaDer("FECHA DE VENCIMIENTO:      ", 26) + ds.Tables[0].Rows[0]["FECHA_VENCIMIENTO"].ToString());
            t.salto();
            t.negrita(t.igualaDer("VALOR INTERESES GENERADO:  ", 26) + ds.Tables[0].Rows[0]["INTERES"].ToString());
            t.salto();
            t.negrita(t.igualaDer("IMPUESTO RETENIDO:         ", 26) + ds.Tables[0].Rows[0]["RETENCION_IMP_RENTA"].ToString());
            t.salto();
            t.negrita(t.igualaDer("VALOR NETO A RECIBIR:      ", 26) + ds.Tables[0].Rows[0]["CAPITAL"].ToString());
            t.salto();
            t.salto();

            t.fTahoma("");
            t.normal("");
            t.bloque("La COOPERATIVA DE AHORRO Y CREDITO " + objUse.SNomEmp + ", se obliga en forma incondicional e irrevocablemente pagar conforme las condiciones de este título el valor de la inversión más los intereses pactados contra  la presentación de este documento previa la retención de los  impuestos que se causen de conformidad con la ley de Regimen tributario vigente y con apego a las estipulaciones que constan en este documento.");

            t.bloque("Yo " + txtNombreSocio.Text.ToUpper() + " autorizo a la COOPERATIVA DE AHORRO Y CREDITO " + objUse.SNomEmp + " que en caso de fallecimiento este CERTIFICADO DEPOSITO sea pagado previa presentación del CERTIFICADO DE DEPÓSITO a: " + ds.Tables[0].Rows[0]["OT_BENEFICIARIO"].ToString());
            t.salto();

            t.negrita("___________________________               ___________________________");
            t.salto();
            t.normal("            SOCIO                                  COOPERATIVA DE AHORRO Y CREDITO ");

            t.normal("      CI/RUC: " + txtNumeroID.Text + "                                            " + objUse.SNomEmp);
            t.salto();

            t.cierra();
            agregarTexto(t.L, !chkWord.Checked);
            chkWord.Checked = true;
        }
        catch (Exception ex)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + "Error: " + ex.Message + "');", true);
        }
    }

    protected void cmbUsuarios_TextChanged(object sender, EventArgs e)
    {
        txtCodRef.Text = cmbUsuarios.SelectedValue.ToString();
    }
    protected void txtCodRef_TextChanged(object sender, EventArgs e)
    {
        string vuelve = cmbUsuarios.SelectedValue;

        try
        {
            cmbUsuarios.SelectedValue = txtCodRef.Text;
        }
        catch
        {
            cmbUsuarios.SelectedValue = vuelve;
        }
    }
    protected void txtCodPorcentaje_TextChanged(object sender, EventArgs e)
    {
        string vuelve = cmbPorcentajes.SelectedValue;

        try
        {
            cmbPorcentajes.SelectedValue = txtCodPorcentaje.Text;
        }
        catch
        {
            cmbPorcentajes.SelectedValue = vuelve;
        }

    }
    protected void cmbPorcentajes_TextChanged(object sender, EventArgs e)
    {
        txtCodPorcentaje.Text = cmbPorcentajes.SelectedValue.ToString();
    }

    protected void txtTipo_TextChanged(object sender, EventArgs e)
    {
        string vuelve = cmbPorcentajes.SelectedValue;

        try
        {
            cmbTipo.SelectedValue = txtTipo.Text;
        }
        catch
        {
            cmbTipo.SelectedValue = vuelve;
        }
    }


    protected void cmbPorcentajes_SelectedIndexChanged(object sender, EventArgs e)
    {
        chkRetencion_CheckedChanged(null, null);
    }

    /*//////////////////////////////////////////////////////////////////////////////////////////
     //////////////////PERMITE REGRESR AL ESTADO ECONOMICO/////////////////////////////////////
     /////////////////////////////////////////////////////////////////////////////////////////*/
    protected void btnRegEstEcono_Click(object sender, EventArgs e)
    {
        if (lblCU.Text == "1")
        {
            Response.Redirect("estadoEconomico.aspx?valor1=" + lblCU.Text + "&valor2=" + txtSocio.Text);
        }
        else
        {
            Response.Redirect("CambioSucursal.aspx?valor1=" + lblCU.Text + "&valor2=" + txtSocio.Text);
        }
    }
    /*////////////////////////////////////////////////////////////////////////////////////////
     ////////////////////////////////////////////////////////////////////////////////////////*/
    protected void grdBusqueda_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdBusqueda.PageIndex = e.NewPageIndex;
        BuscarCertificado();

    }
    protected void ImpCertPdf_Click(object sender, EventArgs e)
    {
        string usuario = Session["Habilita"] as string;

        if (usuario != "1")
        {
            OKMessageBox1.ShowMessage("Tiene que imprimir antes la Autorización de Débito.");
            return;
        }

        try
        {
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\CertDepPf_" + sIP + ".pdf";

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            string sCantletr = "";
            decimal vCertAport = 0;

            DataSet ds = (new clsInformacion((objGeneral)Session["servidor"])).p_plazo_fijo(objUse.SCodigoEmp, txtSocio.Text, txtSecuencial.Text, out sCantletr, out sError);

            vCertAport = Convert.ToDecimal(ds.Tables[0].Rows[0]["total"].ToString()) - Convert.ToDecimal(ds.Tables[0].Rows[0]["valor_capitaliza"].ToString());

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(25, 30, 05, 30);

            //Doc.SetMargins(10.0f, 10.0f, 10.0f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();
            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 8, Font.BOLDITALIC);
            Font letravalor = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 10, Font.BOLD);
            Font letraAFavor = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 8, Font.BOLD);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letraTitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraParrf1 = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 8, Font.BOLD);
            Font letraParrf2 = FontFactory.GetFont(FontFactory.TIMES, 6, Font.NORMAL);

            string sCiudad = "";
            //DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad from sifv_sucursales WHERE codigo_sucursal =" + objUse.SCodSuc, out sError));
            DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad from sifv_sucursales s where s.codigo_sucursal = " + objUse.SCodSuc, out sError));
            if (sError.Length == 0)
            {
                sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString();
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : DATOS CIUDAD IMPRESION");
                return;
            }


            PdfPTable tCara1 = new PdfPTable(3);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tCara1.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tCara1.TotalWidth = page.Width - 160;                 //Le damos el tamaño de la tabla
                                                                  //tCara1.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tCara1.HorizontalAlignment = 0;
            float[] widthstCara1 = new float[] { .3f, .2f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tCara1.SetWidths(widthstCara1);                            //Agregamos los anchos a nuestra tabla
            tCara1.SpacingBefore = 10f;
            //  tCara1.SpacingAfter = 130f;


            PdfPTable tCara2 = new PdfPTable(3);
            tCara2.WidthPercentage = 100;
            tCara2.TotalWidth = page.Width - 160;
            tCara2.HorizontalAlignment = 0;
            float[] widthstCara2 = new float[] { .3f, .3f, .1f };
            tCara2.SetWidths(widthstCara2);
            //  tCara2.SpacingBefore = 10f;

            PdfPTable tPfCara2 = new PdfPTable(2);
            tPfCara2.WidthPercentage = 100;
            tPfCara2.TotalWidth = page.Width - 160;
            tPfCara2.HorizontalAlignment = 0;
            float[] widthstPfCara2 = new float[] { 0.08f, .7f };
            tPfCara2.SetWidths(widthstPfCara2);

            string sDia = Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_emision"].ToString()).ToString(", dddd dd MMMM") + " de ";
            string sMes = Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_emision"].ToString()).Month.ToString("MMMM");// .Month.ToString();
            string sAnio = Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_emision"].ToString()).Year.ToString();

            /////////////////////////// REPORTE COOP. CREA  ///////////////////////////////

            PdfPCell celd = new PdfPCell(new Phrase("\n\n\n\n\n\n\n\n\n\n\n\n\n                                " + ds.Tables[0].Rows[0]["nombres_beneficiario"].ToString()
            + "            " + ds.Tables[0].Rows[0]["cedula_beneficiario"].ToString(), letravalor));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_LEFT;
            celd.Colspan = 3;
            celd.Padding = 07;

            PdfPCell celd2 = new PdfPCell(new Phrase("                                  " + Convert.ToDecimal(ds.Tables[0].Rows[0]["capital"].ToString()).ToString("###,###.00") + "              " + sCantletr + " dólares.", letravalor));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
            celd2.Colspan = 3;
            celd2.Padding = 07;

            PdfPCell celd4 = new PdfPCell(new Phrase("                                  " + ds.Tables[0].Rows[0]["fecha_emision"].ToString(), letravalor));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_LEFT;
            celd4.Colspan = 3;
            celd4.Padding = 07;

            PdfPCell celd5 = new PdfPCell(new Phrase("                                  " + Convert.ToDecimal(ds.Tables[0].Rows[0]["tasa_interes"].ToString()).ToString("###,###.00"), letravalor));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_LEFT;
            celd5.Colspan = 3;
            celd5.Padding = 08;

            PdfPCell celd6 = new PdfPCell(new Phrase("                                  " + ds.Tables[0].Rows[0]["diasplazo"].ToString() + "  días ", letravalor));
            celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd6.HorizontalAlignment = Element.ALIGN_LEFT;
            celd6.Colspan = 3;
            celd6.Padding = 08;

            PdfPCell celd7 = new PdfPCell(new Phrase("                                  " + ds.Tables[0].Rows[0]["fecha_vencimiento"].ToString(), letravalor));
            celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd7.HorizontalAlignment = Element.ALIGN_LEFT;
            celd7.Colspan = 3;
            celd7.Padding = 08;

            PdfPCell celd9 = new PdfPCell(new Phrase("                                  " + Convert.ToDecimal(vCertAport).ToString("###,###.00"), letravalor));
            celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd9.HorizontalAlignment = Element.ALIGN_LEFT;
            celd9.Colspan = 3;
            celd9.Padding = 08;

            PdfPCell celd10 = new PdfPCell(new Phrase("                                  " + "                             "));
            celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd10.HorizontalAlignment = Element.ALIGN_LEFT;
            celd10.Colspan = 3;
            celd10.Padding = 08;

            tCara1.AddCell(celd);
            //tCara1.AddCell(celd1);
            tCara1.AddCell(celd2);
            // tCara1.AddCell(celd3);
            tCara1.AddCell(celd4);
            tCara1.AddCell(celd5);
            tCara1.AddCell(celd6);
            tCara1.AddCell(celd7);

            if (ds.Tables[0].Rows[0]["FORMA_PAGO_INTERES"].ToString().Equals("VC"))
            {
                PdfPCell celd8 = new PdfPCell(new Phrase("                                  " + Convert.ToDecimal(ds.Tables[0].Rows[0]["interes"].ToString()).ToString("###,###.00")
                                                         + "  AL VENCIMIENTO    ", letravalor));
                celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                celd8.Colspan = 3;
                celd8.Padding = 08;
                tCara1.AddCell(celd8);

            }
            else
            {
                PdfPCell celd8 = new PdfPCell(new Phrase("                                  " + Convert.ToDecimal(ds.Tables[0].Rows[0]["interes_mensual"].ToString()).ToString("###,###.00")
                                                        + "  ( MENSUAL )                            " + Convert.ToDecimal(ds.Tables[0].Rows[0]["interes"].ToString()).ToString("###,###.00") + "  ( TOTAL )     ", letravalor));
                //+ " Certificados de Aportación:   " + Convert.ToDecimal(ds.Tables[0].Rows[0]["valor_capitaliza"].ToString()).ToString("###,###.00")
                celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                celd8.Colspan = 3;
                celd8.Padding = 08;
                tCara1.AddCell(celd8);

            }

            tCara1.AddCell(celd9);
            tCara1.AddCell(celd10);

            Doc.Add(tCara1);

            //PdfPCell celd10 = new PdfPCell(new Phrase("\n\n" + ds.Tables[0].Rows[0]["nombres_beneficiario"].ToString() + "\n", letravalor));
            //celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //celd10.HorizontalAlignment = Element.ALIGN_LEFT;
            //celd10.Colspan = 3;
            //celd10.Padding = 50;


            //PdfPCell celd11 = new PdfPCell(new Phrase("                 " + Convert.ToDecimal(ds.Tables[0].Rows[0]["capital"].ToString()).ToString("###,###.00") + "\n", letravalor));
            //celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //celd11.HorizontalAlignment = Element.ALIGN_LEFT;
            //celd11.Colspan = 3;
            // celd11.Padding = 01;

            //PdfPCell celd12 = new PdfPCell(new Phrase("                                                                                                          " + ds.Tables[0].Rows[0]["diasplazo"].ToString() + " dias\n\n", letravalor));
            //celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //celd12.HorizontalAlignment = Element.ALIGN_LEFT;
            //celd12.Colspan = 3;
            //celd12.Padding = 01;

            //PdfPCell celd13 = new PdfPCell(new Phrase("                                                                                                   " + Convert.ToDecimal(ds.Tables[0].Rows[0]["tasa_interes"].ToString()).ToString("###,###.00") + "\n\n\n\n\n\n\n\n", letravalor));
            //celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //celd13.HorizontalAlignment = Element.ALIGN_LEFT;
            //celd13.Colspan = 3;
            //  celd13.Padding = 40;


            //tCara2.AddCell(celd10);
            //tCara2.AddCell(celd11);
            //tCara2.AddCell(celd12);
            //tCara2.AddCell(celd13);


            PdfPCell celdespacio = new PdfPCell(new Phrase("\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n", letravalor));
            celdespacio.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdespacio.HorizontalAlignment = Element.ALIGN_LEFT;
            celdespacio.Colspan = 2;
            tPfCara2.AddCell(celdespacio);


            PdfPCell celParrf1 = new PdfPCell(new Phrase(" ", letraParrf1));
            celParrf1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celParrf1.HorizontalAlignment = Element.ALIGN_RIGHT;
            tPfCara2.AddCell(celParrf1);

            PdfPCell celParrf2 = new PdfPCell(new Phrase("                                                                                                                       "
            + "                                                                                                                                                    " + Convert.ToDecimal(ds.Tables[0].Rows[0]["valor_capitaliza"].ToString()).ToString("###,##0.00") + "\n\n\n\n", letraParrf2));
            celParrf2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celParrf2.HorizontalAlignment = Element.ALIGN_LEFT;
            tPfCara2.AddCell(celParrf2);



            DataSet dBeneficiarios = ((new clsInformacion(objGen)).CargarDatosSql("select NOMBRES||' - '||CEDULA  as nombres_beneficiario "
                                                                            + "from CAPTA_CERTDEP_OT_BENEFICIARIOS WHERE codigo_plazo =" + txtSecuencial.Text, out sError));

            int bandera = 0;
            if (ddlTipoBeneficiario.SelectedValue == "1")
            {
                if (dBeneficiarios.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dBeneficiarios.Tables[0].Rows.Count; i++)
                    {
                        bandera = bandera + 1;
                        PdfPCell celd15 = new PdfPCell(new Phrase("                                                                                                                 " + dBeneficiarios.Tables[0].Rows[i]["nombres_beneficiario"].ToString(), letraAFavor));
                        celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd15.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd15.Colspan = 3;
                        tCara2.AddCell(celd15);
                    }

                    if (bandera != 4)
                    {
                        if (dBeneficiarios.Tables[0].Rows.Count == 1)
                        {
                            bandera = 3;
                        }

                        if (dBeneficiarios.Tables[0].Rows.Count == 3)
                        {
                            bandera = 1;
                        }

                        for (int j = 0; j < bandera; j++)
                        {
                            PdfPCell celd15a = new PdfPCell(new Phrase("                                                                                                                 ", letraAFavor));
                            celd15a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd15a.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd15a.Colspan = 3;
                            tCara2.AddCell(celd15a);
                        }
                        bandera = 0;
                    }
                }

                PdfPCell celdAFavor = new PdfPCell(new Phrase("                                                                                                                 " + " ", letraAFavor));
                celdAFavor.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdAFavor.HorizontalAlignment = Element.ALIGN_LEFT;
                celdAFavor.Colspan = 3;
                celdAFavor.Padding = 0.02f;
                tCara2.AddCell(celdAFavor);

                PdfPCell celd14 = new PdfPCell(new Phrase("                                                                                                                 " + sCiudad + " " + sDia +/* " " + sMes + " " +*/ sAnio + "\n\n", letraAFavor));
                celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd14.HorizontalAlignment = Element.ALIGN_LEFT;
                celd14.Colspan = 3;
                tCara2.AddCell(celd14);
            }

            if (ddlTipoBeneficiario.SelectedValue == "2")
            {
                PdfPCell celd15 = new PdfPCell(new Phrase("                                                                                                                 " + ddlTipoBeneficiario.SelectedItem.Text, letraAFavor));
                celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd15.HorizontalAlignment = Element.ALIGN_LEFT;
                celd15.Colspan = 3;
                tCara2.AddCell(celd15);

                if (bandera != 4)
                {
                    bandera = 3;

                    for (int j = 0; j < bandera; j++)
                    {
                        PdfPCell celd15a = new PdfPCell(new Phrase("                                                                                                                 ", letraAFavor));
                        celd15a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd15a.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd15a.Colspan = 3;
                        tCara2.AddCell(celd15a);
                    }
                    bandera = 0;
                }

                PdfPCell celdAFavor = new PdfPCell(new Phrase("                                                                                                                 ", letraAFavor));
                celdAFavor.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdAFavor.HorizontalAlignment = Element.ALIGN_LEFT;
                celdAFavor.Colspan = 3;
                celdAFavor.Padding = 0.02f;
                tCara2.AddCell(celdAFavor);

                PdfPCell celd14 = new PdfPCell(new Phrase("                                                                                                                 " + sCiudad + " " + sDia + /*" " + sMes + " " +*/ sAnio + "\n\n", letraAFavor));
                celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd14.HorizontalAlignment = Element.ALIGN_LEFT;
                celd14.Colspan = 3;
                tCara2.AddCell(celd14);
            }



            if (ddlTipoBeneficiario.SelectedValue == "99")
            {
                bandera = 11;

                for (int j = 0; j < bandera; j++)
                {
                    PdfPCell celd15a = new PdfPCell(new Phrase(" ", letravalor));
                    celd15a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd15a.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd15a.Colspan = 3;
                    tCara2.AddCell(celd15a);

                }

                PdfPCell celdAFavor = new PdfPCell(new Phrase("                                                                                                                 ", letraAFavor));
                celdAFavor.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdAFavor.HorizontalAlignment = Element.ALIGN_LEFT;
                celdAFavor.Colspan = 3;
                celdAFavor.Padding = 0.02f;
                tCara2.AddCell(celdAFavor);

                //PdfPCell celd14 = new PdfPCell(new Phrase("                                                                                                                 " + sCiudad + " " + sDia/* + " " + sMes + " "*/ + sAnio + "\n\n", letraAFavor));
                //celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celd14.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd14.Colspan = 3;
                //tCara2.AddCell(celd14);

                bandera = 0;
            }

            ///////////////////////////// REPORTE COOP. CREA  ///////////////////////////////


            if (lblOriginal.Text.Length != 0)
            {

                Chunk c0 = new Chunk
                ("            " + lblOriginal.Text, FontFactory.GetFont("Verdana", 12, Font.BOLD));
                Paragraph p0 = new Paragraph();
                p0.Alignment = Element.ALIGN_LEFT;
                p0.Add(c0);
                Doc.Add(p0);

            }
            else
            {
                Chunk c0 = new Chunk
                ("            " + lblCopia.Text, FontFactory.GetFont("Verdana", 12, Font.BOLD));
                Paragraph p0 = new Paragraph();
                p0.Alignment = Element.ALIGN_LEFT;
                p0.Add(c0);
                Doc.Add(p0);
            }

            Doc.NewPage();
            ///impresión: Página 2
            Doc.Add(tPfCara2);
            Doc.Add(tCara2);

            if (lblOriginal.Text.Length != 0)
            {
                Chunk c0 = new Chunk
                ("            " + lblOriginal.Text, FontFactory.GetFont("Verdana", 12, Font.BOLD));
                Paragraph p0 = new Paragraph();
                p0.Alignment = Element.ALIGN_LEFT;
                p0.Add(c0);
                Doc.Add(p0);
                lblOriginal.Text = "";
                lblPagCopia.Text = "C";
            }
            else
            {
                Chunk c0 = new Chunk
                ("             " + lblCopia.Text, FontFactory.GetFont("Verdana", 12, Font.BOLD));
                Paragraph p0 = new Paragraph();
                p0.Alignment = Element.ALIGN_LEFT;
                p0.Add(c0);
                Doc.Add(p0);
                lblCopia.Text = "";
            }

            if (lblPagCopia.Text.Length != 0)
            {

                Doc.NewPage();

                Doc.Add(tCara1);
                Chunk c01 = new Chunk
                ("            COPIA", FontFactory.GetFont("Verdana", 12, Font.BOLD));
                Paragraph p01 = new Paragraph();
                p01.Alignment = Element.ALIGN_LEFT;
                p01.Add(c01);
                Doc.Add(p01);

                Doc.NewPage();

                Doc.Add(tPfCara2);
                Doc.Add(tCara2);
                Chunk c02 = new Chunk
                ("            COPIA", FontFactory.GetFont("Verdana", 12, Font.BOLD));
                Paragraph p02 = new Paragraph();
                p02.Alignment = Element.ALIGN_LEFT;
                p02.Add(c02);
                Doc.Add(p02);
                lblPagCopia.Text = "";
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR DEPOSITO FIJO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR DEPOSITO FIJO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    private void ShowPdf(string strS)
    {

        Response.ClearContent();
        Response.ClearHeaders();
        Response.ContentType = "application/pdf";
        Response.AddHeader
        ("Content-Disposition", "attachment; filename=" + strS);
        Response.TransmitFile(strS);
        Response.End();
        Response.WriteFile(strS);
        Response.Flush();
        Response.Clear();
    }

    protected void GenerateReport(object sender, EventArgs e)
    {

        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        clsTexto t = new clsTexto();

        string sCantletr = "";
        DataSet ds = (new clsInformacion((objGeneral)Session["servidor"])).p_plazo_fijo(objUse.SCodigoEmp, txtSocio.Text, txtSecuencial.Text, out sCantletr, out sError);

        if (ds.Tables[0].Rows.Count == 0)
            ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + "Nada que imprimir.." + "');", true);

        Document document = new Document(PageSize.A4, 88f, 88f, 10f, 10f);
        Font normal = FontFactory.GetFont("Arial", 12, Font.NORMAL, BaseColor.BLACK);
        Font NormalFont = FontFactory.GetFont("Arial", 12, Font.NORMAL, BaseColor.BLACK);
        using (System.IO.MemoryStream memoryStream = new System.IO.MemoryStream())
        {
            PdfWriter writer = PdfWriter.GetInstance(document, memoryStream);
            Phrase phrase = null;
            PdfPCell cell = null;
            PdfPTable table = null;
            BaseColor color = null;


            document.Open();

            //Header Table
            table = new PdfPTable(2);
            table.TotalWidth = 500f;
            table.LockedWidth = true;
            table.SetWidths(new float[] { 0.3f, 0.7f });

            phrase = new Phrase();
            phrase.Add(new Chunk("Microsoft Northwind Traders Company\n\n", FontFactory.GetFont("Arial", 16, Font.BOLD, BaseColor.RED)));
            phrase.Add(new Chunk("107, Park site,\n", FontFactory.GetFont("Arial", 8, Font.NORMAL, BaseColor.BLACK)));
            phrase.Add(new Chunk("Salt Lake Road,\n", FontFactory.GetFont("Arial", 8, Font.NORMAL, BaseColor.BLACK)));
            phrase.Add(new Chunk("Seattle, USA", FontFactory.GetFont("Arial", 8, Font.NORMAL, BaseColor.BLACK)));
            cell = PhraseCell(phrase, PdfPCell.ALIGN_LEFT);
            cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
            table.AddCell(cell);

            //Separater Line
            color = new BaseColor(System.Drawing.ColorTranslator.FromHtml("#A9A9A9"));
            DrawLine(writer, 25f, document.Top - 79f, document.PageSize.Width - 25f, document.Top - 79f, color);
            DrawLine(writer, 25f, document.Top - 80f, document.PageSize.Width - 25f, document.Top - 80f, color);
            document.Add(table);

            table = new PdfPTable(2);
            table.HorizontalAlignment = Element.ALIGN_LEFT;
            table.SetWidths(new float[] { 0.3f, 1f });
            table.SpacingBefore = 20f;

            //Employee Details
            cell = PhraseCell(new Phrase("Employee Record", FontFactory.GetFont("Arial", 12, Font.UNDERLINE, BaseColor.BLACK)), PdfPCell.ALIGN_CENTER);
            cell.Colspan = 2;
            table.AddCell(cell);
            cell = PhraseCell(new Phrase(), PdfPCell.ALIGN_CENTER);
            cell.Colspan = 2;
            cell.PaddingBottom = 30f;
            table.AddCell(cell);

            DrawLine(writer, 160f, 80f, 160f, 690f, BaseColor.BLACK);
            DrawLine(writer, 115f, document.Top - 200f, document.PageSize.Width - 100f, document.Top - 200f, BaseColor.BLACK);

            table = new PdfPTable(2);
            table.SetWidths(new float[] { 0.5f, 2f });
            table.TotalWidth = 340f;
            table.LockedWidth = true;
            table.SpacingBefore = 20f;
            table.HorizontalAlignment = Element.ALIGN_RIGHT;

            //Employee Id
            table.AddCell(PhraseCell(new Phrase("Employee code:", FontFactory.GetFont("Arial", 8, Font.BOLD, BaseColor.BLACK)), PdfPCell.ALIGN_LEFT));
            cell = PhraseCell(new Phrase(), PdfPCell.ALIGN_CENTER);
            cell.Colspan = 2;
            cell.PaddingBottom = 10f;
            table.AddCell(cell);


            //Address
            table.AddCell(PhraseCell(new Phrase("Address:", FontFactory.GetFont("Arial", 8, Font.BOLD, BaseColor.BLACK)), PdfPCell.ALIGN_LEFT));
            table.AddCell(PhraseCell(phrase, PdfPCell.ALIGN_LEFT));
            cell = PhraseCell(new Phrase(), PdfPCell.ALIGN_CENTER);
            cell.Colspan = 2;
            cell.PaddingBottom = 10f;
            table.AddCell(cell);

            //Date of Birth
            table.AddCell(PhraseCell(new Phrase("Date of Birth:", FontFactory.GetFont("Arial", 8, Font.BOLD, BaseColor.BLACK)), PdfPCell.ALIGN_LEFT));
            cell = PhraseCell(new Phrase(), PdfPCell.ALIGN_CENTER);
            cell.Colspan = 2;
            cell.PaddingBottom = 10f;
            table.AddCell(cell);

            //Phone
            table.AddCell(PhraseCell(new Phrase("Phone Number:", FontFactory.GetFont("Arial", 8, Font.BOLD, BaseColor.BLACK)), PdfPCell.ALIGN_LEFT));
            cell = PhraseCell(new Phrase(), PdfPCell.ALIGN_CENTER);
            cell.Colspan = 2;
            cell.PaddingBottom = 10f;
            table.AddCell(cell);

            //Addtional Information
            table.AddCell(PhraseCell(new Phrase("Addtional Information:", FontFactory.GetFont("Arial", 8, Font.BOLD, BaseColor.BLACK)), PdfPCell.ALIGN_LEFT));
            document.Add(table);
            document.Close();
            byte[] bytes = memoryStream.ToArray();
            memoryStream.Close();
            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("Content-Disposition", "attachment; filename=Employee.pdf");
            Response.ContentType = "application/pdf";
            Response.Buffer = true;
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.BinaryWrite(bytes);
            Response.End();
            Response.Close();
        }
    }

    private static void DrawLine(PdfWriter writer, float x1, float y1, float x2, float y2, BaseColor color)
    {
        PdfContentByte contentByte = writer.DirectContent;
        contentByte.SetColorStroke(color);
        contentByte.MoveTo(x1, y1);
        contentByte.LineTo(x2, y2);
        contentByte.Stroke();
    }
    private static PdfPCell PhraseCell(Phrase phrase, int align)
    {
        PdfPCell cell = new PdfPCell(phrase);
        cell.BorderColor = BaseColor.WHITE;
        cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
        cell.HorizontalAlignment = align;
        cell.PaddingBottom = 2f;
        cell.PaddingTop = 0f;
        return cell;
    }
    private static PdfPCell ImageCell(string path, float scale, int align)
    {
        iTextSharp.text.Image image = iTextSharp.text.Image.GetInstance(HttpContext.Current.Server.MapPath(path));
        image.ScalePercent(scale);
        PdfPCell cell = new PdfPCell(image);
        cell.BorderColor = BaseColor.WHITE;
        cell.VerticalAlignment = PdfPCell.ALIGN_TOP;
        cell.HorizontalAlignment = align;
        cell.PaddingBottom = 0f;
        cell.PaddingTop = 0f;
        return cell;
    }
    protected void txtTazaInteres_TextChanged(object sender, EventArgs e)
    {
        txtCertAportacion.Text = "0.00";
        if (txtTipoPersona.Text.Trim().Equals("1"))
        {
            txtCodPorcentaje.Text = "2";
        }
        else
        {
            txtCodPorcentaje.Text = lblInsFinan.Text;
        }

        if (txtCapital.Text.Trim().Length == 0)
        {
            return;
        }
        if (txtDiasPlazo.Text.Trim().Length == 0)
        {
            txtDiasPlazo.Focus();
            cmbTipo.Style.Add("display", "none");
            return;
        }
        try
        {
            if (lblCambiaTasa.Text.Equals("0"))
            {
                for (int i = 0; i < grdParametros.Rows.Count; i++)
                {
                    if (grdParametros.Rows[i].Cells[0].Text == "1")
                    {
                        if (Convert.ToDecimal(txtTazaInteres.Text) != Convert.ToDecimal(grdParametros.Rows[i].Cells[2].Text))
                        {
                            txtTazaInteres.Text = "";
                            OKMessageBox1.ShowMessage("La Tasa ingresada no pude ser superior o inferior a la tasa parametrizada.");
                            return;
                        }
                    }
                }
            }
            else
            {
                for (int i = 0; i < grdParametros.Rows.Count; i++)
                {
                    if (grdParametros.Rows[i].Cells[0].Text == "1")
                    {
                        if (Convert.ToDecimal(txtTazaInteres.Text) < Convert.ToDecimal(grdParametros.Rows[i].Cells[2].Text))
                        {
                            txtTazaInteres.Text = "";
                            OKMessageBox1.ShowMessage("La Tasa ingresada no pude ser inferior a la tasa parametrizada.");
                            return;
                        }
                    }
                }
            }

            cmbTipo.Enabled = true;
            System.Collections.ArrayList arr = new System.Collections.ArrayList();
            DataSet dt = (new clsCaja((objGeneral)Session["servidor"])).CargarP_Certificados_ParamCambiaTasaInt(txtMoneda.Text,
                                    txtActividad.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, txtProducto.Text, "1",
                                    ((objUsario)Session["usuarios"]).SCodigoUser, (txtCapital.Text), (txtDiasPlazo.Text),
                                    cmbTipo.SelectedValue.ToString(), txtCodPorcentaje.Text, txtTazaInteres.Text, txtSocio.Text, CLASE_POLIZA, out arr, out sError);
            if (arr[0].ToString().Equals("0"))
                txtTazaInteres.Attributes.Add("readonly", "readonly");
            else
                txtTazaInteres.Attributes.Remove("readonly");
            if (arr[0].ToString().Equals("S"))
                chkRetencion.Checked = true;
            else
                chkRetencion.Checked = false;


            txtTotalInteres.Text = arr[1].ToString();
            txtTotalIntMensual.Text = arr[2].ToString();
            txtTotalRetImpPagoInt.Text = arr[3].ToString();
            if (txtTotalIntMensual.Text.Trim().Equals("0"))
            {
                txtTotalIntMensual.Style.Add("display", "none");
                lblIntMensual.Style.Add("display", "none");
                lbltipo.Visible = false;
            }
            txtTotalTotal.Text = arr[4].ToString();
            txtFechaVencimiento.Text = arr[5].ToString();
            cmbTipo.Style.Add("display", "");
            lbltipo.Visible = true;

            txtCertAportacion.Text = arr[6].ToString();

            string sMensajeError, sEtiqueta;
            div_Exception.Visible = false;
            for (int i = 0; i < grdParametros.Rows.Count; i++)
            {
                if (grdParametros.Rows[i].Cells[0].Text == "1")
                {
                    if (Convert.ToDecimal(txtTazaInteres.Text) == Convert.ToDecimal(grdParametros.Rows[i].Cells[2].Text))
                    {
                        OKMessageBox1.ShowMessage("La Tasa ingresada no pude ser igual a la tasa parametrizada.");
                        return;
                    }

                    if (Convert.ToDecimal(txtTazaInteres.Text) > Convert.ToDecimal(grdParametros.Rows[i].Cells[2].Text))
                    {
                        TipoExcepciones(out sMensajeError, out sEtiqueta);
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
                        else
                        {
                            ddlExcepciones.SelectedIndex = 0;
                            div_Exception.Visible = true;
                        }
                    }
                }
            }


        }
        catch (Exception ee)
        {
            cmbTipo.Style.Add("display", "none");
            txtTazaInteres.Text = "";
            txtTotalInteres.Text = "";
            txtTotalRetImpPagoInt.Text = "";
            txtTotalTotal.Text = "";
            txtTotalIntMensual.Text = "";
            txtFechaVencimiento.Text = "";
            txtCertAportacion.Text = "";
        }
    }

    protected void ImpCertPdfTabla_Click(object sender, EventArgs e)
    {
        try
        {
            clsTexto t = new clsTexto();
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\TabDPF_" + sIP + ".pdf";

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            //Doc.SetMargins(10.0f, 10.0f, 10.0f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();

            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 8, Font.BOLDITALIC);
            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraestado = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);

            PdfPTable tcab = new PdfPTable(3);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tcab.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tcab.TotalWidth = page.Width - 120;                 //Le damos el tamaño de la tabla
            tcab.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tcab.HorizontalAlignment = 0;
            float[] widthstcab = new float[] { .2f, .3f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tcab.SetWidths(widthstcab);                            //Agregamos los anchos a nuestra tabla
            tcab.SpacingBefore = 10f;
            //tfinf.SpacingAfter = 30f;

            PdfPTable tCabCal = new PdfPTable(6);
            tCabCal.WidthPercentage = 80;
            tCabCal.TotalWidth = page.Width - 90;
            tCabCal.LockedWidth = true;
            tCabCal.HorizontalAlignment = 0;
            float[] widths = new float[] { .1f, .1f, .1f, .1f, .1f, .1f };
            tCabCal.SetWidths(widths);

            PdfPTable tDetCal = new PdfPTable(6);
            tDetCal.WidthPercentage = 80;
            tDetCal.TotalWidth = page.Width - 90;
            tDetCal.LockedWidth = true;
            tDetCal.HorizontalAlignment = 0;
            float[] widthstDetCal = new float[] { .1f, .1f, .1f, .1f, .1f, .1f };
            tDetCal.SetWidths(widthstDetCal);
            tDetCal.SpacingBefore = 1f;

            PdfPTable ttotales = new PdfPTable(6);
            ttotales.WidthPercentage = 80;
            ttotales.TotalWidth = page.Width - 90;
            ttotales.LockedWidth = true;
            ttotales.HorizontalAlignment = 0;
            float[] widthsttotales = new float[] { .1f, .1f, .1f, .1f, .1f, .1f };
            ttotales.SetWidths(widthsttotales);
            tDetCal.SpacingAfter = 3f;

            PdfPTable tpie = new PdfPTable(3);
            tpie.WidthPercentage = 100;
            tpie.TotalWidth = page.Width - 120;
            tpie.LockedWidth = true;
            tpie.HorizontalAlignment = 0;
            float[] widthstpie = new float[] { .2f, .3f, .1f };
            tpie.SetWidths(widthstpie);
            tpie.SpacingBefore = 10f;
            //tfinf.SpacingAfter = 30f;

            /////**************INICIO CABECERA******************************

            PdfPCell celd = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp, letravalorPat));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 3;

            PdfPCell celd1 = new PdfPCell(new Phrase("TABLA REFERENCIAL DE PAGOS DE INTERÉS\n", letravalorPat));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_CENTER;
            celd1.Colspan = 3;

            PdfPCell celd2 = new PdfPCell(new Phrase("Socio :                              "
            + txtNombreSocio.Text + "                   Codigo Socio: " + txtSocio.Text, letravalor));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
            celd2.Colspan = 3;

            PdfPCell celd3 = new PdfPCell(new Phrase("Número Certificado:          "
            + txtCodigoCertificado.Text
            + "                   Tasa de Interes: " + txtTazaInteres.Text + "  %"
            + "         Valor Certificado Aportación : " + Convert.ToDecimal(txtCertAportacion.Text).ToString("###,##0.00"), letravalor));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_LEFT;
            celd3.Colspan = 3;

            PdfPCell celd4 = new PdfPCell(new Phrase("Fecha de Captación:          "
            + txtFechaCaptacion.Text + "                                 Capital: " + txtCapital.Text, letravalor));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_LEFT;
            celd4.Colspan = 3;

            PdfPCell celd5 = new PdfPCell(new Phrase("Fecha de Impresión:         "
            + System.DateTime.Now.ToShortDateString() + "\n\n", letravalor));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_LEFT;
            celd5.Colspan = 3;

            tcab.AddCell(celd);
            tcab.AddCell(celd1);
            tcab.AddCell(celd2);
            tcab.AddCell(celd3);
            tcab.AddCell(celd4);
            tcab.AddCell(celd5);
            Doc.Add(tcab);


            PdfPCell celd6 = new PdfPCell(new Phrase("Orden", letravalor));
            celd6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd6.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd7 = new PdfPCell(new Phrase("Fecha Vence", letravalor));
            celd7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd7.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd8 = new PdfPCell(new Phrase("Valor Interés", letravalor));
            celd8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd8.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd9 = new PdfPCell(new Phrase("Valor Reten", letravalor));
            celd9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd9.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd011 = new PdfPCell(new Phrase("Total a Recibir Cert. Aport.", letravalor));
            celd011.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd011.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celd11 = new PdfPCell(new Phrase("Total a Recibir Aho.", letravalor));
            celd11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd11.HorizontalAlignment = Element.ALIGN_CENTER;


            tCabCal.AddCell(celd6);
            tCabCal.AddCell(celd7);
            tCabCal.AddCell(celd8);
            tCabCal.AddCell(celd9);
            tCabCal.AddCell(celd011);
            tCabCal.AddCell(celd11);
            Doc.Add(tCabCal);


            //********************INICIO DETALLE*****************************
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = ((new clsInformacion(objGen)).CargarDatosSql("SELECT orden_cuota orden, fecha_vence, valor_interes interes, valor_retimpret retencion, total "
                                                                    + "FROM CAPTA_TABLA_PLAZOFIJO "
                                                                    + "WHERE codigo_plazo=" + txtSecuencial.Text
                                                                    + "AND codigo_empresa=1 ORDER BY orden_cuota ", out sError));

            decimal v1 = 0, v2 = 0, v3 = 0, v4 = 0, dValCertAport = 0, dValTotRecibAho = 0;


            for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
            {
                dValCertAport = Convert.ToDecimal(txtCertAportacion.Text) / Convert.ToDecimal(dt.Tables[0].Rows.Count);
                dValTotRecibAho = Convert.ToDecimal(dt.Tables[0].Rows[i]["total"].ToString()) - dValCertAport;
                PdfPCell celd16 = new PdfPCell(new Phrase(dt.Tables[0].Rows[i]["orden"].ToString().Trim(), letravalor));
                celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd16.HorizontalAlignment = Element.ALIGN_CENTER;
                PdfPCell celd17 = new PdfPCell(new Phrase(Convert.ToDateTime(dt.Tables[0].Rows[i]["fecha_vence"].ToString().Trim()).ToShortDateString(), letravalor));
                celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd17.HorizontalAlignment = Element.ALIGN_CENTER;
                PdfPCell celd18 = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["interes"].ToString().Trim()).ToString("###,##0.00").PadLeft(5, ' '), letravalor));
                celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd18.HorizontalAlignment = Element.ALIGN_RIGHT;
                PdfPCell celd19 = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Tables[0].Rows[i]["retencion"].ToString().Trim()).ToString("###,##0.00").PadLeft(6, ' '), letravalor));
                celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd19.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd021 = new PdfPCell(new Phrase(Convert.ToDecimal(Math.Round(dValCertAport, 2)).ToString("###,##0.00"), letravalor));
                celd021.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd021.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd21 = new PdfPCell(new Phrase(Convert.ToDecimal(dValTotRecibAho).ToString("###,##0.00"), letravalor));
                celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd21.HorizontalAlignment = Element.ALIGN_RIGHT;

                tDetCal.AddCell(celd16);
                tDetCal.AddCell(celd17);
                tDetCal.AddCell(celd18);
                tDetCal.AddCell(celd19);

                tDetCal.AddCell(celd021);
                tDetCal.AddCell(celd21);
                try
                {
                    v1 = v1 + Convert.ToDecimal(dt.Tables[0].Rows[i]["interes"].ToString().Trim());//CAPITAL
                    v2 = v2 + Convert.ToDecimal(dt.Tables[0].Rows[i]["retencion"].ToString().Trim());//INTERES
                    v3 = v3 + Convert.ToDecimal(dValCertAport);//PAGO A RECIBIR CERTIFICADO APORTACION 
                    v4 = v4 + Convert.ToDecimal(dValTotRecibAho);//PAGO A RECIBIR AHORROS


                }
                catch { }

            }
            Doc.Add(tDetCal);
            //********************FIN DETALLE*****************************

            //**********************INICIO PIE DE PAGINA********************

            PdfPCell celd26 = new PdfPCell(new Phrase(" ", letravalorTot));
            celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd26.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd27 = new PdfPCell(new Phrase("TOTALES: ", letravalorTot));
            celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd27.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd28 = new PdfPCell(new Phrase(Convert.ToDecimal(v1).ToString("###,##0.00").PadLeft(10, ' '), letravalorTot));
            celd28.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd28.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd29 = new PdfPCell(new Phrase(Convert.ToDecimal(v2).ToString("###,##0.00").PadLeft(10, ' '), letravalorTot));
            celd29.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd29.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd030 = new PdfPCell(new Phrase(Convert.ToDecimal(v3).ToString("###,##0.00"), letravalorTot));
            celd030.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd030.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd30 = new PdfPCell(new Phrase(Convert.ToDecimal(v4).ToString("###,##0.00"), letravalorTot));
            celd30.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd30.HorizontalAlignment = Element.ALIGN_RIGHT;

            ttotales.AddCell(celd26);
            ttotales.AddCell(celd27);
            ttotales.AddCell(celd28);
            ttotales.AddCell(celd29);
            ttotales.AddCell(celd030);
            ttotales.AddCell(celd30);
            Doc.Add(ttotales);


            PdfPCell celd36 = new PdfPCell(new Phrase("\n\n\n\n" + "______________________________\n\n"
                + "Por la Cooperativa\n"
                + ((objUsario)Session["usuarios"]).SNomApe, letraTabla));
            celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd36.HorizontalAlignment = Element.ALIGN_LEFT;
            celd36.Colspan = 3;

            PdfPCell celd37 = new PdfPCell(new Phrase("\n\n\n\n"
                + "\n  ", letraTabla));
            celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd37.HorizontalAlignment = Element.ALIGN_LEFT;
            celd37.Colspan = 3;

            PdfPCell celd38 = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomApe, letraTabla));
            celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd38.HorizontalAlignment = Element.ALIGN_LEFT;
            celd38.Colspan = 3;

            tpie.AddCell(celd36);
            tpie.AddCell(celd37);
            // tpie.AddCell(celd38);
            Doc.Add(tpie);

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

    protected void cmdTablaAmort_Click(object sender, EventArgs e)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        string sRet = "";


        if (chkRetencion.Checked)
            sRet = "S";
        else
            sRet = "N";

        DataSet ds = (new clsInformacion((objGeneral)Session["servidor"])).p_TablaAmortiza(objUse.SCodigoEmp, txtCodRef.Text, cmbTipo.SelectedValue.ToString(), txtDiasPlazo.Text,
                                                                                            txtTotalInteres.Text, "0", txtTazaInteres.Text, txtFechaCaptacion.Text, txtFechaVencimiento.Text,
                                                                                            txtCapital.Text, sRet, txtCodPorcentaje.Text, CLASE_POLIZA, out sPvError, out sError);
        decimal v1 = 0, v2 = 0, v3 = 0;

        GridView1.DataSource = ds.Tables[0];
        GridView1.DataBind();
        ModalPopupExtender5.Show();

    }
    protected void btnImpPDFTabla_Click(object sender, EventArgs e)
    {
        try
        {
            clsTexto t = new clsTexto();
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\TabDPF_" + sIP + ".pdf";

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            //Doc.SetMargins(10.0f, 10.0f, 10.0f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();

            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 8, Font.BOLDITALIC);
            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraestado = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);

            PdfPTable tcab = new PdfPTable(3);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tcab.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tcab.TotalWidth = page.Width - 120;                 //Le damos el tamaño de la tabla
            tcab.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tcab.HorizontalAlignment = 0;
            float[] widthstcab = new float[] { .2f, .3f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tcab.SetWidths(widthstcab);                            //Agregamos los anchos a nuestra tabla
            tcab.SpacingBefore = 10f;
            //tfinf.SpacingAfter = 30f;

            PdfPTable tCabCal = new PdfPTable(5);
            tCabCal.WidthPercentage = 80;
            tCabCal.TotalWidth = page.Width - 90;
            tCabCal.LockedWidth = true;
            tCabCal.HorizontalAlignment = 0;
            float[] widths = new float[] { .1f, .1f, .1f, .1f, .1f };
            tCabCal.SetWidths(widths);

            PdfPTable tDetCal = new PdfPTable(5);
            tDetCal.WidthPercentage = 80;
            tDetCal.TotalWidth = page.Width - 90;
            tDetCal.LockedWidth = true;
            tDetCal.HorizontalAlignment = 0;
            float[] widthstDetCal = new float[] { .1f, .1f, .1f, .1f, .1f };
            tDetCal.SetWidths(widthstDetCal);
            tDetCal.SpacingBefore = 1f;

            PdfPTable ttotales = new PdfPTable(5);
            ttotales.WidthPercentage = 80;
            ttotales.TotalWidth = page.Width - 90;
            ttotales.LockedWidth = true;
            ttotales.HorizontalAlignment = 0;
            float[] widthsttotales = new float[] { .1f, .1f, .1f, .1f, .1f };
            ttotales.SetWidths(widthsttotales);
            tDetCal.SpacingAfter = 3f;

            PdfPTable tpie = new PdfPTable(3);
            tpie.WidthPercentage = 100;
            tpie.TotalWidth = page.Width - 120;
            tpie.LockedWidth = true;
            tpie.HorizontalAlignment = 0;
            float[] widthstpie = new float[] { .2f, .3f, .1f };
            tpie.SetWidths(widthstpie);
            tpie.SpacingBefore = 10f;
            //tfinf.SpacingAfter = 30f;

            /////**************INICIO CABECERA******************************

            PdfPCell celd = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp, letravalorPat));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 3;

            PdfPCell celd1 = new PdfPCell(new Phrase("TABLA REFERENCIAL DE PAGOS DE INTERÉS\n", letravalorPat));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_CENTER;
            celd1.Colspan = 3;

            PdfPCell celd2 = new PdfPCell(new Phrase("Socio :                              "
            + txtNombreSocio.Text + "                   Codigo Socio: " + txtSocio.Text, letravalor));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
            celd2.Colspan = 3;

            PdfPCell celd3 = new PdfPCell(new Phrase("Número Certificado:          "
            + txtCodigoCertificado.Text
            + "                   Tasa de Interes: " + txtTazaInteres.Text + "  %", letravalor));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_LEFT;
            celd3.Colspan = 3;

            PdfPCell celd4 = new PdfPCell(new Phrase("Fecha de Captación:          "
            + txtFechaCaptacion.Text + "                                            Capital: " + txtCapital.Text, letravalor));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_LEFT;
            celd4.Colspan = 3;

            PdfPCell celd5 = new PdfPCell(new Phrase("Fecha de Impresión:         "
            + System.DateTime.Now.ToShortDateString() + "\n\n", letravalor));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_LEFT;
            celd5.Colspan = 3;

            tcab.AddCell(celd);
            tcab.AddCell(celd1);
            tcab.AddCell(celd2);
            tcab.AddCell(celd3);
            tcab.AddCell(celd4);
            tcab.AddCell(celd5);
            Doc.Add(tcab);


            PdfPCell celd6 = new PdfPCell(new Phrase("Orden", letravalor));
            celd6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd6.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd7 = new PdfPCell(new Phrase("Fecha Vence", letravalor));
            celd7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd7.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd8 = new PdfPCell(new Phrase("Valor Interés", letravalor));
            celd8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd8.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd9 = new PdfPCell(new Phrase("Valor Reten", letravalor));
            celd9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd9.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd11 = new PdfPCell(new Phrase("Total a Recibir", letravalor));
            celd11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd11.HorizontalAlignment = Element.ALIGN_CENTER;

            tCabCal.AddCell(celd6);
            tCabCal.AddCell(celd7);
            tCabCal.AddCell(celd8);
            tCabCal.AddCell(celd9);
            tCabCal.AddCell(celd11);
            Doc.Add(tCabCal);

            decimal v1 = 0, v2 = 0, v3 = 0;

            for (int i = 0; i < GridView1.Rows.Count; i++)
            {
                PdfPCell celd16 = new PdfPCell(new Phrase(GridView1.Rows[i].Cells[0].Text, letravalor));
                celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd16.HorizontalAlignment = Element.ALIGN_CENTER;
                PdfPCell celd17 = new PdfPCell(new Phrase(Convert.ToDateTime(GridView1.Rows[i].Cells[1].Text).ToShortDateString(), letravalor));
                celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd17.HorizontalAlignment = Element.ALIGN_CENTER;
                PdfPCell celd18 = new PdfPCell(new Phrase(Convert.ToDecimal(GridView1.Rows[i].Cells[2].Text).ToString("###,##0.00").PadLeft(5, ' '), letravalor));
                celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd18.HorizontalAlignment = Element.ALIGN_RIGHT;
                PdfPCell celd19 = new PdfPCell(new Phrase(Convert.ToDecimal(GridView1.Rows[i].Cells[3].Text).ToString("###,##0.00").PadLeft(6, ' '), letravalor));
                celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd19.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd21 = new PdfPCell(new Phrase(Convert.ToDecimal(GridView1.Rows[i].Cells[4].Text).ToString("###,##0.00"), letravalor));
                celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd21.HorizontalAlignment = Element.ALIGN_RIGHT;


                tDetCal.AddCell(celd16);
                tDetCal.AddCell(celd17);
                tDetCal.AddCell(celd18);
                tDetCal.AddCell(celd19);

                tDetCal.AddCell(celd21);

                try
                {
                    v1 = v1 + Convert.ToDecimal(GridView1.Rows[i].Cells[2].Text);
                    v2 = v2 + Convert.ToDecimal(GridView1.Rows[i].Cells[3].Text);
                    v3 = v3 + Convert.ToDecimal(GridView1.Rows[i].Cells[4].Text);


                }
                catch { }

            }
            Doc.Add(tDetCal);
            //********************FIN DETALLE*****************************

            //**********************INICIO PIE DE PAGINA********************

            PdfPCell celd26 = new PdfPCell(new Phrase(" ", letravalorTot));
            celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd26.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd27 = new PdfPCell(new Phrase("TOTALES: ", letravalorTot));
            celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd27.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd28 = new PdfPCell(new Phrase(Convert.ToDecimal(v1).ToString("###,##0.00").PadLeft(10, ' '), letravalorTot));
            celd28.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd28.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd29 = new PdfPCell(new Phrase(Convert.ToDecimal(v2).ToString("###,##0.00").PadLeft(10, ' '), letravalorTot));
            celd29.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd29.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd30 = new PdfPCell(new Phrase(Convert.ToDecimal(v3).ToString("###,##0.00"), letravalorTot));
            celd30.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd30.HorizontalAlignment = Element.ALIGN_RIGHT;

            ttotales.AddCell(celd26);
            ttotales.AddCell(celd27);
            ttotales.AddCell(celd28);
            ttotales.AddCell(celd29);
            ttotales.AddCell(celd30);
            Doc.Add(ttotales);


            PdfPCell celd36 = new PdfPCell(new Phrase("\n\n\n\n" + "______________________________\n\n"
                + "Por la Cooperativa\n"
                + ((objUsario)Session["usuarios"]).SNomApe, letraTabla));
            celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd36.HorizontalAlignment = Element.ALIGN_LEFT;
            celd36.Colspan = 3;

            PdfPCell celd37 = new PdfPCell(new Phrase("\n\n\n\n"
                + "\n  ", letraTabla));
            celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd37.HorizontalAlignment = Element.ALIGN_LEFT;
            celd37.Colspan = 3;

            PdfPCell celd38 = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomApe, letraTabla));
            celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd38.HorizontalAlignment = Element.ALIGN_LEFT;
            celd38.Colspan = 3;

            tpie.AddCell(celd36);
            tpie.AddCell(celd37);
            Doc.Add(tpie);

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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TABLA PDF", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TABLA PDF");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void chkModificarTasa_CheckedChanged(object sender, EventArgs e)
    {
        txtObservacionesCambioTasa.Text = null;
        #region REQ 2185
        //btnDocumentos.Enabled = false;
        #endregion
        string sTasaInteresParametro = "";

        if (chkModificarTasa.Checked == true)
        {
            if (lblCambiaTasa.Text.Equals("0"))
            {
                for (int i = 0; i < grdParametros.Rows.Count; i++)
                {
                    if (grdParametros.Rows[i].Cells[0].Text == "1")
                    {
                        sTasaInteresParametro = grdParametros.Rows[i].Cells[2].Text;
                    }
                }

                if (txtTazaInteres.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar la tase de interes.");
                    return;
                }

                if (Convert.ToDecimal(txtTazaInteres.Text) > Convert.ToDecimal(sTasaInteresParametro))
                {
                    OKMessageBox1.ShowMessage("Usuario no tiene permisos para subir o bajar Tasa de Interes.");
                    chkModificarTasa.Checked = false;
                    return;
                }

                txtTazaInteres.Attributes.Remove("readonly");
                divObsTasa.Visible = true;
            }
            else
            {
                #region REQ 2185
                //btnDocumentos.Enabled = true;
                #endregion
                txtTazaInteres.Attributes.Remove("readonly");
                divObsTasa.Visible = true;
            }
        }
        else
        {
            ddlExcepciones.DataSource = null;
            ddlExcepciones.DataBind();

            Button3_Click(null, null);
            txtTazaInteres.Attributes.Add("readonly", "readonly");
            divObsTasa.Visible = false;
        }
    }

    protected void lnkEstado_Click(object sender, EventArgs e)
    {
        ModalPopupExtender7.Show();
    }

    protected void lnkEstadoAtoriza_Click(object sender, EventArgs e)
    {
        ModalPopupExtender7.Show();
    }

    protected void btnDocumentos_Click(object sender, EventArgs e)
    {
        if (txtSocio.Text.Length != 0)
        {
            if (txtSecuencial.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la secuencia del Plazo Fijo.");
                return;
            }

            string sActiva = "A";
            IframeDOCUFIN.Attributes["src"] = "Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + txtSocio.Text + "&NUMERO_OPERACION=" + txtSecuencial.Text + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + "0";
            ModalPopupExtender_DOCUFIN.Show();
        }
        else
        {
            OKMessageBox1.ShowMessage("No se puede cargar la documentación porque no existe el código del socio.");
        }
    }

    protected void ddlTpoPoliza_SelectedIndexChanged(object sender, EventArgs e)
    {
        divDatosPolizaCancelada.Visible = false;
        divCapitalPoliza.Visible = false;

        txtCodigoPolizaCancelada.Text = null;

        txtCoditoTipoPoliza.Text = ddlTpoPoliza.SelectedValue;


        if (txtCoditoTipoPoliza.Text != "1")
        {
            divDatosPolizaCancelada.Visible = true;
            divCapitalPoliza.Visible = true;
            ddlTpoPoliza.Enabled = true;
        }
    }

    protected void btnBuscaPolizaCancelada_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        ListaPolizaCanceladas(out sMensajeError, out sEtiqueta);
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
        lblTotalCapital.Text = "0";
        ModalPopupExtender8.Show();
    }

    protected void btnCapiltal_Click(object sender, EventArgs e)
    {
        cmdGrabarCertificado.Enabled = true;
        txtDiasPlazo.Enabled = true;

        try
        {
            //---Se valida que el valor minimo es $300
            if (ddlTpoPoliza.SelectedValue == "1")
            {
                if (txtCapital.Text.Length != 0)
                {
                    if (Convert.ToDecimal(txtCapital.Text) < 300)
                    {
                        OKMessageBox1.ShowMessage("El valor minimo para la poliza es de $300.00", "Información");
                        txtDiasPlazo.Enabled = false;
                        return;
                    }
                }
            }

            if (ddlTpoPoliza.SelectedValue != "1")
            {
                if (lblCapitalPolizaANT.Text.Length != 0)
                {
                    if (txtCapital.Text.Length != 0)
                    {
                        if (Convert.ToDecimal(txtCapital.Text) < Convert.ToDecimal(lblCapitalPolizaANT.Text))
                        {
                            ddlTpoPoliza.SelectedValue = "4";
                            txtCoditoTipoPoliza.Text = ddlTpoPoliza.SelectedValue;
                        }

                        if (Convert.ToDecimal(txtCapital.Text) > Convert.ToDecimal(lblCapitalPolizaANT.Text))
                        {
                            ddlTpoPoliza.SelectedValue = "3";
                            txtCoditoTipoPoliza.Text = ddlTpoPoliza.SelectedValue;
                        }

                        if (Convert.ToDecimal(txtCapital.Text) == Convert.ToDecimal(lblCapitalPolizaANT.Text))
                        {
                            ddlTpoPoliza.SelectedValue = "2";
                            txtCoditoTipoPoliza.Text = ddlTpoPoliza.SelectedValue;
                        }
                    }
                }
                else
                {
                    txtCapital.Text = null;
                    cmdGrabarCertificado.Enabled = false;
                    OKMessageBox1.ShowMessage("Tiene que seleccionar un Poliza cancelada....");
                }
            }
        }
        catch (Exception ex)
        {
            cmdGrabarCertificado.Enabled = false;
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VALIDA TIPO POLIZA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VALIDA TIPO POLIZA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void chkSelec_CheckedChanged(object sender, EventArgs e)
    {
        lblTotalCapital.Text = "0";
        decimal sSuma = 0;
        try
        {
            for (int i = 0; i < grdPolizasCanceladas.Rows.Count; i++)
            {
                if (((CheckBox)grdPolizasCanceladas.Rows[i].FindControl("chkSelec")).Checked == true)
                {
                    sSuma = sSuma + Convert.ToDecimal(((Label)grdPolizasCanceladas.Rows[i].FindControl("lblCapitalGRDPC")).Text);
                    grdPolizasCanceladas.Rows[i].BackColor = System.Drawing.Color.Yellow;

                    txtCodigoPolizaCancelada.Text = ((Label)grdPolizasCanceladas.Rows[i].FindControl("lblCodigoPlazoGRDPC")).Text;
                    lblCodigoUsuarioAsesor.Text = ((Label)grdPolizasCanceladas.Rows[i].FindControl("lblUsuarioAsesor")).Text;

                }
                else
                {
                    grdPolizasCanceladas.Rows[i].BackColor = System.Drawing.Color.White;
                }
            }

            lblTotalCapital.Text = sSuma.ToString();
            lblCapitalPolizaANT.Text = lblTotalCapital.Text;

            if (txtCapital.Text.Length != 0)
            {
                if (Convert.ToDecimal(txtCapital.Text) < Convert.ToDecimal(lblCapitalPolizaANT.Text))
                {
                    ddlTpoPoliza.SelectedValue = "4";
                    txtCoditoTipoPoliza.Text = ddlTpoPoliza.SelectedValue;
                }

                if (Convert.ToDecimal(txtCapital.Text) > Convert.ToDecimal(lblCapitalPolizaANT.Text))
                {
                    ddlTpoPoliza.SelectedValue = "3";
                    txtCoditoTipoPoliza.Text = ddlTpoPoliza.SelectedValue;
                }

                if (Convert.ToDecimal(txtCapital.Text) == Convert.ToDecimal(lblCapitalPolizaANT.Text))
                {
                    ddlTpoPoliza.SelectedValue = "2";
                    txtCoditoTipoPoliza.Text = ddlTpoPoliza.SelectedValue;
                }
            }

            ModalPopupExtender8.Show();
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


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR POLIZA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR POLIZA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void chkForzarNuevo_CheckedChanged(object sender, EventArgs e)
    {
        if (chkForzarNuevo.Checked == true)
            ddlTpoPoliza.Enabled = true;
        else
            ddlTpoPoliza.Enabled = false;
    }

    protected void grdbeneficiarios_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdbeneficiarios.Rows.Count; i++)
                    grdbeneficiarios.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdbeneficiarios.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                txtCedulaRucRC.Text = ((Label)grdbeneficiarios.Rows[rowNum].FindControl("lblCedula")).Text;
                lblNombresBeneficiario.Text = ((Label)grdbeneficiarios.Rows[rowNum].FindControl("lblNombres")).Text;
                ddlParentesco.SelectedValue = ((Label)grdbeneficiarios.Rows[rowNum].FindControl("lblCodigoParentesco")).Text;
                lblModificaBeneficiario.Text = "m";
                lblNumRegEdicion.Text = rowNum.ToString();
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR USUARIOS PERMISOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR USUARIOS PERMISOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "eliminar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                DataTable dtDetalle = (DataTable)ViewState["detalle"];
                dtDetalle.Rows.RemoveAt(rowNum);
                ViewState["detalle"] = dtDetalle;
                grdbeneficiarios.DataSource = dtDetalle;
                grdbeneficiarios.DataBind();
                //SINOMessageBox1.ShowMessage("¿Esta seguro de ***ELIMINAR*** el perimiso del usuario?");
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR USUARIOS PERMISOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR USUARIOS PERMISOS");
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

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        try
        {
            if (ddlTipoBeneficiario.SelectedItem.Text == "SELECCIONE")
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar el Tipo de Beneficiario..");
                return;
            }

            if (grdbeneficiarios.Rows.Count.Equals(4))
            {
                OKMessageBox1.ShowMessage("Solo puede ingresar hasta 4 Beneficiarios a la lista..");
                return;
            }
            else
            {
                if (lblModificaBeneficiario.Text.Equals("m"))
                {
                    DataTable dtDetalle = (DataTable)ViewState["detalle"];
                    int rowNum = Convert.ToInt32(lblNumRegEdicion.Text);

                    dtDetalle.Rows[rowNum]["cedula"] = txtCedulaRucRC.Text;
                    dtDetalle.Rows[rowNum]["nombres"] = lblNombresBeneficiario.Text;
                    dtDetalle.Rows[rowNum]["parentesco"] = ddlParentesco.SelectedItem.ToString();
                    dtDetalle.Rows[rowNum]["cod_parentesco"] = ddlParentesco.SelectedValue;
                    ViewState["detalle"] = dtDetalle;
                    grdbeneficiarios.DataSource = dtDetalle;
                    grdbeneficiarios.DataBind();

                    lblModificaBeneficiario.Text = "n";
                    txtCedulaRucRC.Text = "";
                    lblNombresBeneficiario.Text = "";
                    ddlParentesco.SelectedIndex = 0;
                    txtCedulaRucRC.Focus();

                }
                else
                {
                    lblModificaBeneficiario.Text = "n";

                    if (lblModificaBeneficiario.Text == "n")
                    {
                        for (int i = 0; i < grdbeneficiarios.Rows.Count; i++)
                        {
                            if (((Label)grdbeneficiarios.Rows[i].FindControl("lblCedula")).Text == txtCedulaRucRC.Text)
                            {
                                OKMessageBox1.ShowMessage("El Beneficiario que desea ingresar ya se encuentra en el listado de Beneficiarios...");
                                return;
                            }
                        }

                        if (txtCedulaRucRC.Text.Trim().Length > 0 && lblBeneficiario.Text.Trim().Length > 0)
                        {

                            DataTable dtDetalle = (DataTable)ViewState["detalle"];
                            int iContador = dtDetalle.Rows.Count + 1;
                            dtDetalle.Rows.Add(txtCedulaRucRC.Text,
                                               lblNombresBeneficiario.Text,
                                               ddlParentesco.SelectedItem.ToString(),
                                               ddlParentesco.SelectedValue);
                            ViewState["detalle"] = dtDetalle;
                            grdbeneficiarios.DataSource = dtDetalle;
                            grdbeneficiarios.DataBind();
                            txtCedulaRucRC.Text = "";
                            lblNombresBeneficiario.Text = "";
                            ddlParentesco.SelectedIndex = 0;
                            txtCedulaRucRC.Focus();
                        }
                        else
                            lblMensajeRC.Text = "Verificar, Datos Mal Ingresados";
                    }
                }
            }


        }
        catch (Exception ex)
        {


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VERIFICA DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VERIFICA DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void txtCedualRucRC_TextChanged(object sender, EventArgs e)
    {
        return;
        string sPV_Error, sExiste, sMensajeConsulta, sMensajeError;

        Regex rex = new Regex(@"^\d$");

        if (txtCedulaRucRC.Text.Length == 10)
        {
            string sValidaCedula = (new clsValidacion()).ValidaCedulaRUC(txtCedulaRucRC.Text, ((objGeneral)Session["servidor"]), out sMensajeError);
            if (sMensajeError.Length != 0)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA CÉDULA", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA CÉDULA");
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
                lblMensajeRC.Text = "";

                DataSet dsConsulta = (new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).ConsultaDatos(txtCedulaRucRC.Text, out sExiste, out sMensajeConsulta, out sPV_Error, out sError);
                {
                    if (sExiste == "S")
                    {
                        SINOMessageBox3.ShowMessage(sMensajeConsulta + "<br>" + "¿Desea realizar la consulta nuevamente?");
                    }
                    else
                    {
                        string sErrorCapa;
                        ConsultaRegistroCivil(out sErrorCapa);

                        if (sErrorCapa.Length != 0)
                        {
                            OKMessageBox1.ShowMessage("Exception : CAPA clsRegistroCivil<br> " + sErrorCapa + "<br> "
                            + "Se tiene que realizar un ingreso manual ... ");
                        }

                        if (sErrorCapa.Trim() == "No es posible conectar con el servidor remoto")
                        {
                            lblNombresBeneficiario.Enabled = true;
                            lblNombresBeneficiario.Visible = true;
                            lblNombresBeneficiario.Focus();
                            ddlParentesco.Enabled = true;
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


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VERIFICA DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VERIFICA DATOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

        }


        if (txtCedulaRucRC.Text.Length == 13)
        {
            string sValidaCedula = (new clsValidacion()).ValidaCedulaRUC(txtCedulaRucRC.Text, ((objGeneral)Session["servidor"]), out sMensajeError);
            if (sMensajeError.Length != 0)
            {
                txtCedulaRucRC.Text = null;
                // OKMessageBox1.ShowMessage(sMensajeError, "VALIDA RUC");
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA RUC", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  VALIDA RUC");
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

    private void ConsultaRegistroCivil(out string sErrorCapa)
    {
        sErrorCapa = "";

        try
        {
            string sPV_Error, sMensajeError, sEtiqueta;

            string sCalle, sCodigoError, sCondicionCedulado, sConyuge, sDomicilio, sError, sEstadoCivil, sFechaCedulacion, sFechaFallecimiento,
                   sFechaMatrimonio, sFechaNacimiento, sInstruccion, sLugarNacimiento, sNUI_Out, sNacionalidad, sNombre, sNombreMadre,
                   sNombrePadre, sNumeroCasa, sProfesion, sSexo;

            byte[] sFirma, sFotografia;

            DataSet ds = (new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).DatosAccesoWebservices(out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (txtCedulaRucRC.Text.Length == 0)
                    {
                        //lblMensajeRC.Text = "Tiene que ingresar el Número de Cédula o RUC.";
                        OKMessageBox1.ShowMessage("Tiene que ingresar el Número de Cédula o RUC.");
                    }


                    if (ds.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString().Length == 0 || ds.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString().Length == 0 ||
                       ds.Tables[0].Rows[0]["USUARIO"].ToString().Length == 0 || ds.Tables[0].Rows[0]["CONTRASENA"].ToString().Length == 0)
                    {
                        //lblMensajeRC.Text = "Tiene que configurar los parámetros en la tabla --SIFV_PARAM_REGISTRO_CIVIL--";
                        OKMessageBox1.ShowMessage("Tiene que configurar los parámetros en la tabla --SIFV_PARAM_REGISTRO_CIVIL--");
                        return;
                    }

                    if (txtCedulaRucRC.Text.Length > 0)
                    {
                        ClaseRegistroCIVIL.BusquedaPorCedula(ds.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString(),
                                                                    ds.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString(),
                                                                    ds.Tables[0].Rows[0]["USUARIO"].ToString(),
                                                                    ds.Tables[0].Rows[0]["CONTRASENA"].ToString(), txtCedulaRucRC.Text,

                                                                    out sCalle, out sCodigoError, out sCondicionCedulado, out sConyuge,
                                                                    out sDomicilio, out sError, out sEstadoCivil, out sFechaCedulacion,
                                                                    out sFechaFallecimiento, out sFechaMatrimonio, out sFechaNacimiento,
                                                                    out sFirma, out sFotografia, out sInstruccion, out sLugarNacimiento,
                                                                    out sNUI_Out, out sNacionalidad, out sNombre, out sNombreMadre,
                                                                    out sNombrePadre, out sNumeroCasa, out sProfesion, out sSexo, out sErrorCapa);
                        if (sErrorCapa.Length == 0)
                        {
                            if (sCodigoError == "000")
                            {
                                if ((new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).GuardarDatosRegistroCivil(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                                          txtCedulaRucRC.Text, "", sNombre, sLugarNacimiento, sFechaNacimiento, sFechaCedulacion,
                                                                                                          sFechaFallecimiento, sFechaMatrimonio, sInstruccion, sProfesion, sSexo, sEstadoCivil, sNacionalidad, sDomicilio,
                                                                                                          sCalle, sNumeroCasa, sCondicionCedulado, sConyuge, sNombreMadre, sNombrePadre, sFirma, sFotografia,
                                                                                                          out sPV_Error, out sError))
                                {
                                    if (sPV_Error.Length == 0)
                                    {
                                        //*****CARGA LOS DATOS DEL REGISTRO CIVIL
                                        DatosRegistroCivil(txtCedulaRucRC.Text, out sMensajeError, out sEtiqueta);
                                        if (sMensajeError.Length != 0)
                                        {
                                            // lblMensajeRC.Text = sEtiqueta + "<br>" + sMensajeError;
                                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                            if (sMensajeErrorAUDI.Length == 0)
                                            {
                                                lblMensajeRC.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + sEtiqueta + "<br>" + sMensajeError;
                                                return;
                                            }
                                            else
                                            {

                                                lblMensajeRC.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                                                return;
                                            }
                                        }

                                        //lblMensajeRC.Text = "Consulta realizada con Exito...";
                                        OKMessageBox1.ShowMessage("Consulta realizada con Exito...");
                                    }
                                    else
                                    {
                                        //lblMensajeRC.Text = "MENSAJE BD : GUARDAR DATOS REGISTRO CIVIL<br>" + sPV_Error;

                                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DATOS REGISTRO CIVIL", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                        if (sMensajeErrorAUDI.Length == 0)
                                        {
                                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE BD : GUARDAR DATOS REGISTRO CIVIL");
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
                                    //lblMensajeRC.Text = "ERROR : GUARDAR DATOS REGISTRO CIVIL<br>" + sError;
                                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR DATOS REGISTRO CIVIL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                    if (sMensajeErrorAUDI.Length == 0)
                                    {
                                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR DATOS REGISTRO CIVIL ");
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
                                //lblMensajeRC.Text = "MENSAJE ERROR: REGISTRO CIVIL<br>" + sError;

                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : REGISTRO CIVIL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: REGISTRO CIVIL");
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
                            //lblMensajeRC.Text = "Exception : CAPA clsRegistroCivil<br>" + sErrorCapa;
                            //OKMessageBox1.ShowMessage("Exception : CAPA clsRegistroCivil<br>" + sErrorCapa);
                            return;
                        }
                    }
                }
                else
                {
                    //lblMensajeRC.Text = "MENSAJE BD : OBTENER DATOS ACCESO<br>" + sPV_Error;

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : OBTENER DATOS ACCESO", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : OBTENER DATOS ACCESO");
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
                //lblMensajeRC.Text = "ERROR : OBTENER DATOS ACCESO<br>" + sError;

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : OBTENER DATOS ACCESO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : OBTENER DATOS ACCESO");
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

            //lblMensajeRC.Text = "Exception : CONSULTA REGISTRO CIVIL<br>" + "Ha ocurrido un error al momento de Verificar la Información" + "<br>" +
            //                          "Mensaje de Error: " + ex.Message + "<br>" +
            //                          "Número Línea: " + linea + "<br>" +
            //                          "Nombre del Archivo: " + fileName;


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA REGISTRO CIVIL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeRC.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + "Exception : CONSULTA REGISTRO CIVIL " + "Mensaje de Error: " + ex.Message;

                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb_SI3ButtonPressed(object sender, EventArgs args)
    {
        string ErrorCapa;
        ConsultaRegistroCivil(out ErrorCapa);
    }

    void omb_NO3ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;

        //*****CARGA LOS DATOS DEL REGISTRO CIVIL
        DatosRegistroCivil(txtCedulaRucRC.Text, out sMensajeError, out sEtiqueta);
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

    private void DatosRegistroCivil(string sNumeroCedula, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sPV_Error;

        try
        {
            DataSet ds = (new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).CargarDatosRegistroCivil(sNumeroCedula, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    lblNombresBeneficiario.Text = ds.Tables[0].Rows[0]["NOMBRE1"].ToString() + " " + ds.Tables[0].Rows[0]["NOMBRE2"].ToString() + " " + ds.Tables[0].Rows[0]["APELLIDO_PAT"].ToString() + " " + ds.Tables[0].Rows[0]["APELLIDO_MAT"].ToString();
                    //ImgFotoFirma.ImageUrl = "";
                    //ImgFotoSocio.ImageUrl = "";
                    //if (chkCodigoDactilar.Checked == true)
                    //{
                    //    Byte[] bytes = ((byte[])(ds.Tables[0].Rows[0]["FIRMA"]));
                    //    string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                    //    ImgFotoFirma.ImageUrl = "data:image/png;base64," + base64String;

                    //Byte[] bytes1 = ((byte[])(ds.Tables[0].Rows[0]["FOTOGRAFIA"]));
                    //    string base64String1 = Convert.ToBase64String(bytes1, 0, bytes1.Length);
                    //    ImgFotoSocio.ImageUrl = "data:image/png;base64," + base64String1;
                    //}
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : CARGAR DATOS REGISTRO CIVIL";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : CARGAR DATOS REGISTRO CIVIL";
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

            sEtiqueta = "Exception :CARGAR DATOS REGISTRO CIVIL";
            sMensajeError = "Ha ocurrido un error al momento de cargar los datos del Registro Civil..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void Parentesco(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_PARENTESCO(out sError);
            if (sError.Length == 0)
            {
                ddlParentesco.DataValueField = "codigo_parentesco";
                ddlParentesco.DataTextField = "descripcion";
                ddlParentesco.DataSource = ds.Tables[0];
                ddlParentesco.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : DATOS PARENTESCO";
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

            sEtiqueta = "Exception :  DATOS PARENTESCO";
            sMensajeError = "Ha ocurrido un error al momento de recupera los datos de parentesco..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName;
        }
    }

    protected void ddlTipoBeneficiario_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlTipoBeneficiario.SelectedValue.Equals("99"))
        {
            lblCedula.Visible = false;
            lblBeneficiario.Visible = false;
            lblParentesco.Visible = false;
            txtCedulaRucRC.Visible = false;
            ddlParentesco.Visible = false;
            btnAgregar.Visible = false;
            grdbeneficiarios.DataSource = null;
        }
        else
        {
            if (ddlTipoBeneficiario.SelectedValue.Equals("1"))
            {
                lblCedula.Visible = true;
                lblBeneficiario.Visible = true;
                lblNombresBeneficiario.Visible = true;
                lblParentesco.Visible = true;

                txtCedulaRucRC.Visible = true;
                ddlParentesco.Visible = true;
                btnAgregar.Visible = true;

                txtCedulaRucRC.Enabled = true;
                ddlParentesco.Enabled = true;
                btnAgregar.Enabled = true;

                txtCedulaRucRC.Focus();
            }
            else
            {
                txtCedulaRucRC.Visible = true;
                ddlParentesco.Visible = true;
                btnAgregar.Visible = true;

                txtCedulaRucRC.Enabled = false;
                ddlParentesco.Enabled = false;
                btnAgregar.Enabled = false;
                grdbeneficiarios.DataSource = null;
            }
        }
    }

    protected void ImpPapeletaDebitoPdf_Click(object sender, EventArgs e)
    {
        imprimirDebito();

        Session["Habilita"] = null;
        Session["Habilita"] = "1";
    }

    private void imprimirDebito()
    {

        try
        {
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\ImpDebitoDPF_" + sIP + ".pdf";

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            string sCantletr = "";
            decimal vCertAport = 0;

            DataSet ds = (new clsInformacion((objGeneral)Session["servidor"])).p_plazo_fijo(objUse.SCodigoEmp, txtSocio.Text, txtSecuencial.Text, out sCantletr, out sError);

            vCertAport = Convert.ToDecimal(ds.Tables[0].Rows[0]["total"].ToString()) - Convert.ToDecimal(ds.Tables[0].Rows[0]["valor_capitaliza"].ToString());

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(30, 30, 30, 30);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();
            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 8, Font.BOLDITALIC);
            Font letravalor = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 10, Font.BOLD);
            Font letraAFavor = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 9, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 9, Font.BOLD);
            Font letraTitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);


            DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad from sifv_sucursales WHERE codigo_sucursal =" + objUse.SCodSuc, out sError));
            string sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString();


            PdfPTable tCara1 = new PdfPTable(3);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tCara1.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tCara1.TotalWidth = page.Width - 160;                 //Le damos el tamaño de la tabla
                                                                  //tCara1.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tCara1.HorizontalAlignment = 0;
            float[] widthstCara1 = new float[] { .1f, .2f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tCara1.SetWidths(widthstCara1);                            //Agregamos los anchos a nuestra tabla
            tCara1.SpacingBefore = 10f;
            //  tCara1.SpacingAfter = 130f;

            string sDia = Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_emision"].ToString()).ToString(", dddd dd MMMM") + " de ";
            string sMes = Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_emision"].ToString()).Month.ToString("MMMM");// .Month.ToString();
            string sAnio = Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_emision"].ToString()).Year.ToString();


            PdfPCell celd = new PdfPCell(new Phrase(objUse.SNomEmp.ToUpper() +
            "\nCOMPROBANTE DE AUTORIZACIÓN DE DÉBITO\n\n\n"
            //+ 
            //+ "            " + ds.Tables[0].Rows[0]["cedula_beneficiario"].ToString()
            , letravalor));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 3;
            tCara1.AddCell(celd);

            PdfPCell celd1 = new PdfPCell(new Phrase("Socio: ", letravalorTot));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_LEFT;
            tCara1.AddCell(celd1);

            PdfPCell celd2 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["nombres_beneficiario"].ToString(), letraAFavor));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
            celd2.Colspan = 2;
            tCara1.AddCell(celd2);

            PdfPCell celd3 = new PdfPCell(new Phrase("Agencia: ", letravalorTot));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_LEFT;
            tCara1.AddCell(celd3);

            PdfPCell celd4 = new PdfPCell(new Phrase(objUse.SNomSuc.ToUpper(), letraAFavor));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_LEFT;
            celd4.Colspan = 2;
            tCara1.AddCell(celd4);

            PdfPCell celd5 = new PdfPCell(new Phrase("Código Socio: ", letravalorTot));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_LEFT;
            tCara1.AddCell(celd5);

            PdfPCell celd6 = new PdfPCell(new Phrase(txtSocio.Text, letraAFavor));
            celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd6.HorizontalAlignment = Element.ALIGN_LEFT;
            celd6.Colspan = 2;
            tCara1.AddCell(celd6);

            PdfPCell celd7 = new PdfPCell(new Phrase("Valor: ", letravalorTot));
            celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd7.HorizontalAlignment = Element.ALIGN_LEFT;
            tCara1.AddCell(celd7);

            PdfPCell celd8 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[0].Rows[0]["capital"].ToString()).ToString("###,###.00"), letraAFavor));
            celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd8.HorizontalAlignment = Element.ALIGN_LEFT;
            celd8.Colspan = 2;
            tCara1.AddCell(celd8);

            PdfPCell celd9 = new PdfPCell(new Phrase("Número Certificado: ", letravalorTot));
            celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd9.HorizontalAlignment = Element.ALIGN_LEFT;
            tCara1.AddCell(celd9);

            PdfPCell celd10 = new PdfPCell(new Phrase(txtCodigoCertificado.Text, letraAFavor));
            celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd10.HorizontalAlignment = Element.ALIGN_LEFT;
            celd10.Colspan = 2;
            tCara1.AddCell(celd10);

            PdfPCell celd11 = new PdfPCell(new Phrase("Número de Secuencial: ", letravalorTot));
            celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd11.HorizontalAlignment = Element.ALIGN_LEFT;
            tCara1.AddCell(celd11);

            PdfPCell celd12 = new PdfPCell(new Phrase(txtSecuencial.Text + "\n\n", letraAFavor));
            celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd12.HorizontalAlignment = Element.ALIGN_LEFT;
            celd12.Colspan = 2;
            tCara1.AddCell(celd12);

            PdfPCell celd13 = new PdfPCell(new Phrase("Fecha:   " + sCiudad + sDia + " " + sAnio + ".\n\n\n\n", letraAFavor));
            celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd13.HorizontalAlignment = Element.ALIGN_LEFT;
            celd13.Colspan = 3;
            tCara1.AddCell(celd13);


            PdfPCell celd14 = new PdfPCell(new Phrase("AUTORIZO\n\n\n\n\n", letraTabla));
            celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd14.HorizontalAlignment = Element.ALIGN_LEFT;
            celd14.Colspan = 3;
            tCara1.AddCell(celd14);

            PdfPCell celd15 = new PdfPCell(new Phrase("__________________________________\n\n" +
            ds.Tables[0].Rows[0]["nombres_beneficiario"].ToString() + "\n" +
            "C.I. :  " + ds.Tables[0].Rows[0]["cedula_beneficiario"].ToString(), letravalorTot));
            celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd15.HorizontalAlignment = Element.ALIGN_LEFT;
            celd15.Colspan = 3;
            tCara1.AddCell(celd15);

            Doc.Add(tCara1);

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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR DEPOSITO FIJO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR DEPOSITO FIJO");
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