using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using System.Collections.Specialized;
using Neodynamic.SDK.Web;
using System.Text;
using System.Diagnostics;
using CapaDeDatosCaja;
using CapaWebServicesREGCIVIL;
using CapaDeDatosContabilidad;
using CapaDeDatosMantenimiento;
using CapaDeDatosSuministros;
using CapaDeDatosDocumentologia;
using iTextSharp.text;
using iTextSharp.text.pdf;
using CapaDeValidacion;
using System.Data.SqlClient;
using OracleInternal.SqlAndPlsqlParser;
using System.IO;
using System.Net;
using CapaDeDatosSeguridades;
using CapaDeDatosContadoras;
using CapaSPI;
using CapaDatosExtremeMediator.Modelos;

public partial class Default3 : System.Web.UI.Page
{

    #region cargas


    string sError, sPvError;

    string sCodigoOpcion = "C2_F_CAJ02_TN";
    string sSubCodigo = "DOCUMENTOS SOCIO";

    clsRegistroCivil ClaseRegistroCIVIL = new clsRegistroCivil();

    protected void Page_Load(object sender, EventArgs e)
    {


        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);

            ScriptManager scriptManager = ScriptManager.GetCurrent(this.Page);
            scriptManager.RegisterPostBackControl(this.btnImpDetalleBillCien);
            System.Web.UI.ScriptManager.GetCurrent(this).RegisterPostBackControl(btnImpDetalleBillCien);
        }

        preparaImpresionNeo();

        OKMessageBox1.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_OkButtonPressed);
        OKMessageBox3.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb3_OkButtonPressed);
        OKMessageBox4.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb4_OkButtonPressed);
        OKMessageBox5.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb5_OkButtonPressed);

        OKMessageBox6.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb6_OkButtonPressed);
        OKMessageBox7.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb7_OkButtonPressed);
        OKMessageBox8.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb8_OkButtonPressed);
        OKMessageBox9.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb9_OkButtonPressed);
        OKMessageBox10.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb10_OkButtonPressed);

        #region LICITUD DE FONDOS MODIFICADOS
        OKMessageBox11.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb11_OkButtonPressed);
        #endregion

        OKCartolaCabecera.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(ombCartolaCabecera_OkButtonPressed);
        OKCartolaCara1.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(ombCartolaCara1_OkButtonPressed);
        OKCartolaCara2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(ombCartolaCara2_OkButtonPressed);

        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);
        SINOMessageBox3.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI3ButtonPressed);
        SINOMessageBox3.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO3ButtonPressed);

        SINOMessageBox4.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI4ButtonPressed);
        SINOMessageBox4.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO4ButtonPressed);

        SINOMessageBox6.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI6ButtonPressed);
        SINOMessageBox6.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO6ButtonPressed);

        //SINOMessageBox5.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI5ButtonPressed);
        //SINOMessageBox5.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO5ButtonPressed);

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            try
            {
                txtFechaInicio.Attributes.Add("readonly", "readonly");
                txtFechaFinal.Attributes.Add("readonly", "readonly");

                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];

                DataSet dt1 = (new clsInformacion(objGen)).CargarMoneda(objUse.SCodigoEmp, out sError);

                cmbMoneda.DataTextField = "descripcion_moneda";
                cmbMoneda.DataValueField = "codigo_moneda";
                cmbMoneda.DataSource = dt1.Tables[0];
                cmbMoneda.DataBind();
                cmbMoneda_SelectedIndexChanged(null, null);

                txtMoneda.Text = "1";
                txtMoneda_TextChanged(null, null);

                CargarCheques();
                CargarBilletes();

                dt1 = (new clsInformacion(objGen)).CargarTipoPersona(objUse.SCodigoEmp, out sError);

                cmbTipoPersona.DataTextField = "descripcion";
                cmbTipoPersona.DataValueField = "codigo_tipo_cli";
                cmbTipoPersona.DataSource = dt1.Tables[0];
                cmbTipoPersona.DataBind();
                cmbTipoPersona.SelectedValue = "1";
                cmbTipoPersona_SelectedIndexChanged(null, null);
                //cmbProducto_SelectedIndexChanged(null, null);
                txtMoneda.Focus();
                validar();

                txtTotalEfectivoCheques.Enabled = false;//.Attributes.Add("readonly", "readonly");

                fcuenta.Visible = false;

                txtSaldoDisp.Attributes.Add("style", "TEXT-ALIGN: right");
                txtSaldoTot.Attributes.Add("style", "TEXT-ALIGN: right");
                txtEfectivo.Attributes.Add("style", "TEXT-ALIGN: right");
                txtCheques.Attributes.Add("style", "TEXT-ALIGN: right");
                txtTotalEfectivoCheques.Attributes.Add("style", "TEXT-ALIGN: right");
                TotalTotal.Attributes.Add("style", "TEXT-ALIGN: right");
                txtCodigo_Socio.Attributes.Add("style", "TEXT-ALIGN: right");
                txtNumLibreta.Attributes.Add("style", "TEXT-ALIGN: right");

                TotalTotal.Attributes.Add("readonly", "readonly");

                txtTotalCheques.Attributes.Add("readonly", "readonly");

                btnImprimir.Enabled = false;

                modo.Text = "n";

                TotalTotal.Text = "";
                txtTotalCheques.Text = "";

                dsTransacciones.dtSeriesBilletesDataTable dtSerie = new dsTransacciones.dtSeriesBilletesDataTable();
                ViewState.Add("serie", dtSerie);
                grdSeries.DataSource = dtSerie;
                grdSeries.DataBind();

                lblValorDesgloseSeries.Text = "NEW";


                dsTransacciones.dtSeriesBilletesDataTable dtSerie50 = new dsTransacciones.dtSeriesBilletesDataTable();
                ViewState.Add("serie50", dtSerie50);
                grdSeries50.DataSource = dtSerie50;
                grdSeries50.DataBind();

                lblValorDesgloseSeries50.Text = "NEW";

                btnImprimir.Enabled = false;

                divRepresentante.Visible = false;

                divCuentaContable.Visible = false;

                txtNumTransaccion.Enabled = false;
                txtFecha.Enabled = false;

                lblAUXBilletes.Text = "0";

                #region CONTROL BILLETES AD
                string mensajeError, etiqueta;
                tipoIdentificacion(out mensajeError, out etiqueta);
                if (mensajeError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox2.ShowMessage(sMensajeAUDI, etiqueta);
                        return;
                    }
                    else
                    {
                        OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                listaDesFondos(out mensajeError, out etiqueta);
                if (mensajeError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox2.ShowMessage(sMensajeAUDI, etiqueta);
                        return;
                    }
                    else
                    {
                        OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                #endregion
                //***CARGAR SPI1             
                CargarTiposInstituciones();

            }
            catch (Exception ex)
            {
                OKMessageBox2.ShowMessage("Exception: " + ex);
            }
        }
    }

    private void omb7_OkButtonPressed(object sender, EventArgs args)
    {
        string mensajeError, etiqueta, proceso;

        if (lblCodigoRegistroAD.Text.Length !=0)
            proceso = "R";
        else
            proceso = "N";

        recuperaInfoAD(proceso, out mensajeError, out etiqueta);
        if (mensajeError.Length != 0)
        {
            if (mensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox2.ShowMessage(sMensajeAUDI, etiqueta);
                    return;
                }
                else
                {
                    OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        ModalPopupExtender10.Show();

        SINOMessageBox2.ShowMessage("Desea Imprimir la Papeleta", "Transacciones");
    }

    private void omb8_OkButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta, sExistenBoletos;
        DataSet ds = null;

        if (lblCodigoCampania.Text != "0" && lblCodigoCampania.Text.Length != 0)
        {
            VerificarCampaniaCondiciones(lblCodigoCampania.Text, txtNumTransaccion.Text, "S", out sExistenBoletos, out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sExistenBoletos == "S")
                {
                    OKMessageBox6.ShowMessage("Atención!!! Prepare la impresora para imprimir los boletos.");
                }
                else
                {
                    if (lblBloqueoPagosCredito.Text == "BLOQUEO")
                    {
                        OKMessageBox9.ShowMessage("Impresión de Autorización de Bloqueo");
                    }
                    else
                    {
                        if (lblConcep.Text.Equals("S"))
                            OKMessageBox3.ShowMessage("Tiene que Llenar Licitud de Fondos", "Concep");
                        else
                            NuevaTransaccion();
                    }
                }
            }
            else
            {
                OKMessageBox2.ShowMessage(sMensajeError, sEtiqueta);
            }
        }
        else
        {
            if (lblBloqueoPagosCredito.Text == "BLOQUEO")
            {
                OKMessageBox9.ShowMessage("Impresión de Autorización de Bloqueo");
            }
            else
            {
                if (lblConcep.Text.Equals("S"))
                    OKMessageBox3.ShowMessage("Tiene que Llenar Licitud de Fondos", "Concep");
                else
                    NuevaTransaccion();
            }
        }
    }

    private void omb9_OkButtonPressed(object sender, EventArgs args)
    {
        try
        {
            objUsario obj = (objUsario)Session["usuarios"];
            string s;

            List<string> L = new List<string>();


            s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);//elije recibo en TMU
            L.Add(s);

            /*s = ("     " + obj.SNomEmp);
            L.Add(s);*/

            s = ("*** COOPERATIVA DE AHORRO Y CREDITO CREA LTDA. ***");
            L.Add(s);
            s = ("AUTORIZACION DE BLOQUEOS DE VALORES");
            L.Add(s);

            s = ("");
            L.Add(s);
            /*s = ("Mgtr.");
            L.Add(s);*/
            s = ("Eco. Patricia Pillacela");
            L.Add(s);
            s = ("GERENTE GENERAL CREA LTDA.           " + " Fecha:" + System.DateTime.Now.ToString("dd/MM/yyyy"));
            L.Add(s);


            s = ("");
            L.Add(s);
            /*s = ("Por medio de la presente, yo " + txtNombreSocio.Text + " socio de la cooperativa de ");
            L.Add(s);
            s = ("Ahorro y Credito CREA Ltd; ante usted, autorizo el bloqueo de los valores constantes en mi cuenta de ahorros ");
            L.Add(s);
            s = ("No. " + txtCuenta.Text + " depositados en la fecha." + System.DateTime.Now.ToString("dd/MM/yyyy") + " para que los mismos sean utilizados ");
            L.Add(s);
            s = ("en la cancelacion de mis Credito pendientes que mantengo a la fecha en la institucion.");
            L.Add(s);*/
            s = ("Por medio de la presente, yo " + txtNombreSocio.Text + " socio de la cooperativa de " +
                 "Ahorro y Credito CREA Ltd; ante usted, autorizo el bloqueo de los valores constantes en mi cuenta de ahorros " +
                 "No. " + txtCuenta.Text + " depositados en la fecha." + System.DateTime.Now.ToString("dd/MM/yyyy") + " para que los mismos sean utilizados " +
                 "en la cancelacion de mis Credito pendientes que mantengo a la fecha en la institucion.");
            L.Add(s);
            s = ("Atentamente:");
            L.Add(s);

            s = ("");
            L.Add(s);

            s = ("");
            L.Add(s);

            s = ("Firma:----------------------------        CI:" + txtNumID.Text);
            L.Add(s);

            s = (" ");
            L.Add(s);
            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = @"" + chr(27) + @"" + chr(105) + @"" + chr(27) + @"" + chr(64) + @"" + chr(27) + @"" + chr(33) + @"" + chr(0);//corta en TMU
            L.Add(s);


            agregarTexto(L);

            if (lblConcep.Text.Equals("S"))
                OKMessageBox3.ShowMessage("Tiene que Llenar Licitud de Fondos", "Concep");
            else
                NuevaTransaccion();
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

            OKMessageBox2.ShowMessage("Ha ocurrido un error al momento de Imprimir comprobante de autorización" + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea, "Exception : IMPRIMIR COMPROBANTE DE AUTORIZACIÓN");
        }
    }

    private void omb10_OkButtonPressed(object sender, EventArgs args)
    {
        if (lblValidaSemillas.Text == "M")
        {
            SINOMessageBox1.ShowMessage("ATENCIÓN: La transacción se genero correctamente con el numero" + txtNumTransaccion.Text + " y el Socio ha sido acreedor a un sobre/semilla pero no tiene disponible en stock" + "<br>" +
                                        "Desea Imprimir el Comprobante", "Transacciones");
        }
        else
        {
            if (lblValidaSemillas.Text == "N")
                SINOMessageBox1.ShowMessage("Se Genero Correctamente la Transaccion Numero: " + txtNumTransaccion.Text + " Desea Imprimir el Comprobante", "Transacciones");
            else
            {
                lblSemillas.Text = "A";
                SINOMessageBox6.ShowMessage("El socio(a) " + txtNombreSocio.Text + " ha sido acreedor a un sobre/semilla. ¿Desea recibir el Producto?");
            }
        }

        modo.Text = "b";
    }

    private void omb6_OkButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta, sExistenBoletos;
        DataSet ds = null;

        VerificarCampaniaCondiciones(lblCodigoCampania.Text, txtNumTransaccion.Text, "N", out sExistenBoletos, out ds, out sMensajeError, out sEtiqueta);
        {
            if (sMensajeError.Length != 0)
            {
                OKMessageBox2.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            try
            {
                objUsario obj = (objUsario)Session["usuarios"];
                int aux = 1;
                string s;

                List<string> L = new List<string>();

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);//elije recibo en TMU
                    L.Add(s);

                    s = ("     " + obj.SNomEmp);
                    L.Add(s);

                    s = ("***  BOLETO N: " + ds.Tables[0].Rows[i]["NUMERO_BOLETO"].ToString() + "  ***");
                    L.Add(s);
                    s = (" Nombre de la Campania: " + ds.Tables[0].Rows[i]["NOMBRE_CAMPANIA"].ToString());
                    L.Add(s);

                    s = ("");
                    L.Add(s);
                    s = ("****Lista de Premios****");
                    L.Add(s);

                    for (int j = 0; j < ds.Tables[1].Rows.Count; j++)
                    {
                        s = ("    " + aux + ".-" + ds.Tables[1].Rows[j]["DESCRIPCION"].ToString());
                        L.Add(s);

                        aux++;
                    }

                    aux = 1;
                    s = ("");
                    L.Add(s);

                    s = (" Nombre: " + ds.Tables[0].Rows[i]["NOMBRE_SOCIO"].ToString());
                    L.Add(s);
                    s = (" Identificacion: " + ds.Tables[0].Rows[i]["MCLI_NUMERO_ID"].ToString());
                    L.Add(s);

                    s = ("");
                    L.Add(s);

                    s = (" Condiciones para Ganar");
                    L.Add(s);
                    s = ("    " + ds.Tables[0].Rows[i]["CONDICIONES"].ToString());
                    L.Add(s);

                    s = (" Politicas del Sorteo: ");
                    L.Add(s);
                    s = ("    " + ds.Tables[0].Rows[i]["POLITICAS"].ToString());
                    L.Add(s);

                    s = ("");
                    L.Add(s);

                    s = (" Agencia: " + ds.Tables[0].Rows[i]["CODIGO_SUCURSAL"].ToString() + " " + ds.Tables[0].Rows[i]["NOMBRE_SUCURSAL"].ToString());
                    L.Add(s);

                    s = ("");
                    L.Add(s);

                    s = ("-------------------------------------------");
                    L.Add(s);

                    s = (" ");
                    L.Add(s);
                    s = (" ");
                    L.Add(s);

                    s = (" ");
                    L.Add(s);

                    s = (" ");
                    L.Add(s);

                    s = (" ");
                    L.Add(s);

                    s = @"" + chr(27) + @"" + chr(105) + @"" + chr(27) + @"" + chr(64) + @"" + chr(27) + @"" + chr(33) + @"" + chr(0);//corta en TMU
                    L.Add(s);
                }

                agregarTexto(L);

                if (lblBloqueoPagosCredito.Text == "BLOQUEO")
                {
                    OKMessageBox9.ShowMessage("Impresión de Autorización de Bloqueo");
                }
                else
                {
                    if (lblConcep.Text.Equals("S"))
                        OKMessageBox3.ShowMessage("Tiene que Llenar Licitud de Fondos", "Concep");
                    else
                        NuevaTransaccion();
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR BOLETOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox2.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR BOLETOS");
                    return;
                }
                else
                {
                    OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
    }

    private void omb5_OkButtonPressed(object sender, EventArgs args)
    {

    }

    private void PagosCreditos(out string sOUTBloqueo, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        sOUTBloqueo = "";
        string sBloqueo = "", sPV_Error = "";

        try
        {
            if ((new clsCaja((objGeneral)Session["servidor"])).PagarCreditoTransacciones(((objUsario)Session["usuarios"]).SCodigoEmp, "1",
                                                               txtProducto.Text, txtCodigoTRX.Text, txtCuenta.Text, ((objUsario)Session["usuarios"]).SCodSuc,
                                                               ((objUsario)Session["usuarios"]).SCodigoUser, out sBloqueo, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    sOUTBloqueo = sBloqueo;
                }
                else
                {
                    sMensajeError = sPV_Error;
                    sEtiqueta = "MENSAJE_BD : PAGOS CRÉDITO TRANSACCIONES";
                }
            }
            else
            {
                sEtiqueta = "ERROR : PAGOS CRÉDITO TRANSACCIONES";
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

            sEtiqueta = "Exception : PAGOS CRÉDITO TRANSACCIONES";

            sMensajeError = "Ha ocurrido un error al momento de guardar los pagos de crédito..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void ValidaCuentaContable(out string sEligeCuentaContable, out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error;
        sEligeCuentaContable = "";
        sMensajeError = ""; sEtiqueta = "";

        try
        {
            DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).VerifcaAsientoContable(((objUsario)Session["usuarios"]).SCodigoUser, txtMoneda.Text, txtProducto.Text, txtCodigoTRX.Text, txtConceptoTRX.Text, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                       out sEligeCuentaContable, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : VALIDA CUENTA CONTABLE";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : VALIDA CUENTA CONTABLE";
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

            sEtiqueta = "Exception : VALIDA CUENTA CONTABLE";

            sMensajeError = "Ha ocurrido un error al momento de validar la cuenta contable" + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void ValidaSocioIngresos(string sCodigoSocio, string sCuenNumeroCuenta, string sCodigoProducto,
                                     string sCodigoTransaccion, string sCodigoConcepto, string sTotalTransa,
                                     string sCodigoUsuario, string sCodigoSucursal, string sModulo,
                                     out string sIngresoNeto, out string sMensaje, out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error;
        sIngresoNeto = ""; sMensaje = ""; sMensajeError = ""; sEtiqueta = "";

        try
        {
            DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).ValidaConsIngresoSocios(sCodigoSocio, sCuenNumeroCuenta, sCodigoProducto, sCodigoTransaccion, sCodigoConcepto, sTotalTransa, sCodigoUsuario, sCodigoSucursal, sModulo,
                                                                         out sIngresoNeto, out sMensaje, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : VALIDA SOCIOS INGRESOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : VALIDA SOCIOS INGRESOS";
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

            sEtiqueta = "Exception : VALIDA SOCIOS INGRESOS";

            sMensajeError = "Ha ocurrido un error al momento de validar el ingreso del socio" + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void ValidaSocioDirecciones(string sCodigoEmpresa, string sCodigoSocio, string sNumeroCuenta, string sCodigoAgencia,
                                       string sCodigoSucursal, string sModulo, string sCodigoUsuario, out string sMensaje, out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error;
        sMensaje = ""; sMensajeError = ""; sEtiqueta = "";

        try
        {
            DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).ValidaLugarTransacciones(sCodigoEmpresa, sCodigoSocio, sNumeroCuenta,
                                                                                                   sCodigoAgencia, sCodigoSucursal, sModulo,
                                                                                                   sCodigoUsuario, out sMensaje, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : VALIDA LUGAR";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : VALIDA LUGAR";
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

            sEtiqueta = "Exception : VALIDA LUGAR";

            sMensajeError = "Ha ocurrido un error al momento de validar el lugar" + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void DatosTransaAutorizadas(string sNumeroAutorizacion, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sLugarTransaccion = "";

        string sPV_Error;
        pnlInfoProductos.Enabled = true;
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = (new clsCaja(objGen)).TransaccionesAutorizadas(sNumeroAutorizacion, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        sLugarTransaccion = ds.Tables[0].Rows[0]["LUGAR_TRANSACCION"].ToString();

                        if (sLugarTransaccion == "ATM")
                        {
                            OKMessageBox2.ShowMessage("ORDEN DE AUTORIZACIÓN N. " + sNumeroAutorizacion + " REALIZADA PARA CAJERO AUTOMÁTICO");
                            return;
                        }

                        cmbProducto.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_PRODUCTO"].ToString();
                        cmbProducto_SelectedIndexChanged(null, null);

                        ImgFirma.ImageUrl = null;
                        ImgFoto.ImageUrl = null;

                        if (lblMensajeAperturaCaja.Text.Length == 0)
                        {

                            cmbCodigoTRX.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_TRANSACCION"].ToString();
                            cmbCodigoTRX_SelectedIndexChanged(null, null);

                            cmbConceptoTRX.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_CONCEPTO"].ToString();
                            cmbConceptoTRX_SelectedIndexChanged(null, null);

                            txtCuenta.Text = ds.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString();

                            Button1_Click(null, null);

                            txtNombreRealizaTransa.Text = ds.Tables[0].Rows[0]["NOMBRE_BENEFICIARIO"].ToString();
                            txtCedulaPersonaRealzaTransa.Text = ds.Tables[0].Rows[0]["CEDULA_BENEFICIARIO"].ToString();

                            txtTotalEfectivoCheques.Text = ds.Tables[0].Rows[0]["TOTAL_TRANSA"].ToString();

                            lblValorTransaAuto.Text = ds.Tables[0].Rows[0]["TOTAL_TRANSA"].ToString();
                            lblCodigoBloqueo.Text = ds.Tables[0].Rows[0]["CODIGO_BLOQUEO_CUENTA"].ToString();

                            ImgFirma.ImageUrl = null;
                            ImgFoto.ImageUrl = null;

                            try
                            {
                                string idArchivo = ds.Tables[0].Rows[0]["FIRMA"].ToString();
                                string authToken = ((objUsario)Session["usuarios"]).AuthTokenMicros;
                                //Byte[] bytes = clsApiDocumentologia.ObtenerArchivo(authToken, idArchivo);
                                var respDoc = clsApiDocumentologia.ObtenerArchivo(authToken, idArchivo);
                                if(respDoc.codigo == -1) 
                                {
                                    OKMessageBox1.ShowMessage(respDoc.mensaje, "Mensaje Vimacoop V4");
                                    return;
                                }

                                Byte[] bytes = respDoc.resultado;
                                string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                                ImgFirma.ImageUrl = "data:image/png;base64," + base64String;
                            }
                            catch (Exception ex)
                            {
                            }

                            try
                            {
                                string idArchivo = ds.Tables[0].Rows[0]["FOTO_SOCIO"].ToString();
                                string authToken = ((objUsario)Session["usuarios"]).AuthTokenMicros;
                                //Byte[] bytes = clsApiDocumentologia.ObtenerArchivo(authToken, idArchivo);
                                var respDoc = clsApiDocumentologia.ObtenerArchivo(authToken, idArchivo);
                                if (respDoc.codigo == -1)
                                {
                                    OKMessageBox1.ShowMessage(respDoc.mensaje, "Mensaje Vimacoop V4");
                                    return;
                                }

                                Byte[] bytes = respDoc.resultado;
                                string base64String1 = Convert.ToBase64String(bytes, 0, bytes.Length);
                                ImgFoto.ImageUrl = "data:image/png;base64," + base64String1;
                            }
                            catch (Exception ex)
                            {
                            }

                            pnlInfoProductos.Enabled = false;
                        }
                    }
                    else
                    {
                        sEtiqueta = "MENSAJE";
                        sMensajeError = "Estimado usuario el número que acaba de ingresar esta incorrecto o no existen autorizaciones con el número indicado";
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DATOS TRANSACCIONES AUTORIZADAS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS TRANSACCIONES AUTORIZADAS";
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

            sEtiqueta = "Exception : DATOS TRANSACCIONES AUTORIZADAS";

            sMensajeError = "Ha ocurrido un error al momento de cargar los datos de la transacción autorizada." + "<br>" +
                                       "Mensaje de Error: " + ex.Message + "<br>" +
                                       "Número Línea: " + linea + "<br>" +
                                       "Nombre del Archivo: " + fileName;
        }
    }

    private void ValidaSerieBilletes(string sCodigoMoneda, string sCodigoProducto, string sCodigoTransaccion, string sCodigoConcepto, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sOmiteRegBillete, sPV_Error;

        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsCaja(objGen)).VerificaRegSerieBilletes(((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoMoneda, sCodigoProducto,
                                                                        sCodigoTransaccion, sCodigoConcepto, out sOmiteRegBillete, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    lblValidaRegBilletes.Text = sOmiteRegBillete;

                    if (sOmiteRegBillete == "S")
                        btnRegistrarBilletes.Enabled = false;
                    else
                        btnRegistrarBilletes.Enabled = true;
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : VALIDAR REGISTRO DE BILLETES";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : VALIDAR REGISTRO DE BILLETES";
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

            sEtiqueta = "Exception : VALIDAR REGISTRO DE BILLETES";

            sMensajeError = "Ha ocurrido un error al momento de Validar Registro de Billetes" + "<br>" +
                                       "Mensaje de Error: " + ex.Message + "<br>" +
                                       "Número Línea: " + linea + "<br>" +
                                       "Nombre del Archivo: " + fileName;
        }
    }

    public void GuardaSemillas(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sPv_Error = "";
        try
        {
            if ((new clsSuministros((objGeneral)Session["servidor"])).GuardarSemillaSocios(txtCodigo_Socio.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, txtNumTransaccion.Text, out sPv_Error, out sError))
            {
                if (sPv_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR SOBRE/SEMILLA";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR SOBRE/SEMILLA";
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

            sEtiqueta = "Exception : GUARDAR SOBRE/SEMILLA";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información ..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void preparaImpresionNeo()
    {

        if (WebClientPrint.ProcessPrintJob(Request))
        {

            //agregarTexto();

            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);

            //full path of the txt file to be printed



            string sIP = Request["id"]; //  Request.UserHostAddress;
            string txtFilePath = @"c:\tmpo\trn_" + sIP + ".txt";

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

    private void agregarTexto(List<string> L)
    {
        string sIP = Guid.NewGuid().ToString();// Request.UserHostAddress;
        string fic = @"c:\tmpo\trn_" + sIP + ".txt";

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

        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val() + '&id=" + sIP + "');</script>", false);

    }

    private ArrayList GetDummyDataPE()
    {
        ArrayList arr = new ArrayList();
        DataTable dt = ((DataSet)ViewState["cheques"]).Tables[0];
        for (int i = 0; i < dt.Rows.Count; i++)
            arr.Add(new System.Web.UI.WebControls.ListItem(dt.Rows[i]["descripcion"].ToString(), dt.Rows[i]["pech_codigo"].ToString()));
        return arr;
    }
    private ArrayList GetDummyDataBancos()
    {
        ArrayList arr = new ArrayList();
        DataTable dt = ((DataSet)ViewState["cheques"]).Tables[1];
        for (int i = 0; i < dt.Rows.Count; i++)
            arr.Add(new System.Web.UI.WebControls.ListItem(dt.Rows[i]["nombre"].ToString(), dt.Rows[i]["codigo_banco"].ToString()));
        return arr;
    }
    private void FillDropDownListPE(DropDownList ddl)
    {
        ArrayList arr = GetDummyDataPE();
        foreach (System.Web.UI.WebControls.ListItem item in arr)
        {
            ddl.Items.Add(item);
        }
    }
    private void FillDropDownListBancos(DropDownList ddl)
    {
        ArrayList arr = GetDummyDataBancos();
        foreach (System.Web.UI.WebControls.ListItem item in arr)
        {
            ddl.Items.Add(item);
        }
    }
    private void SetInitialRow()
    {
        DataTable dt = new DataTable();
        DataRow dr = null;

        //Define the Columns
        dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
        dt.Columns.Add(new DataColumn("PE", typeof(string)));
        dt.Columns.Add(new DataColumn("Bancos", typeof(string)));
        dt.Columns.Add(new DataColumn("NumCheque", typeof(string)));
        dt.Columns.Add(new DataColumn("NumCuenta", typeof(string)));
        dt.Columns.Add(new DataColumn("Valor", typeof(string)));

        //Add a Dummy Data on Initial Load
        dr = dt.NewRow();
        dr["RowNumber"] = 1;
        dt.Rows.Add(dr);

        //Store the DataTable in ViewState
        ViewState["CurrentTable"] = dt;
        //Bind the DataTable to the Grid
        grdCheques.DataSource = dt;
        grdCheques.DataBind();

        //Extract and Fill the DropDownList with Data
        DropDownList ddl1 = (DropDownList)grdCheques.Rows[0].Cells[1].FindControl("cmbPE");
        FillDropDownListPE(ddl1);
        ddl1.SelectedValue = "8";
        ddl1.Enabled = false;
        DropDownList ddl2 = (DropDownList)grdCheques.Rows[0].Cells[2].FindControl("cmbBancos");
        FillDropDownListBancos(ddl2);



        TotalTotal.Text = "";
        txtTotalCheques.Text = "";

    }
    private void AddNewRowToGrid(string sTipo)
    {
        ModalPopupExtender1.Hide();

        if (ViewState["CurrentTable"] != null)
        {
            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
            DataRow drCurrentRow = null;

            if (dtCurrentTable.Rows.Count > 0)
            {

                drCurrentRow = dtCurrentTable.NewRow();
                drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                //add new row to DataTable
                dtCurrentTable.Rows.Add(drCurrentRow);
                //Store the current data to ViewState
                ViewState["CurrentTable"] = dtCurrentTable;
                int ii = 0;
                for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
                {
                    //extract the DropDownList Selected Items
                    DropDownList ddl1 = (DropDownList)grdCheques.Rows[i].Cells[1].FindControl("cmbPE");
                    ddl1.SelectedValue = "8";
                    ddl1.Enabled = false;
                    DropDownList ddl2 = (DropDownList)grdCheques.Rows[i].Cells[2].FindControl("cmbBancos");
                    TextBox box2 = (TextBox)grdCheques.Rows[i].Cells[2].FindControl("txtNumCheque");
                    TextBox box3 = (TextBox)grdCheques.Rows[i].Cells[1].FindControl("txtNumCuenta");
                    TextBox box4 = (TextBox)grdCheques.Rows[i].Cells[2].FindControl("txtValor");

                    if (ddl1.SelectedItem.Value == "-1" || ddl2.SelectedItem.Value == "-1" || box2.Text.Trim().Length == 0 || box3.Text.Trim().Length == 0 || box4.Text.Trim().Length == 0)
                        dtCurrentTable.Rows.RemoveAt(i);
                    else
                        if (!sTipo.Equals("NEW") && sTipo.Equals(i.ToString()))
                        dtCurrentTable.Rows.RemoveAt(i);
                    else
                    {
                        // Update the DataRow with the DDL Selected Items
                        dtCurrentTable.Rows[i]["RowNumber"] = ii + 1;
                        dtCurrentTable.Rows[i]["NumCheque"] = box2.Text;
                        dtCurrentTable.Rows[i]["NumCuenta"] = box3.Text;
                        dtCurrentTable.Rows[i]["Valor"] = box4.Text;
                        dtCurrentTable.Rows[i]["PE"] = ddl1.SelectedItem.Value;
                        dtCurrentTable.Rows[i]["Bancos"] = ddl2.SelectedItem.Value;
                    }
                }

                //Rebind the Grid with the current data
                grdCheques.DataSource = dtCurrentTable;
                grdCheques.DataBind();
            }
        }
        else
        {
            Response.Write("ViewState is null");
        }

        //Set Previous Data on Postbacks
        SetPreviousData();
        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:NewFila();</script>", false);
    }
    private void SetPreviousData()
    {
        int rowIndex = 0;
        if (ViewState["CurrentTable"] != null)
        {
            DataTable dt = (DataTable)ViewState["CurrentTable"];
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    //Set the Previous Selected Items on Each DropDownList on Postbacks
                    DropDownList ddl1 = (DropDownList)grdCheques.Rows[rowIndex].Cells[1].FindControl("cmbPE");
                    FillDropDownListPE(ddl1);
                    ddl1.SelectedValue = "8";
                    ddl1.Enabled = false;
                    DropDownList ddl2 = (DropDownList)grdCheques.Rows[rowIndex].Cells[2].FindControl("cmbBancos");
                    TextBox box2 = (TextBox)grdCheques.Rows[i].Cells[2].FindControl("txtNumCheque");
                    TextBox box3 = (TextBox)grdCheques.Rows[i].Cells[1].FindControl("txtNumCuenta");
                    TextBox box4 = (TextBox)grdCheques.Rows[i].Cells[2].FindControl("txtValor");

                    //Fill the DropDownList with Data

                    FillDropDownListBancos(ddl2);

                    if (i < dt.Rows.Count - 1)
                    {
                        box2.Text = dt.Rows[i]["NumCheque"].ToString();
                        box3.Text = dt.Rows[i]["NumCuenta"].ToString();
                        box4.Text = dt.Rows[i]["Valor"].ToString();

                        ddl1.ClearSelection();
                        //ddl1.Items.FindByText(dt.Rows[i]["PE"].ToString()).Selected = true;
                        ddl1.SelectedValue = dt.Rows[i]["PE"].ToString();

                        ddl2.ClearSelection();
                        //ddl2.Items.FindByText(dt.Rows[i]["Bancos"].ToString()).Selected = true;
                        ddl2.SelectedValue = dt.Rows[i]["Bancos"].ToString();
                    }

                    rowIndex++;
                }
            }
        }
    }
    void omb_OkButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/Default2.aspx");
    }
    void omb3_OkButtonPressed(object sender, EventArgs args)
    {
        lblConcep.Text = "N";

        string sEfectivo = "N", sCheque = "N";

        if (txtEfectivo.Text.Length != 0)
        {
            if (Convert.ToDecimal(txtEfectivo.Text) > 0)
                sEfectivo = "S";
            else
                sEfectivo = "N";
        }

        if (txtCheques.Text.Length != 0)
        {
            if (Convert.ToDecimal(txtCheques.Text) > 0)
                sCheque = "S";
            else
                sCheque = "N";
        }

        string url = "Impresiones/rptImprConcep.aspx?sNumC=" + txtCuenta.Text + "&sProd=" + txtProducto.Text + "&sMod=" + txtMoneda.Text + "&sCodSocio=" + txtCodigo_Socio.Text + "&sSaldoTransa=" + txtTotalEfectivoCheques.Text + "&sConcepto=" + cmbCodigoTRX.SelectedItem.ToString() + "&sCodTransa=D" + "&sEfectivo=" + sEfectivo + "&sCheque=" + sCheque + "&sSecuenciaLicitud=" + lblSecuenciaLicitud.Text + "&tipoRepres=" + lblTipoRepres.Text;
        Iframe1.Attributes["src"] = url;
        ModalPopupExtender4.Show();
        //ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:abrirImp('" + txtCuenta.Text + "','" + txtProducto.Text + "','" + txtMoneda.Text + "');</script>", false);
        //NuevaTransaccion();
    }
    void omb4_OkButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta, sExistenBoletos;
        DataSet ds = null;

        if (lblCodigoCampania.Text != "0" && lblCodigoCampania.Text.Length != 0)
        {
            VerificarCampaniaCondiciones(lblCodigoCampania.Text, txtNumTransaccion.Text, "S", out sExistenBoletos, out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sExistenBoletos == "S")
                {
                    OKMessageBox6.ShowMessage("Atención!!! Prepare la impresora para imprimir los boletos.");
                }
                else
                {
                    if (lblBloqueoPagosCredito.Text == "BLOQUEO")
                    {
                        OKMessageBox9.ShowMessage("Impresión de Autorización de Bloqueo");
                    }
                    else
                    {
                        if (lblConcep.Text.Equals("S"))
                            OKMessageBox3.ShowMessage("Tiene que Llenar Licitud de Fondos", "Concep");
                        else
                            NuevaTransaccion();
                    }
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox2.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        else
        {
            if (lblBloqueoPagosCredito.Text == "BLOQUEO")
            {
                OKMessageBox9.ShowMessage("Impresión de Autorización de Bloqueo");
            }
            else
            {
                if (lblConcep.Text.Equals("S"))
                    OKMessageBox3.ShowMessage("Tiene que Llenar Licitud de Fondos", "Concep");
                else
                    NuevaTransaccion();
            }
        }
    }

    #endregion

    #region libreta


    void ombCartolaCabecera_OkButtonPressed(object sender, EventArgs args)
    {

        DataSet dt = (DataSet)ViewState["cartola"];
        objUsario obj = (objUsario)Session["usuarios"];

        string s;
        List<string> L = new List<string>();

        string sValor, sMensajeCartola = "";

        int ban = 0;
        for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
        {
            if (dt.Tables[1].Rows[i]["texto_linea"].ToString().Trim().Length == 0)
                if (i == 0)
                {
                    sValor = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5) + "  ";
                    ban = 1;
                }
                else
                    sValor = "  ";
            else
                if (i == 0)
            {
                sValor = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5) + " " + (dt.Tables[1].Rows[i]["texto_linea"].ToString());
                ban = 1;
            }
            else
                sValor = " " + (dt.Tables[1].Rows[i]["texto_linea"].ToString());

            L.Add(sValor);

            if (dt.Tables[1].Rows[i]["mensaje"].ToString().Trim().Length != 0)
            {
                OKMessageBox1.ShowMessage("Atención. Favor Asigne otra Libreta ...");
                sMensajeCartola = "Atención.Favor Asigne otra Libreta ...";
            }

        }
        if (ban == 1)
        {
            s = chr(27) + chr(64);
            L.Add(s);
            s = chr(27) + chr(33) + chr(0);
            L.Add(s);
        }

        agregarTexto(L);


        if (dt.Tables[2].Rows.Count > 0)
            OKCartolaCara2.ShowMessage("Atención. !! Coloque la Libreta de forma adecuada !!  *** El sistema va imprimir la Segunda Cara de la Libreta", "Cartola");

        else
        {
            string sMensajeError, sEtiqueta, sExistenBoletos;
            DataSet ds = null;

            if (sMensajeCartola.Length == 0)
            {
                if (lblCodigoCampania.Text != "0" && lblCodigoCampania.Text.Length != 0)
                {
                    VerificarCampaniaCondiciones(lblCodigoCampania.Text, txtNumTransaccion.Text, "S", out sExistenBoletos, out ds, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length == 0)
                    {
                        if (sExistenBoletos == "S")
                        {
                            OKMessageBox6.ShowMessage("Atención!!! Prepare la impresora para imprimir los boletos.");
                        }
                        else
                        {
                            if (lblBloqueoPagosCredito.Text == "BLOQUEO")
                            {
                                OKMessageBox9.ShowMessage("Impresión de Autorización de Bloqueo");
                            }
                            else
                            {
                                if (lblConcep.Text.Equals("S"))
                                    OKMessageBox3.ShowMessage("Tiene que Llenar Licitud de Fondos", "Concep");
                                else
                                    NuevaTransaccion();
                            }
                        }
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox2.ShowMessage(sMensajeAUDI, sEtiqueta);
                            return;
                        }
                        else
                        {
                            OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }
                }
                else
                {
                    if (lblBloqueoPagosCredito.Text == "BLOQUEO")
                    {
                        OKMessageBox9.ShowMessage("Impresión de Autorización de Bloqueo");
                    }
                    else
                    {
                        if (lblConcep.Text.Equals("S"))
                            OKMessageBox3.ShowMessage("Tiene que Llenar Licitud de Fondos", "Concep");
                        else
                            NuevaTransaccion();
                    }
                }
            }
            else
            {
                OKMessageBox8.ShowMessage(sMensajeCartola);
            }
        }

    }

    r2d2 r2d2 = new r2d2();

    void ombCartolaCara1_OkButtonPressed(object sender, EventArgs args)
    {

        DataSet dt = (DataSet)ViewState["cartola"];
        objUsario obj = (objUsario)Session["usuarios"];



        List<string> L = new List<string>();
        string s = "";
        sUU.Text = "1";


        string sValor, sMensajeCartola = "";

        int ban = 0;
        for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
        {
            if (dt.Tables[1].Rows[i]["texto_linea"].ToString().Trim().Length == 0)
                if (i == 0)
                {
                    sValor = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5) + "  ";
                    ban = 1;
                }
                else
                    sValor = "  ";
            else
                if (i == 0)
            {
                sValor = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5) + " " + (dt.Tables[1].Rows[i]["texto_linea"].ToString());
                ban = 1;
            }
            else
                sValor = " " + (dt.Tables[1].Rows[i]["texto_linea"].ToString());

            L.Add(sValor);

            if (dt.Tables[1].Rows[i]["mensaje"].ToString().Trim().Length != 0)
            {
                OKMessageBox1.ShowMessage("Atención. Favor Asigne otra Libreta ...");
                sMensajeCartola = "Atención.Favor Asigne otra Libreta ...";
            }
        }
        if (ban == 1)
        {
            s = chr(27) + chr(64);
            L.Add(s);
            s = chr(27) + chr(33) + chr(0);
            L.Add(s);
        }

        agregarTexto(L);


        if (dt.Tables[2].Rows.Count > 0)
            OKCartolaCara2.ShowMessage("Atención. !! Coloque la Libreta de forma adecuada !!  *** El sistema va imprimir la Segunda Cara de la Libreta", "Cartola");
        else
        {
            string sMensajeError, sEtiqueta, sExistenBoletos;
            DataSet ds = null;

            if (sMensajeCartola.Length == 0)
            {
                if (lblCodigoCampania.Text != "0" && lblCodigoCampania.Text.Length != 0)
                {
                    VerificarCampaniaCondiciones(lblCodigoCampania.Text, txtNumTransaccion.Text, "S", out sExistenBoletos, out ds, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length == 0)
                    {
                        if (sExistenBoletos == "S")
                        {
                            OKMessageBox6.ShowMessage("Atención!!! Prepare la impresora para imprimir los boletos.");
                        }
                        else
                        {
                            if (lblBloqueoPagosCredito.Text == "BLOQUEO")
                            {
                                OKMessageBox9.ShowMessage("Impresión de Autorización de Bloqueo");
                            }
                            else
                            {
                                if (lblConcep.Text.Equals("S"))
                                    OKMessageBox3.ShowMessage("Tiene que Llenar Licitud de Fondos", "Concep");
                                else
                                    NuevaTransaccion();
                            }
                        }
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox2.ShowMessage(sMensajeAUDI, sEtiqueta);
                            return;
                        }
                        else
                        {
                            OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }
                }
                else
                {
                    if (lblBloqueoPagosCredito.Text == "BLOQUEO")
                    {
                        OKMessageBox9.ShowMessage("Impresión de Autorización de Bloqueo");
                    }
                    else
                    {
                        if (lblConcep.Text.Equals("S"))
                            OKMessageBox3.ShowMessage("Tiene que Llenar Licitud de Fondos", "Concep");
                        else
                            NuevaTransaccion();
                    }
                }
            }
            else
            {
                OKMessageBox8.ShowMessage(sMensajeCartola);
            }
        }
        //DisableBotones();
    }


    void ombCartolaCara2_OkButtonPressed(object sender, EventArgs args)
    {
        DataSet dt = (DataSet)ViewState["cartola"];
        objUsario obj = (objUsario)Session["usuarios"];

        string sMensajeCartola = "";

        try
        {
            List<string> L = new List<string>();
            string s = "";
            string sValor;
            int ban = 0;
            for (int i = 0; i < dt.Tables[2].Rows.Count; i++)
            {
                if (dt.Tables[2].Rows[i]["texto_linea"].ToString().Trim().Length == 0)
                    if (i == 0)
                    {
                        sValor = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5) + "  ";
                        ban = 1;
                    }
                    else
                        sValor = "  ";
                else
                    if (i == 0)
                {
                    sValor = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5) + " " + (dt.Tables[2].Rows[i]["texto_linea"].ToString());
                    ban = 1;
                }
                else
                    sValor = " " + (dt.Tables[2].Rows[i]["texto_linea"].ToString());

                L.Add(sValor);

                if (dt.Tables[2].Rows[i]["mensaje"].ToString().Trim().Length != 0)
                {
                    OKMessageBox1.ShowMessage("Atención. Favor Asigne otra Libreta ...");
                    sMensajeCartola = "Atención. Favor Asigne otra Libreta ...";
                }
            }
            if (ban == 1)
            {
                s = chr(27) + chr(64);
                L.Add(s);
                s = chr(27) + chr(33) + chr(0);
                L.Add(s);
            }
            agregarTexto(L);

            if (lblMensaje.Text.Trim().Length != 0)
            {
                OKMessageBox4.ShowMessage(lblMensaje.Text, "Cartola");
            }
            else
            {
                string sMensajeError, sEtiqueta, sExistenBoletos;
                DataSet ds = null;

                if (sMensajeCartola.Length == 0)
                {
                    if (lblCodigoCampania.Text != "0" && lblCodigoCampania.Text.Length != 0)
                    {
                        VerificarCampaniaCondiciones(lblCodigoCampania.Text, txtNumTransaccion.Text, "S", out sExistenBoletos, out ds, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length == 0)
                        {
                            if (sExistenBoletos == "S")
                            {
                                OKMessageBox6.ShowMessage("Atención!!! Prepare la impresora para imprimir los boletos.");
                            }
                            else
                            {
                                if (lblBloqueoPagosCredito.Text == "BLOQUEO")
                                {
                                    OKMessageBox9.ShowMessage("Impresión de Autorización de Bloqueo");
                                }
                                else
                                {
                                    if (lblConcep.Text.Equals("S"))
                                        OKMessageBox3.ShowMessage("Tiene que Llenar Licitud de Fondos", "Concep");
                                    else
                                        NuevaTransaccion();
                                }
                            }
                        }
                        else
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox2.ShowMessage(sMensajeAUDI, sEtiqueta);
                                return;
                            }
                            else
                            {
                                OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                return;
                            }
                        }
                    }
                    else
                    {
                        if (lblBloqueoPagosCredito.Text == "BLOQUEO")
                        {
                            OKMessageBox9.ShowMessage("Impresión de Autorización de Bloqueo");
                        }
                        else
                        {
                            if (lblConcep.Text.Equals("S"))
                                OKMessageBox3.ShowMessage("Tiene que Llenar Licitud de Fondos", "Concep");
                            else
                                NuevaTransaccion();
                        }
                    }
                }
                else
                {
                    OKMessageBox8.ShowMessage(sMensajeCartola);
                }
            }
        }
        catch { }

    }

    #endregion

    #region papeleta y comprobante

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {//COMPROBANTE
        string sPv_Error = "";
        try
        {
            objUsario obj = (objUsario)Session["usuarios"];
            string s;

            DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).DatosTransacciones(((objUsario)Session["usuarios"]).SCodigoEmp, "1",
                                                                       txtProducto.Text, txtCuenta.Text, txtNumTransaccion.Text, txtFecha.Text,
                                                                       out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSCAR TRANSACCIÓN", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox2.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSCAR TRANSACCIÓN");
                        return;
                    }
                    else
                    {
                        OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR TRANSACCIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox2.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR TRANSACCIÓN");
                    return;
                }
                else
                {
                    OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            List<string> L = new List<string>();

            s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);//elije recibo en TMU
            L.Add(s);

            s = ("     " + obj.SNomEmp);
            L.Add(s);

            s = (" Oficina: " + obj.SNomAge);
            L.Add(s);
            s = (" Cuenta:  0000" + ds.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString());//txtCuenta.Text
            L.Add(s);
            if (((objUsario)Session["usuarios"]).STipoImpresora == "TMU950")
            {
                s = (" Socio: " + ds.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString());// txtNombreSocio.Text
                L.Add(s);

                s = (" Persona que Realiza la Transacción:");
                L.Add(s);
                s = (" Nombre: " + ds.Tables[0].Rows[0]["NOMBRE_REALIZA_TRANSA"].ToString());// txtNombreRealizaTransa.Text
                L.Add(s);
                s = (" Cédula: " + ds.Tables[0].Rows[0]["CEDULA_REALIZA_TRANSA"].ToString());//  txtCedulaPersonaRealzaTransa.Text
                L.Add(s);

                s = (" Transaccion: " + ds.Tables[0].Rows[0]["CODIGO_CONCEPTO"].ToString() + "  " + ds.Tables[0].Rows[0]["DESC_CONCEPTO_TN"].ToString());//  txtConceptoTRX.Text + "  " + cmbConceptoTRX.SelectedItem.Text
                L.Add(s);
                s = (" Comprobante #: " + ds.Tables[0].Rows[0]["MOVI_NUMERO_COMPROB"].ToString());//txtNumComprobante.Text 
                L.Add(s);
                s = (" Codigo Movimiento: " + ds.Tables[0].Rows[0]["CODIGO_MOVIMIENTO"].ToString());//txtNumTransaccion.Text
                L.Add(s);
                s = (" Fecha/Hora: " + ds.Tables[0].Rows[0]["MOVI_FECHA_TRANSA"].ToString());// txtFecha.Text
                L.Add(s);
                s = (" Efectivo: " + ds.Tables[0].Rows[0]["MOVI_TOTAL_EFEC"].ToString());// txtEfectivo.Text
                L.Add(s);
                s = (" Cheques: " + ds.Tables[0].Rows[0]["MOVI_TOTAL_CHEQ"].ToString());// txtCheques.Text
                L.Add(s);
                s = (" Total: " + ds.Tables[0].Rows[0]["MOVI_TOTAL_TRANSA"].ToString());// txtTotalEfectivoCheques.Text
                L.Add(s);
                s = (" Observac: " + ds.Tables[0].Rows[0]["MOVI_OBSERVAC"].ToString());// txtObservacion.Text
                L.Add(s);
                if (lblSemillas.Text == "A")
                {
                    //L.Add(s);
                    s = (" ");
                    s = (" **ESTIMADO SOCIO SE HA HECHO ACREEDOR A");
                    L.Add(s);
                    s = ("UN SOBRE/SEMILLA.**");
                    L.Add(s);
                }
                s = (" ");
                L.Add(s);
                s = (" ");
                L.Add(s);
                s = ("        __________________________");
                L.Add(s);
                s = ("               Cajero(a) ---");
                L.Add(s);
                s = ("            " + obj.SNomApe);
                L.Add(s);
                for (int i = 0; i <= 9; i++)
                {
                    s = (" ");
                    L.Add(s);

                }
            }
            else
            {
                s = (" Socio: " + ds.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString());
                L.Add(s);

                s = (" Persona que Realiza la Transacción:");
                L.Add(s);
                s = (" Nombre: " + ds.Tables[0].Rows[0]["NOMBRE_REALIZA_TRANSA"].ToString());// txtNombreRealizaTransa.Text
                L.Add(s);
                s = (" Cédula: " + ds.Tables[0].Rows[0]["CEDULA_REALIZA_TRANSA"].ToString());//  txtCedulaPersonaRealzaTransa.Text
                L.Add(s);

                s = (" Transaccion: " + ds.Tables[0].Rows[0]["CODIGO_CONCEPTO"].ToString() + "  " + ds.Tables[0].Rows[0]["DESC_CONCEPTO_TN"].ToString());//  txtConceptoTRX.Text + "  " + cmbConceptoTRX.SelectedItem.Text
                L.Add(s);
                s = (" Comprobante #: " + ds.Tables[0].Rows[0]["MOVI_NUMERO_COMPROB"].ToString());//txtNumComprobante.Text 
                L.Add(s);
                s = (" Codigo Movimiento: " + ds.Tables[0].Rows[0]["CODIGO_MOVIMIENTO"].ToString());//txtNumTransaccion.Text
                L.Add(s);
                s = (" Fecha/Hora: " + ds.Tables[0].Rows[0]["MOVI_FECHA_TRANSA"].ToString());// txtFecha.Text
                L.Add(s);
                s = (" Efectivo: " + ds.Tables[0].Rows[0]["MOVI_TOTAL_EFEC"].ToString());// txtEfectivo.Text
                L.Add(s);
                s = (" Cheques: " + ds.Tables[0].Rows[0]["MOVI_TOTAL_CHEQ"].ToString());// txtCheques.Text
                L.Add(s);
                s = (" Total: " + ds.Tables[0].Rows[0]["MOVI_TOTAL_TRANSA"].ToString());// txtTotalEfectivoCheques.Text
                L.Add(s);
                s = (" Observac: " + ds.Tables[0].Rows[0]["MOVI_OBSERVAC"].ToString());// txtObservacion.Text
                L.Add(s);

                if (lblSemillas.Text == "A")
                {
                    //L.Add(s);
                    s = (" ");
                    s = (" **ESTIMADO SOCIO SE HA HECHO ACREEDOR A UN SOBRE/SEMILLA.**");
                    L.Add(s);
                }
                s = (" ");
                L.Add(s);
                s = (" ");
                L.Add(s);
                s = ("                __________________________");
                L.Add(s);
                s = ("                       Cajero(a) ---");
                L.Add(s);
                s = ("                    " + obj.SNomApe);
                L.Add(s);

                for (int i = 0; i <= 5; i++)
                {
                    s = (" ");
                    L.Add(s);

                }
            }
            s = @"" + chr(27) + @"" + chr(105) + @"" + chr(27) + @"" + chr(64) + @"" + chr(27) + @"" + chr(33) + @"" + chr(0);//corta en TMU
            L.Add(s);
            // s = @"" + chr(27) + @"" + chr(64);
            // L.Add(s);
            // s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
            // L.Add(s);

            agregarTexto(L);


            string sExisteBilletes, sExisteBilletes50;
            if (lblValidaRegBilletes.Text == "N")//***VALIDA SI REGISTRA LOS BILLETES DE 100 DEACUERDO AL PRODUCTO TRANSACCION Y CONCEPTO
            {
                if (cmbCodigoTRX.SelectedValue == "1")//*******Solo cuando es Depositos.
                {
                    sExisteBilletes = ((TextBox)grdBilletes.Rows[0].FindControl("txtCantidad")).Text;
                    sExisteBilletes50 = ((TextBox)grdBilletes.Rows[1].FindControl("txtCantidad")).Text;

                    if (sExisteBilletes.Length != 0 || sExisteBilletes50.Length != 0)
                    {
                        if (Convert.ToDecimal(sExisteBilletes.Length == 0 ? "0" : sExisteBilletes) != 0 || Convert.ToDecimal(sExisteBilletes50.Length == 0 ? "0" : sExisteBilletes50) != 0)
                        {
                            OKMessageBox7.ShowMessage("Existe registros con denominacion de $ 100,00  o  $ 50,00:  Debe Imprimir el Detalle de Billetes", "Transacciones");

                        }
                    }

                }
            }
            SINOMessageBox2.ShowMessage("Desea Imprimir la Papeleta", "Transacciones");
        }
        catch (Exception e)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRESION 1", "Error de impresion" + e + sPv_Error + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox2.ShowMessage(sMensajeAUDI, "Exception : IMPRESION 1");
                return;
            }
            else
            {
                OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {//PAPELETA
        try
        {
            objUsario obj = (objUsario)Session["usuarios"];

            string s, sPv_Error;

            DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).DatosTransacciones(((objUsario)Session["usuarios"]).SCodigoEmp, "1",
                                                                           txtProducto.Text, txtCuenta.Text, txtNumTransaccion.Text, txtFecha.Text,
                                                                           out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSCAR TRANSACCIÓN", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox2.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSCAR TRANSACCIÓN");
                        return;
                    }
                    else
                    {
                        OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR TRANSACCIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox2.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR TRANSACCIÓN");
                    return;
                }
                else
                {
                    OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            List<string> L = new List<string>();

            s = @"" + chr(27) + "c0" + @"" + chr(4);
            L.Add(s);
            s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);
            L.Add(s);

            /*s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);//elije recibo en TMU
            L.Add(s);*/

            if (((objUsario)Session["usuarios"]).STipoImpresora == "TMU950")
            {
                s = ("");
                L.Add(s);
            }

            s = (" Cuenta:  0000" + ds.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString() + " - " + ds.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString());
            L.Add(s);

            s = (" Transaccion: " + ds.Tables[0].Rows[0]["CODIGO_CONCEPTO"].ToString() + "  " + ds.Tables[0].Rows[0]["DESC_CONCEPTO_TN"].ToString());//  txtConceptoTRX.Text + "  " + cmbConceptoTRX.SelectedItem.Text
            L.Add(s);
            s = (" Comprobante #: " + ds.Tables[0].Rows[0]["MOVI_NUMERO_COMPROB"].ToString() + " Codigo Movimiento: " + ds.Tables[0].Rows[0]["CODIGO_MOVIMIENTO"].ToString());
            L.Add(s);
            //s = (" Observac: " + ds.Tables[0].Rows[0]["MOVI_OBSERVAC"].ToString());// txtObservacion.Text
            //L.Add(s);

            s = (" Fecha/Hora: " + ds.Tables[0].Rows[0]["MOVI_FECHA_TRANSA"].ToString());
            L.Add(s);
            s = (" Efectivo #: " + ds.Tables[0].Rows[0]["MOVI_TOTAL_EFEC"].ToString() + " Cheques: " + ds.Tables[0].Rows[0]["MOVI_TOTAL_CHEQ"].ToString());
            L.Add(s);

            s = (" Total: " + ds.Tables[0].Rows[0]["MOVI_TOTAL_TRANSA"].ToString() + "   Cajero( " + ds.Tables[0].Rows[0]["nombre_usuario"].ToString() + ")");
            L.Add(s);


            s = (" Observac: " + ds.Tables[0].Rows[0]["MOVI_OBSERVAC"].ToString());// txtObservacion.Text
            L.Add(s);

            s = ("");
            L.Add(s);
            s = (" ");
            L.Add(s);
            s = (" ");
            L.Add(s);

            s = @"" + chr(27) + @"" + chr(64);
            L.Add(s);
            s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
            /*for (int i = 0; i <= 5; i++)
            {
                s = (" ");
                L.Add(s);

            }

            s = @"" + chr(27) + @"" + chr(105) + @"" + chr(27) + @"" + chr(64) + @"" + chr(27) + @"" + chr(33) + @"" + chr(0);//corta en TMU
            L.Add(s);*/

            agregarTexto(L);


            if (txtConceptoTRX.Text.Equals("2") && (txtCodigoTRX.Text.Equals("1") || txtCodigoTRX.Text.Equals("2")))
            {
                if (lblConcep.Text.Equals("S"))
                    OKMessageBox3.ShowMessage("Tiene que Llenar Datos por Concepto", "Concep");
                else
                    NuevaTransaccion();
            }
            else
            {
                if (lblCodigoCanal.Text == "T")//---Solo cuando la cuenta es tradicional se pude imprimir la cartola
                {
                    if (txtNumLibreta.Text.Trim().Length == 0)
                    {
                        lblInforma.Text = "Atención: Debe asignar un número de libreta.";
                        OKMessageBox5.ShowMessage("Atención: Debe asignar un número de libreta.");
                        NuevaTransaccion();
                    }
                    else
                        SINOMessageBox3.ShowMessage("Desea Imprimir la Libreta?", "Transacciones");
                }
                else
                {
                    NuevaTransaccion();
                }
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRESION 2", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox2.ShowMessage(sMensajeAUDI, "Exception : IMPRESION 2");
                return;
            }
            else
            {
                OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    #endregion

    #region eventos y demas

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        string sExisteBilletesNO, sExisteBilletes50;
        if (lblValidaRegBilletes.Text == "N")//***VALIDA SI REGISTRA LOS BILLETES DE 100 DEACUERDO AL PRODUCTO TRANSACCION Y CONCEPTO
        {
            if (cmbCodigoTRX.SelectedValue == "1")//*******Solo cuando es Depositos.
            {
                sExisteBilletesNO = ((TextBox)grdBilletes.Rows[0].FindControl("txtCantidad")).Text;
                sExisteBilletes50 = ((TextBox)grdBilletes.Rows[1].FindControl("txtCantidad")).Text;//billetes de 50


                if (sExisteBilletesNO.Length != 0 || sExisteBilletes50.Length != 0)
                {

                    if (Convert.ToDecimal(sExisteBilletesNO.Length == 0 ? "0" : sExisteBilletesNO) != 0 || Convert.ToDecimal(sExisteBilletes50.Length == 0 ? "0" : sExisteBilletes50) != 0)
                    {
                        OKMessageBox7.ShowMessage("Existe registros con denominacion de $ 100,00  o  $ 50,00:  Debe Imprimir el Detalle de Billetes", "Transacciones");

                    }
                }
                //OKMessageBox7.ShowMessage("Existe un registro con denominacion de $ 100,00 :  Debe Imprimir el Detalle de Billetes", "Transacciones");
            }
        }

        SINOMessageBox2.ShowMessage("Desea Imprimir la Papeleta", "Transacciones");
    }

    void omb_NO2ButtonPressed(object sender, EventArgs args)
    {
        if (txtConceptoTRX.Text.Equals("2") && (txtCodigoTRX.Text.Equals("1") || txtCodigoTRX.Text.Equals("2")))
            if (lblConcep.Text.Equals("S"))
                OKMessageBox3.ShowMessage("Tiene que Llenar Licitud de Fondos", "Concep");
            else
                NuevaTransaccion();
        else
        {
            if (lblCodigoCanal.Text == "T")//--Solo cuando al cuenta es tradicional se puede imprimir la libreta
            {
                if (txtNumLibreta.Text.Trim().Length == 0)
                {
                    lblInforma.Text = "Atención: Debe asignar un número de libreta.";
                    OKMessageBox5.ShowMessage("Atención: Debe asignar un número de libreta.");
                    NuevaTransaccion();
                }
                else
                    SINOMessageBox3.ShowMessage("Desea Imprimir la Libreta", "Transacciones");
            }
            else
            {
                NuevaTransaccion();
            }
        }
    }


    void omb_SI3ButtonPressed(object sender, EventArgs args)
    {//LIBRETA
        //ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:abrirImp('" + 328 + "','" + txtProducto.Text + "','" + txtMoneda.Text + "');</script>", false);
        try
        {
            //Label2.Text = "ENTRO A IMP";
            string sMensaje;
            DataSet dt = (new clsTransaccion((objGeneral)Session["servidor"])).CargarP_IMP_LIBRETA(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                txtMoneda.Text, txtTipoPersona.Text, txtProducto.Text, txtCuenta.Text,
                                                                                txtNumLibreta.Text, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                out sMensaje, out sError);
            ViewState["cartola"] = dt;
            lblMensaje.Text = sMensaje;
            if (dt.Tables[0].Rows.Count > 0)
                OKCartolaCabecera.ShowMessage("Imprimir la Cabecera de la Cartola> Preparar", "Cartola");
            else
            {
                if (dt.Tables[1].Rows.Count > 0)
                    OKCartolaCara1.ShowMessage("Atención. !! Coloque la Libreta de forma adecuada !!  *** El sistema va imprimir la Primera Cara de la Libreta", "Cartola");
                else
                    if (dt.Tables[2].Rows.Count > 0)
                    OKCartolaCara2.ShowMessage("Atención. !! Coloque la Libreta de forma adecuada !!  *** El sistema va imprimir la Segunda Cara de la Libreta", "Cartola");
                else
                {
                    if (sMensaje.Trim().Length > 0)
                    {
                        OKMessageBox4.ShowMessage(lblMensaje.Text, "Cartola");
                    }

                    string sMensajeError, sEtiqueta, sExistenBoletos;
                    DataSet ds = null;

                    if (lblCodigoCampania.Text != "0" && lblCodigoCampania.Text.Length != 0)
                    {
                        VerificarCampaniaCondiciones(lblCodigoCampania.Text, txtNumTransaccion.Text, "S", out sExistenBoletos, out ds, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length == 0)
                        {
                            if (sExistenBoletos == "S")
                            {
                                OKMessageBox6.ShowMessage("Atención!!! Prepare la impresora para imprimir los boletos.");
                            }
                            else
                            {
                                if (lblBloqueoPagosCredito.Text == "BLOQUEO")
                                {
                                    OKMessageBox9.ShowMessage("Impresión de Autorización de Bloqueo");
                                }
                                else
                                {
                                    if (lblConcep.Text.Equals("S"))
                                        OKMessageBox3.ShowMessage("Tiene que Llenar Licitud de Fondos", "Concep");
                                    else
                                        NuevaTransaccion();
                                }
                            }
                        }
                        else
                        {
                            OKMessageBox2.ShowMessage(sMensajeError, sEtiqueta);
                        }
                    }
                    else
                    {
                        if (lblBloqueoPagosCredito.Text == "BLOQUEO")
                        {
                            OKMessageBox9.ShowMessage("Impresión de Autorización de Bloqueo");
                        }
                        else
                        {
                            if (lblConcep.Text.Equals("S"))
                                OKMessageBox3.ShowMessage("Tiene que Llenar Licitud de Fondos", "Concep");
                            else
                                NuevaTransaccion();
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            //Label1.Text = "excepcion";
        }
    }

    //---ULTIMA IMPRESION
    void omb_NO3ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta, sExistenBoletos;
        DataSet ds = null;

        if (lblCodigoCampania.Text != "0" && lblCodigoCampania.Text.Length != 0)
        {
            VerificarCampaniaCondiciones(lblCodigoCampania.Text, txtNumTransaccion.Text, "S", out sExistenBoletos, out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sExistenBoletos == "S")
                {
                    OKMessageBox6.ShowMessage("Atención!!! Prepare la impresora para imprimir los boletos.");
                }
                else
                {
                    if (lblBloqueoPagosCredito.Text == "BLOQUEO")
                    {
                        OKMessageBox9.ShowMessage("Impresión de Autorización de Bloqueo");
                    }
                    else
                    {
                        if (lblConcep.Text.Equals("S"))
                            OKMessageBox3.ShowMessage("Tiene que Llenar Licitud de Fondos", "Concep");
                        else
                            NuevaTransaccion();
                    }
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox2.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        else
        {
            if (lblBloqueoPagosCredito.Text == "BLOQUEO")
            {
                OKMessageBox9.ShowMessage("Impresión de Autorización de Bloqueo");
            }
            else
            {
                if (lblConcep.Text.Equals("S"))
                    OKMessageBox3.ShowMessage("Tiene que Llenar Licitud de Fondos", "Concep");
                else
                    NuevaTransaccion();
            }
        }
    }

    private void DisableBotones()
    {
        Button5.Enabled = false;
        btnImprimir.Enabled = false;
        btnImpLicitud.Enabled = false;
        //btnRegistrarBilletes.Enabled = false;
        btnDocumentos.Enabled = false;
        btnRegistroCivil.Enabled = false;
    }

    public void validar()
    {
        if (lblMenMoneda.Text.Trim().Length == 0)
            if (lblTipoPersona.Text.Trim().Length == 0)
                if (lblProducto.Text.Trim().Length == 0)
                    if (lblCodigoTRX.Text.Trim().Length == 0)
                        if (lblConceptoTRX.Text.Trim().Length == 0)
                        {
                            Panel2_1.Style.Add("display", "");
                            Panel2_2.Style.Add("display", "");

                            Panel3.Style.Add("display", "");
                            if (txtCuenta.Text.Trim().Length != 0)
                            {
                                Panel4.Style.Add("display", "");
                                Panel4_1.Style.Add("display", "");
                            }

                            else
                            {
                                Panel4.Style.Add("display", "none");
                                Panel4_1.Style.Add("display", "none");
                            }
                        }
                        else
                        {
                            Panel2_1.Style.Add("display", "none");
                            Panel2_2.Style.Add("display", "none");
                            Panel3.Style.Add("display", "none");
                            Panel4.Style.Add("display", "none");
                            Panel4_1.Style.Add("display", "none");
                        }
                    else
                    {
                        Panel2_1.Style.Add("display", "none");
                        Panel2_2.Style.Add("display", "none");
                        Panel3.Style.Add("display", "none");
                        Panel4.Style.Add("display", "none");
                        Panel4_1.Style.Add("display", "none");
                    }
                else
                {
                    Panel2_1.Style.Add("display", "none");
                    Panel2_2.Style.Add("display", "none");
                    Panel3.Style.Add("display", "none");
                    Panel4.Style.Add("display", "none");
                    Panel4_1.Style.Add("display", "none");
                }
            else
            {
                Panel2_1.Style.Add("display", "none");
                Panel2_2.Style.Add("display", "none");
                Panel3.Style.Add("display", "none");
                Panel4.Style.Add("display", "none");
                Panel4_1.Style.Add("display", "none");
            }
        else
        {
            Panel2_1.Style.Add("display", "none");
            Panel2_2.Style.Add("display", "none");
            Panel3.Style.Add("display", "none");
            Panel4.Style.Add("display", "none");
            Panel4_1.Style.Add("display", "none");
        }
    }


    protected void ButtonAdd_Click(object sender, EventArgs e)
    {
        AddNewRowToGrid("NEW");
        ModalPopupExtender2.Show();
    }
    protected void cmbMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtMoneda.Text = cmbMoneda.SelectedValue.ToString();
    }
    protected void txtMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbMoneda.SelectedValue = txtMoneda.Text;
            lblMenMoneda.Text = "";
            txtTipoPersona.Focus();
        }
        catch
        {
            lblMenMoneda.Text = "No Existe la Moneda";
            txtMoneda.Focus();
            //Page.ClientScript.RegisterStartupScript(this.GetType(), "clientscript", "document.getElementById('DivEfectivo').style.visibility = 'hidden';document.getElementById('DivCheques').style.visibility = 'hidden';alert('No Existe la Moneda')", true);
        }
        validar();
    }

    protected void cmbTipoPersona_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoPersona.Text = cmbTipoPersona.SelectedValue.ToString();

        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet dt = (new clsInformacion(objGen)).CargarProducto(objUse.SCodigoUser, txtMoneda.Text, txtTipoPersona.Text, objUse.SCodigoEmp, out sError);
        cmbProducto.DataTextField = "descripcion";
        cmbProducto.DataValueField = "codigo_producto";
        cmbProducto.DataSource = dt.Tables[0];
        cmbProducto.DataBind();

        if (!IsPostBack)
        {
            cmbProducto.Items.Add("");
            cmbProducto.SelectedValue = "";
            txtProducto.Focus();
        }

        //cmbProducto_SelectedIndexChanged(null, null);

    }


    protected void txtTipoPersona_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbTipoPersona.SelectedValue = txtTipoPersona.Text;
            cmbTipoPersona_SelectedIndexChanged(null, null);
            lblTipoPersona.Text = "";
            txtTipoPersona.Focus();
        }
        catch
        {
            lblTipoPersona.Text = "No Existe la Persona";
            txtTipoPersona.Focus();
            //Page.ClientScript.RegisterStartupScript(this.GetType(), "clientscript", "document.getElementById('DivEfectivo').style.visibility = 'hidden';document.getElementById('DivCheques').style.visibility = 'hidden';alert('No Existe la Persona')", true);
        }
        validar();
    }
    protected void txtProducto_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbProducto.SelectedValue = txtProducto.Text;
            cmbProducto_SelectedIndexChanged(null, null);
            lblProducto.Text = "";
            txtProducto.Focus();
        }
        catch
        {
            lblProducto.Text = "No Existe el Producto";
            txtProducto.Focus();
            //Page.ClientScript.RegisterStartupScript(this.GetType(), "clientscript", "document.getElementById('DivEfectivo').style.visibility = 'hidden';document.getElementById('DivCheques').style.visibility = 'hidden';alert('No Existe el Producto')", true);
        }
        validar();
    }

    private void nomensajes()
    {
        lblMenMoneda.Text = "";
        lblTipoPersona.Text = "";
        lblProducto.Text = "";
        lblCodigoTRX.Text = "";
        lblConceptoTRX.Text = "";
    }

    protected void cmbProducto_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!cmbProducto.SelectedItem.Text.Trim().Equals("--"))
        {
            txtProducto.Text = cmbProducto.SelectedValue.ToString();
            if (txtProducto.Text.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("No Tienen Permisos de Transaciones", "Alerta");
            }
            else
            {
                if (IsPostBack)
                {
                    objUsario objUse = (objUsario)Session["usuarios"];
                    objGeneral objGen = (objGeneral)Session["servidor"];
                    DataSet dt = (new clsInformacion(objGen)).CargarCodigoTRX(objUse.SCodigoUser, txtProducto.Text, txtMoneda.Text, txtTipoPersona.Text, objUse.SCodigoEmp, out sError);
                    cmbCodigoTRX.DataTextField = "descripcion";
                    cmbCodigoTRX.DataValueField = "codigo_transaccion";
                    cmbCodigoTRX.DataSource = dt.Tables[0];
                    cmbCodigoTRX.DataBind();
                    cmbCodigoTRX_SelectedIndexChanged(null, null);
                }
            }
        }
        else
        {
            txtProducto.Text = "";
            txtCodigoTRX.Text = "";
            txtConceptoTRX.Text = "";
            cmbCodigoTRX.DataSource = null;
            cmbConceptoTRX.DataSource = null;
            cmbCodigoTRX.DataBind();
            cmbConceptoTRX.DataBind();
        }
    }

    protected void txtCodigoTRX_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbCodigoTRX.SelectedValue = txtCodigoTRX.Text;
            cmbCodigoTRX_SelectedIndexChanged(null, null);
            lblCodigoTRX.Text = "";
            txtConceptoTRX.Focus();
        }
        catch
        {
            lblCodigoTRX.Text = "No Existe el Codigo de Transaccion";
            txtCodigoTRX.Focus();
            //Page.ClientScript.RegisterStartupScript(this.GetType(), "clientscript", "document.getElementById('DivEfectivo').style.visibility = 'hidden';document.getElementById('DivCheques').style.visibility = 'hidden';alert('No Existe el Codigo de Transaccion')", true);
        }
        validar();
    }
    protected void cmbCodigoTRX_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            txtCodigoTRX.Text = cmbCodigoTRX.SelectedValue.ToString();
            cmbConceptoTRX.DataSource = null;
            cmbConceptoTRX.DataBind();
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt = (new clsInformacion(objGen)).CargarConceptosTRX(objUse.SCodigoUser, txtProducto.Text, txtMoneda.Text, txtTipoPersona.Text, cmbCodigoTRX.SelectedValue.ToString(), objUse.SCodigoEmp, out sError);
            cmbConceptoTRX.DataTextField = "descripcion";
            cmbConceptoTRX.DataValueField = "codigo_concepto";
            cmbConceptoTRX.DataSource = dt.Tables[0];
            cmbConceptoTRX.DataBind();
            cmbConceptoTRX_SelectedIndexChanged(null, null);
        }
        catch (Exception ex)
        {
            OKMessageBox2.ShowMessage("Exception : CODIGO TRX:" + ex);
        }
    }
    protected void txtConceptoTRX_TextChanged(object sender, EventArgs e)
    {
        try
        {
            txtCheques.Text = "";
            txtEfectivo.Text = "";
            txtTotalEfectivoCheques.Text = "";

            cmbConceptoTRX.SelectedValue = txtConceptoTRX.Text;
            lblConceptoTRX.Text = "";
            validar();

            objUsario objUse = (objUsario)Session["usuarios"];
            string ss = (new clsInformacion((objGeneral)Session["servidor"])).ValidaAperturaCaja(
                    objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, txtMoneda.Text, txtTipoPersona.Text, txtProducto.Text, txtCodigoTRX.Text,
                    txtConceptoTRX.Text, objUse.SCodigoUser, out sError);

            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosConfigurables(
                    objUse.SCodigoEmp, txtMoneda.Text, txtTipoPersona.Text, txtProducto.Text, txtCodigoTRX.Text,
                    txtConceptoTRX.Text, out sError);

            lblEfectivo.Style.Add("display", "none");
            txtEfectivo.Style.Add("display", "none");

            //**comentar cuando no existe configurado el valor de la transaccion.
            txtEfectivo.Text = dt.Tables[0].Rows[0]["VALOR_TRANSA"].ToString();
            txtEfectivoAux.Text = dt.Tables[0].Rows[0]["VALOR_TRANSA"].ToString();
            lblMensajeAperturaCaja.Text = null;

            if (ss.Length > 0)
            {
                lblMensajeAperturaCaja.Text = ss;
                OKMessageBox2.ShowMessage(ss, "Mensaje");
                //Page.ClientScript.RegisterStartupScript(this.GetType(), "clientscript", "document.getElementById('DivEfectivo').style.visibility = 'hidden';document.getElementById('DivCheques').style.visibility = 'hidden';alert('" + ss + "')", true);
            }
            LinkButton1.Style.Add("display", "none");
            lblBanco.Style.Add("display", "none");
            cmbBancos.Style.Add("display", "none");
            lblCheque.Style.Add("display", "none");
            txtCheques.Style.Add("display", "none");
            LinkButton2.Style.Add("display", "none");
            lblObservaciones.Style.Add("display", "none");
            txtObservacion.Style.Add("display", "none");
            txtEfectivo.Attributes.Add("readonly", "readonly");
            txtCheques.Style.Add("readonly", "readonly");
            Panel4_1.Enabled = false;

            txtCuenta.Focus();
            if (ss.Length > 0)
                return;

            for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
            {
                if (dt.Tables[0].Rows[i]["CODIGO_CAMPO"].ToString().Equals("1"))
                {
                    lblEfectivo.Style.Add("display", "");
                    txtEfectivo.Style.Add("display", "");

                    CargarBilletes();
                    TotalTotal.Text = null;


                    if (dt.Tables[0].Rows[i]["DESGLOSE"].ToString().Equals("S"))
                    {
                        txtEfectivo.Attributes.Add("readonly", "readonly");
                        LinkButton1.Style.Add("display", "");
                        // CargarBilletes();

                        //*****comentar cuando no exite configurado el valor de la transaccion.
                        if (dt.Tables[0].Rows[0]["VALOR_TRANSA"].ToString().Length != 0)
                        {
                            string sNumEntero, sDecimal = "0";
                            sNumEntero = Convert.ToString(Math.Truncate(Convert.ToDecimal(txtEfectivo.Text)));
                            sDecimal = Convert.ToDecimal(Convert.ToDecimal(txtEfectivo.Text) - Convert.ToDecimal(sNumEntero)).ToString();
                            sDecimal = Convert.ToDecimal(Math.Truncate(Convert.ToDecimal(sDecimal) * 100)).ToString();

                            for (int j = 0; j < grdBilletes.Rows.Count; j++)
                            {
                                if (((TextBox)grdBilletes.Rows[j].FindControl("txtCodigo")).Text == "6")
                                {
                                    ((TextBox)grdBilletes.Rows[j].FindControl("txtCantidad")).Text = sNumEntero;
                                    ((TextBox)grdBilletes.Rows[j].FindControl("txtTotal")).Text = sNumEntero;
                                }

                                if (Convert.ToDecimal(sDecimal) != 0)
                                {
                                    if (((TextBox)grdBilletes.Rows[j].FindControl("txtCodigo")).Text == "12")
                                    {
                                        ((TextBox)grdBilletes.Rows[j].FindControl("txtCantidad")).Text = sDecimal;
                                        ((TextBox)grdBilletes.Rows[j].FindControl("txtTotal")).Text = Convert.ToDecimal(Convert.ToDecimal(((TextBox)grdBilletes.Rows[j].FindControl("TextBox1")).Text) * Convert.ToDecimal(sDecimal)).ToString();
                                    }
                                }
                            }
                            TotalTotal.Text = dt.Tables[0].Rows[0]["VALOR_TRANSA"].ToString();
                        }
                    }
                    else
                        txtEfectivo.Attributes.Remove("readonly");
                    if (dt.Tables[0].Rows[i]["ID_TRANSA"].ToString().Equals("14"))
                    {
                        lblBanco.Style.Add("display", "");
                        cmbBancos.Style.Add("display", "");
                        DataSet dt1 = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosCuentasBancos(
                                    ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
                        cmbBancos.DataTextField = "descripcion";
                        cmbBancos.DataValueField = "cue_codigo";
                        cmbBancos.DataSource = dt1.Tables[0];
                        cmbBancos.DataBind();
                        //cmbBancos.Enabled = false;                   

                    }
                }
                if (dt.Tables[0].Rows[i]["CODIGO_CAMPO"].ToString().Equals("2"))
                {
                    if (dt.Tables[0].Rows[i]["DESGLOSE"].ToString().Equals("S"))
                    {
                        lblCheque.Style.Add("display", "");
                        txtCheques.Style.Add("display", "");
                        LinkButton2.Style.Add("display", "");
                        CargarCheques();
                    }
                }
                if (dt.Tables[0].Rows[i]["CODIGO_CAMPO"].ToString().Equals("3"))
                {
                    if (dt.Tables[0].Rows[i]["DESGLOSE"].ToString().Equals("S"))
                    {
                        lblObservaciones.Style.Add("display", "");
                        txtObservacion.Style.Add("display", "");
                    }
                }
            }
            nomensajes();
            fcuenta.Visible = true;

            Panel4_1.Enabled = true;

            #region TRANSACCION SPI
            if ((txtProducto.Text == "1" && txtCodigoTRX.Text == "3" && txtConceptoTRX.Text == "27") || (txtProducto.Text == "1" && txtCodigoTRX.Text == "4" && txtConceptoTRX.Text == "133"))
            {
                PnOrdenanteSPI.Visible = true;
                if (txtProducto.Text == "1" && txtCodigoTRX.Text == "3" && txtConceptoTRX.Text == "27")
                {
                    lblNombreBeneficiarioOrdenante.Text = "Nombre Ordenante :";
                    lblCtaBeneficiarioOrdenante.Text = "Cuenta Ordenante :";
                    lblEtiBanCentral.Visible = false;
                    lblInstitucion.Visible = false;
                    txtCodInstitucion.Visible = true;
                    ddlInstitucion.Visible = true;
                    btnBuscaIns.Visible = true;
                    ddlTipInsFinan.Enabled = true;
                }
                else
                {
                    lblNombreBeneficiarioOrdenante.Text = "Nombre Beneficiario :";
                    lblCtaBeneficiarioOrdenante.Text = "Cuenta Beneficiario :";


                    ddlTipInsFinan.SelectedValue = "1";  // banco central
                    ddlTipInsFinan_SelectedIndexChanged(null, null);
                    lblEtiBanCentral.Visible = true;
                    lblInstitucion.Visible = true;
                    //ddlInstitucion.SelectedValue = "1820017";
                    //ddlInstitucion_SelectedIndexChanged(null, null);
                    txtCodInstitucion.Visible = false;
                    ddlInstitucion.Visible = false;
                    btnBuscaIns.Visible = false;
                    ddlTipInsFinan.Enabled = false;

                }
            }
            else
            {
                PnOrdenanteSPI.Visible = false;
            }
            #endregion
        }
        catch
        {
            lblConceptoTRX.Text = "No Existe el Codigo de Transaccion";
            validar();
            txtConceptoTRX.Focus();
            fcuenta.Visible = false;
            //Page.ClientScript.RegisterStartupScript(this.GetType(), "clientscript", "document.getElementById('DivEfectivo').style.visibility = 'hidden';document.getElementById('DivCheques').style.visibility = 'hidden';alert('No Existe el Codigo de Transaccion')", true);
        }
    }
    protected void cmbConceptoTRX_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sEligeCuentaContable, sMensajeError, sEtiqueta;

        txtConceptoTRX.Text = cmbConceptoTRX.SelectedValue.ToString();
        txtConceptoTRX_TextChanged(null, null);

        ValidaSerieBilletes(txtMoneda.Text, txtProducto.Text, txtCodigoTRX.Text, txtConceptoTRX.Text, out sMensajeError, out sEtiqueta);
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

        txtCuentaContable.Text = null;
        lblNombreCuentaContable.Text = null;

        Button5.Enabled = true;

        ValidaCuentaContable(out sEligeCuentaContable, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            if (sEligeCuentaContable == "S")
                divCuentaContable.Visible = true;
            else
                divCuentaContable.Visible = false;
        }
        else
        {
            Button5.Enabled = false;

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox2.ShowMessage(sMensajeAUDI, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
        if (((txtProducto.Text == "1" && txtCodigoTRX.Text == "3") && (txtConceptoTRX.Text == "27")) || ((txtProducto.Text == "1" && txtCodigoTRX.Text == "4") && (txtConceptoTRX.Text == "133")))
        {
            PnOrdenanteSPI.Visible = true;
            if (txtProducto.Text == "1" && txtCodigoTRX.Text == "3" && txtConceptoTRX.Text == "27")
            {
                lblNombreBeneficiarioOrdenante.Text = "Nombre Ordenante :";
                lblCtaBeneficiarioOrdenante.Text = "Cuenta Ordenante :";
                lblEtiBanCentral.Visible = false;
                lblInstitucion.Visible = false;
                txtCodInstitucion.Visible = true;
                ddlInstitucion.Visible = true;
                btnBuscaIns.Visible = true;
                ddlTipInsFinan.Enabled = true;
            }
            else
            {
                lblNombreBeneficiarioOrdenante.Text = "Nombre Beneficiario :";
                lblCtaBeneficiarioOrdenante.Text = "Cuenta Beneficiario :";

                ddlTipInsFinan.SelectedValue = "1";  // banco central
                ddlTipInsFinan_SelectedIndexChanged(null, null);
                //ddlInstitucion.SelectedValue = "1820017";
                //ddlInstitucion_SelectedIndexChanged(null, null);
                lblEtiBanCentral.Visible = true;
                lblInstitucion.Visible = true;
                txtCodInstitucion.Visible = false;
                ddlInstitucion.Visible = false;
                btnBuscaIns.Visible = false;
                ddlTipInsFinan.Enabled = false;
            }
        }
        else
        {
            PnOrdenanteSPI.Visible = false;
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        #region Validar formulario Actualizacion de datos 

        //string sEstaActualizaForm = "";

        //dt2 = (new clsInformacion(objGen)).Cargar_Cuenta_Socio(txtProducto.Text, txtMoneda.Text, txtTipoPersona.Text, objUse.SCodigoEmp, txtCuenta.Text, out sMensajeria, out sPv_Error, out sError);

        //if (sPv_Error.Trim().Length > 0)
        //{
        //    OKMessageBox2.ShowMessage(sPv_Error);
        //    btnNuevo_Click(null, null);
        //    return;
        //}

        //if ((cmbProducto.SelectedValue == "1" & cmbCodigoTRX.SelectedValue == "2") || (cmbProducto.SelectedValue == "1" & cmbCodigoTRX.SelectedValue == "4" & cmbConceptoTRX.SelectedValue == "11"))
        //{
        //    ValidaActualizacionFormulario(dt2.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString(), out sEstaActualizaForm);
        //    ValidaActualizacionCampos(dt2.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString(), out sMensajeActDat);

        //    if (Convert.ToDecimal(sEstaActualizaForm) > 0 || sMensajeActDat.Length > 0)
        //    {
        //        OKMessageBox2.ShowMessage(" LA PERSONA DEBE ACTUALIZAR SU INFORMACIÓN. " + "<br>" + sMensajeActDat.Replace("||", "<br>")) ;
        //        btnNuevo_Click(null, null);
        //        return;
        //    }


        //}


        #endregion

        try
        {
            //----------------
            chkMostrarImagenes.Checked = false;
            grdImagenes.DataSource = null;
            grdFirmantes.DataSource = null;
            CargarBilletes();
            CargarCheques();
            txtNombreCuenta.Text = "";
            txtNombreSocio.Text = "";
            txtSaldoDisp.Text = "";
            txtSaldoTot.Text = "";
            txtCodigo_Socio.Text = "";
            txtNumID.Text = "";
            txtNumLibreta.Text = "";
            txtNumComprobante.Text = "";
            txtCuentaOrdenante.Text = "";
            txtNombreBeneficiarioOrdenante.Text = "";
            try
            {
                if (Convert.ToDecimal(txtEfectivo.Text) <= 0)
                    txtEfectivo.Text = "";
            }
            catch (Exception ex)
            {
                txtEfectivo.Text = "";
            }
            txtValorEntregado.Text = "";
            lblCambio.Text = "";
            txtNombreRealizaTransa.Text = "";
            txtCedulaPersonaRealzaTransa.Text = "";
            try
            {
                cmbBancos.SelectedIndex = 0;
            }
            catch { }
            txtCheques.Text = "";
            txtObservacion.Text = "";
            txtTotalEfectivoCheques.Text = "";
            txtTotalCheques.Text = "";
            TotalTotal.Text = "";
            //-------------



            txtNombreRepresentante.Text = "";

            if (txtCuenta.Text.Trim().Length == 0)
            {
                txtCuenta.Text = "";
                txtNombreCuenta.Text = "Cuenta no Existe";
                txtSaldoDisp.Text = "";
                txtSaldoTot.Text = "";
                txtCodigo_Socio.Text = "";
                txtNumID.Text = "";
                txtNumLibreta.Text = "";
                txtNombreSocio.Text = "";
                Panel4.Style.Add("display", "none");
                Panel4_1.Style.Add("display", "none");

                grdFirmantes.DataSource = null;
                grdFirmantes.DataBind();
                modo.Text = "n";
                return;

            }

            r2d2 r = new r2d2();
            string sMensajeria, sPv_Error, sMensajesSocio = "";
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt1 = (new clsInformacion(objGen)).
                        Cargar_Cuenta_Socio(txtProducto.Text, txtMoneda.Text, txtTipoPersona.Text, objUse.SCodigoEmp, txtCuenta.Text, out sMensajeria, out sPv_Error, out sError);
            if (sMensajeria.Trim().Length > 0)
                sMensajesSocio = sMensajeria;
            if (sPv_Error.Trim().Length > 0)
            {
                OKMessageBox2.ShowMessage(sPv_Error);
                btnNuevo_Click(null, null);
                return;
            }

            string sNombreRepresentante = "";

            txtNombreCuenta.Text = dt1.Tables[0].Rows[0]["CUEN_NOMBRE"].ToString();
            txtNombreSocio.Text = dt1.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString();

            //se comenta por requerimmiento
            //txtNombreRealizaTransa.Text = dt1.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString();
            //txtCedulaPersonaRealzaTransa.Text = dt1.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();

            sNombreRepresentante = dt1.Tables[0].Rows[0]["APELLIDOS_REPRESENTANTE"].ToString() + " " +
                                         dt1.Tables[0].Rows[0]["NOMBRES_REPRESENTANTE"].ToString();

            if (sNombreRepresentante.Length > 5)
            {
                divRepresentante.Visible = true;
                txtNombreRepresentante.Text = sNombreRepresentante;
            }
            else
            {
                divRepresentante.Visible = false;
            }

            txtSaldoDisp.Text = r.solo(dt1.Tables[0].Rows[0]["CUEN_SALDO_DISP"].ToString(), ".");
            txtSaldoTot.Text = r.solo(dt1.Tables[0].Rows[0]["CUEN_SALDO_TOTAL"].ToString(), ".");
            txtCodigo_Socio.Text = dt1.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString();
            txtNumID.Text = dt1.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
            txtNumLibreta.Text = dt1.Tables[0].Rows[0]["CUEN_NUMERO_LIBRETA"].ToString();
            txtTipoFirmantes.Text = dt1.Tables[0].Rows[0]["TIPO_FIRMANTE"].ToString();
            lblCodigoCanal.Text = dt1.Tables[0].Rows[0]["CANAL"].ToString();
            lblCanal.Text = dt1.Tables[0].Rows[0]["DESCRIPCION_CANAL"].ToString();
            lblEmail.Text = dt1.Tables[0].Rows[0]["EMAIL"].ToString();
            lblNumeroCelular.Text = dt1.Tables[0].Rows[0]["numero_celular"].ToString();

            if (dt1.Tables[0].Rows[0]["CANAL"].ToString() == "T")
                divCanal.Attributes.Add("style", "background-color: #b6f75d");
            else
                divCanal.Attributes.Add("style", "background-color:#f7e55d");
            try
            {
                lblTieneVulnerabilidad.Text = dt1.Tables[0].Rows[0]["TIENE_VULNERABILIDAD"].ToString();

                ///validacion para depositos en ctas de certificados
                if (txtProducto.Text.Trim() == "2" && txtCodigoTRX.Text.Trim() == "1")
                {
                    lblValorTransa.Text = dt1.Tables[0].Rows[0]["VALOR_TRANSA"].ToString();

                    if (Convert.ToDecimal(dt1.Tables[0].Rows[0]["VALOR_TRANSA"].ToString()) != 0)
                    {
                        ///Validacion persona vulnerable deposito en cuenta de certificados.
                        ///
                        //if (Convert.ToDecimal(txtEfectivoAux.Text) != 0)
                        //{

                        string sNumEntero, sDecimal = "0";
                        sNumEntero = Convert.ToString(Math.Truncate(Convert.ToDecimal(dt1.Tables[0].Rows[0]["VALOR_TRANSA"].ToString())));
                        sDecimal = Convert.ToDecimal(Convert.ToDecimal(dt1.Tables[0].Rows[0]["VALOR_TRANSA"].ToString()) - Convert.ToDecimal(sNumEntero)).ToString();
                        sDecimal = Convert.ToDecimal(Math.Truncate(Convert.ToDecimal(sDecimal) * 100)).ToString();

                        for (int j = 0; j < grdBilletes.Rows.Count; j++)
                        {
                            if (((TextBox)grdBilletes.Rows[j].FindControl("txtCodigo")).Text == "6")
                            {
                                ((TextBox)grdBilletes.Rows[j].FindControl("txtCantidad")).Text = sNumEntero;
                                ((TextBox)grdBilletes.Rows[j].FindControl("txtTotal")).Text = sNumEntero;
                            }
                        }
                        TotalTotal.Text = Convert.ToDecimal(dt1.Tables[0].Rows[0]["VALOR_TRANSA"].ToString()).ToString();
                        txtEfectivo.Text = TotalTotal.Text;
                        txtTotalEfectivoCheques.Text = TotalTotal.Text;
                        //}
                    }
                    else
                    {
                        ///Validacion persona no vulnerable deposito en cuenta de certificados.
                        ///
                        if (Convert.ToDecimal(txtEfectivoAux.Text) != 0)
                        {
                            string sNumEntero, sDecimal = "0";
                            sNumEntero = Convert.ToString(Math.Truncate(Convert.ToDecimal(txtEfectivoAux.Text)));
                            sDecimal = Convert.ToDecimal(Convert.ToDecimal(txtEfectivoAux.Text) - Convert.ToDecimal(sNumEntero)).ToString();
                            sDecimal = Convert.ToDecimal(Math.Truncate(Convert.ToDecimal(sDecimal) * 100)).ToString();

                            for (int j = 0; j < grdBilletes.Rows.Count; j++)
                            {
                                if (((TextBox)grdBilletes.Rows[j].FindControl("txtCodigo")).Text == "6")
                                {
                                    ((TextBox)grdBilletes.Rows[j].FindControl("txtCantidad")).Text = sNumEntero;
                                    ((TextBox)grdBilletes.Rows[j].FindControl("txtTotal")).Text = sNumEntero;
                                }

                                if (Convert.ToDecimal(sDecimal) != 0)
                                {
                                    if (((TextBox)grdBilletes.Rows[j].FindControl("txtCodigo")).Text == "12")
                                    {
                                        ((TextBox)grdBilletes.Rows[j].FindControl("txtCantidad")).Text = sDecimal;
                                        ((TextBox)grdBilletes.Rows[j].FindControl("txtTotal")).Text = Convert.ToDecimal(Convert.ToDecimal(((TextBox)grdBilletes.Rows[j].FindControl("TextBox1")).Text) * Convert.ToDecimal(sDecimal)).ToString();
                                    }
                                }
                            }
                            TotalTotal.Text = Convert.ToDecimal(txtEfectivoAux.Text).ToString("##,##0.00");
                            txtEfectivo.Text = TotalTotal.Text;
                            txtTotalEfectivoCheques.Text = TotalTotal.Text;
                        }
                    }

                }
            }
            catch { }
            grdFirmantes.DataSource = dt1.Tables[1];
            Session.Add("firmantes", dt1.Tables[1]);
            grdFirmantes.DataBind();

            ImgFirma.ImageUrl = null;
            ImgFoto.ImageUrl = null;

            try
            {
                string idArchivo = dt1.Tables[0].Rows[0]["foto_firma"].ToString();
                string authToken = ((objUsario)Session["usuarios"]).AuthTokenMicros;
                var respDoc = clsApiDocumentologia.ObtenerArchivo(authToken, idArchivo);
                if (respDoc.codigo == -1)
                {
                    OKMessageBox1.ShowMessage(respDoc.mensaje, "Mensaje Vimacoop V4");
                    return;
                }

                Byte[] bytes = respDoc.resultado;

                string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                ImgFirma.ImageUrl = "data:image/png;base64," + base64String;
            }
            catch (Exception ex)
            {
                //OKMessageBox2.ShowMessage("No existe la foto de la firma...");
            }

            try
            {
                string idArchivo = dt1.Tables[0].Rows[0]["foto_socio"].ToString();
                string authToken = ((objUsario)Session["usuarios"]).AuthTokenMicros;
                var respDoc = clsApiDocumentologia.ObtenerArchivo(authToken, idArchivo);
                if (respDoc.codigo == -1)
                {
                    OKMessageBox1.ShowMessage(respDoc.mensaje, "Mensaje Vimacoop V4");
                    return;
                }

                Byte[] bytes = respDoc.resultado;
                string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                ImgFoto.ImageUrl = "data:image/png;base64," + base64String;
            }
            catch (Exception ex)
            {
                //OKMessageBox2.ShowMessage("No existe la foto del socio...");
            }

            #region Imagenes Representante menor de edad
            ImgFirmaRep.ImageUrl = null;
            ImgFotoRep.ImageUrl = null;

            try
            {
                string idArchivo = dt1.Tables[0].Rows[0]["firma_socio_rep"].ToString();
                string authToken = ((objUsario)Session["usuarios"]).AuthTokenMicros;
                var respDoc = clsApiDocumentologia.ObtenerArchivo(authToken, idArchivo);
                if (respDoc.codigo == -1)
                {
                    OKMessageBox1.ShowMessage(respDoc.mensaje, "Mensaje Vimacoop V4");
                    return;
                }

                Byte[] bytes = respDoc.resultado;
                string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                ImgFirmaRep.ImageUrl = "data:image/png;base64," + base64String;
            }
            catch (Exception ex)
            {
                //OKMessageBox2.ShowMessage("No existe la foto de la firma...");
            }

            try
            {
                string idArchivo = dt1.Tables[0].Rows[0]["foto_socio_rep"].ToString();
                string authToken = ((objUsario)Session["usuarios"]).AuthTokenMicros;
                var respDoc = clsApiDocumentologia.ObtenerArchivo(authToken, idArchivo);
                if (respDoc.codigo == -1)
                {
                    OKMessageBox1.ShowMessage(respDoc.mensaje, "Mensaje Vimacoop V4");
                    return;
                }

                Byte[] bytes = respDoc.resultado;
                string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                ImgFotoRep.ImageUrl = "data:image/png;base64," + base64String;
            }
            catch (Exception ex)
            {
                //OKMessageBox2.ShowMessage("No existe la foto del socio...");
            }

            #endregion

            if (chkMostrarImagenes.Checked)
            {
                DataSet dt = (new clsInformacion(objGen)).CargarDatosSql("select t.identificacion num_id,'" + txtNombreSocio.Text + "' nombres_firmante from imagenes.FOTOS_FIRMAS_SOCIOS t where t.identificacion='" + txtNumID.Text + "'", out sError);
                grdImagenes.DataSource = dt.Tables[0];
                grdImagenes.DataBind();
            }
            Panel4.Style.Add("display", "");
            Panel4_1.Style.Add("display", "");
            txtNumComprobante.Focus();

            string sMensaje, sMensajeError, sEtiqueta;

            ValidaSocioDirecciones(((objUsario)Session["usuarios"]).SCodigoEmp, txtCodigo_Socio.Text, txtCuenta.Text,
                                   ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodSuc, "CAJA",
                                   ((objUsario)Session["usuarios"]).SCodigoUser, out sMensaje, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (sMensaje.Length != 0)
                    sMensajesSocio = sMensajesSocio + "<br>" + sMensaje;
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox2.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            if (sMensajesSocio.Length != 0)
                OKMessageBox2.ShowMessage(sMensajesSocio);




        }
        catch
        {
            txtCuenta.Text = "";
            if (sError.Trim().Length == 0)
                txtNombreCuenta.Text = "Cuenta no Existe";
            else
                txtNombreCuenta.Text = sError;
            txtSaldoDisp.Text = "";
            txtSaldoTot.Text = "";
            txtCodigo_Socio.Text = "";
            txtNumID.Text = "";
            txtNumLibreta.Text = "";
            txtNombreSocio.Text = "";
            txtCuenta.Focus();
            Panel4.Style.Add("display", "none");
            Panel4_1.Style.Add("display", "none");
            txtCuentaOrdenante.Text = "";
            txtNombreBeneficiarioOrdenante.Text = "";
            //Page.ClientScript.RegisterStartupScript(this.GetType(), "clientscript", "document.getElementById('DivEfectivo').style.visibility = 'hidden';document.getElementById('DivCheques').style.visibility = 'hidden';alert('Cuenta no Existe')", true);
        }
    }
    protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
    {
        if (chkMostrarImagenes.Checked)
        {
            if (CheckBox1.Checked)
            {
                grdImagenes.DataSource = (DataTable)Session["firmantes"];
                grdImagenes.DataBind();
            }
            else
            {
                DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select t.identificacion num_id,'" + txtNombreSocio.Text + "' nombres_firmante from imagenes.FOTOS_FIRMAS_SOCIOS t where t.identificacion='" + txtNumID.Text + "'", out sError);
                grdImagenes.DataSource = dt.Tables[0];
                grdImagenes.DataBind();
            }
        }
    }
    protected void btnOkay_Click(object sender, EventArgs e)
    {
        ClientScript.RegisterStartupScript(this.GetType(), "onload", "onSuccess();", true);
    }
    public void CargarBilletes()
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet dt1 = (new clsInformacion(objGen)).
                    CargarDatosEfectivo(objUse.SCodigoEmp, txtMoneda.Text, out sError);
        grdBilletes.DataSource = dt1.Tables[0];
        grdBilletes.Visible = true;
        grdBilletes.DataBind();
    }
    public void CargarCheques()
    {


        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet dt2 = (new clsInformacion(objGen)).CargarDatosCheques(objUse.SCodigoEmp, out sError);
        ViewState["cheques"] = dt2;
        SetInitialRow();
    }
    public void NuevaTransaccion()
    {
        if (lblConcep.Text != "S")
        {
            //ibGuarda.Visible = true;
            txtNumTransaccion.Text = "";
            cmbMoneda.SelectedIndex = 0;
            cmbMoneda_SelectedIndexChanged(null, null);
            cmbTipoPersona.SelectedIndex = 0;
            cmbTipoPersona_SelectedIndexChanged(null, null);

            //cmbProducto.SelectedIndex = 0;
            //cmbProducto_SelectedIndexChanged(null, null);

            //cmbCodigoTRX.SelectedIndex = 0;
            //cmbCodigoTRX_SelectedIndexChanged(null, null);

            //cmbConceptoTRX.SelectedIndex = 0;
            //cmbConceptoTRX_SelectedIndexChanged(null, null);

            chkMostrarImagenes.Checked = false;
            grdImagenes.DataSource = null;
            grdFirmantes.DataSource = null;
            CargarBilletes();
            CargarCheques();
            txtCuenta.Text = "";
            txtNombreCuenta.Text = "";
            txtNombreSocio.Text = "";
            txtSaldoDisp.Text = "";
            txtSaldoTot.Text = "";
            txtCodigo_Socio.Text = "";
            txtNumID.Text = "";
            txtNumLibreta.Text = "";
            txtNumComprobante.Text = "";
            txtEfectivo.Text = "";
            txtValorEntregado.Text = "";
            lblCambio.Text = "";
            txtNombreRealizaTransa.Text = "";
            txtCedulaPersonaRealzaTransa.Text = "";
            txtCuentaOrdenante.Text = "";
            txtNombreBeneficiarioOrdenante.Text = "";
            try
            {
                cmbBancos.SelectedIndex = 0;
            }
            catch { }
            txtCheques.Text = "";
            txtObservacion.Text = "";
            txtTotalEfectivoCheques.Text = "";
            txtTotalCheques.Text = "";
            TotalTotal.Text = "";
            Panel3.Style.Add("display", "none");
            Panel4.Style.Add("display", "none");
            Panel4_1.Style.Add("display", "none");

            //cmdImprimirTrans.Style.Add("display", "none");
            btnImprimir.Enabled = false;
            //ibGuarda.Visible = true;
            txtMoneda.Focus();
            modo.Text = "n";
            lblInforma.Text = "";
            btnImpLicitud.Visible = false;
            divImpLicitud.Visible = false;
            cmbProducto_SelectedIndexChanged(null, null);
            Button5.Enabled = true;

            DataTable dtDetalle = (DataTable)ViewState["serie"];
            dtDetalle.Clear();
            ViewState["serie"] = dtDetalle;
            grdSeries.DataSource = dtDetalle;
            grdSeries.DataBind();

            DataTable dtDetalle50 = (DataTable)ViewState["serie50"];
            dtDetalle50.Clear();
            ViewState["serie50"] = dtDetalle50;
            grdSeries50.DataSource = dtDetalle50;
            grdSeries50.DataBind();

            ImgFirma.ImageUrl = null;
            ImgFoto.ImageUrl = null;
            txtNumeroAutorizacion.Text = null;
            pnlInfoProductos.Enabled = true;

            //----
            Panel2_2.Enabled = true;
            Panel2_1.Enabled = true;
            Button5.Enabled = true;
            pnlAutorizacion.Enabled = true;

            btnRegistrarBilletes.Enabled = true;
            btnDocumentos.Enabled = true;
            btnRegistroCivil.Enabled = true;
            LinkButton1.Attributes.Add("style", "visibility:visible");
            LinkButton2.Attributes.Add("style", "visibility:visible");
            lblCodigoCanal.Text = "";
            lblCanal.Text = "";
            divCanal.Attributes.Add("style", "background-color: #ffffff");
            lblCodigoRegistroAD.Text = "";
            lblMensajeBilletesAD.Text = "";
        }
        else
        {
            Button5.Enabled = false;
        }

    }

    public void VerificarCampania(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sCodigoCampania, sPv_Error;

        try
        {
            DataSet dt = (new clsMantenimiento((objGeneral)Session["servidor"])).VerificaCampania(out sCodigoCampania, out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length == 0)
                {
                    lblCodigoCampania.Text = sCodigoCampania;
                }
                else
                {
                    sEtiqueta = "MENSAJE BD : VERIFICA CAMPANIA";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : VERIFICA CAMPANIA";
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

            sEtiqueta = "Exception : VERIFICA CAMPANIA";
            sMensajeError = "Ha ocurrido un error al momento de verficar la campaña..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    public void VerificarCampaniaCondiciones(string sCodigoCampania, string sCodigoMovimiento, string sValidaCondiciones, out string sExisteBoletos, out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        sExisteBoletos = "";

        ds = null;
        string sPv_Error;

        try
        {
            ds = (new clsMantenimiento((objGeneral)Session["servidor"])).VerificaCampaniaCodiciones(sCodigoCampania, sCodigoMovimiento, sValidaCondiciones, out sExisteBoletos, out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : VERIFICA CAMPANIA";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : VERIFICA CAMPANIA";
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

            sEtiqueta = "Exception : VERIFICA CAMPAÑA";
            sMensajeError = "Ha ocurrido un error al momento de verficar la campaña..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    public void VerificarSemillas(string sCodigoSocio, string sCodigoMovimiento, string sCodigoProducto, out string sValidaEntrega, out string sMensajeError, out string sEtiqueta)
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
                    sEtiqueta = "MENSAJE BD : VERIFICA SOBRE/SEMILLA";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : VERIFICA SOBRE/SEMILLA";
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

            sEtiqueta = "Exception : VERIFICA SOBRE/SEMILLA";
            sMensajeError = "Ha ocurrido un error al momento de verficar la validación de los sobre/semilla..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void cmdGrabar_Click(object sender, EventArgs e)
    {


    }
    protected void cmdNuevaTransaccion_Click(object sender, EventArgs e)
    {
        NuevaTransaccion();
    }
    protected void cmdBuscaTransa_Click(object sender, EventArgs e)
    {

    }
    protected void grdBusqueda_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        btnImprimir.Enabled = false;
        if (e.CommandName == "salir")
        {
            try
            {
                r2d2 r = new r2d2();

                int rowNum = int.Parse(e.CommandArgument.ToString());
                string sCodigo = ((TextBox)grdBusqueda.Rows[rowNum].FindControl("txtCodigoMovimientoB")).Text;
                DataSet dt = (new clsTransaccion((objGeneral)Session["servidor"])).CargarP_BUSCA_TRANSACCIONES_TN(
                       ((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text, txtProducto.Text, txtCuenta.Text,
                       sCodigo, out sError);
                txtNumTransaccion.Text = dt.Tables[0].Rows[0]["codigo_movimiento"].ToString();
                txtMoneda.Text = dt.Tables[0].Rows[0]["codigo_moneda"].ToString();
                txtMoneda_TextChanged(null, null);
                txtTipoPersona.Text = dt.Tables[0].Rows[0]["codigo_tipo_cli"].ToString();
                txtTipoPersona_TextChanged(null, null);
                txtProducto.Text = dt.Tables[0].Rows[0]["codigo_producto"].ToString();
                txtProducto_TextChanged(null, null);
                txtCodigoTRX.Text = dt.Tables[0].Rows[0]["codigo_transaccion"].ToString();
                txtCodigoTRX_TextChanged(null, null);
                txtConceptoTRX.Text = dt.Tables[0].Rows[0]["codigo_concepto"].ToString();
                txtConceptoTRX_TextChanged(null, null);
                txtCuenta.Text = dt.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString();
                txtNombreCuenta.Text = dt.Tables[0].Rows[0]["cuen_nombre"].ToString();
                txtNombreSocio.Text = dt.Tables[0].Rows[0]["nombres_socio"].ToString();
                txtSaldoDisp.Text = r.solo(dt.Tables[0].Rows[0]["cuen_saldo_disp"].ToString(), "."); ;
                txtSaldoTot.Text = r.solo(dt.Tables[0].Rows[0]["cuen_saldo_total"].ToString(), "."); ;
                txtCodigo_Socio.Text = dt.Tables[0].Rows[0]["codigo_socio"].ToString();
                txtNumID.Text = dt.Tables[0].Rows[0]["mcli_numero_id"].ToString();
                txtNumLibreta.Text = dt.Tables[0].Rows[0]["cuen_numero_libreta"].ToString();
                txtNumComprobante.Text = dt.Tables[0].Rows[0]["movi_numero_comprob"].ToString();
                txtEfectivo.Text = r.solo(dt.Tables[0].Rows[0]["movi_total_efec"].ToString(), "."); ;
                txtCheques.Text = r.solo(dt.Tables[0].Rows[0]["movi_total_cheq"].ToString(), "."); ;
                txtObservacion.Text = dt.Tables[0].Rows[0]["movi_observac"].ToString();
                txtTotalEfectivoCheques.Text = r.solo(dt.Tables[0].Rows[0]["movi_total_transa"].ToString(), "."); ;
                cmbBancos.SelectedValue = dt.Tables[0].Rows[0]["cue_codigo_banco"].ToString();
                txtFecha.Text = dt.Tables[0].Rows[0]["movi_fecha_transa"].ToString();//System.DateTime.Today.ToString();
                Panel3.Style.Add("display", "none");

                if (dt.Tables[0].Rows[0]["existe_semilla"].ToString() == "1")
                    lblSemillas.Text = "A";
                else
                    lblSemillas.Text = "";

                dsTransacciones.dtSeriesBilletesDataTable dtSerie = new dsTransacciones.dtSeriesBilletesDataTable();
                dtSerie.Merge(dt.Tables[1], true, MissingSchemaAction.Ignore);
                ViewState.Add("serie", dtSerie);
                //grdSeries.DataSource = dtSerie;
                //grdSeries.DataBind();

                DataTable dtDetalle = (DataTable)ViewState["serie"];
                dtDetalle.Clear();

                DataTable dtDetalle50 = (DataTable)ViewState["serie50"];
                dtDetalle50.Clear();
                int icant100 = 0; int icant50 = 0;
                for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
                {
                    if (dt.Tables[1].Rows[i]["CODIGO_DESGLOSE"].ToString() == "1") // 1 billtes de 100
                    {
                        dtDetalle.Rows.Add("1",//**codigo_desglose
                                           "BILLETES",//***denominacion
                                           "100",//***valor
                                           dt.Tables[1].Rows[i]["NUMERO_SERIE_BILLETES"].ToString()//***serie_billete
                                            );
                        icant100++;
                    }
                    if (dt.Tables[1].Rows[i]["CODIGO_DESGLOSE"].ToString() == "2") // 1 billtes de 100
                    {

                        dtDetalle50.Rows.Add("2",//**codigo_desglose
                                           "BILLETES",//***denominacion
                                           "50",//***valor
                                           dt.Tables[1].Rows[i]["NUMERO_SERIE_BILLETES"].ToString()//***serie_billete
                                            );
                        icant50++;
                    }

                }
                txtNumeroBilletes100.Text = icant100.ToString();
                ViewState["serie"] = dtDetalle;
                grdSeries.DataSource = dtDetalle;
                grdSeries.DataBind();
                grdSeries.Enabled = false;
                txtNumeroBilletes100.Enabled = false;

                txtNumeroBilletes50.Text = icant50.ToString();
                ViewState["serie50"] = dtDetalle50;
                grdSeries50.DataSource = dtDetalle50;
                grdSeries50.DataBind();
                grdSeries50.Enabled = false;
                txtNumeroBilletes50.Enabled = false;


                if (dt.Tables[2].Rows.Count != 0)
                {
                    txtCedulaPersonaRealzaTransa.Text = dt.Tables[2].Rows[0]["CEDULA_REALIZA_TRANSA"].ToString();
                    txtNombreRealizaTransa.Text = dt.Tables[2].Rows[0]["NOMBRE_REALIZA_TRANSA"].ToString();
                }
                else
                {
                    txtCedulaPersonaRealzaTransa.Text = "";
                    txtNombreRealizaTransa.Text = "";
                }


                for (int i = 0; i < dt.Tables[3].Rows.Count; i++)
                {
                    for (int j = 0; j < 12; j++)
                    {
                        if (((TextBox)grdBilletes.Rows[j].FindControl("txtCodigo")).Text == dt.Tables[3].Rows[i]["CODIGO_DESGLOSE"].ToString())
                        {
                            ((TextBox)grdBilletes.Rows[j].FindControl("txtCantidad")).Text = dt.Tables[3].Rows[i]["EFEC_CANTIDAD"].ToString();
                        }
                    }
                }


                for (int k = 0; k < dt.Tables[4].Rows.Count; k++)
                {
                    ((DropDownList)grdCheques.Rows[k].FindControl("cmbPE")).SelectedValue = dt.Tables[4].Rows[k]["PECH_CODIGO"].ToString();
                    ((DropDownList)grdCheques.Rows[k].FindControl("cmbBancos")).SelectedValue = dt.Tables[4].Rows[k]["CODIGO_BANCO"].ToString();
                    ((TextBox)grdCheques.Rows[k].FindControl("txtNumCheque")).Text = dt.Tables[4].Rows[k]["NUMERO_CHEQUE"].ToString();
                    ((TextBox)grdCheques.Rows[k].FindControl("txtNumCuenta")).Text = dt.Tables[4].Rows[k]["NUMERO_CUENTA"].ToString();
                    ((TextBox)grdCheques.Rows[k].FindControl("txtValor")).Text = dt.Tables[4].Rows[k]["VALOR"].ToString();

                    AddNewRowToGrid("NEW");
                    //ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "NUEVA_FILA", "NewFila();", true);
                }

                modo.Text = "b";
                //ibGuarda.Visible = false;

                btnImprimir.Enabled = true;

                pnlInfoProductos.Enabled = false;
                Panel2_2.Enabled = false;
                Panel2_1.Enabled = false;
                Button5.Enabled = false;
                pnlAutorizacion.Enabled = false;

                //btnRegistrarBilletes.Enabled = false;
                btnDocumentos.Enabled = false;
                btnRegistroCivil.Enabled = false;
                //LinkButton1.Attributes.Add("style", "visibility:hidden");
                LinkButton2.Attributes.Add("style", "visibility:hidden");

                lblCodigoRegistroAD.Text = dt.Tables[0].Rows[0]["codigo_reg_bill_ad"].ToString();

                if ((txtProducto.Text == "1" && txtCodigoTRX.Text == "3" && txtConceptoTRX.Text == "27") || (txtProducto.Text == "1" && txtCodigoTRX.Text == "4" && txtConceptoTRX.Text == "133"))
                {
                    PnOrdenanteSPI.Visible = true;
                    txtCuentaOrdenante.Text = dt.Tables[0].Rows[0]["cta_beneficiario_ordenante"].ToString();
                    txtNombreBeneficiarioOrdenante.Text = dt.Tables[0].Rows[0]["nombre_beneficiario_ordenante"].ToString();
                    ddlTipInsFinan.SelectedValue = dt.Tables[0].Rows[0]["tipo_institucion_financiera"].ToString();
                    ddlTipInsFinan_SelectedIndexChanged(null, null);

                    txtCodInstitucion.Visible = true;
                    ddlInstitucion.Visible = true;
                    if (txtProducto.Text == "1" && txtCodigoTRX.Text == "3" && txtConceptoTRX.Text == "27")
                    {
                        lblNombreBeneficiarioOrdenante.Text = "Nombre Ordenante :";
                        lblCtaBeneficiarioOrdenante.Text = "Cuenta Ordenante :";
                        ddlInstitucion.SelectedValue = dt.Tables[0].Rows[0]["codigo_institucion_financiera"].ToString();
                        ddlInstitucion_SelectedIndexChanged(null, null);
                        lblEtiBanCentral.Visible = false;
                        lblInstitucion.Visible = false;
                    }
                    else
                    {
                        lblNombreBeneficiarioOrdenante.Text = "Nombre Beneficiario :";
                        lblCtaBeneficiarioOrdenante.Text = "Cuenta Beneficiario :";


                        lblEtiBanCentral.Visible = true;
                        lblInstitucion.Visible = true;
                        //ddlInstitucion.SelectedValue = "1820017";
                        //ddlInstitucion_SelectedIndexChanged(null, null);
                        txtCodInstitucion.Visible = false;
                        ddlInstitucion.Visible = false;
                        btnBuscaIns.Visible = false;
                        ddlTipInsFinan.Enabled = false;
                    }


                }
                else
                {
                    PnOrdenanteSPI.Visible = false;
                }
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RECUPERAR TRANSACCION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox2.ShowMessage(sMensajeAUDI, "Exception : RECUPERAR TRANSACCION");
                    return;
                }
                else
                {
                    OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
    }
    protected void imgProcesar_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            txtFechaInicio_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaInicio.Text);
        }
        catch { }
        try
        {
            txtFechaFinal_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaFinal.Text);
        }
        catch { }
        DataSet dt = (new clsTransaccion((objGeneral)Session["servidor"])).CargarP_LISTA_TRANSACCIONES_TN(
                    ((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text, txtProducto.Text, txtCuenta.Text,
                    txtFechaInicio_CalendarExtender.SelectedDate.Value.ToString(clsVariables.SFormatoFecha),
                    txtFechaFinal_CalendarExtender.SelectedDate.Value.ToString(clsVariables.SFormatoFecha), out sError);
        grdBusqueda.DataSource = dt.Tables[0];
        grdBusqueda.DataBind();
        ModalPopupExtender5.Show();
    }

    protected void Button4_Click(object sender, EventArgs e)
    {
        string sEfectivo = "N", sCheque = "N";

        if (txtEfectivo.Text.Length != 0)
        {
            if (Convert.ToDecimal(txtEfectivo.Text) > 0)
                sEfectivo = "S";
            else
                sEfectivo = "N";
        }

        if (txtCheques.Text.Length != 0)
        {
            if (Convert.ToDecimal(txtCheques.Text) > 0)
                sCheque = "S";
            else
                sCheque = "N";
        }

        string url = "Impresiones/rptImprConcep.aspx?sNumC=" + txtCuenta.Text + "&sProd=" + txtProducto.Text + "&sMod=" + txtMoneda.Text + "&sCodSocio=" + txtCodigo_Socio.Text + "&sSaldoTransa=" + txtTotalEfectivoCheques.Text + "&sConcepto=" + cmbCodigoTRX.SelectedItem.ToString() + "&sCodTransa=D" + "&sEfectivo=" + sEfectivo + "&sCheque=" + sCheque + "&sSecuenciaLicitud=" + lblSecuenciaLicitud.Text + "&tipoRepres=" + lblTipoRepres.Text;
        Iframe1.Attributes["src"] = url;
        ModalPopupExtender4.Show();
    }


    protected void grdCheques_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "eliminar")
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                DataTable dt = (DataTable)ViewState["CurrentTable"];
                dt.Rows.RemoveAt(rowNum);
                ViewState["CurrentTable"] = dt;
                AddNewRowToGrid(rowNum.ToString());
                ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:NewFila();</script>", false);
                ModalPopupExtender2.Show();
            }
        }
        catch { }
    }
    protected void cmdImprimirTrans_Click(object sender, EventArgs e)
    {

    }

    protected void cmdCalculo_Click(object sender, EventArgs e)
    {
        try
        {
            lblCambio.Text = (Convert.ToDecimal(txtValorEntregado.Text) - Convert.ToDecimal(txtEfectivo.Text)).ToString();
        }
        catch { }
    }

    private string chr(int n)
    {
        char character = (char)n;
        string text = character.ToString();
        return text;
    }

    #endregion

    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "C2_F_CAJ02_TN";

    protected void txtNumComprobante_TextChanged(object sender, EventArgs e)
    {//joden los usuarios
        //ModalPopupExtender1.Show();
    }

    protected void Timer1_Tick(object sender, EventArgs e)
    {

    }

    #region ENVIO CORREO ELECTRONICA Y SMS
    private void envioCorreo()
    {
        string sMensajeError, sEtiqueta, sMensajeErrorAudi, sEtiquetaAudi, sTipoTransaccion = "";

        if (cmbCodigoTRX.SelectedValue == "1")
            sTipoTransaccion = "DEPOSITO";

        if (cmbCodigoTRX.SelectedValue == "2")
            sTipoTransaccion = "RETIRO";

        if (cmbCodigoTRX.SelectedValue == "3")
            sTipoTransaccion = "NOTA DE CREDITO";

        if (cmbCodigoTRX.SelectedValue == "4")
            sTipoTransaccion = "NOTA DE DEBITO";

        try
        {
            string sCuerpo = "Estimado(a) socio(a) ud realizo un " + sTipoTransaccion + " en su cuenta electronica Nro. " + txtCuenta.Text + " por el valor de " + Convert.ToDecimal(txtTotalEfectivoCheques.Text).ToString("#####0.00") + " dolares.";

            (new clsValidacion()).envioCorreo((objGeneral)Session["servidor"], "7", sCuerpo, "", lblEmail.Text, "CREA LTDA.", "true", "", out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR_ENVIO_CORREO", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION_ENVIO_CORREO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
        }
    }

    private void envioSMS()
    {
        string sPV_Error, sMensajeErrorAudi, sEtiquetaAudi, sTipoTransaccion = "";

        try
        {
            if (cmbCodigoTRX.SelectedValue == "1")
                sTipoTransaccion = "DEPOSITO";

            if (cmbCodigoTRX.SelectedValue == "2")
                sTipoTransaccion = "RETIRO";

            if (cmbCodigoTRX.SelectedValue == "3")
                sTipoTransaccion = "NOTA DE CREDITO";

            if (cmbCodigoTRX.SelectedValue == "4")
                sTipoTransaccion = "NOTA DE DEBITO";

            //sTipoTransaccion = cmbCodigoTRX.SelectedValue == "1" ? " DEPOSITO " : " RETIRO ";

            string sMensaje = "Cooperativa CREA informa que se ha realizado un " + sTipoTransaccion + " en su cuenta electronica Nro. " + txtCuenta.Text + " por el valor de " + Convert.ToDecimal(txtTotalEfectivoCheques.Text).ToString("#####0.00");
            DataSet dt = (new clsProcedimientosValidacion((objGeneral)Session["servidor"])).enviaSMS(txtCodigo_Socio.Text, lblNumeroCelular.Text, sMensaje, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD_ENVIO_SMS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR_ENVIO_SMS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION_ENVIO_SMS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
        }
    }
    #endregion

    protected void Button5_Click(object sender, EventArgs e)
    {
        string sMensajeria, sPv_Error, sMensajesSocio = "", sMensajeActDat = "";
        DataSet dt2;

        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        string sValidaEntregada, sMensajeError, sEtiqueta, sOUTBloque, spverr;
        DataSet ds = null;
        try
        {
            //licitud fondos
            string sMensajesLicitud = "";
            lblauxLicitud.Text = "";

            if (((objUsario)Session["usuarios"]).SCodigoRol == "AUX_CONTA" || ((objUsario)Session["usuarios"]).SCodigoRol == "ASIS_CONTA" || ((objUsario)Session["usuarios"]).SCodigoRol == "ANI_ESTR" || ((objUsario)Session["usuarios"]).SCodigoRol == "ANA_OPE" || ((objUsario)Session["usuarios"]).SCodigoRol == "ASIS_OPE" || ((objUsario)Session["usuarios"]).SCodigoRol == "AUX_TESOR") // EXONERA RESTRUCCION DE LICITUD
            {

            }
            else
            {
                DataSet dtLicitud = (new ClsLicitudFondos((objGeneral)Session["servidor"])).ListaLicitudPendientes(((objUsario)Session["usuarios"]).SCodigoEmp, txtCodigo_Socio.Text, txtCedulaPersonaRealzaTransa.Text.Trim(), ((objUsario)Session["usuarios"]).SCodigoUser, out sMensajesLicitud, out sPvError, out sError);
                if (sError.Length == 0)
                {
                    if (sPvError.Length == 0)
                    {
                        lblauxLicitud.Text = sMensajesLicitud;
                        if (lblauxLicitud.Text.Length > 0)
                        {
                            OKMessageBox2.ShowMessage("Error: No se puede Guardar " + lblauxLicitud.Text);
                            return;
                        }
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox2.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR DATOS");
                            return;
                        }
                        else
                        {
                            OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox2.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS");
                        return;
                    }
                    else
                    {
                        OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            //fin licitud

            ModalPopupExtender1.Hide();

            if (txtNumTransaccion.Text.Trim().Length == 0)
            {
                if (modo.Text.Trim().Equals("b"))
                {
                    OKMessageBox2.ShowMessage("No se pueden actualizar las transacciones");
                    return;
                }

                if (txtNombreRealizaTransa.Text.Length == 0 || txtCedulaPersonaRealzaTransa.Text.Length == 0)
                {
                    OKMessageBox2.ShowMessage("Tiene que ingresar los datos de la persona que realiza la transacción.");
                    return;
                }

                string caracterNombre = "!\"·$%&/()=¿¡?'_:;,|@#€*+.1234567890";
                string nombre = txtNombreRealizaTransa.Text;

                bool hayCoincidenciasNom = (caracterNombre.Intersect(nombre).Count() > 0);
                if (hayCoincidenciasNom)
                {
                    OKMessageBox2.ShowMessage("Error: No se puede ingresar caracteres especiales en el nombre de la persona que realiza la transacción. ");
                    return;
                }


                txtNombreRealizaTransa.Text = txtNombreRealizaTransa.Text.Replace("  ", " ");
                string sCaracNom1 = "";
                string sCaracNom2 = "";
                int contRepNom = 0;

                for (int i = 0; i < txtNombreRealizaTransa.Text.Length; i++)
                {
                    sCaracNom1 = txtNombreRealizaTransa.Text.Substring(i, 1) +
                                  txtNombreRealizaTransa.Text.Substring(i, 1) +
                                  txtNombreRealizaTransa.Text.Substring(i, 1);

                    sCaracNom2 = txtNombreRealizaTransa.Text.Substring(i, 1);

                    int cont = txtNombreRealizaTransa.Text.ToUpper().IndexOf(sCaracNom1, 0);

                    if (cont >= 0)
                    {
                        OKMessageBox2.ShowMessage(" Error: revisar el nombre de la persona que realiza la transacción, caracter " + sCaracNom2 + " se repite simultaneamente. ");
                        return;
                    }
                }

                /*for (int i = 0; i < txtNombreRealizaTransa.Text.Length; i++)
                {
                    if (i == 0)
                    {
                        sCaracNom1 = txtNombreRealizaTransa.Text.Substring(i, 1);
                    }
                    else
                    {
                        sCaracNom2 = txtNombreRealizaTransa.Text.Substring(i, 1);
                    }
                    if (sCaracNom2 == sCaracNom1)
                    {
                        contRepNom++;
                    }
                    sCaracNom1 = sCaracNom2;
                    if (contRepNom >= 3)
                    {
                        OKMessageBox2.ShowMessage(" Error: revisar el nombre de la persona que realiza la transacción, caracter " + sCaracNom2 + " se repite simultaneamente. ");
                        return;
                    }

                }*/

                if (txtNombreRealizaTransa.Text.Length < 5)
                {
                    OKMessageBox2.ShowMessage("Verifique la información de la persona que realiza la transacción, el nombre es incorrecto.");
                    return;
                }

                if (ddlTipoIdPersonaRealizaTransa.SelectedValue == "C" || ddlTipoIdPersonaRealizaTransa.SelectedValue == "R")
                {
                    (new clsValidacion()).ValidaCedulaRUC(txtCedulaPersonaRealzaTransa.Text, (objGeneral)Session["servidor"], out sMensajeError);
                    if (sMensajeError.Length != 0)
                    {
                        OKMessageBox2.ShowMessage(sMensajeError, "VALIDA CEDULA");
                        return;
                    }
                }

                if (txtTotalEfectivoCheques.Text.Length == 0)
                {
                    OKMessageBox2.ShowMessage("No existe el valor total de la transacción.");
                    return;
                }

                string sNumTrans, sPVError, sDevFecha, sDevConcep;
                /*objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];*/
                //txtEfectivo.Text = TotalTotal.Text;

                txtCheques.Text = txtTotalCheques.Text;

                DataTable dtB = new DataTable();
                DataTable dtC = new DataTable();

                if (txtEfectivo.Text.Trim().Length == 0)
                {
                    txtEfectivo.Text = "0.00";
                }
                else
                {
                    //Define the Columns
                    dtB.Columns.Add(new DataColumn("codigo", typeof(string)));
                    dtB.Columns.Add(new DataColumn("cantidad", typeof(string)));
                    for (int i = 0; i < grdBilletes.Rows.Count; i++)
                    {
                        string sCodigo = ((TextBox)grdBilletes.Rows[i].FindControl("txtCodigo")).Text;
                        string sCantidad = ((TextBox)grdBilletes.Rows[i].FindControl("txtCantidad")).Text;
                        if (sCantidad.Trim().Length != 0)
                            dtB.Rows.Add(sCodigo, sCantidad);
                    }
                }
                AddNewRowToGrid("NEW");
                if (txtCheques.Text.Trim().Length == 0)
                    txtCheques.Text = "0";
                else
                {
                    dtC = (DataTable)ViewState["CurrentTable"];
                }
                lblConcep.Text = "N";

                string sNumBilletes, sNumBilletes50;

                DataTable dtSeries = new DataTable();

                dtSeries.Columns.Add("Pn_codigo_Desglose");
                dtSeries.Columns.Add("pv_serie_billete");
                dtSeries.Columns.Add("denominacion");


                if (lblValidaRegBilletes.Text == "N")//***VALIDA SI REGISTRA LOS BILLETES DE 100 DEACUERDO AL PRODUCTO TRANSACCION Y CONCEPTO
                {
                    if (cmbCodigoTRX.SelectedValue == "1")//*******Solo cuando es Depositos.
                    {
                        sNumBilletes = ((TextBox)grdBilletes.Rows[0].FindControl("txtCantidad")).Text;

                        for (int i = 0; i < grdSeries.Rows.Count; i++)
                        {
                            DataRow dw = dtSeries.NewRow();

                            dw["Pn_codigo_Desglose"] = ((Label)grdSeries.Rows[i].FindControl("lblCodigoGRDSERIES")).Text;
                            dw["pv_serie_billete"] = ((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text.Trim();


                            dtSeries.Rows.Add(dw);
                        }

                        if (sNumBilletes.Length != 0)
                        {
                            if (Convert.ToDecimal(sNumBilletes) != 0 && dtSeries.Rows.Count == 0)
                            {
                                OKMessageBox2.ShowMessage("Tiene que Registrar la Serie de los Billetes de 100.");
                                return;
                            }
                        }

                        // billetes 50
                        sNumBilletes50 = ((TextBox)grdBilletes.Rows[1].FindControl("txtCantidad")).Text;

                        for (int i = 0; i < grdSeries50.Rows.Count; i++)
                        {
                            DataRow dw = dtSeries.NewRow();

                            dw["Pn_codigo_Desglose"] = ((Label)grdSeries50.Rows[i].FindControl("lblCodigoGRDSERIES50")).Text;
                            dw["pv_serie_billete"] = ((TextBox)grdSeries50.Rows[i].FindControl("txtSerieGRDSERIES50")).Text.Trim();
                            //dw["pv_denominacion_billete"] = ((Label)grdSeries50.Rows[i].FindControl("lblDenominacionGRDSERIES50")).Text;

                            dtSeries.Rows.Add(dw);
                        }

                        if (sNumBilletes50.Length != 0)
                        {
                            if (Convert.ToDecimal(sNumBilletes50) != 0 && dtSeries.Rows.Count == 0)
                            {
                                OKMessageBox2.ShowMessage("Tiene que Registrar la Serie de los Billetes de 50.");
                                return;
                            }
                        }
                    }
                }
                decimal dvalordepositoaltadenominacion = 0;
                decimal dvalordeposito50billete = 0;
                decimal dvalordeposito100billete = 0;
                if (lblValorDesgloseSeries.Text != "NEW")
                {
                    dvalordeposito100billete = Convert.ToDecimal(lblValorDesgloseSeries.Text);
                }
                if (lblValorDesgloseSeries50.Text != "NEW")
                {
                    dvalordeposito50billete = Convert.ToDecimal(lblValorDesgloseSeries50.Text);
                }
                dvalordepositoaltadenominacion = Convert.ToDecimal(dvalordeposito100billete) + Convert.ToDecimal(dvalordeposito50billete);


                ///validacion para depositos en ctas de certificados
                /*if (txtProducto.Text.Trim() == "2" && Convert.ToDecimal(txtSaldoTot.Text) == 0 && txtCodigoTRX.Text.Trim() == "1")
                {
                    if (lblValorTransa.Text.Length != 0)
                    {
                        if (Convert.ToDecimal(lblValorTransa.Text) != 0)
                        {
                            ///Validacion persona vulnerable deposito en cuenta de certificados.
                            ///
                            if (Convert.ToDecimal(txtEfectivo.Text) < Convert.ToDecimal(lblValorTransa.Text))
                            {
                                OKMessageBox2.ShowMessage("Esta Cuenta pertenece aun persona Vulnerable el Depósito mínimo debe ser $ " + Convert.ToDecimal(lblValorTransa.Text));
                                return;
                            }
                        }
                        else
                        {
                            ///Validacion persona no vulnerable deposito en cuenta de certificados.
                            ///
                            if (Convert.ToDecimal(txtEfectivo.Text) < 10)
                            {
                                OKMessageBox2.ShowMessage("El Depósito mínimo debe ser $ 10,00 ");
                                return;
                            }
                        }
                    }

                    if (lblTieneVulnerabilidad.Text.Trim() == "S")
                    {
                        
                    }
                    else
                    {
                        
                    }
                }*/

                if (txtNumeroAutorizacion.Text.Length != 0)
                {
                    if (txtObservacion.Text.Length != 0)
                    {
                        lblObservacion.Text = txtObservacion.Text;
                    }

                    txtObservacion.Text = txtObservacion.Text + " Nro Autorizacion " + txtNumeroAutorizacion.Text;
                }
                if ((txtProducto.Text == "1" && txtCodigoTRX.Text == "2") || (txtProducto.Text == "12" && txtCodigoTRX.Text == "2"))
                {
                    if (Convert.ToDecimal(txtEfectivo.Text) >= 5000)
                    {
                        string caracteres = "!\"·$%&/()=¿¡?'_:;,|@#€*+.";
                        string palabra = txtObservacion.Text;

                        bool hayCoincidencias = (caracteres.Intersect(palabra).Count() > 0);
                        if (hayCoincidencias)
                        {
                            OKMessageBox2.ShowMessage("Error: Registre el destino del dinero en el campo OBSERVACIONES. <br> Revisar la informacion ingresada, no puede colocar caracteres especiales en la Observación. ");
                            return;
                        }


                        txtObservacion.Text = txtObservacion.Text.Replace("  ", " ");
                        string sCadena = txtObservacion.Text;
                        string sCaracter1 = "";
                        string sCaracter2 = "";
                        int contRep = 0;

                        for (int i = 0; i < txtObservacion.Text.Length; i++)
                        {
                            sCaracter1 = txtObservacion.Text.Substring(i, 1) +
                                          txtObservacion.Text.Substring(i, 1) +
                                          txtObservacion.Text.Substring(i, 1);

                            sCaracter2 = txtObservacion.Text.Substring(i, 1);

                            int cont = txtObservacion.Text.ToUpper().IndexOf(sCaracter1, 0);

                            if (cont >= 0)
                            {
                                OKMessageBox2.ShowMessage(" Error: Registre el destino del dinero en el campo OBSERVACIONES <br> Revisar la observación ingresada, caracter " + sCaracter2 + " se repite simultaneamente. ");
                                return;
                            }
                        }

                        /*for (int i = 0; i < txtObservacion.Text.Length; i++)
                        {
                            if (i == 0)
                            {
                                sCaracter1 = txtObservacion.Text.Substring(i, 1);
                            }
                            else
                            {
                                sCaracter2 = txtObservacion.Text.Substring(i, 1);
                            }
                            if (sCaracter2 == sCaracter1)
                            {
                                contRep++;
                            }
                            sCaracter1 = sCaracter2;
                            if (contRep >= 3)
                            {
                                OKMessageBox2.ShowMessage(" Error: Registre el destino del dinero en el campo OBSERVACIONES <br> Revisar la observación ingresada, caracter " + sCaracter2 + " se repite simultaneamente. ");
                                return;
                            }

                        }*/

                        if ((txtObservacion.Text.Length < 20) || (txtObservacion.Text.Length > 60))
                        {
                            OKMessageBox2.ShowMessage("Error: Registre el destino del dinero en el campo OBSERVACIONES <br> Registro minimo en Observación es 20 y máximo 60 caracteres");
                            return;
                        }
                    }
                }

                #region VALIDACION TRANSACCION SPI MANUAL
                DataSet dsSPI = new DataSet();
                DataTable dtDet = new DataTable("DETALLE");

                if ((txtProducto.Text == "1" && txtCodigoTRX.Text == "3" && txtConceptoTRX.Text == "27") || (txtProducto.Text == "1" && txtCodigoTRX.Text == "4" && txtConceptoTRX.Text == "133"))
                {
                    txtNombreBeneficiarioOrdenante.Text = txtNombreBeneficiarioOrdenante.Text.Replace("  ", " ");

                    string caracteres = "!\"·$%&/()=¿¡?'_:;,|@#€*+.1234567890";
                    string palabra = txtNombreBeneficiarioOrdenante.Text;

                    bool hayCoincidencias = (caracteres.Intersect(palabra).Count() > 0);
                    if (hayCoincidencias)
                    {
                        OKMessageBox2.ShowMessage("Error: Registre el NOMBRE DEL ORDENANTE . <br> Revisar la informacion ingresada, no puede colocar caracteres especiales en el NOMBRE DEL ORDENANTE. ");
                        return;
                    }

                    if (txtNombreBeneficiarioOrdenante.Text.Length <= 3)
                    {
                        OKMessageBox2.ShowMessage("Error: Registre el NOMBRE ORDENANTE /BENEFICIARIO . <br> Revisar la informacion ingresada, no puede colocar menos de 3 caracteres en el NOMBRE ORDENANTE /BENEFICIARIO. ");
                        return;
                    }

                    if (txtCuentaOrdenante.Text.Length < 1 && txtCuentaOrdenante.Text.Length > 30)
                    {
                        OKMessageBox2.ShowMessage("Error: Registre el CTA DEL ORDENANTE /BENEFICIARIO . <br> Revisar la informacion ingresada, minimo 1 y maximo 30. CTA DEL ORDENANTE /BENEFICIARIO. ");
                        return;
                    }

                    try
                    {
                        for (int col = 0; col < 4; col++)
                        {
                            dtDet.Columns.Add(new DataColumn("Column" + (col + 1).ToString()));
                        }

                        DataRow drDet = dtDet.NewRow();

                        drDet["Column1"] = ddlTipInsFinan.SelectedValue.ToString(); //PN_TIPO_INSTITUCION_FINANCIERA NUMER
                        if (txtConceptoTRX.Text == "133")
                        {
                            drDet["Column2"] = lblEtiBanCentral.Text; //PN_CODIGO_INSTITUCION_FINANCIERANUMER
                        }
                        else
                        {
                            drDet["Column2"] = ddlInstitucion.SelectedValue.ToString(); //PN_CODIGO_INSTITUCION_FINANCIERANUMER
                        }

                        drDet["Column3"] = txtNombreBeneficiarioOrdenante.Text;//PN_NOMBRE_BENEFICIARIO_ORDENANTE VARCHAR
                        drDet["Column4"] = txtCuentaOrdenante.Text;//PN_CTA_BENEFICIARIO_ORDENANTE VARCHAR

                        //  txtCodTipInsFinan.Text,  

                        dtDet.Rows.Add(drDet);
                        dsSPI.Tables.Add(dtDet);
                    }
                    catch (Exception ex)
                    {
                        OKMessageBox1.ShowMessage("Exception : EXTRAER LOS DATOS A UN DATA SET <br>" + ex);
                    }
                }
                #endregion
                #region Validar formulario Actualizacion de datos 

                string sEstaActualizaForm = "";

                dt2 = (new clsInformacion(objGen)).Cargar_Cuenta_Socio(txtProducto.Text, txtMoneda.Text, txtTipoPersona.Text, objUse.SCodigoEmp, txtCuenta.Text, out sMensajeria, out sPv_Error, out sError);

                if (sPv_Error.Trim().Length > 0)
                {
                    OKMessageBox2.ShowMessage(sPv_Error);
                    btnNuevo_Click(null, null);
                    return;
                }

                if ((cmbProducto.SelectedValue == "1" & cmbCodigoTRX.SelectedValue == "2") || (cmbProducto.SelectedValue == "1" & cmbCodigoTRX.SelectedValue == "4" & cmbConceptoTRX.SelectedValue == "11"))
                {
                    if (txtCedulaPersonaRealzaTransa.Text.Trim() == txtNumID.Text.Trim())
                    {
                        ValidaActualizacionFormulario(dt2.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString(), out sEstaActualizaForm);
                        ValidaActualizacionCampos(dt2.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString(), out sMensajeActDat);

                        if (Convert.ToDecimal(sEstaActualizaForm) > 0 || sMensajeActDat.Length > 0)
                        {
                            OKMessageBox2.ShowMessage(" LA PERSONA DEBE ACTUALIZAR SU INFORMACIÓN. " + "<br>" + sMensajeActDat.Replace("||", "<br>"));
                            btnNuevo_Click(null, null);
                            return;
                        }
                    }
                }

                #endregion


                if ((new clsTransaccion(objGen)).GrabarTransaccion(objUse.SCodigoEmp, txtMoneda.Text, txtTipoPersona.Text, objUse.SCodSuc,
                                                    objUse.SCodAge, txtProducto.Text, txtCodigoTRX.Text, txtConceptoTRX.Text, cmbBancos.SelectedValue,
                                                    txtCuenta.Text, txtNumID.Text, txtNumComprobante.Text, txtEfectivo.Text, txtCheques.Text,
                                                    txtObservacion.Text, objUse.SNombreMaquina, objUse.SCodigoUser, dtB, dtC, dtSeries,
                                                    dvalordepositoaltadenominacion.ToString(), txtNombreRealizaTransa.Text, txtCedulaPersonaRealzaTransa.Text,
                                                    lblCodigoBloqueo.Text, txtNumeroAutorizacion.Text, txtCuentaContable.Text, ddlTipoIdPersonaRealizaTransa.SelectedValue,
                                                    dsSPI,
                                                    out sNumTrans, out sPVError, out sDevFecha, out sDevConcep, out sError))

                {
                    if (sPVError.Length != 0)
                    {
                        if (txtNumeroAutorizacion.Text.Length != 0)
                            txtObservacion.Text = lblObservacion.Text;



                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: GRABAR TRANSACCION", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox2.ShowMessage(sMensajeAUDI, "MENSAJE_BD: GRABAR TRANSACCION");
                            return;
                        }
                        else
                        {
                            OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }
                    else
                    {
                        txtNumTransaccion.Text = sNumTrans;
                        txtFecha.Text = sDevFecha;
                        lblConcep.Text = sDevConcep;
                        try
                        {
                            lblConcep.Text = sDevConcep.ToString().Substring(0, 1);
                            lblSecuenciaLicitud.Text = sDevConcep.ToString().Substring(1, sDevConcep.Length - 1);
                        }
                        catch (Exception ex)
                        {
                            lblConcep.Text = sDevConcep;
                        }

                        #region LICITUD DE FONDOS MODIFICADOS
                        /*if (lblRealizaLicitud.Text == "N")
                            lblConcep.Text = "N";*/

                        if(((objUsario)Session["usuarios"]).SCodigoRol == "ASIS_OPE")
                            lblConcep.Text = "N";
                        #endregion


                        if (lblConcep.Text == "S")
                        {
                            btnImpLicitud.Visible = true;
                            divImpLicitud.Visible = true;
                        }
                        else
                        {
                            btnImpLicitud.Visible = false;
                            divImpLicitud.Visible = false;
                        }

                        btnImprimir.Enabled = true;

                        //--Cuando el tipo de canal es ELECTRONICO se envia un correo y un sms
                        if (lblCodigoCanal.Text == "E")
                        {
                            envioCorreo();
                            envioSMS();
                        }

                        VerificarCampania(out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length != 0)
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox2.ShowMessage(sMensajeAUDI, sEtiqueta);
                                return;
                            }
                            else
                            {
                                OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                return;
                            }
                        }

                        lblSemillas.Text = "";
                        VerificarSemillas(txtCodigo_Socio.Text, sNumTrans, "1", out sValidaEntregada, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length != 0)
                        {

                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox2.ShowMessage(sMensajeAUDI, sEtiqueta);
                                return;
                            }
                            else
                            {
                                OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                return;
                            }
                        }

                        lblValidaSemillas.Text = sValidaEntregada;

                        PagosCreditos(out sOUTBloque, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length == 0)
                        {
                            lblBloqueoPagosCredito.Text = sOUTBloque;
                        }
                        else
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox10.ShowMessage(sMensajeAUDI, sEtiqueta);
                                return;
                            }
                            else
                            {
                                OKMessageBox10.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                return;
                            }
                        }

                        if (lblConcep.Text == "S")
                        {
                            OKMessageBox3.ShowMessage("Se Genero Correctamente la Transaccion Numero: " + sNumTrans + " El socio tiene licitud de fondos", "Transacciones");
                        }
                        else
                        {
                            if (sValidaEntregada == "M")
                            {
                                SINOMessageBox1.ShowMessage("ATENCIÓN: La transacción se genero correctamente con el numero" + sNumTrans + " y el Socio ha sido acreedor a un sobre/semilla pero no tiene disponible en stock" + "<br>" +
                                                            "Desea Imprimir el Comprobante", "Transacciones");
                            }
                            else
                            {
                                if (sValidaEntregada == "N")
                                    SINOMessageBox1.ShowMessage("Se Genero Correctamente la Transaccion Numero: " + sNumTrans + " Desea Imprimir el Comprobante", "Transacciones");
                                else
                                {
                                    lblSemillas.Text = "A";
                                    SINOMessageBox6.ShowMessage("El socio(a) " + txtNombreSocio.Text + " ha sido acreedor a un sobre/semilla. ¿Desea recibir el Producto?");
                                }
                            }
                        }

                        modo.Text = "b";
                    }
                }
                else
                {
                    if (txtNumeroAutorizacion.Text.Length != 0)
                        txtObservacion.Text = lblObservacion.Text;


                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ERROR TRANSACCIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox2.ShowMessage(sMensajeAUDI, "ERROR : ERROR TRANSACCIÓN");
                        return;
                    }
                    else
                    {
                        OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }


                }
            }
        }
        catch (Exception ex)
        {
            if (txtNumeroAutorizacion.Text.Length != 0)
                txtObservacion.Text = lblObservacion.Text;


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR TRANSACCIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox2.ShowMessage(sMensajeAUDI, "Exception : GUARDAR TRANSACCIÓN");
                return;
            }
            else
            {
                OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void Button6_Click(object sender, EventArgs e)
    {
        string sEfectivo = "N", sCheque = "N";

        if (txtEfectivo.Text.Length != 0)
        {
            if (Convert.ToDecimal(txtEfectivo.Text) > 0)
                sEfectivo = "S";
            else
                sEfectivo = "N";
        }

        if (txtCheques.Text.Length != 0)
        {
            if (Convert.ToDecimal(txtCheques.Text) > 0)
                sCheque = "S";
            else
                sCheque = "N";
        }

        //string url = "Impresiones/rptImprConcep.aspx?sNumC=" + txtCuenta.Text + "&sProd=" + txtProducto.Text + "&sMod=" + txtMoneda.Text;
        string url = "Impresiones/rptImprConcep.aspx";
        Iframe1.Attributes["src"] = url;
        ModalPopupExtender4.Show();
    }
    protected void btnImpLicitud_Click(object sender, EventArgs e)
    {
        string sEfectivo = "N", sCheque = "N";

        if (txtEfectivo.Text.Length != 0)
        {
            if (Convert.ToDecimal(txtEfectivo.Text) > 0)
                sEfectivo = "S";
            else
                sEfectivo = "N";
        }

        if (txtCheques.Text.Length != 0)
        {
            if (Convert.ToDecimal(txtCheques.Text) > 0)
                sCheque = "S";
            else
                sCheque = "N";
        }

        lblConcep.Text = "N";
        string url = "Impresiones/rptImprConcep.aspx?sNumC=" + txtCuenta.Text + "&sProd=" + txtProducto.Text + "&sMod=" + txtMoneda.Text + "&sCodSocio=" + txtCodigo_Socio.Text + "&sSaldoTransa=" + txtTotalEfectivoCheques.Text + "&sConcepto=" + cmbCodigoTRX.SelectedItem.ToString() + "&sCodTransa=D" + "&sEfectivo=" + sEfectivo + "&sCheque=" + sCheque + "&sSecuenciaLicitud=" + lblSecuenciaLicitud.Text + "&tipoRepres=" + lblTipoRepres.Text;
        Iframe1.Attributes["src"] = url;
        ModalPopupExtender4.Show();
    }

    protected void btnAceptar_Click(object sender, EventArgs e)
    {
        string sIngresoNeto, sMensaje, sMensajeError, sEtiqueta;

        Button5.Enabled = true;
        if (txtNumeroAutorizacion.Text.Length != 0)
        {
            if (Convert.ToDecimal(TotalTotal.Text) != Convert.ToDecimal(lblValorTransaAuto.Text))
            {
                Button5.Enabled = false;
                OKMessageBox2.ShowMessage("El valor del desglose es diferente al valor de la transacción." + "<br>" +
                                          "Valor del Desglose: " + TotalTotal.Text + "<br>" +
                                          "Valor de la transacción: " + lblValorTransaAuto.Text);
                return;
            }
        }

        try
        {
            lblCantidadBilletes.Text = ((TextBox)grdBilletes.Rows[0].FindControl("txtCantidad")).Text;
            lblCantidadBilletes50.Text = ((TextBox)grdBilletes.Rows[1].FindControl("txtCantidad")).Text;
            //modo.Text = "n";

            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "CALCULA", "botonok();", true);
        }
        catch (Exception ex)
        {
            //lblMensajeDesgloseEfec.Text = "Exception : SALIR DESGLOSE <br>" + ex;
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SALIR DESGLOSE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeDesgloseEfec.Text = "sMensajeAUDI: " + sMensajeAUDI + "Tipo: " + " Exception : SALIR DESGLOSE";

                return;
            }
            else
            {
                OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                lblMensajeDesgloseEfec.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }

        ValidaSocioIngresos(txtCodigo_Socio.Text, txtCuenta.Text, txtProducto.Text, txtCodigoTRX.Text, txtConceptoTRX.Text, TotalTotal.Text, ((objUsario)Session["usuarios"]).SCodigoUser,
                           ((objUsario)Session["usuarios"]).SCodSuc, "CAJA", out sIngresoNeto, out sMensaje, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            if (sMensaje.Length != 0)
            {
                OKMessageBox2.ShowMessage(sMensaje, "<h2>INGRESOS DEL SOCIO</h2>");
            }
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox2.ShowMessage(sMensajeAUDI, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnSalir_Click(object sender, EventArgs e)
    {
        try
        {
            lblMensajeDesglose.Text = null;
            //txtNumeroBilletes100.Text = null;
            //txtNumeroBilletes50.Text = null;

            #region CONTROL BILLETES AD
            if (lblSesion.Text == "1")
            {
                ModalPopupExtender6.Show();
                lblMensajeDesglose.Text = "Antes de salir tiene que cerrar la sesion.";
                return;
            }
            #endregion

            if (modo.Text != "b")
            {
                for (int i = 0; i < grdSeries.Rows.Count; i++)
                {
                    if (((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text.Trim().Length == 0)
                    {
                        lblMensajeDesglose.Text = "Tiene que Ingresar la Serie de todos los Billetes  de alta denominacion ($100.00)...";
                        ModalPopupExtender6.Show();
                    }

                }

                for (int i = 0; i < grdSeries50.Rows.Count; i++)
                {
                    if (((TextBox)grdSeries50.Rows[i].FindControl("txtSerieGRDSERIES50")).Text.Trim().Length == 0)
                    {
                        lblMensajeDesglose.Text = "Tiene que Ingresar la Serie de todos los Billetes de alta denominacion ($50.00)...";
                        ModalPopupExtender6.Show();
                    }
                }

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "CALCULA", "botonok();", true);
            }
        }
        catch (Exception ex)
        {
            // lblMensajeDesglose.Text = "Exception : REGISTRO SERIE <br>" + ex;
            ModalPopupExtender6.Show();
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REGISTRO SERIE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeDesglose.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : REGISTRO SERIE " + ex;

                return;
            }
            else
            {

                lblMensajeDesglose.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }

    protected void grdImagenes_SelectedIndexChanged(object sender, EventArgs e)
    {
        Iframe2.Attributes.Add("src", "ImagenesPopup.aspx?sNumIdSocio=" + txtNumID.Text + "&sNomSocio=" + txtNombreSocio.Text);
        ModalPopupExtender7.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender7.OnCancelScript = "Cancelari()";
        ModalPopupExtender7.Show();
    }

    protected void btnRegistrarBilletes_Click(object sender, EventArgs e)
    {
        string mensajeError, etiqueta;
        try
        {
            DataTable dtDetalle = (DataTable)ViewState["serie"];
            DataTable dtDetalle50 = (DataTable)ViewState["serie50"];
            int sValor = 100, sSuma = 0;
            int sValor50 = 50, sSuma50 = 0;

            divMensajeSesion.Attributes.Add("style", "background-color:#f27e7e");
            lblMensajeSesion.Text = "Sesion Cerrada";
            lblSesion.Text = "0";
            if (modo.Text != "b")
            {
                if (cmbCodigoTRX.SelectedValue == "1")//*******Solo cuando es Depositos.
                {
                    lblAUXBilletes.Text = "1";
                    txtNumeroBilletes100.Text = lblCantidadBilletes.Text.Length == 0 ? "0" : lblCantidadBilletes.Text;
                    txtNumeroBilletes50.Text = lblCantidadBilletes50.Text.Length == 0 ? "0" : lblCantidadBilletes50.Text;

                    btnGenerarFilas_Click(null, null);
                    btnGenerarFilas50_Click(null, null);
                    ModalPopupExtender6.Show();
                    //if (grdSeries.Rows.Count == 0)// 1ra vez que ingresa para agregar las filas en la grilla
                    /* {
                         txtNumeroBilletes100.Text = lblCantidadBilletes.Text;

                         dtDetalle.Clear();
                         ViewState["serie"] = dtDetalle;
                         grdSeries.DataSource = dtDetalle;
                         grdSeries.DataBind();

                         if (txtNumeroBilletes100.Text.Length != 0)
                         {
                             for (int i = 0; i < int.Parse(txtNumeroBilletes100.Text); i++)
                             {
                                 dtDetalle.Rows.Add("1",//**codigo_desglose
                                                    "BILLETES",//***denominacion
                                                    "100",//***valor
                                                    ""//***serie_billete
                                                     );

                                 sSuma = sSuma + sValor;
                             }
                         }



                         ViewState["serie"] = dtDetalle;
                         grdSeries.DataSource = dtDetalle;
                         grdSeries.DataBind();
                         lblValorDesgloseSeries.Text = Convert.ToString(sSuma);
                     }

                     #region billetes 50
                     //if (grdSeries50.Rows.Count == 0)
                     {
                         txtNumeroBilletes50.Text = lblCantidadBilletes50.Text;

                         dtDetalle50.Clear();
                         ViewState["serie50"] = dtDetalle50;
                         grdSeries50.DataSource = dtDetalle50;
                         grdSeries50.DataBind();

                         if (txtNumeroBilletes50.Text.Length != 0)
                         {
                             for (int i = 0; i < int.Parse(txtNumeroBilletes50.Text); i++)
                             {
                                 dtDetalle50.Rows.Add("2",//**codigo_desglose
                                                    "BILLETES",//***denominacion
                                                    "50",//***valor
                                                    ""//***serie_billete
                                                     );

                                 sSuma50 = sSuma50 + sValor50;
                             }
                         }



                         ViewState["serie50"] = dtDetalle50;
                         grdSeries50.DataSource = dtDetalle50;
                         grdSeries50.DataBind();
                         lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);
                     }
                     #endregion   

                     ModalPopupExtender6.Show();*/
                }
                else
                {
                    OKMessageBox2.ShowMessage("Solo se debe registrar los Billetes de 100 o 50 dolares cuando es un depósito.");
                }
            }
            else
            {
                ModalPopupExtender6.Show();
            }
        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REGISTROS BILLETES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REGISTROS BILLETES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    protected void btnGenerarFilas_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dtDetalle = (DataTable)ViewState["serie"];
            int sValor = 100, sSuma = 0;
            lblMensajeDesglose.Text = null;

            #region billetes 100
            if (grdSeries.Rows.Count == 0)//genera solo la primera vez
            {
                if (lblCantidadBilletes.Text.Length != 0)
                {
                    if (Convert.ToDecimal(txtNumeroBilletes100.Text) < Convert.ToDecimal(lblCantidadBilletes.Text))
                    {
                        txtNumeroBilletes100.Text = lblCantidadBilletes.Text;

                        lblValorDesgloseSeries.Text = null;


                        dtDetalle.Clear();
                        ViewState["serie"] = dtDetalle;
                        grdSeries.DataSource = dtDetalle;
                        grdSeries.DataBind();

                        for (int i = 0; i < int.Parse(txtNumeroBilletes100.Text); i++)
                        {
                            dtDetalle.Rows.Add("1",//**codigo_desglose
                                               "BILLETES",//***denominacion
                                               "100",//***valor
                                               ""//***serie_billete
                                                );

                            sSuma = sSuma + sValor;
                        }

                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                        ViewState["serie"] = dtDetalle;
                        grdSeries.DataSource = dtDetalle;
                        grdSeries.DataBind();
                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                        lblMensajeDesglose.Text = "El Número de Billetes de $100.00 no puede ser menor al Número ingresado en el Desglose.  " + lblCantidadBilletes.Text;
                        ModalPopupExtender6.Show();
                        return;
                    }
                    else
                    {
                        dtDetalle.Clear();
                        ViewState["serie"] = dtDetalle;
                        grdSeries.DataSource = dtDetalle;
                        grdSeries.DataBind();

                        for (int i = 0; i < int.Parse(txtNumeroBilletes100.Text); i++)
                        {
                            dtDetalle.Rows.Add("1",//**codigo_desglose
                                               "BILLETES",//***denominacion
                                               "100",//***valor
                                               ""//***serie_billete
                                                );

                            sSuma = sSuma + sValor;
                        }


                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                        ViewState["serie"] = dtDetalle;
                        grdSeries.DataSource = dtDetalle;
                        grdSeries.DataBind();
                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                        ModalPopupExtender6.Show();
                        //return;
                    }
                }
                else
                {
                    dtDetalle.Clear();
                    ViewState["serie"] = dtDetalle;
                    grdSeries.DataSource = dtDetalle;
                    grdSeries.DataBind();

                    for (int i = 0; i < int.Parse(txtNumeroBilletes100.Text); i++)
                    {
                        dtDetalle.Rows.Add("1",//**codigo_desglose
                                           "BILLETES",//***denominacion
                                           "100",//***valor
                                           ""//***serie_billete
                                            );

                        sSuma = sSuma + sValor;
                    }


                    lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                    ViewState["serie"] = dtDetalle;
                    grdSeries.DataSource = dtDetalle;
                    grdSeries.DataBind();
                    lblValorDesgloseSeries.Text = Convert.ToString(sSuma);

                    ModalPopupExtender6.Show();
                    //return;
                }
                #endregion

            }
            else
            {
                if (Convert.ToDecimal(txtNumeroBilletes100.Text) < Convert.ToDecimal(lblCantidadBilletes.Text))
                {
                    if (lblAUXBilletes.Text != "1")
                    {
                        lblMensajeDesglose.Text = "El Número de Billetes de $100.00 no puede ser menor al Número ingresado en el Desglose.  " + lblCantidadBilletes.Text;
                        txtNumeroBilletes100.Text = grdSeries.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma = 100 * Convert.ToInt16(txtNumeroBilletes100.Text);
                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);
                        ModalPopupExtender6.Show();
                        return;
                    }
                }

                if (Convert.ToDecimal(txtNumeroBilletes100.Text) < grdSeries.Rows.Count)
                {
                    if (lblAUXBilletes.Text != "1")
                    {
                        lblMensajeDesglose.Text = "Para eliminar filas debe realizar desde la opcion X   ";
                        txtNumeroBilletes100.Text = grdSeries.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma = 100 * Convert.ToInt16(txtNumeroBilletes100.Text);
                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);
                        ModalPopupExtender6.Show();
                        return;
                    }
                }

                int sNumreg100 = 0;
                if (lblAUXBilletes.Text == "1")
                {
                    txtNumeroBilletes100.Text = lblCantidadBilletes.Text;
                    sNumreg100 = grdSeries.Rows.Count - int.Parse(txtNumeroBilletes100.Text);

                    if (grdSeries.Rows.Count < int.Parse(txtNumeroBilletes100.Text))
                        sNumreg100 = 0;
                }

                int cont100 = grdSeries.Rows.Count;
                dtDetalle.Clear();

                for (int i = 0; i < grdSeries.Rows.Count - sNumreg100; i++)
                {
                    dtDetalle.Rows.Add("1",//**codigo_desglose
                                  "BILLETES",//***denominacion
                                  "100",//***valor
                                  ((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text.Trim()//***serie_billete
                                   );

                }

                for (int i = 0; i < int.Parse(txtNumeroBilletes100.Text) - cont100; i++) //agrega la diferencia entre la grilla y txtNumeroBilletes100
                {
                    dtDetalle.Rows.Add("1",//**codigo_desglose
                                   "BILLETES",//***denominacion
                                   "100",//***valor
                                   ""//***serie_billete
                                    );
                }

                sSuma = 100 * Convert.ToInt16(txtNumeroBilletes100.Text);

                ViewState["serie"] = dtDetalle;
                grdSeries.DataSource = dtDetalle;
                grdSeries.DataBind();
                lblValorDesgloseSeries.Text = Convert.ToString(sSuma);
                ModalPopupExtender6.Show();
            }
        }
        catch (Exception ex)
        {
            //lblMensajeDesglose.Text = "Exception : GENERAR REGISTROS BILLETES $100.00 <br>" + ex;
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR REGISTROS BILLETES $100.00", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeDesglose.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + "Exception : GENERAR REGISTROS BILLETES $100.00 " + ex;

                return;
            }
            else
            {

                lblMensajeDesglose.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }

    protected void btnGenerarFilas50_Click(object sender, EventArgs e)
    {
        try
        {

            DataTable dtDetalle50 = (DataTable)ViewState["serie50"];
            int sValor50 = 50, sSuma50 = 0;
            lblMensajeDesglose.Text = null;
            #region billetes 50

            if (grdSeries50.Rows.Count == 0)
            {

                if (lblCantidadBilletes50.Text.Length != 0)
                {
                    if (Convert.ToDecimal(txtNumeroBilletes50.Text) < Convert.ToDecimal(lblCantidadBilletes50.Text))
                    {
                        txtNumeroBilletes50.Text = lblCantidadBilletes50.Text;

                        lblValorDesgloseSeries50.Text = null;

                        dtDetalle50.Clear();
                        ViewState["serie50"] = dtDetalle50;
                        grdSeries50.DataSource = dtDetalle50;
                        grdSeries50.DataBind();

                        for (int i = 0; i < int.Parse(txtNumeroBilletes50.Text); i++)
                        {
                            dtDetalle50.Rows.Add("2",//**codigo_desglose
                                               "BILLETES",//***denominacion
                                               "50",//***valor
                                               ""//***serie_billete
                                                );

                            sSuma50 = sSuma50 + sValor50;
                        }

                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                        ViewState["serie50"] = dtDetalle50;
                        grdSeries50.DataSource = dtDetalle50;
                        grdSeries50.DataBind();
                        //lblValorDesgloseSeries.Text = Convert.ToString(sSuma50);

                        lblMensajeDesglose.Text = "El Número de Billetes de $50.00 no puede ser menor al Número ingresado en el Desglose." + lblCantidadBilletes50.Text;
                        ModalPopupExtender6.Show();
                        return;
                    }
                    else
                    {
                        dtDetalle50.Clear();
                        ViewState["serie50"] = dtDetalle50;
                        grdSeries50.DataSource = dtDetalle50;
                        grdSeries50.DataBind();

                        for (int i = 0; i < int.Parse(txtNumeroBilletes50.Text); i++)
                        {
                            dtDetalle50.Rows.Add("2",//**codigo_desglose
                                               "BILLETES",//***denominacion
                                               "50",//***valor
                                               ""//***serie_billete
                                                );

                            sSuma50 = sSuma50 + sValor50;
                        }


                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                        ViewState["serie50"] = dtDetalle50;
                        grdSeries50.DataSource = dtDetalle50;
                        grdSeries50.DataBind();
                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                        ModalPopupExtender6.Show();
                        //return;
                    }
                }
                else
                {
                    dtDetalle50.Clear();
                    ViewState["serie50"] = dtDetalle50;
                    grdSeries50.DataSource = dtDetalle50;
                    grdSeries50.DataBind();

                    for (int i = 0; i < int.Parse(txtNumeroBilletes50.Text); i++)
                    {
                        dtDetalle50.Rows.Add("2",//**codigo_desglose
                                       "BILLETES",//***denominacion
                                       "50",//***valor
                                       ""//***serie_billete
                                        );

                        sSuma50 = sSuma50 + sValor50;
                    }


                    lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                    ViewState["serie50"] = dtDetalle50;
                    grdSeries50.DataSource = dtDetalle50;
                    grdSeries50.DataBind();
                    lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                    ModalPopupExtender6.Show();
                    //return;
                }

                #endregion

            }
            else
            {
                if (Convert.ToDecimal(txtNumeroBilletes50.Text) < Convert.ToDecimal(lblCantidadBilletes50.Text))
                {
                    if (lblAUXBilletes.Text != "1")
                    {
                        lblMensajeDesglose.Text = "El Número de Billetes de $50.00 no puede ser menor al Número ingresado en el Desglose." + lblCantidadBilletes50.Text;
                        txtNumeroBilletes50.Text = grdSeries50.Rows.Count.ToString();//lblCantidadBilletes50.Text;
                        sSuma50 = 50 * Convert.ToInt16(txtNumeroBilletes50.Text);
                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);
                        ModalPopupExtender6.Show();
                        return;
                    }
                }

                if (Convert.ToInt16(txtNumeroBilletes50.Text) < grdSeries50.Rows.Count) // la grilla tiene mas registros que el numero de billetes 50 elimina la diferencia
                {
                    if (lblAUXBilletes.Text != "1")
                    {
                        lblMensajeDesglose.Text = "Para eliminar filas debe realizar desde la opcion X   ";
                        txtNumeroBilletes50.Text = grdSeries50.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma50 = 50 * Convert.ToInt16(txtNumeroBilletes50.Text);
                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);
                        ModalPopupExtender6.Show();
                        return;
                    }
                }

                int sNumreg50 = 0;
                if (lblAUXBilletes.Text == "1")
                {
                    txtNumeroBilletes50.Text = lblCantidadBilletes50.Text;
                    sNumreg50 = grdSeries50.Rows.Count - int.Parse(txtNumeroBilletes50.Text);

                    if (grdSeries50.Rows.Count < int.Parse(txtNumeroBilletes50.Text))
                        sNumreg50 = 0;
                }

                int cont50 = grdSeries50.Rows.Count;
                dtDetalle50.Clear();
                for (int i = 0; i < grdSeries50.Rows.Count - sNumreg50; i++)
                {
                    dtDetalle50.Rows.Add("2",//**codigo_desglose
                                  "BILLETES",//***denominacion
                                  "50",//***valor
                                  ((TextBox)grdSeries50.Rows[i].FindControl("txtSerieGRDSERIES50")).Text.Trim()//***serie_billete
                                   );

                }

                for (int i = 0; i < int.Parse(txtNumeroBilletes50.Text) - cont50; i++) //agrega la diferencia entre la grilla y txtNumeroBilletes50
                {
                    dtDetalle50.Rows.Add("2",//**codigo_desglose
                                   "BILLETES",//***denominacion
                                   "50",//***valor
                                   ""//***serie_billete
                                    );
                }

                sSuma50 = 50 * Convert.ToInt16(txtNumeroBilletes50.Text);

                ViewState["serie50"] = dtDetalle50;
                grdSeries50.DataSource = dtDetalle50;
                grdSeries50.DataBind();
                lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);

                ModalPopupExtender6.Show();
            }
        }
        catch (Exception ex)
        {
            lblMensajeDesglose.Text = "Exception : GENERAR REGISTROS BILLETES 50 <br>" + ex;
        }
    }

    protected void txtNumeroBilletes100_TextChanged(object sender, EventArgs e)
    {
        lblAUXBilletes.Text = "0";
        btnGenerarFilas_Click(null, null);
    }

    protected void btnDocumentos_Click(object sender, EventArgs e)
    {
        if (txtCodigo_Socio.Text.Length != 0)
        {
            string sActiva = "A";

            IframeDOCUFIN.Attributes["src"] = "Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + txtCodigo_Socio.Text + "&NUMERO_OPERACION=" + txtCodigo_Socio.Text + "&ACTIVA=" + sActiva;
            ModalPopupExtender_DOCUFIN.Show();
        }
        else
        {
            OKMessageBox1.ShowMessage("No se puede cargar la documentologia debido a que no existe el código del socio...");
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        if (lblauxLicitud.Text != "S")
            NuevaTransaccion();
        else
        {
            SINOMessageBox1.ShowMessage("Desea Imprimir el Comprobante", "Transacciones");
        }
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        txtFechaInicio_CalendarExtender.SelectedDate = System.DateTime.Today;
        txtFechaFinal_CalendarExtender.SelectedDate = System.DateTime.Today;
        imgProcesar_Click(null, null);
    }

    protected void btnImprimir_Click(object sender, EventArgs e)
    {
        if (txtNumTransaccion.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No se puede realizar la impresión debido a que no existe el número de Transacción.");
            return;
        }

        if (lblSemillas.Text == "A")
            SINOMessageBox1.ShowMessage("El socio(a) " + txtNombreSocio.Text + " ha sido acreedor a un sobre/semilla  ¿Desea Imprimir el Comprobante?", "Transacciones");
        else
            SINOMessageBox1.ShowMessage("La Transaccion Numero: " + txtNumTransaccion.Text + " ¿Desea Imprimir el Comprobante?", "Transacciones");
    }

    protected void btnCargarNumAutorizacion_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        DatosTransaAutorizadas(txtNumeroAutorizacion.Text, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            if (sEtiqueta != "MENSAJE")
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox2.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            else
            {
                OKMessageBox2.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
        }
    }

    void omb_SI4ButtonPressed(object sender, EventArgs args)
    {
        ConsultaRegistroCivil();
    }

    void omb_NO4ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;

        //*****CARGA LOS DATOS DEL REGISTRO CIVIL
        DatosRegistroCivil(txtCedualRucRC.Text, out sMensajeError, out sEtiqueta);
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

    void omb_SI6ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;
        GuardaSemillas(out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            SINOMessageBox1.ShowMessage("Producto recibido exitosamente ¿Desea Imprimir el Comprobante?", "Transacciones");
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

    void omb_NO6ButtonPressed(object sender, EventArgs args)
    {
        SINOMessageBox1.ShowMessage("Desea Imprimir el Comprobante", "Transacciones");
    }
    protected void btnRegistroCivil_Click(object sender, EventArgs e)
    {
        lblMensajeRC.Text = "";
        txtCedualRucRC.Text = txtCedulaPersonaRealzaTransa.Text;
        txtCodigoDactilarRC.Text = "";

        ModalPopupExtender8.Show();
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
                    Byte[] bytes = ((byte[])(ds.Tables[0].Rows[0]["FIRMA"]));
                    string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                    ImgFirma.ImageUrl = "data:image/png;base64," + base64String;

                    Byte[] bytes1 = ((byte[])(ds.Tables[0].Rows[0]["FOTOGRAFIA"]));
                    string base64String1 = Convert.ToBase64String(bytes1, 0, bytes1.Length);
                    ImgFoto.ImageUrl = "data:image/png;base64," + base64String1;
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

    private void ConsultaRegistroCivil()
    {
        try
        {
            string sPV_Error, sMensajeError, sEtiqueta;

            string sCalle, sCodigoError, sCondicionCedulado, sConyuge, sDomicilio, sError, sEstadoCivil, sFechaCedulacion, sFechaFallecimiento,
                   sFechaMatrimonio, sFechaNacimiento, sInstruccion, sLugarNacimiento, sNUI_Out, sNacionalidad, sNombre, sNombreMadre,
                   sNombrePadre, sNumeroCasa, sProfesion, sSexo, sErrorCapa;

            byte[] sFirma, sFotografia;

            DataSet ds = (new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).DatosAccesoWebservices(out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (txtCedualRucRC.Text.Length == 0)
                    {
                        ModalPopupExtender8.Show();
                        lblMensajeRC.Text = "Tiene que ingresar el Número de Cédula o RUC.";
                        return;
                    }

                    if (txtCodigoDactilarRC.Text.Length == 0)
                    {
                        ModalPopupExtender8.Show();
                        lblMensajeRC.Text = "Tiene que Ingresar el Código Dactilar.";
                        return;
                    }


                    if (ds.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString().Length == 0 || ds.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString().Length == 0 ||
                       ds.Tables[0].Rows[0]["USUARIO"].ToString().Length == 0 || ds.Tables[0].Rows[0]["CONTRASENA"].ToString().Length == 0)
                    {
                        lblMensajeRC.Text = "Tiene que configurar los parámetros en la tabla --SIFV_PARAM_REGISTRO_CIVIL--";
                        return;
                    }

                    ClaseRegistroCIVIL.BusquedaPorNUIIndividual(ds.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString(),
                                                                ds.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString(),
                                                                ds.Tables[0].Rows[0]["USUARIO"].ToString(),
                                                                ds.Tables[0].Rows[0]["CONTRASENA"].ToString(), txtCedualRucRC.Text, txtCodigoDactilarRC.Text,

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
                                                                                                      txtCedualRucRC.Text, txtCodigoDactilarRC.Text, sNombre, sLugarNacimiento, sFechaNacimiento, sFechaCedulacion,
                                                                                                      sFechaFallecimiento, sFechaMatrimonio, sInstruccion, sProfesion, sSexo, sEstadoCivil, sNacionalidad, sDomicilio,
                                                                                                      sCalle, sNumeroCasa, sCondicionCedulado, sConyuge, sNombreMadre, sNombrePadre, sFirma, sFotografia,
                                                                                                      out sPV_Error, out sError))
                            {
                                if (sPV_Error.Length == 0)
                                {
                                    //*****CARGA LOS DATOS DEL REGISTRO CIVIL
                                    DatosRegistroCivil(txtCedualRucRC.Text, out sMensajeError, out sEtiqueta);
                                    if (sMensajeError.Length != 0)
                                    {
                                        ModalPopupExtender8.Show();
                                        // lblMensajeRC.Text = sEtiqueta + "<br>" + sMensajeError;
                                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                        if (sMensajeErrorAUDI.Length == 0)
                                        {
                                            lblMensajeRC.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + sEtiqueta;

                                            return;
                                        }
                                        else
                                        {

                                            lblMensajeRC.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                                            return;
                                        }
                                    }

                                    ModalPopupExtender8.Show();
                                    lblMensajeRC.Text = "Consulta realizada con Exito...";
                                }
                                else
                                {
                                    ModalPopupExtender8.Show();
                                    //lblMensajeRC.Text = "MENSAJE BD : GUARDAR DATOS REGISTRO CIVIL<br>" + sPV_Error;
                                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DATOS REGISTRO CIVIL", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                    if (sMensajeErrorAUDI.Length == 0)
                                    {
                                        lblMensajeRC.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + "MENSAJE BD : GUARDAR DATOS REGISTRO CIVIL " + sPV_Error;

                                        return;
                                    }
                                    else
                                    {

                                        lblMensajeRC.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                                        return;
                                    }
                                }
                            }
                            else
                            {
                                ModalPopupExtender8.Show();
                                //    lblMensajeRC.Text = "ERROR : GUARDAR DATOS REGISTRO CIVIL<br>" + sError;
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR DATOS REGISTRO CIVIL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    lblMensajeRC.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + "ERROR : GUARDAR DATOS REGISTRO CIVIL " + sError;

                                    return;
                                }
                                else
                                {

                                    lblMensajeRC.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                                    return;
                                }
                            }
                        }
                        else
                        {
                            ModalPopupExtender8.Show();
                            //lblMensajeRC.Text = "MENSAJE ERROR: REGISTRO CIVIL<br>" + sError;
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : REGISTRO CIVIL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                lblMensajeRC.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " ERROR: REGISTRO CIVIL<br>" + sError;

                                return;
                            }
                            else
                            {

                                lblMensajeRC.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                                return;
                            }

                        }
                    }
                    else
                    {
                        ModalPopupExtender8.Show();
                        // lblMensajeRC.Text = "Exception : CAPA clsRegistroCivil<br>" + sErrorCapa;
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CAPA clsRegistroCivil", sErrorCapa, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            lblMensajeRC.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + "Exception : CAPA clsRegistroCivil " + sErrorCapa;

                            return;
                        }
                        else
                        {

                            lblMensajeRC.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                            return;
                        }
                    }
                }
                else
                {
                    ModalPopupExtender8.Show();
                    lblMensajeRC.Text = "MENSAJE BD : OBTENER DATOS ACCESO<br>" + sPV_Error;
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : VERIFICA DATOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        lblMensajeRC.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " MENSAJE_BD : OBTENER DATOS ACCESO" + sPV_Error;

                        return;
                    }
                    else
                    {

                        lblMensajeRC.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                        return;
                    }
                }
            }
            else
            {
                ModalPopupExtender8.Show();
                // lblMensajeRC.Text = "ERROR : OBTENER DATOS ACCESO<br>" + sError;
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : OBTENER DATOS ACCESO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblMensajeRC.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " ERROR : OBTENER DATOS ACCESO<br>" + sError;

                    return;
                }
                else
                {

                    lblMensajeRC.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            ModalPopupExtender8.Show();

            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            /* lblMensajeRC.Text = "Exception : CONSULTA REGISTRO CIVIL<br>" + "Ha ocurrido un error al momento de Verificar la Información" + "<br>" +
                                       "Mensaje de Error: " + ex.Message + "<br>" +
                                       "Número Línea: " + linea + "<br>" +
                                       "Nombre del Archivo: " + fileName;*/
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA REGISTRO CIVIL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeRC.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : CONSULTA REGISTRO CIVIL" + ex.Message;

                return;
            }
            else
            {

                lblMensajeRC.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }

        }
    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        string sPV_Error, sExiste, sMensajeConsulta;

        try
        {
            lblMensajeRC.Text = "";

            DataSet dsConsulta = (new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).ConsultaDatos(txtCedualRucRC.Text, out sExiste, out sMensajeConsulta, out sPV_Error, out sError);
            {
                if (sExiste == "S")
                {
                    SINOMessageBox4.ShowMessage(sMensajeConsulta + "<br>" + "¿Desea realizar la consulta nuevamente?");
                }
                else
                {
                    ConsultaRegistroCivil();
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

    protected void btnBusaCuentaContable_Click(object sender, EventArgs e)
    {
        Iframe3.Attributes.Add("src", "Caja/PopupPlanCuentas.aspx?codigo=hidCodOfi&nombre=hidNomOfi&tipoCuenta=3");
        ModalPopupExtender9.OnCancelScript = "CancelarLG()";
        ModalPopupExtender9.OnOkScript = "NewExpanseOkayLG('OFI')";
        ModalPopupExtender9.Show();
    }

    protected void txtNombreCuentaContable_TextChanged(object sender, EventArgs e)
    {
        lblNombreCuentaContable.Text = txtNombreCuentaContable.Text;
    }

    protected void cmdCargarCuenta_Click(object sender, EventArgs e)
    {
        string sTipoCuenta = "";
        try
        {
            Button5.Enabled = true;
            DataSet dt = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosPlancuentasNormal(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                               ((objUsario)Session["usuarios"]).SCodSuc, "1", "3",
                                                                                               txtCuentaContable.Text, "", "C", out sError);
            lblNombreCuentaContable.Text = dt.Tables[0].Rows[0]["cue_descripcion"].ToString();
            sTipoCuenta = dt.Tables[0].Rows[0]["cue_grup_mov"].ToString().Equals("1") ? "M" : "G";
            if (sTipoCuenta.Equals("G"))
            {
                Button5.Enabled = false;
                OKMessageBox2.ShowMessage("Cuenta de Grupo Verificar");
            }
        }
        catch (Exception ex)
        {
            Button5.Enabled = false;

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS CUENTA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox2.ShowMessage(sMensajeAUDI, "Exception : DATOS CUENTA");
                return;
            }
            else
            {
                OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    r2d2 r = new r2d2();
    protected void btnImpDetalleBillCien_Click(object sender, EventArgs e)
    {
        ModalPopupExtender10.Show();
        //imprirDetalleBilletes();
        //btnNuevo_Click(null, null);
        ////cmdNuevaTransaccion_Click(null,null) ;
    }

    private void imprirDetalleBilletes()
    {
        try
        {

            clsTexto t = new clsTexto();
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\AnexoSeries_" + sIP + ".pdf";

            //********INICIO PDF*******
            System.IO.StringWriter sw = new System.IO.StringWriter();
            string html = sw.ToString();

            string pdfpath = Server.MapPath("PDFs");

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");


            Doc.SetMargins(40.0f, 40.0f, 90.0f, 60f);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 




            try
            {
                PdfWriter writer = PdfWriter.GetInstance(Doc, new System.IO.FileStream(fic, System.IO.FileMode.Create));


                Doc.Open();

                PdfContentByte cb = writer.DirectContent;

                //Bottom left coordinates followed by width, height and radius of corners
                //cb.RoundRectangle(30f, 675f, 580f, 50f, 20f);
                //cb.Stroke();

                //cb.Circle(120f, 520f, 20f);
                //cb.Stroke();

                //cb.MoveTo(118f, 520f);
                //cb.LineTo(122f, 520f);
                //cb.Stroke();
                //cb.MoveTo(120f, 518f);
                //cb.LineTo(120f, 522f);
                //cb.Stroke();




                Font letraTabla = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
                Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 16, Font.BOLD);
                Font letravalorencabeza = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
                Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
                Font letraestado = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);

                PdfPTable tcab = new PdfPTable(4);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
                tcab.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
                tcab.TotalWidth = page.Width - 120;                 //Le damos el tamaño de la tabla
                tcab.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
                tcab.HorizontalAlignment = 0;
                float[] widthstcab = new float[] { .2f, .2f, .2f, .2f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
                tcab.SetWidths(widthstcab);                            //Agregamos los anchos a nuestra tabla
                tcab.SpacingBefore = 10f;
                //tfinf.SpacingAfter = 30f;

                PdfPTable tDetSeries = new PdfPTable(6);
                tDetSeries.WidthPercentage = 100;
                tDetSeries.HorizontalAlignment = 0;
                float[] widths = new float[] { .1f, .1f, .1f, .1f, .1f, .2f };
                tDetSeries.SetWidths(widths);
                //tDetComp.SpacingAfter = 01f;

                PdfPTable tDetSeries1 = new PdfPTable(4);
                tDetSeries1.WidthPercentage = 100;
                tDetSeries1.HorizontalAlignment = 0;
                float[] widthtDetSeries1 = new float[] { .06f, .3f, .1f, .1f };
                tDetSeries1.SetWidths(widthtDetSeries1);

                PdfPTable tDetSeries50 = new PdfPTable(6);
                tDetSeries50.WidthPercentage = 100;
                tDetSeries50.HorizontalAlignment = 0;
                float[] widths50 = new float[] { .1f, .1f, .1f, .1f, .1f, .2f };
                tDetSeries50.SetWidths(widths50);

                PdfPTable ttotales = new PdfPTable(4);
                ttotales.WidthPercentage = 100;
                ttotales.TotalWidth = page.Width - 90;
                // ttotales.LockedWidth = true;
                ttotales.HorizontalAlignment = 0;
                float[] widthsttotales = new float[] { .06f, .3f, .1f, .1f };
                ttotales.SetWidths(widthsttotales);


                PdfPTable tRecuadro = new PdfPTable(3);
                tRecuadro.WidthPercentage = 100;
                tRecuadro.TotalWidth = page.Width - 90;
                float[] widthstRecuadro = new float[] { .4f, .05f, .4f };
                tRecuadro.SetWidths(widthstRecuadro);

                PdfPTable tPie = new PdfPTable(3);
                tPie.WidthPercentage = 100;
                tPie.TotalWidth = page.Width - 90;
                //tPie.LockedWidth = true;
                tPie.HorizontalAlignment = 0;
                float[] widthstNomenclatura = new float[] { .2f, .2f, .2f };
                tPie.SetWidths(widthstNomenclatura);
                tPie.SpacingBefore = 10f;
                //tfinf.SpacingAfter = 30f;

                PdfPTable tPie1 = new PdfPTable(3);
                tPie1.WidthPercentage = 90;
                tPie1.TotalWidth = page.Width - 90;
                //tPie.LockedWidth = true;
                tPie1.HorizontalAlignment = 0;
                float[] widthstNomenclatura1 = new float[] { .2f, .2f, .2f };
                tPie1.SetWidths(widthstNomenclatura1);
                tPie1.SpacingBefore = 10f;




                //PdfPCell celd = new PdfPCell(new Phrase("ANEXO No. 1", letravalorTot));
                //celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celd.HorizontalAlignment = Element.ALIGN_CENTER;
                //celd.Colspan = 4;
                //tcab.AddCell(celd);

                PdfPCell celd1 = new PdfPCell(new Phrase("DETALLE DE BILLETES DE ALTA DENOMINACION\n\n", letravalorTot));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_CENTER;
                celd1.Colspan = 4;
                tcab.AddCell(celd1);

                PdfPCell celd2a = new PdfPCell(new Phrase("Nro. Comprobante : ", letravalor));
                celd2a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab.AddCell(celd2a);

                PdfPCell celd3a = new PdfPCell(new Phrase(txtNumComprobante.Text, letravalor));
                celd3a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab.AddCell(celd3a);

                PdfPCell celd4a = new PdfPCell(new Phrase("Nro. Movimiento : ", letravalor));
                celd4a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab.AddCell(celd4a);

                PdfPCell celd5a = new PdfPCell(new Phrase(txtNumTransaccion.Text, letravalor));
                celd5a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab.AddCell(celd5a);


                PdfPCell celd6a = new PdfPCell(new Phrase("Socio : ", letravalor));
                celd6a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd6a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab.AddCell(celd6a);

                PdfPCell celd7a = new PdfPCell(new Phrase(txtNombreRealizaTransa.Text, letravalor));
                celd7a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab.AddCell(celd7a);

                PdfPCell celd8a = new PdfPCell(new Phrase("Nro. Cta. Ahorros : ", letravalor));
                celd8a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab.AddCell(celd8a);

                PdfPCell celd9a = new PdfPCell(new Phrase(" " + txtCuenta.Text, letravalor));
                celd9a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab.AddCell(celd9a);

                PdfPCell celd10a = new PdfPCell(new Phrase("Producto : ", letravalor));
                celd10a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd10a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab.AddCell(celd10a);

                PdfPCell celd11a = new PdfPCell(new Phrase(cmbProducto.SelectedItem.ToString() + "\n\n", letravalor));
                celd11a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd11a.HorizontalAlignment = Element.ALIGN_LEFT;
                celd11a.Colspan = 3;
                tcab.AddCell(celd11a);

                Doc.Add(tcab);


                //************************FIN CABECERA***********************

                //********************INICIO DETALLE*****************************


                int cabecera100 = 0;

                for (int i = 0; i < grdSeries.Rows.Count; i++)
                {
                    if (cabecera100 == 0)

                    {
                        PdfPCell celd1a = new PdfPCell(new Phrase("DETALLE DE BILLETES DE $100.00 DOLARES\n\n", letravalorencabeza));
                        celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1a.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd1a.Colspan = 6;
                        tDetSeries.AddCell(celd1a);

                        PdfPCell celd2 = new PdfPCell(new Phrase("FECHA DE TRANSACCIÓN", letravalor));
                        celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd2.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        //   celd2.Colspan = 3;
                        tDetSeries.AddCell(celd2);

                        PdfPCell celd3 = new PdfPCell(new Phrase("Nro. ID DEPOSITANTE", letravalor));
                        celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd3.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd3.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        //celd2a.Colspan = 2;
                        tDetSeries.AddCell(celd3);

                        PdfPCell celd4 = new PdfPCell(new Phrase("Nro. ID TITULAR DE LA CUENTA.", letravalor));
                        celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd4.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd4.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        //celd2a.Colspan = 2;
                        tDetSeries.AddCell(celd4);

                        PdfPCell celd5 = new PdfPCell(new Phrase("VALOR DEL DEPÓSITO", letravalor));
                        celd5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd5.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd5.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        // celd3.Colspan = 3;
                        tDetSeries.AddCell(celd5);

                        PdfPCell celd6 = new PdfPCell(new Phrase("MONTO DEP. BILLETES USD.", letravalor));
                        celd6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd6.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd6.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        tDetSeries.AddCell(celd6);

                        PdfPCell celd7 = new PdfPCell(new Phrase("Nro. DE SERIES DE LOS BILLETES", letravalor));
                        celd7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd7.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd7.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        //celd4.Colspan = 3;
                        tDetSeries.AddCell(celd7);
                    }

                    PdfPCell celd8 = new PdfPCell(new Phrase(Convert.ToDateTime(txtFecha.Text).ToShortDateString(), letravalor));
                    celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd8.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd8.UseVariableBorders = true;
                    celd8.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    celd8.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;

                    tDetSeries.AddCell(celd8);

                    PdfPCell celd9 = new PdfPCell(new Phrase(txtCedulaPersonaRealzaTransa.Text, letravalor));
                    celd9.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd9.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd9.UseVariableBorders = true;
                    celd9.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    //celd4.Colspan = 3;
                    tDetSeries.AddCell(celd9);

                    PdfPCell celd10 = new PdfPCell(new Phrase(txtNumID.Text, letravalor));
                    celd10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd10.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd10.UseVariableBorders = true;
                    celd10.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tDetSeries.AddCell(celd10);

                    PdfPCell celd11 = new PdfPCell(new Phrase(Convert.ToDecimal(txtTotalEfectivoCheques.Text).ToString("##,##0.00"), letravalor));
                    celd11.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd11.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd11.UseVariableBorders = true;
                    celd11.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    //celd4.Colspan = 3;
                    tDetSeries.AddCell(celd11);

                    PdfPCell celd12 = new PdfPCell(new Phrase(((Label)grdSeries.Rows[i].FindControl("lblValorGRDSERIES")).Text, letravalor));
                    celd12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd12.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd12.UseVariableBorders = true;
                    celd12.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tDetSeries.AddCell(celd12);

                    PdfPCell celd13 = new PdfPCell(new Phrase(((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text, letravalor));
                    celd13.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd13.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetSeries.AddCell(celd13);
                    cabecera100 = 1;
                }
                int cabecera50 = 0;
                for (int i = 0; i < grdSeries50.Rows.Count; i++)
                {
                    if (cabecera50 == 0)

                    {
                        PdfPCell celd1a = new PdfPCell(new Phrase("DETALLE DE BILLETES DE $50.00 DOLARES\n\n", letravalorencabeza));
                        celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1a.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd1a.Colspan = 6;
                        tDetSeries50.AddCell(celd1a);

                        PdfPCell celd2 = new PdfPCell(new Phrase("FECHA DE TRANSACCIÓN", letravalor));
                        celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd2.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        //   celd2.Colspan = 3;
                        tDetSeries50.AddCell(celd2);

                        PdfPCell celd3 = new PdfPCell(new Phrase("Nro. ID DEPOSITANTE", letravalor));
                        celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd3.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd3.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        //celd2a.Colspan = 2;
                        tDetSeries50.AddCell(celd3);

                        PdfPCell celd4 = new PdfPCell(new Phrase("Nro. ID TITULAR DE LA CUENTA.", letravalor));
                        celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd4.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd4.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        //celd2a.Colspan = 2;
                        tDetSeries50.AddCell(celd4);

                        PdfPCell celd5 = new PdfPCell(new Phrase("VALOR DEL DEPÓSITO", letravalor));
                        celd5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd5.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd5.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        // celd3.Colspan = 3;
                        tDetSeries50.AddCell(celd5);

                        PdfPCell celd6 = new PdfPCell(new Phrase("MONTO DEP. BILLETES USD.", letravalor));
                        celd6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd6.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd6.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        tDetSeries50.AddCell(celd6);

                        PdfPCell celd7 = new PdfPCell(new Phrase("Nro. DE SERIES DE LOS BILLETES", letravalor));
                        celd7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd7.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd7.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        //celd4.Colspan = 3;
                        tDetSeries50.AddCell(celd7);
                    }

                    PdfPCell celd8 = new PdfPCell(new Phrase(Convert.ToDateTime(txtFecha.Text).ToShortDateString(), letravalor));
                    celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd8.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd8.UseVariableBorders = true;
                    celd8.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    celd8.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;

                    tDetSeries50.AddCell(celd8);

                    PdfPCell celd9 = new PdfPCell(new Phrase(txtCedulaPersonaRealzaTransa.Text, letravalor));
                    celd9.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd9.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd9.UseVariableBorders = true;
                    celd9.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    //celd4.Colspan = 3;
                    tDetSeries50.AddCell(celd9);

                    PdfPCell celd10 = new PdfPCell(new Phrase(txtNumID.Text, letravalor));
                    celd10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd10.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd10.UseVariableBorders = true;
                    celd10.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tDetSeries50.AddCell(celd10);

                    PdfPCell celd11 = new PdfPCell(new Phrase(Convert.ToDecimal(txtTotalEfectivoCheques.Text).ToString("##,##0.00"), letravalor));
                    celd11.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd11.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd11.UseVariableBorders = true;
                    celd11.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    //celd4.Colspan = 3;
                    tDetSeries50.AddCell(celd11);

                    PdfPCell celd12 = new PdfPCell(new Phrase(((Label)grdSeries50.Rows[i].FindControl("lblValorGRDSERIES50")).Text, letravalor));
                    celd12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd12.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd12.UseVariableBorders = true;
                    celd12.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tDetSeries50.AddCell(celd12);

                    PdfPCell celd13 = new PdfPCell(new Phrase(((TextBox)grdSeries50.Rows[i].FindControl("txtSerieGRDSERIES50")).Text, letravalor));
                    celd13.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd13.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetSeries50.AddCell(celd13);
                    cabecera50 = 1;
                }

                PdfPCell celd14 = new PdfPCell(new Phrase(" ", letravalor));
                celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd14.HorizontalAlignment = Element.ALIGN_CENTER;
                celd14.Colspan = 4;
                celd14.UseVariableBorders = true;
                celd14.BorderColorTop = iTextSharp.text.BaseColor.BLACK;

                tDetSeries1.AddCell(celd14);

                Doc.Add(tDetSeries);
                Doc.Add(tDetSeries50);
                Doc.Add(tDetSeries1);

                PdfPCell celd14a = new PdfPCell(new Phrase("\nPara Constacia Firman : \n\n\n\n", letravalor));
                celd14a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd14a.HorizontalAlignment = Element.ALIGN_LEFT;
                celd14a.Colspan = 3;
                tRecuadro.AddCell(celd14a);


                PdfPCell celd15 = new PdfPCell(new Phrase("___________________________________________\n\n"
                + "PERSONA QUE REALIZA LA TRANSACCIÓN\n"
                + "NOMBRES :   " + txtNombreRealizaTransa.Text
                + "\nCI    :   " + txtNumID.Text, letravalor));
                celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd15.HorizontalAlignment = Element.ALIGN_LEFT;
                tRecuadro.AddCell(celd15);

                PdfPCell celd16 = new PdfPCell(new Phrase(" ", letravalor));
                celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd16.HorizontalAlignment = Element.ALIGN_CENTER;
                tRecuadro.AddCell(celd16);

                PdfPCell celd17 = new PdfPCell(new Phrase("___________________________________________\n\n"
                + "FUNCIONARIO DE LA COOPERATIVA\n"
                + "NOMBRES :   " + ((objUsario)Session["usuarios"]).SNomApe
                + "\nCI    :   ", letravalor));
                celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd17.HorizontalAlignment = Element.ALIGN_LEFT;
                tRecuadro.AddCell(celd17);

                Doc.Add(tRecuadro);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }

            }

            System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new System.IO.StringReader(html));

            Doc.Close();
            string path = fic;
            System.Net.WebClient client = new System.Net.WebClient();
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TABLA CALCULADA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : TABLA CALCULADA " + ex;

                return;
            }
            else
            {

                lblMensaje.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }

    protected void btnImpSeries_Click(object sender, EventArgs e)
    {
        string mensajeError, etiqueta;

        impresionBilletesAD(out mensajeError, out etiqueta);
        if (mensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                ModalPopupExtender10.Show();
                lblMensajeBilletesAD.Text = etiqueta + " " + sMensajeAUDI;
                return;
            }
            else
            {
                ModalPopupExtender10.Show();
                lblMensajeBilletesAD.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;
                return;
            }
        }
        //imprirDetalleBilletes();
    }


    protected void txtNumeroBilletes50_TextChanged(object sender, EventArgs e)
    {
        lblAUXBilletes.Text = "0";
        btnGenerarFilas50_Click(null, null);
    }

    protected void grdSeries_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int sSuma = 0;
        try
        {
            if (lblCantidadBilletes.Text == "")
            {
                lblCantidadBilletes.Text = "0";
            }
            if (e.CommandName == "eliminar100")
            {
                if (grdSeries.Rows.Count > 0)
                {
                    if (Convert.ToDecimal(grdSeries.Rows.Count - 1) < Convert.ToDecimal(lblCantidadBilletes.Text))
                    {
                        lblMensajeDesglose.Text = "El Número de Billetes de $100.00 no puede ser menor al Número ingresado en el Desglose.  " + lblCantidadBilletes.Text;
                        txtNumeroBilletes100.Text = grdSeries.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma = 100 * Convert.ToInt16(txtNumeroBilletes100.Text);
                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);
                        ModalPopupExtender6.Show();
                        return;
                    }
                    else
                    {
                        DataTable dtDetalle = (DataTable)ViewState["serie"];
                        ViewState["serie"] = dtDetalle;
                        dtDetalle.Clear();

                        for (int i = 0; i < grdSeries.Rows.Count; i++)
                        {
                            dtDetalle.Rows.Add("1",//**codigo_desglose
                                          "BILLETES",//***denominacion
                                          "100",//***valor
                                          ((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text.Trim()//***serie_billete
                                           );

                        }
                        int rowNum = int.Parse(e.CommandArgument.ToString());
                        dtDetalle.Rows.RemoveAt(rowNum);
                        ViewState["serie"] = dtDetalle;
                        grdSeries.DataSource = dtDetalle;
                        grdSeries.DataBind();
                        txtNumeroBilletes100.Text = grdSeries.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma = 100 * Convert.ToInt16(txtNumeroBilletes100.Text);
                        lblValorDesgloseSeries.Text = Convert.ToString(sSuma);
                        ModalPopupExtender6.Show();
                    }
                }
            }
        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR DETALLE DENOMINACION  $100.00", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR DETALLE DENOMINACION  $100.00");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    protected void grdSeries50_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int sSuma50 = 0;
        try
        {
            if (lblCantidadBilletes50.Text == "")
            {
                lblCantidadBilletes50.Text = "0";
            }
            if (e.CommandName == "eliminar50")
            {
                if (grdSeries50.Rows.Count > 0)
                {
                    if (Convert.ToDecimal(grdSeries50.Rows.Count - 1) < Convert.ToDecimal(lblCantidadBilletes50.Text))
                    {
                        lblMensajeDesglose.Text = "El Número de Billetes de $50.00 no puede ser menor al Número ingresado en el Desglose.  " + lblCantidadBilletes50.Text;
                        txtNumeroBilletes50.Text = grdSeries50.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma50 = 50 * Convert.ToInt16(txtNumeroBilletes50.Text);
                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);
                        ModalPopupExtender6.Show();
                        return;
                    }
                    else
                    {
                        DataTable dtDetalle50 = (DataTable)ViewState["serie50"];
                        ViewState["serie50"] = dtDetalle50;
                        dtDetalle50.Clear();

                        for (int i = 0; i < grdSeries50.Rows.Count; i++)
                        {
                            dtDetalle50.Rows.Add("2",//**codigo_desglose
                                          "BILLETES",//***denominacion
                                          "50",//***valor
                                          ((TextBox)grdSeries50.Rows[i].FindControl("txtSerieGRDSERIES50")).Text.Trim()//***serie_billete
                                           );

                        }
                        int rowNum = int.Parse(e.CommandArgument.ToString());
                        dtDetalle50.Rows.RemoveAt(rowNum);
                        ViewState["serie50"] = dtDetalle50;
                        grdSeries50.DataSource = dtDetalle50;
                        grdSeries50.DataBind();
                        txtNumeroBilletes50.Text = grdSeries50.Rows.Count.ToString();//lblCantidadBilletes.Text;
                        sSuma50 = 50 * Convert.ToInt16(txtNumeroBilletes50.Text);
                        lblValorDesgloseSeries50.Text = Convert.ToString(sSuma50);
                        ModalPopupExtender6.Show();
                    }
                }
            }
        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR DETALLE DENOMINACION  $50.00", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR DETALLE DENOMINACION  $50.00");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    #region CONTROL BILLETES AD
    private void tipoIdentificacion(out string mensajeError, out string etiqueta)
    {
        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet dtj = (new clsInformacion((objGeneral)Session["servidor"])).devuelveTipoIdentificacionIngresoSocio(out sError);
            if (sError.Length == 0)
            {
                ddlTipoIdPersonaRealizaTransa.DataSource = dtj.Tables[0];
                ddlTipoIdPersonaRealizaTransa.DataTextField = "DESCRIPCION";
                ddlTipoIdPersonaRealizaTransa.DataValueField = "CODIGO";
                ddlTipoIdPersonaRealizaTransa.DataBind();
            }
            else
            {
                etiqueta = "ERROR: TIPO IDENTIFICACION";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: TIPO IDENTIFICACION";
            mensajeError = "" + ex;
        }
    }

    private void listaDesFondos(out string mensajeError, out string etiqueta)
    {
        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet dtj = (new clsTransaccion((objGeneral)Session["servidor"])).listaDestinoFondos("33", out sPvError, out sError);
            if (sError.Length == 0)
            {
                if (sPvError.Length == 0)
                {
                    ddlDestinoFondos.DataSource = dtj.Tables[0];
                    ddlDestinoFondos.DataTextField = "descripcion_campo";
                    ddlDestinoFondos.DataValueField = "codigo_campo";
                    ddlDestinoFondos.DataBind();

                    ddlDestinoFondos_SelectedIndexChanged(null, null);
                }
                else
                {
                    etiqueta = "MENSAJE_BD: DESTINO FONDOS";
                    mensajeError = sError;
                }
            }
            else
            {
                etiqueta = "ERROR: DESTINO FONDOS";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: DESTINO FONDOS";
            mensajeError = "" + ex;
        }
    }

    private void recuperaInfoAD(string proceso, out string mensajeError, out string etiqueta)
    {
        etiqueta = "";
        mensajeError = "";
        pnlRepreApo.Enabled = false;

        grdRepreApoderado.DataSource = null;
        grdRepreApoderado.DataBind();

        if (proceso == "N")
            lblCodigoRegistroAD.Text = "";

        txtIndetificacionAD.Text = "";
        txtNombrePersonaRealizaTransa.Text = "";
        txtOrigenDenominacion.Text = "";
        ddlDestinoFondos.SelectedIndex = 0;
        txtDescripcionOtros.Text = "";
        btnGuardaAD.Enabled = true;
        btnImpSeries.Enabled = false;
        btnCerrarAD.Enabled = false;
        ddlDestinoFondos.Enabled = true;

        try
        {
            DataSet ds = (new clsTransaccion((objGeneral)Session["servidor"])).datosBilletesAD(txtNumTransaccion.Text, txtCodigo_Socio.Text, lblCodigoRegistroAD.Text.Length == 0 ? "-1" : lblCodigoRegistroAD.Text, out sPvError, out sError);
            if (sError.Length == 0)
            {
                if (sPvError.Length == 0)
                {
                    txtIndetificacionAD.Text = ds.Tables[1].Rows[0]["cedula_realiza_transa"].ToString();
                    txtNombrePersonaRealizaTransa.Text = ds.Tables[1].Rows[0]["nombre_realiza_transa"].ToString();

                    if (ds.Tables[1].Rows.Count != 0)
                    {
                        grdRepreApoderado.DataSource = ds.Tables[2];
                        grdRepreApoderado.DataBind();
                    }

                    if (proceso == "R")
                    {
                        txtOrigenDenominacion.Text = ds.Tables[0].Rows[0]["origen_denominacion"].ToString();
                        ddlDestinoFondos.SelectedValue = ds.Tables[0].Rows[0]["codigo_destino_fondos"].ToString();

                        divDescripDesFon.Visible = false;
                        txtDescripcionOtros.Text = null;
                        if (ddlDestinoFondos.SelectedValue == "4")
                        {
                            divDescripDesFon.Visible = true;
                            txtDescripcionOtros.Text = ds.Tables[0].Rows[0]["destino_fondos_descripcion"].ToString();
                        }

                        ddlDestinoFondos.Enabled = false;
                        btnGuardaAD.Enabled = false;
                        btnImpSeries.Enabled = true;
                        btnCerrarAD.Enabled = true;
                    }
                }
                else
                {
                    etiqueta = "MENSAJE_BD: DATOS BILLETES AD";
                    mensajeError = sPvError;
                }
            }
            else
            {
                etiqueta = "ERROR: DATOS BILLETES AD";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: DATOS BILLETES AD";
            mensajeError = "" + ex + txtNumTransaccion.Text + " == " + txtCodigo_Socio.Text + " == " + lblCodigoRegistroAD.Text;
        }
    }

    private void usuariosInfoContadoras(out string etiqueta, out string mensajeError)
    {
        string sPV_Error;

        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = (new clsSeguridad((objGeneral)Session["servidor"])).datosUsuContadoras(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodSuc, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    lblIpContadora.Text = ds.Tables[0].Rows[0]["IP_CONTADORA"].ToString();
                }
                else
                {
                    etiqueta = "MENSAJE_BD: INFO.USU. CONTADORA";
                    mensajeError = sError;
                }
            }
            else
            {
                etiqueta = "ERROR: INFO.USU. CONTADORA";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: INFO.USU. CONTADORA";
            mensajeError = "" + ex;
        }
    }

    private void impresionBilletesAD(out string mensajeError, out string etiqueta)
    {
        etiqueta = "";
        mensajeError = "";

        DataSet ds = new DataSet();
        try
        {
            try
            {
                ds = (new clsTransaccion((objGeneral)Session["servidor"])).datosBilletesAD(txtNumTransaccion.Text, txtCodigo_Socio.Text, lblCodigoRegistroAD.Text.Length == 0 ? "-1" : lblCodigoRegistroAD.Text, out sPvError, out sError);
                if (sError.Length == 0)
                {
                    if (sPvError.Length != 0)
                    {
                        etiqueta = "MENSAJE_BD: DATOS BILLETES AD IMPRESION";
                        mensajeError = sPvError;
                        return;
                    }
                }
                else
                {
                    etiqueta = "ERROR: DATOS BILLETES AD IMPRESION";
                    mensajeError = sError;
                    return;
                }
            }
            catch (Exception ex)
            {
                etiqueta = "Exception: DATOS BILLETES AD IMPRESION";
                mensajeError = "" + ex;
                return;
            }


            string sIP = Request.UserHostAddress;
            string fics = r.pathTemp + @"temp\Licitud_" + DateTime.Now.Ticks + ".pdf";

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(15.0f, 15.0f, 10.0f, 30);

            PdfWriter.GetInstance(Doc, new FileStream(fics, FileMode.Create));
            Doc.Open();

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            Font LetTitulo = FontFactory.GetFont(FontFactory.TIMES, 18, Font.BOLDITALIC, BaseColor.BLUE);
            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLDITALIC, BaseColor.BLUE);
            Font letraEtiquetas = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLUE);
            Font letraEtiBlack = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
            Font letraSubtitulos = FontFactory.GetFont(FontFactory.TIMES, 12, Font.NORMAL, BaseColor.WHITE);
            Font letraDeclaFondos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
            Font letraDecFonTexto = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);

            try
            {
                PdfPTable tcab = new PdfPTable(2);
                tcab.WidthPercentage = 100;
                tcab.TotalWidth = page.Width - 90;
                tcab.HorizontalAlignment = 0;
                float[] widthsCab = new float[] { .3f, .2f };
                tcab.SetWidths(widthsCab);

                PdfPTable tTit1 = new PdfPTable(1);
                tTit1.WidthPercentage = 100;
                tTit1.TotalWidth = page.Width - 90;
                tTit1.HorizontalAlignment = 0;
                float[] widthsTit1 = new float[] { .3f, };
                tTit1.SetWidths(widthsTit1);

                PdfPCell celdT1 = new PdfPCell(new Phrase("FORMULARIO", LetTitulo));
                celdT1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdT1.HorizontalAlignment = Element.ALIGN_LEFT;
                tTit1.AddCell(celdT1);

                PdfPCell celdT2 = new PdfPCell(new Phrase("PARA EL CONTROL DE BILLETES DE ALTA DENOMINACIÓN", letravalor));
                celdT2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdT2.HorizontalAlignment = Element.ALIGN_LEFT;
                tTit1.AddCell(celdT2);

                PdfPCell celda1 = new PdfPCell((tTit1));
                celda1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celda1.HorizontalAlignment = Element.ALIGN_LEFT;
                celda1.Rowspan = 2;
                tcab.AddCell(celda1);

                iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\CreaLogo.png");
                imagen.BorderWidth = 0;
                imagen.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
                float percentage = 0.0f;
                percentage = 100 / imagen.Width;
                imagen.ScalePercent(percentage * 100);
                imagen.ScaleAbsolute(120, 30);

                PdfPCell celdaImg = new PdfPCell((imagen));
                celdaImg.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaImg.HorizontalAlignment = Element.ALIGN_RIGHT;
                //celdaImg.Column =2
                celdaImg.Padding = 2f;
                celdaImg.FixedHeight = 42f;

                tcab.AddCell(celdaImg);

                PdfPCell celdaSecuencia = new PdfPCell(new Phrase("", letraEtiquetas));
                celdaSecuencia.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaSecuencia.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdaSecuencia.Padding = 2f;

                tcab.AddCell(celdaSecuencia);

                Doc.Add(tcab);
            }

            catch (Exception ex)
            {
                etiqueta = "Exception : TITULOS IMPRESIONES";
                mensajeError = "" + ex;
                return;
            }

            try
            {
                PdfPTable tDatCab = new PdfPTable(4);
                tDatCab.WidthPercentage = 100;
                tDatCab.HorizontalAlignment = 0;
                float[] widthstDatCab = new float[] { .1f, .2f, .1f, .1f };
                tDatCab.SetWidths(widthstDatCab);

                PdfPCell celdaCab = new PdfPCell(new Phrase("", letraEtiquetas));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.Colspan = 2;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);

                celdaCab = new PdfPCell(new Phrase("N° formulario:", letraEtiquetas));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);

                celdaCab = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["codigo_reg_bill_ad"].ToString(), letraEtiBlack));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);
                //---

                //---
                celdaCab = new PdfPCell(new Phrase("Agencia apertura:", letraEtiquetas));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);

                celdaCab = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["agencia_apertura"].ToString(), letraEtiBlack));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);

                celdaCab = new PdfPCell(new Phrase("Fecha transacción:", letraEtiquetas));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);

                celdaCab = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["fecha_transaccion"].ToString(), letraEtiBlack));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);
                //---

                //---
                celdaCab = new PdfPCell(new Phrase("Agencia transacción:", letraEtiquetas));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);

                celdaCab = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["agencia_transaccion"].ToString(), letraEtiBlack));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);

                celdaCab = new PdfPCell(new Phrase("Fecha impresión:", letraEtiquetas));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);

                celdaCab = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["fecha_impresion"].ToString(), letraEtiBlack));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);
                //---

                //---
                celdaCab = new PdfPCell(new Phrase("1. Identificación del titular/beneficiario de la transacción:", letraSubtitulos));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                celdaCab.Colspan = 4;
                celdaCab.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatCab.AddCell(celdaCab);
                //---

                //---
                celdaCab = new PdfPCell(new Phrase("Nombre/ Razón Social:", letraEtiquetas));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);

                celdaCab = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["nombre"].ToString(), letraEtiBlack));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdaCab.Colspan = 3;
                tDatCab.AddCell(celdaCab);
                //---

                //---
                celdaCab = new PdfPCell(new Phrase("Tipo de ID:", letraEtiquetas));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);

                celdaCab = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["descripcion"].ToString(), letraEtiBlack));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);

                celdaCab = new PdfPCell(new Phrase("No. Identificación:", letraEtiquetas));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);

                celdaCab = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["numero_identificacion"].ToString(), letraEtiBlack));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);
                //---

                //---
                for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
                {
                    celdaCab = new PdfPCell(new Phrase("Nombre Representante Legal/ Apoderado:", letraEtiquetas));
                    celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatCab.AddCell(celdaCab);

                    celdaCab = new PdfPCell(new Phrase(ds.Tables[2].Rows[i]["nombre"].ToString(), letraEtiBlack));
                    celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    celdaCab.Colspan = 3;
                    tDatCab.AddCell(celdaCab);
                    //---

                    //---
                    celdaCab = new PdfPCell(new Phrase("Tipo de ID:", letraEtiquetas));
                    celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatCab.AddCell(celdaCab);

                    celdaCab = new PdfPCell(new Phrase(ds.Tables[2].Rows[i]["descripcion"].ToString(), letraEtiBlack));
                    celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatCab.AddCell(celdaCab);

                    celdaCab = new PdfPCell(new Phrase("No. Identificación:", letraEtiquetas));
                    celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatCab.AddCell(celdaCab);

                    celdaCab = new PdfPCell(new Phrase(ds.Tables[2].Rows[i]["numero_identificacion"].ToString(), letraEtiBlack));
                    celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatCab.AddCell(celdaCab);
                    //---

                    //---
                    /*celdaCab = new PdfPCell(new Phrase("Actividad Económica:", letraEtiquetas));
                    celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tDatCab.AddCell(celdaCab);

                    celdaCab = new PdfPCell(new Phrase(ds.Tables[2].Rows[i]["actividad_economica"].ToString(), letraEtiBlack));
                    celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    celdaCab.Colspan = 3;
                    tDatCab.AddCell(celdaCab);*/
                }
                //---

                //---
                celdaCab = new PdfPCell(new Phrase("Actividad Económica:", letraEtiquetas));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);

                celdaCab = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["actividad_economica_tit"].ToString(), letraEtiBlack));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdaCab.Colspan = 3;
                tDatCab.AddCell(celdaCab);
                //---

                //---
                celdaCab = new PdfPCell(new Phrase("2. Identidad de la persona que realiza la transacción:", letraSubtitulos));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                celdaCab.Colspan = 4;
                celdaCab.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatCab.AddCell(celdaCab);
                //---

                //---
                celdaCab = new PdfPCell(new Phrase("Nombre:", letraEtiquetas));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);

                celdaCab = new PdfPCell(new Phrase(ds.Tables[1].Rows[0]["nombre_realiza_transa"].ToString(), letraEtiBlack));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);

                celdaCab = new PdfPCell(new Phrase("Tipo de ID:", letraEtiquetas));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);

                celdaCab = new PdfPCell(new Phrase(ds.Tables[1].Rows[0]["descripcion_id"].ToString(), letraEtiBlack));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);
                //---

                //---
                celdaCab = new PdfPCell(new Phrase("", letraEtiquetas));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdaCab.Colspan = 2;
                tDatCab.AddCell(celdaCab);

                celdaCab = new PdfPCell(new Phrase("No. Identificación:", letraEtiquetas));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);

                celdaCab = new PdfPCell(new Phrase(ds.Tables[1].Rows[0]["cedula_realiza_transa"].ToString(), letraEtiBlack));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);
                //---

                //---
                celdaCab = new PdfPCell(new Phrase("3. Número de serie de los billetes:", letraSubtitulos));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                celdaCab.Colspan = 4;
                celdaCab.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatCab.AddCell(celdaCab);

                PdfPTable tDatDet50 = new PdfPTable(2);
                tDatDet50.WidthPercentage = 100;
                tDatDet50.HorizontalAlignment = 0;
                float[] widthstDatDet50 = new float[] { .2f, .2f, };
                tDatDet50.SetWidths(widthstDatDet50);

                PdfPTable tDatDet100 = new PdfPTable(2);
                tDatDet100.WidthPercentage = 100;
                tDatDet100.HorizontalAlignment = 0;
                float[] widthstDatDet100 = new float[] { .2f, .2f, };
                tDatDet100.SetWidths(widthstDatDet100);

                for (int i = 0; i < ds.Tables[3].Rows.Count; i++)
                {
                    if (ds.Tables[3].Rows[i]["codigo_desglose"].ToString() == "2")
                    {
                        celdaCab = new PdfPCell(new Phrase("USD 50", letraEtiBlack));
                        celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatDet50.AddCell(celdaCab);

                        celdaCab = new PdfPCell(new Phrase(ds.Tables[3].Rows[i]["numero_serie_billetes"].ToString(), letraEtiBlack));
                        celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatDet50.AddCell(celdaCab);
                    }

                    if (ds.Tables[3].Rows[i]["codigo_desglose"].ToString() == "1")
                    {
                        celdaCab = new PdfPCell(new Phrase("USD 100", letraEtiBlack));
                        celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatDet100.AddCell(celdaCab);

                        celdaCab = new PdfPCell(new Phrase(ds.Tables[3].Rows[i]["numero_serie_billetes"].ToString(), letraEtiBlack));
                        celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                        tDatDet100.AddCell(celdaCab);
                    }
                }

                celdaCab = new PdfPCell(tDatDet50);
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_CENTER;
                celdaCab.Colspan = 2;
                tDatCab.AddCell(celdaCab);

                celdaCab = new PdfPCell(tDatDet100);
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_CENTER;
                celdaCab.Colspan = 2;
                tDatCab.AddCell(celdaCab);

                //---

                //---
                celdaCab = new PdfPCell(new Phrase("\nMonto de la transacción:", letraEtiquetas));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);

                celdaCab = new PdfPCell(new Phrase("\n" +Convert.ToDecimal(ds.Tables[0].Rows[0]["movi_total_transa"].ToString()).ToString("#####0.00"), letraEtiBlack));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);

                celdaCab = new PdfPCell(new Phrase("", letraEtiquetas));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdaCab.Colspan = 2;
                tDatCab.AddCell(celdaCab);
                //---

                //---
                celdaCab = new PdfPCell(new Phrase("Origen de la denominación:", letraEtiquetas));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);

                celdaCab = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["origen_denominacion"].ToString(), letraEtiBlack));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);

                celdaCab = new PdfPCell(new Phrase("", letraEtiquetas));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdaCab.Colspan = 2;
                tDatCab.AddCell(celdaCab);
                //---

                //---
                celdaCab = new PdfPCell(new Phrase("Destino de los fondos:", letraEtiquetas));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);

                celdaCab = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["destino_fondos_descripcion"].ToString(), letraEtiBlack));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);

                celdaCab = new PdfPCell(new Phrase("", letraEtiquetas));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdaCab.Colspan = 2;
                tDatCab.AddCell(celdaCab);
                //---

                //---
                celdaCab = new PdfPCell(new Phrase("4. Declaración de licitud de fondos", letraSubtitulos));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                celdaCab.Colspan = 4;
                celdaCab.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatCab.AddCell(celdaCab);
                //---

                //---
                celdaCab = new PdfPCell(new Phrase("ORIGEN DE LOS FONDOS", letraDeclaFondos));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.Colspan = 4;
                celdaCab.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatCab.AddCell(celdaCab);
                //---

                //---
                celdaCab = new PdfPCell(new Phrase("Declaro que los fondos entregados a la Cooperativa de Ahorro y Crédito CREA Ltda., no provienen de " +
                                                   "ninguna actividad ilícita, ligada al narcotráfico, lavado de dinero o cualquier otra actividad " +
                                                   "tipificada en la Ley Orgánica de Prevención, Detección y Erradicación del Delito de Lavado de " +
                                                   "Activos y del Financiamiento de Delitos en y el Código Orgánico Integral Penal (COIP). Igualmente, " +
                                                   "que los recursos que poseeo provienen de actividades que no se encuentran dentro de las contempladas " +
                                                   "por la Ley como ilícitas, por lo que eximo a la Cooperativa de Ahorro y Crédito CREA.Ltda., " +
                                                   "de toda responsabilidad, inclusive respecto a terceros, si esta información fuese falsa o errónea.", letraDecFonTexto));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.Colspan = 4;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);
                //---

                //---
                celdaCab = new PdfPCell(new Phrase("DESTINO DE LOS FONDOS", letraDeclaFondos));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.Colspan = 4;
                celdaCab.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatCab.AddCell(celdaCab);
                //---

                //---
                celdaCab = new PdfPCell(new Phrase("Declaro que los fondos recibidos de la Cooperativa de Ahorro y Crédito CREA.Ltda. no serán destinados " +
                                                   "a ninguna actividad ilícita, ligada al narcotráfico, lavado de dinero o cualquier otra actividad " +
                                                   "tipificada en la Ley Orgánica de Prevención, Detección y Erradicación del delito de Lavado de Activos " +
                                                   "y del Financiamiento de Delitos y en el Código Orgánico Integral Penal. (COIP)", letraDecFonTexto));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.Colspan = 4;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);
                //---

                //---
                celdaCab = new PdfPCell(new Phrase("5. Autorización", letraSubtitulos));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                celdaCab.Colspan = 4;
                celdaCab.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatCab.AddCell(celdaCab);
                //---

                //---
                celdaCab = new PdfPCell(new Phrase("Autorizo expresamente a la Cooperativa de Ahorro y Crédito CREA LTDA, a presentar este formulario " +
                                                   "como prueba irrefutable de la veracidad de las declaraciones aquí contenidas y pueda transferir o " +
                                                   "entregar esta información a autoridades competentes, organismos de control y otras instituciones o " +
                                                   "personas jurídicas, legales o reglamentarias facultadas.\n" +
                                                   "Conocedor(a) de las disposiciones de la Ley de Prevención, Detección y Erradicación del Delito de " +
                                                   "Lavado de Activos y del Financiamiento de Delitos y del Código Orgánico Integral Penal (COIP), " +
                                                   "autorizo expresamente a la Cooperativa de Ahorro y Crédito CREA Ltda., a realizar los análisis y " +
                                                   "verificaciones que considere necesarios; así como a las autoridades competentes en caso de llegar a " +
                                                   "determinar la existencia de operaciones y/o transacciones inusuales e injustificadas.", letraDecFonTexto));
                celdaCab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaCab.Colspan = 4;
                celdaCab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatCab.AddCell(celdaCab);


                Doc.Add(tDatCab);
            }
            catch (Exception ex)
            {
                etiqueta = "Exception : CABECERA IMPRESION";
                mensajeError = "" + ex;
                return;
            }

            try
            {
                Font letraFirma = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL, BaseColor.BLACK);

                PdfPTable tDatFirma = new PdfPTable(2);
                tDatFirma.WidthPercentage = 100;
                tDatFirma.HorizontalAlignment = 0;
                float[] widthstDatFirma = new float[] { .3f, .3f, };
                tDatFirma.SetWidths(widthstDatFirma);

                PdfPCell celdaFirma = new PdfPCell(new Phrase("\n\n\n________________________________________\n" +
                                                              "Firma de la persona que realiza la transacción\n" +
                                                              ds.Tables[1].Rows[0]["nombre_realiza_transa"].ToString(), letraFirma));
                celdaFirma.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaFirma.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatFirma.AddCell(celdaFirma);

                celdaFirma = new PdfPCell(new Phrase("\n\n\n________________________________________\n" +
                                                     "Funcionario de la Cooperativa CREA Ltda.\n" +
                                                     ds.Tables[0].Rows[0]["nombre_usuario"].ToString(), letraFirma));
                celdaFirma.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaFirma.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatFirma.AddCell(celdaFirma);

                Doc.Add(tDatFirma);
            }
            catch (Exception ex)
            {
                etiqueta = "Exception : FIRMA IMPRESION";
                mensajeError = "" + ex;
                return;
            }

            Doc.Close();
            string path = fics;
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
            etiqueta = "Exception: IMPRESION BILLETES AD";
            mensajeError = "";
        }
    }

    protected void ddlDestinoFondos_SelectedIndexChanged(object sender, EventArgs e)
    {
        divDescripDesFon.Visible = false;
        txtDescripcionOtros.Text = null;

        if (ddlDestinoFondos.SelectedValue == "4")
            divDescripDesFon.Visible = true;

        if (IsPostBack)
            ModalPopupExtender10.Show();
    }

    protected void btnGuardaAD_Click(object sender, EventArgs e)
    {
        string sPV_Error, destinoFondosDescripcion="", outPutCodigoAD;
        lblMensajeBilletesAD.Text = "";

        try
        {
            if (txtNumTransaccion.Text.Length == 0)
            {
                lblMensajeBilletesAD.Text = "No existe el codigo de movimiento.";
                ModalPopupExtender10.Show();
                return;
            }

            if (txtOrigenDenominacion.Text.Length == 0)
            {
                lblMensajeBilletesAD.Text = "Tiene que ingresar el oirgen de la denominacion.";
                ModalPopupExtender10.Show();
                return;
            }

            if (txtOrigenDenominacion.Text.Length < 20)
            {
                lblMensajeBilletesAD.Text = "Verifique el origen de la denominación <br> Registro minimo es de 20 caracteres.";
                ModalPopupExtender10.Show();
                return;
            }

            int icontador = txtOrigenDenominacion.Text.ToUpper().IndexOf("DEPOSITO", 0);
            int icontador1 = txtOrigenDenominacion.Text.ToUpper().IndexOf("DEPÓSITO", 0);

            if (icontador >= 0 || icontador1 >= 0)
            {
                lblMensajeBilletesAD.Text = "Error: No puede colocar la palabra DEPÓSITO";
                ModalPopupExtender10.Show();
                return;
            }

            string caracteres = "!\"·$%&/()=¿¡?'_:;,|@#€*+.1234567890";
            string palabra = txtOrigenDenominacion.Text;

            bool hayCoincidencias = (caracteres.Intersect(palabra).Count() > 0);
            if (hayCoincidencias)
            {
                lblMensajeBilletesAD.Text = "Verificar el origen de la denominación, no puede contener caracteres especiales.";
                ModalPopupExtender10.Show();
                return;
            }

            txtOrigenDenominacion.Text = txtOrigenDenominacion.Text.Replace("  ", " ");
            string sCaracter1 = "";
            string sCaracter2 = "";

            for (int i = 0; i < txtOrigenDenominacion.Text.Length; i++)
            {
                sCaracter1 = txtOrigenDenominacion.Text.Substring(i, 1) +
                             txtOrigenDenominacion.Text.Substring(i, 1) +
                             txtOrigenDenominacion.Text.Substring(i, 1);

                sCaracter2 = txtOrigenDenominacion.Text.Substring(i, 1);

                int cont = txtOrigenDenominacion.Text.ToUpper().IndexOf(sCaracter1, 0);

                if (cont >= 0)
                {
                    lblMensajeBilletesAD.Text = "Revisar el origen de la denominación, caracter " + sCaracter2 + " se repite simultaneamente. ";
                    ModalPopupExtender10.Show();
                    return;
                }
            }

            if (ddlDestinoFondos.SelectedValue == "4")
            {
                if (txtDescripcionOtros.Text.Length != 0)
                {
                    if (txtDescripcionOtros.Text.Length < 20)
                    {
                        lblMensajeBilletesAD.Text = "Verifique el destino de la denominación <br> Registro minimo es de 20 caracteres.";
                        ModalPopupExtender10.Show();
                        return;
                    }

                    destinoFondosDescripcion = txtDescripcionOtros.Text;

                    string caracDescripOtros = "!\"·$%&/()=¿¡?'_:;,|@#€*+.1234567890";
                    string palabraDescripOtros = txtDescripcionOtros.Text;

                    bool coincidencias = (caracDescripOtros.Intersect(palabraDescripOtros).Count() > 0);
                    if (coincidencias)
                    {
                        lblMensajeBilletesAD.Text = "Verificar el destino de la denominación, no puede contener caracteres especiales.";
                        ModalPopupExtender10.Show();
                        return;
                    }

                    txtDescripcionOtros.Text = txtDescripcionOtros.Text.Replace("  ", " ");
                    string sCaracterO1 = "";
                    string sCaracterO2 = "";

                    for (int i = 0; i < txtDescripcionOtros.Text.Length; i++)
                    {
                        sCaracterO1 = txtDescripcionOtros.Text.Substring(i, 1) +
                                      txtDescripcionOtros.Text.Substring(i, 1) +
                                      txtDescripcionOtros.Text.Substring(i, 1);

                        sCaracterO2 = txtDescripcionOtros.Text.Substring(i, 1);

                        int cont = txtDescripcionOtros.Text.ToUpper().IndexOf(sCaracterO1, 0);

                        if (cont >= 0)
                        {
                            lblMensajeBilletesAD.Text = "Revisar el destino de la denominación, caracter " + sCaracterO2 + " se repite simultaneamente. ";
                            ModalPopupExtender10.Show();
                            return;
                        }
                    }
                }
                else
                {
                    lblMensajeBilletesAD.Text = "Tiene que ingresar el destino de fondos.";
                    ModalPopupExtender10.Show();
                    return;
                }
            }
            else
            {
                destinoFondosDescripcion = ddlDestinoFondos.SelectedItem.ToString();
            }

            if (ddlDestinoFondos.SelectedValue == "-1")
            {
                lblMensajeBilletesAD.Text = "Tiene que seleccionar el destino de fondos.";
                ModalPopupExtender10.Show();
                return;
            }

            DataTable dt = new DataTable();
            dt.Columns.Add("CODIGO_PERSONA_REPRES");

            if (grdRepreApoderado.Rows.Count != 0)
            {
                for (int i = 0; i < grdRepreApoderado.Rows.Count; i++)
                {
                    DataRow dw = dt.NewRow();

                    dw["CODIGO_PERSONA_REPRES"] = ((Label)grdRepreApoderado.Rows[i].FindControl("lblCodigoPersonaApoGRD")).Text;

                    dt.Rows.Add(dw);
                }
            }

            if ((new clsTransaccion((objGeneral)Session["servidor"])).guardaControlBilletesAD("GRABAR", txtCodigo_Socio.Text, txtNumTransaccion.Text, txtOrigenDenominacion.Text,
                                                                      ddlDestinoFondos.SelectedValue, destinoFondosDescripcion, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                      ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                      ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                      lblCodigoRegistroAD.Text.Length == 0 ? "-1" : lblCodigoRegistroAD.Text, dt, 
                                                                      out outPutCodigoAD, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    btnGuardaAD.Enabled = false;
                    btnImpSeries.Enabled = true;
                    btnCerrarAD.Enabled = true;
                    lblCodigoRegistroAD.Text = outPutCodigoAD;
                    lblMensajeBilletesAD.Text = "La información se guardo exitosamente.";
                    ModalPopupExtender10.Show();
                    return;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: GUARDAR CONTROL AD", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        lblMensajeBilletesAD.Text = "MENSAJE_BD: GUARDAR CONTROL AD" + " " + sMensajeAUDI;
                        ModalPopupExtender10.Show();
                        return;
                    }
                    else
                    {
                        lblMensajeBilletesAD.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;
                        ModalPopupExtender10.Show();
                        return;
                    }
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: GUARDAR CONTROL AD", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblMensajeBilletesAD.Text = "ERROR: GUARDAR CONTROL AD" + " " + sMensajeAUDI;
                    ModalPopupExtender10.Show();
                    return;
                }
                else
                {
                    lblMensajeBilletesAD.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;
                    ModalPopupExtender10.Show();
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: GUARDAR CONTROL AD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeBilletesAD.Text = "Exception: GUARDAR CONTROL AD" + " " + sMensajeAUDI;
                ModalPopupExtender10.Show();
                return;
            }
            else
            {
                lblMensajeBilletesAD.Text = sEtiquetaAUDI + " " + sMensajeErrorAUDI;
                ModalPopupExtender10.Show();
                return;
            }
        }
    }

    protected void btnCerrarAD_Click(object sender, EventArgs e)
    {
        SINOMessageBox2.ShowMessage("Desea Imprimir la Papeleta", "Transacciones");
    }

    protected void btnIniciarSesion_Click(object sender, EventArgs e)
    {
        string userName, userIp, dateTiem, commentary, etiqueta, mensajeError;
        Boolean datos = false;
        lblMensajeDesglose.Text = "";
        try
        {
            usuariosInfoContadoras(out etiqueta, out mensajeError);
            if (mensajeError.Length == 0)
            {
                (new clsContadoras()).obtenerInfoContadora(lblIpContadora.Text, out userName, out userIp, out dateTiem, out commentary, out datos, out etiqueta, out mensajeError);
                if (mensajeError.Length == 0)
                {
                    if (datos == false)
                    {
                        (new clsContadoras()).AddInfoContadora(lblIpContadora.Text, ((objUsario)Session["usuarios"]).SNomApe, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina, out etiqueta, out mensajeError);
                        if (mensajeError.Length == 0)
                        {
                            ModalPopupExtender6.Show();
                            divMensajeSesion.Attributes.Add("style", "background-color:#91ed83");
                            lblMensajeSesion.Text = "Sesion Iniciada";
                            lblSesion.Text = "1";
                        }
                        else
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                ModalPopupExtender6.Show();
                                lblMensajeDesglose.Text = etiqueta + " - " + sMensajeAUDI;
                                return;
                            }
                            else
                            {
                                ModalPopupExtender6.Show();
                                lblMensajeDesglose.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                                return;
                            }
                        }
                    }
                    else
                    {
                        ModalPopupExtender6.Show();
                        lblMensajeDesglose.Text = "Contadora ocupada por el usuario : " + userName;
                    }
                }
                else
                {
                    ModalPopupExtender6.Show();
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        lblMensajeDesglose.Text = etiqueta + " - " + sMensajeAUDI;
                        return;
                    }
                    else
                    {
                        lblMensajeDesglose.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                        return;
                    }
                }
            }
            else
            {
                ModalPopupExtender6.Show();
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblMensajeDesglose.Text = etiqueta + " <br> " + mensajeError;

                    return;
                }
                else
                {
                    lblMensajeDesglose.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            ModalPopupExtender6.Show();
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CREAR SESION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeDesglose.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + "Exception : CREAR SESION" + ex;

                return;
            }
            else
            {
                lblMensajeDesglose.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }

        ModalPopupExtender6.Show();
    }

    protected void btnObtenerSeries_Click(object sender, EventArgs e)
    {
        string machineNumber, serialDate, transacctionNumber, user, etiqueta, mensajeError;
        DataTable dtSeries = new DataTable();
        int numBill100 = 0, numBill50 = 0, auxNumBil100 = 0, auxNumBill50 = 0, cont100 = 0, cont50 = 0;
        lblMensajeDesglose.Text = "";
        try
        {
            (new clsContadoras()).obtenerSeries(lblIpContadora.Text, out dtSeries, out machineNumber, out serialDate, out transacctionNumber, out user, out etiqueta, out mensajeError);
            if (mensajeError.Length == 0)
            {
                /*for (int i = 0; i < dtSeries.Rows.Count; i++)
                {
                    if (dtSeries.Rows[i]["DENOMINACION"].ToString() == "100")
                        numBill100 = numBill100 + 1;

                    if (dtSeries.Rows[i]["DENOMINACION"].ToString() == "50")
                        numBill50 = numBill50 + 1;
                }

                if (txtNumeroBilletes100.Text.Length != 0)
                    auxNumBil100 = int.Parse(txtNumeroBilletes100.Text);


                if (auxNumBil100 != numBill100)
                {
                    txtNumeroBilletes100.Text = numBill100.ToString();
                    lblAUXBilletes.Text = "0";
                    btnGenerarFilas_Click(null, null);
                }

                if (txtNumeroBilletes50.Text.Length != 0)
                    auxNumBill50 = int.Parse(txtNumeroBilletes50.Text);

                if (auxNumBill50 != numBill50)
                {
                    txtNumeroBilletes50.Text = numBill50.ToString();
                    lblAUXBilletes.Text = "0";
                    btnGenerarFilas50_Click(null, null);
                }*/

                for (int i = 0; i < dtSeries.Rows.Count; i++)
                {
                    if (dtSeries.Rows[i]["DENOMINACION"].ToString() == "100")
                    {
                        ((TextBox)grdSeries.Rows[cont100].FindControl("txtSerieGRDSERIES")).Text = dtSeries.Rows[i]["SERIAL_NUMBER"].ToString();
                        cont100 = cont100 + 1;
                    }
                }

                for (int i = 0; i < dtSeries.Rows.Count; i++)
                {
                    if (dtSeries.Rows[i]["DENOMINACION"].ToString() == "50")
                    {
                        ((TextBox)grdSeries50.Rows[cont50].FindControl("txtSerieGRDSERIES50")).Text = dtSeries.Rows[i]["SERIAL_NUMBER"].ToString();
                        cont50 = cont50 + 1;
                    }
                }

                ModalPopupExtender6.Show();
            }
            else
            {
                ModalPopupExtender6.Show();
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblMensajeDesglose.Text =etiqueta + " - " + sMensajeAUDI ;

                    return;
                }
                else
                {
                    lblMensajeDesglose.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            ModalPopupExtender6.Show();
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : OBTENER SERIE BILLETES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeDesglose.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + "Exception : OBTENER SERIE BILLETES" + ex;

                return;
            }
            else
            {
                lblMensajeDesglose.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }

    protected void btnCerrarSesion_Click(object sender, EventArgs e)
    {
        string etiqueta, mensajeError;
        lblMensajeDesglose.Text = "";
        try
        {
            //ModalPopupExtender6.Show();
            divMensajeSesion.Attributes.Add("style", "background-color:#f27e7e");
            lblMensajeSesion.Text = "Sesion Cerrada";
            lblSesion.Text = "0";

            /*(new clsContadoras()).eliminarInfoContadora(lblIpContadora.Text, out etiqueta, out mensajeError);
            if (mensajeError.Length == 0)
            {
                ModalPopupExtender6.Show();
                divMensajeSesion.Attributes.Add("style", "background-color:#f27e7e");
                lblMensajeSesion.Text = "Sesion Cerrada";
                lblSesion.Text = "0";
            }
            else
            {
                ModalPopupExtender6.Show();
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblMensajeDesglose.Text = etiqueta + " - " + sMensajeAUDI;

                    return;
                }
                else
                {
                    lblMensajeDesglose.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                    return;
                }
            }*/
        }
        catch (Exception ex)
        {
            ModalPopupExtender6.Show();
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CERRAR SESION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeDesglose.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + "Exception : CERRAR SESION" + ex;

                return;
            }
            else
            {
                lblMensajeDesglose.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }

    protected void btnRegBilletes_Click(object sender, EventArgs e)
    {
        omb_NO1ButtonPressed(null, null);
    }
    #endregion

    #region BUSCAR BANCOS SPI
    protected void ddlTipInsFinan_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodTipInsFinan.Text = ddlTipInsFinan.SelectedValue;
        CargarInstituciones();
    }
    void CargarTiposInstituciones()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsSPI(objGen)).ListarTiposInstitucionesSPI1(out sPvError, out sError);
            if (sError.Length == 0)
            {
                if (sPvError.Length == 0)
                {
                    ddlTipInsFinan.DataValueField = "CODIGO";
                    ddlTipInsFinan.DataTextField = "DESCRIPCION";
                    ddlTipInsFinan.DataSource = dt.Tables[0];
                    ddlTipInsFinan.DataBind();

                    ddlTipInsFinan_SelectedIndexChanged(null, null);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: LISTAR TIPOS INSTITUCIONES SPI1", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR TIPOS INSTITUCIONES SPI1");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: LISTAR TIPOS INSTITUCIONES SPI1", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR TIPOS INSTITUCIONES SPI1");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR TIPOS INSTITUCIONES SPI1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR TIPOS INSTITUCIONES SPI1");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    void CargarInstituciones()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsSPI(objGen)).ListarInstitucionesSPI1(txtCodTipInsFinan.Text, out sPvError, out sError);
            if (sError.Length == 0)
            {
                if (sPvError.Length == 0)
                {
                    grdBusquedaInsituciones.DataSource = dt.Tables[0];
                    grdBusquedaInsituciones.DataBind();

                    ddlInstitucion.DataValueField = "CTA_CORRIENTE";
                    ddlInstitucion.DataTextField = "NOMBRE_FINANCIERA";
                    ddlInstitucion.DataSource = dt.Tables[0];
                    ddlInstitucion.DataBind();

                    ddlInstitucion_SelectedIndexChanged(null, null);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: LISTAR INSTITUCIONES SPI1", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR INSTITUCIONES SPI1");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: LISTAR INSTITUCIONES SPI1", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR INSTITUCIONES SPI1");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR INSTITUCIONES SPI1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR INSTITUCIONES SPI1");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlInstitucion_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodInstitucion.Text = ddlInstitucion.SelectedValue;
    }
    protected void btnBuscaIns_Click(object sender, EventArgs e)
    {
        ModalPopupExtender11.Show();
    }
    protected void grdBusquedaInsituciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                ddlInstitucion.SelectedValue = ((Label)grdBusquedaInsituciones.Rows[rowNum].FindControl("lblCtaCorrienteGRDINS")).Text;
                ddlInstitucion_SelectedIndexChanged(null, null);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR INSTITUCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR INSTITUCIONES");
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
    protected void btnBuscarInstFinnaciera_Click(object sender, EventArgs e)
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsSPI(objGen)).BuscaInstitucionesSPI1(txtCodTipInsFinan.Text, txtNomBusInsFinanciera.Text, out sPvError, out sError);
            if (sError.Length == 0)
            {
                if (sPvError.Length == 0)
                {
                    grdBusquedaInsituciones.DataSource = dt.Tables[0];
                    grdBusquedaInsituciones.DataBind();

                    ModalPopupExtender11.Show();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSCAR INSTITUCIONES SPI1", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSCAR INSTITUCIONES SPI1");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR INSTITUCIONES SPI1", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR INSTITUCIONES SPI1");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR INSTITUCIONES SPI1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR INSTITUCIONES SPI1");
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


    #region LICITUD DE FONDOS MODIFICADOS
    protected void btnDatosPersrealizaTrasa_Click(object sender, EventArgs e)
    {
        string sPV_Error = "", mensajeError = "", tipoPersona;

        try
        {
            Button5.Enabled = true;
            txtNombreRealizaTransa.Text = "";

            if (txtCedulaPersonaRealzaTransa.Text.Length == 0)
            {
                OKMessageBox2.ShowMessage("Tiene que ingresar la cédula de la persona que realizar la transacción.");
                return;
            }

            if (ddlTipoIdPersonaRealizaTransa.SelectedValue == "C" || ddlTipoIdPersonaRealizaTransa.SelectedValue == "R")
            {
                (new clsValidacion()).ValidaCedulaRUC(txtCedulaPersonaRealzaTransa.Text, (objGeneral)Session["servidor"], out mensajeError);
                if (mensajeError.Length != 0)
                {
                    OKMessageBox2.ShowMessage(mensajeError, "MENSAJE: VALIDA CEDULA");
                    return;
                }
            }

            if (txtCodigo_Socio.Text.Length == 0)
            {
                OKMessageBox2.ShowMessage("No existe el código del socio.", "MENSAJE");
                return;
            }

            if (cmbProducto.SelectedValue.Length == 0)
            {
                OKMessageBox2.ShowMessage("No se ha seleccionado ningun producto, por favor revise la información.", "MENSAJE");
                return;
            }

            DataSet ds = ((new clsCaja((objGeneral)Session["servidor"])).datosPersonaRealizaTransa(txtCodigo_Socio.Text, cmbProducto.SelectedValue, txtCuenta.Text, txtCedulaPersonaRealzaTransa.Text, out tipoPersona, out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        txtNombreRealizaTransa.Text = ds.Tables[0].Rows[0]["nombre_socio"].ToString();
                        txtNombreRealizaTransa.Enabled = false;
                        lblRealizaLicitud.Text = ds.Tables[0].Rows[0]["realiza_licitud"].ToString();

                        if (ds.Tables[0].Rows[0]["realiza_licitud"].ToString() == "S")
                        {
                            if (ds.Tables[0].Rows[0]["mensaje_licitud"].ToString().Length > 0)
                            {
                                Button5.Enabled = false;
                                lblFechaLicitud.Text = ds.Tables[0].Rows[0]["fecha_licitud"].ToString();
                                OKMessageBox11.ShowMessage(ds.Tables[0].Rows[0]["mensaje_licitud"].ToString() + "<br>" + "Por favor proceda con la regularización.", "REGULARIZAR LICITUDES");
                            }
                        }
                    }
                    else
                    {
                        txtNombreRealizaTransa.Enabled = true;
                        OKMessageBox2.ShowMessage("No existe información con la indentificación ingresada, por favor ingrese los datos de forma manual.", "MENSAJE");
                    }
                    if (ddlTipoIdPersonaRealizaTransa.SelectedValue != "C" && ddlTipoIdPersonaRealizaTransa.SelectedValue != "R")
                    {
                        txtNombreRealizaTransa.Enabled = true;
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS PERSONA REALIZA TRANSA", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox2.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS PERSONA REALIZA TRANSA");
                        return;
                    }
                    else
                    {
                        OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS PERSONA REALIZA TRANSA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox2.ShowMessage(sMensajeAUDI, "ERROR : DATOS PERSONA REALIZA TRANSA");
                    return;
                }
                else
                {
                    OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS PERSONA REALIZA TRANSA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox2.ShowMessage(sMensajeAUDI, "Exception : DATOS PERSONA REALIZA TRANSA");
                return;
            }
            else
            {
                OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void omb11_OkButtonPressed(object sender, EventArgs args)
    {
        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "LICITUDES", "NuevaPestana('" + txtCodigo_Socio.Text + "','" + Convert.ToDateTime(lblFechaLicitud.Text).ToString("dd/MM/yyyy") + "');", true);
    }

    protected void ddlTipoIdPersonaRealizaTransa_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlTipoIdPersonaRealizaTransa.SelectedValue == "R")
        {
            ddlTipoIdPersonaRealizaTransa.SelectedValue = "C";

            OKMessageBox2.ShowMessage("No se puede seleccionar el tipo RUC, por favor reseleccione otro identificación.", sEtiquetaAUDI);
            return;
        }
    }
    #endregion
}
