using System;
using System.Collections.Generic;
using System.Linq;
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
using CapaDeValidacion;
using System.Text.RegularExpressions;

public partial class rptImprConcep : System.Web.UI.Page
{
    string sError;
    string sPVError, sMensajeErrorAUDI, sMensajeAUDI, sEtiquetaAUDI, sCodigoErrorAUDI;
    const string CODIGO_OPCION = "C10_F_LICITUD_GENERAR";
    string sSubCodigo = "LICITUD_FONDOS_GENERAR";
    protected void Page_Load(object sender, EventArgs e)
    {
        preparaImpresionNeo();
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            try
            {
                chkEfectivo.Enabled = false;
                chkCheque.Enabled = false;
                txtsecuencia.Text = "";

                string sNumCuenta = Request["sNumC"].ToString();
                string sCodigoProducto = Request["sProd"].ToString();
                string scodigoMoneda = Request["sMod"].ToString();
                string imprimir = "N";
                try
                {
                    imprimir = Request["sImprime"].ToString();
                }
                catch (Exception ex)
                {

                }
                txtCodigoSocio.Text = Request["sCodSocio"].ToString();
                lblSaldoTransa.Text = Request["sSaldoTransa"].ToString();
                lblConcepto.Text = Request["sConcepto"].ToString();
                lblCodProducto.Text = sCodigoProducto;
                lblCodMoneda.Text = scodigoMoneda;
                lblCuenNumCuenta.Text = sNumCuenta;
                try
                {
                    lblSecuenciaLicitud.Text = Request["sSecuenciaLicitud"].ToString();
                }
                catch (Exception ex)
                {
                    lblSecuenciaLicitud.Text = "";
                }

                cmdGuardaLicitud.Visible = true;

                if (imprimir == "S")
                {
                    cmdGuardaLicitud.Visible = false;
                    cmdImprimir.Visible = true;
                }

                lblefectivo.Text = Request["sEfectivo"].ToString();
                lblcheque.Text = Request["sCheque"].ToString();
                string sEfectivo = Request["sEfectivo"].ToString();//+  + "&sCheque=" + sCheque;
                string sCheque = Request["sCheque"].ToString();

                if (sEfectivo == "S")
                    chkEfectivo.Checked = true;
                else
                    chkEfectivo.Checked = false;

                if (sCheque == "S")
                    chkCheque.Checked = true;
                else
                    chkCheque.Checked = false;

                //parametros entrantes desde transferencias
                lblCodTransa.Text = Request["sCodTransa"].ToString();
                //lblValTransf.Text = Request["sMontoTrasf"].ToString();


                DataSet dtk = (new clsInformacion((objGeneral)Session["servidor"])).devuelveProfesionesIngresoSocio("1", out sError);
                ddlProfesionSocio2.DataSource = dtk.Tables[0];
                ddlProfesionSocio2.DataTextField = "DESCRIPCION";
                ddlProfesionSocio2.DataValueField = "CODIGO_PROFESION";
                ddlProfesionSocio2.DataBind();
                ddlProfesionSocio2_TextChanged(null, null);

                DataSet dtk1 = (new clsInformacion((objGeneral)Session["servidor"])).devuelveProfesionesIngresoSocio("1", out sError);
                ddlProfesionSocio3.DataSource = dtk1.Tables[0];
                ddlProfesionSocio3.DataTextField = "DESCRIPCION";
                ddlProfesionSocio3.DataValueField = "CODIGO_PROFESION";
                ddlProfesionSocio3.DataBind();
                ddlProfesionSocio3_TextChanged(null, null);

                DataSet dtj = (new clsInformacion((objGeneral)Session["servidor"])).devuelveTipoIdentificacionIngresoSocio(out sError);
                if (sError.Length == 0)
                {
                    ddlTipoIdenReal.DataSource = dtj.Tables[0];
                    ddlTipoIdenReal.DataTextField = "DESCRIPCION";
                    ddlTipoIdenReal.DataValueField = "CODIGO";
                    ddlTipoIdenReal.DataBind();
                    ddlTipoIdenReal_TextChanged(null, null);

                    ddltipoidTitular.DataSource = dtj.Tables[0];
                    ddltipoidTitular.DataTextField = "DESCRIPCION";
                    ddltipoidTitular.DataValueField = "CODIGO";
                    ddltipoidTitular.DataBind();
                    ddltipoidTitular_TextChanged(null, null);

                    ddltipoidApoderado.DataSource = dtj.Tables[0];
                    ddltipoidApoderado.DataTextField = "DESCRIPCION";
                    ddltipoidApoderado.DataValueField = "CODIGO";
                    ddltipoidApoderado.DataBind();
                    ddltipoidApoderado_TextChanged(null, null);
                }

                _permisoBusquedaRol();
                _cargaInicialOriDestFondos();


                DataSet dt = null;

                try
                {
                    dt = (new clsCaja((objGeneral)Session["servidor"])).CargarP_DATOS_LICITUD_FONDOS(sNumCuenta, sCodigoProducto,
                                                                                            scodigoMoneda, ((objUsario)Session["usuarios"]).SCodigoEmp, lblSecuenciaLicitud.Text,out sPVError, out sError);
                    if (sError.Length == 0)
                    {
                        if (sPVError.Length == 0)
                        {
                            if (dt.Tables[0].Rows.Count != 0)
                            {
                                lblAux.Text = "1";

                                lblAgenciaSocio.Text = dt.Tables[0].Rows[0]["desc_sucursal_socio"].ToString().ToUpper();
                                lblAgenciaRealiza.Text = dt.Tables[0].Rows[0]["desc_sucursal_rea"].ToString().ToUpper();

                                lblProducto.Text = dt.Tables[0].Rows[0]["PRODUCTO"].ToString();
                                txtRazonSocial.Text = dt.Tables[0].Rows[0]["nombre"].ToString();
                                txtRuc.Text = dt.Tables[0].Rows[0]["cedula"].ToString();

                                txtCiudad.Text = dt.Tables[0].Rows[0]["ciudad"].ToString();
                                txtDireccion.Text = dt.Tables[0].Rows[0]["direccion"].ToString();
                                // informacion representante legal juridas o apoderado                       
                                txtRepresentanteLegal.Text = dt.Tables[0].Rows[0]["APODERADO_NOMBRE"].ToString();
                                txtApoIdentificacion.Text = dt.Tables[0].Rows[0]["APODERADO_IDENTIFICACION"].ToString();

                                if (dt.Tables[0].Rows[0]["APODERADO_TIPO_IDENTIFICACION"].ToString().Trim().Length != 0)
                                {
                                    ddltipoidApoderado.SelectedValue = dt.Tables[0].Rows[0]["APODERADO_TIPO_IDENTIFICACION"].ToString();
                                    ddltipoidApoderado_TextChanged(null, null);
                                }
                                else
                                {
                                    ddltipoidApoderado.SelectedIndex = 0;
                                    ddltipoidApoderado_TextChanged(null, null);
                                }
                                
                                //txtApoTipoId.Text = dt.Tables[0].Rows[0]["APODERADO_TIPO_IDENTIFICACION"].ToString();



                                txtTelefono.Text = dt.Tables[0].Rows[0]["telefono"].ToString();

                                ViewState["concep"] = dt.Tables[0];
                                //lblOtros.Text = "Otros(Especificar SI LA CUENTA NO ES\"" + dt.Tables[0].Rows[0]["PRODUCTO"].ToString() + "\")";

                                txtLugTrabajo.Text = dt.Tables[0].Rows[0]["Nombre_Institucion"].ToString(); //lUGAR DE TRABAJO BENEFICIARIO
                                txtDireccTrabajo.Text = dt.Tables[0].Rows[0]["Direcc_empresa"].ToString(); //DIRECCION DE TRABAJO BENEFICIARIO

                                txtCodSubActi.Text = dt.Tables[0].Rows[0]["CODIGO_OCUPACION_PRINCIPAL"].ToString();
                                txtProfesionSocio1.Text = dt.Tables[0].Rows[0]["CODIGO_PROFESION"].ToString();
                                txtProfesionSocio1_TextChanged(null, null);

                                txtsecuencia.Text = dt.Tables[0].Rows[0]["SECUENCIA"].ToString();

                                ddltipoidTitular.SelectedValue = dt.Tables[0].Rows[0]["CODIGO_IDENTIFICACION_TITULAR"].ToString();
                                ddltipoidTitular_TextChanged(null, null);

                                lblauxtipo_licitud.Text = dt.Tables[0].Rows[0]["TIPO_LICITUD"].ToString();
                                //if (lblauxtipo_licitud.Text == "D") //RETIRO
                                //{
                                //    ddlUtilizaFondos.Visible = false;
                                //}

                                #region LICITUD DE FONDOS MODIFICADOS
                                try
                                {
                                    divMismoIngre.Visible = false;
                                    lblTipoRepres.Text = dt.Tables[0].Rows[0]["tipo_persona"].ToString();

                                    if (lblTipoRepres.Text == "PR")
                                        divMismoIngre.Visible = true;
                                }
                                catch (Exception ex)
                                {
                                    lblTipoRepres.Text = "";
                                }
                                #endregion

                                //persona que realiza la transaccion
                                if (imprimir == "S")
                                {
                                    #region LICITUD DE FONDOS MODIFICADOS
                                    rblSocMantMismoIngre.SelectedValue = dt.Tables[0].Rows[0]["mismo_ingreso"].ToString();
                                    rblSocMantMismoIngre_SelectedIndexChanged(null, null);
                                    txtNuevoIngresoSocio.Text = dt.Tables[0].Rows[0]["descripcion_nuevo_ingreso"].ToString();
                                    #endregion

                                    //txtNombReaTrans.Text = dt.Tables[0].Rows[0]["nombres_orig_transf"].ToString();
                                    //txtCiReaTrans.Text = dt.Tables[0].Rows[0]["numero_id_orig_transf"].ToString();
                                    txtNombReaTrans.Text = dt.Tables[0].Rows[0]["nombre_realtransac"].ToString();
                                    txtCiReaTrans.Text = dt.Tables[0].Rows[0]["ci_ruc_realtransac"].ToString();
                                    txtNombReaTrans.Enabled = false;
                                    txtCiReaTrans.Enabled = false;
                                    ddlTipoIdenReal.Enabled = false;
                                    txtReaTipoId.Enabled = false;
                                    //btnCargarDatos_Click(null, null);

                                    txtCiudadReaTrans.Text = dt.Tables[0].Rows[0]["ciudad_orig_transf"].ToString();
                                    txtDirecReaTrans.Text = dt.Tables[0].Rows[0]["direccion_orig_transf"].ToString();
                                    txtTelfReaTrans.Text = dt.Tables[0].Rows[0]["telefono_orig_transf"].ToString();
                                    txtCodSubActi2.Text = dt.Tables[0].Rows[0]["codigo_ocup_prinp_ORIG_TRANSF"].ToString();
                                    txtProfesionSocio2.Text = dt.Tables[0].Rows[0]["codigo_prof_orig_transf"].ToString();
                                    txtProfesionSocio2_TextChanged(null, null);

                                    txtDirecTrabReaTrans.Text = dt.Tables[0].Rows[0]["Direcc_empresa_ORIG_TRANSF"].ToString(); // DIRECCION DE TRABAJO QUIEN REALIZA LA TRANSFERENCIA
                                    txtNombEmpReaTransa.Text = dt.Tables[0].Rows[0]["Nombre_Institucion_orig_transf"].ToString(); //LUGAR DE TRABAJO QUIEN REALIZA LA TRANSFERENCIA
                                    ddlTipoIdenReal.SelectedValue = dt.Tables[0].Rows[0]["Nombre_Institucion_orig_transf"].ToString();
                                    ddlTipoIdenReal_TextChanged(null, null);

                                    txtCiReaTrans.Enabled = false;
                                    btnCargarDatos.Enabled = false;


                                    #region origen fondos
                                    txtVplaca.Text = dt.Tables[0].Rows[0]["vvplaca"].ToString();
                                    txtVmarca.Text = dt.Tables[0].Rows[0]["vvmarca"].ToString();

                                    txtVmodelo.Text = dt.Tables[0].Rows[0]["vvmodelo"].ToString();
                                    txtVanio.Text = dt.Tables[0].Rows[0]["vvanio"].ToString();
                                    txtVItipo.Text = dt.Tables[0].Rows[0]["vitipo"].ToString();

                                    txtVIdireccion.Text = dt.Tables[0].Rows[0]["vidireccion"].ToString();
                                    txtVIDueno.Text = dt.Tables[0].Rows[0]["viduenio"].ToString();
                                    txtGRremesedora.Text = dt.Tables[0].Rows[0]["gremesadora"].ToString();
                                    txtGRpais.Text = dt.Tables[0].Rows[0]["gpais_proc"].ToString();
                                    txtGRnombreremitente.Text = dt.Tables[0].Rows[0]["gnombre_remi"].ToString();

                                    txtLLugarTrabajo.Text = dt.Tables[0].Rows[0]["llugar_Trabajo"].ToString();
                                    txtLtiempo.Text = dt.Tables[0].Rows[0]["ltiempo_aho"].ToString();
                                    txtlugarahorros.Text = dt.Tables[0].Rows[0]["lubicacion_aho"].ToString();
                                    txtHanteceor.Text = dt.Tables[0].Rows[0]["hantecesor"].ToString();
                                    txtPnombreotorgante.Text = dt.Tables[0].Rows[0]["potorgante"].ToString();
                                    txtDdeudor.Text = dt.Tables[0].Rows[0]["ddeudor"].ToString();
                                    txtVcomprador.Text = dt.Tables[0].Rows[0]["comprador"].ToString();
                                    txtGRparentesco.Text = dt.Tables[0].Rows[0]["parentesco"].ToString();
                                    txtparentesco.Text = dt.Tables[0].Rows[0]["parentesco"].ToString();

                                    txtVIComprador.Text = dt.Tables[0].Rows[0]["comprador"].ToString();

                                    txtDparentesco.Text = dt.Tables[0].Rows[0]["parentesco"].ToString();
                                    txtGRmotivo.Text = dt.Tables[0].Rows[0]["motivo"].ToString();
                                    txtPmotivo.Text = dt.Tables[0].Rows[0]["motivo"].ToString();
                                    txtDmotivo.Text = dt.Tables[0].Rows[0]["motivo"].ToString();
                                    txtOMotivo.Text = dt.Tables[0].Rows[0]["motivo"].ToString();
                                    txtOCredito.Text = dt.Tables[0].Rows[0]["motivo"].ToString();

                                    pnlDestinofondos.Enabled = false;

                                    if (lblRolUsuario.Text == "SUPERVISOR") // solo con rol SUPERVISOR PUEDE MOFIFICAR LA LICITUD
                                    {
                                        cmdModificar.Visible = true;
                                        pnlOrigenfondos.Enabled = true;
                                    }
                                    else
                                    {
                                        cmdModificar.Visible = false;
                                        pnlOrigenfondos.Enabled = false;
                                    }

                                    try
                                    {
                                        ddlOrigenFondos.SelectedValue = dt.Tables[0].Rows[0]["COD_FONDS_PROVE"].ToString();
                                        ddlOrigenFondos_SelectedIndexChanged(null, null);

                                        ddlUtilizaFondos.SelectedValue = dt.Tables[0].Rows[0]["COD_FONDOS_DESTINO"].ToString();
                                        ddlUtilizaFondos_SelectedIndexChanged(null, null);

                                        txtOrigenOtros.Text = dt.Tables[0].Rows[0]["OTROS_ORIGEN"].ToString();
                                        txtUtilizaFondOtros.Text = dt.Tables[0].Rows[0]["OTROS_DESTINO"].ToString();

                                    }
                                    catch (Exception ex)
                                    {
                                        ddlOrigenFondos.DataSource = null;
                                        ddlOrigenFondos.DataBind();

                                        ddlUtilizaFondos.DataSource = null;
                                        ddlUtilizaFondos.DataBind();
                                    }

                                    txtINActEcoNego.Text = dt.Tables[0].Rows[0]["actividad_eco_nego"].ToString();
                                    txtINLugNegocio.Text = dt.Tables[0].Rows[0]["lugar_negocio"].ToString();
                                    txtINDetProdVente.Text = dt.Tables[0].Rows[0]["motivo"].ToString();
                                    txtINPerVenCorrespondeDep.Text = dt.Tables[0].Rows[0]["periodo_venta"].ToString();

                                    txtATLugTrabajo.Text = dt.Tables[0].Rows[0]["llugar_Trabajo"].ToString();
                                    txtATTeniaAhorros.Text = dt.Tables[0].Rows[0]["lubicacion_aho"].ToString();
                                    txtATTiempoAhorro.Text = dt.Tables[0].Rows[0]["ltiempo_aho"].ToString();

                                    txtPOInsFinanMantInver.Text = dt.Tables[0].Rows[0]["ins_mant_inversion"].ToString();
                                    txtPOTiempoAho.Text = dt.Tables[0].Rows[0]["ltiempo_aho"].ToString();

                                    txtPPNomPrestamista.Text = dt.Tables[0].Rows[0]["nombre_prestamista"].ToString();
                                    txtPPParentescoRela.Text = dt.Tables[0].Rows[0]["parentesco"].ToString();


                                    txtInvProd_serv.Text = dt.Tables[0].Rows[0]["inv_prod_servicio"].ToString();
                                    txtAdqEquiMaq.Text = dt.Tables[0].Rows[0]["adq_equipo_maquinaria"].ToString();
                                    txtPagPublicidad.Text = dt.Tables[0].Rows[0]["pago_publicidad"].ToString();

                                    txtSueldos.Text = dt.Tables[0].Rows[0]["sueldo"].ToString();
                                    txtBonificaciones.Text = dt.Tables[0].Rows[0]["bonificaciones"].ToString();
                                    txtDecimoXIII.Text = dt.Tables[0].Rows[0]["decimo_xiii"].ToString();
                                    txtDecimoXIV.Text = dt.Tables[0].Rows[0]["decimo_xiv"].ToString();
                                    #endregion

                                }
                                else
                                {
                                    #region LICITUD DE FONDOS MODIFICADOS
                                    txtNombReaTrans.Text = dt.Tables[0].Rows[0]["nombre_realiza_transa"].ToString();
                                    txtCiReaTrans.Text = dt.Tables[0].Rows[0]["cedula_realiza_transa"].ToString();
                                    #endregion

                                    #region LICITUD DE FONDOS MODIFICADOS
                                    if (txtNombReaTrans.Text.Length == 0)
                                        txtNombReaTrans.Enabled = true;
                                    else
                                        txtNombReaTrans.Enabled = false;

                                    if (txtCiReaTrans.Text.Length == 0)
                                        txtCiReaTrans.Enabled = true;
                                    else
                                        txtCiReaTrans.Enabled = false;
                                    #endregion

                                    txtCiudadReaTrans.Text = "";
                                    txtDirecReaTrans.Text = "";
                                    txtTelfReaTrans.Text = "";
                                    txtCodSubActi2.Text = "";
                                    txtProfesionSocio2.Text = "";
                                    txtNombReaTrans.Enabled = true;
                                    txtCiReaTrans.Enabled = true;
                                    ddlTipoIdenReal.Enabled = true;
                                    txtReaTipoId.Enabled = true;

                                    txtDirecTrabReaTrans.Text = "";
                                    txtNombEmpReaTransa.Text = "";

                                    txtVplaca.Text = "";
                                    txtVmarca.Text = "";

                                    txtVmodelo.Text = "";
                                    txtVanio.Text = "";
                                    txtVItipo.Text = "";

                                    txtVIdireccion.Text = "";
                                    txtVIDueno.Text = "";
                                    txtGRremesedora.Text = "";
                                    txtGRpais.Text = "";
                                    txtGRnombreremitente.Text = "";

                                    txtLLugarTrabajo.Text = "";
                                    txtLtiempo.Text = "";
                                    txtlugarahorros.Text = "";
                                    txtHanteceor.Text = "";
                                    txtPnombreotorgante.Text = "";
                                    txtDdeudor.Text = "";
                                    txtVcomprador.Text = "";
                                    txtGRparentesco.Text = "";
                                    txtparentesco.Text = "";

                                    txtDparentesco.Text = "";
                                    txtGRmotivo.Text = "";
                                    txtPmotivo.Text = "";
                                    txtDmotivo.Text = "";
                                    txtOMotivo.Text = "";
                                    txtOCredito.Text = "";

                                    cmdModificar.Visible = false;

                                    pnlOrigenfondos.Enabled = true;
                                    pnlDestinofondos.Enabled = true;

                                    if (dt.Tables[0].Rows[0]["TIPO_LICITUD"].ToString() == "C") // licitud por credito
                                    {
                                        ddlOrigenFondos.Enabled = false;
                                        ddlOrigenFondos.SelectedValue = "30";
                                        ddlOrigenFondos_SelectedIndexChanged(null, null);
                                        txtOCredito.Text = dt.Tables[0].Rows[0]["NUMERO_TRANSACCION"].ToString();

                                        ddlUtilizaFondos.Enabled = false;
                                        ddlUtilizaFondos.SelectedValue = "17";
                                        ddlUtilizaFondos_SelectedIndexChanged(null, null);


                                    }
                                }
                            }
                            else
                            {
                                OKMessageBox1.ShowMessage("Exception : No existe informacion de la licitud, producto " + sCodigoProducto + " y Num. cta  " + sNumCuenta + "-" + sError);
                                return;
                            }
                        }
                        else
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: DATOS LICITUD", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: DATOS LICITUD");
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
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: DATOS LICITUD", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: DATOS LICITUD");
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
                { OKMessageBox1.ShowMessage(ex.ToString()); }

                try
                {
                    //DataSet dsec = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select codigo, descripcion "
                    //                                                                                      + "from CONF_ACTIV_ECO_SOCIO "
                    //                                                                                      + "where trim(codigo) = '" + txtCodSubActi.Text + "'" + " and rownum=1", out sError));
                    DataSet dsec = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select codigo, descripcion "
                                                                                                            + "from VIMACOOP.sifv_actividades_economicas "
                                                                                                            + "where trim(codigo) = '" + txtCodSubActi.Text + "'" + " and rownum=1", out sError));
                    if (dsec.Tables[0].Rows.Count == 0)
                    {
                        OKMessageBox1.ShowMessage("ACTUALIZAR LA ACTIVIDAD ECONOMICA DEL SOCIO");
                    }
                    else
                    {
                        txtDescSector.Text = dsec.Tables[0].Rows[0]["descripcion"].ToString();
                    }
                    //DataSet dsec1 = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select codigo, descripcion "
                    //                                                                                     + "from CONF_ACTIV_ECO_SOCIO "
                    //                                                                                     + "where trim(codigo) = '" + txtCodSubActi2.Text + "'" + " and rownum=1", out sError));
                    DataSet dsec1 = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select codigo, descripcion "
                                                                                                            + "from VIMACOOP.sifv_actividades_economicas "
                                                                                                            + "where trim(codigo) = '" + txtCodSubActi2.Text + "'" + " and rownum=1", out sError));
                    //if (dsec1.Tables[0].Rows.Count == 0)
                    //{
                    //    OKMessageBox1.ShowMessage("ACTUALIZAR LA ACTIVIDAD ECONOMICA DE LA PERSONA REALIZA LA TRANSACCION");

                    //}
                    //else
                    //{
                    //    txtDescSectorReaTrans.Text = dsec1.Tables[0].Rows[0]["descripcion"].ToString();
                    //}
                }
                catch { }
                CargarDatos();
                CargarDatos1();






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

                OKMessageBox1.ShowMessage("Exception : CARGAR LICITUD DE FONDOS<br>" + "Ha ocurrido un error al momento de cargar la licitud de fondos..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea + "<br>" +
                                          "Nombre del Archivo: " + fileName);
            }
        }
    }

    public void _cargaInicialOriDestFondos()
    {
        try
        {
            DataSet ds;
            string sMensajeError, sEtiqueta;

            TiposFondos("2", out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlOrigenFondos.DataValueField = "CODIGO";
                ddlOrigenFondos.DataTextField = "DESCRIPCION";

                ddlOrigenFondos.DataSource = ds.Tables[0];
                ddlOrigenFondos.DataBind();

                this.ddlOrigenFondos.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Seleccione --", "0"));

                ddlOrigenFondos_SelectedIndexChanged(null, null);
            }
            else
            {
                OKMessageBox1.ShowMessage(sEtiqueta + "<br>" + sMensajeError);
                return;
            }


            TiposFondos("1", out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlUtilizaFondos.DataValueField = "CODIGO";
                ddlUtilizaFondos.DataTextField = "DESCRIPCION";

                ddlUtilizaFondos.DataSource = ds.Tables[0];
                ddlUtilizaFondos.DataBind();

                this.ddlUtilizaFondos.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Seleccione --", "0"));

                ddlUtilizaFondos_SelectedIndexChanged(null, null);
            }
            else
            {
                OKMessageBox1.ShowMessage(sEtiqueta + "<br>" + sMensajeError);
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

            OKMessageBox1.ShowMessage("Exception : CARGAR TIPOS FONDOS<br>" + "Ha ocurrido un error al momento de cargar los tipos de fondos..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName);
        }
    }

    public void TiposFondos(string sCodigoFondo, out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        ds = null;

        try
        {
            ds = (new clsCaja((objGeneral)Session["servidor"])).ListaTiposFondos(sCodigoFondo, out sError);
            if (sError.Length != 0)
            {
                sEtiqueta = "ERROR : TIPOS FONDOS";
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

            OKMessageBox1.ShowMessage("Exception : TIPOS FONDOS<br>" + "Ha ocurrido un error al momento de cargar los tipos de fondos..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName);
        }
    }

    private void CargarDatos()
    {
        try
        {
            // recuperaSector();
            DataSet dt2 = (new clsInformacion((objGeneral)Session["servidor"])).devuelveSubSectorActividadIngresoSocio(txtCodSubActi.Text, out sError);
            ddlSubCodOcupaInd.DataSource = dt2.Tables[0];
            ddlSubCodOcupaInd.DataTextField = "DESCRIPCION";
            ddlSubCodOcupaInd.DataValueField = "CODIGO";
            ddlSubCodOcupaInd.DataBind();
            ddlSubCodOcupaInd_TextChanged(null, null);
            ddlSubCodOcupaInd.Focus();


        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex + ": No existe la Actividad Económica..");
        }

    }

    private void CargarDatos1()
    {
        try
        {
            // recuperaSector();
            DataSet dt2 = (new clsInformacion((objGeneral)Session["servidor"])).devuelveSubSectorActividadIngresoSocio(txtCodSubActi2.Text, out sError);
            ddlSubCodOcupaInd2.DataSource = dt2.Tables[0];
            ddlSubCodOcupaInd2.DataTextField = "DESCRIPCION";
            ddlSubCodOcupaInd2.DataValueField = "CODIGO";
            ddlSubCodOcupaInd2.DataBind();
            ddlSubCodOcupaInd2_TextChanged(null, null);
            ddlSubCodOcupaInd2.Focus();


        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex + ": No existe la Actividad Económica..");
        }

    }

    //private void recuperaSector()
    //{

    //    objUsario objUse = (objUsario)Session["usuarios"];
    //    objGeneral objGen = (objGeneral)Session["servidor"];

    //    DataSet dsec = ((new clsInformacion(objGen)).CargarDatosSql("select codigo, descripcion "
    //                                                                  + "from CONF_ACTIV_ECO_SOCIO "
    //                                                                  + "where trim(codigo) = '" + txtCodSubActi.Text + "'", out sError));
    //    txtDescSector.Text = dsec.Tables[0].Rows[0]["descripcion"].ToString();

    //}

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
            string txtFilePath = r.pathTemp + @"temp\Licitud_" + sIP + ".doc";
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
        string fic = r.pathTemp + @"temp\Licitud_" + sIP + ".doc";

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

    protected void brnSector_Click(object sender, EventArgs e)
    {
        lblbandera.Text = "";
        lblbandera.Text = "1";
        PanelSectores.Visible = true;
    }
    protected void btnSector_Click(object sender, EventArgs e)
    {
        if (txtFiltro.Text.Trim().Length >= 0)
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"]; DataSet dt = (new clsInformacion(objGen)).CargarDatosP_SECTORES(txtFiltro.Text, out sError);
            grdSectores.DataSource = dt.Tables[0];
            grdSectores.DataBind();
        }
        // ModalPopupExtender7.Show();
    }
    protected void grdSectores_SelectedIndexChanged(object sender, EventArgs e)
    {
        // txtCodSubActi.Text = ddlSecActi.SelectedValue;

        try
        {
            grdSectores.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

            txtCodSubActi.Text = ((Label)grdSectores.SelectedRow.FindControl("lblCodigo")).Text;
            txtDescSector.Text = ((Label)grdSectores.SelectedRow.FindControl("lblDescripcion")).Text;

            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dti = (new clsInformacion(objGen)).devuelveSubSectorActividadIngresoSocio(txtCodSubActi.Text, out sError);
            ddlSubCodOcupaInd.DataSource = dti.Tables[0];
            ddlSubCodOcupaInd.DataTextField = "DESCRIPCION";
            ddlSubCodOcupaInd.DataValueField = "CODIGO";
            ddlSubCodOcupaInd.DataBind();
            ddlSubCodOcupaInd_TextChanged(null, null);
            ddlSubCodOcupaInd.Focus();
            PanelSectores.Visible = false;
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex + ": SELECCIONAR SECTOR");
        }

    }


    protected void ddlSubCodOcupaInd_TextChanged(object sender, EventArgs e)
    {
        txtSubCod.Text = ddlSubCodOcupaInd.SelectedValue;

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dtj = (new clsInformacion(objGen)).devuelveIndustriaNivActividadIngresoSocio(ddlSubCodOcupaInd.SelectedValue, out sError);
            ddlDesOcupaInd.DataSource = dtj.Tables[0];
            ddlDesOcupaInd.DataTextField = "DESCRIPCION";
            ddlDesOcupaInd.DataValueField = "CODIGO_OCUPACION";
            ddlDesOcupaInd.DataBind();
        }

        catch { }

        txtDesOcupa.Text = ddlDesOcupaInd.SelectedValue;
    }
    protected void ddlDesOcupaInd_TextChanged(object sender, EventArgs e)
    {
        txtDesOcupa.Text = ddlDesOcupaInd.SelectedValue;
        //txtDirecComercialSocio.Focus();
    }
    protected void ddlSubCodOcupaInd2_TextChanged(object sender, EventArgs e)
    {

        txtSudCod2.Text = ddlSubCodOcupaInd2.SelectedValue;
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dtj = (new clsInformacion(objGen)).devuelveIndustriaNivActividadIngresoSocio(ddlSubCodOcupaInd2.SelectedValue, out sError);
            ddlDesOcupaInd2.DataSource = dtj.Tables[0];
            ddlDesOcupaInd2.DataTextField = "DESCRIPCION";
            ddlDesOcupaInd2.DataValueField = "CODIGO_OCUPACION";
            ddlDesOcupaInd2.DataBind();

            // ddlDesOcupaInd_TextChanged(null, null);

        }
        catch { }
        txtDesOcupa2.Text = ddlDesOcupaInd2.SelectedValue;

    }
    protected void brnSectorPersTrans_Click(object sender, EventArgs e)
    {
        lblbandera.Text = "";
        lblbandera.Text = "2";
        PanelSectores0.Visible = true;
    }
    protected void ddlDesOcupaInd2_TextChanged(object sender, EventArgs e)
    {
        txtDesOcupa2.Text = ddlDesOcupaInd2.SelectedValue;
    }
    protected void btnSector0_Click(object sender, EventArgs e)
    {
        if (txtFiltro0.Text.Trim().Length >= 0)
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"]; DataSet dt = (new clsInformacion(objGen)).CargarDatosP_SECTORES(txtFiltro0.Text, out sError);
            grdSectores0.DataSource = dt.Tables[0];
            grdSectores0.DataBind();
        }

    }


    protected void grdSectores0_SelectedIndexChanged1(object sender, EventArgs e)
    {
        try
        {
            grdSectores0.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

            txtCodSubActi2.Text = ((Label)grdSectores0.SelectedRow.FindControl("lblCodigo0")).Text;
            txtDescSectorReaTrans.Text = ((Label)grdSectores0.SelectedRow.FindControl("lblDescripcion0")).Text;

            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dti = (new clsInformacion(objGen)).devuelveSubSectorActividadIngresoSocio(txtCodSubActi2.Text, out sError);
            ddlSubCodOcupaInd2.DataSource = dti.Tables[0];
            ddlSubCodOcupaInd2.DataTextField = "DESCRIPCION";
            ddlSubCodOcupaInd2.DataValueField = "CODIGO";
            ddlSubCodOcupaInd2.DataBind();
            ddlSubCodOcupaInd2_TextChanged(null, null);
            PanelSectores0.Visible = false;
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex + ": SELECCIONAR SECTOR");
        }

    }

    protected void cmdGuardaActvidad_Click(object sender, EventArgs e)
    {

        if ((new clsTransaccion((objGeneral)Session["servidor"])).ActualizaActividadEco(txtCodigoSocio.Text, txtDesOcupa.Text, txtCodSubActi.Text, txtSubCod.Text, out sPVError, out sError))
        {
            if (sPVError.Trim().Length > 0)
                OKMessageBox1.ShowMessage(sPVError + "No se puede Guardar Registro..");
            else
            {
                OKMessageBox1.ShowMessage("Se Guardo Exitosamente");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage(sError);
        }


    }

    protected void ddlProfesionSocio2_TextChanged(object sender, EventArgs e)
    {
        txtProfesionSocio1.Text = ddlProfesionSocio2.SelectedValue;

    }
    protected void txtProfesionSocio1_TextChanged(object sender, EventArgs e)
    {
        try
        {
            ddlProfesionSocio2.SelectedValue = txtProfesionSocio1.Text;
        }
        catch { }
    }



    protected void txtProfesionSocio2_TextChanged(object sender, EventArgs e)
    {
        try
        {
            ddlProfesionSocio3.SelectedValue = txtProfesionSocio1.Text;
        }
        catch { }


    }
    protected void ddlProfesionSocio3_TextChanged(object sender, EventArgs e)
    {

        txtProfesionSocio2.Text = ddlProfesionSocio3.SelectedValue;

    }
    protected void cmdGuardaLicitud_Click(object sender, EventArgs e)
    {

        string FechaActual = System.DateTime.Today.ToString();
        try
        {


            if (ddlOrigenFondos.SelectedValue == "0")
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar el origen de los fondos...");
                return;
            }

            if (lblauxtipo_licitud.Text == "D") // RETIRO
            {

                string caracteres = "!\"·$%&/()=¿¡?'_:;,|@#€*+.";
                string palabra = txtUtilizaFondOtros.Text;
                int icontador = 0, icontador1 = 0;

                bool hayCoincidencias = (caracteres.Intersect(palabra).Count() > 0);
                if (hayCoincidencias)
                {
                    OKMessageBox1.ShowMessage("Error: Revisar la informacion ingresada, no puede colocar caracteres especiales");
                    return;
                }
                icontador = palabra.ToUpper().IndexOf("DEPOSITO", 0);
                icontador1 = palabra.ToUpper().IndexOf("DEPÓSITO", 0);

                if (icontador >= 0 || icontador1 >= 0)
                {
                    OKMessageBox1.ShowMessage("Error: No puede colocar la palabra DEPÓSITO");
                    return;
                }

                txtUtilizaFondOtros.Text = txtUtilizaFondOtros.Text.Replace("  ", " ");

                if (txtUtilizaFondOtros.Text.Length < 15)
                {
                    OKMessageBox1.ShowMessage("Error: Registro minimo en Motivo es 15 caracteres.Rerito");
                    return;
                }
                if (txtUtilizFondOrg.Text == "18") // otros
                {
                    caracteres = "!\"·$%&/()=¿¡?'_:;,|@#€*+.";
                    palabra = txtUtilizaFondOtros.Text;
                    icontador = 0; icontador1 = 0;

                    hayCoincidencias = (caracteres.Intersect(palabra).Count() > 0);
                    if (hayCoincidencias)
                    {
                        OKMessageBox1.ShowMessage("Error: Revisar la informacion ingresada, no puede colocar caracteres especiales");

                        return;
                    }
                }
            }
            else
            {
                if (ddlUtilizaFondos.SelectedValue == "0")
                {
                    OKMessageBox1.ShowMessage("Tiene que seleccionar en detino de los fondos...");
                    return;

                }
            }
            if (txtDescSector.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Debe actualizar la actividad economica del socio, Dirijase al modulo de PERSONAS.");
                return;
            }


            if (txtUtilizFondOrg.Text == "18") // otros
            {
                if (txtUtilizaFondOtros.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar el destino de los fondos.");
                    return;
                }
            }

            if (txtUtilizFondOrg.Text == "17") // CREDITOS
            {
                if (txtUtilizaFondOtros.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar el destino de los fondos.");
                    return;
                }
            }

            //if (txtDescSectorReaTrans.Text.Length == 0)
            //{
            //    OKMessageBox1.ShowMessage("Debe actualizar la actividad economica de la persona que realiza la transaccion");
            //    return;
            //}
            if (lblCuenNumCuenta.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe Cuenta del socio");
                return;
            }
            if (lblSaldoTransa.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe Valor de la transaccion");
                return;
            }
            if (txtCiReaTrans.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe Identificacion Persona que realiza la transaccion");
                return;
            }
            //if (txtCiudadReaTrans.Text.Length == 0)
            //{
            //    OKMessageBox1.ShowMessage("No existe ciudad donde se realiza la transaccion");
            //    return;
            //}
            txtCiudadReaTrans.Text = ((objUsario)Session["usuarios"]).SNomSuc;
            if (FechaActual.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe Fecha de Licitud");
                return;
            }
            if (lblCodMoneda.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe Moneda");
                return;
            }

            if (((objUsario)Session["usuarios"]).SCodigoUser.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe Usuario que realiza la transaccion");
                return;
            }

            if (((objUsario)Session["usuarios"]).SCodSuc.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe Sucursal que realiza la transaccion");
                return;
            }

            //if (ddlOrigenFondos.SelectedValue == "21"  && txtOrigenOtros.Text.Trim().Length<4)
            //{
            //    OKMessageBox1.ShowMessage("Al seleccionar el origen de fondos Otros debe ingresar el origen de fondos...");
            //    return;
            //}
            //if (ddlUtilizaFondos.SelectedValue == "14" && txtUtilizaFondOtros.Text.Trim().Length < 4)
            //{
            //    OKMessageBox1.ShowMessage("Al seleccionar la Opcion Utilizacion de fondos Otros debe ingresar la Utilizacion de fondos...");
            //    return;
            //}

            if (ddlOrigenFondos.SelectedValue == "22") // venta vehiculo
            {
                if (txtVplaca.Text.Trim().Length == 0 || txtVmarca.Text.Trim().Length == 0 || txtVmodelo.Text.Trim().Length == 0 || txtVanio.Text.Trim().Length == 0 || txtVcomprador.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Error: Todos los campos de Origen de Fondos son obligatorios" + ddlOrigenFondos.SelectedItem.Text);
                    return;
                }
            }
            if (ddlOrigenFondos.SelectedValue == "23") // venta inmuebles
            {
                if (txtVItipo.Text.Trim().Length == 0 || txtVIDueno.Text.Trim().Length == 0 || txtVIdireccion.Text.Trim().Length == 0 || txtVIComprador.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Error: Todos los campos de Origen de Fondos son obligatorios:" + ddlOrigenFondos.SelectedItem.Text);
                    return;
                }
            }

            if (ddlOrigenFondos.SelectedValue == "24") // giros remesas
            {
                if (txtGRremesedora.Text.Trim().Length == 0 || txtGRpais.Text.Trim().Length == 0 || txtGRnombreremitente.Text.Trim().Length == 0 || txtGRparentesco.Text.Trim().Length == 0 || txtGRmotivo.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Error: Todos los campos de Origen de Fondos son obligatorios:" + ddlOrigenFondos.SelectedItem.Text);
                    return;
                }

                string caracteres = "!\"·$%&/()=¿¡?'_:;,|@#€*+.";
                string palabra = txtGRmotivo.Text;
                int icontador = 0, icontador1 = 0;

                bool hayCoincidencias = (caracteres.Intersect(palabra).Count() > 0);
                if (hayCoincidencias)
                {
                    OKMessageBox1.ShowMessage("Error: Revisar la informacion ingresada, no puede colocar caracteres especiales");
                    return;
                }
                //icontador = palabra.ToUpper().IndexOf("DEPOSITO", 0);
                //icontador1 = palabra.ToUpper().IndexOf("DEPÓSITO", 0);

                //if (icontador >= 0 || icontador1 >= 0)
                //{
                //    OKMessageBox1.ShowMessage("Error: No puede colocar la palabra DEPÓSITO");
                //    return;
                //}

                txtGRmotivo.Text = txtGRmotivo.Text.Replace("  ", " ");

                if (txtGRmotivo.Text.Length < 15)
                {
                    OKMessageBox1.ShowMessage("Error: Registro minimo en Motivo es 15 caracteres.Giros.");
                    return;
                }


            }

            if (ddlOrigenFondos.SelectedValue == "25") // liquidacion jubilacion
            {
                if (txtLLugarTrabajo.Text.Trim().Length == 0 || txtlugarahorros.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Error: Todos los campos de Origen de Fondos son obligatorios:" + ddlOrigenFondos.SelectedItem.Text);
                    return;
                }
                string caracteres = "!\"·$%&/()=¿¡?'_:;,|@#€*+.";
                string palabra = txtlugarahorros.Text;
                int icontador = 0, icontador1 = 0;

                bool hayCoincidencias = (caracteres.Intersect(palabra).Count() > 0);
                if (hayCoincidencias)
                {
                    OKMessageBox1.ShowMessage("Error: Revisar la informacion ingresada, no puede colocar caracteres especiales");
                    return;
                }
                //icontador = palabra.ToUpper().IndexOf("DEPOSITO", 0);
                //icontador1 = palabra.ToUpper().IndexOf("DEPÓSITO", 0);

                //if (icontador >= 0 || icontador1 >= 0)
                //{
                //    OKMessageBox1.ShowMessage("Error: No puede colocar la palabra DEPÓSITO");
                //    return;
                //}

                txtlugarahorros.Text = txtlugarahorros.Text.Replace("  ", " ");

                if (txtlugarahorros.Text.Length < 15)
                {
                    OKMessageBox1.ShowMessage("Error: Registro minimo en Motivo es 15 caracteres.Jubilacion");
                    return;
                }


            }
            if (ddlOrigenFondos.SelectedValue == "26") // herencia
            {
                if (txtHanteceor.Text.Trim().Length == 0 || txtparentesco.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Error: Todos los campos de Origen de Fondos son obligatorios:" + ddlOrigenFondos.SelectedItem.Text);
                    return;
                }
            }
            if (ddlOrigenFondos.SelectedValue == "27") // donaciones premios
            {
                if (txtPnombreotorgante.Text.Trim().Length == 0 || txtPmotivo.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Error: Todos los campos de Origen de Fondos son obligatorios:" + ddlOrigenFondos.SelectedItem.Text);
                    return;
                }

                string caracteres = "!\"·$%&/()=¿¡?'_:;,|@#€*+.";
                string palabra = txtPmotivo.Text;
                int icontador = 0, icontador1 = 0;

                bool hayCoincidencias = (caracteres.Intersect(palabra).Count() > 0);
                if (hayCoincidencias)
                {
                    OKMessageBox1.ShowMessage("Error: Revisar la informacion ingresada, no puede colocar caracteres especiales");
                    return;
                }
                //icontador = palabra.ToUpper().IndexOf("DEPOSITO", 0);
                //icontador1 = palabra.ToUpper().IndexOf("DEPÓSITO", 0);

                //if (icontador >= 0 || icontador1 >= 0)
                //{
                //    OKMessageBox1.ShowMessage("Error: No puede colocar la palabra DEPÓSITO");
                //    return;
                //}

                txtPmotivo.Text = txtPmotivo.Text.Replace("  ", " ");

                if (txtPmotivo.Text.Length < 15)
                {
                    OKMessageBox1.ShowMessage("Error: Registro minimo en Motivo es 15 caracteres.Donacion.");
                    return;
                }
            }

            if (ddlOrigenFondos.SelectedValue == "28") // deudas  txtDmotivo
            {
                if (txtDdeudor.Text.Trim().Length == 0 || txtDparentesco.Text.Trim().Length == 0 || txtDmotivo.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Error: Todos los campos de Origen de Fondos son obligatorios:" + ddlOrigenFondos.SelectedItem.Text);
                    return;
                }
                string caracteres = "!\"·$%&/()=¿¡?'_:;,|@#€*+.";
                string palabra = txtDmotivo.Text;
                int icontador = 0, icontador1 = 0;

                bool hayCoincidencias = (caracteres.Intersect(palabra).Count() > 0);
                if (hayCoincidencias)
                {
                    OKMessageBox1.ShowMessage("Error: Revisar la informacion ingresada, no puede colocar caracteres especiales");
                    return;
                }
                //icontador = palabra.ToUpper().IndexOf("DEPOSITO", 0);
                //icontador1 = palabra.ToUpper().IndexOf("DEPÓSITO", 0);

                //if (icontador >= 0 || icontador1 >= 0)
                //{
                //    OKMessageBox1.ShowMessage("Error: No puede colocar la palabra DEPÓSITO");
                //    return;
                //}

                txtPmotivo.Text = txtPmotivo.Text.Replace("  ", " ");

                if (txtDmotivo.Text.Length < 15)
                {
                    OKMessageBox1.ShowMessage("Error: Registro minimo en Motivo es 15 caracteres. Deudas");
                    return;
                }


            }

            if (ddlOrigenFondos.SelectedValue == "29") // otros
            {
                if (txtOMotivo.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Error: Todos los campos de Origen de Fondos son obligatorios:" + ddlOrigenFondos.SelectedItem.Text);
                    return;
                }
                if (txtOMotivo.Text.Length < 15)
                {
                    OKMessageBox1.ShowMessage("Error: Registro minimo en Motivo es 15 caracteres.Otros");
                    return;
                }

                string caracteres = "!\"·$%&/()=¿¡?'_:;,|@#€*+.";
                string palabra = txtOMotivo.Text;

                bool hayCoincidencias = (caracteres.Intersect(palabra).Count() > 0);
                if (hayCoincidencias)
                {
                    OKMessageBox1.ShowMessage("Error: Revisar la informacion ingresada, no puede colocar caracteres especiales. Otros");
                    return;
                }
            }
            
            if (ddlOrigenFondos.SelectedValue == "30") // creditos
            {
                if (txtOCredito.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Error: Todos los campos de Origen de Fondos son obligatorios:" + ddlOrigenFondos.SelectedItem.Text);
                    return;
                }
                if (txtOCredito.Text.Length < 15)
                {
                    OKMessageBox1.ShowMessage("Error: Registro minimo en Motivo es 15 caracteres.Otros");
                    return;
                }

                string caracteres = "!\"·$%&/()=¿¡?'_:;,|@#€*+.";
                string palabra = txtOMotivo.Text;

                bool hayCoincidencias = (caracteres.Intersect(palabra).Count() > 0);
                if (hayCoincidencias)
                {
                    OKMessageBox1.ShowMessage("Error: Revisar la informacion ingresada, no puede colocar caracteres especiales. Otros");
                    return;
                }
            }
            if (ddlOrigenFondos.SelectedValue == "31") // creditos
            {
                if (txtINActEcoNego.Text.Trim().Length == 0 && txtINLugNegocio.Text.Trim().Length == 0 && txtINDetProdVente.Text.Trim().Length == 0 && txtINPerVenCorrespondeDep.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Error: Todos los campos de Origen de Fondos son obligatorios:" + ddlOrigenFondos.SelectedItem.Text);
                    return;
                }
                if (txtINActEcoNego.Text.Length < 15 && txtINLugNegocio.Text.Length < 15 && txtINDetProdVente.Text.Length < 15 && txtINPerVenCorrespondeDep.Text.Length < 15)
                {
                    OKMessageBox1.ShowMessage("Error: Registro minimo en Motivo es 15 caracteres.Otros");
                    return;
                }

                string caracteres = "!\"·$%&/()=¿¡?'_:;,|@#€*+.";
                string palabra1 = txtINActEcoNego.Text;
                string palabra2 = txtINLugNegocio.Text;
                string palabra3 = txtINDetProdVente.Text;
                string palabra4 = txtINPerVenCorrespondeDep.Text;

                bool hayCoincidencias = (caracteres.Intersect(palabra1).Count() > 0);
                if (hayCoincidencias)
                {
                    OKMessageBox1.ShowMessage("Error: Revisar la informacion ingresada, no puede colocar caracteres especiales");
                    return;
                }
                bool hayCoincidencias2 = (caracteres.Intersect(palabra2).Count() > 0);
                if (hayCoincidencias2)
                {
                    OKMessageBox1.ShowMessage("Error: Revisar la informacion ingresada, no puede colocar caracteres especiales");
                    return;
                }
                bool hayCoincidencias3 = (caracteres.Intersect(palabra3).Count() > 0);
                if (hayCoincidencias3)
                {
                    OKMessageBox1.ShowMessage("Error: Revisar la informacion ingresada, no puede colocar caracteres especiales");
                    return;
                }
                bool hayCoincidencias4 = (caracteres.Intersect(palabra4).Count() > 0);
                if (hayCoincidencias4)
                {
                    OKMessageBox1.ShowMessage("Error: Revisar la informacion ingresada, no puede colocar caracteres especiales");
                    return;
                }
            }

            if (ddlOrigenFondos.SelectedValue == "32") // creditos
            {
                if (txtATLugTrabajo.Text.Trim().Length == 0 && txtATTeniaAhorros.Text.Trim().Length == 0 && txtATTiempoAhorro.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Error: Todos los campos de Origen de Fondos son obligatorios:" + ddlOrigenFondos.SelectedItem.Text);
                    return;
                }
                if (txtATLugTrabajo.Text.Length < 15 && txtATTeniaAhorros.Text.Length < 15 && txtATTiempoAhorro.Text.Length < 15)
                {
                    OKMessageBox1.ShowMessage("Error: Registro minimo en Motivo es 15 caracteres.Otros");
                    return;
                }

                string caracteres = "!\"·$%&/()=¿¡?'_:;,|@#€*+.";
                string palabra1 = txtATLugTrabajo.Text;
                string palabra2 = txtATTeniaAhorros.Text;
                string palabra3 = txtATTiempoAhorro.Text;


                bool hayCoincidencias = (caracteres.Intersect(palabra1).Count() > 0);
                if (hayCoincidencias)
                {
                    OKMessageBox1.ShowMessage("Error: Revisar la informacion ingresada, no puede colocar caracteres especiales");
                    return;
                }
                bool hayCoincidencias2 = (caracteres.Intersect(palabra2).Count() > 0);
                if (hayCoincidencias2)
                {
                    OKMessageBox1.ShowMessage("Error: Revisar la informacion ingresada, no puede colocar caracteres especiales");
                    return;
                }
                bool hayCoincidencias3 = (caracteres.Intersect(palabra3).Count() > 0);
                if (hayCoincidencias3)
                {
                    OKMessageBox1.ShowMessage("Error: Revisar la informacion ingresada, no puede colocar caracteres especiales");
                    return;
                }

            }

            if (ddlOrigenFondos.SelectedValue == "33") // creditos
            {
                if (txtPOInsFinanMantInver.Text.Trim().Length == 0 && txtPOTiempoAho.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Error: Todos los campos de Origen de Fondos son obligatorios:" + ddlOrigenFondos.SelectedItem.Text);
                    return;
                }
                if (txtPOInsFinanMantInver.Text.Length < 15 && txtPOTiempoAho.Text.Length < 15)
                {
                    OKMessageBox1.ShowMessage("Error: Registro minimo en Motivo es 15 caracteres.Otros");
                    return;
                }

                string caracteres = "!\"·$%&/()=¿¡?'_:;,|@#€*+.";
                string palabra1 = txtPOInsFinanMantInver.Text;
                string palabra2 = txtPOTiempoAho.Text;

                bool hayCoincidencias = (caracteres.Intersect(palabra1).Count() > 0);
                if (hayCoincidencias)
                {
                    OKMessageBox1.ShowMessage("Error: Revisar la informacion ingresada, no puede colocar caracteres especiales");
                    return;
                }
                bool hayCoincidencias2 = (caracteres.Intersect(palabra2).Count() > 0);
                if (hayCoincidencias2)
                {
                    OKMessageBox1.ShowMessage("Error: Revisar la informacion ingresada, no puede colocar caracteres especiales");
                    return;
                }

            }

            DataSet dtA = new DataSet();
            DataTable dt = new DataTable("DatosOrigen");
            dt.Columns.Add("Pv_VVplaca");
            dt.Columns.Add("Pv_VVmarca");
            dt.Columns.Add("Pv_VVmodelo");
            dt.Columns.Add("Pv_VVanio");
            dt.Columns.Add("Pv_VItipo");
            dt.Columns.Add("Pv_VIdireccion");
            dt.Columns.Add("Pv_VIduenio");
            dt.Columns.Add("Pv_Gremesadora");
            dt.Columns.Add("Pv_Gpais_proc");
            dt.Columns.Add("Pv_Gnombre_remi");
            dt.Columns.Add("Pv_Llugar_trabajo");
            dt.Columns.Add("Pv_Ltiempo_aho");
            dt.Columns.Add("Pv_Lubicacion_aho");
            dt.Columns.Add("Pv_Hantecesor");
            dt.Columns.Add("Pv_Potorgante");
            dt.Columns.Add("Pv_Ddeudor");

            dt.Columns.Add("Pv_COMPRADOR");
            dt.Columns.Add("Pv_PARENTESCO");
            dt.Columns.Add("Pv_MOTIVO");

            #region LICITUD DE FONDOS MODIFICADOS
            dt.Columns.Add("pv_actividad_eco_nego");
            dt.Columns.Add("pv_lugar_negocio");
            dt.Columns.Add("pv_periodo_venta");
            dt.Columns.Add("pv_ins_mant_inversion");
            dt.Columns.Add("pv_nombre_prestamista");
            #endregion

            DataRow dw = dt.NewRow();
            dw["Pv_VVplaca"] = txtVplaca.Text;
            dw["Pv_VVmarca"] = txtVmarca.Text;
            dw["Pv_VVmodelo"] = txtVmodelo.Text;
            dw["Pv_VVanio"] = txtVanio.Text;
            dw["Pv_VItipo"] = txtVItipo.Text;

            dw["Pv_VIdireccion"] = txtVIdireccion.Text;
            dw["Pv_VIduenio"] = txtVIDueno.Text;
            dw["Pv_Gremesadora"] = txtGRremesedora.Text;
            dw["Pv_Gpais_proc"] = txtGRpais.Text;
            dw["Pv_Gnombre_remi"] = txtGRnombreremitente.Text;


            #region LICITUD DE FONDOS MODIFICADOS
            dw["Pv_Llugar_trabajo"] = "";

            if (txtOrigFondos.Text == "25")
                dw["Pv_Llugar_trabajo"] = txtLLugarTrabajo.Text;

            if(txtOrigFondos.Text == "32")//--AHORRO DE TRABAJO
                dw["Pv_Llugar_trabajo"] = txtATLugTrabajo.Text;
            //--

            //--
            dw["Pv_Ltiempo_aho"] = "";

            if (txtOrigFondos.Text == "25")
                dw["Pv_Ltiempo_aho"] = txtLtiempo.Text;

            if (txtOrigFondos.Text == "32")//--AHORRO DE TRABAJO
                dw["Pv_Ltiempo_aho"] = txtATTiempoAhorro.Text;

            if (txtOrigFondos.Text == "33")//--POLIZA
                dw["Pv_Ltiempo_aho"] = txtPOTiempoAho.Text;
            //--

            //--
            dw["Pv_Lubicacion_aho"] = "";

            if (txtOrigFondos.Text == "25")
                dw["Pv_Lubicacion_aho"] = txtlugarahorros.Text;

            if (txtOrigFondos.Text == "32")//--AHORRO DE TRABAJO
                dw["Pv_Lubicacion_aho"] = txtATTeniaAhorros.Text;
            #endregion

            dw["Pv_Hantecesor"] = txtHanteceor.Text;
            dw["Pv_Potorgante"] = txtPnombreotorgante.Text;
            dw["Pv_Ddeudor"] = txtDdeudor.Text;

            #region LICITUD DE FONDOS MODIFICADOS
            dw["pv_actividad_eco_nego"] = txtINActEcoNego.Text;
            dw["pv_lugar_negocio"] = txtINLugNegocio.Text;
            dw["pv_periodo_venta"] = txtINPerVenCorrespondeDep.Text;
            dw["pv_ins_mant_inversion"] = txtPOInsFinanMantInver.Text;
            dw["pv_nombre_prestamista"] = txtPPNomPrestamista.Text;
            #endregion

            if ((txtOrigFondos.Text == "22") || (txtOrigFondos.Text == "23")) //Venta de vehiculos  Venta inmuebles
            {
                if (txtOrigFondos.Text == "22")
                {
                    dw["Pv_COMPRADOR"] = txtVcomprador.Text;
                }
                if (txtOrigFondos.Text == "23") //Venta inmuebles
                {
                    dw["Pv_COMPRADOR"] = txtVIComprador.Text;
                }
            }
            if ((txtOrigFondos.Text == "24") || (txtOrigFondos.Text == "26") || (txtOrigFondos.Text == "28") || (txtOrigFondos.Text == "34")) //giro remesa   Herencia   deudas
            {
                if (txtOrigFondos.Text == "24")
                {
                    dw["Pv_PARENTESCO"] = txtGRparentesco.Text;
                }
                if (txtOrigFondos.Text == "26")
                {
                    dw["Pv_PARENTESCO"] = txtparentesco.Text;
                }
                if (txtOrigFondos.Text == "28")
                {
                    dw["Pv_PARENTESCO"] = txtDparentesco.Text;
                }

                #region LICITUD DE FONDOS MODIFICADOS
                if (txtOrigFondos.Text == "34")
                {
                    dw["Pv_PARENTESCO"] = txtPPParentescoRela.Text;
                }
                #endregion
            }
            if ((txtOrigFondos.Text == "24") || (txtOrigFondos.Text == "27") || (txtOrigFondos.Text == "28") || (txtOrigFondos.Text == "29") || (txtOrigFondos.Text == "30") || (txtOrigFondos.Text == "31")) //giros premios  deudas  otros
            {
                if (txtOrigFondos.Text == "24")
                {
                    dw["Pv_MOTIVO"] = txtGRmotivo.Text;
                }
                if (txtOrigFondos.Text == "27")
                {
                    dw["Pv_MOTIVO"] = txtPmotivo.Text;
                }
                if (txtOrigFondos.Text == "28")
                {
                    dw["Pv_MOTIVO"] = txtDmotivo.Text;
                }
                if (txtOrigFondos.Text == "29")
                {
                    dw["Pv_MOTIVO"] = txtOMotivo.Text;
                }
                if (txtOrigFondos.Text == "30")
                {
                    dw["Pv_MOTIVO"] = txtOCredito.Text;
                }

                #region LICITUD DE FONDOS MODIFICADOS
                if (txtOrigFondos.Text == "31")
                {
                    dw["Pv_MOTIVO"] = txtINDetProdVente.Text;
                }
                #endregion
            }




            dt.Rows.Add(dw);

            dtA.Tables.Add(dt);

            #region LICITUD DE FONDOS MODIFICADOS
            DataSet dsD = new DataSet();
            //dsD = null;

            DataTable dtD = new DataTable("DatosDestino");

            dtD.Columns.Add("pv_inv_prod_servicio");
            dtD.Columns.Add("pv_adq_equipo_maquinaria");
            dtD.Columns.Add("pv_pago_publicidad");
            dtD.Columns.Add("pv_sueldo");
            dtD.Columns.Add("pv_bonificaciones");
            dtD.Columns.Add("pv_decimo_xiii");
            dtD.Columns.Add("pv_decimo_xiv");

            if (ddlUtilizaFondos.SelectedValue == "19" || ddlUtilizaFondos.SelectedValue == "20")
            {
                DataRow dwD = dtD.NewRow();

                dwD["pv_inv_prod_servicio"] = txtInvProd_serv.Text;
                dwD["pv_adq_equipo_maquinaria"] = txtAdqEquiMaq.Text;
                dwD["pv_pago_publicidad"] = txtPagPublicidad.Text;
                dwD["pv_sueldo"] = txtSueldos.Text;
                dwD["pv_bonificaciones"] = txtBonificaciones.Text;
                dwD["pv_decimo_xiii"] = txtDecimoXIII.Text;
                dwD["pv_decimo_xiv"] = txtDecimoXIV.Text;

                dtD.Rows.Add(dwD);
            }

            dsD.Tables.Add(dtD);

            if (lblTipoRepres.Text == "PR")
            {
                if (rblSocMantMismoIngre.SelectedValue.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que verificar si el socio tiene el mismo ingreso, por favor verifique la información.");
                    return;
                }

                if (rblSocMantMismoIngre.SelectedValue == "S")
                {
                    if (txtNuevoIngresoSocio.Text.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Tiene que ingresar la descripción del nuevo ingreso del socio.");
                        return;
                    }

                    if (txtNuevoIngresoSocio.Text.Length < 6)
                    {
                        OKMessageBox1.ShowMessage("La descripción del nuevo ingreso no es valida, el mínimo de caracteres es 6.");
                        return;
                    }

                    txtNuevoIngresoSocio.Text = txtNuevoIngresoSocio.Text.Replace("  ", " ");

                    string caracteres = "!\"·$%&/()=¿¡?'_:;,|@#€*+.1234567890";
                    string palabra = txtNuevoIngresoSocio.Text;

                    bool hayCoincidencias = (caracteres.Intersect(palabra).Count() > 0);
                    if (hayCoincidencias)
                    {
                        OKMessageBox1.ShowMessage("No puede colocar caracteres especiales en la descripcin del nuevo ingreso. ", "DESCRIPCION NUEVO INGRESO SOCIO");
                        return;
                    }
                }
            }
            #endregion



            if ((new ClsLicitudFondos((objGeneral)Session["servidor"])).GrabarLicitudes(lblCuenNumCuenta.Text, lblSaldoTransa.Text, FechaActual, lblCodMoneda.Text, "1", txtCodigoSocio.Text, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                      ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, txtNombReaTrans.Text, txtDirecReaTrans.Text,
                                                                                       txtCiReaTrans.Text, txtCiudadReaTrans.Text, txtTelfReaTrans.Text, txtCodSubActi2.Text, txtDesOcupa2.Text, txtSudCod2.Text,
                                                                                       txtProfesionSocio2.Text, txtNombEmpReaTransa.Text, txtDirecTrabReaTrans.Text, ddlOrigenFondos.SelectedItem.ToString(), lblSecuenciaLicitud.Text.Length == 0 ? txtsecuencia.Text : lblSecuenciaLicitud.Text,
                                                                                       ddlUtilizaFondos.SelectedItem.ToString(), ddlUtilizaFondos.SelectedValue, ddlOrigenFondos.SelectedValue, txtOrigenOtros.Text, txtUtilizaFondOtros.Text, ddlTipoIdenReal.SelectedValue, 
                                                                                       "GRABAR",rblSocMantMismoIngre.SelectedValue, txtNuevoIngresoSocio.Text, dtA, dsD, out sPVError, out sError))
            {

                if (sPVError.Trim().Length > 0 || sError.Trim().Length > 0)
                    OKMessageBox1.ShowMessage("BBDD:" + sPVError + "Error: " + sError + "No se puede Guardar Registro..");
                else
                {
                    OKMessageBox1.ShowMessage("Se Guardo Exitosamente");
                    cmdGuardaLicitud.Enabled = false;
                    cmdImprimir.Visible = true;

                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError);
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
            OKMessageBox1.ShowMessage("" + ex.Message + " ERROR: " + sError + " MENSAJE BD : " + sPVError + "Linea" + linea + " - Cuenta:" + lblCuenNumCuenta.Text + "-Saldo:" + lblSaldoTransa.Text + "-Fecha: " + FechaActual + "-Socio:" + txtCodigoSocio.Text +
                "-Moneda:" + lblCodMoneda.Text + "-Usuario:" + ((objUsario)Session["usuarios"]).SCodigoUser + " -Sucursal:" + ((objUsario)Session["usuarios"]).SCodSuc + "-I.Persona realiza transa:" + txtCiReaTrans.Text +
                "-Utilizado:" + ddlUtilizaFondos.SelectedValue + "Origen:" + ddlOrigenFondos.SelectedValue);


        }


    }

    static private bool HayCoincidencia(string Texto)
    {
        string Patron = "[!\"·$%&/()=¿¡?'_:;,|@#€*+.]";
        return Regex.IsMatch(Texto, Patron);
    }

    private void ImprimirLicitud()
    {
        try
        {
            string sEfectivo = "", sCheque = "";

            string sIP = Request.UserHostAddress;
            string fics = r.pathTemp + @"temp\Licitud_" + DateTime.Now.Ticks + ".pdf";

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(15.0f, 15.0f, 10.0f, 30);
            //Doc.SetMargins(25,30,05,30);

            PdfWriter.GetInstance(Doc, new FileStream(fics, FileMode.Create));
            Doc.Open();

            BaseFont bfTimes = BaseFont.CreateFont(BaseFont.TIMES_ROMAN, BaseFont.CP1252, false);
            //        Font times = new Font(bfTimes, 12, iTextSharp.text.Font.ITALIC, Color.RED);
            //       Font times2 = new Font(bfTimes, 12, iTextSharp.text.Font.NORMAL, Color.BLACK);


            DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad from sifv_sucursales WHERE codigo_sucursal =" + objUse.SCodSuc, out sError));
            string sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString();

            /////////////////////////// LICITUD COOPCREA  ///////////////////////////////

            //---Valida tipo de persona
            //DataSet dsTipoPersona = ((new clsInformacion(objGen)).CargarDatosSql("select * from socios where codigo_socio = " + txtCodigoSocio.Text, out sError));
            DataSet dsTipoPersona = ((new clsInformacion(objGen)).CargarDatosSql("select sing_tipopersona from v_datos_socios where codigo_socio = " + txtCodigoSocio.Text, out sError));
            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage("ERROR TIPO PERSONA: " + sError);
                return;
            }
            string sProfesion = "Profesión", sDescripcionProfesion = "";

            if (dsTipoPersona.Tables[0].Rows[0]["sing_tipopersona"].ToString().Trim() == "1")
                sDescripcionProfesion = ddlProfesionSocio2.SelectedItem.ToString();
            else
                sProfesion = "";
            //----


            DataSet dt = (new clsCaja((objGeneral)Session["servidor"])).CargarP_DATOS_LICITUD_FONDOS(lblCuenNumCuenta.Text, lblCodProducto.Text,
                                                                                            lblCodMoneda.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, lblSecuenciaLicitud.Text, out sPVError,out sError);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            Font LetTitulo = FontFactory.GetFont(FontFactory.TIMES, 18, Font.BOLDITALIC, BaseColor.BLUE);
            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLDITALIC, BaseColor.BLUE);
            Font letragrande = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD, BaseColor.BLACK);
            Font letramediana = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD, BaseColor.BLACK);

            Font letraEtiquetas = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLUE);
            Font letraTexto = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
            Font letraSubtitulos = FontFactory.GetFont(FontFactory.TIMES, 12, Font.NORMAL, BaseColor.WHITE);
            Font letraEtiTransa = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLUE);
            Font letraEtiTransa1 = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLACK);
            Font letraEtiTranDet = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL, BaseColor.BLUE);

            if (chkCheque.Checked == true)
                sCheque = "X";
            else
                sCheque = "";

            if (chkEfectivo.Checked == true)
                sEfectivo = "X";
            else
                sEfectivo = "";

            try
            {
                PdfPTable tcab = new PdfPTable(2);
                tcab.WidthPercentage = 100;
                tcab.TotalWidth = page.Width - 90;
                tcab.HorizontalAlignment = 0;
                float[] widthsCab = new float[] { .2f, .2f };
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

                PdfPCell celdT2 = new PdfPCell(new Phrase("DE DECLARACIÓN DE LICITUD DE FONDOS POR TRANSACCIONES IGUALES O MAYORES A $ 5.000 USD", letravalor));
                celdT2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdT2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tTit1.AddCell(celdT2);

                PdfPCell celda1 = new PdfPCell((tTit1));
                celda1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celda1.HorizontalAlignment = Element.ALIGN_LEFT;
                celda1.Rowspan = 2;
                tcab.AddCell(celda1);

                //iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(@"C:\vimasistem\COOP_CREA_NET_RES\financiero\imagenes\CreaLogo.png");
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

                PdfPCell celdaSecuencia = new PdfPCell(new Phrase("Nro. Licitud: " + dt.Tables[0].Rows[0]["secuencia"].ToString().ToUpper(), letraEtiquetas));
                celdaSecuencia.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdaSecuencia.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdaSecuencia.Padding = 2f;

                tcab.AddCell(celdaSecuencia);

                Doc.Add(tcab);
            }

            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("Exception : TITULOS <br>" + ex);
                return;
            }

            //Chunk Espacio1 = new Chunk("\n");
            //Paragraph pEspacio1 = new Paragraph();
            //pEspacio1.Alignment = Element.ALIGN_CENTER;
            //pEspacio1.Add(Espacio1);
            //Doc.Add(pEspacio1);

            try
            {
                PdfPTable tcabFecVal = new PdfPTable(4);
                tcabFecVal.WidthPercentage = 100;
                tcabFecVal.TotalWidth = page.Width - 90;
                tcabFecVal.HorizontalAlignment = 0;
                float[] widthsCabFecVal = new float[] { .1f, .2f, .1f, .1f };
                tcabFecVal.SetWidths(widthsCabFecVal);

                PdfPCell celdFV1a = new PdfPCell(new Phrase("Agencia Apertura  : ", letraEtiquetas));
                celdFV1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFV1a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcabFecVal.AddCell(celdFV1a);

                PdfPCell celdFV1b = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["desc_sucursal_socio"].ToString().ToUpper(), letraTexto));
                celdFV1b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFV1b.HorizontalAlignment = Element.ALIGN_LEFT;
                tcabFecVal.AddCell(celdFV1b);

                PdfPCell celdFV1c = new PdfPCell(new Phrase("Fecha transacción:  ", letraEtiquetas));
                celdFV1c.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFV1c.HorizontalAlignment = Element.ALIGN_LEFT;
                tcabFecVal.AddCell(celdFV1c);

                PdfPCell celdFV1d = new PdfPCell(new Phrase(Convert.ToDateTime(dt.Tables[0].Rows[0]["MOVI_FECHA_SISTEMA"].ToString()).ToString("dd/MM/yyyy hh:mm:ss"), letraTexto));
                celdFV1d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFV1d.HorizontalAlignment = Element.ALIGN_LEFT;
                tcabFecVal.AddCell(celdFV1d);

                PdfPCell celdFV1e = new PdfPCell(new Phrase("Agencia transacción  : ", letraEtiquetas));
                celdFV1e.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFV1e.HorizontalAlignment = Element.ALIGN_LEFT;
                tcabFecVal.AddCell(celdFV1e);

                PdfPCell celdFV1f = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["desc_sucursal_rea"].ToString().ToUpper(), letraTexto));
                celdFV1f.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFV1f.HorizontalAlignment = Element.ALIGN_LEFT;
                tcabFecVal.AddCell(celdFV1f);

                PdfPCell celdFV1g = new PdfPCell(new Phrase("Fecha impresión:  ", letraEtiquetas));//
                celdFV1g.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFV1g.HorizontalAlignment = Element.ALIGN_LEFT;
                tcabFecVal.AddCell(celdFV1g);

                PdfPCell celdFV1h = new PdfPCell(new Phrase(Convert.ToDateTime(dt.Tables[0].Rows[0]["MOVI_FECHA_IMPRESION"].ToString()).ToString("dd/MM/yyyy hh:mm:ss"), letraTexto));//
                celdFV1h.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFV1h.HorizontalAlignment = Element.ALIGN_LEFT;
                tcabFecVal.AddCell(celdFV1h);

                //PdfPCell celdFV3 = new PdfPCell(new Phrase("Valor total de la transacción:", letraEtiquetas));
                //celdFV3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdFV3.HorizontalAlignment = Element.ALIGN_LEFT;
                //tcabFecVal.AddCell(celdFV3);

                //PdfPCell celdFV4 = new PdfPCell(new Phrase(Convert.ToDecimal(dt.Rows[0]["monto"].ToString()).ToString("###,###.00") + "\n\n", letragrande));
                //celdFV4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdFV4.HorizontalAlignment = Element.ALIGN_LEFT;
                //tcabFecVal.AddCell(celdFV4);

                Doc.Add(tcabFecVal);
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("Exception : DETALLE (FECHA Y VALOR TOTAL TRANSACCIÓN) <br>" + ex);
                return;
            }


            //Chunk Espacio2 = new Chunk("\n");
            //Paragraph pEspacio2 = new Paragraph();
            //pEspacio2.Alignment = Element.ALIGN_CENTER;
            //pEspacio2.Add(Espacio2);
            //Doc.Add(pEspacio2);

            //**********************************************************************************
            //****************************INICIO DATOS DE TITULAR*******************************
            try
            {
                PdfPTable tDatTit = new PdfPTable(6);
                tDatTit.WidthPercentage = 100;
                tDatTit.HorizontalAlignment = 0;
                float[] widthsDatTit = new float[] { .04f, .05f, .03f, .04f, .03f, .02f };
                tDatTit.SetWidths(widthsDatTit);

                //*************************SUBTITULO*****************************
                PdfPCell celdDatTit1 = new PdfPCell(new Phrase("1. Identificación del titular/Beneficiario de la Transacción", letraSubtitulos));
                celdDatTit1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTit1.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                celdDatTit1.Colspan = 6;
                celdDatTit1.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTit.AddCell(celdDatTit1);
                //*************************FIN SUBTITULO*****************************


                PdfPCell celdDatTit2 = new PdfPCell(new Phrase("Nombres/ Razón Social:", letraEtiquetas));
                celdDatTit2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTit2.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTit.AddCell(celdDatTit2);

                PdfPCell celdDatTit3 = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["nombre"].ToString(), letraTexto));
                celdDatTit3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTit3.Colspan = 5;
                celdDatTit3.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTit.AddCell(celdDatTit3);

                PdfPCell celdDatTit6 = new PdfPCell(new Phrase("Tipo ID :", letraEtiquetas));
                celdDatTit6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTit6.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTit.AddCell(celdDatTit6);

                ///// TIPO DE IDENTIFICACION /////
                string sTipoIdentificacion = "";
                if (dt.Tables[0].Rows[0]["CODIGO_IDENTIFICACION_TITULAR"].ToString().Trim().ToUpper().Equals("C"))
                {
                    sTipoIdentificacion = "CÉDULA";
                }
                if (dt.Tables[0].Rows[0]["CODIGO_IDENTIFICACION_TITULAR"].ToString().Trim().Equals("P"))
                {
                    sTipoIdentificacion = "PASAPORTE";
                }
                if (dt.Tables[0].Rows[0]["CODIGO_IDENTIFICACION_TITULAR"].ToString().Trim().Equals("R"))
                {
                    sTipoIdentificacion = "RUC";
                }
                if (dt.Tables[0].Rows[0]["CODIGO_IDENTIFICACION_TITULAR"].ToString().Trim().Equals("F"))
                {
                    sTipoIdentificacion = "REFUGIADO";
                }

                PdfPCell celdDatTit7 = new PdfPCell(new Phrase(sTipoIdentificacion, letraTexto));
                celdDatTit7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTit7.HorizontalAlignment = Element.ALIGN_LEFT;
                celdDatTit7.Colspan = 2;
                tDatTit.AddCell(celdDatTit7);

                PdfPCell celdDatTit4 = new PdfPCell(new Phrase("Nro. Identificación", letraEtiquetas));
                celdDatTit4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTit4.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTit.AddCell(celdDatTit4);

                PdfPCell celdDatTit5 = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["cedula"].ToString(), letraTexto));
                celdDatTit5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTit5.Colspan = 2;
                celdDatTit5.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTit.AddCell(celdDatTit5);

                //apoderado

                if (txtRepresentanteLegal.Text.Length > 3)
                {
                    PdfPCell celdDatTit2A = new PdfPCell(new Phrase("Nombre Representante Legal/Apoderado:", letraEtiquetas));
                    celdDatTit2A.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDatTit2A.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDatTit.AddCell(celdDatTit2A);

                    PdfPCell celdDatTit3A = new PdfPCell(new Phrase(txtRepresentanteLegal.Text, letraTexto));
                    celdDatTit3A.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDatTit3A.Colspan = 5;
                    celdDatTit3A.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDatTit.AddCell(celdDatTit3A);

                    PdfPCell celdDatTit6A = new PdfPCell(new Phrase("Tipo ID :", letraEtiquetas));
                    celdDatTit6A.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDatTit6A.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDatTit.AddCell(celdDatTit6A);

                    string sTipoIden = "";
                    if (ddltipoidApoderado.SelectedItem.Value == "C")
                    {
                        sTipoIden = "CÉDULA";
                    }
                    if (ddltipoidApoderado.SelectedItem.Value == "P")
                    {
                        sTipoIden = "PASAPORTE";
                    }
                    if (ddltipoidApoderado.SelectedItem.Value == "R")
                    {
                        sTipoIden = "RUC";
                    }
                    if (ddltipoidApoderado.SelectedItem.Value == "F")
                    {
                        sTipoIden = "REFUGIADO";
                    }

                    PdfPCell celdDatTit7A = new PdfPCell(new Phrase(sTipoIden, letraTexto));
                    celdDatTit7A.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDatTit7A.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdDatTit7A.Colspan = 2;
                    tDatTit.AddCell(celdDatTit7A);

                    PdfPCell celdDatTit4A = new PdfPCell(new Phrase("Nro. Identificación", letraEtiquetas));
                    celdDatTit4A.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDatTit4A.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDatTit.AddCell(celdDatTit4A);

                    PdfPCell celdDatTit5A = new PdfPCell(new Phrase(txtApoIdentificacion.Text, letraTexto));
                    celdDatTit5A.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDatTit5A.Colspan = 2;
                    celdDatTit5A.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDatTit.AddCell(celdDatTit5A);
                }

                //****************************************************************

                //PdfPCell celdDatTit6 = new PdfPCell(new Phrase("Dirección:", letraEtiquetas));
                //celdDatTit6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdDatTit6.HorizontalAlignment = Element.ALIGN_LEFT;
                //tDatTit.AddCell(celdDatTit6);

                //PdfPCell celdDatTit7 = new PdfPCell(new Phrase(txtDireccion.Text, letraTexto));
                //celdDatTit7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdDatTit7.HorizontalAlignment = Element.ALIGN_LEFT;
                //celdDatTit7.Colspan = 1;
                //tDatTit.AddCell(celdDatTit7);

                //PdfPCell celdDatTit8 = new PdfPCell(new Phrase("Ciudad:", letraEtiquetas));
                //celdDatTit8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdDatTit8.HorizontalAlignment = Element.ALIGN_LEFT;
                //tDatTit.AddCell(celdDatTit8);

                //PdfPCell celdDatTit9 = new PdfPCell(new Phrase(txtCiudad.Text, letraTexto));
                //celdDatTit9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdDatTit9.HorizontalAlignment = Element.ALIGN_LEFT;
                //tDatTit.AddCell(celdDatTit9);

                //PdfPCell celdDatTit10 = new PdfPCell(new Phrase("Teléfonos:", letraEtiquetas));
                //celdDatTit10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdDatTit10.HorizontalAlignment = Element.ALIGN_LEFT;
                //tDatTit.AddCell(celdDatTit10);

                //PdfPCell celdDatTit11 = new PdfPCell(new Phrase(txtTelefono.Text, letraTexto));
                //celdDatTit11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdDatTit11.HorizontalAlignment = Element.ALIGN_LEFT;
                //tDatTit.AddCell(celdDatTit11);

                //****************************************************************

                PdfPCell celdDatTit12 = new PdfPCell(new Phrase("Actividad Económica:", letraEtiquetas));
                celdDatTit12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTit12.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTit.AddCell(celdDatTit12);

                PdfPCell celdDatTit13 = new PdfPCell(new Phrase(txtDescSector.Text, letraTexto));
                celdDatTit13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTit13.Colspan = 5;
                celdDatTit13.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTit.AddCell(celdDatTit13);

                //PdfPCell celdDatTit14 = new PdfPCell(new Phrase(sProfesion, letraEtiquetas));
                //celdDatTit14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdDatTit14.HorizontalAlignment = Element.ALIGN_LEFT;
                //tDatTit.AddCell(celdDatTit14);

                //PdfPCell celdDatTit15 = new PdfPCell(new Phrase(sDescripcionProfesion, letraTexto));
                //celdDatTit15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdDatTit15.Colspan = 2;
                //celdDatTit15.HorizontalAlignment = Element.ALIGN_LEFT;
                //tDatTit.AddCell(celdDatTit15);

                //**************************************************

                //PdfPCell celdDatTit16 = new PdfPCell(new Phrase("Nombre de la Empresa o Lugar de Trabajo:", letraEtiquetas));
                //celdDatTit16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdDatTit16.HorizontalAlignment = Element.ALIGN_LEFT;
                //tDatTit.AddCell(celdDatTit16);

                //PdfPCell celdDatTit17 = new PdfPCell(new Phrase(txtLugTrabajo.Text, letraTexto));
                //celdDatTit17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdDatTit17.Colspan = 2;
                //celdDatTit17.HorizontalAlignment = Element.ALIGN_LEFT;
                //tDatTit.AddCell(celdDatTit17);

                //PdfPCell celdDatTit18 = new PdfPCell(new Phrase("Dirección:", letraEtiquetas));
                //celdDatTit18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdDatTit18.HorizontalAlignment = Element.ALIGN_LEFT;
                //tDatTit.AddCell(celdDatTit18);

                //PdfPCell celdDatTit19 = new PdfPCell(new Phrase(txtDireccTrabajo.Text, letraTexto));
                //celdDatTit19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdDatTit19.Colspan = 2;
                //celdDatTit19.HorizontalAlignment = Element.ALIGN_LEFT;
                //tDatTit.AddCell(celdDatTit19);

                //******************************************************

                Doc.Add(tDatTit);
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("Exception : DATOS DEL TITULAR <br>" + ex);
                return;
            }

            //****************************FIN DATOS DE TITULAR*******************************
            //**********************************************************************************

            Chunk Espacio3 = new Chunk("\n");
            Paragraph pEspacio3 = new Paragraph();
            pEspacio3.Alignment = Element.ALIGN_CENTER;
            pEspacio3.Add(Espacio3);
            Doc.Add(pEspacio3);

            //*************************************************************************************
            //****************************DATOS DE LA PERSONA QUE REALIZA LA TRANSACCIÓN***********
            try
            {
                PdfPTable tDatPerReaTransa = new PdfPTable(6);
                tDatPerReaTransa.WidthPercentage = 100;
                tDatPerReaTransa.HorizontalAlignment = 0;
                float[] widthsPerReaTransa = new float[] { .04f, .05f, .03f, .04f, .03f, .02f };
                tDatPerReaTransa.SetWidths(widthsPerReaTransa);

                //*************************SUBTITULO*****************************
                PdfPCell celdPerReTransa = new PdfPCell(new Phrase("2. Identidad de la persona que realiza la Transacción", letraSubtitulos));
                celdPerReTransa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdPerReTransa.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                celdPerReTransa.Colspan = 6;
                celdPerReTransa.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatPerReaTransa.AddCell(celdPerReTransa);
                //*************************FIN SUBTITULO*****************************


                //**********************************************************************
                PdfPCell celdPerReTransa1 = new PdfPCell(new Phrase("Nombre:", letraEtiquetas));
                celdPerReTransa1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdPerReTransa1.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatPerReaTransa.AddCell(celdPerReTransa1);

                PdfPCell celdPerReTransa2 = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["nombre_realtransac"].ToString(), letraTexto));
                celdPerReTransa2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdPerReTransa2.Colspan = 5;
                celdPerReTransa2.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatPerReaTransa.AddCell(celdPerReTransa2);

                PdfPCell celdPerReTransa5 = new PdfPCell(new Phrase("Tipo ID :", letraEtiquetas));
                celdPerReTransa5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdPerReTransa5.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatPerReaTransa.AddCell(celdPerReTransa5);

                string sTipoIdentificacion_realiza = "";
                if (dt.Tables[0].Rows[0]["tipo_iden_realtransac"].ToString().Trim().ToUpper().Equals("C"))
                {
                    sTipoIdentificacion_realiza = "CÉDULA";
                }
                if (dt.Tables[0].Rows[0]["tipo_iden_realtransac"].ToString().Trim().ToUpper().Equals("P"))
                {
                    sTipoIdentificacion_realiza = "PASAPORTE";
                }
                if (dt.Tables[0].Rows[0]["tipo_iden_realtransac"].ToString().Trim().ToUpper().Equals("R"))
                {
                    sTipoIdentificacion_realiza = "RUC";
                }
                if (dt.Tables[0].Rows[0]["tipo_iden_realtransac"].ToString().Trim().ToUpper().Equals("F"))
                {
                    sTipoIdentificacion_realiza = "REFUGIADO";
                }

                PdfPCell celdPerReTransa6 = new PdfPCell(new Phrase(sTipoIdentificacion_realiza, letraTexto));
                celdPerReTransa6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdPerReTransa6.HorizontalAlignment = Element.ALIGN_LEFT;
                celdPerReTransa6.Colspan = 2;
                tDatPerReaTransa.AddCell(celdPerReTransa6);

                PdfPCell celdPerReTransa3 = new PdfPCell(new Phrase("Nro. Identificación", letraEtiquetas));
                celdPerReTransa3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdPerReTransa3.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatPerReaTransa.AddCell(celdPerReTransa3);

                PdfPCell celdPerReTransa4 = new PdfPCell(new Phrase(dt.Tables[0].Rows[0]["ci_ruc_realtransac"].ToString(), letraTexto));
                celdPerReTransa4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdPerReTransa4.Colspan = 2;
                celdPerReTransa4.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatPerReaTransa.AddCell(celdPerReTransa4);

                //**********************************************************

                //PdfPCell celdPerReTransa5 = new PdfPCell(new Phrase("Dirección:", letraEtiquetas));
                //celdPerReTransa5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdPerReTransa5.HorizontalAlignment = Element.ALIGN_LEFT;
                //tDatPerReaTransa.AddCell(celdPerReTransa5);

                //PdfPCell celdPerReTransa6 = new PdfPCell(new Phrase(txtDirecReaTrans.Text, letraTexto));
                //celdPerReTransa6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdPerReTransa6.HorizontalAlignment = Element.ALIGN_LEFT;
                //tDatPerReaTransa.AddCell(celdPerReTransa6);

                //PdfPCell celdPerReTransa7 = new PdfPCell(new Phrase("Ciudad:", letraEtiquetas));
                //celdPerReTransa7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdPerReTransa7.HorizontalAlignment = Element.ALIGN_LEFT;
                //tDatPerReaTransa.AddCell(celdPerReTransa7);

                //PdfPCell celdPerReTransa8 = new PdfPCell(new Phrase(txtCiudadReaTrans.Text, letraTexto));
                //celdPerReTransa8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdPerReTransa8.HorizontalAlignment = Element.ALIGN_LEFT;
                //tDatPerReaTransa.AddCell(celdPerReTransa8);

                //PdfPCell celdPerReTransa9 = new PdfPCell(new Phrase("Teléfonos:", letraEtiquetas));
                //celdPerReTransa9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdPerReTransa9.HorizontalAlignment = Element.ALIGN_LEFT;
                //tDatPerReaTransa.AddCell(celdPerReTransa9);

                //PdfPCell celdPerReTransa10 = new PdfPCell(new Phrase(txtTelfReaTrans.Text, letraTexto));
                //celdPerReTransa10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdPerReTransa10.HorizontalAlignment = Element.ALIGN_LEFT;
                //tDatPerReaTransa.AddCell(celdPerReTransa10);

                //****************************************************************

                //PdfPCell celdPerReTransa11 = new PdfPCell(new Phrase("Actividad Económica:", letraEtiquetas));
                //celdPerReTransa11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdPerReTransa11.HorizontalAlignment = Element.ALIGN_LEFT;
                //tDatPerReaTransa.AddCell(celdPerReTransa11);

                //PdfPCell celdPerReTransa12 = new PdfPCell(new Phrase(txtDescSectorReaTrans.Text, letraTexto));
                //celdPerReTransa12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdPerReTransa12.Colspan = 2;
                //celdPerReTransa12.HorizontalAlignment = Element.ALIGN_LEFT;
                //tDatPerReaTransa.AddCell(celdPerReTransa12);

                //PdfPCell celdPerReTransa13 = new PdfPCell(new Phrase("Profesión", letraEtiquetas));
                //celdPerReTransa13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdPerReTransa13.HorizontalAlignment = Element.ALIGN_LEFT;
                //tDatPerReaTransa.AddCell(celdPerReTransa13);

                //PdfPCell celdPerReTransa14 = new PdfPCell(new Phrase(ddlProfesionSocio3.SelectedItem.ToString(), letraTexto));
                //celdPerReTransa14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdPerReTransa14.Colspan = 2;
                //celdPerReTransa14.HorizontalAlignment = Element.ALIGN_LEFT;
                //tDatPerReaTransa.AddCell(celdPerReTransa14);

                //**************************************************

                //PdfPCell celdPerReTransa15 = new PdfPCell(new Phrase("Nombre de la Empresa o Lugar de Trabajo:", letraEtiquetas));
                //celdPerReTransa15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdPerReTransa15.HorizontalAlignment = Element.ALIGN_LEFT;
                //tDatPerReaTransa.AddCell(celdPerReTransa15);

                //PdfPCell celdPerReTransa16 = new PdfPCell(new Phrase(txtNombEmpReaTransa.Text, letraTexto));
                //celdPerReTransa16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdPerReTransa16.Colspan = 2;
                //celdPerReTransa16.HorizontalAlignment = Element.ALIGN_LEFT;
                //tDatPerReaTransa.AddCell(celdPerReTransa16);

                //PdfPCell celdPerReTransa17 = new PdfPCell(new Phrase("Dirección:", letraEtiquetas));
                //celdPerReTransa17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdPerReTransa17.HorizontalAlignment = Element.ALIGN_LEFT;
                //tDatPerReaTransa.AddCell(celdPerReTransa17);

                //PdfPCell celdPerReTransa18 = new PdfPCell(new Phrase(txtDirecTrabReaTrans.Text, letraTexto));
                //celdPerReTransa18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdPerReTransa18.Colspan = 2;
                //celdPerReTransa18.HorizontalAlignment = Element.ALIGN_LEFT;
                //tDatPerReaTransa.AddCell(celdPerReTransa18);

                //******************************************************

                Doc.Add(tDatPerReaTransa);
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("Exception : DATOS DE LA PERSONA QUE REALIZA LA TRANSACCIÓN <br>" + ex);
                return;
            }

            //****************************FIN DATOS DE LA PERSONA QUE REALIZA LA TRANSACCIÓN***********
            //*************************************************************************************

            Chunk Espacio4 = new Chunk("\n");
            Paragraph pEspacio4 = new Paragraph();
            pEspacio4.Alignment = Element.ALIGN_CENTER;
            pEspacio4.Add(Espacio4);
            Doc.Add(pEspacio4);

            //*************************************************************************************
            //****************************INICIO IDENTIFICACION DE LA TRANSACCION***********
            try
            {

                if (lblCodTransa.Text == "T")
                {
                    lblDesTransa.Text = "TRANSFERENCIA";
                }
                else
                {
                    lblDesTransa.Text = " ";
                }

                PdfPTable tDatTransa = new PdfPTable(4);
                tDatTransa.WidthPercentage = 100;
                tDatTransa.HorizontalAlignment = 0;
                float[] widthsDatTransa = new float[] { .1f, .06f, .06f, .1f, };
                tDatTransa.SetWidths(widthsDatTransa);

                //*******************TABLA INTERNA*********************
                //PdfPTable tDatTransaInt = new PdfPTable(4);
                //tDatTransaInt.WidthPercentage = 100;
                //tDatTransaInt.HorizontalAlignment = 0;
                //float[] widthsDatTransaInt = new float[] { .03f, .03f, .04f, .05f, };
                //tDatTransaInt.SetWidths(widthsDatTransaInt);
                //**********************************************************

                //*************************SUBTITULO*****************************
                PdfPCell celdDatTransa = new PdfPCell(new Phrase("3. Identificación de la Transacción", letraSubtitulos));
                celdDatTransa.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTransa.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                celdDatTransa.Colspan = 4;
                celdDatTransa.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTransa.AddCell(celdDatTransa);
                //*************************FIN SUBTITULO*****************************

                //***********************************************************************

                PdfPCell celdDatTransa1 = new PdfPCell(new Phrase("Descripción de la transacción ", letraEtiquetas));
                celdDatTransa1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTransa1.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTransa.AddCell(celdDatTransa1);

                PdfPCell celdDatTransa2 = new PdfPCell(new Phrase("Monto de la transacción", letraEtiTransa));
                celdDatTransa2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTransa2.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatTransa.AddCell(celdDatTransa2);

                PdfPCell celdDatTransa3 = new PdfPCell(new Phrase("Monto Acum. Licitud", letraEtiTransa));
                celdDatTransa3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTransa3.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatTransa.AddCell(celdDatTransa3);

                PdfPCell celdDatTransa4 = new PdfPCell(new Phrase("Nro. cuenta/ transacción", letraEtiTransa));
                celdDatTransa4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTransa4.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatTransa.AddCell(celdDatTransa4);

                //***********************************************************************

                //********************INICIO DATOS DE LA TABLA INTERNA DE TRANSACCION******************
                //******TITULO***
                //PdfPCell celdDatTransaInt1 = new PdfPCell(new Phrase("Tipo de Transacción", letraEtiTransa));
                //celdDatTransaInt1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celdDatTransaInt1.Colspan = 4;
                //celdDatTransaInt1.HorizontalAlignment = Element.ALIGN_CENTER;
                //tDatTransaInt.AddCell(celdDatTransaInt1);
                ////******FIN TITULO***

                ////****SUBTITULOS***
                //PdfPCell celdDatTransaInt2 = new PdfPCell(new Phrase("Depósito", letraEtiTransa));
                //celdDatTransaInt2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celdDatTransaInt2.HorizontalAlignment = Element.ALIGN_CENTER;
                //tDatTransaInt.AddCell(celdDatTransaInt2);

                //PdfPCell celdDatTransaInt3 = new PdfPCell(new Phrase(" " + lblConcepto.Text, letraEtiTransa1));
                //celdDatTransaInt3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celdDatTransaInt3.HorizontalAlignment = Element.ALIGN_CENTER;
                //tDatTransaInt.AddCell(celdDatTransaInt3);

                //PdfPCell celdDatTransaInt4 = new PdfPCell(new Phrase("Plazo Fijo", letraEtiTransa));
                //celdDatTransaInt4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celdDatTransaInt4.HorizontalAlignment = Element.ALIGN_CENTER;
                //tDatTransaInt.AddCell(celdDatTransaInt4);

                //PdfPCell celdDatTransaInt5 = new PdfPCell(new Phrase("Transferencia", letraEtiTransa));
                //celdDatTransaInt5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celdDatTransaInt5.HorizontalAlignment = Element.ALIGN_CENTER;
                //tDatTransaInt.AddCell(celdDatTransaInt5);
                //****FIN SUBTITULOS***

                //******INCIO INFORMACION***
                //PdfPCell celdDatTransaInt6 = new PdfPCell(new Phrase("Efectivo:", letraEtiTranDet));
                //celdDatTransaInt6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celdDatTransaInt6.HorizontalAlignment = Element.ALIGN_CENTER;
                //tDatTransaInt.AddCell(celdDatTransaInt6);

                //PdfPCell celdDatTransaInt7 = new PdfPCell(new Phrase(sEfectivo, letraEtiTransa1));
                //celdDatTransaInt7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celdDatTransaInt7.HorizontalAlignment = Element.ALIGN_CENTER;
                //tDatTransaInt.AddCell(celdDatTransaInt7);

                //PdfPCell celdDatTransaInt8 = new PdfPCell(new Phrase("", letraEtiTransa));
                //celdDatTransaInt8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celdDatTransaInt8.Rowspan = 2;
                //celdDatTransaInt8.HorizontalAlignment = Element.ALIGN_CENTER;
                //tDatTransaInt.AddCell(celdDatTransaInt8);

                //PdfPCell celdDatTransaInt9 = new PdfPCell(new Phrase("\n" + lblDesTransa.Text, letraTexto));
                //celdDatTransaInt9.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celdDatTransaInt9.Rowspan = 2;
                //celdDatTransaInt9.HorizontalAlignment = Element.ALIGN_CENTER;
                //tDatTransaInt.AddCell(celdDatTransaInt9);

                ////**************************************
                //PdfPCell celdDatTransaInt10 = new PdfPCell(new Phrase("Cheque:", letraEtiTranDet));
                //celdDatTransaInt10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celdDatTransaInt10.HorizontalAlignment = Element.ALIGN_CENTER;
                //tDatTransaInt.AddCell(celdDatTransaInt10);

                //PdfPCell celdDatTransaInt11 = new PdfPCell(new Phrase(sCheque, letraEtiTransa1));
                //celdDatTransaInt11.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celdDatTransaInt11.HorizontalAlignment = Element.ALIGN_CENTER;
                //tDatTransaInt.AddCell(celdDatTransaInt11);

                //PdfPCell celdDatTransaInt12 = new PdfPCell(new Phrase("", letraEtiTransa));
                //celdDatTransaInt12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celdDatTransaInt12.HorizontalAlignment = Element.ALIGN_CENTER;
                //tDatTransaInt.AddCell(celdDatTransaInt12);

                //PdfPCell celdDatTransaInt13 = new PdfPCell(new Phrase("", letraEtiTransa));
                //celdDatTransaInt13.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celdDatTransaInt13.HorizontalAlignment = Element.ALIGN_CENTER;
                //tDatTransaInt.AddCell(celdDatTransaInt13);
                ////******FIN INFORMACION***

                ////********************FIN INICIO DATOS DE LA TABLA INTERNA DE TRANSACCION******************


                ////*******CELDA EN LA QUE SE INGRESA LA TABLA INTERNA*******
                //PdfPCell celdDatTransa5 = new PdfPCell((tDatTransaInt));
                //celdDatTransa5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celdDatTransa5.HorizontalAlignment = Element.ALIGN_LEFT;
                //tDatTransa.AddCell(celdDatTransa5);
                //******************************************



                PdfPCell celdDatTransa5 = new PdfPCell(new Phrase(" \n" + dt.Tables[0].Rows[0]["descripcion_Transaccion"].ToString(), letramediana));
                celdDatTransa5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdDatTransa5.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatTransa.AddCell(celdDatTransa5);

                PdfPCell celdDatTransa7 = new PdfPCell(new Phrase(" \n" + Convert.ToDecimal(dt.Tables[0].Rows[0]["valor_transaccion"].ToString()).ToString("###,###.00"), letragrande));
                celdDatTransa7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdDatTransa7.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatTransa.AddCell(celdDatTransa7);

                PdfPCell celdDatTransa6 = new PdfPCell(new Phrase(" \n" + Convert.ToDecimal(dt.Tables[0].Rows[0]["monto"].ToString()).ToString("###,###.00"), letragrande));
                celdDatTransa6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdDatTransa6.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatTransa.AddCell(celdDatTransa6);

                PdfPCell celdDatTransa8 = new PdfPCell(new Phrase(" \n" + dt.Tables[0].Rows[0]["numero_Transaccion"].ToString(), letramediana));
                celdDatTransa8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celdDatTransa8.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatTransa.AddCell(celdDatTransa8);

                //****************************************************************

                PdfPCell celdDatTransa9 = new PdfPCell(new Phrase("\n" + "Los fondos de la presente transacción provienen de: ", letraEtiquetas));
                celdDatTransa9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTransa9.UseVariableBorders = true;
                celdDatTransa9.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                celdDatTransa9.Colspan = 2;
                celdDatTransa9.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTransa.AddCell(celdDatTransa9);

                string sOrigenfondos = "";
                //if (ddlOrigenFondos.SelectedValue == "21")
                //{
                //    sOrigenfondos = "Otros." + txtOrigenOtros.Text;
                //}
                //else
                //{
                //    sOrigenfondos = ddlOrigenFondos.SelectedItem.ToString();
                //}



                PdfPCell celdDatTransa10 = new PdfPCell(new Phrase("\n" + "     " + ddlOrigenFondos.SelectedItem.ToString(), letraTexto));
                celdDatTransa10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTransa10.UseVariableBorders = true;
                celdDatTransa10.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
                celdDatTransa10.Colspan = 2;
                celdDatTransa10.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTransa.AddCell(celdDatTransa10);

                PdfPTable tDetOrigen = new PdfPTable(4);
                tDetOrigen.WidthPercentage = 100;
                tDetOrigen.HorizontalAlignment = 0;
                float[] widthsDetOrigen = new float[] { .05f, .1f, .05f, .1f };
                tDetOrigen.SetWidths(widthsDetOrigen);


                if (txtOrigFondos.Text == "22") //Venta de vehiculos
                {
                    PdfPCell celdDet1 = new PdfPCell(new Phrase("Placa: ", letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet1);

                    PdfPCell celdDet2 = new PdfPCell(new Phrase(txtVplaca.Text, letraTexto));
                    celdDet2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet2.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet2);

                    PdfPCell celdDet3 = new PdfPCell(new Phrase("Marca: ", letraTexto));
                    celdDet3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet3.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet3);

                    PdfPCell celdDet4 = new PdfPCell(new Phrase(txtVmarca.Text, letraTexto));
                    celdDet4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet4.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet4);



                    PdfPCell celdDet5 = new PdfPCell(new Phrase("Modelo: ", letraTexto));
                    celdDet5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet5.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet5);

                    PdfPCell celdDet6 = new PdfPCell(new Phrase(txtVmodelo.Text, letraTexto));
                    celdDet6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet6.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet6);

                    PdfPCell celdDet7 = new PdfPCell(new Phrase("Año: ", letraTexto));
                    celdDet7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet7.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet7);

                    PdfPCell celdDet8 = new PdfPCell(new Phrase(txtVanio.Text, letraTexto));
                    celdDet8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet8.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet8);


                    PdfPCell celdDet9 = new PdfPCell(new Phrase("Comprador: ", letraTexto));
                    celdDet9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet9.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet9);

                    PdfPCell celdDet10 = new PdfPCell(new Phrase(txtVcomprador.Text, letraTexto));
                    celdDet10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet10.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdDet10.Colspan = 3;
                    tDetOrigen.AddCell(celdDet10);
                }

                if (txtOrigFondos.Text == "23") //Venta de Inmuebles
                {
                    PdfPCell celdDet1 = new PdfPCell(new Phrase("Tpo: ", letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet1);

                    PdfPCell celdDet2 = new PdfPCell(new Phrase(txtVItipo.Text, letraTexto));
                    celdDet2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet2.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet2);

                    PdfPCell celdDet3 = new PdfPCell(new Phrase("Direcciòn: ", letraTexto));
                    celdDet3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet3.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet3);

                    PdfPCell celdDet4 = new PdfPCell(new Phrase(txtVIdireccion.Text, letraTexto));
                    celdDet4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet4.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet4);



                    PdfPCell celdDet5 = new PdfPCell(new Phrase("Dueño: ", letraTexto));
                    celdDet5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet5.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet5);

                    PdfPCell celdDet6 = new PdfPCell(new Phrase(txtVIDueno.Text, letraTexto));
                    celdDet6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet6.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet6);

                    PdfPCell celdDet7 = new PdfPCell(new Phrase("Comprador: ", letraTexto));
                    celdDet7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet7.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet7);

                    PdfPCell celdDet8 = new PdfPCell(new Phrase(txtVIComprador.Text, letraTexto));
                    celdDet8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet8.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet8);

                }

                if (txtOrigFondos.Text == "24") //GIRO REMESA
                {
                    PdfPCell celdDet1 = new PdfPCell(new Phrase("Remesadora : ", letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet1);

                    PdfPCell celdDet2 = new PdfPCell(new Phrase(txtGRremesedora.Text, letraTexto));
                    celdDet2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet2.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet2);

                    PdfPCell celdDet3 = new PdfPCell(new Phrase("País de procedencia : ", letraTexto));
                    celdDet3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet3.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet3);

                    PdfPCell celdDet4 = new PdfPCell(new Phrase(txtGRpais.Text, letraTexto));
                    celdDet4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet4.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet4);



                    PdfPCell celdDet5 = new PdfPCell(new Phrase("Nombre del remitente : ", letraEtiquetas));
                    celdDet5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet5.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet5);

                    PdfPCell celdDet6 = new PdfPCell(new Phrase(txtGRnombreremitente.Text, letraEtiquetas));
                    celdDet6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet6.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet6);

                    PdfPCell celdDet7 = new PdfPCell(new Phrase("Parentesco/ relación : ", letraEtiquetas));
                    celdDet7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet7.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet7);

                    PdfPCell celdDet8 = new PdfPCell(new Phrase(txtGRparentesco.Text, letraEtiquetas));
                    celdDet8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet8.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet8);



                    PdfPCell celdDet9 = new PdfPCell(new Phrase("Motivo : ", letraEtiquetas));
                    celdDet9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet9.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet9);

                    PdfPCell celdDet10 = new PdfPCell(new Phrase(txtGRmotivo.Text, letraEtiquetas));
                    celdDet10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet10.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdDet10.Colspan = 3;
                    tDetOrigen.AddCell(celdDet10);

                }

                if (txtOrigFondos.Text == "25") //LIQUIDACION, JUBILACION, AHORROS DEL TRABAJO

                {
                    PdfPCell celdDet1 = new PdfPCell(new Phrase("Lugar de trabajo : ", letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet1);

                    PdfPCell celdDet2 = new PdfPCell(new Phrase(txtLLugarTrabajo.Text, letraTexto));
                    celdDet2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet2.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet2);

                    PdfPCell celdDet3 = new PdfPCell(new Phrase("Tiempo de ahorro : ", letraTexto));
                    celdDet3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet3.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet3);

                    PdfPCell celdDet4 = new PdfPCell(new Phrase(txtLtiempo.Text + "" + ddlTipoTiempo.SelectedItem.Text, letraTexto));
                    celdDet4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet4.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet4);


                    PdfPCell celdDet5 = new PdfPCell(new Phrase("Dónde tenía los ahorros : ", letraTexto));
                    celdDet5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet5.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet5);

                    PdfPCell celdDet6 = new PdfPCell(new Phrase(txtlugarahorros.Text, letraTexto));
                    celdDet6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet6.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdDet6.Colspan = 3;
                    tDetOrigen.AddCell(celdDet6);

                }

                if (txtOrigFondos.Text == "26") //HERENCIA

                {
                    PdfPCell celdDet1 = new PdfPCell(new Phrase("Nombre del antecesor  : ", letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet1);

                    PdfPCell celdDet2 = new PdfPCell(new Phrase(txtHanteceor.Text, letraTexto));
                    celdDet2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet2.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet2);

                    PdfPCell celdDet3 = new PdfPCell(new Phrase("Parentesco/relación : ", letraTexto));
                    celdDet3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet3.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet3);

                    PdfPCell celdDet4 = new PdfPCell(new Phrase(txtparentesco.Text, letraTexto));
                    celdDet4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet4.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet4);

                }

                if (txtOrigFondos.Text == "27") //PREMIOS, DONACIONES 
                {
                    PdfPCell celdDet1 = new PdfPCell(new Phrase("Nombre del otorgante : ", letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet1);

                    PdfPCell celdDet2 = new PdfPCell(new Phrase(txtPnombreotorgante.Text, letraTexto));
                    celdDet2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdDet2.Colspan = 3;
                    tDetOrigen.AddCell(celdDet2);

                    PdfPCell celdDet3 = new PdfPCell(new Phrase("Motivo : ", letraTexto));
                    celdDet3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet3.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet3);

                    PdfPCell celdDet4 = new PdfPCell(new Phrase(txtPmotivo.Text, letraTexto));
                    celdDet4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet4.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdDet4.Colspan = 3;
                    tDetOrigen.AddCell(celdDet4);

                }

                if (txtOrigFondos.Text == "28") //DEUDAS 
                {
                    PdfPCell celdDet1 = new PdfPCell(new Phrase("Nombre del deudor : ", letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet1);

                    PdfPCell celdDet2 = new PdfPCell(new Phrase(txtDdeudor.Text, letraTexto));
                    celdDet2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet2.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet2);

                    PdfPCell celdDet3 = new PdfPCell(new Phrase("Parentesco/relación : ", letraTexto));
                    celdDet3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet3.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet3);

                    PdfPCell celdDet4 = new PdfPCell(new Phrase(txtDparentesco.Text, letraTexto));
                    celdDet4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet4.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet4);

                    PdfPCell celdDet5 = new PdfPCell(new Phrase("Motivo: ", letraTexto));
                    celdDet5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet5.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet5);

                    PdfPCell celdDet6 = new PdfPCell(new Phrase(txtDmotivo.Text, letraTexto));
                    celdDet6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet6.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdDet6.Colspan = 4;
                    tDetOrigen.AddCell(celdDet6);

                }

                if (txtOrigFondos.Text == "29") //OTROS 
                {
                    PdfPCell celdDet1 = new PdfPCell(new Phrase("Especificar a detalle : ", letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet1);

                    PdfPCell celdDet2 = new PdfPCell(new Phrase(txtOMotivo.Text, letraTexto));
                    celdDet2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdDet2.Colspan = 3;
                    tDetOrigen.AddCell(celdDet2);

                }

                if (txtOrigFondos.Text == "30") //CREDITO
                {
                    PdfPCell celdDet1 = new PdfPCell(new Phrase("Especificar a detalle : ", letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet1);

                    PdfPCell celdDet2 = new PdfPCell(new Phrase(txtOCredito.Text, letraTexto));
                    celdDet2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdDet2.Colspan = 3;
                    tDetOrigen.AddCell(celdDet2);

                }

                #region LICITUD DE FONDOS MODIFICADOS
                if (txtOrigFondos.Text == "31") //
                {
                    PdfPCell celdDet1 = new PdfPCell(new Phrase("Actividad económica del negocio: ", letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet1);

                    celdDet1 = new PdfPCell(new Phrase(txtINActEcoNego.Text, letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdDet1.Colspan = 3;
                    tDetOrigen.AddCell(celdDet1);

                    celdDet1 = new PdfPCell(new Phrase("Lugar del Negocio: ", letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet1);

                    celdDet1 = new PdfPCell(new Phrase(txtINLugNegocio.Text, letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdDet1.Colspan = 3;
                    tDetOrigen.AddCell(celdDet1);
                    //---

                    //---
                    celdDet1 = new PdfPCell(new Phrase("Detalle el producto que vende: ", letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet1);

                    celdDet1 = new PdfPCell(new Phrase(txtINDetProdVente.Text, letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdDet1.Colspan = 3;
                    tDetOrigen.AddCell(celdDet1);

                    celdDet1 = new PdfPCell(new Phrase("Periodo de la ventas que corresponde el depósito: ", letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet1);

                    celdDet1 = new PdfPCell(new Phrase(txtINPerVenCorrespondeDep.Text, letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdDet1.Colspan = 3;
                    tDetOrigen.AddCell(celdDet1);
                }

                if (txtOrigFondos.Text == "32") //
                {
                    PdfPCell celdDet1 = new PdfPCell(new Phrase("Lugar del Trabajo: ", letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet1);

                    celdDet1 = new PdfPCell(new Phrase(txtATLugTrabajo.Text, letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdDet1.Colspan = 3;
                    tDetOrigen.AddCell(celdDet1);

                    celdDet1 = new PdfPCell(new Phrase("Donde tenia los ahorros: ", letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet1);

                    celdDet1 = new PdfPCell(new Phrase(txtATTeniaAhorros.Text, letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdDet1.Colspan = 3;
                    tDetOrigen.AddCell(celdDet1);
                    //---

                    //---
                    celdDet1 = new PdfPCell(new Phrase("Tiempo de ahorro: ", letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet1);

                    celdDet1 = new PdfPCell(new Phrase(txtATTiempoAhorro.Text, letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdDet1.Colspan = 3;
                    tDetOrigen.AddCell(celdDet1);

                    celdDet1 = new PdfPCell(new Phrase(" ", letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet1);

                    celdDet1 = new PdfPCell(new Phrase(" ", letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdDet1.Colspan = 3;
                    tDetOrigen.AddCell(celdDet1);
                }

                if (txtOrigFondos.Text == "33") //
                {
                    PdfPCell celdDet1 = new PdfPCell(new Phrase("Institucion financiera donde mantenía la inversión: ", letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet1);

                    celdDet1 = new PdfPCell(new Phrase(txtPOInsFinanMantInver.Text, letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdDet1.Colspan = 3;
                    tDetOrigen.AddCell(celdDet1);

                    celdDet1 = new PdfPCell(new Phrase("Tiempo de ahorro: ", letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet1);

                    celdDet1 = new PdfPCell(new Phrase(txtPOTiempoAho.Text, letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdDet1.Colspan = 3;
                    tDetOrigen.AddCell(celdDet1);
                }

                if (txtOrigFondos.Text == "34") //
                {
                    PdfPCell celdDet1 = new PdfPCell(new Phrase("Nombre del prestamista: ", letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet1);

                    celdDet1 = new PdfPCell(new Phrase(txtPPNomPrestamista.Text, letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdDet1.Colspan = 3;
                    tDetOrigen.AddCell(celdDet1);

                    celdDet1 = new PdfPCell(new Phrase("Parentesco/relación: ", letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetOrigen.AddCell(celdDet1);

                    celdDet1 = new PdfPCell(new Phrase(txtPPParentescoRela.Text, letraTexto));
                    celdDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdDet1.Colspan = 3;
                    tDetOrigen.AddCell(celdDet1);
                }
                #endregion

                PdfPCell celdDatTransa12 = new PdfPCell(tDetOrigen);
                celdDatTransa12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTransa12.Colspan = 4;
                celdDatTransa12.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTransa.AddCell(celdDatTransa12);

                //****************************************

                PdfPCell celdDatTransa13 = new PdfPCell(new Phrase("\n" + "Los fondos de la presente seran utilizados en: ", letraEtiquetas));
                celdDatTransa13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTransa13.Colspan = 2;
                celdDatTransa13.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTransa.AddCell(celdDatTransa13);

                string sUtilizacionfondos = "";
                //if (ddlUtilizaFondos.SelectedValue == "14") //Otros
                //{
                //    sUtilizacionfondos = "Otros." + txtUtilizaFondOtros.Text;
                //}
                //else
                //{
                //    sUtilizacionfondos = ddlUtilizaFondos.SelectedItem.ToString();
                //}
                sUtilizacionfondos = ddlUtilizaFondos.SelectedItem.ToString();

                PdfPCell celdDatTransa14 = new PdfPCell(new Phrase("\n" + " " + dt.Tables[0].Rows[0]["UTLIZACION_FONDOS"].ToString(), letraTexto));
                celdDatTransa14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDatTransa14.Colspan = 2;
                celdDatTransa14.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatTransa.AddCell(celdDatTransa14);

                if (ddlUtilizaFondos.SelectedValue == "17")
                {
                    PdfPCell celdDatTransa15 = new PdfPCell(new Phrase("Observaciones : " + " " + txtUtilizaFondOtros.Text, letraTexto));
                    celdDatTransa15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdDatTransa15.Colspan = 4;
                    celdDatTransa15.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDatTransa.AddCell(celdDatTransa15);
                }

                Doc.Add(tDatTransa);
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("Exception : IDENTIFICACION DE LA TRANSACCIÓN <br>" + ex);
                return;
            }
            //****************************FIN IDENTIFICACION DE LA TRANSACCION***********
            //*************************************************************************************

            Chunk Espacio5 = new Chunk("\n");
            Paragraph pEspacio5 = new Paragraph();
            pEspacio5.Alignment = Element.ALIGN_CENTER;
            pEspacio5.Add(Espacio5);
            Doc.Add(pEspacio5);

            //*************************************************************************************
            //*****************************INICIO DE DECLARACION DE FONDOS*************************
            try
            {
                Font letraDeclaFondos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD, BaseColor.BLACK);
                Font letraDecFonTexto = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);

                PdfPTable tDatDecFondos = new PdfPTable(1);
                tDatDecFondos.WidthPercentage = 100;
                tDatDecFondos.HorizontalAlignment = 0;
                float[] widthsDatDecFondos = new float[] { .1f };
                tDatDecFondos.SetWidths(widthsDatDecFondos);

                //*************************SUBTITULO*****************************
                PdfPCell celdDecFondos = new PdfPCell(new Phrase("4. Declaración de fondos:", letraSubtitulos));
                celdDecFondos.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDecFondos.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                celdDecFondos.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatDecFondos.AddCell(celdDecFondos);
                //*************************FIN SUBTITULO*****************************

                PdfPCell celdDecFondos1 = new PdfPCell(new Phrase("RECEPCIÓN DE FONDOS", letraDeclaFondos));
                celdDecFondos1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDecFondos1.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatDecFondos.AddCell(celdDecFondos1);

                PdfPCell celdDecFondos2 = new PdfPCell(new Phrase("Declaro que los fondos entregados a la Cooperativa de Ahorro y Credito CREA.Ltda, no provienen de ninguna actividad ilícita, " +
                                                                  " ligada al narcotráfico, lavado de dinero o cualquier otra actividad tipificada en la ley de Sustancias Estupefacientes Psicotropicas o " +
                                                                  "en la Ley de Prevención, Detección y Erradicación del delito de Lavado de Ativos y del Financiamiento de delitos. Igualmente que los " +
                                                                  "recursos que poseeo provienen de actividades que no se encuentran dentro de las contempladas por la Ley como ilícitas, por lo que eximo a la " +
                                                                  "Cooperativa de Ahorro y Credito CREA.Ltda., de toda responsabilidad, inclusive respecto a terceros, si esta información fuese falsa o erronea.", letraDecFonTexto));
                celdDecFondos2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDecFondos2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatDecFondos.AddCell(celdDecFondos2);

                PdfPCell celdDecFondos3 = new PdfPCell(new Phrase("DESTINO DE FONDOS", letraDeclaFondos));
                celdDecFondos3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDecFondos3.HorizontalAlignment = Element.ALIGN_LEFT;
                tDatDecFondos.AddCell(celdDecFondos3);

                PdfPCell celdDecFondos4 = new PdfPCell(new Phrase("Declaro que los fondos recibidos de la Cooperativa de Ahorro y Crédito CREA.Ltda. no seran destinados a ninguna actividad ilícita, " +
                                                                  "ligada al narcotráfico, lavado de dinero o cualquier otra actividad tipificada en la Ley de Sustancias estupefacientes Psicotropicas o " +
                                                                  "en la Ley de Prevención, Detección y Erradicación del delito de Lavado de Activos y del Financiamiento de delitos.", letraDecFonTexto));
                celdDecFondos4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdDecFondos4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tDatDecFondos.AddCell(celdDecFondos4);

                Doc.Add(tDatDecFondos);
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("Exception : DECLARACIÓN DE FONDOS <br>" + ex);
                return;
            }

            //*****************************FIN DE DECLARACION DE FONDOS*************************
            //*************************************************************************************

            Chunk Espacio6 = new Chunk("\n");
            Paragraph pEspacio6 = new Paragraph();
            pEspacio6.Alignment = Element.ALIGN_CENTER;
            pEspacio6.Add(Espacio5);
            Doc.Add(pEspacio5);

            //******************************************************************************************
            //*********************INICIO AUTORIZACIÓN*******************************************
            try
            {
                Font letraAutoriza = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
                Font letraDeclaFondos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);
                Font letraDecFonTexto = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL, BaseColor.BLACK);

                PdfPTable tDatAutoriza2 = new PdfPTable(3);
                tDatAutoriza2.WidthPercentage = 100;
                tDatAutoriza2.HorizontalAlignment = 0;
                float[] widthsAutoriza2 = new float[] { .04f, .04f, .04f };
                tDatAutoriza2.SetWidths(widthsAutoriza2);


                PdfPTable tDatAutoriza1 = new PdfPTable(2);
                tDatAutoriza1.WidthPercentage = 100;
                tDatAutoriza1.HorizontalAlignment = 0;
                float[] widthstDatAutoriza1 = new float[] { .04f, .04f };
                tDatAutoriza1.SetWidths(widthstDatAutoriza1);



                //*************************SUBTITULO*****************************
                PdfPCell celdAutoiza = new PdfPCell(new Phrase("5. Autorización:", letraSubtitulos));
                celdAutoiza.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdAutoiza.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                celdAutoiza.HorizontalAlignment = Element.ALIGN_LEFT;
                celdAutoiza.Colspan = 2;
                tDatAutoriza1.AddCell(celdAutoiza);


                PdfPCell celdAutoiza1 = new PdfPCell(new Phrase("Conocedor(a) de las disposiciones de la ley para prevenir el Lavado de Activos, autorizo expresamente a la Cooperativa de Ahorro y Crédito CREA Ltda., " +
                                  "a realizar los análisis y verificaciones que considere necesarios; así como a las autoridades competentes en caso de llegar a determinar la existencia de operaciones " +
                                  "y/o transacciones inusuales e injustificadas.\n\n\n", letraDeclaFondos));
                celdAutoiza1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdAutoiza1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celdAutoiza1.Colspan = 2;
                tDatAutoriza1.AddCell(celdAutoiza1);

                PdfPCell celdAutoiza2 = new PdfPCell(new Phrase("___________________________________\n"
                    + "Firma de la persona que realiza la transacción\n"
                    + dt.Tables[0].Rows[0]["nombre_realtransac"].ToString(), letraDeclaFondos));
                celdAutoiza2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdAutoiza2.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatAutoriza1.AddCell(celdAutoiza2);

                PdfPCell celdAutoiza3 = new PdfPCell(new Phrase("___________________________________\n"
                + "Funcionario de la Cooperativa Crea\n"
                + dt.Tables[0].Rows[0]["nombre_user_imprime"].ToString(), letraDeclaFondos));
                celdAutoiza3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdAutoiza3.HorizontalAlignment = Element.ALIGN_CENTER;
                tDatAutoriza1.AddCell(celdAutoiza3);




                //PdfPCell celControlInt = new PdfPCell(new Phrase("6. Control Interno ", letraSubtitulos));
                //celControlInt.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celControlInt.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                //celControlInt.HorizontalAlignment = Element.ALIGN_LEFT;
                //celControlInt.Colspan = 3;
                //tDatAutoriza2.AddCell(celControlInt);

                //PdfPCell celdAutoiza4 = new PdfPCell(new Phrase("\n\n\n___________________________________\n"
                //+ "Firma del funcionario que verifica la información", letraDeclaFondos));
                //celdAutoiza4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdAutoiza4.HorizontalAlignment = Element.ALIGN_CENTER;
                //tDatAutoriza2.AddCell(celdAutoiza4);

                //PdfPCell celdAutoiza5 = new PdfPCell(new Phrase("\n\n\n___________________________________\n"
                //+ "Firma Jefe de Agencia y/o Supervisor de Ventanillas", letraDeclaFondos));
                //celdAutoiza5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdAutoiza5.HorizontalAlignment = Element.ALIGN_CENTER;
                //tDatAutoriza2.AddCell(celdAutoiza5);

                //PdfPCell celdAutoiza6 = new PdfPCell(new Phrase("\n\n\n___________________________________\n"
                //+ "Firma del oficial de cumplimiento", letraDeclaFondos));
                //celdAutoiza6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdAutoiza6.HorizontalAlignment = Element.ALIGN_CENTER;
                //tDatAutoriza2.AddCell(celdAutoiza6);


                Doc.Add(tDatAutoriza1);
                Doc.Add(tDatAutoriza2);

                //*************************FIN SUBTITULO*****************************

                //PdfPCell celdAutoiza1 = new PdfPCell(new Phrase("5. Autorización:", letraSubtitulos));
                //celdAutoiza1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celdAutoiza1.BackgroundColor = iTextSharp.text.BaseColor.BLUE;
                //celdAutoiza1.HorizontalAlignment = Element.ALIGN_LEFT;
                //tDatAutoriza.AddCell(celdAutoiza1);

            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("Exception : AUTORIZACIÓN <br>" + ex);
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
            OKMessageBox1.ShowMessage("Exception : LICITUD DE FONDOS <br>" + ex);
        }

    }

    protected void btnIngSolic_Click(object sender, EventArgs e)
    {


        lblCU.Text = null;
        lblCU.Text = "1";

        if (lblCU.Text == "1")
        {
            Response.Redirect("~/ingresosocios.aspx?valor1=" + lblCU.Text
                              + "&sNumC=" + lblCuenNumCuenta.Text
                              + "&sProd=" + lblCodProducto.Text
                              + "&sMod=" + lblCodMoneda.Text
                              + "&sCodSocio=" + txtCodigoSocio.Text
                              + "&sSaldoTransa=" + lblSaldoTransa.Text
                              + "&sConcepto=" + lblConcepto.Text
                              + "&sCodTransa=" + lblCodTransa.Text
                              + "&sEfectivo=" + lblefectivo.Text
                              + "&sCheque=" + lblcheque.Text
                              );
        }

    }

    protected void ddlOrigenFondos_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtOrigFondos.Text = ddlOrigenFondos.SelectedValue;

        #region LICITUD DE FONDOS MODIFICADOS
        pnlVvehiculo.Visible = false;
        pnlVentaInmuebles.Visible = false;
        pnlGiroRemesa.Visible = false;
        pnlLiquidacion.Visible = false;
        pnlHerencia.Visible = false;
        pnlPremio.Visible = false;
        pnlDeudas.Visible = false;
        pnlOtros.Visible = false;
        pnlCredito.Visible = false;

        pnlIngreNego.Visible = false;
        txtINActEcoNego.Text = "";
        txtINLugNegocio.Text = "";
        txtINDetProdVente.Text = "";
        txtINPerVenCorrespondeDep.Text = "";

        pnlAhorroTrab.Visible = false;
        txtATLugTrabajo.Text = "";
        txtATTeniaAhorros.Text = "";
        txtATTiempoAhorro.Text = "";

        pnlPoliza.Visible = false;
        txtPOInsFinanMantInver.Text = "";
        txtPOTiempoAho.Text = "";

        pnlPrestamosPersonal.Visible = false;
        txtPPNomPrestamista.Text = "";
        txtPPParentescoRela.Text = "";
        #endregion

        if (txtOrigFondos.Text == "0") //Seleccione
        {
            pnlVvehiculo.Visible = false;
            pnlVentaInmuebles.Visible = false;
            pnlGiroRemesa.Visible = false;
            pnlLiquidacion.Visible = false;
            pnlHerencia.Visible = false;
            pnlPremio.Visible = false;
            pnlDeudas.Visible = false;
            pnlOtros.Visible = false;
            pnlCredito.Visible = false;
        }
        if (txtOrigFondos.Text == "22") //Venta de vehiculos
        {
            pnlVvehiculo.Visible = true;
            pnlVentaInmuebles.Visible = false;
            pnlGiroRemesa.Visible = false;
            pnlLiquidacion.Visible = false;
            pnlHerencia.Visible = false;
            pnlPremio.Visible = false;
            pnlDeudas.Visible = false;
            pnlOtros.Visible = false;
            pnlCredito.Visible = false;
        }
        if (txtOrigFondos.Text == "23") //Venta inmuebles
        {
            pnlVvehiculo.Visible = false;
            pnlVentaInmuebles.Visible = true;
            pnlGiroRemesa.Visible = false;
            pnlLiquidacion.Visible = false;
            pnlHerencia.Visible = false;
            pnlPremio.Visible = false;
            pnlDeudas.Visible = false;
            pnlOtros.Visible = false;
            pnlCredito.Visible = false;
        }
        if (txtOrigFondos.Text == "24") //Giros Remesas
        {
            pnlVvehiculo.Visible = false;
            pnlVentaInmuebles.Visible = false;
            pnlGiroRemesa.Visible = true;
            pnlLiquidacion.Visible = false;
            pnlHerencia.Visible = false;
            pnlPremio.Visible = false;
            pnlDeudas.Visible = false;
            pnlOtros.Visible = false;
            pnlCredito.Visible = false;
        }
        if (txtOrigFondos.Text == "25") //Liquidacion, jubilacion, ahorros de trabajo
        {
            pnlVvehiculo.Visible = false;
            pnlVentaInmuebles.Visible = false;
            pnlGiroRemesa.Visible = false;
            pnlLiquidacion.Visible = true;
            pnlHerencia.Visible = false;
            pnlPremio.Visible = false;
            pnlDeudas.Visible = false;
            pnlOtros.Visible = false;
            pnlCredito.Visible = false;
        }
        if (txtOrigFondos.Text == "26") //Herencia
        {
            pnlVvehiculo.Visible = false;
            pnlVentaInmuebles.Visible = false;
            pnlGiroRemesa.Visible = false;
            pnlLiquidacion.Visible = false;
            pnlHerencia.Visible = true;
            pnlPremio.Visible = false;
            pnlDeudas.Visible = false;
            pnlOtros.Visible = false;
            pnlCredito.Visible = false;
        }
        if (txtOrigFondos.Text == "27") //Premios y Donaciones
        {
            pnlVvehiculo.Visible = false;
            pnlVentaInmuebles.Visible = false;
            pnlGiroRemesa.Visible = false;
            pnlLiquidacion.Visible = false;
            pnlHerencia.Visible = false;
            pnlPremio.Visible = true;
            pnlDeudas.Visible = false;
            pnlOtros.Visible = false;
            pnlCredito.Visible = false;
        }
        if (txtOrigFondos.Text == "28") //Deudas
        {
            pnlVvehiculo.Visible = false;
            pnlVentaInmuebles.Visible = false;
            pnlGiroRemesa.Visible = false;
            pnlLiquidacion.Visible = false;
            pnlHerencia.Visible = false;
            pnlPremio.Visible = false;
            pnlDeudas.Visible = true;
            pnlOtros.Visible = false;
            pnlCredito.Visible = false;
        }
        if (txtOrigFondos.Text == "29") //Otros
        {
            //if (lblAux.Text != "1")
            if (IsPostBack)
            {
                #region LICITUD DE FONDOS MODIFICADOS
                SINOMessageBox2.ShowMessage("¿SEGURO NO EXISTE UN MOTIVO PARA EL ORIGEN DE FONDOS YA ESTABLECIDO?");
                #endregion
            }
        }
        if (txtOrigFondos.Text == "30") //Otros
        {
            pnlVvehiculo.Visible = false;
            pnlVentaInmuebles.Visible = false;
            pnlGiroRemesa.Visible = false;
            pnlLiquidacion.Visible = false;
            pnlHerencia.Visible = false;
            pnlPremio.Visible = false;
            pnlDeudas.Visible = false;
            pnlOtros.Visible = false;
            pnlCredito.Visible = true;
        }

        #region LICITUD DE FONDOS MODIFICADOS
        if (txtOrigFondos.Text == "31") //--INGRESO DEL NEGOCIO
            pnlIngreNego.Visible = true;

        if (txtOrigFondos.Text == "32") //--AHORRO DE TRABAJO
            pnlAhorroTrab.Visible = true;

        if (txtOrigFondos.Text == "33") //--POLIZA
            pnlPoliza.Visible = true;

        if (txtOrigFondos.Text == "34") //--PRESTAMOS PERSONAL
            pnlPrestamosPersonal.Visible = true;
        #endregion
    }

    protected void ddlUtilizaFondos_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtUtilizFondOrg.Text = ddlUtilizaFondos.SelectedValue;

        #region LICITUD DE FONDOS MODIFICADOS
        pnlGiroNegProv.Visible = false;
        txtInvProd_serv.Text = "";
        txtAdqEquiMaq.Text = "";
        txtPagPublicidad.Text = "";

        pnlPagoEmpl.Visible = false;
        txtSueldos.Text = "";
        txtBonificaciones.Text = "";
        txtDecimoXIII.Text = "";
        txtDecimoXIV.Text = "";

        pnlDesCredito.Visible = false;
        #endregion

        if (txtUtilizFondOrg.Text != null) //Otros
        {
            txtUtilizaFondOtros.Visible = true;
            txtUtilizaFondOtros.Enabled = true;
        }
        else
        {
            txtUtilizaFondOtros.Text = "";
            txtUtilizaFondOtros.Visible = false;
            txtUtilizaFondOtros.Enabled = false;
        }

        if (txtUtilizFondOrg.Text == "17" || txtUtilizFondOrg.Text == "18")
        {
            pnlDesCredito.Visible = true;
        }

        #region LICITUD DE FONDOS MODIFICADOS
        if (txtUtilizFondOrg.Text == "19")//--GIRO DEL NEGOCIO, PROVEEDORES
            pnlGiroNegProv.Visible = true;

        if (txtUtilizFondOrg.Text == "20")//--PAGO EMPLEADOS
            pnlPagoEmpl.Visible = true;
        #endregion
    }

    protected void cmdImprimir_Click(object sender, EventArgs e)
    {
        ImprimirLicitud();
    }

    protected void cmdDigitalizar_Click(object sender, EventArgs e)
    {
        try
        {
            string sActiva = "", sElimina = "S";
            DataSet dsDocDigitalizado = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select count(*) numero_registros from imagenes.docu_imagenes im where CODIGO_OPCION ='C10_F_LICITUD_GENERAR' and  im.codigo_socio = " + txtCodigoSocio.Text + "and numero_operacion = " + lblSecuenciaLicitud.Text, out sError));

            if (Convert.ToInt16(dsDocDigitalizado.Tables[0].Rows[0]["numero_registros"].ToString()) > 1)
            {
                sActiva = "I";
            }
            else
            {
                sActiva = "A";
            }

            //sActiva = "A"; // I INACTIVA  A ACTIVA
            IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + CODIGO_OPCION + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + txtCodigoSocio.Text + "&NUMERO_OPERACION=" + lblSecuenciaLicitud.Text + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + "0" + "&ELIMINA=" + sElimina;
            ModalPopupExtender_DOCUFIN.Show();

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


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DIGITALIZAR LICITUD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DIGITALIZAR LICITUD");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnCargarDatos_Click(object sender, EventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        if (txtCiReaTrans.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Por favor ingresa la Identificacion de la Persona que realiza la transaccion");
            return;
        }
        DataSet dt1 = (new ClsLicitudFondos(objGen)).CargarP_DATOS_LICITUD_PERS_FIRMA(objUse.SCodigoEmp, txtCiReaTrans.Text, out sError);
        if (sError.Length == 0)
        {

            if (dt1.Tables[0].Rows.Count > 0)
            {

                txtNombReaTrans.Text = dt1.Tables[0].Rows[0]["NOMBRES"].ToString();
                txtReaTipoId.Text = dt1.Tables[0].Rows[0]["codigo_identificacion"].ToString();
                ddlTipoIdenReal.SelectedValue = dt1.Tables[0].Rows[0]["codigo_identificacion"].ToString();
                txtNombReaTrans.Enabled = false;
                txtReaTipoId.Enabled = false;
                ddlTipoIdenReal.Enabled = false;

                ImgFotoFirma.ImageUrl = "";
                ImgFotoSocio.ImageUrl = "";
                try
                {
                    string idArchivo = dt1.Tables[0].Rows[0]["FIRMA"].ToString();
                    string authToken = ((objUsario)Session["usuarios"]).AuthTokenMicros;
                    //byte[] imagen = clsApiDocumentologia.ObtenerArchivo(authToken, idArchivo);

                    //string base64String = Convert.ToBase64String(imagen, 0, imagen.Length);
                    //ImgFotoFirma.ImageUrl = "data:image/png;base64," + base64String;
                }
                catch (Exception ex)
                {
                    OKMessageBox1.ShowMessage("No existe la foto de la firma...");
                }

                try
                {
                    string idArchivo = dt1.Tables[0].Rows[0]["FOTO"].ToString();
                    string authToken = ((objUsario)Session["usuarios"]).AuthTokenMicros;
                    //byte[] imagen = clsApiDocumentologia.ObtenerArchivo(authToken, idArchivo);

                    //string base64String = Convert.ToBase64String(imagen, 0, imagen.Length);
                    //ImgFotoSocio.ImageUrl = "data:image/png;base64," + base64String;
                }
                catch (Exception ex)
                {
                    OKMessageBox1.ShowMessage("No existe la foto del socio...");
                }

                #region Imagenes Representante menor de edad
                ImgFirmaRep.ImageUrl = null;
                ImgFotoRep.ImageUrl = null;

                try
                {
                    string idArchivo = dt1.Tables[0].Rows[0]["firma_socio_rep"].ToString();
                    string authToken = ((objUsario)Session["usuarios"]).AuthTokenMicros;
                    //byte[] imagen = clsApiDocumentologia.ObtenerArchivo(authToken, idArchivo);

                    //string base64String = Convert.ToBase64String(imagen, 0, imagen.Length);
                    //ImgFirmaRep.ImageUrl = "data:image/png;base64," + base64String;
                }
                catch (Exception ex)
                {
                    //OKMessageBox2.ShowMessage("No existe la foto de la firma...");
                }

                try
                {
                    string idArchivo = dt1.Tables[0].Rows[0]["foto_socio_rep"].ToString();
                    string authToken = ((objUsario)Session["usuarios"]).AuthTokenMicros;
                    //byte[] imagen = clsApiDocumentologia.ObtenerArchivo(authToken, idArchivo);

                    //string base64String = Convert.ToBase64String(imagen, 0, imagen.Length);
                    //ImgFotoRep.ImageUrl = "data:image/png;base64," + base64String;
                }
                catch (Exception ex)
                {
                    //OKMessageBox2.ShowMessage("No existe la foto del socio...");
                }

                #endregion
            }
            else
            {
                txtNombReaTrans.Enabled = true;
                txtReaTipoId.Enabled = true;
                txtNombReaTrans.Text = "";
                txtReaTipoId.Text = "";
                ImgFotoFirma.ImageUrl = "";
                ImgFotoSocio.ImageUrl = "";
                ImgFirmaRep.ImageUrl = null;
                ImgFotoRep.ImageUrl = null;
                ddlTipoIdenReal.Enabled = true;
                OKMessageBox1.ShowMessage("No existe registro con la Identificacion " + txtCiReaTrans.Text);
            }
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSQUEDA POR CÉDULA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSQUEDA POR CÉDULA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlTipoIdenReal_TextChanged(object sender, EventArgs e)
    {
        txtReaTipoId.Text = ddlTipoIdenReal.SelectedValue.ToString();

    }

    protected void ddltipoidTitular_TextChanged(object sender, EventArgs e)
    {
        txtTipoIdTitular.Text = ddltipoidTitular.SelectedValue.ToString();
    }

    protected void ddltipoidApoderado_TextChanged(object sender, EventArgs e)
    {
        txtApoTipoId.Text = ddltipoidApoderado.SelectedValue.ToString();
    }

    public void _permisoBusquedaRol()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet dt_rol = (new ClsLicitudFondos((objGeneral)Session["servidor"]))._PermisosLicitudesUsuarios(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                         ((objUsario)Session["usuarios"]).SCodigoRol, out sPVError, out sError);
        if (sError.Length != 0)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS ROLES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS ROLES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
        if (dt_rol.Tables[0].Rows.Count > 0)
        {
            lblRolUsuario.Text = dt_rol.Tables[0].Rows[0]["ROL_LICITUD"].ToString();
        }
        else
        {
            lblRolUsuario.Text = "";
        }

    }

    protected void cmdModificar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta seguro de modificar el registro?");
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        try
        {
            if (lblCuenNumCuenta.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe Cuenta del socio");
                return;
            }

            if (((objUsario)Session["usuarios"]).SCodigoUser.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe Usuario que realiza la modificación");
                return;
            }

            if (((objUsario)Session["usuarios"]).SCodSuc.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe Sucursal que realiza la modificación ");
                return;
            }

            if (ddlOrigenFondos.SelectedValue == "0")
            {
                OKMessageBox1.ShowMessage("Debe seleccionar el Origen de los fondos ");
                return;
            }


            if (ddlOrigenFondos.SelectedValue == "22") // venta vehiculo
            {
                if (txtVplaca.Text.Trim().Length == 0 || txtVmarca.Text.Trim().Length == 0 || txtVmodelo.Text.Trim().Length == 0 || txtVanio.Text.Trim().Length == 0 || txtVcomprador.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Error: Todos los campos de Origen de Fondos son obligatorios" + ddlOrigenFondos.SelectedItem.Text);
                    return;
                }
            }
            if (ddlOrigenFondos.SelectedValue == "23") // venta inmuebles
            {
                if (txtVItipo.Text.Trim().Length == 0 || txtVIDueno.Text.Trim().Length == 0 || txtVIdireccion.Text.Trim().Length == 0 || txtVIComprador.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Error: Todos los campos de Origen de Fondos son obligatorios:" + ddlOrigenFondos.SelectedItem.Text);
                    return;
                }
            }

            if (ddlOrigenFondos.SelectedValue == "24") // giros remesas
            {
                if (txtGRremesedora.Text.Trim().Length == 0 || txtGRpais.Text.Trim().Length == 0 || txtGRnombreremitente.Text.Trim().Length == 0 || txtGRparentesco.Text.Trim().Length == 0 || txtGRmotivo.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Error: Todos los campos de Origen de Fondos son obligatorios:" + ddlOrigenFondos.SelectedItem.Text);
                    return;
                }

                string caracteres = "!\"·$%&/()=¿¡?'_:;,|@#€*+.";
                string palabra = txtGRmotivo.Text;
                int icontador = 0, icontador1 = 0;

                bool hayCoincidencias = (caracteres.Intersect(palabra).Count() > 0);
                if (hayCoincidencias)
                {
                    OKMessageBox1.ShowMessage("Error: Revisar la informacion ingresada, no puede colocar caracteres especiales");
                    return;
                }
                //icontador = palabra.ToUpper().IndexOf("DEPOSITO", 0);
                //icontador1 = palabra.ToUpper().IndexOf("DEPÓSITO", 0);

                //if (icontador >= 0 || icontador1 >= 0)
                //{
                //    OKMessageBox1.ShowMessage("Error: No puede colocar la palabra DEPÓSITO");
                //    return;
                //}

                txtGRmotivo.Text = txtGRmotivo.Text.Replace("  ", " ");

                if (txtGRmotivo.Text.Length < 15)
                {
                    OKMessageBox1.ShowMessage("Error: Registro minimo en Motivo es 15 caracteres.M.Giros");
                    return;
                }


            }

            if (ddlOrigenFondos.SelectedValue == "25") // liquidacion jubilacion
            {
                if (txtLLugarTrabajo.Text.Trim().Length == 0 || txtlugarahorros.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Error: Todos los campos de Origen de Fondos son obligatorios:" + ddlOrigenFondos.SelectedItem.Text);
                    return;
                }
                string caracteres = "!\"·$%&/()=¿¡?'_:;,|@#€*+.";
                string palabra = txtlugarahorros.Text;
                int icontador = 0, icontador1 = 0;

                bool hayCoincidencias = (caracteres.Intersect(palabra).Count() > 0);
                if (hayCoincidencias)
                {
                    OKMessageBox1.ShowMessage("Error: Revisar la informacion ingresada, no puede colocar caracteres especiales");
                    return;
                }
                //icontador = palabra.ToUpper().IndexOf("DEPOSITO", 0);
                //icontador1 = palabra.ToUpper().IndexOf("DEPÓSITO", 0);

                //if (icontador >= 0 || icontador1 >= 0)
                //{
                //    OKMessageBox1.ShowMessage("Error: No puede colocar la palabra DEPÓSITO");
                //    return;
                //}

                txtlugarahorros.Text = txtlugarahorros.Text.Replace("  ", " ");

                if (txtlugarahorros.Text.Length < 15)
                {
                    OKMessageBox1.ShowMessage("Error: Registro minimo en Motivo es 15 caracteres.M.Jubilacion");
                    return;
                }


            }
            if (ddlOrigenFondos.SelectedValue == "26") // herencia
            {
                if (txtHanteceor.Text.Trim().Length == 0 || txtparentesco.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Error: Todos los campos de Origen de Fondos son obligatorios:" + ddlOrigenFondos.SelectedItem.Text);
                    return;
                }
            }
            if (ddlOrigenFondos.SelectedValue == "27") // donaciones premios
            {
                if (txtPnombreotorgante.Text.Trim().Length == 0 || txtPmotivo.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Error: Todos los campos de Origen de Fondos son obligatorios:" + ddlOrigenFondos.SelectedItem.Text);
                    return;
                }

                string caracteres = "!\"·$%&/()=¿¡?'_:;,|@#€*+.";
                string palabra = txtPmotivo.Text;
                int icontador = 0, icontador1 = 0;

                bool hayCoincidencias = (caracteres.Intersect(palabra).Count() > 0);
                if (hayCoincidencias)
                {
                    OKMessageBox1.ShowMessage("Error: Revisar la informacion ingresada, no puede colocar caracteres especiales");
                    return;
                }
                //icontador = palabra.ToUpper().IndexOf("DEPOSITO", 0);
                //icontador1 = palabra.ToUpper().IndexOf("DEPÓSITO", 0);

                //if (icontador >= 0 || icontador1 >= 0)
                //{
                //    OKMessageBox1.ShowMessage("Error: No puede colocar la palabra DEPÓSITO");
                //    return;
                //}

                txtPmotivo.Text = txtPmotivo.Text.Replace("  ", " ");

                if (txtPmotivo.Text.Length < 15)
                {
                    OKMessageBox1.ShowMessage("Error: Registro minimo en Motivo es 15 caracteres.M.Donacion.");
                    return;
                }
            }

            if (ddlOrigenFondos.SelectedValue == "28") // deudas  txtDmotivo
            {
                if (txtDdeudor.Text.Trim().Length == 0 || txtDparentesco.Text.Trim().Length == 0 || txtDmotivo.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Error: Todos los campos de Origen de Fondos son obligatorios:" + ddlOrigenFondos.SelectedItem.Text);
                    return;
                }
                string caracteres = "!\"·$%&/()=¿¡?'_:;,|@#€*+.";
                string palabra = txtDmotivo.Text;
                int icontador = 0, icontador1 = 0;

                bool hayCoincidencias = (caracteres.Intersect(palabra).Count() > 0);
                if (hayCoincidencias)
                {
                    OKMessageBox1.ShowMessage("Error: Revisar la informacion ingresada, no puede colocar caracteres especiales");
                    return;
                }
                //icontador = palabra.ToUpper().IndexOf("DEPOSITO", 0);
                //icontador1 = palabra.ToUpper().IndexOf("DEPÓSITO", 0);

                //if (icontador >= 0 || icontador1 >= 0)
                //{
                //    OKMessageBox1.ShowMessage("Error: No puede colocar la palabra DEPÓSITO");
                //    return;
                //}

                txtPmotivo.Text = txtPmotivo.Text.Replace("  ", " ");

                if (txtDmotivo.Text.Length < 15)
                {
                    OKMessageBox1.ShowMessage("Error: Registro minimo en Motivo es 15 caracteres.M. Deudas");
                    return;
                }


            }

            if (ddlOrigenFondos.SelectedValue == "29") // otros
            {
                if (txtOMotivo.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Error: Todos los campos de Origen de Fondos son obligatorios:" + ddlOrigenFondos.SelectedItem.Text);
                    return;
                }
                if (txtOMotivo.Text.Length < 15)
                {
                    OKMessageBox1.ShowMessage("Error: Registro minimo en Motivo es 15 caracteres.M.Otros");
                    return;
                }
                //string caracteres = "!\"·$%&/()=¿¡?'_:;,|@#€*+.(?<!DEPOSITO)";
                string caracteres = "!\"·$%&/()=¿¡?'_:;,|@#€*+.";
                string palabra = txtOMotivo.Text;

                bool hayCoincidencias = (caracteres.Intersect(palabra).Count() > 0);
                if (hayCoincidencias)
                {
                    OKMessageBox1.ShowMessage("Error: Revisar la informacion ingresada, no puede colocar caracteres especiales. Otros");
                    return;
                }

                //int icontador = palabra.ToUpper().IndexOf("DEPOSITO", 0);
                //int icontador1 = palabra.ToUpper().IndexOf("DEPÓSITO", 0);

                //if (icontador >= 0 || icontador1 >= 0)
                //{
                //    OKMessageBox1.ShowMessage("Error: No puede colocar la palabra DEPÓSITO");
                //    return;
                //}
            }


            DataSet dtA = new DataSet();
            DataTable dt = new DataTable("DatosOrigen");
            dt.Columns.Add("Pv_VVplaca");
            dt.Columns.Add("Pv_VVmarca");
            dt.Columns.Add("Pv_VVmodelo");
            dt.Columns.Add("Pv_VVanio");
            dt.Columns.Add("Pv_VItipo");
            dt.Columns.Add("Pv_VIdireccion");
            dt.Columns.Add("Pv_VIduenio");
            dt.Columns.Add("Pv_Gremesadora");
            dt.Columns.Add("Pv_Gpais_proc");
            dt.Columns.Add("Pv_Gnombre_remi");
            dt.Columns.Add("Pv_Llugar_trabajo");
            dt.Columns.Add("Pv_Ltiempo_aho");
            dt.Columns.Add("Pv_Lubicacion_aho");
            dt.Columns.Add("Pv_Hantecesor");
            dt.Columns.Add("Pv_Potorgante");
            dt.Columns.Add("Pv_Ddeudor");

            dt.Columns.Add("Pv_COMPRADOR");
            dt.Columns.Add("Pv_PARENTESCO");
            dt.Columns.Add("Pv_MOTIVO");

            #region LICITUD DE FONDOS MODIFICADOS
            dt.Columns.Add("pv_actividad_eco_nego");
            dt.Columns.Add("pv_lugar_negocio");
            dt.Columns.Add("pv_periodo_venta");
            dt.Columns.Add("pv_ins_mant_inversion");
            dt.Columns.Add("pv_nombre_prestamista");
            #endregion


            DataRow dw = dt.NewRow();
            dw["Pv_VVplaca"] = txtVplaca.Text;
            dw["Pv_VVmarca"] = txtVmarca.Text;
            dw["Pv_VVmodelo"] = txtVmodelo.Text;
            dw["Pv_VVanio"] = txtVanio.Text;
            dw["Pv_VItipo"] = txtVItipo.Text;

            dw["Pv_VIdireccion"] = txtVIdireccion.Text;
            dw["Pv_VIduenio"] = txtVIDueno.Text;
            dw["Pv_Gremesadora"] = txtGRremesedora.Text;
            dw["Pv_Gpais_proc"] = txtGRpais.Text;
            dw["Pv_Gnombre_remi"] = txtGRnombreremitente.Text;

            #region LICITUD DE FONDOS MODIFICADOS
            dw["Pv_Llugar_trabajo"] = "";

            if (txtOrigFondos.Text == "25")
                dw["Pv_Llugar_trabajo"] = txtLLugarTrabajo.Text;

            if (txtOrigFondos.Text == "32")//--AHORRO DE TRABAJO
                dw["Pv_Llugar_trabajo"] = txtATLugTrabajo.Text;
            //--

            //--
            dw["Pv_Ltiempo_aho"] = "";

            if (txtOrigFondos.Text == "25")
                dw["Pv_Ltiempo_aho"] = txtLtiempo.Text;

            if (txtOrigFondos.Text == "32")//--AHORRO DE TRABAJO
                dw["Pv_Ltiempo_aho"] = txtATTiempoAhorro.Text;

            if (txtOrigFondos.Text == "33")//--POLIZA
                dw["Pv_Ltiempo_aho"] = txtPOTiempoAho.Text;
            //--

            //--
            dw["Pv_Lubicacion_aho"] = "";

            if (txtOrigFondos.Text == "25")
                dw["Pv_Lubicacion_aho"] = txtlugarahorros.Text;

            if (txtOrigFondos.Text == "32")//--AHORRO DE TRABAJO
                dw["Pv_Lubicacion_aho"] = txtATTeniaAhorros.Text;
            #endregion

            dw["Pv_Hantecesor"] = txtHanteceor.Text;
            dw["Pv_Potorgante"] = txtPnombreotorgante.Text;
            dw["Pv_Ddeudor"] = txtDdeudor.Text;

            #region LICITUD DE FONDOS MODIFICADOS
            dw["pv_actividad_eco_nego"] = txtINActEcoNego.Text;
            dw["pv_lugar_negocio"] = txtINLugNegocio.Text;
            dw["pv_periodo_venta"] = txtINPerVenCorrespondeDep.Text;
            dw["pv_ins_mant_inversion"] = txtPOInsFinanMantInver.Text;
            dw["pv_nombre_prestamista"] = txtPPNomPrestamista.Text;
            #endregion

            if ((txtOrigFondos.Text == "22") || (txtOrigFondos.Text == "23")) //Venta de vehiculos  Venta inmuebles
            {
                if (txtOrigFondos.Text == "22")
                {
                    dw["Pv_COMPRADOR"] = txtVcomprador.Text;
                }
                if (txtOrigFondos.Text == "23") //Venta inmuebles
                {
                    dw["Pv_COMPRADOR"] = txtVIComprador.Text;
                }
            }
            if ((txtOrigFondos.Text == "24") || (txtOrigFondos.Text == "26") || (txtOrigFondos.Text == "28") || (txtOrigFondos.Text == "34")) //giro remesa   Herencia   deudas
            {
                if (txtOrigFondos.Text == "24")
                {
                    dw["Pv_PARENTESCO"] = txtGRparentesco.Text;
                }
                if (txtOrigFondos.Text == "26")
                {
                    dw["Pv_PARENTESCO"] = txtparentesco.Text;
                }
                if (txtOrigFondos.Text == "28")
                {
                    dw["Pv_PARENTESCO"] = txtDparentesco.Text;
                }

                #region LICITUD DE FONDOS MODIFICADOS
                if (txtOrigFondos.Text == "34")
                {
                    dw["Pv_PARENTESCO"] = txtPPParentescoRela.Text;
                }
                #endregion
            }
            if ((txtOrigFondos.Text == "24") || (txtOrigFondos.Text == "27") || (txtOrigFondos.Text == "28") || (txtOrigFondos.Text == "29") || (txtOrigFondos.Text == "30") || (txtOrigFondos.Text == "31")) //giros premios  deudas  otros
            {
                if (txtOrigFondos.Text == "24")
                {
                    dw["Pv_MOTIVO"] = txtGRmotivo.Text;
                }
                if (txtOrigFondos.Text == "27")
                {
                    dw["Pv_MOTIVO"] = txtPmotivo.Text;
                }
                if (txtOrigFondos.Text == "28")
                {
                    dw["Pv_MOTIVO"] = txtDmotivo.Text;
                }
                if (txtOrigFondos.Text == "29")
                {
                    dw["Pv_MOTIVO"] = txtOMotivo.Text;
                }
                if (txtOrigFondos.Text == "30")
                {
                    dw["Pv_MOTIVO"] = txtOCredito.Text;
                }

                #region LICITUD DE FONDOS MODIFICADOS
                if (txtOrigFondos.Text == "31")
                {
                    dw["Pv_MOTIVO"] = txtINDetProdVente.Text;
                }
                #endregion
            }

            dt.Rows.Add(dw);

            dtA.Tables.Add(dt);


            if ((new ClsLicitudFondos((objGeneral)Session["servidor"])).ModificarLicitudes(lblSecuenciaLicitud.Text.Length == 0 ? txtsecuencia.Text : lblSecuenciaLicitud.Text, lblCuenNumCuenta.Text, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                      ((objUsario)Session["usuarios"]).SCodSuc, ddlOrigenFondos.SelectedValue, dtA, out sPVError, out sError))
            {

                if (sPVError.Trim().Length > 0 || sError.Trim().Length > 0)
                    OKMessageBox1.ShowMessage("BBDD:" + sPVError + "Error: " + sError + "No se puede Modificar Registro..");
                else
                {
                    OKMessageBox1.ShowMessage("Se Modifico Exitosamente");
                    cmdGuardaLicitud.Enabled = false;
                    cmdImprimir.Visible = true;

                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError);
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
            OKMessageBox1.ShowMessage("" + ex.Message + " ERROR: " + sError + " MENSAJE BD : " + sPVError + "Linea" + linea + " - Cuenta:" + lblCuenNumCuenta.Text + "-Socio:" + txtCodigoSocio.Text +
                "-Moneda:" + lblCodMoneda.Text + "-Usuario:" + ((objUsario)Session["usuarios"]).SCodigoUser + " -Sucursal:" + ((objUsario)Session["usuarios"]).SCodSuc +
                "-Utilizado:" + ddlUtilizaFondos.SelectedValue + "Origen:" + ddlOrigenFondos.SelectedValue);


        }


    }

    #region LICITUD DE FONDOS MODIFICADOS
    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        pnlVvehiculo.Visible = false;
        pnlVentaInmuebles.Visible = false;
        pnlGiroRemesa.Visible = false;
        pnlLiquidacion.Visible = false;
        pnlHerencia.Visible = false;
        pnlPremio.Visible = false;
        pnlDeudas.Visible = false;
        pnlOtros.Visible = true;
        pnlCredito.Visible = false;
    }

    void omb_NO2ButtonPressed(object sender, EventArgs args)
    {
        ddlOrigenFondos.SelectedIndex = 0;
        ddlOrigenFondos_SelectedIndexChanged(null, null);
    }

    protected void rblSocMantMismoIngre_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtNuevoIngresoSocio.Text = "";

        if (rblSocMantMismoIngre.SelectedValue == "S")
            txtNuevoIngresoSocio.Visible = true;
        else
            txtNuevoIngresoSocio.Visible = false;
    }
    #endregion
}