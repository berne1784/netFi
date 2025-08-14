using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using System.Data;
using System.IO;
using CapaDeDatosTarjetasCredito;
using System.Diagnostics;
using CapaDeValidacion;
using System.Net;
using iTextSharp.text.pdf;
using iTextSharp.text;
using CapaDeDatos;
using Ionic.Zip;

public partial class Default3 : System.Web.UI.Page
{

    FileInfo[] fileInfo;


    // string sCodigoOpcion = "M1_MAN_PROV";
    // string sSubCodigo = "INFORMACION";
    const string CODIGO_OPCION = "TC_APRODACION_SOLICITUD";

    string sError, sPVError, sMensaje = "", sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    string Sysdate = System.DateTime.Now.ToString("dd/MM/yyyy");



    r2d2 r = new r2d2();
    protected void Page_Load(object sender, EventArgs e)
    {
        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb2_OkButtonPressed);

        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);


        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            CargarCredenciales(out sMensajeError, out sEtiqueta);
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

            txtCodigoSocio.Text = Request["codigoSocio"].ToString();
            txtNumSolicitud.Text = Request["codigoSolicitud"].ToString();
            lblEstado.Text = Request["estadoSolicitud"].ToString();
            lblModulo.Text = Request["modulo"].ToString();
            #region VINCULADOS RIESGOS
            try
            {
                lblVinculado.Text = Request["vinculado"].ToString();
            }
            catch (Exception ex)
            {
                lblVinculado.Text = "";
            }
            #endregion

            if (lblModulo.Text.Equals("TM"))
            {
                lblMostrar.Text = Request["modelo"].ToString();
                tituloAN.InnerText = "Aprobación Tarjeta Crédito Modelo";
            }
            ddlEstados.Enabled = true;
            divCupoAprobado.Visible = true;
            divCupoPreaprobado.Visible = false;

            if (lblModulo.Text == "SO")
            {
                tituloAN.InnerText = "Negación Solicitud Tarjetas de Crédito";
                divCupoAprobado.Visible = false;
            }

            //--CO = Consejo
            if (lblModulo.Text == "AP" || lblModulo.Text == "CO")
            {
                tituloAN.InnerText = "Aprobación Tarjeta Crédito";
            }

            if (lblMostrar.Text != "")
                divCupoPreaprobado.Visible = true;

            #region VINCULADOS RIESGOS
            estados(lblModulo.Text, out sMensajeError, out sEtiqueta);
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

            if (lblVinculado.Text == "S")
            {
                ddlEstados.SelectedValue = "V";
                //ddlEstados.Enabled = false;
            }
            #endregion

            if (txtNumSolicitud.Text.Length > 0 && txtCodigoSocio.Text.Length > 0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                DataSet dtProv = (new clsProcedimientosTarjetasCredito(objGen)).ObtenerSolicitudParaAprobacion(objUse.SCodigoEmp, txtCodigoSocio.Text, txtNumSolicitud.Text, lblEstado.Text, out sError);
                if (sError.Length == 0)
                {
                    if (dtProv.Tables[0].Rows.Count > 0)
                    {
                        txtBin.Text = dtProv.Tables[0].Rows[0]["BIN"].ToString();
                        txtMarca.Text = dtProv.Tables[0].Rows[0]["MARCA"].ToString();
                        txtCupoSolicitado.Text = dtProv.Tables[0].Rows[0]["cupo_solicitado"].ToString();

                        if (lblModulo.Text.Equals("TM"))
                        {
                            DataSet dsCupo = ((new clsInformacion(objGen)).CargarDatosSql("select trm.CUPO_ASIGNADO from COOPCREA.TC_RESULTADO_MODELO trm WHERE CODIGO_SOCIO = " + txtCodigoSocio.Text + " ORDER BY trm.ID_RESULTADO DESC  FETCH FIRST 1 ROW ONLY", out sError));
                            string cupo = Convert.ToString(dsCupo.Tables[0].Rows[0][0]);

                            txtCupoPreaprobado.Text = cupo;
                        }
                        else
                            txtCupoPreaprobado.Text = dtProv.Tables[0].Rows[0]["CUPO_APROBADO"].ToString();

                        lblIdentificacion.Text = dtProv.Tables[0].Rows[0]["IDENTIFICACION"].ToString();
                        lblCodigoSocioTarjeta.Text = dtProv.Tables[0].Rows[0]["CODIGO_CLIENTE_CAPTEC"].ToString();
                        lblCuentaSocio.Text = dtProv.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString();
                        lblNombreNuevoPlastico.Text = dtProv.Tables[0].Rows[0]["NOMBRE_PLASTICO"].ToString();
                        lblCodigoVendedor.Text = dtProv.Tables[0].Rows[0]["VENDEDOR"].ToString();
                        lblAfinidad.Text = dtProv.Tables[0].Rows[0]["AFINIDAD"].ToString();
                        lblModoDebito.Text = dtProv.Tables[0].Rows[0]["MODO_DEBITO"].ToString();
                        lblFormaPago.Text = dtProv.Tables[0].Rows[0]["forma_pago"].ToString();
                        lblCodUsuEjecutivo.Text = dtProv.Tables[0].Rows[0]["codigo_usuario_ejecutivo"].ToString();
                        lblNumCelularEje.Text = dtProv.Tables[0].Rows[0]["usu_celular"].ToString();
                        lblTipoSolicitud.Text = dtProv.Tables[0].Rows[0]["tipo_solicitud"].ToString();

                        if (lblEstado.Text == "P")
                        {
                            ddlEstados.Enabled = false;
                            ddlEstados.SelectedValue = "N";
                        }

                        //--Si la solicitud fue emitida y asignada a R=Revision por Modelo de TC
                        if (lblTipoSolicitud.Text == "M")
                        {
                            txtCupoAprobado.Text = dtProv.Tables[0].Rows[0]["cupo_aprobado"].ToString();
                            txtCupoAprobado.Enabled = false;
                        }
                        else
                        {
                            txtCupoAprobado.Enabled = true;
                        }

                        #region VINCULADOS RIESGOS
                        if (lblModulo.Text == "CO")
                        {
                            txtCupoAprobado.Text = dtProv.Tables[0].Rows[0]["cupo_aprobado"].ToString();
                            txtCupoAprobado.Enabled = false;
                        }
                        #endregion
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("No existe información");
                        return;
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: LISTA SOLICITUD", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: LISTA SOLICITUD");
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

    #region VINCULADOS RIESGOS
    private void estados(string modulo, out string mensajeError, out string etiqueta)
    {
        etiqueta = "";
        mensajeError = "";

        try
        {
            DataTable dt = new DataTable("ESTADOS");

            dt.Columns.Add("CODIGO");
            dt.Columns.Add("DESCRIPCION");

            if (modulo != "CO")
            {
                if (lblVinculado.Text != "S")
                {
                    DataRow dw = dt.NewRow();
                    dw["CODIGO"] = "0";
                    dw["DESCRIPCION"] = "-seleccionar--";
                    dt.Rows.Add(dw);

                    dw = dt.NewRow();
                    dw["CODIGO"] = "A";
                    dw["DESCRIPCION"] = "APROBADO";
                    dt.Rows.Add(dw);

                    dw = dt.NewRow();
                    dw["CODIGO"] = "N";
                    dw["DESCRIPCION"] = "NEGADO";
                    dt.Rows.Add(dw);

                    dw = dt.NewRow();
                    dw["CODIGO"] = "D";
                    dw["DESCRIPCION"] = "DEVOLUCIÓN";
                    dt.Rows.Add(dw);
                }
                else
                {
                    DataRow dw = dt.NewRow();

                    dw = dt.NewRow();
                    dw["CODIGO"] = "V";
                    dw["DESCRIPCION"] = "VINCULADO";
                    dt.Rows.Add(dw);

                    dw = dt.NewRow();
                    dw["CODIGO"] = "N";
                    dw["DESCRIPCION"] = "NEGADO";
                    dt.Rows.Add(dw);
                }

                ddlEstados.DataTextField = "DESCRIPCION";
                ddlEstados.DataValueField = "CODIGO";

                ddlEstados.DataSource = dt;
                ddlEstados.DataBind();
            }
            else
            {
                DataRow dw = dt.NewRow();

                dw["CODIGO"] = "0";
                dw["DESCRIPCION"] = "-seleccionar--";
                dt.Rows.Add(dw);

                dw = dt.NewRow();
                dw["CODIGO"] = "A";
                dw["DESCRIPCION"] = "APROBADO";
                dt.Rows.Add(dw);

                dw = dt.NewRow();
                dw["CODIGO"] = "N";
                dw["DESCRIPCION"] = "NEGADO";
                dt.Rows.Add(dw);

                ddlEstados.DataTextField = "DESCRIPCION";
                ddlEstados.DataValueField = "CODIGO";

                ddlEstados.DataSource = dt;
                ddlEstados.DataBind();
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: ESTADOS";
            mensajeError = "" + ex;
        }
    }
    #endregion

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        if (ddlEstados.SelectedValue == "0")
        {
            OKMessageBox1.ShowMessage("Tiene que seleccionar un estado.");
            return;
        }

        #region APROBADO
        if (ddlEstados.SelectedValue == "A")
        {
            if (txtCupoAprobado.Text.Length <= 0)
            {
                OKMessageBox1.ShowMessage("El cupo no puede estar vacio");
                return;
            }
            double esNumerico = 0.0;

            if (!double.TryParse(txtCupoAprobado.Text, out esNumerico))
            {
                OKMessageBox1.ShowMessage("El cupo aprobado es un campo numerico");
                return;
            }

            if (esNumerico <= 0)
            {
                OKMessageBox1.ShowMessage("El cupo aprobado debe ser mayor a cero");
                return;
            }

            if (txtCupoAprobado.Text.Trim().Length != 0)
            {
                if (Convert.ToDecimal(txtCupoAprobado.Text) <= 0)
                {
                    OKMessageBox1.ShowMessage("El cupo tiene que ser mayor a cero");
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el cupo aprobado");
                return;
            }

            if (txtObservacion.Text.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones");
                return;
            }

            omb_SI1ButtonPressed(sender, e);
        }
        #endregion

        #region NEGADO
        if (ddlEstados.SelectedValue == "N")
            SINOMessageBox2.ShowMessage("¿Desea negar la solicitud de tarjeta de crédito?");
        #endregion

        #region DEVOLUCION
        if (ddlEstados.SelectedValue == "D")
        {
            try
            {
                string sError, sPVError;
                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];

                bool r = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).AprobarNegarSolicitudTarjetaCredito(objUse.SCodigoEmp, txtCodigoSocio.Text, txtNumSolicitud.Text, txtObservacion.Text, "0", objUse.SCodigoUser, ddlEstados.SelectedValue, lblModulo.Text, objUse.SCodSuc, objUse.SCodAge, objUse.SNombreMaquina, out sPVError, out sError);
                if (!r)
                {
                    if (sError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sError);
                        return;
                    }
                    if (sPVError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sPVError);
                        return;
                    }
                }

                btnGuardar.Enabled = false;

                OKMessageBox1.ShowMessage("El proceso se ejecuto correctamente");

                envioSMS(((objUsario)Session["usuarios"]).SCodigoUser, lblNumCelularEje.Text, txtNumSolicitud.Text, "PENDIENTE");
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de aprobar : APROBAR SOLICITUD TARJETA CRÉDITO..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : Aprobar solicitud tarjeta crédito");
                return;
            }
        }
        #endregion

        #region VINCULADO
        if (ddlEstados.SelectedValue == "V")
        {
            try
            {
                if (txtCupoAprobado.Text.Length <= 0)
                {
                    OKMessageBox1.ShowMessage("El cupo no puede estar vacio");
                    return;
                }
                double esNumerico = 0.0;

                if (!double.TryParse(txtCupoAprobado.Text, out esNumerico))
                {
                    OKMessageBox1.ShowMessage("El cupo aprobado es un campo numerico");
                    return;
                }

                if (esNumerico <= 0)
                {
                    OKMessageBox1.ShowMessage("El cupo aprobado debe ser mayor a cero");
                    return;
                }

                if (txtCupoAprobado.Text.Trim().Length != 0)
                {
                    if (Convert.ToDecimal(txtCupoAprobado.Text) <= 0)
                    {
                        OKMessageBox1.ShowMessage("El cupo tiene que ser mayor a cero");
                        return;
                    }

                    if (Convert.ToDecimal(txtCupoAprobado.Text) > Convert.ToDecimal(txtCupoSolicitado.Text))
                    {
                        OKMessageBox1.ShowMessage("El Cupo aprobado no puede ser mayor al cupo solicitado.");
                        return;
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar el cupo aprobado");
                    return;
                }

                if (txtObservacion.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones");
                    return;
                }


                string sError, sPVError;
                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];

                bool r = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).AprobarNegarSolicitudTarjetaCredito(objUse.SCodigoEmp, txtCodigoSocio.Text, txtNumSolicitud.Text, txtObservacion.Text, txtCupoAprobado.Text, objUse.SCodigoUser, ddlEstados.SelectedValue, lblModulo.Text, objUse.SCodSuc, objUse.SCodAge, objUse.SNombreMaquina, out sPVError, out sError);
                if (!r)
                {
                    if (sError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sError);
                        return;
                    }
                    if (sPVError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sPVError);
                        return;
                    }
                }

                OKMessageBox1.ShowMessage("La información se guardo exitosamente");
                btnGuardar.Enabled = false;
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de aprobar : TARJETA CRÉDITO VINCULADO" + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : Aprobar solicitud tarjeta crédito");
                return;
            }
        }
        #endregion
    }

    protected void btnNegar_Click(object sender, EventArgs e)
    {
        SINOMessageBox2.ShowMessage("¿Desea negar la solicitud de tarjeta de crédito?");
    }


    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {

        try
        {
            string sError, sPVError, sCodigoClienteCaptec, vinculado, tipoVinculado;
            int tieneTarjeta = 0;
            string sMensajeError, sEtiqueta; //WS_CAPTEC
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];


            bool r = false;
            //--Valida si el Socio tiene registrado una Tarjeta
            string sErrorValidaSol;
            DataSet dsSolicitudSocio = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).ValidaSocioTieneTC(txtCodigoSocio.Text, "1", out sErrorValidaSol);
            if (sErrorValidaSol.Length != 0)
            {
                OKMessageBox1.ShowMessage("Ha ocurrido un error al consultar si el Socio tiene una Solicitud Vigente", "VALIDA SOLICITUD");
                return;
            }
            else
            {
                tieneTarjeta = int.Parse(dsSolicitudSocio.Tables[0].Rows[0]["TIENE_TARJETA"].ToString());
            }

            #region VINCULADOS RIESGOS
            if (lblModulo.Text != "CO")
            {
                DataSet dsValSocio = (new clsProcedimientosValidacion((objGeneral)Session["servidor"])).verificaSociosVinculado(txtCodigoSocio.Text, out vinculado, out tipoVinculado, out sPVError, out sError);
                if (sError.Length == 0)
                {
                    if (sPVError.Length == 0)
                    {
                        if (vinculado == "S")
                        {
                            OKMessageBox1.ShowMessage("El socio es vinculado no puede continuar con el proceso");
                            return;
                        }
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: VERIFICA SOCIO VINCULADO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: VERIFICA SOCIO VINCULADO");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: VERIFICA SOCIO VINCULADO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: VERIFICA SOCIO VINCULADO");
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

            //--Validamos si el socio esta creado en CAPTEC
            ConsultarClienteTarjeta(lblIdentificacion.Text, out sCodigoClienteCaptec, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                if (sMensajeError == "OK" && tieneTarjeta > 0)
                {
                    OKMessageBox1.ShowMessage("El socio " + txtCodigoSocio.Text + " ya se encuentra registrado. Codigo CAPTEC: " + sCodigoClienteCaptec, sEtiqueta);
                    return;
                }
                else if (sMensajeError == "OK" && tieneTarjeta == 0)
                {
                    lblCodigoSocioTarjeta.Text = sCodigoClienteCaptec;
                    r = CrearTarjeta();
                }
                else
                {
                    if (crearClienteCaptec(out sCodigoClienteCaptec))
                    {
                        lblCodigoSocioTarjeta.Text = sCodigoClienteCaptec;
                        r = CrearTarjeta();
                    }
                    else
                    {
                        return;
                    }
                }
            }

            if (!r)
            {
                return;
            }

            r = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).AprobarNegarSolicitudTarjetaCredito(objUse.SCodigoEmp, txtCodigoSocio.Text, txtNumSolicitud.Text, txtObservacion.Text, txtCupoAprobado.Text, objUse.SCodigoUser, ddlEstados.SelectedValue, lblModulo.Text, objUse.SCodSuc, objUse.SCodAge, objUse.SNombreMaquina, out sPVError, out sError);
            if (!r)
            {
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: APROBAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: APROBAR");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                if (sPVError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: APROBAR", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: APROBAR");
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
                envioSMS(((objUsario)Session["usuarios"]).SCodigoUser, lblNumCelularEje.Text, txtNumSolicitud.Text, "APROBADO");

                btnGuardar.Enabled = false;
                btnNegar.Enabled = false;
                OKMessageBox2.ShowMessage("Tarjeta generada con exito.");
                return;
            }
            //generarPDFs(txtNumSolicitud.Text);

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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de aprobar : APROBAR SOLICITUD TARJETA CRÉDITO..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea, "Exception : Aprobar solicitud tarjeta crédito");
            return;
        }
    }

    void omb2_OkButtonPressed(object sender, EventArgs args)
    {
        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "CANCELAR", "cancel();", true);
    }

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        //DESEA EFECTUAR OTRA OPERACIÓN?
    }

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        try
        {
            string sError, sPVError;
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            bool r = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).AprobarNegarSolicitudTarjetaCredito(objUse.SCodigoEmp, txtCodigoSocio.Text, txtNumSolicitud.Text, txtObservacion.Text, "0", objUse.SCodigoUser, ddlEstados.SelectedValue, lblModulo.Text, objUse.SCodSuc, objUse.SCodAge, objUse.SNombreMaquina, out sPVError, out sError);
            if (!r)
            {
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError);
                    return;
                }
                if (sPVError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sPVError);
                    return;
                }
            }

            envioSMS(((objUsario)Session["usuarios"]).SCodigoUser, lblNumCelularEje.Text, txtNumSolicitud.Text, "NEGADA");

            if (lblModulo.Text == "SO" || lblModulo.Text == "CO")
            {
                OKMessageBox2.ShowMessage("Solicitud de tarjeta negada");
            }
            else
            {
                if (lblModulo.Text.Equals("TM"))
                {
                    string url = "TCListadoParaAproModelo.aspx";
                    Response.Redirect(url);
                }
                else
                {
                    string url = "TCListadoParaAprobacion.aspx";
                    Response.Redirect(url);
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de aprobar : APROBAR SOLICITUD TARJETA CRÉDITO..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea, "Exception : Aprobar solicitud tarjeta crédito");
            return;
        }
    }



    void omb_NO2ButtonPressed(object sender, EventArgs args)
    {
        //DESEA EFECTUAR OTRA OPERACIÓN?
    }


    private void CargarCredenciales(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sError, sPVError;

        try
        {
            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarCredenciales("1", out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    lblURL.Text = ds.Tables[0].Rows[0]["URL"].ToString();
                    lblUsuario.Text = ds.Tables[0].Rows[0]["USUARIO"].ToString();
                    lblContrasena.Text = ds.Tables[0].Rows[0]["CONTRASENA"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : CREDENCIALES";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : CREDENCIALES";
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

            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }


    protected bool CrearTarjeta()
    {
        string sMensajeError, sEtiqueta, sDatos = "", sPVError, sError, sMensaje, sMensajeErrorWebServices, sNumeroTarjeta, sSecuenciaCoop;

        try
        {
            if (lblCodigoSocioTarjeta.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el codigo del cliente. Verifique la información.");
                return false;
            }

            if (txtCodigoSocio.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del socio.");
                return false;
            }

            if (lblCuentaSocio.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la cuenta del socio.");
                return false;
            }

            if (lblNombreNuevoPlastico.Text.Length == 0 || lblCodigoVendedor.Text.Length == 0 || txtBin.Text.Length == 0 || lblAfinidad.Text.Length == 0 ||
                txtCupoAprobado.Text.Length == 0 || lblModoDebito.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que completar la información de la tarjeta. Verifique los datos");
                return false;
            }


            sDatos = lblCodigoSocioTarjeta.Text + "|" + ((objUsario)Session["usuarios"]).SCodSuc + "|" + lblCodigoVendedor.Text + "|" + lblNombreNuevoPlastico.Text +
                  "|" + txtBin.Text + "|" + lblAfinidad.Text + "|" + txtCupoAprobado.Text + "|" + lblModoDebito.Text;


            //---GUARDAMOS LA TRAMA ENTRADA AL WEB SERVICES
            GuardarTramasEntrada(lblIdentificacion.Text, "CREAR TARJETA", sDatos, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return false;
            }
            //---


            bool r = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CrearTarjeta("GRABAR", ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser, txtCodigoSocio.Text, lblCodigoSocioTarjeta.Text,
                                                                                                    ((objUsario)Session["usuarios"]).SCodSuc, lblCodigoVendedor.Text, lblNombreNuevoPlastico.Text, txtBin.Text, lblAfinidad.Text, txtCupoAprobado.Text,
                                                                                                    lblModoDebito.Text, "0000", lblCuentaSocio.Text, ((objUsario)Session["usuarios"]).SNombreMaquina, lblFormaPago.Text,

                                                                                                    //--DATOS WEB SERVICES
                                                                                                    lblURL.Text + "servicio_tarjeta_principal.php?wsdl", lblUsuario.Text, lblContrasena.Text, sDatos, out sNumeroTarjeta, out sMensaje, out sMensajeErrorWebServices,
                                                                                                    out sSecuenciaCoop, out sPVError, out sError);
            if (!r)
            {
                if (sMensajeErrorWebServices.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorWebServices, "MENSAJE WS");
                    GuardarTramasSalida(lblIdentificacion.Text, "CREAR TARJETA", sDatos, "MENSAJE WS " + sMensajeErrorWebServices, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    }
                }

                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, sEtiqueta);
                }

                if (sPVError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sPVError, sEtiqueta);
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CREAR TARJETA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    }
                }
                return false;
            }

            GuardarTramasSalida(lblIdentificacion.Text, "CREAR TARJETA", sDatos, sMensaje + " SEC: " + sSecuenciaCoop, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return false;
            }

            ActualizarTarjeta(sSecuenciaCoop, sNumeroTarjeta, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return false;
            }

            //OKMessageBox1.ShowMessage(sMensaje);
            return true;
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

            GuardarTramasSalida(lblIdentificacion.Text, "CREAR TARJETA", sDatos, "Exception : CREAR TARJETA" + ex.Message, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return false;
            }

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CREA TARJETA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CREA TARJETA");
                return false;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return false;
            }
        }
    }


    private void ActualizarTarjeta(string sSecuenciaCoop, string sNumeroTarjeta, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            if ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).ActualizaTarjeta(((objUsario)Session["usuarios"]).SCodigoEmp, sSecuenciaCoop, sNumeroTarjeta, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : ACTUALIZAR TARJETA";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : ACTUALIZAR TARJETA";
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ACTUALIZAR TARJETA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ACTUALIZAR TARJETA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    #region GUARDAR TRAMAS
    private void GuardarTramasEntrada(string sIdentificaccion, string sMetodoCadena, string sCadena, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            if ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).GuardaTramaEntrada(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                        sIdentificaccion, sMetodoCadena, sCadena, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR TRAMAS ENTRADA";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR TRAMAS ENTRADA";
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

            sEtiqueta = "GIARDAR TRAMAS ENTRADA";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void GuardarTramasSalida(string sIdentificaccion, string sMetodoCadena, string sCadena, string sMensajeErrorTrama, out string sMensajeError, out string sEtiqueta, string sCodigoSocio = "-1", string codigoClienteCaptec = "-1")
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            if ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).GuardaTramaSalida(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                        sIdentificaccion, sMetodoCadena, sCadena, sMensajeErrorTrama, sCodigoSocio, codigoClienteCaptec, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR TRAMAS SALIDA";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR TRAMAS SALIDA";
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

            sEtiqueta = "GIARDAR TRAMAS SALIDA";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }
    #endregion

    protected void generarPDFs(string codigoSolicitud)
    {
        ZipFile zip = new ZipFile();
        r2d2 r = new r2d2();
        string sIP = Request.UserHostAddress;
        string sNombreDocumento = "TCredAprobacion_" + sIP + "_" + ((objUsario)Session["usuarios"]).SCodigoUser + ".zip";
        string sRutaZip = r.pathTemp + @"temp\" + sNombreDocumento;

        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            string pdfTemplate = r.pathTemp + @"pdf\TARIFARIO_MASTERCARD.pdf";

            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(pdfTemplate);

            if (buffer != null)
            {
                zip.AddFile(pdfTemplate, "");
            }

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Error: Recuperar Tarifario " + ex.Message, "Atención");
            return;
        }

        try
        {
            char cValor = '0';
            string fic = r.pathTemp + @"temp\ContrTarjertaCred_" + sIP + "_" + codigoSolicitud + ".pdf";

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt;

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            iTextSharp.text.Document Doc = new Document(PageSize.A4, 10f, 10f, 70f, 95f);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter pdfWriter = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            pdfWriter.PageEvent = new ITextEvents();
            Doc.Open();
            try
            {
                //iTextSharp.text.FontFactory.GetFont("Consolas", 9, iTextSharp.text.Font.NORMAL)
                Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 13, Font.BOLD);
                Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.BOLD);
                Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL);
                Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font letraTitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD | Font.UNDERLINE);
                Font letraAzul = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.NORMAL);

                Font letraBold = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 10, Font.BOLD);
                Font letraBold1 = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 10, Font.BOLD);
                Font letraNormal = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 10, Font.NORMAL);

                Font letraBoldCurs = FontFactory.GetFont(FontFactory.TIMES_ITALIC, 8, Font.BOLD);
                Font letraNormalCurs = FontFactory.GetFont(FontFactory.TIMES_ITALIC, 8, Font.NORMAL);

                PdfPTable tsolIng = new PdfPTable(2);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
                tsolIng.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
                tsolIng.TotalWidth = page.Width - 80;                 //Le damos el tamaño de la tabla
                                                                      // tsolIng.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
                tsolIng.HorizontalAlignment = 0;
                float[] widthstsolIng = new float[] { .004f, .10f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
                tsolIng.SetWidths(widthstsolIng);                            //Agregamos los anchos a nuestra tabla


                PdfPTable tfinf8 = new PdfPTable(2);
                tfinf8.WidthPercentage = 100;
                tfinf8.TotalWidth = page.Width - 100;
                tfinf8.HorizontalAlignment = 0;
                float[] widths8 = new float[] { .7f, .4f };
                tfinf8.SetWidths(widths8);
                tfinf8.SpacingAfter = 20f;


                PdfPTable tsolIng1 = new PdfPTable(2);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
                tsolIng1.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
                tsolIng1.TotalWidth = page.Width - 90;                 //Le damos el tamaño de la tabla
                                                                       // tsolIng.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
                tsolIng1.HorizontalAlignment = 0;
                float[] widthstsolIng1 = new float[] { .004f, .10f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
                tsolIng1.SetWidths(widthstsolIng1);                            //Agregamos los anchos a nuestra tabla


                //string sDia = Convert.ToDateTime(lblFechaApertura.Text).Day.ToString();
                //string sMes = Convert.ToDateTime(lblFechaApertura.Text).ToString("MMMM");
                //string sAnio = Convert.ToDateTime(lblFechaApertura.Text).Year.ToString();

                ////----------------------------------------------------------------////

                sError = "";
                string sNombre, sID, sPVError;

                dt = (new clsInformacion(objGen)).p_obtiene_socios_gen(txtCodigoSocio.Text, objUse.SCodigoEmp, out sError);

                string scodigo_sucursal_cuenta = "";

                DataSet dstjc = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).recuperaDatosSolicitud("1", txtCodigoSocio.Text, codigoSolicitud, out sError);

                DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad from sifv_sucursales WHERE codigo_sucursal =" + objUse.SCodSuc, out sError));
                string sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString();

                DataSet dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, usu_cargo cargo " +
                                                                    "from sifv_usuarios_sistema where  (codigo_sucursal  in (select v.codigo_sucursal from sifv_ventanillas_sucursales v " +
                                                                    "where v.codigo_ventanilla = " + dt.Tables[0].Rows[0]["sucursal_origen"].ToString() + " union " +
                                                                    "select  " + dt.Tables[0].Rows[0]["sucursal_origen"].ToString() + " codigo_ventanilla from dual )) and trim(upper(usu_cargo)) like case when(select count(v.codigo_sucursal) " +
                                                                    "from sifv_ventanillas_sucursales v where v.codigo_ventanilla = " + dt.Tables[0].Rows[0]["sucursal_origen"].ToString() + " ) > 0 then  '%SUPERVISOR DE VENTANILLA%'  else '%JEFE DE AGENCIA%' " +
                                                                    "end and estado = 'A'", out sError));

                if (sError.Length == 0)
                {
                    if (dtJefeAge.Tables[0].Rows.Count == 0)
                    {
                        OKMessageBox1.ShowMessage("No existe los datos del Jefe de Agencia.<br>" +
                                                  "Sucursal: " + dt.Tables[0].Rows[0]["codigo_sucursal"].ToString());
                        return;
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : DATOS JEFE DE AGENCIA");
                    return;
                }


                #region //Cabecera Contrato
                PdfPTable tCabPerNat = new PdfPTable(7);
                tCabPerNat.WidthPercentage = 100;
                tCabPerNat.TotalWidth = page.Width - 100;
                tCabPerNat.HorizontalAlignment = 0;
                float[] widtCabPerNat = new float[] { .2f, .08f, .05f, .08f, .05f, .1f, .1f };
                tCabPerNat.SetWidths(widtCabPerNat);
                tCabPerNat.SpacingAfter = 08f;
                tCabPerNat.SpacingAfter = 08f;

                PdfPCell cCabPN0a = new PdfPCell(new Phrase("“CONTRATO DE EMISIÓN Y USO DE LA TARJETA DE CRÉDITO COOPERATIVA CREA MASTERCARD”\n\n", letravalorPat));
                cCabPN0a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cCabPN0a.HorizontalAlignment = Element.ALIGN_CENTER;
                cCabPN0a.Colspan = 7;
                tCabPerNat.AddCell(cCabPN0a);
                Doc.Add(tCabPerNat);

                #endregion

                var phrase0 = new Phrase();
                phrase0.Add(new Chunk("Primera.- Comparecientes.- ", letraBold));
                phrase0.Add(new Chunk("La Cooperativa de Ahorro y Crédito CREA, a través de su delegado(o) en adelante la “Cooperativa o el Co-emisor” y, por otra parte comparece el(la) socio(a) "
                + dstjc.Tables[0].Rows[0]["nombres"].ToString() + ", con cédula de ciudadanía número " + dstjc.Tables[0].Rows[0]["mcli_numero_id"].ToString() + " a quien se le denominará el/la Tarjetahabiente "
                + "o socio, legalmente capaces para contratar y obligarse, quienes se sujetan a las estipulaciones del presente contrato.\n\n", letraNormal));
                PdfPCell celd1a = new PdfPCell(new Phrase(phrase0));
                celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd1a.Colspan = 2;
                tsolIng.AddCell(celd1a);


                var phrase1 = new Phrase();
                phrase1.Add(new Chunk("Segunda.- Objeto.- ", letraBold));
                phrase1.Add(new Chunk("El Co-emisor se obliga con el/la Tarjetahabiente a otorgarle el servicio financiero de tarjeta de crédito, a través " +
                "de la emisión de la tarjeta Cooperativa CREA - MasterCard, en adelante “la tarjeta”, conforme a las regulaciones legales vigentes y " +
                "conforme a lo estipulado en el presente instrumento contractual.\n\n", letraNormal));
                PdfPCell celd2 = new PdfPCell(new Phrase(phrase1));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd2.Colspan = 2;
                tsolIng.AddCell(celd2);


                var phrase2 = new Phrase();
                phrase2.Add(new Chunk("Tercera.- Derechos y obligaciones de las partes.- ", letraBold));
                phrase2.Add(new Chunk("Son derechos y obligaciones de las partes: \n\n", letraNormal));
                PdfPCell celd3 = new PdfPCell(new Phrase(phrase2));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd3.Colspan = 2;
                tsolIng.AddCell(celd3);

                var phrase3 = new Phrase();
                phrase3.Add(new Chunk("1.- El/la Tarjetahabiente: ", letraBold));
                phrase3.Add(new Chunk(" 1) Utilizar los servicios y prestaciones que ofrece la tarjeta. 2) Suscribir las notas de cargo por los " +
                "consumos realizados cuando sea requerido por los establecimientos comerciales. 3) Utilizar y gozar de los demás servicios y " +
                "beneficios gratuitos o remunerados que se incorporen a la tarjeta. 4) Pagar al Co - emisor los consumos y los avances en efectivo " +
                "realizados, más los cargos en los plazos establecidos en el estado de cuenta. 5) Informar de manera inmediata al Co-emisor " +
                "cualquier inconveniente que genere el uso de la tarjeta. 6) El Tarjetahabiente tiene la obligación de actualizar su información " +
                "personal y financiera cuando sea requerido por el Co-emisor o, cuando haya modificado su dirección de domicilio laboral, correo " +
                "electrónico, número de teléfono u otros datos o información personal, comercial o financiera ya que, conoce y acepta que mientras no " +
                "actualice su información la Cooperativa entenderá que las notificaciones o comunicaciones así como cualquier otra gestión fue " +
                "receptada y aceptada por el Tarjetahabiente por medio de los canales físicos o electrónicos registrados. \n\n", letraNormal));
                PdfPCell celd4 = new PdfPCell(new Phrase(phrase3));
                celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd4.Colspan = 2;
                tsolIng.AddCell(celd4);


                var phrase4 = new Phrase();
                phrase4.Add(new Chunk("2.- El Co-emisor: ", letraBold));
                phrase4.Add(new Chunk(" 1) Cobrar los consumos, cargos, honorarios y otras retribuciones generadas por el uso de la tarjeta y percibir " +
                "intereses en estricto cumplimiento de la normativa legal vigente. 2) No cobrar valores superiores a las obligaciones pendientes de pago. " +
                "3) Establecer un servicio telefónico o cualquier otro medio electrónico de funcionamiento permanente y verificable que permita a el/ la " +
                "Tarjetahabiente realizar consultas o reclamos y notificar la pérdida, sustracción o hurto de la tarjeta. 4) Entregar al Tarjetahabiente una " +
                "copia del presente contrato. \n\n", letraNormal));
                PdfPCell celd5 = new PdfPCell(new Phrase(phrase4));
                celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd5.Colspan = 2;
                tsolIng.AddCell(celd5);

                PdfPCell celdex = new PdfPCell(new Phrase("Exclusión de responsabilidad de la Cooperativa:\n\n", letraBold1));
                celdex.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdex.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdex.Colspan = 2;
                tsolIng.AddCell(celdex);

                PdfPCell celdex1 = new PdfPCell(new Phrase("LA COOPERATIVA Y/O CO-EMISOR en ningún caso será responsable ni responderá por los defectos de calidad,"
                + "cantidad u otras condiciones y características de los bienes y/o servicios que el TARJETAHABIENTE adquiera mediante la "
                + "utilización de la TARJETA, ni por el incumplimiento de las obligaciones contractuales por parte del (los) establecimientos afiliados "
                + "al sistema de la tarjeta en el (los) que se realizó el respectivo consumo, por lo que todo reclamo al respecto deberá formularse "
                + "directamente al (los) establecimiento(s). \n\n"
                + "Las demás establecidas en este instrumento. \n\n", letraNormal));
                celdex1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdex1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdex1.Colspan = 2;
                tsolIng.AddCell(celdex1);

                var phrase6 = new Phrase();
                phrase6.Add(new Chunk("Cuarta.- Servicios y prestaciones.- ", letraBold));
                phrase6.Add(new Chunk(" l.- Adquirir bienes o pagar servicios en todos los establecimientos afiliados a Mastercard "
                + "Internacional con cobertura a nivel nacional e internacional, bajo cualquiera de los sistemas de crédito rotativo o diferido por "
                + "medios presenciales o electrónicos. 2.- Realizar avances de efectivo hasta por el 80% del cupo disponible en las agencias del "
                + "Emisor, a traves de canales electrónicos habilitados o través de redes de cajeros automáticos de CREA hasta $600.00 diarios, "
                + "BANRED máximo $300.00 diarios en transacciones de hasta $100.00 cada una, CIRRUS lo definido por la red. 3.- Los servicios "
                + "restricciones establecidas. 4.-Emisión de tarjetas adicionales con un porcentaje del cupo de crédito otorgada a el/la Tarjetahabiente. "
                + "5.- Los servicios y prestaciones que posteriormente ofreciere el Emisor, serán puestos en conocimiento del/la Tarjetahabiente, "
                + "quien expresará su aceptación mediante el uso de los servicios ofertados o por cualquier otro medio legalmente aceptado.\n\n", letraNormal));
                PdfPCell celd7 = new PdfPCell(new Phrase(phrase6));
                celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd7.Colspan = 2;
                tsolIng.AddCell(celd7);

                PdfPCell celdex3 = new PdfPCell(new Phrase("Quinta.- Términos y condiciones.-\n\n", letraBold));
                celdex3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdex3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdex3.Colspan = 2;
                tsolIng.AddCell(celdex3);

                var phrase7 = new Phrase();
                phrase7.Add(new Chunk("1.- Cancelación.- ", letraBold));
                phrase7.Add(new Chunk(" El/la Tarjetahabiente podrá solicitar la cancelación de la(s) tarjeta(s) en cualquier tiempo en las agencias de "
                + "CREA o a través de los canales telefónicos o electrónicos establecidos por el Emisor; la cancelación comprende la desactivación "
                + "definitiva de la(s) tarjetas(s) y no da por terminado el presente contrato, el cual se mantendrá vigente, hasta que se hayan pagado "
                + "todas las obligaciones económicas por parte del Tarjetahabiente. \n\n"
                + "En caso de que la cancelación sea temporal y se solicite la activación, la tarjeta se habilitará con el mismo número.\n\n", letraNormal));
                PdfPCell celd8 = new PdfPCell(new Phrase(phrase7));
                celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd8.Colspan = 2;
                tsolIng.AddCell(celd8);

                var phrase8 = new Phrase();
                phrase8.Add(new Chunk("2.- Cuentas vinculadas.- ", letraBold));
                phrase8.Add(new Chunk(" El/la Tarjetahabiente solicita y autoriza al Emisor que sus consumos, avances en efectivo y pagos, con "
                + "sus respectivos cargos u otros sean vinculados a su cuenta de ahorros asignada por el tarjetahabiente en la solicitud de tarjeta "
                + "realizada de manera electrónica, a fin de que el Emisor realice el débito automáticamente en las fechas previstas en el estado de "
                + "cuenta, dependiendo si será el pago mínimo o total.\n", letraNormal));
                PdfPCell celd9 = new PdfPCell(new Phrase(phrase8));
                celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd9.Colspan = 2;
                tsolIng.AddCell(celd9);


                PdfPCell celd10 = new PdfPCell(new Phrase("El tarjetahabiente autoriza al Co-emisor a debitar y cobrar los saldos pendientes, así como, los intereses respectivos de su cuenta de " +
                "ahorros registrada en la solicitud de la tarjeta\n\n", letraNormal));
                celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd10.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd10.Colspan = 2;
                tsolIng.AddCell(celd10);

                var phrase9 = new Phrase();
                phrase9.Add(new Chunk("3.- Cupo de crédito.- ", letraBold));
                phrase9.Add(new Chunk(" a) El cupo de crédito es el monto máximo con el cual el/la Tarjetahabiente podrá realizar sus consumos o " +
                "avances en efectivo, será comunicado a él / la Tarjetahabiente al momento de aprobación de su solicitud, además constará en el estado " +
                "de cuenta el cupo utilizado y disponible.b) El cupo de crédito será fijado por el Co - emisor en función del análisis de la capacidad de " +
                "pago, consumos regulares de el / la Tarjetahabiente, de su calificación y registros crediticios.c) El Co-emisor podrá reajustar o modificar " +
                "el cupo de crédito, aumentando o disminuyendo; estas modificaciones serán notificadas a él/ la Tarjetahabiente en su estado de " +
                "cuenta.De igual forma, el cupo de crédito se podrá reajustar con la petición del tarjetahabiente y la aprobación del Co - emisor.\n\n", letraNormal));
                PdfPCell celd11 = new PdfPCell(new Phrase(phrase9));
                celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd11.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd11.Colspan = 2;
                tsolIng.AddCell(celd11);


                var phrase10 = new Phrase();
                phrase10.Add(new Chunk("4.- Suspensión del servicio.- ", letraBold));
                phrase10.Add(new Chunk(" En caso de detectarse intentos de fraude o uso indebido de la tarjeta, el Co-emisor podrá " +
                "suspender el uso a fin de proteger los intereses del / la Tarjetahabiente, del Co - emisor y / o terceros; esta suspensión no acarreará ningún " +
                "tipo de cargo. La suspensión será notificada a través de los medios físicos o electrónicos registrados por el tarjetahabiente, " +
                "no obstante, el Co-emisor no será responsable por los consumos, pagos efectuados ni las acciones que se desprendan del uso " +
                "indebido.\n\n", letraNormal));
                PdfPCell celd12 = new PdfPCell(new Phrase(phrase10));
                celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd12.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd12.Colspan = 2;
                tsolIng.AddCell(celd12);

                var phrase11 = new Phrase();
                phrase11.Add(new Chunk("5.- Clave de seguridad.- ", letraBold));
                phrase11.Add(new Chunk(" La tarjeta de crédito estará activada al momento de la entrega al tarjetahabiente. El Co-emisor asignará un "
                + "número secreto o clave individual provisional para cada tarjeta emitida, la cual deberá de ser modificada inmediatamente por "
                + "seguridad del tarjetahabiente siendo de su entera responsabilidad el cambio o no de la misma. \n"
                + "La tarjeta habilitará al tarjetahabiente a realizar avances en efectivo, compras de bienes y/o servicios por sistemas de medios físicos "
                + "o electrónicos, incluyendo expresamente cualquier otro medio que no requiera o no quede constancia de la firma del/la "
                + "Tarjetahabiente, quien expresa su aceptación respecto de la utilización de la Tarjeta en este sentido, asumiendo total "
                + "responsabilidad sobre el riesgo que pueda derivarse de la misma. El tarjetahabiente conoce y acepta la responsabilidad y "
                + "consecuencias del uso de la tarjeta por tanto, se obliga a mantener la misma en un lugar seguro, en su custodio la clave y no "
                + "entregar o prestar la tarjeta a ninguna persona. De igual forma, el tarjetahabiente será el responsable de los datos registrados en las "
                + "compras, consumos o transacciones por medios físicos o electrónicos y su consecuencia como robo de claves, hacker, virus o "
                + "cualquier otro incidente de seguridad.\n\n" +

                "El tarjetahabiente solicita y autoriza para que, en caso de requerir el cambio de clave de la tarjeta de crédito, pueda realizar por medio del " +
                "servicio de Chatboot “Mari” de la Cooperativa.La Cooperativa no será responsable del uso y manipulación que tenga el socio para " +
                "acceder a este servicio por medio de su aplicativo de WhatsApp. \n\n" +
                "Al utilizar los servicios electrónicos, el tarjetahabiente conoce que las interacciones por internet nunca serán totalmente privadas ni " +
                "seguras y, que el nivel de seguridad de su dispositivo es de su responsabilidad. Aunque la Cooperativa CREA interponga todas las " +
                "medidas de seguridad necesarias para proteger el contenido de las transacciones o comunicaciones, CREA no se hace responsable por " +
                "cualquier virus o daño informático o tecnológico que se pudiera presentar en el transcurso de la manipulación de los servicios " +
                "electrónicos. \n" +
                "El socio será el único responsable por la compatibilidad del equipo que use para ingresar a los servicios electrónicos, así como por los " +
                "gastos asociados con la instalación, el uso y el mantenimiento del equipo o las líneas telefónicas de igual forma, se responsabiliza " +
                "sobre el proveedor de internet y la disponibilidad del mismo.\n\n", letraNormal));

                PdfPCell celd13 = new PdfPCell(new Phrase(phrase11));
                celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd13.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd13.Colspan = 2;
                tsolIng.AddCell(celd13);

                var phrase11b = new Phrase();
                phrase11b.Add(new Chunk("6.- Autorización salida del país.- ", letraBold));
                phrase11b.Add(new Chunk(" El tarjeta habiente conoce y acepta que para que la tarjeta esté habilitada en caso de salida del " +
                "país, deberá notificar previamente a la Cooperativa ya sea por medio del Contact Center 07 5005500, físicamente en cualquiera de las " +
                "agencias de la Cooperativa en los horarios y días de atención habilitados o, podrá realizar directamente el tarjetahabiente por medio de la " +
                "APP o WEB de la Institución; de esta forma la tarjeta estará habilitada para que el Tarjetahabiente pueda utilizar en territorio internacional.\n\n", letraNormal));
                PdfPCell celd13a = new PdfPCell(new Phrase(phrase11b));
                celd13a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd13a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd13a.Colspan = 2;
                tsolIng.AddCell(celd13a);

                var phrase11c = new Phrase();
                phrase11c.Add(new Chunk("7.-Plan de Recompensa.- ", letraBold));
                phrase11c.Add(new Chunk(" La Cooperativa manejará el plan de recompensa para el tarjetahabiente a través de acumulación de " +
                "puntos por compras realizadas en cualquier establecimiento afiliado y, conforme los términos y condiciones que se aplicarán " +
                "únicamente si el socio autoriza afiliarse al mismo. \n\n", letraNormal));
                PdfPCell celd13b = new PdfPCell(new Phrase(phrase11c));
                celd13b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd13b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd13b.Colspan = 2;
                tsolIng.AddCell(celd13b);

                var phrase12 = new Phrase();
                phrase12.Add(new Chunk("Sexta.- Propiedad e intrasferibilidad de la tarjeta.- ", letraBold));
                phrase12.Add(new Chunk(" 1. El Co-emisor es el propietario exclusivo de la tarjeta por lo que, si " +
                "el / la Tarjetahabiente incumpliere cualquiera de las obligaciones contenidas en este contrato, el Co-emisor se reserva el derecho de retirar, " +
                "cancelar o suspender en cualquier momento, lo cual será debidamente comunicado a el / la Tarjetahabiente indicando las causas. \n" +
                "2.- El / la Tarjetahabiente se obliga a devolver la tarjeta inmediatamente después de ser notificado; si continuara utilizando, será responsable " +
                "por el uso no autorizado y pagará todas las obligaciones económicas o perjuicios legales generados por el uso no autorizado de la tarjeta. \n" +
                "3.- La tarjeta y la clave de seguridad son de uso personal e intransferible de su titular, siendo responsable por su incorrecta " +
                "utilización, quedando expresamente prohibido entregar la tarjeta o clave de seguridad a otra persona que no sea el titular para su uso, " +
                "en este caso el tarjetahabiente será el único responsable de las transacciones realizadas y del pago. " +
                "Así mismo, el tarjetahabiente conoce su obligación de mantener la tarjeta en un lugar seguro y, de conservar su clave en estricta reserva " +
                "a fin de evitar perjuicios en su patrimonio; por lo que, el tarjetahabiente conoce y acepta que será el único responsable civil, penal y " +
                "legalmente por su correcta utilización.\n\n", letraNormal));
                PdfPCell celd14 = new PdfPCell(new Phrase(phrase12));
                celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd14.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd14.Colspan = 2;
                tsolIng.AddCell(celd14);

                var phrase13 = new Phrase();
                phrase13.Add(new Chunk("Séptima.- Anexos.- ", letraBold));
                phrase13.Add(new Chunk("Las partes aceptan y reconocen que constituyen parte de este contrato los anexos con las especificaciones que se detallan a continuación:\n\n" +
                "Anexo 1: Tarifario de tarjetas de crédito. - Este tarifario contiene las especificaciones de tasas de interés, intereses de financiamiento, " +
                "cargos, cobros, mora, costos de planes de recompensa y demás rubros que el tarjetahabiente declara que han sido revisados y " +
                "aceptados íntegramente por él. \n" +
                "Anexo 2: Comprobante de la entrega de la tarjeta de crédito. \n" +
                "Anexo 3: Plan de recompensa\n\n", letraNormal));
                PdfPCell celd15 = new PdfPCell(new Phrase(phrase13));
                celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd15.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd15.Colspan = 2;
                tsolIng.AddCell(celd15);

                Doc.Add(tsolIng);

                var phrase17 = new Phrase();
                phrase17.Add(new Chunk("1.- Fecha de corte y fecha máxima de pago.- ", letraBold));
                phrase17.Add(new Chunk("La fecha de corte para la facturación de los consumos efectuados más los cargos " +
                "generados será el día 18 de cada mes y la fecha máxima de pago será el día 5 de cada mes.\n\n", letraNormal));
                PdfPCell celd22 = new PdfPCell(new Phrase(phrase17));
                celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd22.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd22.Colspan = 2;
                tsolIng1.AddCell(celd22);


                var phrase18 = new Phrase();
                phrase18.Add(new Chunk("Octava.- Plazo, renovación y terminación del contrato y cancelación de tarjetas.- ", letraBold));
                phrase18.Add(new Chunk("1.- El plazo de vigencia del presente contrato es indefinido y será exigible a partir de su suscripción. 2.- La renovación será de manera " +
                "automática y en las mismas condiciones, salvo que cualquiera de las partes manifieste su voluntad de no renovarlo, con treinta días de " +
                "anticipación a su vencimiento. 3.- La tarjeta tendrá una vigencia de 5 años y la fecha de caducidad constará grabada en la misma, " +
                "se entenderá que las partes desean renovar si no han manifestado su voluntad de cancelarla con al menos treinta días de anticipación a " +
                "la fecha señalada. 4.- Los cargos que se generen por renovación serán incluidos dentro del estado de cuenta del mes en que se genera " +
                "la renovación 5.- Las partes, en cualquier tiempo, podrán dar por terminado este contrato, el Emisor podrá "
                + "dar por terminado unilateralmente únicamente cuando haya incumplimiento por parte del/la Tarjetahabiente en cualquiera de las "
                + "obligaciones establecidas en el presente contrato y el/la Tarjetahabiente mediante la devolución de la(s) tarjeta(s) al Emisor y el "
                + "pago de todas las obligaciones económicas por el uso de la tarjeta 6.- En caso de terminación anticipada del contrato, los valores "
                + "cobrados con anticipación de haberlos, serán devueltos de manera proporcional por el tiempo de utilización o prestación no "
                + "devengadas, siempre y cuando se verifique previamente el pago total de las obligaciones económicas del/la Tarjetahabiente.\n\n", letraNormal));
                PdfPCell celd23 = new PdfPCell(new Phrase(phrase18));
                celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd23.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd23.Colspan = 2;
                tsolIng1.AddCell(celd23);

                var phrase19 = new Phrase();
                phrase19.Add(new Chunk("Novena.- Estado de cuenta, inconformidad y errores de facturación: ", letraBold));
                phrase19.Add(new Chunk(" 1.- El estado de cuenta se emitirá y enviará de " +
                "manera mensual. 2.- El envío se realizará al correo electrónico que haya registrado el/la Tarjetahabiente en la solicitud de la tarjeta; en " +
                "caso de que el correo electrónico esté desactualizado o tenga errores, es responsabilidad del tarjetahabiente actualizar " +
                "inmediatamente. 3.- El estado de cuenta contendrá todos los consumos, avances en efectivo generados en el mes " +
                "correspondiente y los vigentes, cargos y otras retribuciones inherentes al servicio. 4.- Si el/la Tarjetahabiente no recibiere su estado " +
                "de cuenta, deberá consultar su saldo en las agencias del Co - emisor o por los canales electrónicos legalmente habilitados; el / la " +
                "Tarjetahabiente acepta que no podrá invocar como causa para el no pago de los valores adeudados al Co-emisor, el retardo o falta de " +
                "recepción del estado de cuenta. 5.- El/la Tarjetahabiente en caso de inconformidad en el estado de cuenta mensual, sea por consumos " +
                "o errores en la facturación, deberá presentar su reclamo dentro de los 15 días siguientes contados a partir de su emisión; en caso de no " +
                "hacerlo se considerará la aceptación, facultando al Emisor a exigir el pago. 6.- El reclamo deberá ser presentado por escrito, indicando " +
                "expresamente los consumos que acepta y los que niega, con las justificaciones o documentos que lo sustente; el Co-emisor podrá solicitar " +
                "otros documentos para determinar la procedencia del reclamo. 7.- La presentación del reclamo no impide que el tarjetahabiente realice " +
                "el pago y generen los intereses legales y de mora, los que se reversarán en caso de que se aceptaré el reclamo. 8.- En caso de mora en " +
                "el pago de cualquiera de los pagos mensuales, El/la Tarjetahabiente se obliga a pagar el interés estipulado con el recargo legal por " +
                "mora que se calculará de conformidad con la Ley vigente y, los gastos administrativos, judiciales y honorarios profesionales que se " +
                "generen para la gestión del referido cobro. \n" +
                "9.- Por tanto, en caso de que el Tarjetahabiente incurra en mora en el pago de cualquiera de sus obligaciones derivadas del uso de la " +
                "tarjeta, la Cooperativa podrá declarar de plazo vencido todas las obligaciones de forma anticipada y acelerar los pagos.\n\n", letraNormal));
                PdfPCell celd24 = new PdfPCell(new Phrase(phrase19));
                celd24.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd24.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd24.Colspan = 2;
                tsolIng1.AddCell(celd24);

                var phrase20 = new Phrase();
                phrase20.Add(new Chunk("Décima.- Del pago, metodología del mínimo a pagar y periodo de gracia.- ", letraBold));
                phrase20.Add(new Chunk(" 1.-  El/la Tarjetahabiente podrá realizar sus " +
                "pagos en cualquier agencia del Co-emisor, medios físicos o canales electrónicos establecidos por éste, hasta la fecha máxima de pago. " +
                "2.- El/la Tarjetahabiente podrá realizar el pago mínimo, el pago parcial o el pago total. 3.El/la tarjetahabiente cubrirá su obligación en " +
                "moneda de curso legal. 4.- El orden de pago aplicable será el siguiente: impuestos, prima de seguro de desgravamen en caso de que " +
                "el tarjeta habiente hubiere autorizado, interés de mora, intereses de financiamiento, cuotas de los consumos diferidos, porcentaje de " +
                "capital del saldo rotativo(% considerado en la metodología de pago mínimo), cargos, consumos corrientes correspondientes al mes " +
                "de facturación en su orden desde el más antiguo y en caso de que exista un sobrante de pago se aplicará al saldo rotativo. " +
                " 5.- El pago mínimo corresponde al 5 % del capital rotativo, es decir del saldo de sus consumos de cada mes, más los respectivos intereses " +
                "de financiamiento, cuotas mensuales de los planes de crédito diferido, cuotas de afiliación o renovación, valor total de cuotas vencidas si " +
                "las tuviere, impuestos establecidos por ley, cargos de transacciones por: utilización de cajero automático, comisión avances en efectivo, " +
                "gestiones de cobranza, emisión de estado de cuenta y demás valores generados. 6.- El factor antes referido podrá variar de acuerdo " +
                "con las políticas del Co-emisor, en cuyo caso será oportunamente dado a conocer a él/la Tarjetahabiente, a través del estado de " +
                "cuenta, en ningún caso podrá superar el interés legal vigente. 7.- El período de gracia de pago es el lapso durante el cual el pago total " +
                "de los consumos realizados no genera interés o cargos financieros, la fecha límite estará indicada en el estado de cuenta identificado como " +
                "fecha \"máxima de pago\".\n\n", letraNormal));
                PdfPCell celd25 = new PdfPCell(new Phrase(phrase20));
                celd25.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd25.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd25.Colspan = 2;
                tsolIng1.AddCell(celd25);

                var phrase21 = new Phrase();
                phrase21.Add(new Chunk("Décimo primera.- Pérdida, sustracción o deterioro de la tarjeta.- ", letraBold));
                phrase21.Add(new Chunk(" 1.- En caso de pérdida, sustracción, robo, hurto o " +
                "deterioro de la tarjeta o vulneración de la seguridad de la clave personal o PIN, el/la Tarjetahabiente debidamente identificado por " +
                "sus nombres completos, número de cédula de identidad o ciudadanía, deberá notificar inmediatamente al Co-emisor, por escrito, vía " +
                "telefónica o por cualquier otro canal electrónico. 2.- El/la Tarjetahabiente no será responsable a partir del momento de notificación de los " +
                "consumos que se hagan con cargo a la tarjeta reportada. 3.- En caso de notificación telefónica, el mensaje magnetofónico constituirá " +
                "medio de prueba, de acuerdo con la ley vigente. 4.- En caso de omitirse la notificación, el/la Tarjetahabiente será responsable de " +
                "todos los consumos realizados hasta la fecha de aviso. 5.- Si la Tarjeta retorna al poder del/la Tarjetahabiente, éste se obliga a no usarla " +
                "y a devolverla inmediatamente al Co-emisor.\n\n", letraNormal));
                PdfPCell celd26 = new PdfPCell(new Phrase(phrase21));
                celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd26.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd26.Colspan = 2;
                tsolIng1.AddCell(celd26);

                var phrase22 = new Phrase();
                phrase22.Add(new Chunk("Décima segunda.- Autorización del Seguro de desgravámen y aceptación de condiciones.- \n\n", letraBold));
                phrase22.Add(new Chunk("1.- El/la Tarjetahabiente conoce que en caso de requerir seguro de desgravamen podrá solicitar a la Cooperativa, a fin de que, el " +
                "tarjetahabiente suscriba los documentos de la aseguradora, la aceptación de los términos, condiciones y autorizaciones de débito " +
                "de los valores establecidos por la misma.\n", letraNormal));
                PdfPCell celd27 = new PdfPCell(new Phrase(phrase22));
                celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd27.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd27.Colspan = 2;
                tsolIng1.AddCell(celd27);

                PdfPCell celd29 = new PdfPCell(new Phrase("El socio declara que ha sido informado sobre las consecuencias legales que se pudieran generar en caso de no contar con el seguro " +
                "de desgravamen, así como, conoce que en cualquier tiempo podrá solicitar el mismo.\n\n", letraNormal));
                celd29.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd29.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd29.Colspan = 2;
                tsolIng1.AddCell(celd29);

                PdfPCell celd33 = new PdfPCell(new Phrase("Décima tercera.- Declaración:", letraBold));
                celd33.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd33.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd33.Colspan = 2;
                tsolIng1.AddCell(celd33);

                var phrase23 = new Phrase();
                phrase23.Add(new Chunk("Licitud de fondos.- ", letraBold));
                phrase23.Add(new Chunk(" El/la Tarjetahabiente declara que todos los consumos que realice con la(s) tarjeta(s) serán para actividades " +
                "lícitas al igual que los valores para el pago, por lo que autoriza al Co - emisor a realizar el análisis y verificaciones que considere " +
                "expresamente necesarios y se obliga suscribir los documentos que requiera el Co - emisor para este fin.También autoriza al Co - emisor " +
                "a reportar a las autoridades competentes en caso de llegar a determinar la existencia de operaciones y / o transacciones inusuales e " +
                "injustificadas.En virtud de lo autorizado, renuncia a instaurar cualquier tipo de acción civil, penal o administrativa en contra del Co - emisor " +
                "por esta causa.\n\n"
                + "El tarjetahabiente declara que la Cooperativa le explicó y le entregó este contrato, así como los anexos para su revisión y aceptación, por " +
                "tanto, declara que entiende y se sujetará a todas las cláusulas de este instrumento.\n\n", letraNormal));
                PdfPCell celd34 = new PdfPCell(new Phrase(phrase23));
                celd34.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd34.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd34.Colspan = 2;
                tsolIng1.AddCell(celd34);

                PdfPCell celd35 = new PdfPCell(new Phrase("Décima cuarta.- Autorizaciones.-", letraBold));
                celd35.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd35.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd35.Colspan = 2;
                tsolIng1.AddCell(celd35);

                var phrase24 = new Phrase();
                phrase24.Add(new Chunk("l.- Consulta y uso de información.- ", letraBold));
                phrase24.Add(new Chunk("  El/la Tarjetahabiente autoriza al Co-emisor para que, cuantas veces crea necesario, obtenga " +
                "de cualquier organismo público o privado referencias e información personal relativas a su acompañamiento crediticio, cumplimiento " +
                "de obligaciones, manejo de tarjetas de crédito y en general cualquier información personal relevante para conocer y / o evaluar su " +
                "desempeño como deudor, la capacidad de pago, riesgo futuro o validación de información.Así mismo, autoriza a transferir procesar, " +
                "reportar y suministrar cualquier información de carácter financiero y comercial en cualquier entidad de registro crediticio debidamente " +
                "constituida.El / la tarjetahabiente autoriza al Co - emisor a utilizar su información personal ya sea teléfonos, dirección domiciliar, laboral o " +
                "datos personales en general para validar los mismos, para realizar cualquier control que la entidad estime oportuna y para gestionar " +
                "la cobranza judicial o extrajudicial en caso de ser oportuno.\n\n"
                + "El tarjetahabiente autoriza que se le envie publicidad o información comercial de la Entidad por medio de sus contactos registrados. " +
                "El tarjetahabiente autoriza para que la Cooperativa por medio de su chatboot “Mari” así como por los demás canales electrónicos " +
                "oficiales de la Cooperativa le envíe publicidad, notificaciones, información de sus movimientos transaccionales o cualquier " +
                "información sobre su tarjeta. \n\n" +
                "El tarjetahabiente autoriza al Co - emisor para que en caso de no pago de los valores de la tarjeta se proceda a bloquear, descontar o " +
                "cobrar los valores pendientes de la cuenta de ahorros principal de su titularidad registrada en la solicitud de la tarjeta, previo a iniciar " +
                "una acción legal.\n\n", letraNormal));
                PdfPCell celd36 = new PdfPCell(new Phrase(phrase24));
                celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd36.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd36.Colspan = 2;
                tsolIng1.AddCell(celd36);


                var phrase25 = new Phrase();
                phrase25.Add(new Chunk("2.-Pagos vencidos.- ", letraBold));
                phrase25.Add(new Chunk(" El/la Tarjetahabiente autoriza que en caso de vencimiento de los pagos mensuales reflejados en el estado de "
                + "cuenta, El Emisor está facultado a debitar y cobrar automáticamente de la cuenta de ahorros designada por el tarjetahabiente en la "
                + "solicitud de la tarjeta.\n\n", letraNormal));
                PdfPCell celd37 = new PdfPCell(new Phrase(phrase25));
                celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd37.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd37.Colspan = 2;
                tsolIng1.AddCell(celd37);

                var phrase26 = new Phrase();
                phrase26.Add(new Chunk("Décima quinta.- Solución de controversias, competencia y jurisdicción. - ", letraBold));
                phrase26.Add(new Chunk(" l.- Las controversias derivadas de la aplicación o ejecución del presente contrato, serán resueltas de manera directa en las Agencia "
                + "de la Entidad Emisora de forma directa con el Tarjetahabiente. 2.- En caso de persistir las controversias o que las mismas sean "
                + "imposibles de acordar, las partes renuncian fuero y domicilio y expresan que se someterán a los jueces competentes de la ciudad "
                + "de Cuenca, provincia del Azuay y al procedimiento establecido en la ley.\n\n", letraNormal));
                PdfPCell celd38 = new PdfPCell(new Phrase(phrase26));
                celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd38.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd38.Colspan = 2;
                tsolIng1.AddCell(celd38);

                var phrase27 = new Phrase();
                phrase27.Add(new Chunk("Décima sexta.- Aceptación. – \n", letraBold));
                phrase27.Add(new Chunk("Las partes declaran que conocen y aceptan todas las obligaciones que adquieren mediante la suscripción del presente contrato.\n\n", letraNormal));
                PdfPCell celd39 = new PdfPCell(new Phrase(phrase27));
                celd39.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd39.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd39.Colspan = 2;
                tsolIng1.AddCell(celd39);

                PdfPCell celd40 = new PdfPCell(new Phrase("En constancia y en fe de aceptación lo suscriben en la ciudad de ______, a los_____ días del mes de ______ de ____.\n\n\n", letraNormal));
                celd40.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd40.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd40.Colspan = 2;
                tsolIng1.AddCell(celd40);


                Doc.Add(tsolIng1);

                PdfPTable tInfoBasica = new PdfPTable(4);
                tInfoBasica.WidthPercentage = 90;
                tInfoBasica.TotalWidth = page.Width - 90;
                tInfoBasica.HorizontalAlignment = 1;
                float[] widthsInfoBasica = new float[] { .4f, .3f, .3f, .4f };
                tInfoBasica.SetWidths(widthsInfoBasica);

                PdfPCell celdVACIA2 = new PdfPCell(new Phrase("  \n", letravalor));
                celdVACIA2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdVACIA2.HorizontalAlignment = Element.ALIGN_LEFT;
                celdVACIA2.Colspan = 4;
                tInfoBasica.AddCell(celdVACIA2);


                PdfPCell celd47 = new PdfPCell(new Phrase(
                    "           ________________________________________\n" +
                    "Firma: LA COOPERATIVA\n" +
                    objUse.SNomApe + "\n" +
                    "           ________________________________________\n", letraBold));
                celd47.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd47.HorizontalAlignment = Element.ALIGN_CENTER;
                celd47.Colspan = 2;
                tInfoBasica.AddCell(celd47);

                PdfPCell celd48 = new PdfPCell(new Phrase("           ________________________________________\n" +
                "Firma: EL/LA TARJETAHABIENTE\n" + (
                (dstjc.Tables[0].Rows.Count > 0) ?
                dstjc.Tables[0].Rows[0]["NOMBRES"].ToString() + "\n" +
                "           ________________________________________\n" +
                "C.C. : " + dstjc.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString() + "\n" :
                "           ________________________________________\n"), letraBold));
                celd48.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd48.HorizontalAlignment = Element.ALIGN_CENTER;
                celd48.Colspan = 2;
                tInfoBasica.AddCell(celd48);

                var phrase27f = new Phrase();
                phrase27f.Add(new Chunk("Dirección: ", letraBold));
                phrase27f.Add(new Chunk(dstjc.Tables[0].Rows[0]["DIRECCION"].ToString() + "\n\n", letraNormal));
                PdfPCell celd50a = new PdfPCell(phrase27f);
                celd50a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd50a.HorizontalAlignment = Element.ALIGN_LEFT;
                celd50a.Colspan = 2;
                tInfoBasica.AddCell(celd50a);

                Doc.Add(tInfoBasica);

                if (dstjc.Tables[0].Rows[0]["TIENE_GARANTE"].ToString() == "S")
                {

                    Doc.NewPage();

                    #region Garantes

                    PdfPTable tGarantes = new PdfPTable(2);
                    tGarantes.WidthPercentage = 100;
                    tGarantes.TotalWidth = page.Width - 100;
                    tGarantes.HorizontalAlignment = 1;
                    //tGarantes.LockedWidth = true;     //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
                    float[] widthtGarantes = new float[] { .7f, .7f };
                    tGarantes.SetWidths(widthtGarantes);
                    tGarantes.SpacingAfter = 20f;

                    var phrase28 = new Phrase();
                    phrase28.Add(new Chunk("GARANTE(S)  \n\n", letraBold));
                    phrase28.Add(new Chunk("Me constituyo en garante(s) de el/la Tarjetahabiente obligándome solidaria, indivisible e incondicionalmente a cumplir "
                    + "oportunamente todas las obligaciones que éste hubiere contraído a favor del Emisor, según las estipulaciones del presente Contrato "
                    + "y las modificaciones que se hicieren en el futuro, a las que expresamente me obligo.Me someto libre y voluntariamente, a la "
                    + "jurisdicción, competencia y trámite a los que se ha sometido mi garantizado, en los mismos términos y condiciones, y garantizando "
                    + "de igual manera el cumplimiento de todas las obligaciones pasadas, presente y futuras contraídas o por contraer, por el / la "
                    + "Tarjetahabiente que he garantizado.Conozco que en los contratos y / o instrumentos que hemos suscrito no aplica el beneficio de "
                    + "orden y exclusión para los fiadores, tanto por tratarse de garantías solidarias como por su expresa renuncia.\n\n", letraNormal));
                    PdfPCell celd41 = new PdfPCell(new Phrase(phrase28));
                    celd41.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd41.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    celd41.Colspan = 2;
                    tGarantes.AddCell(celd41);

                    PdfPCell celGar1 = new PdfPCell(new Phrase("La garantía tendrá una vigencia indefinida. El/los garante(s) podrá(n), en cualquier tiempo, retirarla y no será(n) responsable(s) "
                    + "por los consumos que se efectúen, a partir de la fecha de notificación del particular al Emisor.\n\n", letraNormal));
                    celGar1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celGar1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celGar1.Colspan = 2;
                    tGarantes.AddCell(celGar1);

                    PdfPCell celGar2 = new PdfPCell(new Phrase("Autorizo al Emisor para que, cuantas veces crea necesario, obtenga de cualquier organismo público o privado referencias e "
                    + "información personal relativas a mi comportamiento crediticio, para conocer y /o evaluar mi desempeño como deudor, mi "
                    + "capacidad de pago y / o riesgo futuro; así mismo, autorizo a transferir procesar, reportar y suministrar cualquier información de "
                    + "carácter financiero y comercial en cualquier entidad de registro crediticio debidamente constituida.\n\n", letraNormal));
                    celGar2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celGar2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celGar2.Colspan = 2;
                    tGarantes.AddCell(celGar2);

                    PdfPCell celGar3 = new PdfPCell(new Phrase("Autorizo al Emisor para que en caso de no pago de mi garantizado se proceda a descontar o cobrar los valores pendientes de mi "
                    + "cuenta de ahorros previo a iniciar una acción legal; en caso de no cubrir renuncio fuero y domicilio y me sujeto a los jueces "
                    + "competentes del cantón Cuenca de la provincia del Azuay, así como al procedimiento establecido en la ley.\n\n", letraNormal));
                    celGar3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celGar3.HorizontalAlignment = Element.ALIGN_LEFT;
                    celGar3.Colspan = 2;
                    tGarantes.AddCell(celGar3);

                    var phrase45 = new Phrase();
                    phrase45.Add(new Chunk("GARANTE(S)  \n\n", letraBold));
                    PdfPCell celd41a = new PdfPCell(new Phrase(phrase45));
                    celd41a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd41a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    celd41a.Colspan = 2;
                    tGarantes.AddCell(celd41a);

                    PdfPCell celGar4 = new PdfPCell(new Phrase("\n\n\n\nFirma: ____________________________________________\n\n"
                    + " \n"
                    + "C.C. : ____________________________________________\n\n", letraNormal));
                    celGar4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celGar4.HorizontalAlignment = Element.ALIGN_LEFT;
                    tGarantes.AddCell(celGar4);

                    PdfPCell celGar5 = new PdfPCell(new Phrase("\n\n\n\nFirma: ____________________________________________\n\n"
                    + " \n"
                    + "C.C. : ____________________________________________\n\n", letraNormal));
                    celGar5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celGar5.HorizontalAlignment = Element.ALIGN_LEFT;
                    tGarantes.AddCell(celGar5);

                    string sFechaActual = System.DateTime.Now.ToString();

                    Doc.Add(tGarantes);
                    #endregion
                }

                System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new StringReader(html));
            }
            catch (Exception ex)
            {
                Doc.Close();
                throw ex;
            }
            Doc.Close();
            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(fic);

            if (buffer != null)
            {
                zip.AddFile(fic, "");
            }
            zip.Save(sRutaZip);
            buffer = client.DownloadData(sRutaZip);
            if (buffer != null)
            {
                string[] cortarpath = sRutaZip.Split('\\');
                string base64String = Convert.ToBase64String(buffer, 0, buffer.Length);
                ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:download('" + base64String + "', '" + cortarpath[cortarpath.Length - 1] + "','zip');cancel()</script>", false);
            }
            else
            {
                OKMessageBox1.ShowMessage("Error al leer archivo zip");
                return;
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

            OKMessageBox1.ShowMessage("Error: Revise los datos ingresados: Contrato Tarjetas de Creaditos...." + "<br>" +
                                                  "Mensaje de Error: " + ex.Message + "<br>" +
                                                  "Número Línea: " + linea + "<br>" +
                                                  "Nombre del Archivo: " + fileName, "Exception : VERIFICA DATOS");
            return;
        }
    }


    #region NOTIFICACION
    private void envioCorreo(string email, string numeroSolicitud, string estado)
    {
        string sMensajeError, sEtiqueta;

        try
        {
            string sCuerpo = "Cooperativa CREA informa que la solicitud de tarjeta de credito numero " + numeroSolicitud + " ha sido " + estado + "";

            (new clsValidacion()).envioCorreo((objGeneral)Session["servidor"], "8", sCuerpo, "", email, "CREA LTDA.", "true", "", out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR_ENVIO_CORREO ST: ", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION_ENVIO_CORREO ST: ", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
        }
    }

    private void envioSMS(string codigoSocio, string numeroCelular, string numeroSolicitud, string estado)
    {
        string sPV_Error, sMensaje = "";

        try
        {
            if (estado == "PENDIENTE")
                sMensaje = "Cooperativa CREA informa que la solicitud de tarjeta de credito numero " + numeroSolicitud + " se ha regresado estado " + estado + "";

            if (estado == "APROBADO")
                sMensaje = "Cooperativa CREA informa que la solicitud de tarjeta de credito numero " + numeroSolicitud + " ha sido " + estado + "";

            if (estado == "NEGADA")
                sMensaje = "Cooperativa CREA informa que la solicitud de tarjeta de credito numero " + numeroSolicitud + " ha sido " + estado + "";

            DataSet dt = (new clsProcedimientosValidacion((objGeneral)Session["servidor"])).enviaSMS(codigoSocio, numeroCelular, sMensaje, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD_ENVIO_SMS ST: ", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR_ENVIO_SMS ST: ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION_ENVIO_SMS ST: ", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
        }
    }
    #endregion

    protected bool crearClienteCaptec(out string sCodigoClienteCaptec)
    {
        sCodigoClienteCaptec = "";
        string sMensajeErrorWebServices = "";
        string sDatos, sMensajeError, sEtiqueta, sRespuesta;

        try
        {
            DataSet dsDS = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).ObtenerDatosSolictudTCSocio(txtCodigoSocio.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length != 0)
            {

                OKMessageBox1.ShowMessage(sPVError, "MENSAJE_BD: DATOS SOCIOS TARJETA");
                return false;
            }


            sDatos = dsDS.Tables[0].Rows[0]["TIPO_IDENTIFICACION"].ToString() + "|";//-- TIPO IDENTIFICACION|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["NUMERO_IDENTIFICACION"].ToString() + "|";//-- NUMERO IDENTIFICACION|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["PRIMER_NOMBRE"].ToString() + "|";//--  PRIMER NOMBRE|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["SEGUNDO_NOMBRE"].ToString() + "|";//-- SEGUNDO NOMBRE|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["PRIMER_APELLIDO"].ToString() + "|";//-- PRIMER APELLIDO|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["SEGUNDO_APELLIDO"].ToString() + "|";//-- SEGUNDO APELLIDO|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["CODIGO_GENERO"].ToString() + "|";//-- CODIGO GENERO|
            sDatos = sDatos + Convert.ToDateTime(dsDS.Tables[0].Rows[0]["FECHA_NACIMIENTO"].ToString()).ToString("yyyy-MM-dd") + "|";//-- FECHA NACIMIENTO|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["CODIGO_ESTADO_CIVIL"].ToString() + "|";//-- CODIGO ESTADO CIVIL|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["COD_NACIONALIDAD"].ToString() + "|";//-- COD NACIONALIDAD|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["COD_ACTIVIDAD_ECONOMICA"].ToString() + "|";//-- COD ACTIVIDAD ECONOMICA|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["COD_TABLA_INGRESO"].ToString() + "|";//-- COD TABLA INGRESO|
            sDatos = sDatos + ((objUsario)Session["usuarios"]).SCodSuc + "|";//-- CODIGO OFICINA|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["COD_CIUDAD"].ToString() + "|";//-- COD CIUDAD|
            sDatos = sDatos + ((objUsario)Session["usuarios"]).SCodSuc + "|";//-- COD ENTREGA TARJETA|
            sDatos = sDatos + ((objUsario)Session["usuarios"]).SCodSuc + "|";//-- COD ENTREGA ESTADO CUENTA|

            sDatos = sDatos + dsDS.Tables[0].Rows[0]["COD_DIRECCION_1"].ToString() + "|";//-- COD DIRECCION 1|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["DIRECCION_1"].ToString() + "|";//-- DIRECCION 1|

            sDatos = sDatos + dsDS.Tables[0].Rows[0]["COD_TELEFONO_1"].ToString() + "|";//-- COD TELEFONO 1|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["NUMERO_TELEFONO_1"].ToString() + "|";//-- NUMERO TELEFONO 1|

            sDatos = sDatos + dsDS.Tables[0].Rows[0]["COD_DIRECCION_2"].ToString() + "|";//-- COD DIRECCION 2|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["DIRECCION_2"].ToString() + "|";//-- DIRECCION 2|

            sDatos = sDatos + dsDS.Tables[0].Rows[0]["COD_TELEFONO_2"].ToString() + "|";//-- COD TELEFONO 2|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["NUMERO_TELEFONO_2"].ToString() + "|";//-- NUMERO TELEFONO 2|

            sDatos = sDatos + dsDS.Tables[0].Rows[0]["EMAIL"].ToString() + "|";//-- EMAIL|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["TOTAL_INGRESOS"].ToString() + "|";//-- TOTAL INGRESOS|
            sDatos = sDatos + dsDS.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString();//-- NUMERO CUENTA.

            //---GUARDAMOS LA TRAMA ENTRADA AL WEB SERVICES
            GuardarTramasEntrada(lblIdentificacion.Text, "SOLICITUD", sDatos, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return false;
            }

            //--CONSUMO WEB SERVICES
            (new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_tarjeta_principal.php?wsdl", lblUsuario.Text, lblContrasena.Text, "CreaClientePrincipal", "datos", sDatos, out sRespuesta, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                int iposY = 0;
                int iposX = 0;

                iposX = sRespuesta.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                iposY = sRespuesta.IndexOf("</return>");

                sRespuesta = sRespuesta.Substring(iposX, iposY - iposX);

                char[] delimiterChars = { '|' };
                string[] words = sRespuesta.Split(delimiterChars);

                if (words.Length != 1)
                {
                    if (words[1] == "CLIENTE REGISTRADO")
                    {
                        sCodigoClienteCaptec = words[0];
                    }
                    else
                    {
                        sMensajeErrorWebServices = words[0];
                    }
                }
                else
                {
                    sMensajeErrorWebServices = sRespuesta;
                }
            }
            else
            {
                sMensajeErrorWebServices = sMensajeError;
            }

            if (sMensajeErrorWebServices.Length == 0)
            {
                GuardarTramasSalida(lblIdentificacion.Text, "SOLICITUD", sDatos, "RESPUESTA : CLIENTE REGISTRADO " + "CODIGO CLIENTE: " + sCodigoClienteCaptec, out sMensajeError, out sEtiqueta, txtCodigoSocio.Text, sCodigoClienteCaptec);
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return false;
                }
                return true;
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: CREAR CLIENTE EN CAPTEC", sMensajeErrorWebServices, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: CREAR CLIENTE EN CAPTEC 12");
                    return false;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return false;
                }
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: CREAR CLIENTE EN CAPTEC", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: CREAR CLIENTE EN CAPTEC");
                return false;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return false;
            }
        }
    }

    #region CONSULTAR CLIENTE
    private void ConsultarClienteTarjeta(string sIdentificacion, out string codigoSocioCAPTEC, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        codigoSocioCAPTEC = "";
        string sRespuesta;

        try
        {
            (new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_tarjeta_principal.php?wsdl", lblUsuario.Text, lblContrasena.Text, "BuscaClientePrincipal", "cedula", sIdentificacion,
                                                     out sRespuesta, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                int iposY = 0;
                int iposX = 0;

                iposX = sRespuesta.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                iposY = sRespuesta.IndexOf("</return>");

                sRespuesta = sRespuesta.Substring(iposX, iposY - iposX);

                char[] delimiterChars = { '/' };
                string[] words = sRespuesta.Split(delimiterChars);

                char[] sChars = { '|' };
                string[] sCharsVerificar = words[0].Split(sChars);

                if (sCharsVerificar.Length != 1)
                {
                    sMensajeError = "OK";
                    codigoSocioCAPTEC = sCharsVerificar[0];
                }
                else
                {
                    sEtiqueta = "MENSAJE_WS";
                    sMensajeError = sRespuesta;
                }
            }
            else
            {
                return;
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

            sEtiqueta = "EXCEPTION";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }
    #endregion
}


public class ITextEvents : PdfPageEventHelper
{

    r2d2 r = new r2d2();

    // This is the contentbyte object of the writer
    PdfContentByte cb;

    // we will put the final number of pages in a template
    PdfTemplate headerTemplate, footerTemplate;

    // this is the BaseFont we are going to use for the header / footer
    BaseFont bf = null;

    // This keeps track of the creation time
    DateTime PrintTime = DateTime.Now;


    #region Fields
    private string _header;
    #endregion

    #region Properties
    public string Header
    {
        get { return _header; }
        set { _header = value; }
    }
    #endregion


    public override void OnOpenDocument(PdfWriter writer, Document document)
    {
        try
        {
            PrintTime = DateTime.Now;
            bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
            cb = writer.DirectContent;
            headerTemplate = cb.CreateTemplate(100, 100);
            footerTemplate = cb.CreateTemplate(50, 50);
        }
        catch (DocumentException de)
        {
            //handle exception here
        }
        catch (System.IO.IOException ioe)
        {
            //handle exception here
        }
    }

    public override void OnEndPage(iTextSharp.text.pdf.PdfWriter writer, iTextSharp.text.Document document)
    {
        base.OnEndPage(writer, document);

        iTextSharp.text.Font baseFontNormal = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12f, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);

        iTextSharp.text.Font baseFontBig = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12f, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.BLACK);

        PdfPTable tablaCabecera = new PdfPTable(1); //2
        tablaCabecera.WidthPercentage = 100;
        tablaCabecera.TotalWidth = document.PageSize.Width;
        tablaCabecera.HorizontalAlignment = 0;


        iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\ContratoTC_cab.png");
        imagen.BorderWidth = 0;
        imagen.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
        imagen.UseVariableBorders = true;
        imagen.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
        float percentage = 0.0f;
        percentage = 100 / imagen.Width;
        // imagen.ScalePercent(percentage * 100);

        // A gregar tabla para titulo
        /*
            PdfPTable tTitIni = new PdfPTable(1);
            tTitIni.WidthPercentage = 100;
            tTitIni.TotalWidth = document.PageSize.Width - 90;
            tTitIni.HorizontalAlignment = 0;
            float[] widthstTitIni = new float[] { .5f };
            tTitIni.SetWidths(widthstTitIni);

            PdfPCell celd = new PdfPCell(new Phrase("FORMATO ENTREGA DE PLÁSTICO\n\n", baseFontBig));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            tTitIni.AddCell(celd);
        
            PdfPCell celdaImg1 = new PdfPCell((tTitIni));
            celdaImg1.HorizontalAlignment = Element.ALIGN_CENTER;
            celdaImg1.UseVariableBorders = true;
            celdaImg1.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
            celdaImg1.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
            celdaImg1.PaddingTop = 0f;
            celdaImg1.PaddingBottom = 0f;
            celdaImg1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
            celdaImg1.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
            tablaCabecera.AddCell(celdaImg1);
        */

        PdfPCell celdaImg = new PdfPCell((imagen));
        celdaImg.HorizontalAlignment = Element.ALIGN_RIGHT;
        celdaImg.UseVariableBorders = true;
        celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
        celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
        celdaImg.PaddingTop = 10f;
        celdaImg.PaddingBottom = 0f;
        celdaImg.PaddingLeft = 10f;
        celdaImg.PaddingRight = 10f;
        celdaImg.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
        celdaImg.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
        tablaCabecera.AddCell(celdaImg);

        /*  String text = "Page " + writer.PageNumber + " of ";

          //Add paging to header
          {
              cb.BeginText();
              cb.SetFontAndSize(bf, 12);
              cb.SetTextMatrix(document.PageSize.GetRight(200), document.PageSize.GetTop(45));
              cb.ShowText(text);
              cb.EndText();
              float len = bf.GetWidthPoint(text, 12);
              //Adds "12" in Page 1 of 12
              cb.AddTemplate(headerTemplate, document.PageSize.GetRight(200) + len, document.PageSize.GetTop(45));
          }
          //Add paging to footer
          {
              cb.BeginText();
              cb.SetFontAndSize(bf, 12);
              cb.SetTextMatrix(document.PageSize.GetRight(180), document.PageSize.GetBottom(30));
              cb.ShowText(text);
              cb.EndText();
              float len = bf.GetWidthPoint(text, 12);
              cb.AddTemplate(footerTemplate, document.PageSize.GetRight(180) + len, document.PageSize.GetBottom(30));
          }
       */

        //call WriteSelectedRows of PdfTable. This writes rows from PdfWriter in PdfTable
        //first param is start row. -1 indicates there is no end row and all the rows to be included to write
        //Third and fourth param is x and y position to start writing
        tablaCabecera.WriteSelectedRows(0, -1, 0, document.PageSize.Height - 10, writer.DirectContent);


        PdfPTable tablaFooter = new PdfPTable(1); //2
        tablaFooter.WidthPercentage = 100;
        tablaFooter.TotalWidth = document.PageSize.Width;
        tablaFooter.HorizontalAlignment = 0;


        iTextSharp.text.Image imagenFooter = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\ContratoTC_footer.png");
        imagenFooter.BorderWidth = 0;
        imagenFooter.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
        imagenFooter.UseVariableBorders = true;
        imagenFooter.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;

        PdfPCell celdaImgFootter = new PdfPCell((imagenFooter));
        celdaImgFootter.HorizontalAlignment = Element.ALIGN_RIGHT;
        celdaImgFootter.UseVariableBorders = true;
        celdaImgFootter.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
        celdaImgFootter.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
        celdaImgFootter.PaddingTop = 0f;
        celdaImgFootter.PaddingBottom = 0f;
        celdaImgFootter.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
        celdaImgFootter.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
        tablaFooter.AddCell(celdaImgFootter);

        tablaFooter.WriteSelectedRows(0, -1, 0, document.PageSize.GetBottom(120), writer.DirectContent);
    }

    public override void OnCloseDocument(PdfWriter writer, Document document)
    {
        base.OnCloseDocument(writer, document);

        headerTemplate.BeginText();
        headerTemplate.SetFontAndSize(bf, 12);
        headerTemplate.SetTextMatrix(0, 0);
        headerTemplate.ShowText((writer.PageNumber - 1).ToString());
        headerTemplate.EndText();

        footerTemplate.BeginText();
        footerTemplate.SetFontAndSize(bf, 12);
        footerTemplate.SetTextMatrix(0, 0);
        footerTemplate.ShowText((writer.PageNumber - 1).ToString());
        footerTemplate.EndText();

    }


}
