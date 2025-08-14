using CapaDatosObjetos;
using CapaDatosPagoServicios;
using CapaDeDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Web.Script.Serialization;
using System.Web.UI.WebControls;
using CapaDatosExtremeMediator;
using CapaDatosExtremeMediator.Modelos;
using CapaDatosExtremeMediator.Modelos.MunicipioMacas;
using System.Web;
using System.Configuration;
using CapaDeValidacion;

public partial class ReversoPagoServiciosEM_ReversoPagoServiciosEM : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "C_REVERSO_PAGOS_SERVI";
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
    string maquinaIP = ConfigurationManager.AppSettings["canalVentanilla"];
    clsValidacionConsultasEM ejecutaConsultasEM = new clsValidacionConsultasEM();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_OkButtonPressed);

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta, sSucursal;
            lblMensajes.Text = "";
            if (((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "ASIS_OPE" &&
                ((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "SUP_OPERA" &&
                ((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "JEF_AGEN" &&
                ((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "SUP_VENT")
            {
                OKMessageBox2.ShowMessage("Estimado usuario no tiene permisos para esta opción." + ((objUsario)Session["usuarios"]).SCodigoRol);
                return;
            }
            DataTable respuesta = institucionesReverso(out sMensajeError, out sEtiqueta);

            if (respuesta.Rows.Count > 0)
            {
                ddlInstituciones.DataSource = respuesta;
                ddlInstituciones.DataTextField = "Descripcion";
                ddlInstituciones.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage("No es posible conectar intentelo nuevamente", "Municipio de Macas Informa");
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
            btnAnularPago.Visible = false;
            divSucursales.Visible = false;
            divTipoBusqueda.Visible = false;

            //--SUP_OPERA: Supervisor de Operaciones
            //--ASIS_OPE: Asistente de operaciones
            //--JA JEFEAG JEF_AGEN: Jefe de Agencia
            //--SUP_VENT Supervisor de Ventanilla

            if (((objUsario)Session["usuarios"]).SCodigoRol == "SUP_OPERA" ||
                ((objUsario)Session["usuarios"]).SCodigoRol == "JEF_AGEN" ||
                ((objUsario)Session["usuarios"]).SCodigoRol == "SUP_VENT")
            {
                btnAnularPago.Visible = true;

                ddlSucursales.SelectedValue = ((objUsario)Session["usuarios"]).SCodSuc;
                ddlSucursales_SelectedIndexChanged(null, null);
            }

            if (((objUsario)Session["usuarios"]).SCodigoRol == "ASIS_OPE")
            {
                divTipoBusqueda.Visible = true;
                btnAnularPago.Visible = true;
                divSucursales.Visible = true;

                rblTipoBusqueda_SelectedIndexChanged(null, null);

            }
        }


    }
    void omb_OkButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/Default2.aspx");
    }
    private void ObtenerReverso(string sEntidadId, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sPVError, sError;
        try
        {
            DataSet ds = (new clsConsultaPagoServicios((objGeneral)Session["servidor"])).Contable(sEntidadId, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            if (ds.Tables[0].Rows[i]["COD_CONFIGURACION"].ToString() == "3")
                            {
                                lblCodigoProdReverso.Text = ds.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString();
                                lblCodigoTransaReverso.Text = ds.Tables[0].Rows[i]["CODIGO_TRANSACCION"].ToString();
                                lblCodigoConceptoReverso.Text = ds.Tables[0].Rows[i]["CODIGO_CONCEPTO"].ToString();
                            }
                        }
                    }
                    else
                    {
                        sEtiqueta = "MENSAJE_BD";
                        sMensajeError = "No existe configurado la información para el pago. Informar a Sistemas";

                    }
                }
                else
                {
                    sEtiqueta = "ERROR : DATOS CONTABILIDAD";
                    sMensajeError = sError;
                }
            }
            else
            {
                sEtiqueta = "MENSAJE BD : DATOS CONTABILIDAD";
                sMensajeError = sPVError;
            }

            DataSet dsCuentas = (new clsConsultaPagoServicios((objGeneral)Session["servidor"])).Cuentas("2",sEntidadId, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (dsCuentas.Tables[0].Rows.Count != 0)
                    {
                        lblCuentaDeposito.Text = dsCuentas.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString();
                    }
                    else
                    {
                        sEtiqueta = "MENSAJE";
                        sMensajeError = "No existe configurado la información para el pago. Informar a Sistemas";

                    }
                }
                else
                {
                    sEtiqueta = "ERROR : DATOS CONTABILIDAD";
                    sMensajeError = sError;
                }
            }
            else
            {
                sEtiqueta = "MENSAJE_BD : DATOS CONTABILIDAD";
                sMensajeError = sPVError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: ReversoPagoServicios.");

            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "INFORME AL SISTEMA";
        }
    }
    private void ObtenerCodigoReverso(string sCodigoIP, out string sMensajeError, out string sEtiqueta) 
    {
        string sPVError = ""; string sError = "";
        sMensajeError = ""; sEtiqueta = "";
        try
        {
            DataSet dsCuentas = (new clsConsultaPagoServicios((objGeneral)Session["servidor"])).CodigosMediator(sCodigoIP, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (dsCuentas.Tables[0].Rows.Count != 0)
                        lblCodigoReverso.Text = dsCuentas.Tables[0].Rows[0]["CODIGO_REVERSO"].ToString();
                    else
                    {
                        sEtiqueta = "MENSAJE";
                        sMensajeError = "No existe configurado codigos para el reverso. Informar a Sistemas";
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : DATOS CODIGOS MEDIATOR";
                    sMensajeError = sError;
                }
            }
            else
            {
                sEtiqueta = "MENSAJE_BD : DATOS CODIGOS MEDIATOR";
                sMensajeError = sPVError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            int linea = frame.GetFileLineNumber();
            

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: MunicipioMacasPago.");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR INFORMACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR INFORMACION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private DataTable institucionesReverso(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sPVError, sError;

        DataTable dtcuentas = new DataTable();

        dtcuentas.Columns.Add("Id");
        dtcuentas.Columns.Add("Descripcion");

        try
        {
            DataSet ds = (new clsConsultaPagoServicios((objGeneral)Session["servidor"])).Entidades(out sPVError, out sError);
            if (sError.Length == 0 && sPVError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    Session["respuestaEntidades"] = ds;
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        DataRow row = dtcuentas.NewRow();
                        row["Id"] = ds.Tables[0].Rows[i]["ID_ENTIDAD"].ToString();
                        row["Descripcion"] = ds.Tables[0].Rows[i]["NOMBRE_ENTIDAD"].ToString();
                        dtcuentas.Rows.Add(row);
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE";
                    sMensajeError = "No existe entidades parametrizadas";
                }
                return dtcuentas;
            }
            else
            {
                sEtiqueta = "MENSAJE_BD : CREDENCIALES";
                sMensajeError = sPVError;
                return null;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: ReversoPagoServicios.");

            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "INFORME AL SISTEMA";
            return null;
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
                ddlSucursales.DataTextField = "descripcion";
                ddlSucursales.DataValueField = "codigo_sucursal";
                ddlSucursales.DataSource = dt.Tables[0];
                ddlSucursales.DataBind();
                ddlSucursales_SelectedIndexChanged(null, null);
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
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: ReversoPagoServicios.");

            sEtiqueta = "Exception : SUCURSALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "INFORME AL SISTEMA";
        }
    }
    protected void ddlSucursales_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        txtCodigoSucursal.Text = ddlSucursales.SelectedValue;

        _ListaUsuarios(ddlSucursales.SelectedValue, out sMensajeError, out sEtiqueta); ;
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

    private void _ListaUsuarios(string sCodigoSucursal, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = ((new clsConsultaPagoServicios((objGeneral)Session["servidor"])).ListaUsuarios(((objUsario)Session["usuarios"]).SCodAge, sCodigoSucursal, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoRol, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlUsuarisoAgencias.DataValueField = "CODIGO_USUARIO";
                    ddlUsuarisoAgencias.DataTextField = "NOMBRES";

                    ddlUsuarisoAgencias.DataSource = ds.Tables[0];
                    ddlUsuarisoAgencias.DataBind();

                    ddlUsuarisoAgencias_SelectedIndexChanged(null, null);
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
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de obtener los usuarios. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: ReversoPagoServicios.");

            sEtiqueta = "Exception : LISTA USUARIOS";
            sMensajeError = "Ha ocurrido un error al momento de obtener los usuarios." + "<br>" +
                            "INFORME AL SISTEMA";

        }
    }
    protected void ddlUsuarisoAgencias_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoUsuarioAgencia.Text = ddlUsuarisoAgencias.SelectedValue;
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlSucursales.Enabled = false;
        ddlUsuarisoAgencias.Enabled = false;

        if (rblTipoBusqueda.SelectedValue == "S")
        {
            ddlSucursales.Enabled = true;
        }

        if (rblTipoBusqueda.SelectedValue == "U")
        {
            ddlSucursales.Enabled = true;
            ddlUsuarisoAgencias.Enabled = true;
        }
    }
    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        string sEntidadId = "";

        if (ddlInstituciones.SelectedValue == "-1")
        {
            OKMessageBox1.ShowMessage("Seleccionar la institucion para el reverso");
        }
        else
        {
            DataSet respuesta = (DataSet)Session["respuestaEntidades"];
            for (int i = 0; i < respuesta.Tables[0].Rows.Count; i++)
            {
                if (respuesta.Tables[0].Rows[i]["NOMBRE_ENTIDAD"].ToString() == ddlInstituciones.SelectedValue)
                    sEntidadId = respuesta.Tables[0].Rows[i]["ID_ENTIDAD"].ToString();
            }
            lblentidad.Text = sEntidadId;
            ObtenerCodigoReverso(sEntidadId, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            ObtenerReverso(sEntidadId, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            ListaTrasacciones(sEntidadId, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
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

    private void ListaTrasacciones(string sEntidadId, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsConsultaPagoServicios(objGen)).listaTransacciones(((objUsario)Session["usuarios"]).SCodigoRol, ddlUsuarisoAgencias.SelectedValue, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                     ddlSucursales.SelectedValue, sEntidadId, rblTipoBusqueda.SelectedValue, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdRegistroPagos.DataSource = ds.Tables[0];
                    grdRegistroPagos.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : TRANSACCIONES MCUE";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : TRANSACCIONES MCUE";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de obtener la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: ReversoPagoServicios.");

            sEtiqueta = "Exception : TRANSACCIONESS";
            sMensajeError = "Ha ocurrido un error al momento de obtener la información." + "<br>" +
                            "INFORME AL SISTEMA";
        }
    }

    protected void grdRegistroPagos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "verPago")
        {
            string sPVError, sError;
            //lblMensajes.Text = "";
            try
            {
                for (int i = 0; i < grdRegistroPagos.Rows.Count; i++)
                    grdRegistroPagos.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdRegistroPagos.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                lblSecuenciaPago.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblSecuenciaPago")).Text;
                lblCodigoTRXComisionOT.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblCodigoMovimientoOT")).Text;
                lblCodigoUsuarioTrx.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblCodigoUsuario")).Text;
                lblCodigoSucursalTrx.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblCodigoSucursal")).Text;
                lblCodigoAgenciaTrx.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblCodigoAgencia")).Text;
                lblCodigoFechaSrp.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblFechaSrp")).Text;
                lblCodigoEntidad.Text = ((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblEntidad")).Text;
                
                string format = "dd/MM/yyyy";
                DateTime dateTime = DateTime.Parse(lblCodigoFechaSrp.Text);
                string formatoFinal = dateTime.ToString("dd/MM/yyyy");                

                DataSet ds = ((new clsConsultaPagoServicios((objGeneral)Session["servidor"])).DatosImpresion(((Label)grdRegistroPagos.Rows[sNUMROW].FindControl("lblSecuenciaPago")).Text, out sPVError, out sError));
                if (sError.Length == 0)
                {
                    if (sPVError.Length == 0)
                    {
                        txtIdentificacion.Text = ds.Tables[0].Rows[0]["id_contribuyente"].ToString();
                        lblIdentificacionContribuyente.Text = ds.Tables[0].Rows[0]["id_contribuyente"].ToString();
                        lblNombreContribuyente.Text = ds.Tables[0].Rows[0]["nombre_contribuyente"].ToString();
                        lblCodigoSocio.Text = ds.Tables[0].Rows[0]["codigo_socio"].ToString();
                        ddlSocio.SelectedValue = ds.Tables[0].Rows[0]["es_socio"].ToString();
                        txtTelefono.Text = ds.Tables[0].Rows[0]["telefono"].ToString();
                        txtEmail.Text = ds.Tables[0].Rows[0]["e_mail"].ToString();

                        txtIDPersonaRealiTRX.Text = ds.Tables[0].Rows[0]["cedula_realiza_transa"].ToString();
                        txtNombrePerRealTRX.Text = ds.Tables[0].Rows[0]["nombre_realiza_transa"].ToString();

                        txtIdPropietario.Text = ds.Tables[0].Rows[0]["id_propietario"].ToString();
                        txtPropietario.Text = ds.Tables[0].Rows[0]["nombre_propietario"].ToString();

                        txtTotalRubros.Text = ds.Tables[0].Rows[0]["total_rubros"].ToString();
                        txtValorComision.Text = ds.Tables[0].Rows[0]["comision"].ToString();
                        txtTotalPagar.Text = ds.Tables[0].Rows[0]["total_pagar"].ToString();
                        txtValorRecibido.Text = ds.Tables[0].Rows[0]["total_pagar"].ToString();

                        lbltipoPago.Text = ds.Tables[0].Rows[0]["tipo_pago"].ToString();

                        if (lblentidad.Text.Equals("111"))
                        {
                            // Suponiendo que la tabla tiene una columna llamada "multa"
                            DataTable table = ds.Tables[1];

                            // Crear una nueva tabla para almacenar los datos modificados
                            DataTable modificacion = table.Clone(); // Clona la estructura del DataTable original

                            // Asegúrate de que la nueva columna sea de tipo string
                            modificacion.Columns["MULTA"].DataType = typeof(string);

                            foreach (DataRow row in table.Rows)
                            {
                                // Crear una nueva fila
                                DataRow newRow = modificacion.NewRow();
                                // Copiar todas las columnas
                                newRow.ItemArray = row.ItemArray.Clone() as object[];
                                // Modificar la columna "multa" para que sea una cadena
                                newRow["MULTA"] =  "Año " + row["MULTA"].ToString() ;
                                // Agregar la fila modificada a la nueva tabla
                                modificacion.Rows.Add(newRow);
                            }

                            // Asignar la nueva tabla al GridView
                            grdDetallePagos.DataSource = modificacion;
                            grdDetallePagos.DataBind();
                        }
                        else
                        {
                            grdDetallePagos.DataSource = ds.Tables[1];
                            grdDetallePagos.DataBind();

                        }


                        grdDetallePagos.Visible = true;
                        btnAnularPago.Visible = true;

                        txtObservaciones.Text = null;
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DETALLE", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DETALLE");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DETALLE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DETALLE");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                DataSet dtReversoPermitido = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select count(*) as contador from capta_cierre_recaudacion_ip cc where cc.codigo_ip='" + lblCodigoEntidad.Text + "' and trunc(cc.fecha_sistema_cierre)='" + formatoFinal + "' ", out sError));
                if (dtReversoPermitido != null)
                {                    
                    string resp = dtReversoPermitido.Tables[0].Rows[0]["contador"].ToString();
                    if (resp.Equals("1"))
                    {
                        btnAnularPago.Visible = false;
                        OKMessageBox1.ShowMessage("No se puede realizar el REVERSO porque ya existe un cierre de caja");
                    }
                    else {
                        btnAnularPago.Visible = true;
                        ModalPopupExtender.Show();
                    }

                    
                }
                else {
                    
                }

                
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);
                int linea = frame.GetFileLineNumber();

                log.Error("Ha ocurrido un error ver la información del pago. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: ReversoPagoServicios.");
                /*OKMessageBox1.ShowMessage("Ha ocurrido un error ver la información del pago." + "<br>" +
                                          "INFORMAR AL SISTEMA: ", "Exception : VER PAGO");*/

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
    public String encriptarJson(Object clase)
    {

        var sDatosTransaccion = new JavaScriptSerializer().Serialize(clase);
        var plainTextBytesTran = System.Text.Encoding.UTF8.GetBytes(sDatosTransaccion);
        string JsonDatosTransaccion = System.Convert.ToBase64String(plainTextBytesTran);

        return JsonDatosTransaccion;
    }
    protected void btnAnulaPago_Click(object sender, EventArgs e)
    {
        string dtParametrosJson, sTipoID = "", datosTransaRevePago, datosComision, datosTransaccion, datosReverso, sMsgErr, sRespCode, sRespuesta, datosNotaCreditoString, 
            sSecuencia, sRespuestaReverso, sMappedRespCode, sMensajeCore;
        string sEntidadId = "", sActionCode = "", stipoReverso = "";
        ReversoMacas reveMacas = new ReversoMacas();
        try
        {
            if (txtObservaciones.Text.Length < 5)
            {
                lblMensaje.ForeColor = System.Drawing.Color.DarkRed;
                lblMensaje.Text = "Tiene que ingresar la observaciones del reverso.";
                ModalPopupExtender.Show();
                return;
            }
            ////----FIN RUBROS
            

            if (ddlInstituciones.SelectedValue != "")
            {
                DataSet respuestaEntidades = (DataSet)Session["respuestaEntidades"];
                for (int i = 0; i < respuestaEntidades.Tables[0].Rows.Count; i++)
                {
                    if (respuestaEntidades.Tables[0].Rows[i]["NOMBRE_ENTIDAD"].ToString() == ddlInstituciones.SelectedValue)
                        sEntidadId = respuestaEntidades.Tables[0].Rows[i]["ID_ENTIDAD"].ToString();
                }
            }

            if (lblIdentificacionContribuyente.Text.Length == 10)
                sTipoID = "C";

            if (lblIdentificacionContribuyente.Text.Length == 13)
                sTipoID = "R";

            if (sTipoID.Length == 0)
            {
                lblMensaje.ForeColor = System.Drawing.Color.DarkRed;
                lblMensaje.Text = "No existe el tipo de identificación del contribuyente.";
                ModalPopupExtender.Show();
                return;
            }

            if (lblCodigoProdReverso.Text.Length == 0 || lblCodigoTransaReverso.Text.Length == 0 || lblCodigoConceptoReverso.Text.Length == 0)
            {
                lblMensaje.ForeColor = System.Drawing.Color.DarkRed;
                lblMensaje.Text = "No existe la configuración para realizar el reverso.";
                ModalPopupExtender.Show();
                return;
            }



            if (lblCodigoTRXComisionOT.Text.Length == 0)
            {
                lblMensaje.ForeColor = System.Drawing.Color.DarkRed;
                lblMensaje.Text = "No existe el código para anular la transacción.";
                ModalPopupExtender.Show();
                return;
            }
            //--Datos Anulacion--
            if (lblCodigoUsuarioTrx.Text.Length == 0 || lblCodigoSucursalTrx.Text.Length == 0 || lblCodigoAgenciaTrx.Text.Length == 0)
            {
                lblMensaje.ForeColor = System.Drawing.Color.DarkRed;
                lblMensaje.Text = "No existe los datos de usuario de la transacción.";
                ModalPopupExtender.Show();
                return;
            }

            List<rubrosReversar> sParametrosRubrosReve = new List<rubrosReversar>();

            if (lblentidad.Text.Equals("106"))
            {
                sParametrosRubrosReve.Add(new rubrosReversar()
                {
                    SolicitudId = ((Label)grdDetallePagos.Rows[0].FindControl("lblSolicitudIDGRDDETPAG")).Text,
                    solicitudPago = txtIdPropietario.Text,
                    Motivo = txtObservaciones.Text
                });
            }else if (lblentidad.Text.Equals("111"))
            {
                for (int i=0; i < grdDetallePagos.Rows.Count; i++) 
                {
                    rubrosReversar obj = new rubrosReversar();

                    obj.SolicitudId = ((Label)grdDetallePagos.Rows[i].FindControl("lblClaveCatastralGRDDETPAG")).Text;
                    obj.solicitudPago = txtIdPropietario.Text;
                    obj.Motivo = ((Label)grdDetallePagos.Rows[i].FindControl("lblMultaGRDDETPAG")).Text.Replace("Año", "").Trim();
                    // Agregar el objeto rubrosPagar a la lista
                    sParametrosRubrosReve.Add(obj);

                }


                /*sParametrosRubrosReve.Add(new rubrosReversar()
                {
                    SolicitudId = ((Label)grdDetallePagos.Rows[0].FindControl("lblClaveCatastralGRDDETPAG")).Text,
                    solicitudPago = txtIdPropietario.Text,
                    Motivo = txtObservaciones.Text
                });*/
            }
            else
            {
                for (int i = 0; i < grdDetallePagos.Rows.Count; i++)
                {
                    sParametrosRubrosReve.Add(new rubrosReversar()
                    {
                        SolicitudId = ((Label)grdDetallePagos.Rows[i].FindControl("lblSolicitudIDGRDDETPAG")).Text,
                        solicitudPago = lblSecuenciaPago.Text,
                        Motivo = txtObservaciones.Text
                    });
                }

            }          



        
            reveMacas.rubrosReve = sParametrosRubrosReve;
            dtParametrosJson = encriptarJson(reveMacas);

            DatosTransaRevePago sdatosTransaRP = new DatosTransaRevePago();
            sdatosTransaRP.sAccion = "REVERSO";
            sdatosTransaRP.sCodigoEmpresa = ((objUsario)Session["usuarios"]).SCodigoEmp;
            sdatosTransaRP.sCodigoMoneda = "1";
            sdatosTransaRP.sCodigoTipoCliente = "1";
            sdatosTransaRP.sCodigoSucursal = ((objUsario)Session["usuarios"]).SCodSuc;
            sdatosTransaRP.sCodigoAgencia = ((objUsario)Session["usuarios"]).SCodAge;
            sdatosTransaRP.sCodigoProductoTN = lblCodigoProdReverso.Text;
            sdatosTransaRP.sCodigoTransaccionTN = lblCodigoTransaReverso.Text;
            sdatosTransaRP.sCodigoConceptoTN = lblCodigoConceptoReverso.Text;
            sdatosTransaRP.sCuentaBancos = "";
            sdatosTransaRP.sNumeroCuenta = lblCuentaDeposito.Text;
            sdatosTransaRP.sIdentificacion = ""; //NO OLVIDAR SE DEBE COLOCAR AQUIIII
            sdatosTransaRP.sNumeroComprobante = lblSecuenciaPago.Text;
            sdatosTransaRP.sValorEfectivo = txtTotalRubros.Text;
            sdatosTransaRP.sValorCheque = "0";
            sdatosTransaRP.sObservaciones = "Contribuyente: " + lblNombreContribuyente.Text + " ID: " + lblIdentificacionContribuyente.Text + " Secuencia Reverso: " + lblSecuenciaPago.Text;
            sdatosTransaRP.sNombreMaquina = ((objUsario)Session["usuarios"]).SNombreMaquina;
            sdatosTransaRP.sCodigoUsuario = ((objUsario)Session["usuarios"]).SCodigoUser;  //Usuario Cajera
            sdatosTransaRP.sCedulaPersonaRealizaTransa = txtIDPersonaRealiTRX.Text;
            sdatosTransaRP.sNombrePersonaRealizaTransa = txtNombrePerRealTRX.Text;
            sdatosTransaRP.sValorTransaCodDesglose = "0";
            datosTransaRevePago = encriptarJson(sdatosTransaRP);

            DatosComision sdatosComision = new DatosComision();
            sdatosComision.sCodigoOTTransaccionesOT = "-1";
            sdatosComision.sCodigoConceptoOT = "0";
            sdatosComision.sCuentaBancosOT = "N";
            sdatosComision.sNumeroComprobanteOT = lblSecuenciaPago.Text;
            sdatosComision.sValorEfectivoOT = txtValorComision.Text;
            sdatosComision.sValorChequeOT = "0";
            sdatosComision.sObservacionesOT = "Contribuyente: " + lblNombreContribuyente.Text + " ID: " + lblIdentificacionContribuyente.Text + " Secuencia Reverso: " + lblSecuenciaPago.Text;
            sdatosComision.sCodigoSucursalDestinoOT = ((objUsario)Session["usuarios"]).SCodSuc;
            sdatosComision.sCodTransaOTElimina = lblCodigoTRXComisionOT.Text;
            sdatosComision.dtDineroOT = null;
            if (txtValorComision.Text == "0.00")
                sdatosComision.sExclusivoComision = "1";
            else
                sdatosComision.sExclusivoComision = "0";
            datosComision = encriptarJson(sdatosComision);

            DatosTransaccion sdatosTransa = new DatosTransaccion();
            //  sdatosTransa.sParametrosJSON = dtParametrosJson;
            sdatosTransa.sTipoID = sTipoID;
            sdatosTransa.sIDContribuyente = lblIdentificacionContribuyente.Text;
            sdatosTransa.sNombreContribuyente = lblNombreContribuyente.Text;
            sdatosTransa.sEsSocio = ddlSocio.SelectedValue;
            sdatosTransa.sCodigoSocio = lblCodigoSocio.Text.Length == 0 ? "0" : lblCodigoSocio.Text;
            sdatosTransa.sPorcentajeIVA = "";
            sdatosTransa.sTotalRubros = txtTotalRubros.Text;
            sdatosTransa.sTotalPagar = txtTotalPagar.Text;
            sdatosTransa.sPlataforma = "V";
            sdatosTransa.sTelefonoContribuyente = txtTelefono.Text;
            sdatosTransa.sEmailContribuyente = txtEmail.Text;
            sdatosTransa.dsRubros = ""; //VERIFICAR QUE SE PONEEE
            sdatosTransa.sObservacionesAnula = txtObservaciones.Text;
            sdatosTransa.sSecuencia = lblSecuenciaPago.Text;
            sdatosTransa.sCodigoIP = sEntidadId; //verificar
            sdatosTransa.sCanal = "2"; //verificar
            datosTransaccion = encriptarJson(sdatosTransa);

            DatosReverso sdatosReverso = new DatosReverso();
            sdatosReverso.sCodigoUsuarioTransaccion = lblCodigoUsuarioTrx.Text;
            sdatosReverso.sCodigoSucursalTransaccion = lblCodigoSucursalTrx.Text;
            sdatosReverso.sCodigoAgenciaTransaccion = lblCodigoAgenciaTrx.Text;
            datosReverso = encriptarJson(sdatosReverso);



            if (lbltipoPago.Text.Equals("D"))
            {
                //Info entidad
                string lblNombreEntidad = "", lblIdentificacionEntidad = "";

                //mensaje de error
                string sMensajeError = "", sEtiqueta = "";

                ejecutaConsultasEM.getInfoEntidad(lblentidad.Text, out lblNombreEntidad, out lblIdentificacionEntidad, out sMensajeError, out sEtiqueta, (objGeneral)Session["servidor"]);
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }

                DatosNotaCredito datosNotaCredito = new DatosNotaCredito();
                datosNotaCredito.sCodigoProductoNC = "";
                datosNotaCredito.sCodigoTransaccionNC = "";
                datosNotaCredito.sCodigoConceptoNC = "";
                datosNotaCredito.sNumeroCuentaNC = lblCuentaDeposito.Text; // |CUEN_NUMERO_CUENTA info cuentas
                datosNotaCredito.sIdentificacionEmpresaNC = lblIdentificacionEntidad; // IDENTIFICACION
                datosNotaCredito.sObservacionesNC = "Contribuyente: " + txtNombrePerRealTRX.Text + " ID: " + txtIDPersonaRealiTRX.Text + " Secuencia Pago: " + lblSecuenciaPago.Text;
                datosNotaCreditoString = encriptarJson(datosNotaCredito);

                new clsPagosReverso((objGeneral)Session["servidor"]).pagoDebitoCuenta(maquinaIP, lblCodigoReverso.Text, "5000",
                                                                          "3000", datosTransaRevePago, datosComision, datosTransaccion, datosNotaCreditoString,
                                                                          dtParametrosJson, "", lblSecuenciaPago.Text, Convert.ToDouble(txtTotalPagar.Text), ((objUsario)Session["usuarios"]).SCodigoUser, lblSecuenciaPago.Text,
                                                                          out sActionCode, out sMappedRespCode, out sRespuesta, out sSecuencia, out sRespuestaReverso,
                                                                          out sMsgErr, out sRespCode, out sMensajeCore);
            }
            else
            {
                new clsPagosReverso((objGeneral)Session["servidor"]).pagoRevEntidades(maquinaIP, lblCodigoReverso.Text, "2000",
                                                                           "3000", datosTransaRevePago, datosComision, datosTransaccion, datosReverso, "", "", "",
                                                                           dtParametrosJson, lblSecuenciaPago.Text, Convert.ToDouble(txtTotalPagar.Text), ((objUsario)Session["usuarios"]).SCodigoUser, lblSecuenciaPago.Text,
                                                                           out sActionCode, out sMappedRespCode, out sRespuesta, out sSecuencia, out sRespuestaReverso, 
                                                                           out sMsgErr, out sRespCode, out sMensajeCore);

            }

            if (sRespCode == "0")
            {
                if (sMensajeCore == "TRANSACCION OK")
                {
                    btnAnularPago.Enabled = false;
                    lblMensaje.ForeColor = System.Drawing.Color.DarkGreen;
                    lblMensaje.Text = "El reverso se realizo exitosamente";
                    ModalPopupExtender.Show();
                }
                else
                {
                    log.Error("Ha ocurrido un error al momento de registrar el reverso: " + sMsgErr + " Proyecto: ReversoPagoServiciosEM");
                    OKMessageBox1.ShowMessage("Ocurrio un error, INFORMAR AL SISTEMA", "ERROR");
                    lblMensaje.ForeColor = System.Drawing.Color.DarkRed;
                    lblMensaje.Text = "Ha ocurrido un error al momento de registrar el reverso";
                    ModalPopupExtender.Show();
                }
            }
            else
            {
                log.Error("Ha ocurrido un error al momento de registrar el reverso: "+sMsgErr+" Proyecto: ReversoPagoServiciosEM");
                OKMessageBox1.ShowMessage("Ocurrio un error, INFORMAR AL SISTEMA", "ERROR");
            }           
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de anular el pago. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: ReversoPagoServicios.");

            lblMensaje.ForeColor = System.Drawing.Color.DarkRed;
           /* lblMensaje.Text = "Exception : ANULAR PAGO <br> Ha ocurrido un error al momento de anular el pago." + "<br>" +
                                  "INFORMAR AL SISTEMA: ";*/
            ModalPopupExtender.Show();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ANULAR PAGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : ANULAR PAGO";

                return;
            }
            else
            {

                lblMensaje.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }

}
