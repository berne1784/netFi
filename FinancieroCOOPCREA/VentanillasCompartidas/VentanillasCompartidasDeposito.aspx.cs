using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosVentanillasCompartidas;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;

public partial class VentanillasCompartidas_VentanillasCompartidasDeposito : System.Web.UI.Page
{
    string sError, sPvEror;

    clsSOAP sSoap = new clsSOAP();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensaje, sEtiquetas;
            DatosVentanillasCompartidas(out sMensaje, out sEtiquetas);
            if (sMensaje.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensaje, sEtiquetas);
                return;
            }

            ListaTipoPersonas(out sMensaje, out sEtiquetas);
            if (sMensaje.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensaje, sEtiquetas);
                return;
            }

            ListaTipoIdOrg(out sMensaje, out sEtiquetas);
            if (sMensaje.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensaje, sEtiquetas);
                return;
            }

            ListaTipoCuentas(out sMensaje, out sEtiquetas);
            if (sMensaje.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensaje, sEtiquetas);
                return;
            }

            ListaInstituciones(out sMensaje, out sEtiquetas);
            if (sMensaje.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensaje, sEtiquetas);
                return;
            }

            ListaTransacciones(out sMensaje, out sEtiquetas);
            if (sMensaje.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensaje, sEtiquetas);
                return;
            }
        }
    }

    void CuentasDatosSocio()
    {
        string sMensajeria, sPv_Error;
        try
        {
            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).Cargar_Cuenta_Socio("1", "1", "1", ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                   txtNumCuenta.Text, out sMensajeria, out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length == 0)
                {
                    if (dt.Tables[0].Rows.Count != 0)
                    {
                        txtNombreCuenta.Text = dt.Tables[0].Rows[0]["cuen_nombre"].ToString();
                        txtNombreSocio.Text = dt.Tables[0].Rows[0]["nombres_socio"].ToString();
                        txtCedulaSocio.Text = dt.Tables[0].Rows[0]["mcli_numero_id"].ToString();
                        lblSaldoDiponible.Text = dt.Tables[0].Rows[0]["cuen_saldo_disp"].ToString();
                        lblSaldoTotal.Text = dt.Tables[0].Rows[0]["cuen_saldo_total"].ToString();
                    }
                    else
                    {
                        txtNumCuenta.Text = null;
                        txtNombreCuenta.Text = null;
                        txtNombreSocio.Text = null;
                        txtCedulaSocio.Text = null;
                        lblSaldoDiponible.Text = "0.00";
                        lblSaldoTotal.Text = "0.00";

                        OKMessageBox1.ShowMessage("No ha encuentrado ningun registro con el numero de Cuenta Ingresado...");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPv_Error, "MENSAJE BD : DATOS CUENTA SOCIO");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : DATOS CUENTA SOCIO");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : DATOS CUENTA SOCIO");
        }
    }

    public void DatosVentanillasCompartidas(out string sMensaje, out string sEtiquetas)
    {
        sEtiquetas = "";
        sMensaje = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = ((new clsProcedimientos(objGen)).CargarDatosSql("select * from VENT_COMPARTIDAS_DATOS_EMP", out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    if (ds.Tables[0].Rows[0]["codigo_bicfi"].ToString().Length != 0 && ds.Tables[0].Rows[0]["codigo_sttlmmtd"].ToString().Length != 0 &&
                       ds.Tables[0].Rows[0]["codigo_cd_bce"].ToString().Length != 0 && ds.Tables[0].Rows[0]["cta_corriente_coop"].ToString().Length != 0 &&
                       ds.Tables[0].Rows[0]["codigo_bic_bce"].ToString().Length != 0 && ds.Tables[0].Rows[0]["codigo_chrgbr"].ToString().Length != 0 &&
                       ds.Tables[0].Rows[0]["codigo_ccy"].ToString().Length != 0)
                    {
                        lblCodigoInsFinan.Text = ds.Tables[0].Rows[0]["codigo_bicfi"].ToString();
                        lblSttlmMtd.Text = ds.Tables[0].Rows[0]["codigo_sttlmmtd"].ToString();
                        lblCD.Text = ds.Tables[0].Rows[0]["codigo_cd_bce"].ToString();
                        lblCtaCorrienteCoop.Text = ds.Tables[0].Rows[0]["cta_corriente_coop"].ToString();
                        lblCodigoBICBCE.Text = ds.Tables[0].Rows[0]["codigo_bic_bce"].ToString();
                        lblCodigoCHRGBR.Text = ds.Tables[0].Rows[0]["codigo_chrgbr"].ToString();
                        lblCodigoCCY.Text = ds.Tables[0].Rows[0]["codigo_ccy"].ToString();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Uno de los Campos de la Tabla : VENT_COMPARTIDAS_DATOS_EMP se encuentra vacio...");
                        return;
                    }
                }
                else
                {
                    sEtiquetas = "MENSAJE : DATOS VENTANILLAS COMPARTIDAS";
                    sMensaje = "No Existe los Datos para el Deposito. Verificar la Tabla : VENT_COMPARTIDAS_DATOS_EMP";
                }
            }
            else
            {
                sEtiquetas = "ERROR : DATOS VENTANILLAS COMPARTIDAS";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiquetas = "Exception : DATOS VENTANILLAS COMPARTIDAS";
            sMensaje = "" + ex;
        }
        //
    }

    public void ListaTipoPersonas(out string sMensaje, out string sEtiquetas)
    {
        string sError;

        sEtiquetas = "";
        sMensaje = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = ((new clsProcedimientos(objGen)).CargarTipoIdPersonas(out sPvEror, out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    ddlTipoPersona.DataValueField = "CODIGO";
                    ddlTipoPersona.DataTextField = "DESCRIPCION";

                    ddlTipoPersona.DataSource = ds.Tables[0];
                    ddlTipoPersona.DataBind();

                    ddlTipoPersona_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiquetas = "MENSAJE : LISTA TIPO DE PERSONAS";
                    sMensaje = "No existe Registro del Tipo de Persona...";
                }
            }
            else
            {
                sEtiquetas = "ERROR : LISTA TIPO DE PERSONAS";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiquetas = "Exception : LISTA TIPO DE PERSONAS";
            sMensaje = "" + ex;
        }
    }

    public void ListaTipoIdOrg(out string sMensaje, out string sEtiquetas)
    {
        string sError;

        sEtiquetas = "";
        sMensaje = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = ((new clsProcedimientos(objGen)).CargarTipoIdOrganizaciones(out sPvEror, out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    ddlTipoIdOrg.DataValueField = "CODIGO";
                    ddlTipoIdOrg.DataTextField = "DESCRIPCION";

                    ddlTipoIdOrg.DataSource = ds.Tables[0];
                    ddlTipoIdOrg.DataBind();

                    ddlTipoIdOrg_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiquetas = "MENSAJE : LISTA TIPO ID ORGANIZACION";
                    sMensaje = "No existe Registro del Tipo de Organización...";
                }
            }
            else
            {
                sEtiquetas = "ERROR : LISTA TIPO ID ORGANIZACION";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiquetas = "Exception : LISTA TIPO ID ORGANIZACION";
            sMensaje = "" + ex;
        }
    }

    public void ListaTipoCuentas(out string sMensaje, out string sEtiquetas)
    {
        string sError;

        sEtiquetas = "";
        sMensaje = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = ((new clsProcedimientos(objGen)).CargarTipoCuentas(out sPvEror, out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    ddlTipoCuentaOrigen.DataValueField = "CODIGO";
                    ddlTipoCuentaOrigen.DataTextField = "DESCRIPCION";

                    ddlTipoCuentaOrigen.DataSource = ds.Tables[0];
                    ddlTipoCuentaOrigen.DataBind();

                    ddlCuentaDestino.DataValueField = "CODIGO";
                    ddlCuentaDestino.DataTextField = "DESCRIPCION";

                    ddlCuentaDestino.DataSource = ds.Tables[0];
                    ddlCuentaDestino.DataBind();

                    ddlTipoCuentaOrigen_SelectedIndexChanged(null, null);
                    ddlCuentaDestino_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiquetas = "MENSAJE : LISTA TIPO CUENTAS";
                    sMensaje = "No existe Registro del Tipo de Cuentas...";
                }
            }
            else
            {
                sEtiquetas = "ERROR : LISTA TIPO CUENTAS";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiquetas = "Exception : LISTA TIPO CUENTAS";
            sMensaje = "" + ex;
        }
    }

    public void ListaInstituciones(out string sMensaje, out string sEtiquetas)
    {
        string sError;

        sEtiquetas = "";
        sMensaje = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = ((new clsProcedimientos(objGen)).ListaInstituciones(out sPvEror, out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    ddlInstitucion.DataValueField = "CODIGO";
                    ddlInstitucion.DataTextField = "DESCRIPCION";

                    ddlInstitucion.DataSource = ds.Tables[0];
                    ddlInstitucion.DataBind();

                    ddlInstitucion_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiquetas = "MENSAJE : LISTA INSTITUCIONES";
                    sMensaje = "No existe Registro de las Instituciones...";
                }
            }
            else
            {
                sEtiquetas = "ERROR : LISTA INSTITUCIONES";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiquetas = "Exception : LISTA INSTITUCIONES";
            sMensaje = "" + ex;
        }
    }

    public void ListaTransacciones(out string sMensaje, out string sEtiquetas)
    {
        string sError;

        sEtiquetas = "";
        sMensaje = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = ((new clsProcedimientos(objGen)).ListaTipoTransacciones(out sPvEror, out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    ddlTransaccion.DataValueField = "CODIGO";
                    ddlTransaccion.DataTextField = "DESCRIPCION";

                    ddlTransaccion.DataSource = ds.Tables[0];
                    ddlTransaccion.DataBind();

                    ddlTransaccion_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiquetas = "MENSAJE : LISTA TRANSACCIONES";
                    sMensaje = "No existe Registro de las Transacciones...";
                }
            }
            else
            {
                sEtiquetas = "ERROR : LISTA TRANSACCIONES";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiquetas = "Exception : LISTA TRANSACCIONES";
            sMensaje = "" + ex;
        }
    }

    public void GeneraSecuencia(out string sSecuencia, out string sMensaje, out string sEtiquetas)
    {
        string sError;

        sSecuencia = "";
        sEtiquetas = "";
        sMensaje = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = ((new clsProcedimientos(objGen)).CargarDatosSql("select SEQ_VEN_COMP_DEP.NEXTVAL SECUENCIA FROM DUAL", out sError));
            if (sError.Length == 0)
            {
                sSecuencia = ds.Tables[0].Rows[0]["SECUENCIA"].ToString();
            }
            else
            {
                sEtiquetas = "ERROR : GENERAR SECUENCIA";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiquetas = "Exception : GENERAR SECUENCIA";
            sMensaje = "" + ex;
        }
    }

    public void VentanillaDeposito()
    {
        try
        {
            /* MsgId = LISTO Identificador del Mensaje de punto a punto. Debe ser único por participante por cada período de tiempo y es asignado por la institución que envía el mensaje.
             * 
             * CreDtTm = LISTO Fecha y Hora en la que se crea el mensaje en formato ISODateTime.
             * 
             * NbOfTxs = LISTO Número de transacciones contenidas en el mensaje.
             * 
             * CtrlSum = LISTO Suma de todos los montos incluidos en el mensaje independientemente de la moneda de cada uno.
             * 
             * SttlmMtd = LISTO Método usado para liquidar las instrucciones de pago
             * 
             * Cd = LISTO Código predeterminado BCE de acuerdo con la Lista Externa ExternalCashClearingSystem1Code. Código correspondiente al Banco Central del Ecuador como sistema liquidador.
             * 
             * BICFI = LISTO = Código BIC de la Institución.Código asignado a una Institución Financiera por la Autoridad Registradora ISO 9362 como se describe en el ISO 9362 "Banking - Banking telecommunication messages - Business identifier code (BIC)" (Mensajes de telecomunicación Banco - Banco - Código Identificador de Negocios")
             * 
             * Id = LISTO Identificación única de una sucursal de una Institución Financiera
             * 
             * BICFI = LISTO = Código BIC de la Institución.Código asignado a una Institución Financiera por la Autoridad Registradora ISO 9362 como se describe en el ISO 9362 "Banking - Banking telecommunication messages - Business identifier code (BIC)" (Mensajes de telecomunicación Banco - Banco - Código Identificador de Negocios")
             * 
             * EndToEndId = PREGUNTAR En el caso de Depósito de Ventanilla Compartida, en este campo se debe incluir la identificación de la papeleta que llena el usuario para realizar la transacción.
             *              Identificador Único Principal Obligatorio de la Transacción que viaja sin cambios por toda la cadena de Pagos/Cobros.
                            Es asignado por el Cliente que genera la Transacción
                            (Entidad/Persona/Sistema Ordenante/Institución Cobradora).

                TxId = PREGUNTAR Identificador Único Financiero Obligatorio de la Transacción Original.
                       Es asignado por la Institución Financiera Ordenante Original.

                IntrBkSttlmAmt = LISTO Monto a ser transferido entre las cuentas.
                                 Cantidad de dinero a mover entre el Agente que envía la transacción y el Agente que la recibe

                IntrBkSttlmDt = LISTO Si se envía la fecha en este campo, se tomará ésta como la fecha de la transacción y no deberá venir la fecha en el campo <GrpHdr><IntrBkSttlmDt>
                                Fecha en la cual el dinero pasa de la cuenta de la Institución Pagadora y llega a la cuenta de la Institución Cobradora.

                ChrgBr = LISTO Especifica cuales Entidades deberán asumir las comisiones asociadas con el procesamiento de la transacción de pago

                Nm = LISTO Nombre de Persona Natural o Jurídica-Entidad.

                Id = LISTO Número de identificación de Persona Natural.

                Cd = LISTO Código del Tipo de Identificación de acuerdo con la Lista Externa 10-PersonIdentification.
                           Código del tipo de identificación para Persona Natural.

                BICFI = LISTO Identificación única y no ambigua de una Institución Financiera

                Id = LISTO Identificación única de una sucursal de una Institución Financiera

                Id = LISTO Número de cuenta de la Institución Ordenante en el Banco Central.
                           Cuenta corriente COAC CREA

                Prtry = LISTO Código del Tipo de Cuenta de acuerdo con la Lista Externa de Tipos de Cuenta.
                              Tipo de Cuenta.

                Ccy = LISTO Identificación de la moneda de la cuenta de acuerdo con el Catálogo de Monedas y la especificación del ISO 4217.
                            Identificación de la Moneda.

                BICFI = LISTO Código BIC de la Institución.
                        Código asignado a una Institución Financiera por la Autoridad Registradora ISO 9362 como se describe en el 
                        ISO 9362 "Banking - Banking telecommunication messages - Business identifier code (BIC)" (Mensajes de telecomunicación Banco - Banco - Código Identificador de Negocios")

                Id = ** Identificación única de una sucursal de una Institución Financiera

                Nm = LISTO Nombre de Persona Natural o Jurídica-Entidad.
                
                Id = LISTO Número de identificación de Persona Jurídica-Entidad.

                Cd = LISTO Código del Tipo de Identificación de acuerdo con la Lista Externa 9-OrganisationIdentification.

                Id = ** Número de cuenta en la Institución Receptora de la Persona Natural o Jurídica que recibe la orden de pago.

                Prtry = LISTO Código del Tipo de Cuenta de acuerdo con la Lista Externa de Tipos de Cuenta.
                            Tipo de Cuenta.

                Ccy = LISTO Identificación de la moneda de la cuenta de acuerdo con el Catálogo de Monedas y la especificación del ISO 4217.
                      Identificación de la Moneda.

                InstrInf = Código o referencia de la persona (cajero de la Institución Ordenante) que recibe la transacción en la ventanilla.
                            Uso: este campo puede ser usado para trazabilidad o auditoria de la transacción.
                            Mayor información que complementa la instrucción para el siguiente agente y que es un acuerdo bilateral o específico a la comunidad usuaria.
             */
            string sMsgId = "", NbOfTxs = "", CtrlSum = "", SttlmMtd, CdBCE, BICFI1 = "", Id1 = "", BICFI2 = "", EndToEndId = "", TxId = "";
            string Ccy = "", IntrBkSttlmAmt = "", ChrgBr = "", Nm = "", Id2 = "", Cd_TXID, BICFI3 = "", Id3 = "", Id4 = "", Prtry = "", BICFI4 = "";
            string Id5 = "", Nm1 = "", Id6 = "", Cd_TXID1 = "", Id7 = "", Prtry1 = "", InstrInf = "", ip = "", usuario = "";

            string sSecuencia, sMensaja, sEtiqueta;

            GeneraSecuencia(out sSecuencia, out sMensaja, out sEtiqueta);
            if (sMensaja.Length == 0)
            {
                if (sSecuencia.Length != 0)
                {
                    sSecuencia = sSecuencia.PadLeft(4, '0');
                }
                else
                {
                    OKMessageBox1.ShowMessage("No Existe la Secuencia para Generar el Deposito...");
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensaja, sEtiqueta);
                return;
            }

            if (sSecuencia.Length != 4)
            {
                OKMessageBox1.ShowMessage("La Secuencia Supera la Longitud...." + "<br>" +
                                           "Actualmente: " + sSecuencia.Length + "<br>" +
                                           "Longitud Valida : 4");
                return;
            }

            if (txtCodIdCuentaOrigen.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede realizar la Transacción por que no existe el Tipo de Cuenta...");
                return;
            }

            if (txtCodTransaccion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede realizar la Transacción por que no existe el Código de Transacción...");
                return;
            }



            string MsgIdReq, CreDtTmReq, BICFIReq, BICFIReq1, OrgnIMsgId, OrgnIMsgNmId, GrpSTs, TxSts, AnyBIC, Cd, AddtlInf, ClrSysRef;

            sMsgId = txtCodTransaccion.Text + lblCodigoInsFinan.Text + System.DateTime.Now.ToString("yyyMMddHHmmssfff") + sSecuencia;
            string CreDtTm = System.DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");
            NbOfTxs = "1";
            CtrlSum = txtValor.Text;
            SttlmMtd = lblSttlmMtd.Text;//***PREDETERMINADO
            CdBCE = lblCD.Text;//***PREDETERMINADO
            BICFI1 = lblCodigoInsFinan.Text;//***EMITE 
            Id1 = ((objUsario)Session["usuarios"]).SCodSuc;
            BICFI2 = lblCodigoBICBCE.Text; //"BCENECEQ";//****txtCodigoInstitucion.Text;//****RECIBE/***BCENECEQ
            EndToEndId = "OAAEECE1/0123";
            TxId = "OAAEECE1/123456/bd458";
            Ccy = lblCodigoCCY.Text;//**NO MODIFICAR EL VALOR VA POR DEFECTO
            IntrBkSttlmAmt = txtValor.Text;
            string IntrBkSttlmDt = System.DateTime.Now.ToString("yyyy-MM-dd");
            ChrgBr = lblCodigoCHRGBR.Text; //"SLEV";//***NO MODIFICAR EL VALOR VA POR DEFECTO

            //****DATOS SOCIO***
            Nm = txtNombreSocio.Text;
            Id2 = txtCedulaSocio.Text;
            Cd_TXID = txtCodTipoPersona.Text;

            BICFI3 = lblCodigoInsFinan.Text; //"CAIHECE1";////***DEBITA 
            Id3 = ((objUsario)Session["usuarios"]).SCodSuc;
            Id4 = lblCtaCorrienteCoop.Text;//**CUENTA CORRIENTE DE LA COAC CREA
            Prtry = txtCodIdCuentaOrigen.Text;

            BICFI4 = txtCodigoInstitucion.Text;//"CORIECE1";//****ACREDITA
            Id5 = ((objUsario)Session["usuarios"]).SCodSuc;

            //****DATOS PERSONA RECEPTORA***
            Nm1 = txtNombreDestino.Text;
            Id6 = txtCedulaDestino.Text;//***NUMERO DE IDENTIFICACION
            Cd_TXID1 = txtTipoIDOrg.Text;
            Id7 = txtNumCuentaDestino.Text;//***NUMERO DE CUENTA DE LA INSTITUCION RECEPTORA
            Prtry1 = txtCodTipoCtaDestino.Text;//***TIPO DECUENTA

            InstrInf = "DEPOSITO-" + lblCodigoDeposito.Text + "-Cajero : " + ((objUsario)Session["usuarios"]).SCodigoUser;

            sSoap.DepositoVentanilla(sMsgId, CreDtTm.ToString(), NbOfTxs, CtrlSum, SttlmMtd, CdBCE, BICFI1, Id1, BICFI2, EndToEndId,
                                     TxId, Ccy, IntrBkSttlmAmt, IntrBkSttlmDt.ToString(), ChrgBr, Nm, Id2, Cd_TXID, BICFI3, Id3, Id4,
                                     Prtry, BICFI4, Id5, Nm1, Id6, Cd_TXID1, Id7, Prtry1, InstrInf, ip, usuario,
                                     out MsgIdReq, out CreDtTmReq, out BICFIReq, out BICFIReq1, out OrgnIMsgId, out OrgnIMsgNmId,
                                     out GrpSTs, out TxSts, out AnyBIC, out Cd, out AddtlInf, out ClrSysRef);
            if (GrpSTs.Length == 0)
            {
                if (TxSts == "ACSP")
                {
                    OKMessageBox1.ShowMessage("La Transacción se realizo exitosamente...");
                }
                else
                {
                    OKMessageBox1.ShowMessage(AddtlInf, "MENSAJE WS TxSts : BCE");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(AddtlInf, "MENSAJE WS GrpSTs : BCE");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exceptio : CONSUMO DEPOSITO");
        }
    }

    public void VentanillaRetiro()
    {
        try
        {
            /*
             * MsgId = Este identificador se debe asignar de acuerdo con la especificación entregada en el documento "Especificacion Identificador Mensaje SNP.pdf".
             *         Identificador del Mensaje de punto a punto. Debe ser único por participante por cada período de tiempo y es 
             *         asignado por la institución que envía el mensaje.
             *         
             * CreDtTm = Fecha y Hora en la que se crea el mensaje en formato ISODateTime. 
             * 
             * sAuthstn_Prtry1
             * Prtry = Código o referencia de la persona (cajero de la Institución Ordenante) que recibe la transacción en la ventanilla.
               Uso: este campo puede ser usado para trazabilidad o auditoria de la transacción.
               Especifica la autorización, en forma de texto libre.

               sAuthstn_Prtry2
               Prtry = Código OTP que corresponde a la autorización que debe tener la persona que realiza el Retiro (One Time Password - Clave de una sola vez).
               Especifica la autorización, en forma de texto libre.

               NbOfTxs = Número de transacciones contenidas en el mensaje

               CtrlSum = Suma de todos los montos incluidos en el mensaje independientemente de la moneda de cada uno

               IntrBkSttlmDt = Si se envía la fecha en este campo, se tomará ésta como la fecha de la transacción 
                               y no deberá venir la fecha en el campo <DrctDbtTxInf><IntrBkSttlmDt>
                               Fecha en la cual el dinero pasa de la cuenta de la Institución Pagadora y llega a la cuenta 
                               de la Institución Cobradora


                ********Especifica los detalles de cómo se debe completar la liquidación entre la Institución que envía la tx y la que la recibe
                * 
                * sSttlmMtd
               SttlmMtd = Método usado para liquidar las instrucciones de pago


               *********Especifica el canal preacordado entre los agentes liquidadores a través del cual se procesará la instrucción de pago
               sClrSys_Cd
               Cd = Código predeterminado BCE de acuerdo con la Lista Externa ExternalCashClearingSystem1Code.
                    Código correspondiente al Banco Central del Ecuador como sistema liquidador.


               *********Entidad que envía el mensaje a la siguiente Entidad en la cadena de pagos.
               * sInstgAgt_FinInstnId_BICFI
               * BICFI = Código BIC de la Institución.
               *         Código asignado a una Institución Financiera por la Autoridad Registradora ISO 9362 como se describe en el ISO 9362 
               *         "Banking - Banking telecommunication messages - Business identifier code (BIC)" (Mensajes de telecomunicación Banco - Banco - Código Identificador de Negocios")
               *         
               * ******* Identifica una sucursal específica de una Institución Financiera.
                         Uso: Este componente debería ser usado en el caso en que la información de la identificación en el componente 
                         de la Institución Financiera no provea la identificación al nivel de la sucursal
                
                sInstgAgt_BrnchId_Id
                Id = Identificación única de una sucursal de una Institución Financiera

                ******** Entidad que recibe el mensaje de la Entidad previa en la cadena de pagos.
                * 
                * BICFI = Código BIC de la Institución.
                *         Código asignado a una Institución Financiera por la Autoridad Registradora ISO 9362 como se describe en el 
                *         ISO 9362 "Banking - Banking telecommunication messages - Business identifier code (BIC)" 
                *         (Mensajes de telecomunicación Banco - Banco - Código Identificador de Negocios")
                *
                * 
                **********Información correspondiente a las transacciones de débito directo (Retiro).
                *         Conjunto de elementos usados para referenciar una instrucción de pago
                *            
                * InstrId = Identificador Único Opcional de la Transacción.
                *           Puede ser usado como Referencia de la Transacción (Ejem: No. teléfono, No. Crédito, No. Contrato).
                *           Es asignado por el Cliente que genera la Transacción  (Entidad/Persona/Sistema Ordenante/Institución Cobradora).
                *           
                * EndToEndId = En el caso de Retiro de Ventanilla Compartida, en este campo se debe incluir la identificación 
                *              de la papeleta que llena el usuario para realizar la transacción.
                *              Identificador Único Principal Obligatorio de la Transacción que viaja sin cambios por toda la cadena de Pagos/Cobros
                *              Es asignado por el Cliente que genera la Transacción
                *              (Entidad/Persona/Sistema Ordenante/Institución Cobradora).
                *              
                * TxId = Identificador Único Financiero Obligatorio de la Transacción Original.
                *        Es asignado por la Institución Financiera Ordenante Original. 
                *        
                * IntrBkSttlmAmt = Monto a ser transferido entre las cuentas. 
                *                  Cantidad de dinero a mover entre el Agente que envía la transacción y el Agente que la recibe 
                *                  
                * ChrgBr = Especifica cuales Entidades deberán asumir las comisiones asociadas con el procesamiento de la transacción de pago                  
                * 
                * 
                * ********En el caso del Retiro de Ventanilla Compartida, el Creditor y el Debtor son la misma entidad/persona (el dueño de la cuenta).
                *         Persona natural o jurídica que solicita el Retiro de Ventanilla Compartida (Cliente Cobrador).
                *         Entidad o persona a la cual se le debe una cantidad de dinero.
                *         
                * Nm = Nombre de la Persona Natural o Jurídica.
                * 
                * 
                * *******Identificación única de una Entidad o Persona.
                *           Información de identificación para Persona Natural.
                *               Identificación única de una persona, como lo asigna una institución, usando un esquema de identificación
                *               
                * Id = Número de identificación de la Persona Natural.
                * 
                * 
                * *******Tipo de identificación.
                * 
                * Cd = Código del Tipo de Identificación de acuerdo con la Lista Externa 10-PersonIdentification.
                *      Código del tipo de identificación para Persona Natural.
                *      
                *      
                *******Conjunto de elementos usados para indicar cómo contactar la persona
                *      
                * MobNb = Información en formato ISO 20022 con 10 dígitos para el número celular así:+593-xxxxxxxxxx Valor por defecto +593-0000000000
                * 
                * 
                * ******Información correspondiente a la Institución Ordenante. Entidad Financiera a la que se acredita el dinero en el Banco Central del Ecuador.
                *       Identificación única y no ambigua de una Institución Financiera
                *       
                * BICFI = Código BIC de la Institución. Código asignado a una Institución Financiera por la Autoridad Registradora ISO 9362 
                *         como se describe en el ISO 9362 "Banking - Banking telecommunication messages - Business identifier code (BIC)" 
                *         (Mensajes de telecomunicación Banco - Banco - Código Identificador de Negocios")
                *         
                **********Identifica una sucursal específica de una Institución Financiera.
                *         Uso: Este componente debería ser usado en el caso en que la información de la identificación en el 
                *         componente de la Institución Financiera no provea la identificación al nivel de la sucursal
                *         
                * Id = Identificación única de una sucursal de una Institución Financiera.
                * 
                * 
                * ********Información de la Cuenta (en el Banco Central del Ecuador) perteneciente a la Institución Ordenante.
                *           Identificación única y no ambigua para la cuenta entre el dueño de la cuenta y el BCE.
                *               Identificación única de una cuenta, como la asigna el BCE, usando un esquema de identificación.
                *               
                * Id = Número de cuenta de la Institución Ordenante en el Banco Central.
                * 
                * 
                * 
                * *******Especifica la naturaleza o uso de la cuenta.
                * 
                * 
                * Prtry = Código del Tipo de Cuenta de acuerdo con la Lista Externa de Tipos de Cuenta.
                *         Tipo de Cuenta.
                *         
                *  Ccy = Identificación de la moneda de la cuenta de acuerdo con el Catálogo de Monedas y la especificación del ISO 4217.
                *        Identificación de la Moneda.  
                *  
                *  
                *  
                *        
                *********En el caso del Retiro de Ventanilla Compartida, el Creditor y el Debtor son la misma entidad/persona (el dueño de la cuenta).     
                *        Persona natural o jurídica que recibe el Retiro (Cliente Pagador).Persona que debe una cantidad de dinero al acreedor.
                * 
                * Nm = Nombre de la Persona Natural o Jurídica.
                * 
                * 
                * *********Identificación única de una Entidad o Persona.
                *            Información de identificación para Persona Natural.
                *               Identificación única de una persona, como lo asigna una institución, usando un esquema de identificación
                *               
                * Id = Número de identificación de la Persona Natural.
                * 
                * 
                * ********Tipo de identificación.
                * 
                * Cd = Código del Tipo de Identificación de acuerdo con la Lista Externa 10-PersonIdentification.
                *      Código del tipo de identificación para Persona Natural.
                *      
                ********Conjunto de elementos usados para indicar cómo contactar la persona
                * 
                * MobNb = Información en formato ISO 20022 con 10 dígitos para el número celular así: +593-xxxxxxxxxx Valor por defecto +593-0000000000
                *         Número Celular registrado por el Cliente en la Institución Financiera donde tiene la cuenta. 
                *         Colección de información que identifica el número de teléfono celular, como lo definen los servicios de telecomunicaciones
                *         
                *         
                **********Información de la Cuenta (en la Institución Receptora) perteneciente a la Persona Natural o Jurídica de la que se hace el Retiro (Cliente Pagador).
                * 
                * Id = Número de cuenta en la Institución Receptora de la Persona Natural o Jurídica que recibe la orden de cobro.
                * 
                * 
                * ********Especifica la naturaleza o uso de la cuenta.
                * 
                * Prtry = Código del Tipo de Cuenta de acuerdo con la Lista Externa de Tipos de Cuenta.
                *         Tipo de Cuenta.
                *         
                * Ccy = Identificación de la moneda de la cuenta de acuerdo con el Catálogo de Monedas y la especificación del ISO 4217.
                *       Identificación de la Moneda.
                *     
                *     
                *********Información correspondiente a la Institución Receptora.Entidad Financiera de la que se debita el dinero en el BCE.  
                *       
                * BICFI = Código BIC de la Institución. Código asignado a una Institución Financiera por la Autoridad Registradora ISO 9362 
                *         como se describe en el ISO 9362 "Banking - Banking telecommunication messages - Business identifier code (BIC)" 
                *         (Mensajes de telecomunicación Banco - Banco - Código Identificador de Negocios")
             */

            string sMsgId, sCreDtTm, sAuthstn_Prtry1, sAuthstn_Prtry2, sNbOfTxs, sCtrlSum, sIntrBkSttlmDt, sSttlmMtd, sClrSys_Cd,
                   sInstgAgt_FinInstnId_BICFI, sInstgAgt_BrnchId_Id, sInstdAgt_FinInstnId_BICFI, sInstrId;

            string sSecuencia, sMensaja, sEtiqueta;

            GeneraSecuencia(out sSecuencia, out sMensaja, out sEtiqueta);
            if (sMensaja.Length == 0)
            {
                if (sSecuencia.Length != 0)
                {
                    sSecuencia = sSecuencia.PadLeft(4, '0');
                }
                else
                {
                    OKMessageBox1.ShowMessage("No Existe la Secuencia para Generar el Deposito...");
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensaja, sEtiqueta);
                return;
            }

            sMsgId = txtCodTransaccion.Text + lblCodigoInsFinan.Text + System.DateTime.Now.ToString("yyyMMddHHmmssfff") + sSecuencia;
            sCreDtTm = System.DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");
            sAuthstn_Prtry1 = ((objUsario)Session["usuarios"]).SCodigoUser;//***PREGUNTAR
            sAuthstn_Prtry2 = ((objUsario)Session["usuarios"]).SCodigoUser;//***PREGUNTAR CLAVE OTP
            sNbOfTxs = "1";//***Numero Transaciones Contenidas en el Mensaje.
            sCtrlSum = txtValor.Text;
            sIntrBkSttlmDt = System.DateTime.Now.ToString("yyyy-MM-dd");
            sSttlmMtd = lblSttlmMtd.Text;//***PREDETERMINADO CLRG
            sClrSys_Cd = lblCD.Text;//*******PREDETERMINADO BCE
            sInstgAgt_FinInstnId_BICFI = lblCodigoInsFinan.Text;//*******ENTIDAD QUE EMITE OAAEECE1
            sInstgAgt_BrnchId_Id = ((objUsario)Session["usuarios"]).SCodSuc;//*****PREGUNTAR
            sInstdAgt_FinInstnId_BICFI = lblCodigoBICBCE.Text;//******RECIBE EL MENSAJE POR DEFECTO BCENECEQ;
            //sInstrId

            /*sSoap.RetiroVentanilla(sMsgId, sCreDtTm, sAuthstn_Prtry1, sAuthstn_Prtry2, sNbOfTxs, sCtrlSum, sIntrBkSttlmDt, sSttlmMtd, sClrSys_Cd,
                                   sInstgAgt_FinInstnId_BICFI, sInstgAgt_BrnchId_Id, sInstdAgt_FinInstnId_BICFI, sInstrId);*/
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : CONSUMO RETIRO");
        }
    }

    protected void txtNumCuenta_TextChanged(object sender, EventArgs e)
    {
        CuentasDatosSocio();
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/VentanillasCompartidas/VentanillasCompartidasDeposito.aspx");
    }

    protected void btnRegistrarPago_Click(object sender, EventArgs e)
    {
        //VentanillaRetiro();
        VentanillaDeposito();
    }

    protected void ddlTipoPersona_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodTipoPersona.Text = ddlTipoPersona.SelectedValue;
    }

    protected void ddlTipoIdOrg_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoIDOrg.Text = ddlTipoIdOrg.SelectedValue;
    }

    protected void ddlTipoCuentaOrigen_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodIdCuentaOrigen.Text = ddlTipoCuentaOrigen.SelectedValue;
    }

    protected void ddlCuentaDestino_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodTipoCtaDestino.Text = ddlCuentaDestino.Text;
    }

    protected void ddlInstitucion_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoInstitucion.Text = ddlInstitucion.SelectedValue;
    }

    protected void ddlTransaccion_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodTransaccion.Text = ddlTransaccion.SelectedValue;
    }
}