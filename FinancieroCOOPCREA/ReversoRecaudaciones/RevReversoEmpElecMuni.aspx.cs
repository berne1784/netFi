using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosEMOV;
using CapaWebService;
using CapaDeDatosReversoInstituciones;
using CapaDeDatosEmpElecAzogues;
using CapaDeValidacion;

public partial class ReversoRecaudaciones_RevReversoEmpElecMuni : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    string sUser, sPassword;
    const string SCODIGOIP = "6";
    const string CODIGO_OPCION = "SRP_REV_RECAU_INS";
    clsUserPassword UsPass = new clsUserPassword();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_OkButtonPressed);

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            ddlInstituciones_SelectedIndexChanged(null, null);

            if (((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "ASIS_OPE" &&
                ((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "SUP_OPERA" &&
                ((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "JEF_AGEN" &&
                ((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "SUP_VENT")
            {
                OKMessageBox2.ShowMessage("Estimado usuario no tiene permisos para esta opción." + ((objUsario)Session["usuarios"]).SCodigoRol);
                return;
            }

            CargarDatosIntPub(out sMensajeError, out sEtiqueta);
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

            DatosEmpresaElectrica(out sMensajeError, out sEtiqueta);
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

            _ListaSucursales(out sMensajeError, out sEtiqueta);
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

            //btnAnularPago.Visible = false;
            divSucursalesEMPELEC.Visible = false;
            divSucursalesMUNIPUC.Visible = false;
            divSucursalesMUNIMAC.Visible = false;
            divSucursalesEmpElecAzo.Visible = false;

            divTipoBusquedaEMPELEC.Visible = false;
            divTipoBusquedaMUNIPUC.Visible = false;
            divTipoBusquedaMUNIMAC.Visible = false;
            divTipoBusquedaEMPELECAZO.Visible = false;


            //--SUP_OPERA: Supervisor de Operaciones
            //--ASIS_OPE: Asistente de operaciones
            //--JA JEFEAG JEF_AGEN: Jefe de Agencia
            //--SUP_VENT Supervisor de Ventanilla

            if (((objUsario)Session["usuarios"]).SCodigoRol == "SUP_OPERA" ||
                ((objUsario)Session["usuarios"]).SCodigoRol == "JEF_AGEN" ||
                ((objUsario)Session["usuarios"]).SCodigoRol == "SUP_VENT")
            {
                //btnAnularPago.Visible = true;

                ddlSucursalesEMPELEC.SelectedValue = ((objUsario)Session["usuarios"]).SCodSuc;
                ddlSucursalesEMPELEC_SelectedIndexChanged(null, null);

                ddlSucursalesMUNIPUC.SelectedValue = ((objUsario)Session["usuarios"]).SCodSuc;
                ddlSucursalesMUNIPUC_SelectedIndexChanged(null, null);

                ddlSucursalesMUNIMAC.SelectedValue = ((objUsario)Session["usuarios"]).SCodSuc;
                ddlSucursalesMUNIMAC_SelectedIndexChanged(null, null);

                ddlSucursalesEmpElecAzo.SelectedValue = ((objUsario)Session["usuarios"]).SCodSuc;
                ddlSucursalesEmpElecAzo_SelectedIndexChanged(null, null);
            }

            if (((objUsario)Session["usuarios"]).SCodigoRol == "ASIS_OPE")
            {
                divTipoBusquedaEMPELEC.Visible = true;
                divTipoBusquedaMUNIPUC.Visible = true;
                divTipoBusquedaMUNIMAC.Visible = true;
                divTipoBusquedaEMPELECAZO.Visible = true;
                //btnAnularPago.Visible = true;
                divSucursalesEMPELEC.Visible = true;
                divSucursalesMUNIPUC.Visible = true;
                divSucursalesMUNIMAC.Visible = true;
                divSucursalesEmpElecAzo.Visible = true;

                rblTipoBusquedaEMPELEC_SelectedIndexChanged(null, null);
                rblTipoBusquedaMUNIPUC_SelectedIndexChanged(null, null);
                rblTipoBusquedaMUNIMAC_SelectedIndexChanged(null, null);
                rblTipoBusquedaEmpElecAzo_SelectedIndexChanged(null, null);
            }
        }
    }

    private void _ListaSucursales(out string sMensajeError, out string sEtiqueta)
    {
        string sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsAccesos((objGeneral)Session["servidor"])).CargarDatosSucursal(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlSucursalesEMPELEC.DataTextField = "descripcion";
                ddlSucursalesEMPELEC.DataValueField = "codigo_sucursal";
                ddlSucursalesEMPELEC.DataSource = dt.Tables[0];
                ddlSucursalesEMPELEC.DataBind();
                ddlSucursalesEMPELEC_SelectedIndexChanged(null, null);

                ddlSucursalesMUNIPUC.DataTextField = "descripcion";
                ddlSucursalesMUNIPUC.DataValueField = "codigo_sucursal";
                ddlSucursalesMUNIPUC.DataSource = dt.Tables[0];
                ddlSucursalesMUNIPUC.DataBind();
                ddlSucursalesMUNIPUC_SelectedIndexChanged(null, null);

                ddlSucursalesMUNIMAC.DataTextField = "descripcion";
                ddlSucursalesMUNIMAC.DataValueField = "codigo_sucursal";
                ddlSucursalesMUNIMAC.DataSource = dt.Tables[0];
                ddlSucursalesMUNIMAC.DataBind();
                ddlSucursalesMUNIMAC_SelectedIndexChanged(null, null);

                ddlSucursalesEmpElecAzo.DataTextField = "descripcion";
                ddlSucursalesEmpElecAzo.DataValueField = "codigo_sucursal";
                ddlSucursalesEmpElecAzo.DataSource = dt.Tables[0];
                ddlSucursalesEmpElecAzo.DataBind();
                ddlSucursalesEmpElecAzo_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : SUCURSALES";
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

            sEtiqueta = "Exception : SUCURSALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void _ListaUsuarios(string sCodigoSucursal, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = ((new clsProcedimientosEMOV((objGeneral)Session["servidor"])).ListaUsuarios(((objUsario)Session["usuarios"]).SCodAge, sCodigoSucursal, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoRol, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlUsuariosAgenciasEMPELEC.DataValueField = "CODIGO_USUARIO";
                    ddlUsuariosAgenciasEMPELEC.DataTextField = "NOMBRES";

                    ddlUsuariosAgenciasEMPELEC.DataSource = ds.Tables[0];
                    ddlUsuariosAgenciasEMPELEC.DataBind();

                    ddlUsuariosAgenciasEMPELEC_SelectedIndexChanged(null, null);

                    //--MUNICIPIO DE PUCARA
                    ddlUsuariosAgenciasMUNIPUC.DataValueField = "CODIGO_USUARIO";
                    ddlUsuariosAgenciasMUNIPUC.DataTextField = "NOMBRES";

                    ddlUsuariosAgenciasMUNIPUC.DataSource = ds.Tables[0];
                    ddlUsuariosAgenciasMUNIPUC.DataBind();

                    ddlUsuariosAgenciasMUNIPUC_SelectedIndexChanged(null, null);

                    //--MUNICIPIO DE MACAS
                    ddlUsuariosAgenciasMUNIMAC.DataValueField = "CODIGO_USUARIO";
                    ddlUsuariosAgenciasMUNIMAC.DataTextField = "NOMBRES";

                    ddlUsuariosAgenciasMUNIMAC.DataSource = ds.Tables[0];
                    ddlUsuariosAgenciasMUNIMAC.DataBind();

                    ddlUsuariosAgenciasMUNIMAC_SelectedIndexChanged(null, null);

                    //--EMPRESA EECTRICA AZOGUES
                    ddlUsuariosAgenciasEmpElecAzo.DataValueField = "CODIGO_USUARIO";
                    ddlUsuariosAgenciasEmpElecAzo.DataTextField = "NOMBRES";

                    ddlUsuariosAgenciasEmpElecAzo.DataSource = ds.Tables[0];
                    ddlUsuariosAgenciasEmpElecAzo.DataBind();

                    ddlUsuariosAgenciasEmpElecAzo_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA USUARIOS";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA USUARIOS";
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

            sEtiqueta = "Exception : LISTA USUARIOS";
            sMensajeError = "Ha ocurrido un error al momento de obtener los usuarios." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    #region EMPRESA ELECTRICA
    void omb_OkButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/Default2.aspx");
    }

    private void DatosEmpresaElectrica(out string sMensajeError, out string sEtiqueta)
    {
        string sError;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = ((new clsCoopFunciones(objGen)).CargarDatosSql("SELECT * FROM CAPTA_SRP_DATOS_EMP_ELEC", out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    lblCodCaja.Text = ds.Tables[0].Rows[0]["CODIGO_CAJA"].ToString();
                    lblCodEmpresa.Text = ds.Tables[0].Rows[0]["CODIGO_EMP_ELEC"].ToString();
                    lblCodOifIntCodCajaInt.Text = ds.Tables[0].Rows[0]["COD_OFI_INT_CAJA_INT"].ToString();
                    lblNumGruSec.Text = ds.Tables[0].Rows[0]["NUM_SECUENCIAL"].ToString();
                    lblPid.Text = ds.Tables[0].Rows[0]["PID"].ToString();
                    lblCodPais.Text = ds.Tables[0].Rows[0]["CODIGO_PAIS"].ToString();

                    if (ds.Tables[0].Rows[0]["PORCENTAJE_PAGO"].ToString().Length != 0 && ds.Tables[0].Rows[0]["TIPO_PAGO"].ToString().Length != 0)
                    {
                        lblPorcetejePago.Text = ds.Tables[0].Rows[0]["PORCENTAJE_PAGO"].ToString();
                        lblTipoPago.Text = ds.Tables[0].Rows[0]["TIPO_PAGO"].ToString();
                    }
                    else
                    {
                        sEtiqueta = "MENSAJE";
                        sMensajeError = "Tiene que completar la información de la parametrización. Por favor informar a sistemas...";
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE";
                    sMensajeError = "Tiene que Ingresar la Informacion Requerida en la Tabla CAPTA_SRP_DATOS_EMP_ELEC";
                }
            }
            else
            {
                sEtiqueta = "ERROR : CARGAR DATOS EMPRESA ELECTRICA";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : CARGAR DATOS EMPRESA ELECTRICA";
            sMensajeError = "" + ex;
        }
    }

    private void CargarDatosIntPub(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            string sError, PV_Error;

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = (new clsCoopFunciones(objGen)).DatosIP("1", out PV_Error, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    lblNumCuentaIP.Text = ds.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString();
                    lblCodProIP.Text = ds.Tables[0].Rows[0]["CODIGO_PRODUCTO_I"].ToString();
                    lblCodTransaIP.Text = ds.Tables[0].Rows[0]["CODIGO_TRANSACCION_I"].ToString();
                    lblCodConceptoIP.Text = ds.Tables[0].Rows[0]["CODIGO_CONCEPTO_I"].ToString();

                    lblCodConcepIngreIP.Text = ds.Tables[0].Rows[0]["CODIGO_CONCEPTO_INGRESO"].ToString();

                    lblCodProRevIP.Text = ds.Tables[0].Rows[0]["CODIGO_PROD_REVERSO"].ToString();
                    lblCodTransaRevIP.Text = ds.Tables[0].Rows[0]["CODIGO_TRANSA_REVERSO"].ToString();
                    lblCodConcepRevIP.Text = ds.Tables[0].Rows[0]["CODIGO_CONCEPTO_REVERSO"].ToString();
                    lblID.Text = ds.Tables[0].Rows[0]["IDENTIFICACION"].ToString();

                    lblCodProdRevComi.Text = ds.Tables[0].Rows[0]["CODIGO_PROD_REVERSO_COM"].ToString();
                    lblCodTransaReverComi.Text = ds.Tables[0].Rows[0]["CODIGO_TRANSA_REVERSO_COM"].ToString();
                    lblCodConcepReverComi.Text = ds.Tables[0].Rows[0]["CODIGO_CONCEP_REVERSO_COM"].ToString();

                    lblValorPor.Text = ds.Tables[0].Rows[0]["VALOR_RUBRO"].ToString();
                    lblAuxValorComision.Text = ds.Tables[0].Rows[0]["VALOR_RUBRO"].ToString();
                    lblTipValPor.Text = ds.Tables[0].Rows[0]["VALOR_PORC_RUBRO"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE";
                    sMensajeError = "No Existe Configurado la Información de la Institucion Publica en la Tabla CAPTA_SRP_CUENTAS...";
                }
            }
            else
            {
                sEtiqueta = "ERROR : CARGAR DATOS INS. PUBLICA";
                sMensajeError = sError;
            }

        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : CARGAR DATOS INS. PUBLICA";
            sMensajeError = "" + ex;
        }
    }

    private void ListaTransaEmpElec(string sCodigoUsuario, string sCodigoSucursal, string sTipoBusqueda, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            string sError, sPvError;
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = (new clsReversoInstituciones(objGen)).ListaTransaEmpElec(sCodigoUsuario, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                  sCodigoSucursal, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                  ((objUsario)Session["usuarios"]).SCodigoRol, sTipoBusqueda, out sPvError, out sError);
            if (sError.Length == 0)
            {
                if (sPvError.Length == 0)
                {
                    grdTransaccionesEMPELEC.DataSource = ds.Tables[0];
                    grdTransaccionesEMPELEC.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA TRANSACCIONES";
                    sMensajeError = sPvError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR TRANSACCIONES";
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

            sEtiqueta = "Exception : LISTAR TRANSACCIONES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    public void RecuperaDatos(string sCodMovi)
    {
        string PV_Error, sError;
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet ds = (new clsCoopFunciones(objGen)).BuscaDatosTransa(sCodMovi, out PV_Error, out sError);
        if (sError.Length == 0)
        {
            if (PV_Error.Length == 0)
            {
                lblNombre.Text = ds.Tables[0].Rows[0]["REFERENCIA_TEXTO_RECAUDACION"].ToString();
                lblNumContrato.Text = ds.Tables[0].Rows[0]["CODIGO_CONTRATO"].ToString();
                lblMonTotPartAbiertas.Text = ds.Tables[0].Rows[0]["VALOR_RECAUDACION"].ToString();
                //lblMontoPagaIP.Text = ds.Tables[0].Rows[0]["VALOR_RECAUDACION"].ToString();
                lblTotPagar.Text = Convert.ToDecimal(Convert.ToDecimal(lblMonTotPartAbiertas.Text) + Convert.ToDecimal(lblValorPor.Text)).ToString("#####0.00");

                //*****DATOS DE BENEFICIARIO*****
                ddlTipoIdentificacion.SelectedValue = ds.Tables[0].Rows[0]["TIPO_IDENTIFICACION"].ToString();
                txtcedulaSocio.Text = ds.Tables[0].Rows[0]["ID_BENEFICIARIO"].ToString();
                txtNomBeneficiario.Text = ds.Tables[0].Rows[0]["NOMBRES_BENEFICIARIO"].ToString();
                txtCodSocioBene.Text = ds.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString();
                ddlSocio.SelectedValue = ds.Tables[0].Rows[0]["SOCIO"].ToString();
                txtTelefonoSocio.Text = ds.Tables[0].Rows[0]["TELEFONO_BENEFICIARIO"].ToString();
                txtEmailBeneficiario.Text = ds.Tables[0].Rows[0]["EMAIL_BENEFICIARIO"].ToString();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : RECUPERA DATOS", PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : RECUPERA DATOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RECUPERA DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RECUPERA DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    private void GuardaAuditoria(string sCodigoSocio, string sPlataforma, string sCodigoMovimiento, string sCodigoMoviOT,
                                string sCodigoMoviNC, string sCodigoIP, string sCodigoContrato, string sValor, string sComision, string sTipoTrama,
                                string sTipo, string sIden, string sNumero, string sMensaje, string sLogNO, string sLogMsgNO, string sMensajeV1,
                                string sMensajeV2, string sMensajeV3, string sMensajeV4, string sParametro, string sROW, string sField, string sSistema,
                                string sTipoError, string sPCError, out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error, sError1;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            if ((new clsReversoInstituciones(objGen)).GuardarAudiTramas(sCodigoSocio, sPlataforma, sCodigoMovimiento, sCodigoMoviOT,
                                                                 sCodigoMoviNC, sCodigoIP, sCodigoContrato, sValor, sComision, sTipoTrama,
                                                                 sTipo, sIden, sNumero, sMensaje, sLogNO, sLogMsgNO, sMensajeV1,
                                                                 sMensajeV2, sMensajeV3, sMensajeV4, sParametro, sROW, sField, sSistema,
                                                                 ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodAge,
                                                                 ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                 ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                 sTipoError, sPCError, out sPV_Error, out sError1))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR AUDITORIA";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR AUDITORIA";
                sMensajeError = sError1;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : GUARDAR AUDITORIA";
            sMensajeError = "" + ex;
        }
    }

    protected void rblTipoBusquedaEMPELEC_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlSucursalesEMPELEC.Enabled = false;
        ddlUsuariosAgenciasEMPELEC.Enabled = false;

        if (rblTipoBusquedaEMPELEC.SelectedValue == "S")
        {
            ddlSucursalesEMPELEC.Enabled = true;
        }

        if (rblTipoBusquedaEMPELEC.SelectedValue == "U")
        {
            ddlSucursalesEMPELEC.Enabled = true;
            ddlUsuariosAgenciasEMPELEC.Enabled = true;
        }
    }

    protected void ddlSucursalesEMPELEC_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        txtCodigoSucursalEMPELEC.Text = ddlSucursalesEMPELEC.SelectedValue;

        _ListaUsuarios(ddlSucursalesEMPELEC.SelectedValue, out sMensajeError, out sEtiqueta);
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

    protected void btnConsultarEMPELEC_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        ListaTransaEmpElec(ddlUsuariosAgenciasEMPELEC.SelectedValue, ddlSucursalesEMPELEC.SelectedValue, rblTipoBusquedaEMPELEC.SelectedValue, out sMensajeError, out sEtiqueta);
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

    protected void ddlUsuariosAgenciasEMPELEC_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoUsuarioAgenciaEMPELEC.Text = ddlUsuariosAgenciasEMPELEC.SelectedValue;
    }

    protected void grdTransaccionesEMPELEC_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ver_pago")
        {
            lblMensajeEMPELEC.Text = null;

            try
            {
                for (int i = 0; i < grdTransaccionesEMPELEC.Rows.Count; i++)
                    grdTransaccionesEMPELEC.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdTransaccionesEMPELEC.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                string sIdTransaccionIP, sEfecCheque;
                Decimal sMonto = 0;

                txtCuentaContrato.Text = ((Label)grdTransaccionesEMPELEC.Rows[rowNum].FindControl("lblCodContratoGRDTRANSAANULA")).Text;
                sIdTransaccionIP = ((Label)grdTransaccionesEMPELEC.Rows[rowNum].FindControl("lblCodTransaIPGRDTRANSAANULA")).Text;
                sEfecCheque = ((Label)grdTransaccionesEMPELEC.Rows[rowNum].FindControl("lblFormaPagoGRDTRANSAANULA")).Text;
                lblCodMovimiento.Text = ((Label)grdTransaccionesEMPELEC.Rows[rowNum].FindControl("lblCodMoviTransaGRDTRANSAANULA")).Text;

                lblNumTransa.Text = ((Label)grdTransaccionesEMPELEC.Rows[rowNum].FindControl("lblCodTransaIPGRDTRANSAANULA")).Text;

                txtcedulaSocio.Text = ((Label)grdTransaccionesEMPELEC.Rows[rowNum].FindControl("lblIdBeneficiarioGRDTRANSAANULA")).Text;
                txtNomBeneficiario.Text = ((Label)grdTransaccionesEMPELEC.Rows[rowNum].FindControl("lblNomBeneficiarioGRDTRANSAANULA")).Text;
                txtCodSocioBene.Text = ((Label)grdTransaccionesEMPELEC.Rows[rowNum].FindControl("lblCodSocioBeneGRDTRANSAANULA")).Text;
                ddlSocio.SelectedValue = ((Label)grdTransaccionesEMPELEC.Rows[rowNum].FindControl("lblSocioBeneGRDTRANSAANULA")).Text;
                txtTelefonoSocio.Text = ((Label)grdTransaccionesEMPELEC.Rows[rowNum].FindControl("lblTelefonoBeneGRDTRANSAANULA")).Text;
                txtEmailBeneficiario.Text = ((Label)grdTransaccionesEMPELEC.Rows[rowNum].FindControl("lblEmailBeneGRDTRANSAANULA")).Text;

                lblCodTransaOTComi.Text = ((Label)grdTransaccionesEMPELEC.Rows[rowNum].FindControl("lblCodTransaOTComiGRDTRANSAANULA")).Text;

                lblValorPor.Text = ((Label)grdTransaccionesEMPELEC.Rows[rowNum].FindControl("lblValorComisionGRDTRANSAANULA")).Text;

                lblCodigoUsuairoAnulaEMPELEC.Text = ((Label)grdTransaccionesEMPELEC.Rows[rowNum].FindControl("lblCodUsuarioGRDTRANSAANULA")).Text;
                lblCodigoSucursaAnulaEMPELEC.Text = ((Label)grdTransaccionesEMPELEC.Rows[rowNum].FindControl("lblCodSucursalGRDTRANSAANULA")).Text;
                lblCodigoAgenciaANulaEMPELEC.Text = ((Label)grdTransaccionesEMPELEC.Rows[rowNum].FindControl("lblCodAgenciaGRDTRANSAANULA")).Text;

                if (sEfecCheque == "EFECTIVO")
                {
                    txtMontoPagar.Text = ((Label)grdTransaccionesEMPELEC.Rows[rowNum].FindControl("lblValorGRDTRANSAANULA")).Text;
                    sMonto = Convert.ToDecimal(((Label)grdTransaccionesEMPELEC.Rows[rowNum].FindControl("lblValorGRDTRANSAANULA")).Text) - (Convert.ToDecimal(lblValorPor.Text));

                    lblMonTotPartAbiertas.Text = Convert.ToDecimal(sMonto).ToString("#####0.00");
                }
                else
                {
                    txtMontoPagar.Text = ((Label)grdTransaccionesEMPELEC.Rows[rowNum].FindControl("lblValorGRDTRANSAANULA")).Text;
                    sMonto = Convert.ToDecimal(((Label)grdTransaccionesEMPELEC.Rows[rowNum].FindControl("lblValorGRDTRANSAANULA")).Text) - (Convert.ToDecimal(lblValorPor.Text));
                    lblMonTotPartAbiertas.Text = Convert.ToDecimal(sMonto).ToString("#####0.00");

                    txtObsPagoEfec.Text = null;
                }

                string[] IDTransaIP = new string[3];

                char[] delimiterChars = { '-' };
                string[] words = sIdTransaccionIP.Split(delimiterChars);

                txtPid.Text = words[0];
                txtOffiIntTransaCajInt.Text = words[1];
                txtIDFechaTransa.Text = words[2];
                txtNumPagoTransa.Text = words[3];

                RecuperaDatos(((Label)grdTransaccionesEMPELEC.Rows[rowNum].FindControl("lblCodMoviTransaGRDTRANSAANULA")).Text);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR ANULAR PAGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR ANULAR PAGO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            ModalPopupExtender1.Show();
        }
    }

    protected void btnAnulaEMPELEC_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta, sDevNumeTransaccionAUDi = "", sDevNumeTransaccionOTAUDi = "", TransaIdenEMPAUDi = "", sMontoPAUDi = "", sMontoEfecOTAUDi = "",
       TipoAUDi = "", IdentAUDi = "", NumeroAUDi = "", MensajeAUDi = "", Logo_noAUDi = "", Log_msg_noAUDi = "", Message_v1AUDi = "", Message_v2AUDi = "",
       Message_v3AUDI = "", Message_v4AUDi = "", ParametroAUDi = "", sROWAUDi = "", FieldAUDi = "", SistemaAUDi = "",
       sDevConcep, sPVError="", sError="", sDevFecha, sDevNumeTransaccion, Tipo, Ident, Numero,
       Mensaje, Logo_no, Log_msg_no, Message_v1, Message_v2, Message_v3, Message_v4, Parametro, sROW, Field, Sistema;

        try
        {
            if (txtPid.Text.Length == 0 || txtOffiIntTransaCajInt.Text.Length == 0 || txtIDFechaTransa.Text.Length == 0 || txtNumPagoTransa.Text.Length == 0)
            {
                lblMensajeEMPELEC.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajeEMPELEC.Text = "No existe el numero de pago. Verifique la información";
                ModalPopupExtender1.Show();
                return;
            }

            UsPass.UsuarioContaseña(out sUser, out sPassword);
            if (sUser.Length == 0 || sPassword.Length == 0)
            {
                lblMensajeEMPELEC.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajeEMPELEC.Text = "No existe las credenciales. Verifique la información";
                ModalPopupExtender1.Show();
                return;
            }

            if (lblNumCuentaIP.Text.Length == 0 || lblID.Text.Length == 0)
            {
                lblMensajeEMPELEC.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajeEMPELEC.Text = "Los datos de institución no esta completos.";
                ModalPopupExtender1.Show();
                return;
            }

            if (lblCodProRevIP.Text.Length == 0 || lblCodTransaRevIP.Text.Length == 0 || lblCodConcepRevIP.Text.Length == 0)
            {
                lblMensajeEMPELEC.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajeEMPELEC.Text = "No se puede realizar la anulación debido a que no existe el código de Transacción y Concepto.";
                ModalPopupExtender1.Show();
                return;
            }

            if (lblCodMovimiento.Text.Length == 0 || lblCodTransaOTComi.Text.Length == 0)
            {
                lblMensajeEMPELEC.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajeEMPELEC.Text = "No existe los códigos de movimiento para la anulación.";
                ModalPopupExtender1.Show();
                return;
            }

            if (lblCodigoUsuairoAnulaEMPELEC.Text.Length == 0 || lblCodigoSucursaAnulaEMPELEC.Text.Length == 0 || lblCodigoAgenciaANulaEMPELEC.Text.Length == 0)
            {
                lblMensajeEMPELEC.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajeEMPELEC.Text = "No existe información del usuario que realizo la transacción.";
                ModalPopupExtender1.Show();
                return;
            }

            if (lblNumTransa.Text.Length == 0)
            {
                lblMensajeEMPELEC.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajeEMPELEC.Text = "No existe el número de pago de la empresa eléctrica.";
                ModalPopupExtender1.Show();
                return;
            }

            if (txtObsPagoEfec.Text.Length < 5)
            {
                lblMensajeEMPELEC.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajeEMPELEC.Text = "Tiene que ingresar las observaciones.";
                ModalPopupExtender1.Show();
                return;
            }

            GuardaAuditoria("0", "V", "0", "0", "0", lblNumTransa.Text, txtCuentaContrato.Text, lblMonTotPartAbiertas.Text, lblValorPor.Text,
                            "SA", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", out sMensajeError, out sEtiqueta);

            if ((new clsReversoInstituciones((objGeneral)Session["servidor"])).AnularRecaudacion(((objUsario)Session["usuarios"]).SCodigoEmp, "1", "1", ((objUsario)Session["usuarios"]).SCodSuc,
                                                                        ((objUsario)Session["usuarios"]).SCodAge, lblCodProRevIP.Text, lblCodTransaRevIP.Text, lblCodConcepRevIP.Text,
                                                                        "", lblNumCuentaIP.Text, lblID.Text, txtNumPagoTransa.Text,
                                                                        lblMonTotPartAbiertas.Text, "0", txtObsPagoEfec.Text, ((objUsario)Session["usuarios"]).SNombreMaquina, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                        null, "0", "N", "0", "0",
                                                                        "0", out sDevNumeTransaccion,

                                                                        //*******************PARAMETROS PARA EL INGRESO DEL SRP**************************************
                                                                        "ELIMINAR", lblNumContrato.Text, "1", lblNumTransa.Text,
                                                                        "E", lblCodMovimiento.Text, txtCodSocioBene.Text,
                                                                        //******************************************************************************************


                                                                        //**********************PARAMETROS PARA EL INGRESO DE PAGO EN EFECTIVO EN LA EMPRESA ELECTRICA***************************
                                                                        sUser, sPassword, ((objUsario)Session["usuarios"]).SNomEmp, System.DateTime.Now, lblCodCaja.Text,
                                                                        lblCodEmpresa.Text, lblNumTransa.Text,
                                                                        out Tipo, out Ident, out Numero, out Mensaje, out Logo_no,
                                                                        out Log_msg_no, out Message_v1, out Message_v2, out Message_v3, out Message_v4,
                                                                        out Parametro, out sROW, out Field, out Sistema,
                                                                        //******************************************************************************************

                                                                        //**************PARAMENTROS PAR ELIMINAR Y ANULAR LA TRNASACCION***********************************
                                                                        lblCodTransaOTComi.Text,
                                                                        //*************************************************************************************************

                                                                        //***************************PARAMETROS PARA LA PERSONA QUE REALIZA LA TRANSACCION******************
                                                                        null, "0", txtNomBeneficiario.Text.Length == 0 ? "." : txtNomBeneficiario.Text, txtcedulaSocio.Text.Length == 0 ? "." : txtcedulaSocio.Text,

                                                                        //---PARAMETROS DE ANULACION--
                                                                        lblMonTotPartAbiertas.Text, lblValorPor.Text, lblTotPagar.Text, lblCodigoUsuairoAnulaEMPELEC.Text, lblCodigoSucursaAnulaEMPELEC.Text, lblCodigoAgenciaANulaEMPELEC.Text,

                                                                        out sPVError, out sDevFecha, out sDevConcep, out sError))
            {
                sDevNumeTransaccionAUDi = sDevNumeTransaccion;
                sDevNumeTransaccionOTAUDi = "0";
                TransaIdenEMPAUDi = lblNumTransa.Text;
                sMontoPAUDi = lblMonTotPartAbiertas.Text;
                sMontoEfecOTAUDi = lblMonTotPartAbiertas.Text;
                TipoAUDi = Tipo;
                IdentAUDi = Ident;
                NumeroAUDi = Numero;
                MensajeAUDi = Mensaje;
                Logo_noAUDi = Logo_no;
                Log_msg_noAUDi = Log_msg_no;
                Message_v1AUDi = Message_v1;
                Message_v2AUDi = Message_v2;
                Message_v3AUDI = Message_v3;
                Message_v4AUDi = Message_v4;
                ParametroAUDi = Parametro;
                sROWAUDi = sROW;
                FieldAUDi = Field;
                SistemaAUDi = Sistema;

                if (sPVError.Length == 0)
                {
                    Tipo = Tipo.Substring(Tipo.Length - 1, 1);
                    if (Tipo == "S")
                    {
                        GuardaAuditoria("0", "V", sDevNumeTransaccion, "0", "0", lblNumTransa.Text, txtCuentaContrato.Text, lblMonTotPartAbiertas.Text, lblValorPor.Text,
                        "EA", Tipo, Ident, Numero, Mensaje, Logo_no, Log_msg_no, Message_v1, Message_v2, Message_v3, Message_v4, Parametro, sROW, Field, Sistema, "TRANSACCION EXITOSA", "OK", out sMensajeError, out sEtiqueta);

                        lblMensajeEMPELEC.ForeColor = System.Drawing.Color.DarkGreen;
                        lblMensajeEMPELEC.Text = Mensaje + "<br>La Anulacion se realizo exitosamente.";
                        ModalPopupExtender1.Show();
                        btnAnulaEMPELEC.Enabled = false;

                        ListaTransaEmpElec(ddlUsuariosAgenciasEMPELEC.SelectedValue, ddlSucursalesEMPELEC.SelectedValue, rblTipoBusquedaEMPELEC.SelectedValue, out sMensajeError, out sEtiqueta);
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
                        GuardaAuditoria("0", "V", sDevNumeTransaccion, "0", "0", lblNumTransa.Text, txtCuentaContrato.Text, lblMonTotPartAbiertas.Text, lblValorPor.Text,
                        "EA", Tipo, Ident, Numero, Mensaje, Logo_no, Log_msg_no, Message_v1, Message_v2, Message_v3, Message_v4, Parametro, sROW, Field, Sistema, "MENSAJE ERROR WEB SERVICES", Mensaje, out sMensajeError, out sEtiqueta);

                        lblMensajeEMPELEC.ForeColor = System.Drawing.Color.DarkRed;
                        lblMensajeEMPELEC.Text = Mensaje;
                        ModalPopupExtender1.Show();
                    }
                }
                else
                {
                    GuardaAuditoria("0", "V", sDevNumeTransaccion, "0", "0", lblNumTransa.Text, txtCuentaContrato.Text, lblMonTotPartAbiertas.Text, lblValorPor.Text,
                        "EA", Tipo, Ident, Numero, Mensaje, Logo_no, Log_msg_no, Message_v1, Message_v2, Message_v3, Message_v4, Parametro, sROW, Field, Sistema, "MENSAJE BD : GUARDAR RECAUDACION", sPVError, out sMensajeError, out sEtiqueta);

                    lblMensajeEMPELEC.ForeColor = System.Drawing.Color.DarkRed;
                   // lblMensajeEMPELEC.Text = "MENSAJE BD : GUARDAR RECAUDACION<br>" + sPVError;
                    ModalPopupExtender1.Show();
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR RECAUDACION", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        lblMensajeEMPELEC.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " MENSAJE_BD : GUARDAR RECAUDACION ";

                        return;
                    }
                    else
                    {

                        lblMensajeEMPELEC.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                        return;
                    }
                }
            }
            else
            {
                GuardaAuditoria("0", "V", sDevNumeTransaccion, "0", "0", lblNumTransa.Text, txtCuentaContrato.Text, lblMonTotPartAbiertas.Text, lblValorPor.Text,
                        "EA", Tipo, Ident, Numero, Mensaje, Logo_no, Log_msg_no, Message_v1, Message_v2, Message_v3, Message_v4, Parametro, sROW, Field, Sistema, "ERROR : GUARDAR RECAUDACION", sError, out sMensajeError, out sEtiqueta);

                lblMensajeEMPELEC.ForeColor = System.Drawing.Color.DarkRed;
                //lblMensajeEMPELEC.Text = "ERROR : GUARDAR RECAUDACION<br>" + sError;
                ModalPopupExtender1.Show();
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR RECAUDACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblMensajeEMPELEC.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " ERROR : GUARDAR RECAUDACION " + sError;

                    return;
                }
                else
                {

                    lblMensajeEMPELEC.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            GuardaAuditoria("0", "V", sDevNumeTransaccionAUDi, sDevNumeTransaccionOTAUDi, "0", TransaIdenEMPAUDi, txtCuentaContrato.Text, lblMonTotPartAbiertas.Text, lblValorPor.Text,
                        "EA", TipoAUDi, IdentAUDi, NumeroAUDi, MensajeAUDi, Logo_noAUDi, Log_msg_noAUDi, Message_v1AUDi, Message_v2AUDi, Message_v3AUDI, Message_v4AUDi, ParametroAUDi, sROWAUDi, FieldAUDi, SistemaAUDi, "Exception : GUARDAR RECAUDACION", "" + ex, out sMensajeError, out sEtiqueta);

            lblMensajeEMPELEC.ForeColor = System.Drawing.Color.DarkRed;
           // lblMensajeEMPELEC.Text = "Exception : GUARDAR RECAUDACION" + "<br>" + ex + " BD: "+sPVError + "ER: "+ sError;
            ModalPopupExtender1.Show();
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR RECAUDACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeEMPELEC.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : GUARDAR RECAUDACION "+ex.Message;

                return;
            }
            else
            {

                lblMensajeEMPELEC.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }

        }
    }
    #endregion

    #region MUNICIPIO DE PUCARA
    private void _listaTransaccionesPucara(string sCodigoSucursal, string sCodigoUsuario, string sTipoBusqueda, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        DataSet ds = null;
        string sError = "", sPV_Error = "";

        try
        {
            ds = (new clsReversoInstituciones((objGeneral)Session["servidor"])).ListaTransaMuniPucara(((objUsario)Session["usuarios"]).SCodigoEmp,sCodigoSucursal,
                                                                                sCodigoUsuario,((objUsario)Session["usuarios"]).SCodigoRol,sTipoBusqueda,out sPV_Error, out sError);

            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdAnulacion.DataSource = ds.Tables[0];
                    grdAnulacion.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : TRANSACCIONES PUCARA";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : TRANSACCIONES PUCARA";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : TRANSACCIONES PUCARA";
            sMensajeError = "" + ex;
        }
    }
    protected void rblTipoBusquedaMUNIPUC_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlSucursalesMUNIPUC.Enabled = false;
        ddlUsuariosAgenciasMUNIPUC.Enabled = false;

        if (rblTipoBusquedaMUNIPUC.SelectedValue == "S")
        {
            ddlSucursalesMUNIPUC.Enabled = true;
        }

        if (rblTipoBusquedaMUNIPUC.SelectedValue == "U")
        {
            ddlSucursalesMUNIPUC.Enabled = true;
            ddlUsuariosAgenciasMUNIPUC.Enabled = true;
        }
    }

    protected void ddlSucursalesMUNIPUC_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        txtCodigoSucursalMUNIPUC.Text = ddlSucursalesMUNIPUC.SelectedValue;

        _ListaUsuarios(ddlSucursalesMUNIPUC.SelectedValue, out sMensajeError, out sEtiqueta);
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

    protected void ddlUsuariosAgenciasMUNIPUC_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoUsuarioAgenciaMUNIPUC.Text = ddlUsuariosAgenciasMUNIPUC.SelectedValue;
    }

    protected void btnConsultarMUNIPUC_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        _listaTransaccionesPucara(ddlSucursalesMUNIPUC.SelectedValue, ddlUsuariosAgenciasMUNIPUC.SelectedValue, rblTipoBusquedaMUNIPUC.SelectedValue, out sMensajeError, out sEtiqueta);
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

    protected void grdAnulacion_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName.Equals("anular"))
        {
            string sPVerror, sError, sMensajeError, sEtiqueta;

            bool r = true;

            try
            {
                
                int rowNum = int.Parse(e.CommandArgument.ToString());

                string numPago = ((Label)grdAnulacion.Rows[rowNum].FindControl("lblPagoGrdAnulacion")).Text;
                string sUsuarioTRX = ((Label)grdAnulacion.Rows[rowNum].FindControl("lblCodigoUsuarioGRDMUNIPUC")).Text;
                string sReferrencia = ((Label)grdAnulacion.Rows[rowNum].FindControl("lblIdClavCatGrdAnulacion")).Text;
                string sCodigoMoviRec = ((Label)grdAnulacion.Rows[rowNum].FindControl("lblCodigoMoviRecGRDMUNIPUC")).Text; 
                string sValorRubros = ((Label)grdAnulacion.Rows[rowNum].FindControl("lblValorRecaudacionGRDMUNIPUC")).Text;
                string ValorComision = ((Label)grdAnulacion.Rows[rowNum].FindControl("lblValorComisionGRDMUNIPUC")).Text;
                string sTotalPagar = ((Label)grdAnulacion.Rows[rowNum].FindControl("lblValGrdAnulacion")).Text;
                string sObservaciones = ((TextBox)grdAnulacion.Rows[rowNum].FindControl("txtObservacionesGRDMUNIPUC")).Text;

                if (numPago.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe el codigo de pago. Verifique los datos");
                    return;
                }

                if (sUsuarioTRX.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe el código del usuario de la transacción.");
                    return;
                }

                if (sObservaciones.Trim().Length < 5)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones.");
                    return;
                }

                r = (new clsReversoInstituciones((objGeneral)Session["servidor"])).AnularPagoRecaudadoPucara("1",sUsuarioTRX, numPago, "3", sReferrencia, 
                                                                                   sCodigoMoviRec, sValorRubros, ValorComision, sTotalPagar,((objUsario)Session["usuarios"]).SCodAge, 
                                                                                   ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser, 
                                                                                   ((objUsario)Session["usuarios"]).SNombreMaquina, sObservaciones, out sPVerror, out sError);

                if (r && sError.Length == 0)
                {
                    if (sPVerror.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Pago Anulado exitosamente.");
                        
                        _listaTransaccionesPucara(ddlSucursalesMUNIPUC.SelectedValue, ddlUsuariosAgenciasMUNIPUC.SelectedValue, rblTipoBusquedaMUNIPUC.SelectedValue, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length != 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                        }
                    }
                    else
                    {
                        
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ANULAR PAGO RECAUDACION", sPVerror, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ANULAR PAGO RECAUDACION");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ANULAR PAGO RECAUDACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ANULAR PAGO RECAUDACION");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ANULAR PAGO RECAUDACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ANULAR PAGO RECAUDACION");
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

    #region MUNICIPIO DE MACAS
    private void _listaTransaccionesMacas(string sCodigoSucursal, string sCodigoUsuario, string sTipoBusqueda, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        DataSet ds = null;
        string sError = "", sPV_Error = "";

        try
        {
            ds = (new clsReversoInstituciones((objGeneral)Session["servidor"])).ListaTransaMuniMacas(((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoSucursal,
                                                                                sCodigoUsuario, ((objUsario)Session["usuarios"]).SCodigoRol, sTipoBusqueda, out sPV_Error, out sError);

            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdAnulacionMUNIMAC.DataSource = ds.Tables[0];
                    grdAnulacionMUNIMAC.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : TRANSACCIONES MACAS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : TRANSACCIONES MACAS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : TRANSACCIONES MACAS";
            sMensajeError = "" + ex;
        }
    }

    protected void rblTipoBusquedaMUNIMAC_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlSucursalesMUNIMAC.Enabled = false;
        ddlUsuariosAgenciasMUNIMAC.Enabled = false;

        if (rblTipoBusquedaMUNIMAC.SelectedValue == "S")
        {
            ddlSucursalesMUNIMAC.Enabled = true;
        }

        if (rblTipoBusquedaMUNIMAC.SelectedValue == "U")
        {
            ddlSucursalesMUNIMAC.Enabled = true;
            ddlUsuariosAgenciasMUNIMAC.Enabled = true;
        }
    }

    protected void ddlSucursalesMUNIMAC_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        txtCodigoSucursalMUNIMAC.Text = ddlSucursalesMUNIMAC.SelectedValue;

        _ListaUsuarios(ddlSucursalesMUNIMAC.SelectedValue, out sMensajeError, out sEtiqueta);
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

    protected void ddlUsuariosAgenciasMUNIMAC_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoUsuarioAgenciaMUNIMAC.Text = ddlUsuariosAgenciasMUNIMAC.SelectedValue;
    }

    protected void btnConsultarMUNIMAC_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        _listaTransaccionesMacas(ddlSucursalesMUNIMAC.SelectedValue, ddlUsuariosAgenciasMUNIMAC.SelectedValue, rblTipoBusquedaMUNIMAC.SelectedValue, out sMensajeError, out sEtiqueta);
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

    protected void grdAnulacionMUNIMAC_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName.Equals("anular"))
        {
            string sPVerror, sError, sMensajeError, sEtiqueta;

            bool r = true;

            try
            {

                int rowNum = int.Parse(e.CommandArgument.ToString());

                string numPago = ((Label)grdAnulacionMUNIMAC.Rows[rowNum].FindControl("lblPagoGrdAnulacionGRDMAC")).Text;
                string sUsuarioTRX = ((Label)grdAnulacionMUNIMAC.Rows[rowNum].FindControl("lblCodigoUsuarioGRDMUNIMAC")).Text;
                string sReferrencia = ((Label)grdAnulacionMUNIMAC.Rows[rowNum].FindControl("lblIdClavCatGrdAnulacionGRDMAC")).Text;
                string sCodigoMoviRec = ((Label)grdAnulacionMUNIMAC.Rows[rowNum].FindControl("lblCodigoMoviRecGRDMUNIMAC")).Text;
                string sValorRubros = ((Label)grdAnulacionMUNIMAC.Rows[rowNum].FindControl("lblValorRecaudacionGRDMUNIMAC")).Text;
                string ValorComision = ((Label)grdAnulacionMUNIMAC.Rows[rowNum].FindControl("lblValorComisionGRDMUNIMAC")).Text;
                string sTotalPagar = ((Label)grdAnulacionMUNIMAC.Rows[rowNum].FindControl("lblValGrdAnulacionGRDMAC")).Text;
                string sObservaciones = ((TextBox)grdAnulacionMUNIMAC.Rows[rowNum].FindControl("txtObservacionesGRDMUNIMAC")).Text;

                if (numPago.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe el codigo de pago. Verifique los datos");
                    return;
                }

                if (sUsuarioTRX.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe el código del usuario de la transacción.");
                    return;
                }

                if (sObservaciones.Trim().Length < 5)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones.");
                    return;
                }

                r = (new clsReversoInstituciones((objGeneral)Session["servidor"])).AnularPagoRecaudadoMACAS("1", sUsuarioTRX, numPago, "2", sReferrencia,
                                                                                   sCodigoMoviRec, sValorRubros, ValorComision, sTotalPagar, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                   ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                   ((objUsario)Session["usuarios"]).SNombreMaquina, sObservaciones, out sPVerror, out sError);

                if (r && sError.Length == 0)
                {
                    if (sPVerror.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Pago Anulado exitosamente.");

                        _listaTransaccionesMacas(ddlSucursalesMUNIMAC.SelectedValue, ddlUsuariosAgenciasMUNIMAC.SelectedValue, rblTipoBusquedaMUNIMAC.SelectedValue, out sMensajeError, out sEtiqueta);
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
                        
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ANULAR PAGO RECAUDACION", sPVerror, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ANULAR PAGO RECAUDACION");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ANULAR PAGO RECAUDACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ANULAR PAGO RECAUDACION");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ANULAR PAGO RECAUDACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ANULAR PAGO RECAUDACION");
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

    protected void ddlInstituciones_SelectedIndexChanged(object sender, EventArgs e)
    {
        TabContainer1.Tabs[0].Visible = false;
        TabContainer1.Tabs[1].Visible = false;
        TabContainer1.Tabs[2].Visible = false;
        TabContainer1.Tabs[3].Visible = false;

        if (ddlInstituciones.SelectedValue == "EE")
            TabContainer1.Tabs[0].Visible = true;

        if (ddlInstituciones.SelectedValue == "MP")
            TabContainer1.Tabs[1].Visible = true;

        if (ddlInstituciones.SelectedValue == "MM")
            TabContainer1.Tabs[2].Visible = true;

        if (ddlInstituciones.SelectedValue == "EA")
            TabContainer1.Tabs[3].Visible = true;
    }

    #region EMPRESA ELECTRICA AZOGUES
    private void CargarCredenciales(out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsProcedimientosEMPELECAZO((objGeneral)Session["servidor"])).CargarCredenciales(SCODIGOIP, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        lblUsuario.Text = ds.Tables[0].Rows[0]["USUARIO"].ToString();
                        lblContrasena.Text = ds.Tables[0].Rows[0]["CONTRASENA"].ToString();
                        lblCodCajaEmpElecAzo.Text = ds.Tables[0].Rows[0]["CODIGO_CAJA"].ToString();
                        lblCodEmpresaEmpElecAzo.Text = ds.Tables[0].Rows[0]["CODIGO_EMP_ELEC"].ToString();
                        txtComisionEmpElecAzo.Text = ds.Tables[0].Rows[0]["VALOR_RUBRO"].ToString();
                        lblPorcentajeIVAEmpElecAzo.Text = ds.Tables[0].Rows[0]["porcentaje_iva"].ToString();
                        lblAuxValorComisionEmpElecAzo.Text = ds.Tables[0].Rows[0]["VALOR_RUBRO"].ToString();
                        lblPidEmpElecAzo.Text = ds.Tables[0].Rows[0]["PID"].ToString();
                        lblCodOifIntCodCajaIntEmpElecAzo.Text = ds.Tables[0].Rows[0]["COD_OFI_INT_CAJA_INT"].ToString();
                        lblNumGruSecEmpElecAzo.Text = ds.Tables[0].Rows[0]["NUM_SECUENCIAL"].ToString();
                        lblCodConcepIngreIPEmpElecAzo.Text = ds.Tables[0].Rows[0]["CODIGO_CONCEPTO_INGRESO"].ToString();

                        lblCodigoProductoTN.Text = ds.Tables[0].Rows[0]["CODIGO_PRODUCTO_I"].ToString();
                        lblCodigoTransaccionTN.Text = ds.Tables[0].Rows[0]["CODIGO_TRANSACCION_I"].ToString();
                        lblCodigoConceptoTN.Text = ds.Tables[0].Rows[0]["CODIGO_CONCEPTO_I"].ToString();
                        lblCodigoTransaccionOT.Text = ds.Tables[0].Rows[0]["CODIGO_OT_TRANSA_COMISION"].ToString();
                        lblCodigoConceptoOT.Text = ds.Tables[0].Rows[0]["CODIGO_OT_CONCEP_COMISION"].ToString();
                        lblCuentaEMPELEC.Text = ds.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString();
                        lblRUCEMPELEC.Text = ds.Tables[0].Rows[0]["IDENTIFICACION"].ToString();

                        lblCodigoProdReverso.Text = ds.Tables[0].Rows[0]["CODIGO_PROD_REVERSO"].ToString();
                        lblCodigoTransaReverso.Text = ds.Tables[0].Rows[0]["CODIGO_TRANSA_REVERSO"].ToString();
                        lblCodigoConceptoReverso.Text = ds.Tables[0].Rows[0]["CODIGO_CONCEPTO_REVERSO"].ToString();

                        if (ds.Tables[0].Rows[0]["PORCENTAJE_PAGO"].ToString().Length != 0 && ds.Tables[0].Rows[0]["TIPO_PAGO"].ToString().Length != 0)
                        {
                            lblPorcetejePagoEmpElecAzo.Text = ds.Tables[0].Rows[0]["PORCENTAJE_PAGO"].ToString();
                            lblTipoPagoEmpElecAzo.Text = ds.Tables[0].Rows[0]["TIPO_PAGO"].ToString();
                        }
                        else
                        {
                            sEtiqueta = "MENSAJE";
                            sMensajeError = "Tiene que completar la información de la parametrización. Por favor informar a sistemas.";
                        }
                    }
                    else
                    {
                        sEtiqueta = "MENSAJE";
                        sMensajeError = "No existe la configuración de las credenciales. Informe a sistemas. ";
                    }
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

    private void _listaTransaEmpresaElecAzo(string sCodigoUsuario, string sCodigoSucursal, string sTipoBusqueda, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            string sError, sPvError;
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = (new clsReversoInstituciones(objGen))._listaTransaEmpElecAzo(sCodigoUsuario, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                  sCodigoSucursal, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                  ((objUsario)Session["usuarios"]).SCodigoRol, sTipoBusqueda, out sPvError, out sError);
            if (sError.Length == 0)
            {
                if (sPvError.Length == 0)
                {
                    grdRegistroPagos.DataSource = ds.Tables[0];
                    grdRegistroPagos.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA TRANSACCIONES EMP. ELEC. AZO.";
                    sMensajeError = sPvError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR TRANSACCIONES EMP. ELEC. AZO.";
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

            sEtiqueta = "Exception : LISTAR TRANSACCIONES EMP. ELEC. AZO.";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void rblTipoBusquedaEmpElecAzo_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlSucursalesEmpElecAzo.Enabled = false;
        ddlUsuariosAgenciasEmpElecAzo.Enabled = false;

        if (rblTipoBusquedaEmpElecAzo.SelectedValue == "S")
        {
            ddlSucursalesEmpElecAzo.Enabled = true;
        }

        if (rblTipoBusquedaEmpElecAzo.SelectedValue == "U")
        {
            ddlSucursalesEmpElecAzo.Enabled = true;
            ddlUsuariosAgenciasEmpElecAzo.Enabled = true;
        }
    }

    protected void ddlSucursalesEmpElecAzo_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        txtCodigoSucursalEmpElecAzo.Text = ddlSucursalesEmpElecAzo.SelectedValue;

        _ListaUsuarios(ddlSucursalesEmpElecAzo.SelectedValue, out sMensajeError, out sEtiqueta);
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

    protected void ddlUsuariosAgenciasEmpElecAzo_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoUsuarioEmpElecAzo.Text = ddlUsuariosAgenciasEmpElecAzo.SelectedValue;
    }

    protected void btnConsultaEmpElecAzo_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        _listaTransaEmpresaElecAzo(ddlUsuariosAgenciasEmpElecAzo.SelectedValue, ddlSucursalesEmpElecAzo.SelectedValue, rblTipoBusquedaEmpElecAzo.SelectedValue, out sMensajeError, out sEtiqueta);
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

    protected void btnAnularPago_Click(object sender, EventArgs e)
    {
        string sDevNumeTransaccion, sDevFecha, sDevConcep, sDevFechaOT, sDevNumeTransaccionOT, sCodigoGrupoID, Tipo, Ident, NumeroEMELEC, MensajeErroEMELEC, Logo_no,
               Log_msg_no, Message_v1, Message_v2, Message_v3, Message_v4, Parametro, sROW, Field, Sistema, sPVError, sError, sMensajeError, sEtiqueta;

        try
        {
            if (txtObservacionesEmpElecAzo.Text.Length < 5)
            {
                lblMensajeAnulacionEmpElecAzo.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajeAnulacionEmpElecAzo.Text = "Tiene que ingresar las observaciones de la anulación";
                ModalPopupExtender2.Show();
                return;
            }

            if (lblCodigoProdReverso.Text.Length == 0 || lblCodigoTransaReverso.Text.Length == 0 || lblCodigoConceptoReverso.Text.Length == 0)
            {
                lblMensajeAnulacionEmpElecAzo.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajeAnulacionEmpElecAzo.Text = "No existe los datos la transacción para la anulación del pago, actualice la pagina o informe a sistemas.";
                ModalPopupExtender2.Show();
                return;
            }

            if (lblCuentaEMPELEC.Text.Length == 0  || lblRUCEMPELEC.Text.Length == 0)
            {
                lblMensajeAnulacionEmpElecAzo.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajeAnulacionEmpElecAzo.Text = "No existe la cuenta o identificación de la institución. Por favor informar a sistemas.";
                ModalPopupExtender2.Show();
                return;
            }

            if (txtTotalPlanillaEmpElecAzo.Text.Length == 0 || txtComisionEmpElecAzo.Text.Length == 0 || txtValorRecibidoEmpElecAzo.Text.Length == 0)
            {
                lblMensajeAnulacionEmpElecAzo.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajeAnulacionEmpElecAzo.Text = "No existe valores para realizar el pago. Verifique la información.";
                ModalPopupExtender2.Show();
                return;
            }

            if (Convert.ToDecimal(txtTotalPlanillaEmpElecAzo.Text) <= 0 || Convert.ToDecimal(txtComisionEmpElecAzo.Text) <= 0 || Convert.ToDecimal(txtValorRecibidoEmpElecAzo.Text) <= 0)
            {
                lblMensajeAnulacionEmpElecAzo.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajeAnulacionEmpElecAzo.Text = "Los montos de la recaudación tienen que ser mayor a cero.";
                ModalPopupExtender2.Show();
                return;
            }

            if (lblValorTransaccionAnula.Text.Length == 0)
            {
                lblMensajeAnulacionEmpElecAzo.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajeAnulacionEmpElecAzo.Text = "No existe el valor para anular el pago.";
                ModalPopupExtender2.Show();
                return;
            }

            if (Convert.ToDecimal(lblValorTransaccionAnula.Text) <= 0)
            {
                lblMensajeAnulacionEmpElecAzo.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajeAnulacionEmpElecAzo.Text = "El valor de la anulacin no puede ser menor o igual cero.";
                ModalPopupExtender2.Show();
                return;
            }

            sCodigoGrupoID = lblCodOifIntCodCajaInt.Text + "-" + System.DateTime.Now.ToString("yyyyMMdd") + lblNumGruSec.Text;

            if ((new clsReversoInstituciones((objGeneral)Session["servidor"]))._anulaRecaudacionEmpElecAzo("REVERSO", ((objUsario)Session["usuarios"]).SCodigoEmp, "1","1", ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                 ((objUsario)Session["usuarios"]).SCodAge, lblCodigoProdReverso.Text, lblCodigoTransaReverso.Text, lblCodigoConceptoReverso.Text,
                                                                                "", lblCuentaEMPELEC.Text, lblRUCEMPELEC.Text, "AEEAZO-" + lblSecuenciaPago.Text.PadLeft(12, '0'),
                                                                                lblValorTransaccionAnula.Text, "0", "Reverso-Nom:" + lblNombreTitular.Text + "-NumCon:" + lblCuentaContrato.Text + "-IDTransa:" + lblCodigoTransaIP.Text, ((objUsario)Session["usuarios"]).SNombreMaquina, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                null, "-1", "-1", "-1", "-1",
                                                                                out sDevNumeTransaccion, out sDevFecha, out sDevConcep,

                                                                                //---PARAMETROS TRANSACCIONES
                                                                                SCODIGOIP, lblSecuenciaPago.Text, lblCuentaContrato.Text, lblNombreTitular.Text, ddlTipoIdentificacionEmpElecAzo.SelectedValue,
                                                                                txtIndetificacionBeneEmpElecAzo.Text, ddlSocioEmpElecAzo.SelectedValue, txtCodigoSocioEmpElecAzo.Text, txtNmbreBeneEmpElecAzo.Text, txtTelefonoBeneEmpElecAzo.Text, txtEmailBeneEmpElecAzo.Text,
                                                                                txtDireccionBeneEmpElecAzo.Text, txtTotalPagarEmpElecAzo.Text, txtValorRecibidoEmpElecAzo.Text, "EFECTIVO", lblCodigoTransaIP.Text, "V", "-1",
                                                                                "-1", "-1", "-1", "-1", "", "VENTANILLA",
                                                                                txtObservacionesEmpElecAzo.Text, lblPartyRef.Text, lblCodConcepIngreIP.Text,
                                                                                //--lblPartyRef  FALTA
                                                                                //---PARAMETROS PARA EL INGRESO DE PAGO EN EFECTIVO EN LA EMPRESA ELECTRICA
                                                                                "E", lblUsuario.Text, lblContrasena.Text, ((objUsario)Session["usuarios"]).SNomEmp, System.DateTime.Now, lblCodCajaEmpElecAzo.Text,
                                                                                lblCodEmpresaEmpElecAzo.Text, lblCodigoTransaIP.Text,
                                                                                out Tipo, out Ident, out NumeroEMELEC, out MensajeErroEMELEC, out Logo_no,
                                                                                out Log_msg_no, out Message_v1, out Message_v2, out Message_v3, out Message_v4,
                                                                                out Parametro, out sROW, out Field, out Sistema,

                                                                                //---PARAMENTROS PAR ELIMINAR Y ANULAR LA TRNASACCION
                                                                                lblCodigoMovimientoOT.Text,

                                                                                //---PARAMETROS PARA LA PERSONA QUE REALIZA LA TRANSACCION******************
                                                                                null, "0", txtNombrePersonaTransa.Text, txtCedulaPersonaTransa.Text,

                                                                                //--DATOS ANULACION
                                                                                lblCodigoMovimientoTN.Text, txtComisionEmpElecAzo.Text, lblCodigoSucursalAnulaEmElecAzo.Text, lblCodigoAgenciaAnulaEmpElecAzo.Text, lblCodigoUsuarioAnulaEmpElecAzo.Text,

                                                                                out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    Tipo = Tipo.Substring(Tipo.Length - 1, 1);
                    if (Tipo == "S")
                    {
                        btnAnularPago.Enabled = false;
                        lblMensajeAnulacionEmpElecAzo.ForeColor = System.Drawing.Color.DarkGreen;
                        lblMensajeAnulacionEmpElecAzo.Text = "La transaccion se anulo exitosamente.";

                        _listaTransaEmpresaElecAzo(ddlUsuariosAgenciasEmpElecAzo.SelectedValue, ddlSucursalesEmpElecAzo.SelectedValue, rblTipoBusquedaEmpElecAzo.SelectedValue, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length != 0)
                        {
                            lblMensajeAnulacionEmpElecAzo.ForeColor = System.Drawing.Color.DarkRed;
                            lblMensajeAnulacionEmpElecAzo.Text = sEtiqueta + " " + sMensajeError;
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta + " " + sMensajeError, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            return;
                        }

                        ModalPopupExtender2.Show();
                    }
                    else
                    {
                        lblMensajeAnulacionEmpElecAzo.ForeColor = System.Drawing.Color.DarkRed;
                        lblMensajeAnulacionEmpElecAzo.Text = MensajeErroEMELEC;
                        ModalPopupExtender2.Show();
                    }
                }
                else
                {
                    lblMensajeAnulacionEmpElecAzo.ForeColor = System.Drawing.Color.DarkRed;
                    lblMensajeAnulacionEmpElecAzo.Text = "MENSAJE BD : ANULAR PAGO" + " " + sPVError;
                    ModalPopupExtender2.Show();
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ANULAR PAGO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        lblMensajeAnulacionEmpElecAzo.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " MENSAJE_BD : ANULAR PAGO " + sPVError;

                        return;
                    }
                    else
                    {

                        lblMensajeAnulacionEmpElecAzo.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                        return;
                    }
                }
            }
            else
            {
                lblMensajeAnulacionEmpElecAzo.ForeColor = System.Drawing.Color.DarkRed;
                //lblMensajeAnulacionEmpElecAzo.Text = "ERROR : ANULAR PAGO" + " " + sError;
                ModalPopupExtender2.Show();
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ANULAR PAGO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblMensajeAnulacionEmpElecAzo.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " ERROR : ANULAR PAGO " + sError;

                    return;
                }
                else
                {

                    lblMensajeAnulacionEmpElecAzo.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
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

            lblMensajeAnulacionEmpElecAzo.ForeColor = System.Drawing.Color.DarkRed;
           /* lblMensajeAnulacionEmpElecAzo.Text = "Exception : ANULAR PAGO" + " " + "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                                                  "Mensaje de Error: " + ex.Message + "<br>" +
                                                  "Número Línea: " + linea;*/
            ModalPopupExtender2.Show();
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ANULAR PAGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajeAnulacionEmpElecAzo.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : ANULAR PAGO "+ex.Message;

                return;
            }
            else
            {

                lblMensajeAnulacionEmpElecAzo.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }

        }

    }
    #endregion



    protected void grdRegistroPagos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "verPago")
        {
            try
            {
                for (int i = 0; i < grdRegistroPagos.Rows.Count; i++)
                    grdRegistroPagos.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdRegistroPagos.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                txtObservacionesEmpElecAzo.Text = null;

                lblNombreTitular.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblNombreTitularGRDREGPAG")).Text;
                lblCuentaContrato.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblCuentaContratoGRDREGPAG")).Text;

                ddlTipoIdentificacionEmpElecAzo.SelectedValue = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblTipoIDGRDREGPAG")).Text;
                txtIndetificacionBeneEmpElecAzo.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblNumeroIDGRDREGPAG")).Text;
                ddlSocioEmpElecAzo.SelectedValue = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblEsSocioGRDREGPAG")).Text;
                txtCodigoSocioEmpElecAzo.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblCodigoSocioGRDREGPAG")).Text;
                txtNmbreBeneEmpElecAzo.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblNombreBeneficiarioGRDREGPAG")).Text;
                txtTelefonoBeneEmpElecAzo.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblTelefonoGRDREGPAG")).Text;
                txtEmailBeneEmpElecAzo.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblEmailGRDREGPAG")).Text;
                txtDireccionBeneEmpElecAzo.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblDireccionGRDREGPAG")).Text;

                txtNombrePersonaTransa.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblNomRealizaTransaGRDREGPAG")).Text;
                txtCedulaPersonaTransa.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblCedRealizaTransaGRDREGPAG")).Text;

                txtTotalPlanillaEmpElecAzo.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblTotalPlanillaGRDREGPAG")).Text;
                txtComisionEmpElecAzo.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblComisionGRDREGPAG")).Text;
                txtTotalPagarEmpElecAzo.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblTotalGRDREGPAG")).Text;
                txtValorRecibidoEmpElecAzo.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblTotalPagadoGRDREGPAG")).Text;

                lblCodigoMovimientoTN.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblCodigoMovimientoGRDREGPAG")).Text;
                lblCodigoMovimientoOT.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblCodigoMovimientoOTGRDREGPAG")).Text;
                lblCodigoTransaIP.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblCodigoTransaIPGRDREGPAG")).Text;
                lblSecuenciaPago.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblSecuenciaPagoGRDREGPAG")).Text;

                lblCodigoSucursalAnulaEmElecAzo.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblCodigoSucursalGRDREGPAG")).Text;
                lblCodigoAgenciaAnulaEmpElecAzo.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblCodigoAgenciaGRDREGPAG")).Text;
                lblCodigoUsuarioAnulaEmpElecAzo.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblCodigoUsuarioGRDREGPAG")).Text;

                lblValorTransaccionAnula.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblValorRercaudacionGRDREGPAG")).Text;

                btnAnularPago.Visible = true;

                ModalPopupExtender2.Show();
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VER PAGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VER PAGO");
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