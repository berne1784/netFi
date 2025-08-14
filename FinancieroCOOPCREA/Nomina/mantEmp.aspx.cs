using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using CapaDeDatosNomina;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatos;
using System.Data;
using CapaDatosObjetos;
using System.IO;
using CapaDeDatosImagenes;
using System.Diagnostics;
using CapaDeValidacion;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Net;
using System.Runtime.Remoting;
using CapaDeDatosLDAP;
using CapaDeDatosContabilidad;
using Image = iTextSharp.text.Image;
using System.Web.Routing;
using System.Text;
using ListItem = System.Web.UI.WebControls.ListItem;
using CapaDeDatosActivosFijos;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sPVError, sMensaje, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    string Sysdate = System.DateTime.Now.ToString("dd/MM/yyyy");

    const string sCodigoOpcion = "NOM_INFO_EMPL";
    const string sSubCodigo = "DOC_INFO_EMPL";
    const string CODIGO_OPCION = "NOM_INFO_EMPL";

    r2d2 r = new r2d2();

    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptResourceDefinition myScriptResDef = new ScriptResourceDefinition();
        myScriptResDef.Path = "~/jquery/jquery-1.8.2.js";
        myScriptResDef.DebugPath = "~/jquery/jquery-1.8.2.js";
        myScriptResDef.CdnPath = "http://ajax.microsoft.com/ajax/jQuery/jquery-1.8.2.min.js";
        myScriptResDef.CdnDebugPath = "http://ajax.microsoft.com/ajax/jQuery/jquery-1.8.2.js";
        ScriptManager.ScriptResourceMapping.AddDefinition("jquery", null, myScriptResDef);


        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);

        SINOMessageBox3.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI3ButtonPressed);
        SINOMessageBox3.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO3ButtonPressed);

        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_OK2ButtonPressed);

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "ACORDEON", "CargarAcordeon();", true);
        }


        if (!IsPostBack)
        {

            obtenerActividadCargoIIES();
            string sMensajeError, sEtiqueta;

            TabContainer1.ActiveTabIndex = 0;
            TabContainer2.ActiveTabIndex = 0;
            // Cargar de GRIDVIEWS
            #region
            grdEstudiosSuperiores.DataSource = null;
            grdEstudiosSuperiores.DataBind();

            grdEstudiosAdicionales.DataSource = null;
            grdEstudiosAdicionales.DataBind();

            grdHistorialLaboral.DataSource = null;
            grdHistorialLaboral.DataBind();

            grdReferenciasPersonales.DataSource = null;
            grdReferenciasPersonales.DataBind();

            grdDatosHijos.DataSource = null;
            grdDatosHijos.DataBind();

            grdBienesEfectivo.DataSource = null;
            grdBienesEfectivo.DataBind();

            grdPasivos.DataSource = null;
            grdPasivos.DataBind();

            grdTarjetasCredito.DataSource = null;
            grdTarjetasCredito.DataBind();

            grdBienesInmuebles.DataSource = null;
            grdBienesInmuebles.DataBind();

            grdBienesMuebles.DataSource = null;
            grdBienesMuebles.DataBind();
            #endregion
            //Fin Cargar de GRIDVIEWS

            //DATATABLES
            #region
            dsNominas.dtNominaEstudiosSuperioresDataTable dtEstudiosSuperiores = new dsNominas.dtNominaEstudiosSuperioresDataTable();

            ViewState.Add("EstudiosSuperiores", dtEstudiosSuperiores);
            grdEstudiosSuperiores.DataSource = dtEstudiosSuperiores;
            grdEstudiosSuperiores.DataBind();
            lblEstudiosSuperiores.Text = "NEW";


            dsNominas.dtNominaEstudiosAdicionalesDataTable dtEstudiosAdicionales = new dsNominas.dtNominaEstudiosAdicionalesDataTable();

            ViewState.Add("EstudiosAdicionales", dtEstudiosAdicionales);
            grdEstudiosAdicionales.DataSource = dtEstudiosAdicionales;
            grdEstudiosAdicionales.DataBind();
            lblEstudiosAdicionales.Text = "NEW";


            dsNominas.dtHistorialLaboralDataTable dtHistoLab = new dsNominas.dtHistorialLaboralDataTable();

            ViewState.Add("HistorialLaboral", dtHistoLab);
            grdHistorialLaboral.DataSource = dtHistoLab;
            grdHistorialLaboral.DataBind();
            lblHistorialLaboral.Text = "NEW";

            dsNominas.dtReferenciasPersonalesDataTable dtRefPersonales = new dsNominas.dtReferenciasPersonalesDataTable();

            ViewState.Add("RefPersonales", dtRefPersonales);
            grdReferenciasPersonales.DataSource = dtRefPersonales;
            grdReferenciasPersonales.DataBind();
            lblRefPersonales.Text = "NEW";

            dsNominas.dtNominaDatosHijosDataTable dtDatosHijos = new dsNominas.dtNominaDatosHijosDataTable();

            ViewState.Add("DatosHijos", dtDatosHijos);
            grdDatosHijos.DataSource = dtDatosHijos;
            grdDatosHijos.DataBind();
            lblDatosHijos.Text = "NEW";

            dsNominas.dtNominaBienInmDataTable dtBienInm = new dsNominas.dtNominaBienInmDataTable();

            ViewState.Add("BienesInmuebles", dtBienInm);
            grdBienesInmuebles.DataSource = dtBienInm;
            grdBienesInmuebles.DataBind();
            lblBienesInmuebles.Text = "NEW";

            dsNominas.dtNominaBienMuebDataTable dtBienMueble = new dsNominas.dtNominaBienMuebDataTable();

            ViewState.Add("BienesMuebles", dtBienMueble);
            grdBienesMuebles.DataSource = dtBienMueble;
            grdBienesMuebles.DataBind();
            lblBienesMuebles.Text = "NEW";

            dsNominas.dtNominaEfectivoDataTable dtEfectivo = new dsNominas.dtNominaEfectivoDataTable();

            ViewState.Add("Efectivo", dtEfectivo);
            grdBienesEfectivo.DataSource = dtEfectivo;
            grdBienesEfectivo.DataBind();
            lblBienesEfectivo.Text = "NEW";

            dsNominas.dtNominaPasivoDataTable dtPasivo = new dsNominas.dtNominaPasivoDataTable();

            ViewState.Add("Pasivo", dtPasivo);
            grdPasivos.DataSource = dtPasivo;
            grdPasivos.DataBind();
            lblPasivos.Text = "NEW";

            dsNominas.dtNominaTarCredDataTable dtTarCred = new dsNominas.dtNominaTarCredDataTable();

            ViewState.Add("TarjetasCredito", dtTarCred);
            grdTarjetasCredito.DataSource = dtTarCred;
            grdTarjetasCredito.DataBind();
            lblTarCred.Text = "NEW";
            #endregion
            //FIN DATATABLES

            #region
            CargarProfesiones();//
            CargarInstruccion();//
            CargarTipoId();//
            CargarEstadoCivil();//
            CargarTipoTiempo();//
            CargarTipoEmpleado();//
            CargarCodigoEstado();//
            CargarTipoPropiedad();//
            ListarDepartamento();//
            CargarCodigoEstudio();//
            GenCodEmp();//
            ListarCodParentesco();//
            #endregion

            string sAnio;
            txtFechaIngreso.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            //txtFechaSalida.Text = System.DateTime.Now.AddYears(2).ToString();

            txtLatitud.Text = "0";
            txtLongitud.Text = "0";

            txtCodigoSucursalLabora.Enabled = false;
            txtCodigoJefeInmediato.Enabled = false;

            OficinaLabora(out sMensajeError, out sEtiqueta);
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
            obtenerAgencias();

            txtFecIniViveEmp.CalendarDate = System.DateTime.Now;

            chkHabEspeciales_CheckedChanged(null, null);

            pnlBuscaEmpleados.Visible = false;
            chkModificaInfoCA_CheckedChanged(null, null);
            chkModificaInfoEncargos_CheckedChanged(null, null);
            chkModificaClimaLaboral_CheckedChanged(null, null);
            chkModificaDesempeno_CheckedChanged(null, null);
            chkModificaAmonestaciones_CheckedChanged(null, null);
            chckAplicaBonificacion_CheckedChanged(null, null);

            #region VACACIONES NUEVO FORMATO
            string mensajeError, etiqueta;
            listaEstSuperiores(out mensajeError, out etiqueta);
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

            TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            dsNominas.dtNominaCapacitacionesDataTable dtCapacitaciones = new dsNominas.dtNominaCapacitacionesDataTable();

            ViewState.Add("Capacitaciones", dtCapacitaciones);
            grdCapacitaciones.DataSource = dtCapacitaciones;
            grdCapacitaciones.DataBind();
            lblNewCapacitaciones.Text = "NEW";
            #endregion
        }

        //ClientScript.RegisterStartupScript(this.GetType(), "myScript", "mostrarInputFileModificado(1);", true);
    }

    private void VerificaActivosBienes(string sCodigoEmpleado, out string sActivosAsignados, out string sBienesAsignados,
                                       out string sActivosPendiente, out string sBienesPendientes, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        sActivosAsignados = "";
        sBienesAsignados = "";
        sActivosPendiente = "";
        sBienesPendientes = "";


        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).VerificaActivosAsignados(sCodigoEmpleado, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    sActivosAsignados = ds.Tables[0].Rows[0]["activos_asignados"].ToString();
                    sBienesAsignados = ds.Tables[0].Rows[0]["bienes_control_asignados"].ToString();
                    sActivosPendiente = ds.Tables[0].Rows[0]["activos_pendientes"].ToString();
                    sBienesPendientes = ds.Tables[0].Rows[0]["bienes_control"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : VERIFICA ACTIVOS ASIGNADOS";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR: VERIFICA ACTIVOS ASIGNADOS";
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

            sEtiqueta = "Exception : VERIFICA ACTIVOS ASIGNADOS";
            sMensajeError = "Ha ocurrido un error al momento de verificar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    public void CargarCuentasEmpleados(string sCodigoSocio, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).CuentasEmpleado(((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoSocio, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlCuentaAhorros.DataValueField = "CUEN_NUMERO_CUENTA";
                    ddlCuentaAhorros.DataTextField = "CUEN_NUMERO_CUENTA";

                    ddlCuentaAhorros.DataSource = ds.Tables[0];
                    ddlCuentaAhorros.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : CUENTAS DEL SOCIO";
                    sMensajeError = "";
                }
            }
            else
            {
                sEtiqueta = "ERROR : CUENTAS DEL SOCIO";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            txtCodSocio.Text = null;
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : CUENTAS DEL SOCIO";
            sMensajeError = "Ha ocurrido un error al momento de recuperar las cuentas del socio..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    public void OficinaLabora(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListaOficinaLabora(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlSucursalLabora.DataValueField = "CODIGO_SUCURSAL";
                    ddlSucursalLabora.DataTextField = "DESCRIPCION";

                    ddlSucursalLabora.DataSource = ds.Tables[1];
                    ddlSucursalLabora.DataBind();

                    ddlSucursalLabora_SelectedIndexChanged(null, null);

                    ddlSucursalesDesem.DataValueField = "CODIGO_SUCURSAL";
                    ddlSucursalesDesem.DataTextField = "DESCRIPCION";

                    ddlSucursalesDesem.DataSource = ds.Tables[1];
                    ddlSucursalesDesem.DataBind();

                    ddlSucursalEvaluaciones.DataValueField = "CODIGO_SUCURSAL";
                    ddlSucursalEvaluaciones.DataTextField = "DESCRIPCION";

                    ddlSucursalEvaluaciones.DataSource = ds.Tables[1];
                    ddlSucursalEvaluaciones.DataBind();

                    //--


                    ddlJefeInmediato.DataValueField = "CODIGO_CARGO";
                    ddlJefeInmediato.DataTextField = "DESCRIPCION";

                    ddlJefeInmediato.DataSource = ds.Tables[0];
                    ddlJefeInmediato.DataBind();


                    ListItem listItem = new ListItem("SIN CARGO", "0");
                    ddlJefeInmediato.Items.Add(listItem);

                    ddlJefeInmediato_SelectedIndexChanged(null, null);

                    ddlCargoActual.DataValueField = "CODIGO_CARGO";
                    ddlCargoActual.DataTextField = "DESCRIPCION";

                    ddlCargoActual.DataSource = ds.Tables[0];
                    ddlCargoActual.DataBind();

                    ddlCargoNuevo.DataValueField = "CODIGO_CARGO";
                    ddlCargoNuevo.DataTextField = "DESCRIPCION";

                    ddlCargoNuevo.DataSource = ds.Tables[0];
                    ddlCargoNuevo.DataBind();

                    ddlCargoEncargos.DataValueField = "CODIGO_CARGO";
                    ddlCargoEncargos.DataTextField = "DESCRIPCION";

                    ddlCargoEncargos.DataSource = ds.Tables[0];
                    ddlCargoEncargos.DataBind();

                    ddlCargoEncargos_SelectedIndexChanged(null, null);

                    ddlCargoCambioLugarDeTrabajo.DataValueField = "CODIGO_CARGO";
                    ddlCargoCambioLugarDeTrabajo.DataTextField = "DESCRIPCION";

                    ddlCargoCambioLugarDeTrabajo.DataSource = ds.Tables[0];
                    ddlCargoCambioLugarDeTrabajo.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : SUCURSAL LABORA";
                    sMensajeError = "";
                }
            }
            else
            {
                sEtiqueta = "ERROR : SUCURSAL LABORA";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            txtCodSocio.Text = null;
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : SUCURSAL LABORA";
            sMensajeError = "Ha ocurrido un error al momento de recuperar la información..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    void CargarCampos()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        string sMensajeError, sEtiqueta;

        try
        {

            // CARGA DE GRIDVIEWS
            #region
            ListarEstudiosSuperiores_Adicionales("Sup");//
            ListarEstudiosSuperiores_Adicionales("Adi");//
            CargarHistorialLaboral();//
            ListarRefPersonal();//
            ListarDatosHijos();//
            ListarBienEfectivo();//
            ListarPasivos();//
            ListarTarjetasCredito();//
            P_LST_BIENES_INMUEBLES();//
            P_LST_BIENES_MUEBLES();//
            listCapacitaciones(out sMensajeError, out sEtiqueta);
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
            #endregion
            // FIN CARGA DE GRIDVIEWS

            txtFechaSeleccion.Text = "";
            txtFechaReclutamiento.Text = "";

            DataSet ds = (new clsNomina(objGen)).CargarEmpleados(objUse.SCodigoEmp, txtCodEmp.Text, out sError);

            if (sError.Trim().Length == 0)
            {
                if (ds.Tables[0].Rows.Count == 1)
                {
                    txtTipoIdEmp.Text = ds.Tables[0].Rows[0]["CODIGO_IDENTIFICACION"].ToString();
                    ddlTipoIdEmp.SelectedValue = txtTipoIdEmp.Text;
                    txtIdEmp.Text = ds.Tables[0].Rows[0]["NUMERO_IDENTIFICACION"].ToString();
                    txtNombreEmpleado.Text = ds.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString() + " " + ds.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString() + " " + ds.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString();
                    txtApePatEmp.Text = ds.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString();
                    txtApMatEmp.Text = ds.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString();
                    txtNomEmp.Text = ds.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString();
                    txtFechaIngreso.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_INGRESO"].ToString()).ToString("dd/MM/yyyy");

                    try
                    {
                        txtFechaFinCA.Text = ds.Tables[0].Rows[0]["FECHA_SALIDA"].ToString();
                    }
                    catch { }

                    try { txtFechaSalida.Text = ds.Tables[0].Rows[0]["FECHA_SALIDA"].ToString(); } catch { }

                    txtFecNacEmpleado.CalendarDate = Convert.ToDateTime(ds.Tables[0].Rows[0]["FECNACI"].ToString());
                    txtNacionalidadEmp.Text = ds.Tables[0].Rows[0]["NACIONALIDAD"].ToString();
                    txtCodLugNacEmp.Text = ds.Tables[0].Rows[0]["LUGNACI"].ToString();
                    txtLugNacEmp.Text = ds.Tables[0].Rows[0]["DESCRIP_LUG_NACI"].ToString();
                    txtCodigoMarcacion.Text = ds.Tables[0].Rows[0]["CODIGO_MARCACION_RELOJ"].ToString();

                    try
                    {
                        ddlSucursalLabora.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_SUCURSAL_LABORA"].ToString();
                        ddlSucursalLabora_SelectedIndexChanged(null, null);
                    }
                    catch (Exception ex)
                    {
                        OKMessageBox1.ShowMessage("Tiene que Actualizar la sucursal que labora..");
                    }

                    try
                    {
                        ddlJefeInmediato.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_CARGO_JEFEINM"].ToString();
                        ddlJefeInmediato_SelectedIndexChanged(null, null);
                    }
                    catch (Exception ex)
                    {
                        OKMessageBox1.ShowMessage("No existe el código de cargo de Jefe Inmediato por favor actualice la información...");
                    }


                    if (ds.Tables[0].Rows[0]["GENERO"].ToString() == "M")
                    {
                        rdFemEmp.Checked = false;
                        rdMascEmp.Checked = true;
                    }
                    else
                    {
                        rdMascEmp.Checked = false;
                        rdFemEmp.Checked = true;
                    }
                    txtEstadoCivil.Text = ds.Tables[0].Rows[0]["CODIGO_ESTADO_CIVIL"].ToString();
                    ddlEstadoCivil.SelectedValue = txtEstadoCivil.Text;
                    txtTipoSangreEmp.Text = ds.Tables[0].Rows[0]["TIPO_SANGRE"].ToString();
                    if (ds.Tables[0].Rows[0]["HABILIDADES_ESPECIALES"].ToString() == "S")
                    {
                        chkHabEspeciales.Checked = true;
                    }
                    else
                    {
                        chkHabEspeciales.Checked = false;
                    }
                    txtTipoDiscapacidad.Text = ds.Tables[0].Rows[0]["TIPO_DISCAPACIDAD"].ToString();
                    ddlTipoEmpleado.SelectedValue = ds.Tables[0].Rows[0]["TIPO_EMPLEADO"].ToString();
                    ddlTipoEmpleado.DataValueField = ddlTipoEmpleado.SelectedValue;
                    ddlCodDep.DataValueField = ds.Tables[0].Rows[0]["DEP_CODIGO"].ToString();
                    ddlCodDep.SelectedValue = ddlCodDep.DataValueField;
                    ddlCodigoEstadoEmp.DataValueField = ds.Tables[0].Rows[0]["CODIGO_ESTADO"].ToString();
                    ddlCodigoEstadoEmp.SelectedValue = ddlCodigoEstadoEmp.DataValueField;
                    ddlInstruccionEmp.DataValueField = ds.Tables[0].Rows[0]["CODIGO_INSTRUCCION"].ToString();
                    ddlInstruccionEmp.SelectedValue = ddlInstruccionEmp.DataValueField;
                    ddlProfesionEmp.DataValueField = ds.Tables[0].Rows[0]["CODIGO_PROFESION"].ToString();
                    ddlProfesionEmp.SelectedValue = ddlProfesionEmp.DataValueField;
                    txtNumCarConadis.Text = ds.Tables[0].Rows[0]["NRO_CARNET_CONADIS"].ToString();
                    txtSueldoEmp.Text = ds.Tables[0].Rows[0]["SUELDO"].ToString();
                    if (ds.Tables[0].Rows[0]["Bonificacion_Educacion_valor"].ToString() != "" && ds.Tables[0].Rows[0]["Bonificacion_Educacion_valor"].ToString() != null)
                    {
                        ddlBonificacionEduacion.SelectedValue = ds.Tables[0].Rows[0]["Bonificacion_Educacion_valor"].ToString();
                    }

                    if (ds.Tables[0].Rows[0]["Bonificacion_Responsabilidad_valor"].ToString() != "" && ds.Tables[0].Rows[0]["Bonificacion_Educacion_valor"] != null)
                    {
                        txtBonificacionResponsabilidad.Text = ds.Tables[0].Rows[0]["Bonificacion_Responsabilidad_valor"].ToString();
                    }
                    else
                    {
                        txtBonificacionResponsabilidad.Text = "0";
                    }


                    txtCargasFamiliares.Text = ds.Tables[0].Rows[0]["MCLI_CARGAS_FAMI"].ToString();
                    lblCargasFamiliares.Text = ds.Tables[0].Rows[0]["MCLI_CARGAS_FAMI"].ToString();
                    txtNucleoFamiliar.Text = ds.Tables[0].Rows[0]["MCLI_NUCLEO_FAMILIAR"].ToString();
                    txtBaseIess.Text = ds.Tables[0].Rows[0]["BASE_IESS"].ToString();
                    if (ds.Tables[0].Rows[0]["APORTA_IESS"].ToString() == "S")
                    {
                        chkAportaIess.Checked = true;
                    }
                    else
                    {
                        chkAportaIess.Checked = false;
                    }
                    txtPorcIess.Text = ds.Tables[0].Rows[0]["PORC_APORTE_IESS"].ToString();
                    txtFecIniViveEmp.CalendarDate = Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_INICIO_VIVE"].ToString());
                    if (ds.Tables[0].Rows[0]["LIQUIDA_SOC_CONYU"].ToString() == "S")
                    {
                        chkLiqSocCony0.Checked = true;
                    }
                    else
                    {
                        chkLiqSocCony0.Checked = false;
                    }
                    txtMotivoSalida.Text = ds.Tables[0].Rows[0]["MOTIVO_SALIDA"].ToString();
                    txtCodDirEmpleado.Text = ds.Tables[0].Rows[0]["LUGAR_DIR"].ToString();
                    txtDescDirEmpleado.Text = ds.Tables[0].Rows[0]["DESCRIP_LUGAR_DIR"].ToString();
                    txtCallePrincipalEmp.Text = ds.Tables[0].Rows[0]["CALLE_PRIN"].ToString();
                    txtCalleSecEmp.Text = ds.Tables[0].Rows[0]["CALLE_SECU"].ToString();
                    txtNumCasaEmp.Text = ds.Tables[0].Rows[0]["NUMEROCASA"].ToString();
                    ddlTipoTiempo.DataValueField = ds.Tables[0].Rows[0]["TIPO_TIEMPO"].ToString();
                    ddlTipoTiempo.SelectedValue = ddlTipoTiempo.DataValueField;
                    txtTiempoResidencia.Text = ds.Tables[0].Rows[0]["TIEMPO_RESIDENCIA"].ToString();
                    txtSector.Text = ds.Tables[0].Rows[0]["SECTOR"].ToString();
                    txtBarrioEmp.Text = ds.Tables[0].Rows[0]["BARRIO"].ToString();
                    ddlTipoPropiedadVive.DataValueField = ds.Tables[0].Rows[0]["TIPO_PROPIEDAD_VIVE"].ToString();
                    ddlTipoPropiedadVive.SelectedValue = ddlTipoPropiedadVive.DataValueField;
                    txtLatitud.Text = ds.Tables[0].Rows[0]["MCLI_LAT"].ToString();
                    txtLongitud.Text = ds.Tables[0].Rows[0]["MCLI_LONG"].ToString();
                    txtTlfConv.Text = ds.Tables[0].Rows[0]["TELEFONO_CONV"].ToString();
                    txtCel1.Text = ds.Tables[0].Rows[0]["TELEFONO_CEL1"].ToString();
                    txtCel2.Text = ds.Tables[0].Rows[0]["TELEFONO_CEL2"].ToString();
                    txtEmail.Text = ds.Tables[0].Rows[0]["EMAIL"].ToString();

                    txtCodEmpNuevo.Text = ds.Tables[0].Rows[0]["CODIGO_IDENTIF_CONY"].ToString();
                    ddlTipoIdCony.SelectedValue = txtCodEmpNuevo.Text;
                    txtNumIdCony.Text = ds.Tables[0].Rows[0]["NUMERO_ID_CONY"].ToString();
                    txtNombresCony.Text = ds.Tables[0].Rows[0]["MCLI_NOMBRES_CONY"].ToString();
                    txtApellidosCony.Text = ds.Tables[0].Rows[0]["MCLI_APELLIDOS_CONY"].ToString();
                    txtCodDirConyuge.Text = ds.Tables[0].Rows[0]["MCLI_LUGNACI_CONY"].ToString();
                    txtDescDirConyuge.Text = ds.Tables[0].Rows[0]["DESCRIP_LUGAR_NACI_CONY"].ToString();
                    txtFecNacCony.CalendarDate = Convert.ToDateTime(ds.Tables[0].Rows[0]["MCLI_FECNACI_CONY"].ToString());
                    if (ds.Tables[0].Rows[0]["GENERO_CONY"].ToString() == "F")
                    {
                        rdMasCony.Checked = false;
                        rdFemCony.Checked = true;
                    }
                    else
                    {
                        rdFemCony.Checked = false;
                        rdMasCony.Checked = true;
                    }
                    txtProfCony.Text = ds.Tables[0].Rows[0]["CODIGO_PROFES_CONY"].ToString();
                    ddlProfCony.SelectedValue = txtProfCony.Text;
                    txtFecIniTrabajaCony.CalendarDate = Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_INI_TRAB_CONY"].ToString());
                    txtFecFinTrabajaCony.CalendarDate = Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_FIN_TRAB_CONY"].ToString());
                    txtInstruccionCony.Text = ds.Tables[0].Rows[0]["CODIGO_INSTRUC_CONY"].ToString();
                    ddlInstruccionCony.SelectedValue = txtInstruccionCony.Text;
                    txtIngresosCony.Text = ds.Tables[0].Rows[0]["INGRESOS_CONYUGE"].ToString();
                    if (ds.Tables[0].Rows[0]["SEP_BIENES_CONY"].ToString() == "S")
                    {
                        chkSeparacionBienesCony.Checked = true;
                    }
                    else
                    {
                        chkSeparacionBienesCony.Checked = false;
                    }
                    txtLugTrabCony.Text = ds.Tables[0].Rows[0]["LUGAR_TRABAJO_CONY"].ToString();
                    txtCodOcupacionCony.Text = ds.Tables[0].Rows[0]["CODIGO_OCUP_CONY"].ToString();
                    txtCargoCony.Text = ds.Tables[0].Rows[0]["CARGO_CONY"].ToString();
                    if (ds.Tables[0].Rows[0]["TRABAJA_CONY"].ToString() == "S")
                        chkTrabajaCony.Checked = true;
                    else
                        chkTrabajaCony.Checked = false;

                    txtReferencia.Text = ds.Tables[0].Rows[0]["REFERENCIA"].ToString();
                    txtObservacion.Text = ds.Tables[0].Rows[0]["MCLI_OBSERVAC"].ToString();
                    txtCodigoCargo.Text = ds.Tables[0].Rows[0]["CODIGO_CARGO"].ToString();
                    ddlCargoActual.SelectedValue = txtCodigoCargo.Text; 
                    ddlCargoCambioLugarDeTrabajo.SelectedValue = txtCodigoCargo.Text;
                    ddlCargoActual_SelectedIndexChanged1(null, null);

                    if (ds.Tables[3].Rows.Count > 0)
                    {
                        if (ds.Tables[3].Rows[0]["codigo_sucursal_nuevo"].ToString() != "" && ds.Tables[3].Rows[0]["codigo_sucursal_nuevo"].ToString() != null)
                        {
                            string sucursalCargo = ds.Tables[3].Rows[0]["codigo_sucursal_nuevo"].ToString();
                            ddlSucursales.SelectedValue = sucursalCargo;
                            txtSucursalCargo.Text = ddlSucursales.SelectedItem.Text;
                            ddlSucursales.ClearSelection();
                        }


                        if (ds.Tables[3].Rows[0]["grupo_trabajo"].ToString() != "" && ds.Tables[3].Rows[0]["grupo_trabajo"] != null)
                        {
                            string grupoTrabajo = ds.Tables[3].Rows[0]["grupo_trabajo"].ToString();
                            ddlGrupoDeTrabajo.SelectedValue = grupoTrabajo;
                            txtGrupoDeTrabajo.Text = ddlGrupoDeTrabajo.SelectedItem.Text;
                            ddlGrupoDeTrabajo.ClearSelection();
                        }

                        if (ds.Tables[3].Rows[0]["nivel_jerarquico"].ToString() != "" && ds.Tables[3].Rows[0]["nivel_jerarquico"].ToString() != null)
                        {
                            string nivelJejearquico = ds.Tables[3].Rows[0]["nivel_jerarquico"].ToString();
                            ddlNivelJerarquico.SelectedValue = nivelJejearquico;
                            txtNivelJerarquico.Text = ddlNivelJerarquico.SelectedItem.Text;
                            ddlNivelJerarquico.ClearSelection();
                        }

                        #region RIESGOS VINCULADOS
                        txtFechaInicioCambioLugarDeTrabajo.Text = ds.Tables[3].Rows[0]["fecha_ini_cargo_nuevo"].ToString();
                        txtFechaFinCambioLugarDeTrabajo.Text = ds.Tables[3].Rows[0]["fecha_fin_cargo_nuevo"].ToString();
                        ddlSucursalesCambioLugarDeTrabajo.SelectedValue = ds.Tables[3].Rows[0]["codigo_sucursal_nuevo"].ToString();
                        ddlGrupoTrabajoCambioLugarTrabajo.SelectedValue = ds.Tables[3].Rows[0]["grupo_trabajo"].ToString();
                        ddlNivelJerarquicoCambioLugarTrabajo.SelectedValue = ds.Tables[3].Rows[0]["nivel_jerarquico"].ToString();

                        ddlSucursales.SelectedValue = ds.Tables[3].Rows[0]["codigo_sucursal_nuevo"].ToString();

                        #endregion
                    }
                    else
                    {
                        ddlSucursales.SelectedValue = ddlSucursalLabora.SelectedValue;
                        ddlSucursalesCambioLugarDeTrabajo.SelectedValue = ddlSucursalLabora.SelectedValue;
                    }

                    txtNombreCargo.Text = ds.Tables[0].Rows[0]["descripcion_cargo"].ToString();
                    chkEsVinculado.Checked = ds.Tables[0].Rows[0]["cargo_vinculado"].ToString() == "S" ? true : false;
                    txtTipoCargo.Text = ds.Tables[0].Rows[0]["TIPO_CARGO"].ToString();

                    txtCodSocio.Text = ds.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString();
                    txtCodReferencia.Text = ds.Tables[0].Rows[0]["CODIGO_REFERENCIA"].ToString();

                    if (ds.Tables[0].Rows[0]["Aplica_Bonificacion_Formacion"] != null && ds.Tables[0].Rows[0]["Aplica_Bonificacion_Formacion"].ToString() != "")
                    {
                        if (ds.Tables[0].Rows[0]["Aplica_Bonificacion_Formacion"].ToString() == "S")
                        {
                            chckAplicaBonificacion.Checked = true;
                            chckAplicaBonificacion_CheckedChanged(null, null);
                        }
                        else
                        {
                            chckAplicaBonificacion.Checked = false;
                            chckAplicaBonificacion_CheckedChanged(null, null);
                        }

                    }

                    if (ds.Tables[0].Rows[0]["Tipo_Contrato_Empleado"] != null && ds.Tables[0].Rows[0]["Tipo_Contrato_Empleado"].ToString() != "")
                    {

                        ddlTipoContrato.SelectedValue = ds.Tables[0].Rows[0]["Tipo_Contrato_Empleado"].ToString();

                    }
                    else
                    {
                        ddlTipoContrato.SelectedValue = "";
                    }

                    if (ds.Tables[0].Rows[0]["Codigo_Actividad_Sectorial_Iess"].ToString() != null && ds.Tables[0].Rows[0]["Codigo_Actividad_Sectorial_Iess"].ToString() != "")
                    {
                        ddlActividadCargoIEES.SelectedValue = ds.Tables[0].Rows[0]["Codigo_Actividad_Sectorial_Iess"].ToString();

                    }
                    else{
                        ddlActividadCargoIEES.SelectedValue = "";
                    }



                    txtCodEmpNuevo.Text = txtCodEmp.Text;

                    lblCodigoEmpleado.Text = txtCodEmpNuevo.Text;

                    RecuperarImagenesEmpleados();//*****Recuepra las Imagenes de los Empleados

                    CargarCuentasEmpleados(txtCodSocio.Text, out sMensajeError, out sEtiqueta);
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

                    if (ds.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString().Length != 0)
                        ddlCuentaAhorros.SelectedValue = ds.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString();
                    else
                        OKMessageBox1.ShowMessage("Tiene que actualizar la cuenta de ahorros del empleado...");


                    if (ds.Tables[0].Rows[0]["FECHA_SELECCION"].ToString().Length != 0)
                        txtFechaSeleccion.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_SELECCION"].ToString()).ToString("dd/MM/yyyy");

                    if (ds.Tables[0].Rows[0]["FECHA_RECLUTAMIENTO"].ToString().Length != 0)
                        txtFechaReclutamiento.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_RECLUTAMIENTO"].ToString()).ToString("dd/MM/yyyy");
                }
                else
                {
                    string codEmp = txtCodEmp.Text;
                    OKMessageBox1.ShowMessage("No hay ningun empleado con codigo de empleado " + codEmp);
                    Response.Redirect("mantemp.aspx");
                    //GenCodEmp();
                    return;
                }
                //cargar tabla 1 c_rubros_empl_especial
                //***********CARGA LOS RUBROS DEL EMPLEADO******
                grdRubrosFormaPago.DataSource = ds.Tables[1];
                grdRubrosFormaPago.DataBind();

                //cargar tabla 2 c_vinculados
                grdVinculados.DataSource = ds.Tables[2];
                grdVinculados.DataBind();

                //cargar tabla 3 c_cargos 


                if (ds.Tables[3].Rows.Count == 1)
                {
                    ddlCargoActual.SelectedValue = ds.Tables[3].Rows[0]["codigo_cargo_nuevo"].ToString();
                    ddlCargoActual_SelectedIndexChanged(null, null);
                    txtFechaIniCA.Text = ds.Tables[3].Rows[0]["fecha_ini_cargo_nuevo"].ToString();
                    txtFechaFinCA.Text = ds.Tables[3].Rows[0]["fecha_fin_cargo_nuevo"].ToString();
                }

                //cargar tabla 4 c_Encargos
                if (ds.Tables[4].Rows.Count == 1)
                {
                    checkActualizaFechaEncargo.Enabled = true;
                    ddlCargoEncargos.SelectedValue = ds.Tables[4].Rows[0]["codigo_cargo"].ToString();
                    ddlCargoEncargos_SelectedIndexChanged(null, null);
                    txtFechaIniEncargo.Text = ds.Tables[4].Rows[0]["fecha_ini_encargo"].ToString();
                    txtFechaFinEncargo.Text = ds.Tables[4].Rows[0]["fecha_fin_encargo"].ToString();
                    txtCodigoPersonaReemplaza.Text = ds.Tables[4].Rows[0]["codigo_empleado_reemplaza"].ToString();
                    txtNombrePersonaReemplaza.Text = ds.Tables[4].Rows[0]["nombres_empl_reemplaza"].ToString();

                    lblCargoActual.Text = ds.Tables[4].Rows[0]["codigo_cargo"].ToString();
                    lblFechaInicialCargoActual.Text = ds.Tables[4].Rows[0]["fecha_ini_encargo"].ToString();
                    lblFechaFinCargoActual.Text = ds.Tables[4].Rows[0]["fecha_fin_encargo"].ToString();
                    lblCodigoPersonaRemplazaCargoActual.Text = ds.Tables[4].Rows[0]["codigo_empleado_reemplaza"].ToString();
                    lblNombrePersonaRemplazaCargoActual.Text = ds.Tables[4].Rows[0]["nombres_empl_reemplaza"].ToString();

                    if (ds.Tables[4].Rows[0]["codigo_sucursal_nue"].ToString() != "" && ds.Tables[4].Rows[0]["codigo_sucursal_nue"] != null)
                    {
                        ddlSucursalesEncargo.SelectedValue = ds.Tables[4].Rows[0]["codigo_sucursal_nue"].ToString();
                        lblSucursalCargoActual.Text = ds.Tables[4].Rows[0]["codigo_sucursal_nue"].ToString();
                    }

                }
                else
                {
                    checkActualizaFechaEncargo.Enabled = false;
                }

            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR CAMPOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR CAMPOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR CAMPOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR CAMPOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarEstudiosGen()
    {
        try
        {
            //--OJO
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).P_LST_ESTUDIOS_GEN(txtCodEmp.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Trim().Length == 0)
            {

                if (ds.Tables[0].Rows.Count == 1)
                {
                    txtNombrePrimaria.Text = ds.Tables[0].Rows[0]["PRIMARIA_NOMBRE_INST"].ToString();
                    txtCodLugarPrimaria.Text = ds.Tables[0].Rows[0]["PRIMARIA_LUGAR"].ToString();
                    //txtDescLugarPrimaria.Text = ds.Tables[0].Rows[0]["DESCRIP_PRIMARIA_LUGAR"].ToString();
                    txtFecIniPrimaria.CalendarDate = Convert.ToDateTime(ds.Tables[0].Rows[0]["PRIMARIA_FECHA_INI"].ToString());
                    txtFecFinPrimaria.CalendarDate = Convert.ToDateTime(ds.Tables[0].Rows[0]["PRIMARIA_FECHA_FIN"].ToString());
                    txtObservacionPrimaria.Text = ds.Tables[0].Rows[0]["PRIMARIA_OBSERVAC"].ToString();

                    txtNombreSecundaria.Text = ds.Tables[0].Rows[0]["SECUNDARIA_NOMBRE_INST"].ToString();
                    txtCodLugarSecundaria.Text = ds.Tables[0].Rows[0]["SECUNDARIA_LUGAR"].ToString();
                    //txtDescLugarSecundaria.Text = ds.Tables[0].Rows[0]["DESCRIP_SECUNDARIA_LUGAR"].ToString();
                    txtFecIniSecundaria.CalendarDate = Convert.ToDateTime(ds.Tables[0].Rows[0]["SECUNDARIA_FECHA_INI"].ToString());
                    txtFecFinSecundaria.CalendarDate = Convert.ToDateTime(ds.Tables[0].Rows[0]["SECUNDARIA_FECHA_FIN"].ToString());
                    txtTituloSecundaria.Text = ds.Tables[0].Rows[0]["SECUNDARIA_TITULO"].ToString();
                    txtObservacionSecundaria.Text = ds.Tables[0].Rows[0]["SECUNDARIA_OBSERVAC"].ToString();
                }
                else
                {
                    return;
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR ESTUDIOS GENERALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR ESTUDIOS GENERALES");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR ESTUDIOS GENERALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR ESTUDIOS GENERALES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    void GenCodEmp()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        string empleado = "";
        DataSet ds = (new clsNomina(objGen)).GenCodEmp(objUse.SCodigoEmp, out empleado, out sPVError, out sError);

        try
        {
            if (sError.Trim().Length == 0)
            {
                txtCodEmpNuevo.Text = empleado;
                txtCodEmp.Text = empleado;
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR CODIGO EMPLEADO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR CODIGO EMPLEADO");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR CODIGO EMPLEADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR CODIGO EMPLEADO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    void CargarProfesiones()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet dt = (new clsNomina(objGen)).CargaP_PROFESIONES(objUse.SCodigoEmp, out sError);
            ddlProfesionEmp.DataTextField = "DESCRIPCION";
            ddlProfesionEmp.DataValueField = "CODIGO_PROFESION";
            ddlProfesionEmp.DataSource = dt.Tables[0];
            ddlProfesionEmp.DataBind();
            ddlProfesionEmp_SelectedIndexChanged(null, null);

            ddlProfCony.DataTextField = "DESCRIPCION";
            ddlProfCony.DataValueField = "CODIGO_PROFESION";
            ddlProfCony.DataSource = dt.Tables[0];
            ddlProfCony.DataBind();
            ddlProfCony_SelectedIndexChanged(null, null);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR PROFESIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR PROFESIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarCodigoEstudio()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet ds = (new clsNomina(objGen)).ListarTablasComunes("3", out sError);
            ddlCodigoEstudioAdicional.DataTextField = "descripcion_campo";
            ddlCodigoEstudioAdicional.DataValueField = "codigo_campo";
            ddlCodigoEstudioAdicional.DataSource = ds.Tables[0];
            ddlCodigoEstudioAdicional.DataBind();
            ddlCodigoEstudioAdicional_SelectedIndexChanged(null, null);
        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR CODIGO ESTUDIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR CODIGO ESTUDIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarInstruccion()
    {
        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListaProfesiones(out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    ddlInstruccionEmp.DataTextField = "DESCRIPCION";
                    ddlInstruccionEmp.DataValueField = "codigo_instruccion";

                    ddlInstruccionEmp.DataSource = ds.Tables[0];
                    ddlInstruccionEmp.DataBind();
                    ddlInstruccionEmp_SelectedIndexChanged(null, null);

                    ddlInstruccionCony.DataTextField = "DESCRIPCION";
                    ddlInstruccionCony.DataValueField = "codigo_instruccion";

                    ddlInstruccionCony.DataSource = ds.Tables[0];
                    ddlInstruccionCony.DataBind();
                    ddlInstruccionCony_SelectedIndexChanged(null, null);
                }
                else
                {
                    OKMessageBox1.ShowMessage("No Datos de Nivel de Instrucción...");
                    return;
                }
            }
            else
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR NIVEL INSTRUCCION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR NIVEL INSTRUCCION");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR NIVEL INSTRUCCION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR NIVEL INSTRUCCION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarHistorialLaboral()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet ds = (new clsNomina(objGen)).ListarHistorialLaboral(txtCodEmp.Text, objUse.SCodigoEmp, out sError);

            if (sError.Trim().Length == 0)
            {
                dsNominas.dtHistorialLaboralDataTable dtHistoLab = new dsNominas.dtHistorialLaboralDataTable();
                dtHistoLab.Merge(ds.Tables[0], true, MissingSchemaAction.Ignore);
                ViewState.Add("HistorialLaboral", dtHistoLab);

                grdHistorialLaboral.DataSource = dtHistoLab;
                grdHistorialLaboral.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR HISTORIAL LABORAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR HISTORIAL LABORAL");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR HISTORIAL LABORAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR HISTORIAL LABORAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListarRefPersonal()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet ds = (new clsNomina(objGen)).ListarRefPersonal(txtCodEmp.Text, objUse.SCodigoEmp, out sError);

            if (sError.Trim().Length == 0)
            {
                dsNominas.dtReferenciasPersonalesDataTable dtRefPer = new dsNominas.dtReferenciasPersonalesDataTable();
                dtRefPer.Merge(ds.Tables[0], true, MissingSchemaAction.Ignore);
                ViewState.Add("RefPersonales", dtRefPer);

                grdReferenciasPersonales.DataSource = dtRefPer;
                grdReferenciasPersonales.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR REFERENCIA PERSONAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR REFERENCIA PERSONAL");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR REFERENCIA PERSONAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR REFERENCIA PERSONAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListarCodParentesco()
    {
        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListarCodParentesco(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            ddlCodParentesco.DataValueField = "CODIGO_PARENTESCO";
            ddlCodParentesco.DataTextField = "DESCRIPCION";
            ddlCodParentesco.DataSource = ds.Tables[0];
            ddlCodParentesco.DataBind();
            ddlCodParentesco_SelectedIndexChanged(null, null);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR BIEN EFECTIVO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR CODIGO PARENTESCO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListarDatosHijos()
    {
        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListarDatosHijos(txtCodEmp.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);

            if (sError.Trim().Length == 0)
            {
                dsNominas.dtNominaDatosHijosDataTable dtDatosHijos = new dsNominas.dtNominaDatosHijosDataTable();
                dtDatosHijos.Merge(ds.Tables[0], true, MissingSchemaAction.Ignore);
                ViewState.Add("DatosHijos", dtDatosHijos);

                grdDatosHijos.DataSource = dtDatosHijos;
                grdDatosHijos.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR DATOS HIJOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR DATOS HIJOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR DATOS HIJOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR DATOS HIJOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListarBienEfectivo()
    {
        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListarBienEfectivo(txtCodEmp.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);

            if (sError.Trim().Length == 0)
            {
                dsNominas.dtNominaEfectivoDataTable dtEfectivo = new dsNominas.dtNominaEfectivoDataTable();
                dtEfectivo.Merge(ds.Tables[0], true, MissingSchemaAction.Ignore);
                ViewState.Add("Efectivo", dtEfectivo);

                grdBienesEfectivo.DataSource = dtEfectivo;
                grdBienesEfectivo.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR BIEN EFECTIVO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR BIEN EFECTIVO");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR BIEN EFECTIVO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR BIEN EFECTIVO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListarPasivos()
    {
        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListarPasivos(txtCodEmp.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);

            if (sError.Trim().Length == 0)
            {
                dsNominas.dtNominaPasivoDataTable dtPasivo = new dsNominas.dtNominaPasivoDataTable();
                dtPasivo.Merge(ds.Tables[0], true, MissingSchemaAction.Ignore);
                ViewState.Add("Pasivo", dtPasivo);

                grdPasivos.DataSource = dtPasivo;
                grdPasivos.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR PASIVOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR PASIVOS");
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


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR PASIVOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR PASIVOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListarTarjetasCredito()
    {
        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListarTarjetasCredito(txtCodEmp.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);

            if (sError.Trim().Length == 0)
            {
                dsNominas.dtNominaTarCredDataTable dtTarCred = new dsNominas.dtNominaTarCredDataTable();
                dtTarCred.Merge(ds.Tables[0], true, MissingSchemaAction.Ignore);
                ViewState.Add("TarjetasCredito", dtTarCred);

                grdTarjetasCredito.DataSource = dtTarCred;
                grdTarjetasCredito.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR TARJETAS DE CREDITO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR TARJETAS DE CREDITO");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR TARJETAS DE CREDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR TARJETAS DE CREDITO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void P_LST_BIENES_INMUEBLES()
    {
        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListarBienesInmuebles(txtCodEmp.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);

            if (sError.Trim().Length == 0)
            {
                dsNominas.dtNominaBienInmDataTable dtBienInm = new dsNominas.dtNominaBienInmDataTable();
                dtBienInm.Merge(ds.Tables[0], true, MissingSchemaAction.Ignore);
                ViewState.Add("BienesInmuebles", dtBienInm);

                grdBienesInmuebles.DataSource = dtBienInm;
                grdBienesInmuebles.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR BIENES INMUEBLES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR BIENES INMUEBLES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR BIENES INMUEBLES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR BIENES INMUEBLES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void P_LST_BIENES_MUEBLES()
    {
        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListarBienesMuebles(txtCodEmp.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);

            if (sError.Trim().Length == 0)
            {
                dsNominas.dtNominaBienMuebDataTable dtBienMueb = new dsNominas.dtNominaBienMuebDataTable();
                dtBienMueb.Merge(ds.Tables[0], true, MissingSchemaAction.Ignore);
                ViewState.Add("BienesMuebles", dtBienMueb);

                grdBienesMuebles.DataSource = dtBienMueb;
                grdBienesMuebles.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR BIENES MUEBLES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR BIENES MUEBLES");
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


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR BIENES MUEBLES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR BIENES MUEBLES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListarEstudiosSuperiores_Adicionales(string estudio)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet ds = (new clsNomina(objGen)).ListarEstudiosSuperiores_Adicionales(estudio, txtCodEmp.Text, objUse.SCodigoEmp, out sError);

            if (sError.Trim().Length == 0)
            {
                if (estudio == "Sup")
                {
                    dsNominas.dtNominaEstudiosSuperioresDataTable dtEstudiosSuperiores = new dsNominas.dtNominaEstudiosSuperioresDataTable();
                    dtEstudiosSuperiores.Merge(ds.Tables[0], true, MissingSchemaAction.Ignore);
                    ViewState.Add("EstudiosSuperiores", dtEstudiosSuperiores);

                    grdEstudiosSuperiores.DataSource = dtEstudiosSuperiores;
                    grdEstudiosSuperiores.DataBind();
                }
                else
                {
                    dsNominas.dtNominaEstudiosAdicionalesDataTable dtEstudiosAdicionales = new dsNominas.dtNominaEstudiosAdicionalesDataTable();
                    dtEstudiosAdicionales.Merge(ds.Tables[0], true, MissingSchemaAction.Ignore);
                    ViewState.Add("EstudiosAdicionales", dtEstudiosAdicionales);

                    grdEstudiosAdicionales.DataSource = dtEstudiosAdicionales;
                    grdEstudiosAdicionales.DataBind();
                }
            }
            else
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RECUPERAR ESTUDIOS SUPERIORES ADICIONALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RECUPERAR ESTUDIOS SUPERIORES ADICIONALES");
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



            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR ESTUDIOS SUPERIORES ADICIONALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR ESTUDIOS SUPERIORES ADICIONALES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    void CargarTipoId()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        //objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet dt = (new clsNomina(objGen)).CargaP_TIPOS_IDENTIFICA(out sError);
            ddlTipoIdEmp.DataTextField = "descripcion";
            ddlTipoIdEmp.DataValueField = "codigo";
            ddlTipoIdEmp.DataSource = dt.Tables[0];
            ddlTipoIdEmp.DataBind();
            ddlTipoIdEmp_SelectedIndexChanged(null, null);
            ddlTipoIdCony.DataTextField = "descripcion";
            ddlTipoIdCony.DataValueField = "codigo";
            ddlTipoIdCony.DataSource = dt.Tables[0];
            ddlTipoIdCony.DataBind();
            ddlTipoIdCony_SelectedIndexChanged(null, null);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR TIPO ID", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR TIPO ID");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarEstadoCivil()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        //objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet dt = (new clsNomina(objGen)).CargarP_ESTADO_CIVIL(out sError);
            ddlEstadoCivil.DataTextField = "DESCRIPCION";
            ddlEstadoCivil.DataValueField = "CODIGO";
            ddlEstadoCivil.DataSource = dt.Tables[0];
            ddlEstadoCivil.DataBind();
            ddlEstadoCivil_SelectedIndexChanged(null, null);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR ESTADO CIVIL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR ESTADO CIVIL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarTipoTiempo()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        //objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet dt = (new clsNomina(objGen)).CargarDatosP_TIPO_TIEMPO(out sError);
            ddlTipoTiempo.DataTextField = "descripcion";
            ddlTipoTiempo.DataValueField = "codigo";
            ddlTipoTiempo.DataSource = dt.Tables[0];
            ddlTipoTiempo.DataBind();
            ddlTipoTiempo_SelectedIndexChanged(null, null);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR TIPO TIEMPO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR TIPO TIEMPO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarTipoEmpleado()
    {
        //string sPVError = "";
        objGeneral objGen = (objGeneral)Session["servidor"];
        //objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet dt = (new clsNomina(objGen)).ListarTipoEmpleado(out sError);
            ddlTipoEmpleado.DataTextField = "DESCRIPCION";
            ddlTipoEmpleado.DataValueField = "TIPO_EMPLEADO";
            ddlTipoEmpleado.DataSource = dt.Tables[0];
            ddlTipoEmpleado.DataBind();
            ddlTipoEmpleado_SelectedIndexChanged(null, null);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR TIPO EMPLEADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR TIPO EMPLEADO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarCodigoEstado()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        //objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet dt = (new clsNomina(objGen)).ListarTablasComunes("1", out sError);
            ddlCodigoEstadoEmp.DataTextField = "DESCRIPCION_CAMPO";
            ddlCodigoEstadoEmp.DataValueField = "CODIGO_CAMPO";
            ddlCodigoEstadoEmp.DataSource = dt.Tables[0];
            ddlCodigoEstadoEmp.DataBind();
            ddlCodigoEstadoEmp_SelectedIndexChanged(null, null);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR CODIGO ESTADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR CODIGO ESTADO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarTipoPropiedad()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            DataSet dt = (new clsNomina(objGen)).ListarTablasComunes("2", out sError);
            ddlTipoPropiedadVive.DataTextField = "DESCRIPCION_CAMPO";
            ddlTipoPropiedadVive.DataValueField = "CODIGO_CAMPO";
            ddlTipoPropiedadVive.DataSource = dt.Tables[0];
            ddlTipoPropiedadVive.DataBind();
            ddlTipoPropiedadVive_SelectedIndexChanged(null, null);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR TIPO PROPIEDAD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR TIPO PROPIEDAD");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListarTipoEmpleado()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet dt = (new clsNomina(objGen)).CargarTipoEmpleado(/*objUse.SCodigoEmp,*/ out sError);
            ddlTipoEmpleado.DataTextField = "DESCRIPCION";
            ddlTipoEmpleado.DataValueField = "TIPO_EMPLEADO";
            ddlTipoEmpleado.DataSource = dt.Tables[0];
            ddlTipoEmpleado.DataBind();
            ddlTipoEmpleado_SelectedIndexChanged(null, null);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR TIPO EMPLEADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR TIPO EMPLEADO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListarDepartamento()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet dt = (new clsNomina(objGen)).CargarCodDep(objUse.SCodigoEmp, out sError);
            ddlCodDep.DataValueField = "DEP_CODIGO";
            ddlCodDep.DataTextField = "DEP_DESCRIPCION";
            ddlCodDep.DataSource = dt.Tables[0];
            ddlCodDep.DataBind();
            ddlCodDep_SelectedIndexChanged(null, null);
        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR DEPARTAMENTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR DEPARTAMENTO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CrearModificarEliminar(string sAccion)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        string generoEmp, generoCony, numCasa, sOUTFechaSeleccion, sOUTFechaReclutamiento;

        if (rdMascEmp.Checked == true)
            generoEmp = "M";
        else
            generoEmp = "F";

        if (rdFemCony.Checked == true)
            generoCony = "F";
        else
            generoCony = "M";

        if (txtNumCasaEmp.Text == null || txtNumCasaEmp.Text == "")
            numCasa = "S/N";
        else
            numCasa = txtNumCasaEmp.Text;

        string fechaNacCony, fecInitrabCony, fecFintrabCony;

        if (txtFecNacCony.CalendarDateString.Length == 0)
            fechaNacCony = Sysdate;
        else
            fechaNacCony = txtFecNacCony.CalendarDateString;


        if (txtFecIniTrabajaCony.CalendarDateString.Length == 0)
            fecInitrabCony = Sysdate;
        else
            fecInitrabCony = txtFecIniTrabajaCony.CalendarDateString;


        if (txtFecFinTrabajaCony.CalendarDateString.Length == 0)
            fecFintrabCony = Sysdate;
        else
            fecFintrabCony = txtFecFinTrabajaCony.CalendarDateString;


        //--ESTUDIOS

        if (txtFecIniPrimaria.CalendarDateString.Length == 0)
            txtFecIniPrimaria.CalendarDate = System.DateTime.Now;

        if (txtFecFinPrimaria.CalendarDateString.Length == 0)
            txtFecFinPrimaria.CalendarDate = System.DateTime.Now;

        if (txtFecIniSecundaria.CalendarDateString.Length == 0)
            txtFecIniSecundaria.CalendarDate = System.DateTime.Now;

        if (txtFecFinSecundaria.CalendarDateString.Length == 0)
            txtFecFinSecundaria.CalendarDate = System.DateTime.Now;

        if (txtFecRegistroTituloUniversitario.CalendarDateString.Length == 0)
            txtFecRegistroTituloUniversitario.CalendarDate = System.DateTime.Now;

        if (txtFechaIniciaUniversidad.CalendarDateString.Length == 0)
            txtFechaIniciaUniversidad.CalendarDate = System.DateTime.Now;

        if (txtFechaTerminaUnversidad.CalendarDateString.Length == 0)
            txtFechaTerminaUnversidad.CalendarDate = System.DateTime.Now;

        if (txtFechaRegistroEstudiosAdicionales.CalendarDateString.Length == 0)
            txtFechaRegistroEstudiosAdicionales.CalendarDate = System.DateTime.Now;

        if (txtFechaIniciaEstudiosAdicionales.CalendarDateString.Length == 0)
            txtFechaIniciaEstudiosAdicionales.CalendarDate = System.DateTime.Now;

        if (txtFechaTerminaEstudiosAdicionales.CalendarDateString.Length == 0)
            txtFechaIniciaEstudiosAdicionales.CalendarDate = System.DateTime.Now;

        try
        {
            //DATATABLES
            #region
            DataTable dtEstudiosSuperiores = (DataTable)ViewState["EstudiosSuperiores"];
            DataTable dtEstudiosAdicionales = (DataTable)ViewState["EstudiosAdicionales"];
            DataTable dtHistoLab = (DataTable)ViewState["HistorialLaboral"];
            DataTable dtRefPer = (DataTable)ViewState["RefPersonales"];
            DataTable dtDatosHijos = (DataTable)ViewState["DatosHijos"];
            DataTable dtBienesInm = (DataTable)ViewState["BienesInmuebles"];
            DataTable dtBienesMueb = (DataTable)ViewState["BienesMuebles"];
            DataTable dtEfectivo = (DataTable)ViewState["Efectivo"];
            DataTable dtPasivo = (DataTable)ViewState["Pasivo"];
            DataTable dtTarCred = (DataTable)ViewState["TarjetasCredito"];
            DataTable dtCapacitaciones = (DataTable)ViewState["Capacitaciones"];

            //--Cargos
            DataTable dtMovPersonalCargos = new DataTable();

            dtMovPersonalCargos.Columns.Add("FECHA_INI_ACT");
            dtMovPersonalCargos.Columns.Add("FECHA_FIN_ACT");
            dtMovPersonalCargos.Columns.Add("CODIGO_CARGO_ACT");
            dtMovPersonalCargos.Columns.Add("FECHA_INI_NUEVO");
            dtMovPersonalCargos.Columns.Add("FECHA_FIN_NUEVO");
            dtMovPersonalCargos.Columns.Add("CODIGO_CARGO_NUE");
            dtMovPersonalCargos.Columns.Add("CODIGO_SUCURSAL_NUEVO");
            dtMovPersonalCargos.Columns.Add("CODIGO_GRUPO_DE_TRABAJO");
            dtMovPersonalCargos.Columns.Add("CODIGO_CARGO_NIVEL_JERAQUICO");

            if (chkModificaInfoCA.Checked == true)
            {
                DataRow dw = dtMovPersonalCargos.NewRow();

                dw["FECHA_INI_ACT"] = txtFechaIniCA.Text;
                dw["FECHA_FIN_ACT"] = txtFechaFinCA.Text;
                dw["CODIGO_CARGO_ACT"] = ddlCargoActual.SelectedValue;
                dw["FECHA_INI_NUEVO"] = txtFechaIniCargoNuevo.Text;
                dw["FECHA_FIN_NUEVO"] = txtFechaFinCargoNuevo.Text;
                dw["CODIGO_CARGO_NUE"] = ddlCargoNuevo.SelectedValue;
                dw["CODIGO_SUCURSAL_NUEVO"] = ddlSucursales.SelectedValue;
                dw["CODIGO_GRUPO_DE_TRABAJO"] = ddlGrupoDeTrabajo.SelectedValue;
                dw["CODIGO_CARGO_NIVEL_JERAQUICO"] = ddlNivelJerarquico.SelectedValue;
                dtMovPersonalCargos.Rows.Add(dw);
            }

            if (chckCambioLugarDeTrabajo.Checked == true)
            {
                DataRow dw = dtMovPersonalCargos.NewRow();
                dw["FECHA_INI_ACT"] = txtFechaIniCA.Text;
                dw["FECHA_FIN_ACT"] = txtFechaFinCA.Text;
                dw["CODIGO_CARGO_ACT"] = ddlCargoCambioLugarDeTrabajo.SelectedValue;
                dw["FECHA_INI_NUEVO"] = txtFechaInicioCambioLugarDeTrabajo.Text;
                dw["FECHA_FIN_NUEVO"] = txtFechaFinCambioLugarDeTrabajo.Text;
                dw["CODIGO_CARGO_NUE"] = ddlCargoCambioLugarDeTrabajo.SelectedValue;
                dw["CODIGO_SUCURSAL_NUEVO"] = ddlSucursalesCambioLugarDeTrabajo.SelectedValue;
                dw["CODIGO_GRUPO_DE_TRABAJO"] = ddlGrupoTrabajoCambioLugarTrabajo.SelectedValue;
                dw["CODIGO_CARGO_NIVEL_JERAQUICO"] = ddlNivelJerarquicoCambioLugarTrabajo.SelectedValue;
                dtMovPersonalCargos.Rows.Add(dw);

            }


            //--

            //--ENCARGOS--
            DataTable dtEncargos = new DataTable();

            dtEncargos.Columns.Add("FECHA_INI_ENC");
            dtEncargos.Columns.Add("FECHA_FIN_ENC");
            dtEncargos.Columns.Add("CODIGO_CARGO_ENC");
            dtEncargos.Columns.Add("CODIGO_EMP_ENC");
            dtEncargos.Columns.Add("CODIGO_SUCURSAL");

            if (chkModificaInfoEncargos.Checked == true)
            {
                DataRow dwE = dtEncargos.NewRow();

                dwE["FECHA_INI_ENC"] = txtFechaIniEncargo.Text;
                dwE["FECHA_FIN_ENC"] = txtFechaFinEncargo.Text;
                dwE["CODIGO_CARGO_ENC"] = ddlCargoEncargos.SelectedValue;
                dwE["CODIGO_EMP_ENC"] = txtCodigoPersonaReemplaza.Text;
                dwE["CODIGO_SUCURSAL"] = ddlSucursalesEncargo.SelectedValue;

                dtEncargos.Rows.Add(dwE);
            }

            //--CLIMA LABORAL
            DataTable dtClimaLaboral = new DataTable();

            dtClimaLaboral.Columns.Add("FECHA_APLI_CLI_LAB");
            dtClimaLaboral.Columns.Add("NOTA_OBT_PEROSONA_PROC");
            dtClimaLaboral.Columns.Add("SUC_EVALUACIONES");

            if (chkModificaClimaLaboral.Checked)
            {
                DataRow dwCL = dtClimaLaboral.NewRow();

                dwCL["FECHA_APLI_CLI_LAB"] = txtFechaAplicaCliLab.Text;
                dwCL["NOTA_OBT_PEROSONA_PROC"] = txtNotaObtPersonaProc.Text;
                dwCL["SUC_EVALUACIONES"] = ddlSucursalEvaluaciones.SelectedValue;

                dtClimaLaboral.Rows.Add(dwCL);
            }

            //--DESEMPEÑO
            DataTable dtDesem = new DataTable();

            dtDesem.Columns.Add("FECHA_APLI_DESEM");
            dtDesem.Columns.Add("NOTA_OBT_EVA");
            dtDesem.Columns.Add("SUC_DESEM");
            dtDesem.Columns.Add("NOTA_GENERAL");

            if (chkModificaDesempeno.Checked)
            {
                DataRow dwD = dtDesem.NewRow();

                dwD["FECHA_APLI_DESEM"] = txtFechaAplicaDesem.Text;
                dwD["NOTA_OBT_EVA"] = txtNotaObtEvaluaciones.Text;
                dwD["SUC_DESEM"] = ddlSucursalesDesem.SelectedValue;
                dwD["NOTA_GENERAL"] = txtNotaGeneral.Text;

                dtDesem.Rows.Add(dwD);
            }

            //--Amonestacion
            DataTable dtAmonestacion = new DataTable();
            dtAmonestacion.Columns.Add("FECHA_AMONESTACION");
            dtAmonestacion.Columns.Add("TIPO_DE_AMONESTACION");
            dtAmonestacion.Columns.Add("MOTIVO_DE_AMONESTACION");
            dtAmonestacion.Columns.Add("PORCENTAJE_AMONESTACION");

            if (chkModificaAmonestaciones.Checked)
            {
                DataRow dwD = dtAmonestacion.NewRow();

                dwD["FECHA_AMONESTACION"] = txtFechaAmonestacion.Text;
                dwD["TIPO_DE_AMONESTACION"] = ddlTipoAmonestacion.SelectedValue;
                dwD["MOTIVO_DE_AMONESTACION"] = txtMotivoAmonestacion.Text;
                dwD["PORCENTAJE_AMONESTACION"] = PnlAmonestacion.Visible == true ? ddlPorcentajeAmonesatcion.SelectedValue : "0";
                dtAmonestacion.Rows.Add(dwD);
            }

            #endregion
            //FIN DATATABLES

            if (txtTlfConv.Text == "" || txtTlfConv.Text == null)
                txtTlfConv.Text = ".";

            if (txtCel1.Text == "" || txtCel1.Text == null)
                txtCel1.Text = ".";

            if (txtCel2.Text == "" || txtCel2.Text == null)
                txtCel2.Text = ".";

            if (txtFechaSalida.Text.Length == 0)
            {
                txtFechaSalida.Text = "01/01/1900";
            }

            string aplicaBonificacion = chckAplicaBonificacion.Checked ? "S" : "N";
            string actividad = ddlActividadCargoIEES.SelectedValue.ToString();
            string tipoContrato = ddlTipoContrato.SelectedValue.ToString();


            #region
            bool b = (new clsNomina(objGen)).MantEmpleado(sAccion,
                                                          Sysdate,
                                                          objUse.SCodigoUser,
                                                          objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, txtCodEmp.Text,
                                                          txtCodReferencia.Text ==""?"0": txtCodReferencia.Text, txtCodSocio.Text, ddlCodigoEstadoEmp.SelectedValue,
                                                          ddlTipoIdEmp.SelectedValue, txtIdEmp.Text, txtApePatEmp.Text, txtApMatEmp.Text,
                                                          txtNomEmp.Text, ddlEstadoCivil.SelectedValue, generoEmp, ddlProfesionEmp.SelectedValue,
                                                          ddlInstruccionEmp.SelectedValue, txtCodLugNacEmp.Text, txtNacionalidadEmp.Text, txtFecNacEmpleado.CalendarDateString,
                                                          ddlTipoEmpleado.SelectedValue, ddlCodDep.SelectedValue, txtCodigoCargo.Text, txtSueldoEmp.Text==""?"0": txtSueldoEmp.Text,
                                                          txtBaseIess.Text == ""?"0": txtBaseIess.Text, txtTipoSangreEmp.Text, txtFechaIngreso.Text,
                                                          txtFechaSalida.Text, txtMotivoSalida.Text, chkAportaIess.Checked ? "S" : "N",
                                                          txtPorcIess.Text == ""?"0": txtPorcIess.Text, txtNucleoFamiliar.Text.Length == 0 ? "0" : txtNucleoFamiliar.Text, txtCargasFamiliares.Text,
                                                          chkHabEspeciales.Checked ? "S" : "N", txtObservacion.Text, txtFecIniViveEmp.CalendarDateString,
                                                          /*txtReferencia.Text*/ddlTipoPropiedadVive.SelectedValue, ddlTipoTiempo.SelectedValue, txtTiempoResidencia.Text,
                                                          txtCodDirEmpleado.Text, txtCallePrincipalEmp.Text, txtCalleSecEmp.Text, txtNumCasaEmp.Text,
                                                          txtSector.Text, txtBarrioEmp.Text, txtReferencia.Text, txtTlfConv.Text, txtCel1.Text,
                                                          txtCel2.Text, txtEmail.Text, txtLatitud.Text, txtLongitud.Text, ddlTipoIdCony.SelectedValue, txtNumIdCony.Text,
                                                          generoCony, ddlProfCony.SelectedValue, txtCodOcupacionCony.Text, ddlInstruccionCony.SelectedValue,
                                                          txtCodDirConyuge.Text, fechaNacCony, txtNombresCony.Text, txtApellidosCony.Text, chkTrabajaCony.Checked ? "S" : "N",
                                                          fecInitrabCony, fecFintrabCony, txtLugTrabCony.Text, txtCargoCony.Text, chkSeparacionBienesCony.Checked ? "S" : "N",
                                                          chkLiqSocCony0.Checked ? "S" : "N", txtIngresosCony.Text, txtTipoDiscapacidad.Text, txtNumCarConadis.Text,
                                                          ddlTipoPropiedadVive.SelectedValue, out sMensaje, out sPVError, out sError,
                                                          //Datos estudios Generales,
                                                          txtNombrePrimaria.Text, txtCodLugarPrimaria.Text,
                                                          txtFecIniPrimaria.CalendarDateString, txtFecFinPrimaria.CalendarDateString, txtObservacionPrimaria.Text,
                                                          txtNombreSecundaria.Text, txtCodLugarSecundaria.Text, txtFecIniSecundaria.CalendarDateString, txtFecFinSecundaria.CalendarDateString,
                                                          txtTituloSecundaria.Text, txtObservacionSecundaria.Text,

                                                          //DATATABLES
                                                          "S", dtEstudiosSuperiores,
                                                          dtEstudiosAdicionales,
                                                          dtHistoLab,
                                                          dtRefPer,
                                                          dtDatosHijos,
                                                          dtBienesInm,
                                                          dtBienesMueb,
                                                          dtEfectivo,
                                                          dtPasivo,
                                                          dtTarCred,
                                                          dtMovPersonalCargos,
                                                          dtEncargos,
                                                          dtClimaLaboral,
                                                          dtDesem,
                                                          dtAmonestacion,
                                                          dtCapacitaciones,
                                                          txtCodigoMarcacion.Text == ""?"0": txtCodigoMarcacion.Text,
                                                          ddlCuentaAhorros.SelectedValue,
                                                          ddlSucursalLabora.SelectedValue,
                                                          ddlJefeInmediato.SelectedValue,
                                                          chkHabEspeciales.Checked ? "S" : "N", chkDiscapacidad.Checked ? "S" : "N",
                                                          txtPorceDiscapacidad.Text.Length == 0 ? "0" : txtPorceDiscapacidad.Text, txtNombreSustituto.Text, txtIDSustituto.Text,
                                                          txtFechaSeleccion.Text.Length == 0 ? "01/01/1900" : txtFechaSeleccion.Text,
                                                          txtFechaReclutamiento.Text.Length == 0 ? "01/01/1900" : txtFechaReclutamiento.Text, objUse.SNombreMaquina,
                                                          aplicaBonificacion,
                                                          tipoContrato,
                                                          actividad,
                                                          ddlBonificacionEduacion.SelectedValue,
                                                          txtBonificacionResponsabilidad.Text ==""?"0": txtBonificacionResponsabilidad.Text, checkActualizaFechaEncargo.Checked ? "S":"N",txtFechaFinEncargo.Text,
                                                          out sOUTFechaSeleccion, out sOUTFechaReclutamiento
                                                          );
            #endregion

            if (b && sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {

                    envioDeCorreo();

                    txtCodEmp_TextChanged(null, null); 

                    OKMessageBox1.ShowMessage("DATOS GUARDADOS EXITOSAMENTE!");


                    //txtCodEmp_TextChanged(null, null);

                    //chkModificaInfoCA.Checked = false;
                    //chkModificaInfoCA_CheckedChanged(null, null);

                    //chkModificaInfoEncargos.Checked = false;
                    //chkModificaInfoEncargos_CheckedChanged(null, null);

                    //chkModificaClimaLaboral.Checked = false;
                    //chkModificaClimaLaboral_CheckedChanged(null, null);

                    //chkModificaDesempeno.Checked = false;
                    //chkModificaDesempeno_CheckedChanged(null, null);

                    //chkModificaAmonestaciones.Checked = false;
                    //chkModificaAmonestaciones_CheckedChanged(null, null);



                    //OKMessageBox1.ShowMessage("DATOS GUARDADOS EXITOSAMENTE!");
                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CREAR MODIFICAR ELIMINAR EMPLEADO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CREAR MODIFICAR ELIMINAR EMPLEADO");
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


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CREAR MODIFICAR ELIMINAR EMPLEADO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CREAR MODIFICAR ELIMINAR EMPLEADO");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CREAR MODIFICAR ELIMINAR EMPLEADO", "" + ex + sError + sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CREAR MODIFICAR ELIMINAR EMPLEADO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }



        }
    }

    void EliminarEmpleado()
    {
        try
        {
            if ((new clsNomina((objGeneral)Session["servidor"])).EliminarEmpleados(txtCodEmpNuevo.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sMensaje, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    OKMessageBox2.ShowMessage(sMensaje);
                }
                else
                {



                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELIMINAR EMPLEADO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELIMINAR EMPLEADO");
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



                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINAR EMPLEADO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINAR EMPLEADO");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR EMPLEADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR EMPLEADO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void RecuperarImagenesEmpleados()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dtimg = (new clsInformacion(objGen)).CargarDatosSql("select * from fotos_empleados where codigo_empleado=" + lblCodigoEmpleado.Text + "order by num_id_imagen", out sError);
            if (sError.Length == 0)
            {
                grdImgEmp.DataSource = dtimg.Tables[0];
                grdImgEmp.DataBind();
            }
            else
            {


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RECUPERAR IMAGENES EMPLEADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RECUPERAR IMAGENES EMPLEADOS");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RECUPERAR IMAGENES EMPLEADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RECUPERAR IMAGENES EMPLEADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void SeleccionaImgIngresada()
    {
        try
        {
            string sConsulta;
            for (int i = 0; i < grdImgEmp.Rows.Count; i++)
            {
                if (((Label)grdImgEmp.Rows[i].FindControl("lblNumImgGRDIMAGENES")).Text == lblNumImagenEmpl.Text)
                {
                    sConsulta = "select imagen from fotos_empleados where codigo_empleado=" + lblCodigoEmpleado.Text + " and num_id_imagen=" + lblNumImagenEmpl.Text;
                    ImgFoto.ImageUrl = "~/ImagenesSistema.ashx?CONSULTA=" + sConsulta + "&CAMPO=imagen";
                    grdImgEmp.Rows[0].BackColor = System.Drawing.Color.Yellow;
                    return;
                }
            }
        }
        catch (Exception ex)
        {


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR IMAGEN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR IMAGEN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void Limpiar()
    {
        lblNumImagenEmpl.Text = null;
        lblSolicitud.Text = null;
        txtDescripcionImgEmp.Text = null;
    } 

    void limpiarCamposAdicionales()
    {
        ddlBonificacionEduacion.SelectedIndex = 0;
        txtBonificacionResponsabilidad.Text = "0";
        ddlActividadCargoIEES.SelectedIndex = 0;
        ddlTipoContrato.SelectedIndex = 0;
        PnlAmonestacion.Visible = false;
        ddlSucursalLabora.Enabled = true;
    }

    void GuardarImagenes()
    {
        string sError = "", PV_Error = "", sMensaje = "", sNumImagen = "";
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            if (lblCodigoEmpleado.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que recuperar un Empleado para Guardar las Imagenes...");
                return;
            }
            if (FileUpload1.HasFile)
            {
                using (BinaryReader reader1 = new BinaryReader(FileUpload1.PostedFile.InputStream))
                {
                    byte[] image1 = reader1.ReadBytes(FileUpload1.PostedFile.ContentLength);

                    if ((new clsImagenes((objGeneral)Session["servidor"])).GuardarImagenesEmpleados(lblCodigoEmpleado.Text, image1, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                           ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                           txtDescripcionImgEmp.Text, lblNumImagenEmpl.Text, lblSolicitud.Text, out sNumImagen, out sMensaje, out PV_Error, out sError))
                    {
                        if (PV_Error.Length == 0)
                        {
                            lblNumImagenEmpl.Text = sNumImagen;
                            RecuperarImagenesEmpleados();
                            SeleccionaImgIngresada();
                            Limpiar();
                            OKMessageBox1.ShowMessage(sMensaje);
                        }
                        else
                        {


                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR IMAGENES", PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR IMAGENES");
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

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR IMAGENES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR IMAGENES");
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
            else
            {
                OKMessageBox1.ShowMessage("Todas las imágenes son obligatorias");
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR IMAGENES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR IMAGENES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void EliminarImagenes()
    {
        string sError = "", PV_Error = "", sMensaje = "", sNumImagen = "";
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            byte[] image1 = null;

            if ((new clsImagenes((objGeneral)Session["servidor"])).GuardarImagenesEmpleados(lblCodigoEmpleado.Text, image1, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                   ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                   txtDescripcionImgEmp.Text, lblNumImagenEmpl.Text, lblSolicitud.Text, out sNumImagen, out sMensaje, out PV_Error, out sError))
            {
                if (PV_Error.Length == 0)
                {
                    RecuperarImagenesEmpleados();
                    ImgFoto.ImageUrl = null;
                    Limpiar();
                    OKMessageBox1.ShowMessage(sMensaje);
                }
                else
                {


                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELIMINAR IMAGENES PRODUCTOS", PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELIMINAR IMAGENES PRODUCTOS");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINAR IMAGENES PRODUCTOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINAR IMAGENES PRODUCTOS");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR PRODUCTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR PRODUCTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs e)
    {
        CrearModificarEliminar("GRABAR");


    }

    void omb_NO1ButtonPressed(object sender, EventArgs e)
    {
        Response.Redirect("mantEmp.aspx");
    }

    void omb_SI2ButtonPressed(object sender, EventArgs e)
    {
        EliminarEmpleado();
        //CrearModificarEliminar("ELIMINAR");
        //Response.Redirect("mantEmp.aspx", true);
    }

    void omb_NO2ButtonPressed(object sender, EventArgs e)
    {
        Response.Redirect("mantEmp.aspx", true);
    }

    void omb_SI3ButtonPressed(object sender, EventArgs e)
    {
        lblSolicitud.Text = null;
        lblSolicitud.Text = "ELIMINAR";
        EliminarImagenes();
    }

    void omb_NO3ButtonPressed(object sender, EventArgs e)
    {
        Limpiar();
    }

    void omb_OK2ButtonPressed(object sender, EventArgs e)
    {
        Response.Redirect("~/Nomina/mantEmp.aspx");
    }
    protected void ddlProfesionEmp_SelectedIndexChanged(object sender, EventArgs e) { }

    protected void ddlProfCony_SelectedIndexChanged(object sender, EventArgs e) { txtProfCony.Text = ddlProfCony.SelectedValue; }
    protected void txtProfCony_TextChanged(object sender, EventArgs e)
    {
        try { ddlProfCony.SelectedValue = txtProfCony.Text; }
        catch
        {
            ddlProfCony.SelectedIndex = 0;
            ddlProfCony_SelectedIndexChanged(null, null);
        }
    }

    protected void ddlInstruccionEmp_SelectedIndexChanged(object sender, EventArgs e) { }

    protected void ddlInstruccionCony_SelectedIndexChanged(object sender, EventArgs e) { txtInstruccionCony.Text = ddlInstruccionCony.SelectedValue; }

    protected void txtInstruccionCony_TextChanged(object sender, EventArgs e)
    {
        try { ddlInstruccionCony.SelectedValue = txtInstruccionCony.Text; }
        catch
        {
            ddlInstruccionCony.SelectedIndex = 0;
            ddlInstruccionCony_SelectedIndexChanged(null, null);
        }
    }

    protected void ddlTipoIdEmp_SelectedIndexChanged(object sender, EventArgs e) { txtTipoIdEmp.Text = ddlTipoIdEmp.SelectedValue; }

    protected void txtTipoIdEmp_TextChanged(object sender, EventArgs e)
    {
        try { ddlTipoIdEmp.SelectedValue = txtTipoIdEmp.Text; }
        catch
        {
            ddlTipoIdEmp.SelectedIndex = 0;
            ddlTipoIdEmp_SelectedIndexChanged(null, null);
        }
    }

    protected void ddlTipoIdCony_SelectedIndexChanged(object sender, EventArgs e) { txtTipoIdCony.Text = ddlTipoIdCony.SelectedValue; }

    protected void txtTipoIdCony_TextChanged(object sender, EventArgs e)
    {
        try { ddlTipoIdCony.SelectedValue = txtTipoIdCony.Text; }
        catch
        {
            ddlTipoIdCony.SelectedIndex = 0;
            ddlTipoIdCony_SelectedIndexChanged(null, null);
        }
    }

    protected void ddlEstadoCivil_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            txtEstadoCivil.Text = ddlEstadoCivil.SelectedValue;
            if (ddlEstadoCivil.SelectedValue == "2" || ddlEstadoCivil.SelectedValue == "3" || ddlEstadoCivil.SelectedValue == "4")
            {
                #region
                txtNumIdCony.Text = null;
                txtNumIdCony.Enabled = false;

                txtNombresCony.Text = null;
                txtNombresCony.Enabled = false;

                txtApellidosCony.Text = null;
                txtApellidosCony.Enabled = false;

                txtCodDirConyuge.Text = null;

                //txtFecNacCony.CalendarDate = System.DateTime.Now; 
                txtFecNacCony.Enabled = false;

                txtLugTrabCony.Text = null;
                txtLugTrabCony.Enabled = false;

                txtCodOcupacionCony.Text = null;
                txtCodOcupacionCony.Enabled = false;

                txtCargoCony.Text = null;
                txtCargoCony.Enabled = false;

                //txtFecIniTrabajaCony.CalendarDate = Convert.ToDateTime("2000-01-01");
                txtFecIniTrabajaCony.Enabled = false;

                //txtFecFinTrabajaCony.CalendarDate = Convert.ToDateTime("2000-01-01");
                txtFecFinTrabajaCony.Enabled = false;

                txtIngresosCony.Text = null;
                txtIngresosCony.Enabled = false;

                ddlTipoIdCony.Enabled = false;
                btnBuscarLugNaciCony.Enabled = false;
                ddlProfCony.Enabled = false;
                chkTrabajaCony.Enabled = false;
                ddlInstruccionCony.Enabled = false;
                chkSeparacionBienesCony.Enabled = false;
                rdFemCony.Enabled = false;
                rdFemCony.Checked = true;
                rdMasCony.Enabled = false;
                rdMasCony.Checked = false;
                #endregion
            }
            if (ddlEstadoCivil.SelectedValue == "1" || ddlEstadoCivil.SelectedValue == "5")
            {
                #region
                txtNumIdCony.Enabled = true;
                txtNombresCony.Enabled = true;
                txtApellidosCony.Enabled = true;
                txtFecNacCony.Enabled = true;
                txtLugTrabCony.Enabled = true;
                txtCodOcupacionCony.Enabled = true;
                txtCargoCony.Enabled = true;
                txtFecIniTrabajaCony.Enabled = true;
                txtFecFinTrabajaCony.Enabled = true;
                txtIngresosCony.Enabled = true;

                ddlTipoIdCony.Enabled = true;
                btnBuscarLugNaciCony.Enabled = true;
                ddlProfCony.Enabled = true;
                chkTrabajaCony.Enabled = true;
                chkSeparacionBienesCony.Enabled = true;
                ddlInstruccionCony.Enabled = true;
                rdFemCony.Enabled = true;
                rdMasCony.Enabled = true;
                #endregion
            }
        }
        catch (Exception ex) { OKMessageBox1.ShowMessage("ERROR: " + ex); }
    }

    protected void txtEstadoCivil_TextChanged(object sender, EventArgs e)
    {
        try { ddlEstadoCivil.SelectedValue = txtEstadoCivil.Text; }
        catch
        {
            ddlEstadoCivil.SelectedIndex = 0;
            ddlEstadoCivil_SelectedIndexChanged(null, null);
        }
    }

    protected void ddlTipoTiempo_SelectedIndexChanged(object sender, EventArgs e) { }

    protected void ddlTipoEmpleado_SelectedIndexChanged(object sender, EventArgs e) {
        if (ddlTipoEmpleado.SelectedValue == "2")
        {
            ddlSucursalLabora.SelectedValue = "0";
            ddlSucursalLabora_SelectedIndexChanged(null, null);
            ddlSucursalLabora.Enabled = false;

            ddlJefeInmediato.SelectedValue = "0";
            ddlJefeInmediato_SelectedIndexChanged(null, null);

        }
        else
        {
            ddlSucursalLabora.SelectedIndex = 0;
            ddlSucursalLabora_SelectedIndexChanged(null, null);
            ddlSucursalLabora.Enabled = true;

            ddlJefeInmediato.SelectedValue = "1";
            ddlJefeInmediato_SelectedIndexChanged(null, null);
        }
    
    }

    protected void ddlCodigoEstadoEmp_SelectedIndexChanged(object sender, EventArgs e) { }

    protected void ddlTipoPropiedadVive_SelectedIndexChanged(object sender, EventArgs e) { }

    protected void chkLiqSocCony_CheckedChanged(object sender, EventArgs e) { }

    protected void txtCodEmp_TextChanged(object sender, EventArgs e)
    {
        try
        {
            actualizarDatosEncargo();

            limpiarCamposAdicionales();
            chkModificaInfoCA.Checked = false;
            chkModificaInfoCA_CheckedChanged(null, null);


            chkModificaInfoEncargos.Checked = false;
            pnlEncargos.Enabled = false;
            chkModificaInfoEncargos_CheckedChanged(null, null); 


            chckCambioLugarDeTrabajo.Checked = false;
            chckCambioLugarDeTrabajo_CheckedChanged(null, null);

            chkModificaClimaLaboral.Checked = false;
            chkModificaClimaLaboral_CheckedChanged(null, null);

            chkModificaDesempeno.Checked = false;
            chkModificaDesempeno_CheckedChanged(null, null);

            chkModificaAmonestaciones.Checked = false;
            chkModificaAmonestaciones_CheckedChanged(null, null);

            Limpiar();
            CargarCampos();
            CargarEstudiosGen();
            VerHistorialVacaciones();
            VerHistorialAmonestaciones();


            if (ddlEstadoCivil.SelectedValue == "2" || ddlEstadoCivil.SelectedValue == "3" || ddlEstadoCivil.SelectedValue == "4")
            {
                #region
                txtNumIdCony.Enabled = false;
                txtNombresCony.Enabled = false;
                txtApellidosCony.Enabled = false;
                txtFecNacCony.Enabled = false;
                txtLugTrabCony.Enabled = false;
                txtCodOcupacionCony.Enabled = false;
                txtCargoCony.Enabled = false;
                txtFecIniTrabajaCony.Enabled = false;
                txtFecFinTrabajaCony.Enabled = false;
                txtIngresosCony.Enabled = false;
                ddlTipoIdCony.Enabled = false;
                btnBuscarLugNaciCony.Enabled = false;
                ddlProfCony.Enabled = false;
                chkTrabajaCony.Enabled = false;
                ddlInstruccionCony.Enabled = false;
                chkSeparacionBienesCony.Enabled = false;
                rdFemCony.Enabled = false;
                rdFemCony.Checked = true;
                rdMasCony.Enabled = false;
                rdMasCony.Checked = false;
                #endregion
            }
            if (ddlEstadoCivil.SelectedValue == "1" || ddlEstadoCivil.SelectedValue == "5")
            {
                #region
                txtNumIdCony.Enabled = true;
                txtNombresCony.Enabled = true;
                txtApellidosCony.Enabled = true;
                txtFecNacCony.Enabled = true;
                txtLugTrabCony.Enabled = true;
                txtCodOcupacionCony.Enabled = true;
                txtCargoCony.Enabled = true;
                txtFecIniTrabajaCony.Enabled = true;
                txtFecFinTrabajaCony.Enabled = true;
                txtIngresosCony.Enabled = true;

                ddlTipoIdCony.Enabled = true;
                btnBuscarLugNaciCony.Enabled = true;
                ddlProfCony.Enabled = true;
                chkTrabajaCony.Enabled = true;
                chkSeparacionBienesCony.Enabled = true;
                ddlInstruccionCony.Enabled = true;
                rdFemCony.Enabled = true;
                rdMasCony.Enabled = true;
                #endregion
            }

            btnGuardar.Enabled = true;
            btnEliminar.Enabled = true;
        }
        catch (Exception ex)
        {


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CAMBIO CODIGO EMPLEADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CAMBIO CODIGO EMPLEADO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void txtCodLugNacEmp_TextChanged(object sender, EventArgs e) { }

    protected void ddlCodDep_SelectedIndexChanged(object sender, EventArgs e) { }

    protected void txtCodEmpNuevo_TextChanged(object sender, EventArgs e) { }

    protected void txtIdEmp_TextChanged(object sender, EventArgs e)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        string valida = "", cod, rs, PV_Error;


        try
        {
            if (txtCodSocio.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el código del socio...");
                return;
            }

            DataSet dsVCed = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select * from nom_empleados where numero_identificacion='" + txtIdEmp.Text + "'", out sError));
            if (sError.Length == 0)
            {
                if (dsVCed.Tables[0].Rows.Count != 0)
                {
                    cod = dsVCed.Tables[0].Rows[0]["codigo_empleado"].ToString();
                    rs = dsVCed.Tables[0].Rows[0]["mcli_apellido_pat"].ToString() + " " + dsVCed.Tables[0].Rows[0]["mcli_apellido_mat"].ToString() + " " + dsVCed.Tables[0].Rows[0]["mcli_nombres"].ToString();
                    btnGuardar.Enabled = true;
                    OKMessageBox1.ShowMessage("No puede ingresar a esta persona porque ya es Empleado con el Codigo # " + cod + " Nombres: " + rs);
                    return;
                }
                else
                {
                    btnGuardar.Enabled = false;
                }
            }
            else
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VERIFICAR EMPLEADO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VERIFICAR EMPLEADO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            DataSet dsValCedRUC = ((new clsNomina((objGeneral)Session["servidor"])).ValidaCedulaRuc(txtIdEmp.Text, out valida, out PV_Error, out sError));

            if (sError.Length == 0)
            {
                if (PV_Error.Length == 0)
                {
                    if (valida.Equals("S"))
                    {
                        txtIdEmp.ForeColor = System.Drawing.Color.Black;
                        txtApePatEmp.Focus();
                        btnGuardar.Enabled = true;
                    }
                    else
                    {
                        txtIdEmp.ForeColor = System.Drawing.Color.Red;
                        btnGuardar.Enabled = false;
                        OKMessageBox1.ShowMessage("El Numero de Identificacion es Incorrecto...");
                        return;
                    }
                }
                else
                {
                    txtIdEmp.ForeColor = System.Drawing.Color.Red;
                    btnGuardar.Enabled = false;
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : VALIDA CEDULA RUC", PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : VALIDA CEDULA RUC");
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
                txtIdEmp.ForeColor = System.Drawing.Color.Red;
                btnGuardar.Enabled = false;

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA CEDULA RUC", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA CEDULA RUC");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VALIDA CEDULA RUC", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VALIDA CEDULA RUC");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    protected void txtNumIdCony_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlEstadoCivil.SelectedValue == "1" || ddlEstadoCivil.SelectedValue == "5")
            {
                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];
                string valida = "N", PV_Error;

                DataSet dsValCedRUC = ((new clsNomina((objGeneral)Session["servidor"])).ValidaCedulaRuc(txtNumIdCony.Text, out valida, out PV_Error, out sError));

                if (sError.Length == 0)
                {
                    if (PV_Error.Length == 0)
                    {
                        if (valida.Equals("S"))
                        {
                            txtIdEmp.ForeColor = System.Drawing.Color.Black;
                            txtApePatEmp.Focus();
                            btnGuardar.Enabled = true;
                        }
                        else
                        {
                            txtIdEmp.ForeColor = System.Drawing.Color.Red;
                            btnGuardar.Enabled = false;
                            OKMessageBox1.ShowMessage("El Numero de Identificacion es Incorrecto...");
                            return;
                        }
                    }
                    else
                    {
                        txtIdEmp.ForeColor = System.Drawing.Color.Red;
                        btnGuardar.Enabled = false;

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : VALIDA CEDULA RUC", PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : VALIDA CEDULA RUC");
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
                    txtIdEmp.ForeColor = System.Drawing.Color.Red;
                    btnGuardar.Enabled = false;
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA CEDULA RUC", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA CEDULA RUC");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VALIDA CEDULA RUC", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VALIDA CEDULA RUC");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlCodigoEstudioAdicional_SelectedIndexChanged(object sender, EventArgs e) { }

    protected void grdEstudiosSuperiores_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.ToString() == "seleccionar")
            {
                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdEstudiosSuperiores.Rows[index];
                ////////////////////////////////////////////
                for (int i = 0; i < grdEstudiosSuperiores.Rows.Count; i++) { grdEstudiosSuperiores.Rows[i].BackColor = System.Drawing.Color.White; }
                grdEstudiosSuperiores.Rows[index].BackColor = System.Drawing.Color.Aqua;
                ////////////////////////////////////////////

                //DateTime FechaRegistro;

                lblEstudiosSuperiores.Text = "MOD";
                lblNumGridUniversidad.Text = index.ToString();

                txtIdEstudiosSuperiores.Text = ((Label)grdEstudiosSuperiores.Rows[index].FindControl("lblIdGRDESTSUPE")).Text;// row.Cells[0].Text;
                txtInstitucionEstudiosSuperiores.Text = ((Label)grdEstudiosSuperiores.Rows[index].FindControl("lblInstitucionGRDESTSUPE")).Text;//row.Cells[2].Text;
                txtFechaIniciaUniversidad.CalendarDate = Convert.ToDateTime(Convert.ToDateTime(((Label)grdEstudiosSuperiores.Rows[index].FindControl("lblFechaIncialGRDESTSUPE")).Text/*row.Cells[3].Text*/).ToString("dd/MM/yyyy"));
                txtFechaTerminaUnversidad.CalendarDate = Convert.ToDateTime(Convert.ToDateTime(((Label)grdEstudiosSuperiores.Rows[index].FindControl("lblFechaFinalGRDESTSUPE")).Text/*row.Cells[4].Text*/).ToString("dd/MM/yyyy"));
                txtTituloUniversitario.Text = ((Label)grdEstudiosSuperiores.Rows[index].FindControl("lblTituloGRDESTSUPE")).Text;//row.Cells[1].Text;
                ddlTipoTituloUniversitario.SelectedValue = ((Label)grdEstudiosSuperiores.Rows[index].FindControl("lblTipoGRDESTSUPE")).Text;//row.Cells[5].Text;
                txtTituloReconocidoPor.Text = ((Label)grdEstudiosSuperiores.Rows[index].FindControl("lblReconocidoPorGRDESTSUPE")).Text;//row.Cells[8].Text;
                txtNumRegistroTituloUniversitario.Text = ((Label)grdEstudiosSuperiores.Rows[index].FindControl("lblRegistroGRDESTSUPE")).Text;//row.Cells[6].Text;
                txtObservacionUniversidad.Text = ((Label)grdEstudiosSuperiores.Rows[index].FindControl("lblObservacionesGRDESTSUPE")).Text;//row.Cells[9].Text;
                //FechaRegistro = Convert.ToDateTime(Convert.ToDateTime(row.Cells[7].Text).ToString("dd/MM/yyyy"));

                if (((Label)grdEstudiosSuperiores.Rows[index].FindControl("lblFechaRegistroGRDESTSUPE")).Text/*row.Cells[7].Text*/ == null || ((Label)grdEstudiosSuperiores.Rows[index].FindControl("lblFechaRegistroGRDESTSUPE")).Text/*row.Cells[7].Text*/ == "&nbsp;") { txtFecRegistroTituloUniversitario.CalendarDate = DateTime.Today; }
                else { txtFecRegistroTituloUniversitario.CalendarDate = Convert.ToDateTime(Convert.ToDateTime(((Label)grdEstudiosSuperiores.Rows[index].FindControl("lblFechaRegistroGRDESTSUPE")).Text/*row.Cells[7].Text*/).ToString("dd/MM/yyyy")); }
                #region VACACIONES NUEVO FORMATO
                ddlTipoEstudiosSup.SelectedValue = ((Label)grdEstudiosSuperiores.Rows[index].FindControl("lblTipoEstudiosCodSUPE")).Text.Trim().Length == 0 ? "1" : ((Label)grdEstudiosSuperiores.Rows[index].FindControl("lblTipoEstudiosCodSUPE")).Text;//row.Cells[10].Text;
                #endregion
            }

            if (e.CommandName.ToString() == "eliminar")
            {
                try
                {
                    int rowNum = int.Parse(e.CommandArgument.ToString());

                    DataTable dtEstudiosSuperiores = (DataTable)ViewState["EstudiosSuperiores"];
                    dtEstudiosSuperiores.Rows.RemoveAt(rowNum);
                    ViewState["EstudiosSuperiores"] = dtEstudiosSuperiores;
                    grdEstudiosSuperiores.DataSource = dtEstudiosSuperiores;
                    grdEstudiosSuperiores.DataBind();
                }
                catch (Exception ex)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR DATOS ESTUDIOS SUPERIORES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR DATOS ESTUDIOS SUPERIORES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRID ESTUDIOS ADICIONALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GRID ESTUDIOS SUPERIORES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdEstudiosAdicionales_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.ToString() == "seleccionar")
            {
                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdEstudiosAdicionales.Rows[index];
                ////////////////////////////////////////////
                for (int i = 0; i < grdEstudiosAdicionales.Rows.Count; i++) { grdEstudiosAdicionales.Rows[i].BackColor = System.Drawing.Color.White; }
                grdEstudiosAdicionales.Rows[index].BackColor = System.Drawing.Color.Aqua;
                ////////////////////////////////////////////

                lblEstudiosAdicionales.Text = "MOD";
                lblNumGridEstudiosAdi.Text = index.ToString();

                txtIdEstudiosAdicionales.Text = ((Label)grdEstudiosAdicionales.Rows[index].FindControl("lblIdGRDESTADI")).Text;//row.Cells[0].Text;
                ddlCodigoEstudioAdicional.SelectedValue = ((Label)grdEstudiosAdicionales.Rows[index].FindControl("lblCodEstGRDESTADI")).Text;//row.Cells[1].Text;
                txtNomInstitucionEstudiosAdicionales.Text = ((Label)grdEstudiosAdicionales.Rows[index].FindControl("lblInstitucionGRDESTADI")).Text;//row.Cells[3].Text;
                txtFechaIniciaEstudiosAdicionales.CalendarDate = Convert.ToDateTime(Convert.ToDateTime(((Label)grdEstudiosAdicionales.Rows[index].FindControl("lblFechaIniGRDESTADI")).Text/*row.Cells[4].Text*/).ToString("dd/MM/yyyy"));
                txtFechaTerminaEstudiosAdicionales.CalendarDate = Convert.ToDateTime(Convert.ToDateTime(((Label)grdEstudiosAdicionales.Rows[index].FindControl("lblFechaFinalGRDESTADI")).Text/*row.Cells[5].Text*/).ToString("dd/MM/yyyy"));
                txtHorasEstudiosAdicionales.Text = ((Label)grdEstudiosAdicionales.Rows[index].FindControl("lblNumHorasGRDESTADI")).Text;//row.Cells[6].Text;
                txtTituloEstudiosAdicionales.Text = ((Label)grdEstudiosAdicionales.Rows[index].FindControl("lblTituloGRDESTADI")).Text;//row.Cells[2].Text;
                ddlTipoEstudiosAdicionales.SelectedValue = ((Label)grdEstudiosAdicionales.Rows[index].FindControl("lblTipoGRDESTADI")).Text;//row.Cells[7].Text;
                txtReconocidoPorEstudiosAdicionales.Text = ((Label)grdEstudiosAdicionales.Rows[index].FindControl("lblRecoPorGRDESTADI")).Text;//row.Cells[8].Text;
                txtNumRegistroEstudiosAdicionales.Text = ((Label)grdEstudiosAdicionales.Rows[index].FindControl("lblRegistroGRDESTADI")).Text;//row.Cells[9].Text;
                //txtFechaRegistroEstudiosAdicionales.CalendarDate = Convert.ToDateTime(Convert.ToDateTime(row.Cells[10].Text).ToString("dd/MM/yyyy"));
                txtPuntosEstudiosAdicionales.Text = ((Label)grdEstudiosAdicionales.Rows[index].FindControl("lblPuntosGRDESTADI")).Text;//row.Cells[12].Text;
                txtObservacionEstudiosAdicionales.Text = ((Label)grdEstudiosAdicionales.Rows[index].FindControl("lblObservacionesGRDESTADI")).Text;//row.Cells[11].Text;

                if (((Label)grdEstudiosAdicionales.Rows[index].FindControl("lblFechaRegistroGRDESTADI")).Text/*row.Cells[10].Text*/ == null ||
                    ((Label)grdEstudiosAdicionales.Rows[index].FindControl("lblFechaRegistroGRDESTADI")).Text/*row.Cells[10].Text*/ == "&nbsp;")
                {
                    txtFechaRegistroEstudiosAdicionales.CalendarDate = DateTime.Today;
                }
                else
                {
                    txtFechaRegistroEstudiosAdicionales.CalendarDate = Convert.ToDateTime(Convert.ToDateTime(((Label)grdEstudiosAdicionales.Rows[index].FindControl("lblFechaRegistroGRDESTADI")).Text/*row.Cells[10].Text*/).ToString("dd/MM/yyyy"));
                }
            }

            if (e.CommandName.ToString() == "eliminar")
            {
                try
                {
                    int rowNum = int.Parse(e.CommandArgument.ToString());

                    DataTable dtEstudiosAdicionales = (DataTable)ViewState["EstudiosAdicionales"];
                    dtEstudiosAdicionales.Rows.RemoveAt(rowNum);
                    ViewState["EstudiosAdicionales"] = dtEstudiosAdicionales;
                    grdEstudiosAdicionales.DataSource = dtEstudiosAdicionales;
                    grdEstudiosAdicionales.DataBind();
                }
                catch (Exception ex)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR DATOS ESTUDIOS ADICIONALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR DATOS ESTUDIOS ADICIONALES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRID ESTUDIOS ADICIONALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GRID ESTUDIOS ADICIONALES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdHistorialLaboral_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.ToString() == "seleccionar")
            {
                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdHistorialLaboral.Rows[index];
                ////////////////////////////////////////////
                for (int i = 0; i < grdHistorialLaboral.Rows.Count; i++) { grdHistorialLaboral.Rows[i].BackColor = System.Drawing.Color.White; }
                grdHistorialLaboral.Rows[index].BackColor = System.Drawing.Color.Aqua;
                ////////////////////////////////////////////

                lblHistorialLaboral.Text = "MOD";
                lblNumGridHistoLab.Text = index.ToString();

                txtIdHistorialLaboral.Text = ((Label)grdHistorialLaboral.Rows[index].FindControl("lblIdGRDHISLAB")).Text;//row.Cells[0].Text;
                txtEmpresaHistorialLaboral.Text = ((Label)grdHistorialLaboral.Rows[index].FindControl("lblEmpresaGRDHISLAB")).Text;//row.Cells[1].Text;
                txtContactoHistorialLaboral.Text = ((Label)grdHistorialLaboral.Rows[index].FindControl("lblContactoGRDHISLAB")).Text;//row.Cells[2].Text;
                txtCodLugarEmpresaHistorialLaboral.Text = ((Label)grdHistorialLaboral.Rows[index].FindControl("lblLugarEmpresaGRDHISLAB")).Text;//row.Cells[3].Text;
                txtLugarEmpresaHistorialLaboral.Text = ((Label)grdHistorialLaboral.Rows[index].FindControl("lblDescripLugarEmpresaGRDHISLAB")).Text;
                txtTlfHistorialLaboral.Text = ((Label)grdHistorialLaboral.Rows[index].FindControl("lblTelefonoEmpresaGRDHISLAB")).Text;//row.Cells[5].Text;
                txtDirHistorialLaboral.Text = ((Label)grdHistorialLaboral.Rows[index].FindControl("lblDireccionEmpresaGRDHISLAB")).Text;//row.Cells[4].Text;
                txtFechaIngresoHistorialLaboral.Text = Convert.ToDateTime(((Label)grdHistorialLaboral.Rows[index].FindControl("lblFechaIngresoGRDHISLAB")).Text).ToString("dd/MM/yyyy");
                txtFechaSalidaHistorialLaboral.Text = Convert.ToDateTime(((Label)grdHistorialLaboral.Rows[index].FindControl("lblFechaSalidaGRDHISLAB")).Text).ToString("dd/MM/yyyy");
                txtCargoHistorialLaboral.Text = ((Label)grdHistorialLaboral.Rows[index].FindControl("lblCargoGRDHISLAB")).Text;//row.Cells[8].Text;
                txtMotivoSalidaHistorialLaboral.Text = ((Label)grdHistorialLaboral.Rows[index].FindControl("lblMotivoSalidaGRDHISLAB")).Text;//row.Cells[9].Text;
                txtObservacionHistorialLaboral.Text = ((Label)grdHistorialLaboral.Rows[index].FindControl("lblObservacionesGRDHISLAB")).Text;//row.Cells[10].Text;
                lblTiempoLaboral.Text = ((Label)grdHistorialLaboral.Rows[index].FindControl("lblTiempoLaboralGRDHISLAB")).Text;//row.Cells[10].Text;
            }

            if (e.CommandName.ToString() == "eliminar")
            {
                try
                {
                    int rowNum = int.Parse(e.CommandArgument.ToString());

                    DataTable dtHistorialLaboral = (DataTable)ViewState["HistorialLaboral"];
                    dtHistorialLaboral.Rows.RemoveAt(rowNum);
                    ViewState["HistorialLaboral"] = dtHistorialLaboral;
                    grdHistorialLaboral.DataSource = dtHistorialLaboral;
                    grdHistorialLaboral.DataBind();
                }
                catch (Exception ex)
                {
                    OKMessageBox1.ShowMessage("" + ex, "Exception : ELIMINAR DATOS HISTORIAL LABORAL");
                    return;
                }
            }
        }
        catch (Exception ex) { OKMessageBox1.ShowMessage("ERROR: " + ex); }
    }

    protected void grdReferenciasPersonales_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.ToString() == "seleccionar")
            {
                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdReferenciasPersonales.Rows[index];
                ////////////////////////////////////////////
                for (int i = 0; i < grdReferenciasPersonales.Rows.Count; i++) { grdReferenciasPersonales.Rows[i].BackColor = System.Drawing.Color.White; }
                grdReferenciasPersonales.Rows[index].BackColor = System.Drawing.Color.Aqua;
                ////////////////////////////////////////////

                lblRefPersonales.Text = "MOD";
                lblNumGridRefPers.Text = index.ToString();

                txtIdRefPersonales.Text = ((Label)grdReferenciasPersonales.Rows[index].FindControl("lblIdGRDREFPERSONAL")).Text;//row.Cells[0].Text;
                txtIdentificacionRefernciasPersonales.Text = ((Label)grdReferenciasPersonales.Rows[index].FindControl("lblIdentiGRDREFPERSONAL")).Text;// row.Cells[1].Text;
                txtApePatReferenciasPersonales.Text = ((Label)grdReferenciasPersonales.Rows[index].FindControl("lblApePatGRDREFPERSONAL")).Text;//row.Cells[2].Text;
                txtApeMatReferenciasPersonales.Text = ((Label)grdReferenciasPersonales.Rows[index].FindControl("lblApeMatGRDREFPERSONAL")).Text;//row.Cells[3].Text;
                txtNombresReferenciasPersonales.Text = ((Label)grdReferenciasPersonales.Rows[index].FindControl("lblNombresGRDREFPERSONAL")).Text;//row.Cells[4].Text;
                ddlCodParentesco.SelectedValue = ((Label)grdReferenciasPersonales.Rows[index].FindControl("lblCodParentescoGRDREFPERSONAL")).Text;//row.Cells[7].Text;
                txtDomicilioReferenciasPersonales.Text = ((Label)grdReferenciasPersonales.Rows[index].FindControl("lblDomicilioGRDREFPERSONAL")).Text;//row.Cells[5].Text;
                txtTelefonoReferenciasPersonales.Text = ((Label)grdReferenciasPersonales.Rows[index].FindControl("lblTelefonoGRDREFPERSONAL")).Text;//row.Cells[6].Text;
                txtCodLugTrabReferenciasPersonales.Text = ((Label)grdReferenciasPersonales.Rows[index].FindControl("lblLugarTrabajoGRDREFPERSONAL")).Text;//row.Cells[8].Text;
                txtLugTrabReferenciasPersonales.Text = ((Label)grdReferenciasPersonales.Rows[index].FindControl("lblDescLugarTrabajoGRDREFPERSONAL")).Text;//
                txtTelefonoTrabajoReferenciasPersonales.Text = ((Label)grdReferenciasPersonales.Rows[index].FindControl("lblTelefonoTrabajoGRDREFPERSONAL")).Text;//row.Cells[9].Text;
                txtObservacionReferenciasPersonales.Text = ((Label)grdReferenciasPersonales.Rows[index].FindControl("lblObservacionesGRDREFPERSONAL")).Text;//row.Cells[10].Text;
            }

            if (e.CommandName.ToString() == "eliminar")
            {
                try
                {
                    int rowNum = int.Parse(e.CommandArgument.ToString());

                    DataTable dtRefPer = (DataTable)ViewState["RefPersonales"];
                    dtRefPer.Rows.RemoveAt(rowNum);
                    ViewState["RefPersonales"] = dtRefPer;
                    grdReferenciasPersonales.DataSource = dtRefPer;
                    grdReferenciasPersonales.DataBind();
                }
                catch (Exception ex)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR DATOS REFERENCIAS PERSONALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR DATOS REFERENCIAS PERSONALES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRID REFERENCIAS PERSONALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GRID REFERENCIAS PERSONALES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlCodParentesco_SelectedIndexChanged(object sender, EventArgs e) { }

    protected void grdDatosHijos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.ToString() == "seleccionar")
            {
                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdDatosHijos.Rows[index];
                ////////////////////////////////////////////
                for (int i = 0; i < grdDatosHijos.Rows.Count; i++) { grdDatosHijos.Rows[i].BackColor = System.Drawing.Color.White; }
                grdDatosHijos.Rows[index].BackColor = System.Drawing.Color.Aqua;
                ////////////////////////////////////////////

                lblDatosHijos.Text = "MOD";
                lblNumGridDatosHijos.Text = index.ToString();

                txtIDHijos.Text = ((Label)grdDatosHijos.Rows[index].FindControl("lblIDGRDDATOSHIJOS")).Text;//row.Cells[0].Text;
                txtNumIdDatosHijos.Text = ((Label)grdDatosHijos.Rows[index].FindControl("lblNumIdentifiGRDDATOSHIJOS")).Text;//row.Cells[1].Text;
                txtApePatDatosHijos.Text = ((Label)grdDatosHijos.Rows[index].FindControl("lblApellidoPatGRDDATOSHIJOS")).Text;//row.Cells[2].Text;
                txtApeMatDatosHijos.Text = ((Label)grdDatosHijos.Rows[index].FindControl("lblApellidoMatGRDDATOSHIJOS")).Text;//row.Cells[3].Text;
                txtNombresDatosHijos.Text = ((Label)grdDatosHijos.Rows[index].FindControl("lblNombresGRDDATOSHIJOS")).Text;//row.Cells[4].Text;
                txtCodLugNacDatosHijos.Text = ((Label)grdDatosHijos.Rows[index].FindControl("lblLugarNacimientoGRDDATOSHIJOS")).Text;//row.Cells[5].Text;
                txtLugNacDatosHijos.Text = ((Label)grdDatosHijos.Rows[index].FindControl("lblDescLugarNacimientoGRDDATOSHIJOS")).Text;//row.Cells[].Text;
                txtFecNacDatosHijos.CalendarDate = Convert.ToDateTime(Convert.ToDateTime(((Label)grdDatosHijos.Rows[index].FindControl("lblFechaNacimientoGRDDATOSHIJOS")).Text/*row.Cells[6].Text*/).ToString("dd/MM/yyyy"));
                txtObservacionDatosHijos.Text = ((Label)grdDatosHijos.Rows[index].FindControl("lblObservacionesGRDDATOSHIJOS")).Text;//row.Cells[7].Text;
            }

            if (e.CommandName.ToString() == "eliminar")
            {
                try
                {
                    int rowNum = int.Parse(e.CommandArgument.ToString());

                    DataTable dtDatosHijos = (DataTable)ViewState["DatosHijos"];
                    dtDatosHijos.Rows.RemoveAt(rowNum);
                    ViewState["DatosHijos"] = dtDatosHijos;
                    grdDatosHijos.DataSource = dtDatosHijos;
                    grdDatosHijos.DataBind();
                }
                catch (Exception ex)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR DATOS HIJO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR DATOS HIJO");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRID HIJOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GRID HIJOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdBienesEfectivo_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.ToString() == "seleccionar")
            {
                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdBienesEfectivo.Rows[index];
                ////////////////////////////////////////////
                for (int i = 0; i < grdBienesEfectivo.Rows.Count; i++) { grdBienesEfectivo.Rows[i].BackColor = System.Drawing.Color.White; }
                grdBienesEfectivo.Rows[index].BackColor = System.Drawing.Color.Aqua;
                ////////////////////////////////////////////

                lblBienesEfectivo.Text = "MOD";
                lblNumGridEfectivo.Text = index.ToString();

                txtIDEfectivo.Text = ((Label)grdBienesEfectivo.Rows[index].FindControl("lblIdGRDBIENESEFEC")).Text;// row.Cells[0].Text;
                txtCodLugarTieneEfectivo.Text = ((Label)grdBienesEfectivo.Rows[index].FindControl("lblLugarEfectivoGRDBIENESEFEC")).Text;//row.Cells[1].Text;
                txtLugarTieneEfectivo.Text = ((Label)grdBienesEfectivo.Rows[index].FindControl("lblDescLugarEfectivoGRDBIENESEFEC")).Text;// row.Cells[].Text;
                txtInstitucionFinancieraEfectivo.Text = ((Label)grdBienesEfectivo.Rows[index].FindControl("lblInsFinancieraGRDBIENESEFEC")).Text;//row.Cells[2].Text;
                txtTipoEfectivo.Text = ((Label)grdBienesEfectivo.Rows[index].FindControl("lblTipoEfectivoGRDBIENESEFEC")).Text;//row.Cells[3].Text;
                ddlTipoCuenta.SelectedValue = ((Label)grdBienesEfectivo.Rows[index].FindControl("lblTipoCuentaGRDBIENESEFEC")).Text;//row.Cells[4].Text;
                txtNumCuentaEfectivo.Text = ((Label)grdBienesEfectivo.Rows[index].FindControl("lblNumCuentaGRDBIENESEFEC")).Text;//row.Cells[5].Text;
                txtFechaInversionEfectivo.CalendarDate = Convert.ToDateTime(Convert.ToDateTime(((Label)grdBienesEfectivo.Rows[index].FindControl("lblFechaInvGRDBIENESEFEC")).Text/*row.Cells[6].Text*/).ToString("dd/MM/yyyy"));
                txtTotalEfectivo.Text = ((Label)grdBienesEfectivo.Rows[index].FindControl("lblTotEfectivoGRDBIENESEFEC")).Text;//row.Cells[7].Text;
                txtObservacionEfectivo.Text = ((Label)grdBienesEfectivo.Rows[index].FindControl("lblObservacionesGRDBIENESEFEC")).Text;//row.Cells[8].Text;
            }

            if (e.CommandName.ToString() == "eliminar")
            {
                try
                {
                    int rowNum = int.Parse(e.CommandArgument.ToString());

                    DataTable dtEfectivo = (DataTable)ViewState["Efectivo"];
                    dtEfectivo.Rows.RemoveAt(rowNum);
                    ViewState["Efectivo"] = dtEfectivo;
                    grdBienesEfectivo.DataSource = dtEfectivo;
                    grdBienesEfectivo.DataBind();
                }
                catch (Exception ex)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR DATOS BIENES EFECTIVO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR DATOS BIENES EFECTIVO");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRID BIENES EFECTIVO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GRID BIENES EFECTIVO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdPasivos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.ToString() == "seleccionar")
            {
                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdPasivos.Rows[index];
                ////////////////////////////////////////////
                for (int i = 0; i < grdPasivos.Rows.Count; i++) { grdPasivos.Rows[i].BackColor = System.Drawing.Color.White; }
                grdPasivos.Rows[index].BackColor = System.Drawing.Color.Aqua;
                ////////////////////////////////////////////

                lblPasivos.Text = "MOD";
                lblNumGridPasivo.Text = index.ToString();

                txtIDPasivos.Text = ((Label)grdPasivos.Rows[index].FindControl("lblIDGRDPASIVOS")).Text;
                txtTipoPasivo.Text = ((Label)grdPasivos.Rows[index].FindControl("lblTipoPasivoGRDPASIVOS")).Text;
                txtCodLugPasivo.Text = ((Label)grdPasivos.Rows[index].FindControl("lblLugarDeudaGRDPASIVOS")).Text;
                txtLugPasivo.Text = ((Label)grdPasivos.Rows[index].FindControl("lblDescripLugarDeudaGRDPASIVOS")).Text;//row.Cells[].Text;
                txtInstitucionFinancieraAcreedoraPasivos.Text = ((Label)grdPasivos.Rows[index].FindControl("lblInsFinanGRDPASIVOS")).Text;
                txtTotalPasivo.Text = ((Label)grdPasivos.Rows[index].FindControl("lblTotalPasivoGRDPASIVOS")).Text;
                txtObservacionPasivos.Text = ((Label)grdPasivos.Rows[index].FindControl("lblObservacionesGRDPASIVOS")).Text;
            }

            if (e.CommandName.ToString() == "eliminar")
            {
                try
                {
                    int rowNum = int.Parse(e.CommandArgument.ToString());

                    DataTable dtPasivos = (DataTable)ViewState["Pasivo"];
                    dtPasivos.Rows.RemoveAt(rowNum);
                    ViewState["Pasivo"] = dtPasivos;
                    grdPasivos.DataSource = dtPasivos;
                    grdPasivos.DataBind();
                }
                catch (Exception ex)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR DATOS PASIVO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR DATOS PASIVOS");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRID PASIVOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GRID PASIVOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    protected void grdTarjetasCredito_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.ToString() == "seleccionar")
            {
                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdTarjetasCredito.Rows[index];
                ////////////////////////////////////////////
                for (int i = 0; i < grdTarjetasCredito.Rows.Count; i++) { grdTarjetasCredito.Rows[i].BackColor = System.Drawing.Color.White; }
                grdTarjetasCredito.Rows[index].BackColor = System.Drawing.Color.Aqua;
                ////////////////////////////////////////////

                lblTarCred.Text = "MOD";
                lblNumGridTarCred.Text = index.ToString();

                txtIDTarCred.Text = ((Label)grdTarjetasCredito.Rows[index].FindControl("lblIdTarjetasCredGRDTARCRED")).Text;// row.Cells[0].Text;
                txtInstFinanTarjetasCredito.Text = ((Label)grdTarjetasCredito.Rows[index].FindControl("lblInsEmiTarjeGRDTARCRED")).Text;//row.Cells[1].Text;
                txtNombreTarjetasCredito.Text = ((Label)grdTarjetasCredito.Rows[index].FindControl("lblNomTarjetaGRDTARCRED")).Text;//row.Cells[2].Text;
                txtFechaExpedicionTarjetasCredito.CalendarDate = Convert.ToDateTime(Convert.ToDateTime(((Label)grdTarjetasCredito.Rows[index].FindControl("lblFechaExpedicionGRDTARCRED")).Text/*row.Cells[4].Text*/).ToString("dd/MM/yyyy"));
                txtFechaVencimientoTarjetasCredito.CalendarDate = Convert.ToDateTime(Convert.ToDateTime(((Label)grdTarjetasCredito.Rows[index].FindControl("lblFechaVencimientoGRDTARCRED")).Text/*row.Cells[5].Text*/).ToString("dd/MM/yyyy"));
                txtNumTarjetasCredito.Text = ((Label)grdTarjetasCredito.Rows[index].FindControl("lblNumTarjetaGRDTARCRED")).Text;//row.Cells[3].Text;
                txtCupoOtorgadoTarjetasCredito.Text = ((Label)grdTarjetasCredito.Rows[index].FindControl("lblCupoOtorgaGRDTARCRED")).Text;//row.Cells[6].Text;
                txtObservacionesTarjetasCredito.Text = ((Label)grdTarjetasCredito.Rows[index].FindControl("lblObservacionesGRDTARCRED")).Text;//row.Cells[7].Text;
            }

            if (e.CommandName.ToString() == "eliminar")
            {
                try
                {
                    int rowNum = int.Parse(e.CommandArgument.ToString());

                    DataTable dtTarCred = (DataTable)ViewState["TarjetasCredito"];
                    dtTarCred.Rows.RemoveAt(rowNum);
                    ViewState["TarjetasCredito"] = dtTarCred;
                    grdTarjetasCredito.DataSource = dtTarCred;
                    grdTarjetasCredito.DataBind();
                }
                catch (Exception ex)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR DATOS TARJETAS GREDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR DATOS TARJETAS CREDITO");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRID TARJETAS CREDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GRID TARJETAS CREDITO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdBienesInmuebles_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.ToString() == "seleccionar")
            {
                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdBienesInmuebles.Rows[index];
                ////////////////////////////////////////////
                for (int i = 0; i < grdBienesInmuebles.Rows.Count; i++) { grdBienesInmuebles.Rows[i].BackColor = System.Drawing.Color.White; }
                grdBienesInmuebles.Rows[index].BackColor = System.Drawing.Color.Aqua;
                ////////////////////////////////////////////

                lblBienesInmuebles.Text = "MOD";
                lblNumGridBienInm.Text = index.ToString();

                txtTipoBienInmueble.Text = ((Label)grdBienesInmuebles.Rows[index].FindControl("lblTipoBienGRDBENESINMUE")).Text;//row.Cells[0].Text;
                txtNumPredioBienInmueble.Text = ((Label)grdBienesInmuebles.Rows[index].FindControl("lblNumPredioGRDBENESINMUE")).Text;//row.Cells[3].Text;
                txtCallePrincipalBienInmueble.Text = ((Label)grdBienesInmuebles.Rows[index].FindControl("lblCallePrinGRDBENESINMUE")).Text;//row.Cells[6].Text;
                txtSectorBienInmueble.Text = ((Label)grdBienesInmuebles.Rows[index].FindControl("lblSectorGRDBENESINMUE")).Text;//row.Cells[9].Text;
                txtFechaAdquisicionBienInmueble.CalendarDate = Convert.ToDateTime(Convert.ToDateTime(((Label)grdBienesInmuebles.Rows[index].FindControl("lblFechaAdquisiGRDBENESINMUE")).Text/*row.Cells[1].Text*/).ToString("dd/MM/yyyy"));
                txtFechaRegistraPropiedad.CalendarDate = Convert.ToDateTime(Convert.ToDateTime(((Label)grdBienesInmuebles.Rows[index].FindControl("lblFechaRegGRDBENESINMUE")).Text/*row.Cells[2].Text*/).ToString("dd/MM/yyyy"));
                txtValorBienInmueble.Text = ((Label)grdBienesInmuebles.Rows[index].FindControl("lblValorBienGRDBENESINMUE")).Text;//row.Cells[4].Text;
                txtCodLugBienInmueble.Text = ((Label)grdBienesInmuebles.Rows[index].FindControl("lblLugarGRDBENESINMUE")).Text;//row.Cells[5].Text;
                txtLugBienInmueble.Text = ((Label)grdBienesInmuebles.Rows[index].FindControl("lblDescripLugarGRDBENESINMUE")).Text;//row.Cells[].Text;
                txtCalleSecundariaBienInmueble.Text = ((Label)grdBienesInmuebles.Rows[index].FindControl("lblCalleSecunGRDBENESINMUE")).Text;//row.Cells[7].Text;
                txtNumCasaBienInmueble.Text = ((Label)grdBienesInmuebles.Rows[index].FindControl("lblNumCasaGRDBENESINMUE")).Text;//row.Cells[8].Text;
                txtBarrioBienInmueble.Text = ((Label)grdBienesInmuebles.Rows[index].FindControl("lblBarrioGRDBENESINMUE")).Text;//row.Cells[10].Text;
                if (((Label)grdBienesInmuebles.Rows[index].FindControl("lblHipotecaGRDBENESINMUE")).Text/*row.Cells[11].Text*/ == "S") { chkHipotecaBienInmueble.Checked = true; }
                else { chkHipotecaBienInmueble.Checked = false; }

                if (((Label)grdBienesInmuebles.Rows[index].FindControl("lblPrendadoGRDBENESINMUE")).Text/*row.Cells[12].Text*/ == "S") { chkPrendadoBienInmueble.Checked = true; }
                else { chkPrendadoBienInmueble.Checked = false; }

                txtObservacionesBienInmueble.Text = ((Label)grdBienesInmuebles.Rows[index].FindControl("lblObservacionesGRDBENESINMUE")).Text;//row.Cells[13].Text;
            }

            if (e.CommandName.ToString() == "eliminar")
            {
                try
                {
                    int rowNum = int.Parse(e.CommandArgument.ToString());

                    DataTable dtBienInm = (DataTable)ViewState["BienesInmuebles"];
                    dtBienInm.Rows.RemoveAt(rowNum);
                    ViewState["BienesInmuebles"] = dtBienInm;
                    grdBienesInmuebles.DataSource = dtBienInm;
                    grdBienesInmuebles.DataBind();
                }
                catch (Exception ex)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR DATOS BIENES INMUEBLES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR DATOS BIENES INMUEBLES");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRID BIENES INMUEBLES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GRID BIENES INMUEBLES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    protected void grdBienesMuebles_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.ToString() == "seleccionar")
            {
                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdBienesMuebles.Rows[index];
                ////////////////////////////////////////////
                for (int i = 0; i < grdBienesMuebles.Rows.Count; i++) { grdBienesMuebles.Rows[i].BackColor = System.Drawing.Color.White; }
                grdBienesMuebles.Rows[index].BackColor = System.Drawing.Color.Aqua;
                ////////////////////////////////////////////

                lblBienesMuebles.Text = "MOD";
                lblNumGridBienMueb.Text = index.ToString();

                txtTipoBienMueble.Text = ((Label)grdBienesMuebles.Rows[index].FindControl("lblTipoBienGRDBIENMUEBLES")).Text;//row.Cells[0].Text;
                txtPlacaBienMueble.Text = ((Label)grdBienesMuebles.Rows[index].FindControl("lblPlacaGRDBIENMUEBLES")).Text;//row.Cells[1].Text;
                txtAnoFabBienMueble.Text = ((Label)grdBienesMuebles.Rows[index].FindControl("lblAnioFabriGRDBIENMUEBLES")).Text;//row.Cells[2].Text;
                txtMarcaBienMueble.Text = ((Label)grdBienesMuebles.Rows[index].FindControl("lblMarcaGRDBIENMUEBLES")).Text;//row.Cells[3].Text;
                txtValBienMueble.Text = ((Label)grdBienesMuebles.Rows[index].FindControl("lblValorGRDBIENMUEBLES")).Text;//row.Cells[4].Text;

                if (((Label)grdBienesMuebles.Rows[index].FindControl("lblPrendadoGRDBIENMUEBLES")).Text/*row.Cells[5].Text*/ == "S") { chkPrendado.Checked = true; }
                else { chkPrendado.Checked = false; }

                txtObservacionesBienMueble.Text = ((Label)grdBienesMuebles.Rows[index].FindControl("lblObservacionesGRDBIENMUEBLES")).Text;//row.Cells[6].Text;
            }

            if (e.CommandName.ToString() == "eliminar")
            {
                try
                {
                    int rowNum = int.Parse(e.CommandArgument.ToString());

                    DataTable dtBienesMueb = (DataTable)ViewState["BienesMuebles"];
                    dtBienesMueb.Rows.RemoveAt(rowNum);
                    ViewState["BienesMuebles"] = dtBienesMueb;
                    grdBienesMuebles.DataSource = dtBienesMueb;
                    grdBienesMuebles.DataBind();
                }
                catch (Exception ex)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR DATOS BIENES MUEBLES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR DATOS BIENES MUEBLES");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRID BIENES MUEBLES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GRID BIENES MUEBLES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }


        }
    }

    protected void txtIdentificacionRefernciasPersonales_TextChanged(object sender, EventArgs e)
    {

        try
        {

            objGeneral objGen = (objGeneral)Session["servidor"];
            string valida = "N", PV_Error;

            DataSet dsValCedRUC = ((new clsNomina(objGen)).ValidaCedulaRuc(txtIdentificacionRefernciasPersonales.Text, out valida, out PV_Error, out sError));

            if (sError.Length == 0)
            {
                if (PV_Error.Length == 0)
                {
                    if (valida.Equals("S"))
                    {
                        txtIdEmp.ForeColor = System.Drawing.Color.Black;
                        txtApePatEmp.Focus();
                        btnGuardar.Enabled = true;
                    }
                    else
                    {
                        txtIdEmp.ForeColor = System.Drawing.Color.Red;
                        btnGuardar.Enabled = false;
                        OKMessageBox1.ShowMessage("El Numero de Identificacion es Incorrecto...");
                        return;
                    }
                }
                else
                {
                    txtIdEmp.ForeColor = System.Drawing.Color.Red;
                    btnGuardar.Enabled = false;

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : VALIDA CEDULA RUC", PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : VALIDA CEDULA RUC");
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
                txtIdEmp.ForeColor = System.Drawing.Color.Red;
                btnGuardar.Enabled = false;

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA CEDULA RUC", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA CEDULA RUC");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ex) { OKMessageBox1.ShowMessage("ERROR: " + ex); }
    }

    protected void txtNumIdDatosHijos_TextChanged(object sender, EventArgs e)
    {

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            string valida = "N", PV_Error;

            DataSet dsValCedRUC = ((new clsNomina(objGen)).ValidaCedulaRuc(txtNumIdDatosHijos.Text, out valida, out PV_Error, out sError));

            if (sError.Length == 0)
            {
                if (PV_Error.Length == 0)
                {
                    if (valida.Equals("S"))
                    {
                        txtIdEmp.ForeColor = System.Drawing.Color.Black;
                        txtApePatEmp.Focus();
                        btnGuardar.Enabled = true;
                    }
                    else
                    {
                        txtIdEmp.ForeColor = System.Drawing.Color.Red;
                        btnGuardar.Enabled = false;
                        OKMessageBox1.ShowMessage("El Numero de Identificacion es Incorrecto...");
                        return;
                    }
                }
                else
                {
                    txtIdEmp.ForeColor = System.Drawing.Color.Red;
                    btnGuardar.Enabled = false;

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : VALIDA CEDULA RUC", PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : VALIDA CEDULA RUC");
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
                txtIdEmp.ForeColor = System.Drawing.Color.Red;
                btnGuardar.Enabled = false;
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA CEDULA RUC", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA CEDULA RUC");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VALIDA CEDULA RUC", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VALIDA CEDULA RUC");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdImgEmp_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdImgEmp.Rows.Count; i++)
                    grdImgEmp.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                lblCodigoEmpleado.Text = ((Label)grdImgEmp.Rows[rowNum].FindControl("lblCodigoEmpGRDIMAGENES")).Text;
                lblNumImagenEmpl.Text = ((Label)grdImgEmp.Rows[rowNum].FindControl("lblNumImgGRDIMAGENES")).Text;
                txtDescripcionImgEmp.Text = ((Label)grdImgEmp.Rows[rowNum].FindControl("lblDescripcionGRDIMAGENES")).Text;

                string sConsulta;
                sConsulta = "select imagen from fotos_empleados where codigo_empleado=" + lblCodigoEmpleado.Text + " and num_id_imagen=" + lblNumImagenEmpl.Text;
                ImgFoto.ImageUrl = "~/ImagenesSistema.ashx?CONSULTA=" + sConsulta + "&CAMPO=imagen";

                grdImgEmp.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR IMAGENES PRODUCTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR IMAGENES PRODUCTOS");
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
            for (int i = 0; i < grdImgEmp.Rows.Count; i++)
                grdImgEmp.Rows[i].BackColor = System.Drawing.Color.White;

            int rowNum = int.Parse(e.CommandArgument.ToString());

            lblCodigoEmpleado.Text = ((Label)grdImgEmp.Rows[rowNum].FindControl("lblCodigoEmpGRDIMAGENES")).Text;
            lblNumImagenEmpl.Text = ((Label)grdImgEmp.Rows[rowNum].FindControl("lblNumImgGRDIMAGENES")).Text;

            grdImgEmp.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

            SINOMessageBox3.ShowMessage("¿Esta seguro de Eliminar la imagen Seleccionada?");
        }
    }

    protected void rblActualizaFechaSalida_SelectedIndexChanged(object sender, EventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        string sMensajeError, sActivosAsignados, sBienesAsignados, sActivosPendiente, sBienesPendientes, sEtiqueta, sMensajeVerificaActivos = "";
        try
        {
            if (rblActualizaFechaSalida.SelectedValue == "ACTUALIZAR")
            {
                if (txtFechaSalida.Text.Length == 0 || txtMotivoSalida.Text.Length == 0)
                {
                    rblActualizaFechaSalida.ClearSelection();
                    OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha de salida y la observaciones...");
                    return;
                }

                string ds = (new clsNomina(objGen)).ValidaFecha("1", txtFechaSalida.Text, "", out sMensajeError);
                {
                    if (sMensajeError.Length != 0)
                    {
                        rblActualizaFechaSalida.ClearSelection();
                        OKMessageBox1.ShowMessage(sMensajeError);
                        return;
                    }
                }

                VerificaActivosBienes(txtCodEmpNuevo.Text, out sActivosAsignados, out sBienesAsignados,
                                       out sActivosPendiente, out sBienesPendientes, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    if (int.Parse(sActivosAsignados) > 0)
                    {
                        if (int.Parse(sActivosAsignados) == 1)
                            sMensajeVerificaActivos = "Tiene " + sActivosAsignados + " Activo asignado.<br>";
                        else
                            sMensajeVerificaActivos = "Tiene " + sActivosAsignados + " Activos asignados.<br>";
                    }

                    if (int.Parse(sBienesAsignados) > 0)
                    {
                        if (int.Parse(sBienesAsignados) == 1)
                            sMensajeVerificaActivos = sMensajeVerificaActivos + "Tiene " + sBienesAsignados + " Bien de Control asignado.<br>";
                        else
                            sMensajeVerificaActivos = sMensajeVerificaActivos + "Tiene " + sBienesAsignados + " Bienes de Control asignados.<br>";
                    }

                    if (int.Parse(sActivosPendiente) > 0)
                    {
                        if (int.Parse(sActivosPendiente) == 1)
                            sMensajeVerificaActivos = sMensajeVerificaActivos + "Tiene " + sActivosPendiente + " Activo pendiente de recibir.<br>";
                        else
                            sMensajeVerificaActivos = sMensajeVerificaActivos + "Tiene " + sActivosPendiente + " Activos pendientes de recibir.<br>";
                    }

                    if (int.Parse(sBienesPendientes) > 0)
                    {
                        if (int.Parse(sBienesPendientes) == 1)
                            sMensajeVerificaActivos = sMensajeVerificaActivos + "Tiene " + sBienesPendientes + " Bien de Control pendiente de recibir.<br>";
                        else
                            sMensajeVerificaActivos = sMensajeVerificaActivos + "Tiene " + sBienesPendientes + " Bienes de Control pendientes de recibir.<br>";
                    }

                    if (sMensajeVerificaActivos.Length != 0)
                    {
                        rblActualizaFechaSalida.ClearSelection();
                        OKMessageBox1.ShowMessage("No se puede actualizar la salida del empleado debido a lo siguiente: <br>" + sMensajeVerificaActivos);
                        return;
                    }
                }
                else
                {
                    rblActualizaFechaSalida.ClearSelection();
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
            }


            if ((new clsNomina((objGeneral)Session["servidor"])).ActualizaFechaSalida(txtCodEmpNuevo.Text, txtFechaSalida.Text, txtMotivoSalida.Text, rblActualizaFechaSalida.SelectedValue,
                                                                                     ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodSuc, out sMensaje, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    rblActualizaFechaSalida.ClearSelection();
                    txtCodEmp_TextChanged(null, null);
                    OKMessageBox1.ShowMessage(sMensaje);

                    if (rblActualizaFechaSalida.SelectedValue == "ELIMINAR")
                        txtFechaSalida.Text = System.DateTime.Now.ToString();
                }
                else
                {
                    rblActualizaFechaSalida.ClearSelection();


                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ACTUALIZAR FECHA DE SALIDA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ACTUALIZAR FECHA DE SALIDA");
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
                rblActualizaFechaSalida.ClearSelection();

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ACTUALIZAR FECHA DE SALIDA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ACTUALIZAR FECHA DE SALIDA");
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
            rblActualizaFechaSalida.ClearSelection();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ACTUALIZAR FECHA DE SALIDA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ACTUALIZAR FECHA DE SALIDA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscaRubDTS_Click(object sender, EventArgs e)
    {
        Iframe2.Attributes.Add("src", "BuscaRubrosNomina.aspx?codigo=hidCodRDT&nombre=hidNomRDT");
        ModalPopupExtender2.OnCancelScript = "CancelarR()";
        ModalPopupExtender2.OnOkScript = "NewExpanseOkayR('RDT')";
        ModalPopupExtender2.Show();
    }

    protected void btnBuscaRubDCS_Click(object sender, EventArgs e)
    {
        Iframe2.Attributes.Add("src", "BuscaRubrosNomina.aspx?codigo=hidCodRDC&nombre=hidNomRDC");
        ModalPopupExtender2.OnCancelScript = "CancelarR()";
        ModalPopupExtender2.OnOkScript = "NewExpanseOkayR('RDC')";
        ModalPopupExtender2.Show();
    }

    protected void btnBuscaRubFD_Click(object sender, EventArgs e)
    {
        Iframe2.Attributes.Add("src", "BuscaRubrosNomina.aspx?codigo=hidCodRFR&nombre=hidNomRFR");
        ModalPopupExtender2.OnCancelScript = "CancelarR()";
        ModalPopupExtender2.OnOkScript = "NewExpanseOkayR('RFR')";
        ModalPopupExtender2.Show();
    }

    protected void grdRubrosFormaPago_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "editar")
        {
            try
            {
                for (int i = 0; i < grdRubrosFormaPago.Rows.Count; i++)
                    grdRubrosFormaPago.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                ddlTipoPagoFPR.SelectedValue = ((Label)grdRubrosFormaPago.Rows[rowNum].FindControl("lblTipoPAgoGRDFORPAG")).Text;
                txtFormulaFP.Text = ((Label)grdRubrosFormaPago.Rows[rowNum].FindControl("lblRubroFormulaGRDFORPAG")).Text;
                txtCodRubro.Text = ((Label)grdRubrosFormaPago.Rows[rowNum].FindControl("lblRubroCodigoGRDFORPAG")).Text;
                txtDescripcionRubro.Text = ((Label)grdRubrosFormaPago.Rows[rowNum].FindControl("lblRubroDescripcionGRDFORPAG")).Text;

                grdRubrosFormaPago.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                btnBuscaRubDTS.Enabled = false;
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR FORMA PAGO RUBROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR FORMA PAGO RUBROS");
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
            for (int i = 0; i < grdRubrosFormaPago.Rows.Count; i++)
                grdRubrosFormaPago.Rows[i].BackColor = System.Drawing.Color.White;

            int rowNum = int.Parse(e.CommandArgument.ToString());

            string PV_Error;
            try
            {
                lblSolicitudFP.Text = null;
                lblSolicitudFP.Text = "ELIMINAR";
                if ((new clsNomina((objGeneral)Session["servidor"])).GuardarRubrosEspeciales(((objUsario)Session["usuarios"]).SCodigoEmp, txtCodEmp.Text,
                                                                                              ((Label)grdRubrosFormaPago.Rows[rowNum].FindControl("lblRubroCodigoGRDFORPAG")).Text,
                                                                                              ((Label)grdRubrosFormaPago.Rows[rowNum].FindControl("lblTipoPAgoGRDFORPAG")).Text,
                                                                                              ((Label)grdRubrosFormaPago.Rows[rowNum].FindControl("lblRubroFormulaGRDFORPAG")).Text, lblSolicitudFP.Text,
                                                                                              out sMensaje, out PV_Error, out sError))
                {
                    if (PV_Error.Length == 0)
                    {
                        btnBuscaRubDTS.Enabled = true;
                        OKMessageBox1.ShowMessage(sMensaje);
                        CargarCampos();
                    }
                    else
                    {

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR RUBROS ESPECIALES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR RUBROS ESPECIALES");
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

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR RUBROS ESPECIALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR RUBROS ESPECIALES");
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



                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELMINAR FORMA PAGO RUBROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELMINAR FORMA PAGO RUBROS");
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

    protected void btnBuscaCargo_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "BuscaCargos.aspx?codigo=hidCodCAR&nombre=hidNomCAR&remuneracion=hidRemu&tipoCargo=hidTipoCargo&esvinculado=hidEsVinculado");
        ModalPopupExtender1.OnCancelScript = "CancelarCAR()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayCAR('CAR')";
        ModalPopupExtender1.Show();
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("mantEmp.aspx", true);
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sMensajeError;

        try
        {




            if (txtCodSocio.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el código del empleado...", "DATOS GENERALES");
                return;
            }


            if (ddlTipoEmpleado.SelectedValue == "1")
            {
                if (txtCodigoMarcacion.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar el código de marcación...", "DATOS GENERALES");
                    return;
                }

                if (txtCodReferencia.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que Ingresar el Codigo de Referencia...", "DATOS GENERALES");
                    return;
                }

                if (ddlCodDep.SelectedValue == ""|| ddlCodDep.SelectedValue == "99")
                {
                    OKMessageBox1.ShowMessage("Tiene que seleccionar el departamaneto", "DATOS GENERALES");
                    return;
                }
            }


            if (ddlTipoEmpleado.SelectedValue == "1" && (txtTipoCargo.Text == "Administrador" || txtTipoCargo.Text == ""))
            {
                OKMessageBox1.ShowMessage("El tipo de empleado debe de ser Empleado y el cargo debe de ser de tipo empleado", "DATOS GENERALES");
                return;
            }

            if (ddlTipoEmpleado.SelectedValue == "2" && (txtTipoCargo.Text == "Funcionario" || txtTipoCargo.Text == "Empleado" || txtTipoCargo.Text == ""))
            {
                OKMessageBox1.ShowMessage("El tipo de empleado debe de ser Administrador y el cargo debe de ser de  tipo Administrador", "DATOS GENERALES");
                return;
            }


            if (txtTipoCargo.Text == "A" && ddlTipoEmpleado.SelectedValue == "1")
            {
                OKMessageBox1.ShowMessage("El tipo de empleado debe de ser administrador si el cargo es de tipo adminsitracion", "DATOS GENERALES");
                return;
            }


            if (ddlJefeInmediato.SelectedValue == txtCodigoCargo.Text)
            {
                OKMessageBox1.ShowMessage("El cargo de empleado no puede ser igual al cargo del jefe inmediato", "DATOS GENERALES");
                return;
            }



            if (txtCodLugNacEmp.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar el Lugar de Nacimiento..", "DATOS GENERALES");
                return;
            }

            if (txtIdEmp.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar el número de cédula...", "DATOS GENERALES");
                return;
            }

            if (txtApePatEmp.Text.Length == 0 || txtApMatEmp.Text.Length == 0 || txtNomEmp.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Verificar los Apellidos y Nombres del Empleado...", "DATOS GENERALES");
                return;
            }

            if (txtNacionalidadEmp.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar la Nacionalidad del Empleado...", "DATOS GENERALES");
                return;
            }

            string sValidaFechaNacimiento = (new clsValidacion().ValidaFecha("1", txtFecNacEmpleado.CalendarDateString, "", out sMensajeError));
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, "FECHA NACIMIENTO: DATOS GENERALES");
                return;
            }

            if (txtFecNacEmpleado.CalendarDateString.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha de Nacimiento del Empleado...", "DATOS GENERALES");
                return;
            }

            if (ddlCuentaAhorros.SelectedValue.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la cuenta del ahorro del socio...");
                return;
            }

            /*if (ddlProfesionEmp.SelectedValue == "0")
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar una profesión");
                return;
            }*/

            string sValidaFechaIngreso = (new clsValidacion().ValidaFecha("1", txtFechaIngreso.Text, "", out sMensajeError));
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, "FECHA INGRESO: DATOS GENERALES");
                return;
            }

            if (txtFechaIngreso.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar la fecha de ingreso...", "DATOS GENERALES");
                return;
            }

            if (txtCodigoCargo.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el cargo...", "DATOS PERSONALES");
                return;
            }

            if (ddlTipoEmpleado.SelectedValue == "1")
            {
                if (txtSueldoEmp.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar el sueldo...", "DATOS PERSONALES");
                    return;
                }
            }


            if (txtCargasFamiliares.Text.Length == 0)
            {
                // OKMessageBox1.ShowMessage("Tiene que ingrear el número de cargar familiares...", "DATOS PERSONALES");
                //  return;
                txtCargasFamiliares.Text = lblCargasFamiliares.Text;
            }

            if (ddlTipoEmpleado.SelectedValue == "1")
            {
                if (txtPorcIess.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingrear el aporte de IESS...", "DATOS PERSONALES");
                    return;
                }


                if (txtBaseIess.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar la base del IESS...", "DATOS PERSONALES");
                    return;
                }
            }


            string sValidaFechaViveEmp = (new clsValidacion().ValidaFecha("1", txtFecIniViveEmp.CalendarDateString, "", out sMensajeError));
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, "FECHA VIVE EMPL.: DATOS PERSONALES");
                return;
            }

            if (txtCodDirEmpleado.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar la dirección..", "DATOS PERSONALES -- DIRECCIÓN");
                return;
            }

            if (txtSector.Text.Length == 0 || txtBarrioEmp.Text.Length == 0 || txtReferencia.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el Sector el Barrio y la referencia...", "DATOS PERSONALES -- DIRECCIÓN");
                return;
            }


            if (txtTlfConv.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el número de teléfono convecional...", "DATOS PERSONALES -- CONTACTO");
                return;
            }

            if (txtCel1.Text.Length == 0 && txtCel2.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Por lo menos tiene que ingresar un número de celular...", "DATOS PERSONALES -- CONTACTO");
                return;
            }

            if (txtEmail.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el mail...", "DATOS PERSONALES -- CONTACTO");
                return;
            }

            if (ddlEstadoCivil.SelectedValue == "1" || ddlEstadoCivil.SelectedValue == "5")
            {
                if (txtNumIdCony.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar el número de Identificación del conyuge", "DATOS CONYUGE");
                    return;
                }

                if (txtNombresCony.Text.Length == 0 || txtApellidosCony.Text.Length == 0 || txtCodDirConyuge.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar los nombres, apellidos y lugar de nacimiento del conyuge...", "DATOS CONYUGE");
                    return;
                }

                string sValidaFechaNaciCony = (new clsValidacion().ValidaFecha("1", txtFecNacCony.CalendarDateString, "", out sMensajeError));
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, "DATOS CONYUGE: FECHA NACIMIENTO CONYUGE");
                    return;
                }
            }

            //verifica datos nuevo cargo
            if (chkModificaInfoCA.Checked)
            {

                DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).CargarDatosSql("select * from act_cargos where codigo_cargo=" + ddlCargoNuevo.SelectedValue, out sError);
                if (sError.Trim().Length != 0)
                {
                    OKMessageBox1.ShowMessage("Error al momento de consultar la informacion", "Error");
                    return;
                }

                if ((ddlTipoEmpleado.SelectedValue == "1" && ds.Tables[0].Rows[0]["TIPO_CARGO"].ToString() == "")|| (ddlTipoEmpleado.SelectedValue == "1" && ds.Tables[0].Rows[0]["TIPO_CARGO"].ToString() == "A"))
                {
                    OKMessageBox1.ShowMessage("Debe de seleccionar un cargo nuevo que sea de tipo empleado para este empleado", "Atencion");
                    return;
                }

                if ((ddlTipoEmpleado.SelectedValue == "2" && ds.Tables[0].Rows[0]["TIPO_CARGO"].ToString() == "") || (ddlTipoEmpleado.SelectedValue == "2" && ds.Tables[0].Rows[0]["TIPO_CARGO"].ToString() == "F"))
                {
                    OKMessageBox1.ShowMessage("Debe de seleccionar un cargo nuevo que sea de tipo administrador para este empleado", "Atencion");
                    return;
                }

                if (txtFechaIniCargoNuevo.Text == "")
                {
                    OKMessageBox1.ShowMessage("DEBE DE AGREGAR UNA FECHA INICIO DE CARGO", "DATOS MOVIMIENTO PERSONAL CARGO: FECHA DE INICIO CARGO");
                    return;
                }

                if (txtFechaIniCargoNuevo.Text != "" && txtFechaFinCargoNuevo.Text != "")
                {
                    if (Convert.ToDateTime(txtFechaFinCargoNuevo.Text) <= Convert.ToDateTime(txtFechaIniCargoNuevo.Text))
                    {
                        OKMessageBox1.ShowMessage("La Fecha inicio de cargo no puede ser mayor a la fecha fin de cargo ", "DATOS MOVIMIENTO PERSONAL CARGO: FECHA DE INICIO CARGO");
                        return;
                    }
                }
                string sValidaFechaIniCargo = new clsValidacion().ValidaFecha("1", txtFechaIniCargoNuevo.Text, "", out sMensajeError);
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, "DATOS MOVIMIENTO PERSONAL CARGO: FECHA DE INICIO CARGO");
                    return;
                }
                //string sValidaFechaFinCargo = new clsValidacion().ValidaFecha("1", txtFechaFinCargoNuevo.Text, "", out sMensajeError);
                //if (sMensajeError.Length != 0)
                //{
                //    OKMessageBox1.ShowMessage(sMensajeError, "DATOS MOVIMIENTO PERSONAL CARGO: FECHA DE FIN CARGO");
                //    return;
                //}

                //string sValidaMenoroIgual = new clsValidacion().ValidaFecha("2", txtFechaIniCargoNuevo.Text, txtFechaFinCargoNuevo.Text, out sMensajeError);
                //if (sMensajeError.Length != 0)
                //{
                //    OKMessageBox1.ShowMessage(sMensajeError, "DATOS MOVIMIENTO PERSONAL CARGO: FECHA DE FIN CARGO");
                //    return;
                //}
            }

            //verifica datos encargos
            if (chkModificaInfoEncargos.Checked)
            {
                if (txtFechaIniEncargo.Text == "")
                {
                    OKMessageBox1.ShowMessage("DEBE DE AGREGAR UNA FECHA INICIO DE ENCARGO", "DATOS MOVIMIENTO PERSONAL CARGO: FECHA DE INICIO ENCARGO");
                    return;
                }

                if (txtFechaIniEncargo.Text != "" && txtFechaFinEncargo.Text != "")
                {
                    if (Convert.ToDateTime(txtFechaFinEncargo.Text) <= Convert.ToDateTime(txtFechaIniEncargo.Text))
                    {
                        OKMessageBox1.ShowMessage("La Fecha inicio de cargo no puede ser mayor a la fecha fin de cargo ", "DATOS MOVIMIENTO PERSONAL CARGO: FECHA DE INICIO CARGO");
                        return;
                    }
                }
                string sValidaFechaIniEncargo = new clsValidacion().ValidaFecha("1", txtFechaIniEncargo.Text, "", out sMensajeError);
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, "DATOS MOVIMIENTO PERSONAL ENCARGO: FECHA DE INICIO ENCARGO");
                    return;
                }

                //string sValidaMenoroIgual = new clsValidacion().ValidaFecha("2", txtFechaIniEncargo.Text, txtFechaFinEncargo.Text, out sMensajeError);
                //if (sMensajeError.Length != 0)
                //{
                //    OKMessageBox1.ShowMessage(sMensajeError, "DATOS MOVIMIENTO PERSONAL ENCARGO: FECHA DE FIN ENCARGO");
                //    return;
                //}

                //if (txtCodigoPersonaReemplaza.Text.Length == 0)
                //{
                //    OKMessageBox1.ShowMessage("DATOS MOVIMIENTO PERSONAL ENCARGO: Tiene que ingresar la persona a reemplazar", "DATOS MOVIMIENTO PERSONAL ENCARGO");
                //    return;
                //}
            }

            //verificar cambio lugar trabajo 
            if (chckCambioLugarDeTrabajo.Checked)
            {
                if (txtFechaInicioCambioLugarDeTrabajo.Text == "")
                {
                    OKMessageBox1.ShowMessage("DEBE DE AGREGAR UNA FECHA INICIO EN EL CAMBIO DE LUGAR DE TRABAJO", "DATOS MOVIMIENTO CAMBIO LUGAR DE TRABAJO: FECHA DE INICIO LLUGAR DE TRABAJO");
                    return;
                }

                if (txtFechaInicioCambioLugarDeTrabajo.Text != "" && txtFechaFinCambioLugarDeTrabajo.Text != "")
                {
                    if (Convert.ToDateTime(txtFechaInicioCambioLugarDeTrabajo.Text) >= Convert.ToDateTime(txtFechaFinCambioLugarDeTrabajo.Text))
                    {
                        OKMessageBox1.ShowMessage("La fecha inicio de cambio de lugar de trabajo no puede ser mayor a la fecha fin de cambio de lugar de trabajo  ", "DATOS MOVIMIENTO CAMBIOS LUGAR DE TRABAJO: FECHA DE INICIO CAMBIO DE LUGAR DE TRABAJO");
                        return;
                    }
                }
                string sValidaFechaIniCargo = new clsValidacion().ValidaFecha("1", txtFechaInicioCambioLugarDeTrabajo.Text, "", out sMensajeError);
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, "DATOS MOVIMIENTO PERSONAL CARGO: FECHA DE INICIO CAMBIO LUGAR DE TRABAJO");
                    return;
                }
            }


            //verifica datos clima laboral
            if (chkModificaClimaLaboral.Checked)
            {
                string sValidaFechaClimaLaboral = (new clsValidacion().ValidaFecha("1", txtFechaAplicaCliLab.Text, "", out sMensajeError));
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, "DATOS EVALUACIONES: CLIMA LABORAL: FECHA DE APLICACION");
                    return;
                }
                if (txtNotaObtPersonaProc.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("DATOS EVALUACIONES: CLIMA LABORAL: Tiene que ingresar la nota", "DATOS EVALUACIONES: CLIMA LABORAL");
                    return;
                }
            }

            //verifica datos desempeno
            if (chkModificaDesempeno.Checked)
            {
                string sValidaFechaDesempeno = new clsValidacion().ValidaFecha("1", txtFechaAplicaDesem.Text, "", out sMensajeError);
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, "DATOS EVALUACIONES: DESEMPEÑO: FECHA DE APLICACION");
                    return;
                }
                if (txtNotaObtEvaluaciones.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("DATOS EVALUACIONES: DESEMPEÑO: Tiene que ingresar la nota obtenida de desempeño", "DATOS EVALUACIONES: DESEMPEÑO");
                    return;
                }
                if (txtNotaGeneral.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("DATOS EVALUACIONES: DESEMPEÑO: Tiene que ingresar la nota general de desempeño", "DATOS EVALUACIONES: DESEMPEÑO");
                    return;
                }
            }
            //verifica datos amonestacion
            if (chkModificaAmonestaciones.Checked)
            {
                string sValidaFechaAmonestacion = (new clsValidacion().ValidaFecha("1", txtFechaAmonestacion.Text, "", out sMensajeError));
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, "DATOS AMONESTACION: FECHA AMONESTACION");
                    return;
                }
                if (ddlTipoAmonestacion.SelectedValue == "0")
                {
                    OKMessageBox1.ShowMessage("DATOS AMONESTACION: Tiene que ingresar un tipo de amonestacion", "DATOS AMONESTACION");
                    return;
                }

                if (ddlPorcentajeAmonesatcion.SelectedValue == "0" && PnlAmonestacion.Visible == true)
                {
                    OKMessageBox1.ShowMessage("DATOS AMONESTACION: Tiene que ingresar el porcentaje de amostacion", "DATOS AMONESTACION");
                    return;
                }
                if (txtMotivoAmonestacion.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("DATOS AMONESTACION: Tiene que ingresar el motivo de amonestacion", "DATOS AMONESTACION");
                    return;
                }
            }

            if (ddlTipoEmpleado.SelectedValue == "1")
            {

                if (txtNombrePrimaria.Text.Trim().Length == 0 || txtCodLugarPrimaria.Text.Trim().Length == 0 ||
                txtNombreSecundaria.Text.Trim().Length == 0 || txtCodLugarSecundaria.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que completar la información de estudios basicos, Primaria y Secundaria.");
                    return;
                }
            }
            if (ddlTipoEmpleado.SelectedValue == "1")
            {

                if (txtBonificacionResponsabilidad.Text == "")
                {
                    OKMessageBox1.ShowMessage("Tiene que asignar un valor en bonificacion de responsabilidad.");
                    return;
                }
            }

            if (checkActualizaFechaEncargo.Checked && txtFechaFinEncargo.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Para actualizar el encargo debe de ingresar la fecha fin", "Atencion");
                return;
            }

            if (checkActualizaFechaEncargo.Checked)
            {
                if (Convert.ToDateTime(txtFechaIniEncargo.Text) > Convert.ToDateTime(txtFechaFinEncargo.Text))
                {
                    OKMessageBox1.ShowMessage("La fecha inicial no puede ser mayor a la fecha final.", "DATOS MOVIMIENTO PERSONAL ENCARGO: FECHA DE FIN ENCARGO");
                    return;
                }
            }


            float number1 = 0;
            if (!float.TryParse(txtBaseIess.Text, out number1))
            {
                OKMessageBox1.ShowMessage("Ingrese un valor correcto en Base IESS","Atencion");
                txtBaseIess.Text = "";
                return;
            }

            SINOMessageBox1.ShowMessage("Desea Guardar Los Cambios?");
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: GUARDAR INFORMACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: GUARDAR INFORMACIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox2.ShowMessage("Esta Seguro De Eliminar El Registro?");
    }

    protected void btnBuscarEmpleado_Click(object sender, EventArgs e)
    {
        TextCodigoCargoMovimiento.Text = "1";
        Iframe1.Attributes.Add("src", "ListadoEmpleadoPopUp.aspx");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
        txtCodEmpNuevo.Enabled = false;
    }

    protected void btnCargaDatosSocio_Click(object sender, EventArgs e)
    {
        string Mensaje, sMensajeError, sEtiqueta;
        rdFemEmp.Checked = false;
        rdMascEmp.Checked = false;
        
        try
        {
            if (txtCodSocio.Text.Length == 0)
            {
                return;
            }

            r2d2 rd = new r2d2();
            List<string> L = rd.sith(txtCodSocio.Text);
            txtCodSocio.Text = L[0].ToString();

            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).RecuperaDatosSocio(txtCodSocio.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out Mensaje, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlTipoIdEmp.SelectedValue = ds.Tables[0].Rows[0]["codigo_identificacion"].ToString();
                    ddlTipoEmpleado_SelectedIndexChanged(null, null);

                    txtIdEmp.Text = ds.Tables[0].Rows[0]["mcli_numero_id"].ToString();
                    txtNomEmp.Text = ds.Tables[0].Rows[0]["mcli_nombres"].ToString();
                    txtApePatEmp.Text = ds.Tables[0].Rows[0]["mcli_apellido_pat"].ToString();
                    txtApMatEmp.Text = ds.Tables[0].Rows[0]["mcli_apellido_mat"].ToString();
                    txtCodLugNacEmp.Text = ds.Tables[0].Rows[0]["mcli_lugnaci"].ToString();
                    txtLugNacEmp.Text = ds.Tables[0].Rows[0]["NOMBRE_LUGNACI"].ToString();
                    txtFecNacEmpleado.CalendarDate = Convert.ToDateTime(ds.Tables[0].Rows[0]["mcli_fecnaci"].ToString());

                    txtEmail.Text = ds.Tables[0].Rows[0]["EMAIL"].ToString();
                    ddlInstruccionEmp.SelectedValue = ds.Tables[0].Rows[0]["codigo_instruccion"].ToString();

                    ddlEstadoCivil.SelectedValue = ds.Tables[0].Rows[0]["codigo_estado_civil"].ToString();
                    ddlEstadoCivil_SelectedIndexChanged(null, null);

                    txtCargasFamiliares.Text = ds.Tables[4].Rows.Count.ToString();
                    lblCargasFamiliares.Text = ds.Tables[4].Rows.Count.ToString();

                    if (ds.Tables[0].Rows[0]["mcli_sexo"].ToString() == "M")
                        rdMascEmp.Checked = true;
                    else
                        rdFemEmp.Checked = true;

                    CargarCuentasEmpleados(txtCodSocio.Text, out sMensajeError, out sEtiqueta);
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
                    //tabla 1 = C_BUSCA_CERT_VOTACION
                    //tabla 2 = C_BUSCA_VINCULADOS
                    //tabla 3 = C_BUSCA_CELULAR
                    if (ds.Tables[3].Rows.Count > 0)
                    {

                    }
                    //tabla 4 C_BUSCA_CARGAS_FAM
                    if (ds.Tables[4].Rows.Count > 0)
                    {

                    }
                    //tabla 5 C_BUSCA_DIRECCIONES
                    if (ds.Tables[5].Rows.Count > 0)
                    {
                        try
                        {
                            txtCodDirEmpleado.Text = ds.Tables[5].Rows[0]["mcli_lugar_dir"].ToString();
                            txtDescDirEmpleado.Text = ds.Tables[5].Rows[0]["NOMBRE_LUGAR_DIR"].ToString();
                            txtCallePrincipalEmp.Text = ds.Tables[5].Rows[0]["mcli_calle_prin"].ToString();
                            txtCalleSecEmp.Text = ds.Tables[5].Rows[0]["mcli_calle_secu"].ToString();
                            txtNumCasaEmp.Text = ds.Tables[5].Rows[0]["mcli_numerocasa"].ToString();

                            txtTiempoResidencia.Text = ds.Tables[5].Rows[0]["tiempo_residencia"].ToString();
                            txtSector.Text = ds.Tables[5].Rows[0]["mcli_sector"].ToString();
                            txtBarrioEmp.Text = ds.Tables[5].Rows[0]["mcli_barrio"].ToString();

                            txtLatitud.Text = ds.Tables[5].Rows[0]["mcli_lat"].ToString();
                            txtLongitud.Text = ds.Tables[5].Rows[0]["mcli_long"].ToString();
                            txtTlfConv.Text = ds.Tables[5].Rows[0]["mcli_telefonos"].ToString();
                            txtCel1.Text = ds.Tables[5].Rows[0]["mcli_telefono_celular"].ToString();
                            //   txtCel2.Text = ds.Tables[0].Rows[0]["TELEFONO_CEL2"].ToString();
                            ddlTipoPropiedadVive.DataValueField = ds.Tables[5].Rows[0]["codigo_residencia"].ToString();
                            ddlTipoPropiedadVive.SelectedValue = ddlTipoPropiedadVive.DataValueField;
                            ddlTipoTiempo.DataValueField = ds.Tables[5].Rows[0]["tipo_tiempo"].ToString();
                            ddlTipoTiempo.SelectedValue = ddlTipoTiempo.DataValueField;
                        }
                        catch (Exception ex)
                        {
                        }
                    }
                    //tabla 6 C_BUSCA_ACTIVIDADES_PRIN
                    if (ds.Tables[6].Rows.Count > 0)
                    {

                    }
                    //tabla 7 C_BUSCA_ACTIVIDADES_SECU
                    if (ds.Tables[7].Rows.Count > 0)
                    {

                    }
                    //tabla 8 C_BUSCA_RED_RELACIONES
                    if (ds.Tables[8].Rows.Count > 0)
                    {

                    }
                    //tabla 9 C_BUSCA_REF_BANCARIAS
                    if (ds.Tables[9].Rows.Count > 0)
                    {

                    }
                    //tabla 10 C_BUSCA_REF_PERSONALES
                    grdReferenciasPersonales.DataSource = ds.Tables[10];
                    grdReferenciasPersonales.DataBind();
                    //tabla 11 C_BUSCA_REF_COMERCIALES
                    if (ds.Tables[11].Rows.Count > 0)
                    {

                    }
                    //tabla 12 C_BUSCA_DAT_CONY_CLI
                    if (ds.Tables[12].Rows.Count > 0)
                    {
                        if (ds.Tables[0].Rows[0]["codigo_estado_civil"].ToString() == "1" || ds.Tables[0].Rows[0]["codigo_estado_civil"].ToString() == "5")
                        {
                            try
                            {
                                txtCodEmpNuevo.Text = ds.Tables[12].Rows[0]["codigo_identificacion"].ToString();
                                ddlTipoIdCony.SelectedValue = txtCodEmpNuevo.Text;
                                txtNumIdCony.Text = ds.Tables[12].Rows[0]["codigo_numero_id"].ToString();
                                txtNombresCony.Text = ds.Tables[12].Rows[0]["mcli_nombres"].ToString();
                                txtApellidosCony.Text = ds.Tables[12].Rows[0]["mcli_apellidos"].ToString();
                                txtCodDirConyuge.Text = ds.Tables[12].Rows[0]["mcli_lugnaci"].ToString();
                                txtDescDirConyuge.Text = ds.Tables[12].Rows[0]["NOMBRE_LUGNACI"].ToString();
                                txtFecNacCony.CalendarDate = Convert.ToDateTime(ds.Tables[12].Rows[0]["mcli_fecnaci"].ToString());
                                if (ds.Tables[12].Rows[0]["mcli_sexo"].ToString() == "F")
                                {
                                    rdMasCony.Checked = false;
                                    rdFemCony.Checked = true;
                                }
                                else
                                {
                                    rdFemCony.Checked = false;
                                    rdMasCony.Checked = true;
                                }

                                txtFecIniTrabajaCony.CalendarDate = Convert.ToDateTime(ds.Tables[12].Rows[0]["FECHA_INI_TRAB_CONY"].ToString());
                                txtFecFinTrabajaCony.CalendarDate = Convert.ToDateTime(ds.Tables[12].Rows[0]["FECHA_FIN_TRAB_CONY"].ToString());

                                txtIngresosCony.Text = ds.Tables[12].Rows[0]["INGRESOS_CONYUGE"].ToString();
                                if (ds.Tables[12].Rows[0]["SEP_BIENES_CONY"].ToString() == "S")
                                {
                                    chkSeparacionBienesCony.Checked = true;
                                }
                                else
                                {
                                    chkSeparacionBienesCony.Checked = false;
                                }
                                txtLugTrabCony.Text = ds.Tables[12].Rows[0]["LUGAR_TRABAJO_CONY"].ToString();
                                txtCodOcupacionCony.Text = ds.Tables[12].Rows[0]["codigo_ocupacion"].ToString();
                                txtCargoCony.Text = ds.Tables[12].Rows[0]["CARGO_CONY"].ToString();
                                if (ds.Tables[12].Rows[0]["TRABAJA_CONY"].ToString() == "S")
                                    chkTrabajaCony.Checked = true;
                                else
                                    chkTrabajaCony.Checked = false;


                                if (ds.Tables[12].Rows[0]["codigo_profesion"].ToString() != "" && ds.Tables[12].Rows[0]["codigo_profesion"].ToString() != null)
                                {
                                    txtProfCony.Text = ds.Tables[12].Rows[0]["codigo_profesion"].ToString();
                                    ddlProfCony.SelectedValue = txtProfCony.Text;

                                }

                                if (ds.Tables[12].Rows[0]["codigo_instruccion"].ToString() != "" && ds.Tables[12].Rows[0]["codigo_instruccion"].ToString() != null)
                                {

                                    txtInstruccionCony.Text = ds.Tables[12].Rows[0]["codigo_instruccion"].ToString();
                                    ddlInstruccionCony.SelectedValue = txtInstruccionCony.Text;
                                }



                            }
                            catch (Exception ex)
                            {

                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS CONYUGUE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS CONYUGUE");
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
                    //tabla 13 C_BUSCA_DIR_CONY_CLI
                    if (ds.Tables[13].Rows.Count > 0)
                    {

                    }
                    //tabla 14 C_BUSCA_SOCIOS_VINCULA
                    if (ds.Tables[14].Rows.Count > 0)
                    {
                        grdVinculados.DataSource = ds.Tables[14];
                        grdVinculados.DataBind();
                    }
                    //tabla 15 C_BUSCA_SOC_BENEFICIARIOS
                    if (ds.Tables[15].Rows.Count > 0)
                    {

                    }
                    //tabla 16 C_BUSCA_RELACION_EXT
                    if (ds.Tables[16].Rows.Count > 0)
                    {

                    }
                }
                else
                {
                    txtCodSocio.Text = null;


                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : RECUPERAR DATOS DEL SOCIO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : RECUPERAR DATOS DEL SOCIO");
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
                txtCodSocio.Text = null;
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RECUPERAR DATOS DEL SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RECUPERAR DATOS DEL SOCIO");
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
            txtCodSocio.Text = null;
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RECUPERAR DATOS DEL SOCIO", "" + ex + " -- " + sPVError + " --- " + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RECUPERAR DATOS DEL SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscaLugarNaci_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoLugaresPopup.aspx?codigo=hidCodLConyu&nombre=hidNomLConyu");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('CONY')";
        ModalPopupExtender1.Show();
    }

    protected void btnBuscaLugarDir_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoLugaresPopup.aspx?codigo=hidCodL&nombre=hidNomL");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('GAR')";
        ModalPopupExtender1.Show();
    }

    protected void btnBuscarLugNaciCony_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoLugaresPopup.aspx?codigo=hidCodLP&nombre=hidNomLP");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('PARR')";
        ModalPopupExtender1.Show();
    }

    protected void btnLugarInsPrimaria_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoLugaresPopup.aspx?codigo=hidCodLPrim&nombre=hidNomLPrim");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('PRIMARIA')";
        ModalPopupExtender1.Show();
    }

    protected void btnLugarInsSecu_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoLugaresPopup.aspx?codigo=hidCodLSecu&nombre=hidNomLSecu");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('SECUNDARIA')";
        ModalPopupExtender1.Show();
    }

    protected void btnAgregarEstSup_Click(object sender, EventArgs e)
    {
        if (lblEstudiosSuperiores.Text == "NEW")
        {
            try
            {
                bool existe = false;
                DataTable dtEstudiosSuperiores = (DataTable)ViewState["EstudiosSuperiores"];

                if (txtIdEstudiosSuperiores.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que agregar el ID del registro.", "ESTUDIOS SUPERIORES");
                    return;
                }

                for (int i = 0; i < dtEstudiosSuperiores.Rows.Count; i++)
                {
                    if (txtIdEstudiosSuperiores.Text.Equals(dtEstudiosSuperiores.Rows[i]["ID"].ToString()))
                    {
                        existe = true;
                        OKMessageBox1.ShowMessage("La ID: " + txtIdEstudiosSuperiores.Text + " ya existe, por favor ingrese un ID diferente!");
                        i = dtEstudiosSuperiores.Rows.Count;
                    }
                    else { existe = false; }
                }

                if (!existe)
                {
                    dtEstudiosSuperiores.Rows.Add(txtIdEstudiosSuperiores.Text,
                        txtTituloUniversitario.Text,
                        txtInstitucionEstudiosSuperiores.Text,
                        txtFechaIniciaUniversidad.CalendarDate,
                        txtFechaTerminaUnversidad.CalendarDate,
                        ddlTipoTituloUniversitario.SelectedValue,
                        txtTituloReconocidoPor.Text,
                        txtNumRegistroTituloUniversitario.Text,
                        txtFecRegistroTituloUniversitario.CalendarDate,
                        txtObservacionUniversidad.Text,

                        #region VACACIONES NUEVO FORMATO
                        ddlTipoEstudiosSup.SelectedValue,
                        ddlTipoEstudiosSup.SelectedItem
                        #endregion
                        );
                    ViewState["EstudiosSuperiores"] = dtEstudiosSuperiores;
                    grdEstudiosSuperiores.DataSource = dtEstudiosSuperiores;
                    grdEstudiosSuperiores.DataBind();

                }
                else
                {
                    lblEstudiosSuperiores.Text = "NEW";

                    txtIdEstudiosSuperiores.Text = "";
                    txtInstitucionEstudiosSuperiores.Text = "";
                    txtFechaIniciaUniversidad.CalendarDate = System.DateTime.Today;
                    txtFechaTerminaUnversidad.CalendarDate = System.DateTime.Today;
                    txtTituloUniversitario.Text = "";
                    ddlTipoTituloUniversitario.SelectedValue = "NACIONAL";
                    txtTituloReconocidoPor.Text = "";
                    txtNumRegistroTituloUniversitario.Text = "";
                    txtFecRegistroTituloUniversitario.CalendarDate = System.DateTime.Today;
                    txtObservacionUniversidad.Text = "";
                    ddlTipoEstudiosSup.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR NUEVO ESTUDIO SUPERIOR!", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR NUEVO ESTUDIO SUPERIOR!");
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
            try
            {
                int rowNum = int.Parse(lblNumGridUniversidad.Text);
                DataTable dtEstudiosSuperiores = (DataTable)ViewState["EstudiosSuperiores"];

                dtEstudiosSuperiores.Rows[rowNum]["ID"] = txtIdEstudiosSuperiores.Text;
                dtEstudiosSuperiores.Rows[rowNum]["TITULO"] = txtTituloUniversitario.Text;
                dtEstudiosSuperiores.Rows[rowNum]["INSTITUCION"] = txtInstitucionEstudiosSuperiores.Text;
                dtEstudiosSuperiores.Rows[rowNum]["FECHA_INI"] = txtFechaIniciaUniversidad.CalendarDate;
                dtEstudiosSuperiores.Rows[rowNum]["FECHA_FIN"] = txtFechaTerminaUnversidad.CalendarDate;
                dtEstudiosSuperiores.Rows[rowNum]["TIPO"] = ddlTipoTituloUniversitario.SelectedValue;
                dtEstudiosSuperiores.Rows[rowNum]["RECONOCIDO_POR"] = txtTituloReconocidoPor.Text;
                dtEstudiosSuperiores.Rows[rowNum]["NUMERO_REGISTRO"] = txtNumRegistroTituloUniversitario.Text;
                dtEstudiosSuperiores.Rows[rowNum]["FECHA_REGISTRO"] = txtFecRegistroTituloUniversitario.CalendarDate;
                dtEstudiosSuperiores.Rows[rowNum]["OBSERVACIONES"] = txtObservacionUniversidad.Text;
                #region VACACIONES NUEVO FORMATO
                dtEstudiosSuperiores.Rows[rowNum]["CODIGO_TIPO_EST_SUP"] = ddlTipoEstudiosSup.SelectedValue;
                dtEstudiosSuperiores.Rows[rowNum]["DESCRIPCION_TIPO_EST"] = ddlTipoEstudiosSup.SelectedItem;
                #endregion
                ViewState["EstudiosSuperiores"] = dtEstudiosSuperiores;
                grdEstudiosSuperiores.DataSource = dtEstudiosSuperiores;
                grdEstudiosSuperiores.DataBind();

                txtIdEstudiosSuperiores.Text = "";
                txtInstitucionEstudiosSuperiores.Text = "";
                txtFechaIniciaUniversidad.CalendarDate = System.DateTime.Today;
                txtFechaTerminaUnversidad.CalendarDate = System.DateTime.Today;
                txtTituloUniversitario.Text = "";
                ddlTipoTituloUniversitario.SelectedValue = "NACIONAL";
                txtTituloReconocidoPor.Text = "";
                txtNumRegistroTituloUniversitario.Text = "";
                txtFecRegistroTituloUniversitario.CalendarDate = System.DateTime.Today;
                txtObservacionUniversidad.Text = "";
                ddlTipoEstudiosSup.SelectedIndex = 0;

                lblEstudiosSuperiores.Text = "NEW";
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : MODIFICAR ESTUDIO SUPERIOR!", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : MODIFICAR ESTUDIO SUPERIOR!");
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

    protected void btnNuevoEstSup_Click(object sender, EventArgs e)
    {
        lblEstudiosSuperiores.Text = "NEW";

        txtIdEstudiosSuperiores.Text = "";
        txtInstitucionEstudiosSuperiores.Text = "";
        txtFechaIniciaUniversidad.CalendarDate = System.DateTime.Today;
        txtFechaTerminaUnversidad.CalendarDate = System.DateTime.Today;
        txtTituloUniversitario.Text = "";
        ddlTipoTituloUniversitario.SelectedValue = "NACIONAL";
        txtTituloReconocidoPor.Text = "";
        txtNumRegistroTituloUniversitario.Text = "";
        txtFecRegistroTituloUniversitario.CalendarDate = System.DateTime.Today;
        txtObservacionUniversidad.Text = "";

        DataTable dtEstudiosSuperiores = (DataTable)ViewState["EstudiosSuperiores"];
        grdEstudiosSuperiores.DataSource = dtEstudiosSuperiores;
        grdEstudiosSuperiores.DataBind();
    }

    protected void btnNuevoEstAdi_Click(object sender, EventArgs e)
    {
        txtIdEstudiosAdicionales.Text = "";
        ddlCodigoEstudioAdicional.SelectedValue = "1";
        txtNomInstitucionEstudiosAdicionales.Text = "";
        txtFechaIniciaEstudiosAdicionales.CalendarDate = System.DateTime.Today;
        txtFechaTerminaEstudiosAdicionales.CalendarDate = System.DateTime.Today;
        txtTituloEstudiosAdicionales.Text = "";
        ddlTipoEstudiosAdicionales.SelectedValue = "NACIONAL";
        txtReconocidoPorEstudiosAdicionales.Text = "";
        txtNumRegistroEstudiosAdicionales.Text = "";
        txtFechaRegistroEstudiosAdicionales.CalendarDate = System.DateTime.Today;
        txtPuntosEstudiosAdicionales.Text = "";
        txtObservacionEstudiosAdicionales.Text = "";
        txtHorasEstudiosAdicionales.Text = "";

        lblEstudiosAdicionales.Text = "NEW";

        DataTable dtEstudiosAdicionales = (DataTable)ViewState["EstudiosAdicionales"];
        grdEstudiosAdicionales.DataSource = dtEstudiosAdicionales;
        grdEstudiosAdicionales.DataBind();
    }

    protected void btnAgregarEstAdi_Click(object sender, EventArgs e)
    {
        if (lblEstudiosAdicionales.Text == "NEW")
        {
            if (txtHorasEstudiosAdicionales.Text == "") { txtHorasEstudiosAdicionales.Text = "0"; }

            if (txtPuntosEstudiosAdicionales.Text == "") { txtPuntosEstudiosAdicionales.Text = "0"; }

            try
            {
                bool existe = false;
                DataTable dtEstudiosAdicionales = (DataTable)ViewState["EstudiosAdicionales"];

                if (txtIdEstudiosAdicionales.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que agregar el ID del registro.", "ESTUDIOS ADICIONALES");
                    return;
                }

                for (int i = 0; i < dtEstudiosAdicionales.Rows.Count; i++)
                {
                    if (txtIdEstudiosAdicionales.Text.Equals(dtEstudiosAdicionales.Rows[i]["ID"].ToString()))
                    {
                        existe = true;
                        OKMessageBox1.ShowMessage("La ID: " + txtIdEstudiosAdicionales.Text + " ya existe, por favor ingrese un ID diferente!");
                        i = dtEstudiosAdicionales.Rows.Count;
                    }
                    else { existe = false; }
                }

                if (!existe)
                {
                    dtEstudiosAdicionales.Rows.Add(txtIdEstudiosAdicionales.Text,
                        ddlCodigoEstudioAdicional.SelectedValue,
                        txtTituloEstudiosAdicionales.Text,
                        txtNomInstitucionEstudiosAdicionales.Text,
                        txtFechaIniciaEstudiosAdicionales.CalendarDate,
                        txtFechaTerminaEstudiosAdicionales.CalendarDate,
                        txtHorasEstudiosAdicionales.Text,
                        ddlTipoEstudiosAdicionales.SelectedValue,
                        txtReconocidoPorEstudiosAdicionales.Text,
                        txtNumRegistroEstudiosAdicionales.Text,
                        txtFechaRegistroEstudiosAdicionales.CalendarDate,
                        txtObservacionEstudiosAdicionales.Text,
                        txtPuntosEstudiosAdicionales.Text);
                    ViewState["EstudiosAdicionales"] = dtEstudiosAdicionales;
                    grdEstudiosAdicionales.DataSource = dtEstudiosAdicionales;
                    grdEstudiosAdicionales.DataBind();
                }
                else
                {
                    txtIdEstudiosAdicionales.Text = "";
                    ddlCodigoEstudioAdicional.SelectedValue = "1";
                    txtNomInstitucionEstudiosAdicionales.Text = "";
                    txtFechaIniciaEstudiosAdicionales.CalendarDate = System.DateTime.Today;
                    txtFechaTerminaEstudiosAdicionales.CalendarDate = System.DateTime.Today;
                    txtTituloEstudiosAdicionales.Text = "";
                    ddlTipoEstudiosAdicionales.SelectedValue = "NACIONAL";
                    txtReconocidoPorEstudiosAdicionales.Text = "";
                    txtNumRegistroEstudiosAdicionales.Text = "";
                    txtFechaRegistroEstudiosAdicionales.CalendarDate = System.DateTime.Today;
                    txtPuntosEstudiosAdicionales.Text = "";
                    txtObservacionEstudiosAdicionales.Text = "";
                    txtHorasEstudiosAdicionales.Text = "";

                    lblEstudiosAdicionales.Text = "NEW";
                }
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR NUEVO ESTUDIO ADICIONAL!", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR NUEVO ESTUDIO ADICIONAL!");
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
            try
            {
                int rowNum = int.Parse(lblNumGridEstudiosAdi.Text);
                DataTable dtEstudiosAdicionales = (DataTable)ViewState["EstudiosAdicionales"];

                dtEstudiosAdicionales.Rows[rowNum]["ID"] = txtIdEstudiosAdicionales.Text;
                dtEstudiosAdicionales.Rows[rowNum]["CODIGO_ESTUDIO"] = ddlCodigoEstudioAdicional.SelectedValue;
                dtEstudiosAdicionales.Rows[rowNum]["TITULO"] = txtTituloEstudiosAdicionales.Text;
                dtEstudiosAdicionales.Rows[rowNum]["INSTITUCION"] = txtNomInstitucionEstudiosAdicionales.Text;
                dtEstudiosAdicionales.Rows[rowNum]["FECHA_INI"] = txtFechaIniciaEstudiosAdicionales.CalendarDate;
                dtEstudiosAdicionales.Rows[rowNum]["FECHA_FIN"] = txtFechaTerminaEstudiosAdicionales.CalendarDate;
                dtEstudiosAdicionales.Rows[rowNum]["NUMERO_HORAS"] = txtHorasEstudiosAdicionales.Text;
                dtEstudiosAdicionales.Rows[rowNum]["TIPO"] = ddlTipoEstudiosAdicionales.SelectedValue;
                dtEstudiosAdicionales.Rows[rowNum]["RECONOCIDO_POR"] = txtReconocidoPorEstudiosAdicionales.Text;
                dtEstudiosAdicionales.Rows[rowNum]["NUMERO_REGISTRO"] = txtNumRegistroEstudiosAdicionales.Text;
                dtEstudiosAdicionales.Rows[rowNum]["FECHA_REGISTRO"] = txtFechaRegistroEstudiosAdicionales.CalendarDate;
                dtEstudiosAdicionales.Rows[rowNum]["OBSERVACIONES"] = txtObservacionEstudiosAdicionales.Text;
                dtEstudiosAdicionales.Rows[rowNum]["PUNTOS"] = txtPuntosEstudiosAdicionales.Text;

                ViewState["EstudiosAdicionales"] = dtEstudiosAdicionales;
                grdEstudiosAdicionales.DataSource = dtEstudiosAdicionales;
                grdEstudiosAdicionales.DataBind();

                txtIdEstudiosAdicionales.Text = "";
                ddlCodigoEstudioAdicional.SelectedValue = "1";
                txtNomInstitucionEstudiosAdicionales.Text = "";
                txtFechaIniciaEstudiosAdicionales.CalendarDate = System.DateTime.Today;
                txtFechaTerminaEstudiosAdicionales.CalendarDate = System.DateTime.Today;
                txtTituloEstudiosAdicionales.Text = "";
                ddlTipoEstudiosAdicionales.SelectedValue = "NACIONAL";
                txtReconocidoPorEstudiosAdicionales.Text = "";
                txtNumRegistroEstudiosAdicionales.Text = "";
                txtFechaRegistroEstudiosAdicionales.CalendarDate = System.DateTime.Today;
                txtPuntosEstudiosAdicionales.Text = "";
                txtObservacionEstudiosAdicionales.Text = "";
                txtHorasEstudiosAdicionales.Text = "";

                lblEstudiosAdicionales.Text = "NEW";
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : MODIFICAR ESTUDIO ADICIONAL!", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : MODIFICAR ESTUDIO ADICIONAL!");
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

    protected void btnLuagarEmpresaHistolaboral_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoLugaresPopup.aspx?codigo=hidCodLHistLab&nombre=hidNomLHistLab");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('HISTLAB')";
        ModalPopupExtender1.Show();
    }

    protected void btnNuevoHistoLaboral_Click(object sender, EventArgs e)
    {
        lblHistorialLaboral.Text = "NEW";

        txtIdHistorialLaboral.Text = "";
        txtEmpresaHistorialLaboral.Text = "";
        txtContactoHistorialLaboral.Text = "";
        txtCodLugarEmpresaHistorialLaboral.Text = "";
        txtLugarEmpresaHistorialLaboral.Text = "";
        txtTlfHistorialLaboral.Text = "";
        txtDirHistorialLaboral.Text = "";
        txtFechaIngresoHistorialLaboral.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaSalidaHistorialLaboral.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtCargoHistorialLaboral.Text = "";
        txtMotivoSalidaHistorialLaboral.Text = "";
        txtObservacionHistorialLaboral.Text = "";

        DataTable dtHistoLab = (DataTable)ViewState["HistorialLaboral"];
        grdHistorialLaboral.DataSource = dtHistoLab;
        grdHistorialLaboral.DataBind();
    }

    protected void btnAgregarHistoLaboral_Click(object sender, EventArgs e)
    {
        if (lblHistorialLaboral.Text == "NEW")
        {
            bool existe = false;
            if (txtFechaIngresoHistorialLaboral.Text.Length == 0) { txtFechaIngresoHistorialLaboral.Text = DateTime.Now.ToString("dd/MM/yyyy"); }
            if (txtFechaSalidaHistorialLaboral.Text.Length == 0) { txtFechaSalidaHistorialLaboral.Text = DateTime.Now.ToString("dd/MM/yyyy"); }

            try
            {
                DataTable dtHistorialLaboral = (DataTable)ViewState["HistorialLaboral"];

                for (int i = 0; i < dtHistorialLaboral.Rows.Count; i++)
                {
                    if (txtIdHistorialLaboral.Text.Equals(dtHistorialLaboral.Rows[i]["ID"].ToString()))
                    {
                        existe = true;
                        OKMessageBox1.ShowMessage("La ID: " + txtIdHistorialLaboral.Text + " ya existe, por favor ingrese un ID diferente!");
                        i = dtHistorialLaboral.Rows.Count;
                    }
                    else { existe = false; }
                }

                if (!existe)
                {
                    dtHistorialLaboral.Rows.Add(txtEmpresaHistorialLaboral.Text,
                        txtContactoHistorialLaboral.Text,
                        txtCodLugarEmpresaHistorialLaboral.Text,
                        txtDirHistorialLaboral.Text,
                        txtTlfHistorialLaboral.Text,
                        txtFechaIngresoHistorialLaboral.Text,
                        txtFechaSalidaHistorialLaboral.Text,
                        txtCargoHistorialLaboral.Text,
                        txtMotivoSalidaHistorialLaboral.Text,
                        txtObservacionHistorialLaboral.Text,
                        txtIdHistorialLaboral.Text,
                        txtLugarEmpresaHistorialLaboral.Text,
                        lblTiempoLaboral.Text
                        );
                    ViewState["HistorialLaboral"] = dtHistorialLaboral;
                    grdHistorialLaboral.DataSource = dtHistorialLaboral;
                    grdHistorialLaboral.DataBind();
                }
                else
                {
                    txtIdHistorialLaboral.Text = "";
                    txtEmpresaHistorialLaboral.Text = "";
                    txtContactoHistorialLaboral.Text = "";
                    txtCodLugarEmpresaHistorialLaboral.Text = "";
                    txtLugarEmpresaHistorialLaboral.Text = "";
                    txtTlfHistorialLaboral.Text = "";
                    txtDirHistorialLaboral.Text = "";
                    txtFechaIngresoHistorialLaboral.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
                    txtFechaSalidaHistorialLaboral.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
                    txtCargoHistorialLaboral.Text = "";
                    txtMotivoSalidaHistorialLaboral.Text = "";
                    txtObservacionHistorialLaboral.Text = "";
                    lblTiempoLaboral.Text = "";
                    lblHistorialLaboral.Text = "NEW";
                }
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR NUEVO HISTORIAL LABORAL!", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR NUEVO HISTORIAL LABORAL!");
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
            try
            {
                int rowNum = int.Parse(lblNumGridHistoLab.Text);
                DataTable dtHistorialLab = (DataTable)ViewState["HistorialLaboral"];

                dtHistorialLab.Rows[rowNum]["ID"] = txtIdHistorialLaboral.Text;
                dtHistorialLab.Rows[rowNum]["NOMBRE_EMPRESA"] = txtEmpresaHistorialLaboral.Text;
                dtHistorialLab.Rows[rowNum]["NOMBRE_CONTACTO"] = txtContactoHistorialLaboral.Text;
                dtHistorialLab.Rows[rowNum]["LUGAR_EMPRESA"] = txtCodLugarEmpresaHistorialLaboral.Text;
                dtHistorialLab.Rows[rowNum]["DIRECCION_EMPRESA"] = txtDirHistorialLaboral.Text;
                dtHistorialLab.Rows[rowNum]["TELEFONO_EMPRESA"] = txtTlfHistorialLaboral.Text;
                dtHistorialLab.Rows[rowNum]["FECHA_INGRESO"] = txtFechaIngresoHistorialLaboral.Text;
                dtHistorialLab.Rows[rowNum]["FECHA_SALIDA"] = txtFechaSalidaHistorialLaboral.Text;
                dtHistorialLab.Rows[rowNum]["CARGO"] = txtCargoHistorialLaboral.Text;
                dtHistorialLab.Rows[rowNum]["MOTIVO_SALIDA"] = txtMotivoSalidaHistorialLaboral.Text;
                dtHistorialLab.Rows[rowNum]["OBSERVACIONES"] = txtObservacionHistorialLaboral.Text;
                dtHistorialLab.Rows[rowNum]["DESCRIP_LUGAR_EMPRESA"] = txtLugarEmpresaHistorialLaboral.Text;
                dtHistorialLab.Rows[rowNum]["TIEMPO_LABORAL"] = lblTiempoLaboral.Text;
                ViewState["HistorialLaboral"] = dtHistorialLab;
                grdHistorialLaboral.DataSource = dtHistorialLab;
                grdHistorialLaboral.DataBind();

                txtIdHistorialLaboral.Text = "";
                txtEmpresaHistorialLaboral.Text = "";
                txtContactoHistorialLaboral.Text = "";
                txtCodLugarEmpresaHistorialLaboral.Text = "";
                txtLugarEmpresaHistorialLaboral.Text = "";
                txtTlfHistorialLaboral.Text = "";
                txtDirHistorialLaboral.Text = "";
                txtFechaIngresoHistorialLaboral.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
                txtFechaSalidaHistorialLaboral.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
                txtCargoHistorialLaboral.Text = "";
                txtMotivoSalidaHistorialLaboral.Text = "";
                txtObservacionHistorialLaboral.Text = "";
                lblTiempoLaboral.Text = "";

                lblHistorialLaboral.Text = "NEW";
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : MODIFICAR HISTORIAL LABORAL!", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : MODIFICAR HISTORIAL LABORAL!");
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

    protected void btnAgregarRefPersonales_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoLugaresPopup.aspx?codigo=hidCodLREFPERS&nombre=hidNomLREFPERS");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('REFPERS')";
        ModalPopupExtender1.Show();
    }

    protected void btnNuevoRefPersonal_Click(object sender, EventArgs e)
    {
        txtIdRefPersonales.Text = "";
        txtIdentificacionRefernciasPersonales.Text = "";
        txtApePatReferenciasPersonales.Text = "";
        txtApeMatReferenciasPersonales.Text = "";
        txtNombresReferenciasPersonales.Text = "";
        ddlCodParentesco.SelectedValue = "1";
        txtDomicilioReferenciasPersonales.Text = "";
        txtTelefonoReferenciasPersonales.Text = "";
        txtCodLugTrabReferenciasPersonales.Text = "";
        txtLugTrabReferenciasPersonales.Text = "";
        txtTelefonoTrabajoReferenciasPersonales.Text = "";
        txtObservacionReferenciasPersonales.Text = "";

        lblRefPersonales.Text = "NEW";

        DataTable dtRefPer = (DataTable)ViewState["RefPersonales"];
        grdReferenciasPersonales.DataSource = dtRefPer;
        grdReferenciasPersonales.DataBind();
    }

    protected void btnAgregarRefPersonal_Click(object sender, EventArgs e)
    {
        if (lblRefPersonales.Text == "NEW")
        {
            bool existe = false;
            try
            {
                DataTable dtRefPersonal = (DataTable)ViewState["RefPersonales"];

                for (int i = 0; i < dtRefPersonal.Rows.Count; i++)
                {
                    if (txtIdRefPersonales.Text.Equals(dtRefPersonal.Rows[i]["ID"].ToString()))
                    {
                        existe = true;
                        OKMessageBox1.ShowMessage("La ID: " + txtIdRefPersonales.Text + " ya existe, por favor ingrese un ID diferente!");
                        i = dtRefPersonal.Rows.Count;
                    }
                    else { existe = false; }
                }

                if (!existe)
                {
                    dtRefPersonal.Rows.Add(txtIdentificacionRefernciasPersonales.Text,
                        txtApePatReferenciasPersonales.Text,
                        txtApeMatReferenciasPersonales.Text,
                        txtNombresReferenciasPersonales.Text,
                        txtDomicilioReferenciasPersonales.Text,
                        txtTelefonoReferenciasPersonales.Text,
                        ddlCodParentesco.SelectedValue,
                        txtCodLugTrabReferenciasPersonales.Text,
                        txtTelefonoTrabajoReferenciasPersonales.Text,
                        txtObservacionReferenciasPersonales.Text,
                        txtIdRefPersonales.Text,
                        txtLugTrabReferenciasPersonales.Text);
                    ViewState["RefPersonales"] = dtRefPersonal;
                    grdReferenciasPersonales.DataSource = dtRefPersonal;
                    grdReferenciasPersonales.DataBind();
                }
                else
                {
                    txtIdRefPersonales.Text = "";
                    txtIdentificacionRefernciasPersonales.Text = "";
                    txtApePatReferenciasPersonales.Text = "";
                    txtApeMatReferenciasPersonales.Text = "";
                    txtNombresReferenciasPersonales.Text = "";
                    ddlCodParentesco.SelectedValue = "1";
                    txtDomicilioReferenciasPersonales.Text = "";
                    txtTelefonoReferenciasPersonales.Text = "";
                    txtCodLugTrabReferenciasPersonales.Text = "";
                    txtLugTrabReferenciasPersonales.Text = "";
                    txtTelefonoTrabajoReferenciasPersonales.Text = "";
                    txtObservacionReferenciasPersonales.Text = "";

                    lblRefPersonales.Text = "NEW";
                }
            }
            catch (Exception ex)
            {


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR NUEVA REFERENCIA PERSONAL!", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR NUEVA REFERENCIA PERSONAL!");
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
            try
            {
                int rowNum = int.Parse(lblNumGridRefPers.Text);
                DataTable dtRefPersonal = (DataTable)ViewState["RefPersonales"];

                dtRefPersonal.Rows[rowNum]["ID"] = txtIdRefPersonales.Text;
                dtRefPersonal.Rows[rowNum]["NUMERO_IDENTIFICACION"] = txtIdentificacionRefernciasPersonales.Text;
                dtRefPersonal.Rows[rowNum]["APELLIDO_PAT"] = txtApePatReferenciasPersonales.Text;
                dtRefPersonal.Rows[rowNum]["APELLIDO_MAT"] = txtApeMatReferenciasPersonales.Text;
                dtRefPersonal.Rows[rowNum]["NOMBRES"] = txtNombresReferenciasPersonales.Text;
                dtRefPersonal.Rows[rowNum]["DOMICILIO"] = txtDomicilioReferenciasPersonales.Text;
                dtRefPersonal.Rows[rowNum]["TELEFONO"] = txtTelefonoReferenciasPersonales.Text;
                dtRefPersonal.Rows[rowNum]["CODIGO_PARENTESCO"] = ddlCodParentesco.SelectedValue;
                dtRefPersonal.Rows[rowNum]["LUGAR_TRABAJO"] = txtCodLugTrabReferenciasPersonales.Text;
                dtRefPersonal.Rows[rowNum]["TELEFONO_TRAB"] = txtTelefonoTrabajoReferenciasPersonales.Text;
                dtRefPersonal.Rows[rowNum]["OBSERVACIONES"] = txtObservacionReferenciasPersonales.Text;
                dtRefPersonal.Rows[rowNum]["DESCRIP_LUGAR_TRABAJO"] = txtLugTrabReferenciasPersonales.Text;

                ViewState["RefPersonales"] = dtRefPersonal;
                grdReferenciasPersonales.DataSource = dtRefPersonal;
                grdReferenciasPersonales.DataBind();

                txtIdRefPersonales.Text = "";
                txtIdentificacionRefernciasPersonales.Text = "";
                txtApePatReferenciasPersonales.Text = "";
                txtApeMatReferenciasPersonales.Text = "";
                txtNombresReferenciasPersonales.Text = "";
                ddlCodParentesco.SelectedValue = "1";
                txtDomicilioReferenciasPersonales.Text = "";
                txtTelefonoReferenciasPersonales.Text = "";
                txtCodLugTrabReferenciasPersonales.Text = "";
                txtLugTrabReferenciasPersonales.Text = "";
                txtTelefonoTrabajoReferenciasPersonales.Text = "";
                txtObservacionReferenciasPersonales.Text = "";

                lblRefPersonales.Text = "NEW";
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : MODIFICAR REFERENCIAS PERSONALES!", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : MODIFICAR REFERENICAS PERSONALES!");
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

    protected void btnLugarNaciDatosHijos_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoLugaresPopup.aspx?codigo=hidCodLDH&nombre=hidNomLDH");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('DATOSHIJOS')";
        ModalPopupExtender1.Show();
    }

    protected void btnNuevoHijo_Click(object sender, EventArgs e)
    {
        txtIDHijos.Text = "";
        txtNumIdDatosHijos.Text = "";
        txtApePatDatosHijos.Text = "";
        txtApeMatDatosHijos.Text = "";
        txtNombresDatosHijos.Text = "";
        txtCodLugNacDatosHijos.Text = "";
        txtLugNacDatosHijos.Text = "";
        txtFecNacDatosHijos.CalendarDate = System.DateTime.Today;
        txtObservacionDatosHijos.Text = "";

        lblDatosHijos.Text = "NEW";

        DataTable dtDatosHijos = (DataTable)ViewState["DatosHijos"];
        grdDatosHijos.DataSource = dtDatosHijos;
        grdDatosHijos.DataBind();
    }

    protected void btnAgregarHijo_Click(object sender, EventArgs e)
    {
        if (lblDatosHijos.Text == "NEW")
        {
            bool existe = false;
            if (txtFecNacDatosHijos.CalendarDate == null)
                txtFecNacDatosHijos.CalendarDate = DateTime.Today;
            try
            {
                DataTable dtDatosHijos = (DataTable)ViewState["DatosHijos"];

                for (int i = 0; i < dtDatosHijos.Rows.Count; i++)
                {
                    if (txtIDHijos.Text.Equals(dtDatosHijos.Rows[i]["ID"].ToString()))
                    {
                        existe = true;
                        OKMessageBox1.ShowMessage("La ID: " + txtIDHijos.Text + " ya existe, por favor ingrese un ID diferente!");
                        i = dtDatosHijos.Rows.Count;
                    }
                    else { existe = false; }
                }

                if (!existe)
                {
                    dtDatosHijos.Rows.Add(txtNumIdDatosHijos.Text,
                        txtApePatDatosHijos.Text,
                        txtApeMatDatosHijos.Text,
                        txtNombresDatosHijos.Text,
                        txtCodLugNacDatosHijos.Text,
                        txtFecNacDatosHijos.CalendarDate,
                        txtObservacionDatosHijos.Text,
                        txtIDHijos.Text,
                        txtLugNacDatosHijos.Text
                        );
                    ViewState["DatosHijos"] = dtDatosHijos;
                    grdDatosHijos.DataSource = dtDatosHijos;
                    grdDatosHijos.DataBind();
                }
                else
                {
                    txtIDHijos.Text = "";
                    txtNumIdDatosHijos.Text = "";
                    txtApePatDatosHijos.Text = "";
                    txtApeMatDatosHijos.Text = "";
                    txtNombresDatosHijos.Text = "";
                    txtCodLugNacDatosHijos.Text = "";
                    txtLugNacDatosHijos.Text = "";
                    txtFecNacDatosHijos.CalendarDate = System.DateTime.Today;
                    txtObservacionDatosHijos.Text = "";

                    lblDatosHijos.Text = "NEW";
                }
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR NUEVO HIJO!", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR NUEVO HIJO!");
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
            try
            {
                int rowNum = int.Parse(lblNumGridDatosHijos.Text);
                DataTable dtDatosHijos = (DataTable)ViewState["DatosHijos"];

                dtDatosHijos.Rows[rowNum]["ID"] = txtIDHijos.Text;
                dtDatosHijos.Rows[rowNum]["NUMERO_IDENTIFICACION"] = txtNumIdDatosHijos.Text;
                dtDatosHijos.Rows[rowNum]["APELLIDO_PAT"] = txtApePatDatosHijos.Text;
                dtDatosHijos.Rows[rowNum]["APELLIDO_MAT"] = txtApeMatDatosHijos.Text;
                dtDatosHijos.Rows[rowNum]["NOMBRES"] = txtNombresDatosHijos.Text;
                dtDatosHijos.Rows[rowNum]["LUGAR_NACIMIENTO"] = txtCodLugNacDatosHijos.Text;
                dtDatosHijos.Rows[rowNum]["FECHA_NACIMIENTO"] = txtFecNacDatosHijos.CalendarDate;
                dtDatosHijos.Rows[rowNum]["OBSERVACIONES"] = txtObservacionDatosHijos.Text;
                dtDatosHijos.Rows[rowNum]["DESCRIP_LUGAR_NACIMIENTO"] = txtLugNacDatosHijos.Text;

                ViewState["DatosHijos"] = dtDatosHijos;
                grdDatosHijos.DataSource = dtDatosHijos;
                grdDatosHijos.DataBind();

                txtIDHijos.Text = "";
                txtNumIdDatosHijos.Text = "";
                txtApePatDatosHijos.Text = "";
                txtApeMatDatosHijos.Text = "";
                txtNombresDatosHijos.Text = "";
                txtCodLugNacDatosHijos.Text = "";
                txtLugNacDatosHijos.Text = "";
                txtFecNacDatosHijos.CalendarDate = System.DateTime.Today;
                txtObservacionDatosHijos.Text = "";

                lblDatosHijos.Text = "NEW";
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : MODIFICAR HIJO!", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : MODIFICAR HIJO!");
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


    protected void btnLugBienInmueble_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoLugaresPopup.aspx?codigo=hidCodLBI&nombre=hidNomLBI");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('BIENESINMUEB')";
        ModalPopupExtender1.Show();
    }

    protected void btnNuevoBienInmueble_Click(object sender, EventArgs e)
    {
        txtTipoBienInmueble.Text = "";
        txtNumPredioBienInmueble.Text = "";
        txtCallePrincipalBienInmueble.Text = "";
        txtSectorBienInmueble.Text = "";
        txtFechaAdquisicionBienInmueble.CalendarDate = DateTime.Today;
        txtFechaRegistraPropiedad.CalendarDate = DateTime.Today;
        txtValorBienInmueble.Text = "";
        txtCodLugBienInmueble.Text = "";
        txtLugBienInmueble.Text = "";
        txtCalleSecundariaBienInmueble.Text = "";
        txtNumCasaBienInmueble.Text = "";
        txtBarrioBienInmueble.Text = "";
        chkHipotecaBienInmueble.Checked = false;
        chkPrendadoBienInmueble.Checked = false;
        txtObservacionesBienInmueble.Text = "";

        lblBienesInmuebles.Text = "NEW";

        DataTable dtBienesInm = (DataTable)ViewState["BienesInmuebles"];
        grdBienesInmuebles.DataSource = dtBienesInm;
        grdBienesInmuebles.DataBind();
    }

    protected void btnAgregarBienInmueble_Click(object sender, EventArgs e)
    {
        if (lblBienesInmuebles.Text == "NEW")
        {
            bool existe = false;
            if (txtFechaAdquisicionBienInmueble.CalendarDate == null) { txtFechaAdquisicionBienInmueble.CalendarDate = DateTime.Today; }

            if (txtFechaRegistraPropiedad.CalendarDate == null) { txtFechaRegistraPropiedad.CalendarDate = DateTime.Today; }

            if (txtValorBienInmueble.Text == "" || txtValorBienInmueble.Text == null) { txtValorBienInmueble.Text = "0"; }

            if (txtNumCasaBienInmueble.Text == "" || txtNumCasaBienInmueble.Text == null) { txtNumCasaBienInmueble.Text = "S/N"; }

            try
            {
                DataTable dtBienInm = (DataTable)ViewState["BienesInmuebles"];

                for (int i = 0; i < dtBienInm.Rows.Count; i++)
                {
                    if (txtTipoBienInmueble.Text.Equals(dtBienInm.Rows[i]["TIPO_BIEN"].ToString()))
                    {
                        existe = true;
                        OKMessageBox1.ShowMessage("El Tipo De Bien: " + txtTipoBienInmueble.Text + " ya existe, por favor ingrese un Tipo de Bien diferente!");
                        i = dtBienInm.Rows.Count;
                    }
                    else { existe = false; }
                }

                if (!existe)
                {
                    dtBienInm.Rows.Add(txtTipoBienInmueble.Text,
                        txtFechaAdquisicionBienInmueble.CalendarDate,
                        txtFechaRegistraPropiedad.CalendarDate,
                        txtNumPredioBienInmueble.Text,
                        txtValorBienInmueble.Text,
                        txtCodLugBienInmueble.Text,
                        txtCallePrincipalBienInmueble.Text,
                        txtCalleSecundariaBienInmueble.Text,
                        txtNumCasaBienInmueble.Text,
                        txtSectorBienInmueble.Text,
                        txtBarrioBienInmueble.Text,
                        chkHipotecaBienInmueble.Checked ? 'S' : 'N',
                        chkPrendadoBienInmueble.Checked ? 'S' : 'N',
                        txtObservacionesBienInmueble.Text,
                        txtLugBienInmueble.Text
                        );
                    ViewState["BienesInmuebles"] = dtBienInm;
                    grdBienesInmuebles.DataSource = dtBienInm;
                    grdBienesInmuebles.DataBind();
                }
                else
                {
                    txtTipoBienInmueble.Text = "";
                    txtNumPredioBienInmueble.Text = "";
                    txtCallePrincipalBienInmueble.Text = "";
                    txtSectorBienInmueble.Text = "";
                    txtFechaAdquisicionBienInmueble.CalendarDate = System.DateTime.Today;
                    txtFechaRegistraPropiedad.CalendarDate = System.DateTime.Today;
                    txtValorBienInmueble.Text = "";
                    txtCodLugBienInmueble.Text = "";
                    txtLugBienInmueble.Text = "";
                    txtCalleSecundariaBienInmueble.Text = "";
                    txtNumCasaBienInmueble.Text = "";
                    txtBarrioBienInmueble.Text = "";
                    chkHipotecaBienInmueble.Checked = false;
                    chkPrendadoBienInmueble.Checked = false;
                    txtObservacionesBienInmueble.Text = "";

                    lblBienesInmuebles.Text = "NEW";
                }
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR NUEVO BIEN INMUEBLE!", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR NUEVO BIEN INMUEBLE!");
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
            try
            {
                int rowNum = int.Parse(lblNumGridBienInm.Text);
                DataTable dtBienInm = (DataTable)ViewState["BienesInmuebles"];

                dtBienInm.Rows[rowNum]["TIPO_BIEN"] = txtTipoBienInmueble.Text;
                dtBienInm.Rows[rowNum]["FECHA_ADQUISICION"] = txtFechaAdquisicionBienInmueble.CalendarDate;
                dtBienInm.Rows[rowNum]["FECHA_REG_PROPIEDAD"] = txtFechaRegistraPropiedad.CalendarDate;
                dtBienInm.Rows[rowNum]["NUM_PREDIO"] = txtNumPredioBienInmueble.Text;
                dtBienInm.Rows[rowNum]["VALOR_DEL_BIEN"] = txtValorBienInmueble.Text;
                dtBienInm.Rows[rowNum]["LUGAR_BIEN"] = txtCodLugBienInmueble.Text;
                dtBienInm.Rows[rowNum]["CALLE_PRIN"] = txtCallePrincipalBienInmueble.Text;
                dtBienInm.Rows[rowNum]["CALLE_SECU"] = txtCalleSecundariaBienInmueble.Text;
                dtBienInm.Rows[rowNum]["NUMEROCASA"] = txtNumCasaBienInmueble.Text;
                dtBienInm.Rows[rowNum]["SECTOR"] = txtSectorBienInmueble.Text;
                dtBienInm.Rows[rowNum]["BARRIO"] = txtBarrioBienInmueble.Text;
                dtBienInm.Rows[rowNum]["HIPOTECADO"] = chkHipotecaBienInmueble.Checked ? 'S' : 'N';
                dtBienInm.Rows[rowNum]["PRENDADO"] = chkPrendadoBienInmueble.Checked ? 'S' : 'N';
                dtBienInm.Rows[rowNum]["OBSERVACIONES"] = txtObservacionesBienInmueble.Text;
                dtBienInm.Rows[rowNum]["DESCRIP_LUG_BIENES_INM"] = txtLugBienInmueble.Text;

                ViewState["BienesInmuebles"] = dtBienInm;
                grdBienesInmuebles.DataSource = dtBienInm;
                grdBienesInmuebles.DataBind();

                txtTipoBienInmueble.Text = "";
                txtNumPredioBienInmueble.Text = "";
                txtCallePrincipalBienInmueble.Text = "";
                txtSectorBienInmueble.Text = "";
                txtFechaAdquisicionBienInmueble.CalendarDate = System.DateTime.Today;
                txtFechaRegistraPropiedad.CalendarDate = System.DateTime.Today;
                txtValorBienInmueble.Text = "";
                txtCodLugBienInmueble.Text = "";
                txtLugBienInmueble.Text = "";
                txtCalleSecundariaBienInmueble.Text = "";
                txtNumCasaBienInmueble.Text = "";
                txtBarrioBienInmueble.Text = "";
                chkHipotecaBienInmueble.Checked = false;
                chkPrendadoBienInmueble.Checked = false;
                txtObservacionesBienInmueble.Text = "";

                lblBienesInmuebles.Text = "NEW";
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : MODIFICAR BIEN INMUEBLE!", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : MODIFICAR BIEN INMUEBLE!");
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

    protected void btnNuevoBienMueble_Click(object sender, EventArgs e)
    {
        txtTipoBienMueble.Text = "";
        txtPlacaBienMueble.Text = "";
        txtAnoFabBienMueble.Text = "";
        txtMarcaBienMueble.Text = "";
        txtValBienMueble.Text = "";
        chkPrendado.Checked = false;
        txtObservacionesBienMueble.Text = "";

        lblBienesMuebles.Text = "NEW";

        DataTable dtBienesMueb = (DataTable)ViewState["BienesMuebles"];
        grdBienesMuebles.DataSource = dtBienesMueb;
        grdBienesMuebles.DataBind();
    }

    protected void btnAgregarBienMueble_Click(object sender, EventArgs e)
    {
        if (lblBienesMuebles.Text == "NEW")
        {
            bool existe = false;
            if (txtValBienMueble.Text == "" || txtValBienMueble.Text == null) { txtValBienMueble.Text = "0"; }
            try
            {
                DataTable dtBienMueb = (DataTable)ViewState["BienesMuebles"];

                for (int i = 0; i < dtBienMueb.Rows.Count; i++)
                {
                    if (txtTipoBienMueble.Text.Equals(dtBienMueb.Rows[i]["TIPO_BIEN"].ToString()))
                    {
                        existe = true;
                        OKMessageBox1.ShowMessage("El Tipo De Bien: " + txtTipoBienMueble.Text + " ya existe, por favor ingrese un Tipo de Bien diferente!");
                        i = dtBienMueb.Rows.Count;
                    }
                    else { existe = false; }
                }

                if (!existe)
                {
                    dtBienMueb.Rows.Add(txtTipoBienMueble.Text,
                        txtPlacaBienMueble.Text,
                        txtAnoFabBienMueble.Text,
                        txtMarcaBienMueble.Text,
                        txtValBienMueble.Text,
                        chkPrendado.Checked ? 'S' : 'N',
                        txtObservacionesBienMueble.Text);
                    ViewState["BienesMuebles"] = dtBienMueb;
                    grdBienesMuebles.DataSource = dtBienMueb;
                    grdBienesMuebles.DataBind();
                }
                else
                {
                    txtTipoBienMueble.Text = "";
                    txtPlacaBienMueble.Text = "";
                    txtAnoFabBienMueble.Text = "";
                    txtMarcaBienMueble.Text = "";
                    txtValBienMueble.Text = "";
                    chkPrendado.Checked = false;
                    txtObservacionesBienMueble.Text = "";

                    lblBienesMuebles.Text = "NEW";
                }
            }
            catch (Exception ex)
            {


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR NUEVO BIEN MUEBLE!", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR NUEVO BIEN MUEBLE!");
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
            try
            {
                int rowNum = int.Parse(lblNumGridBienMueb.Text);
                DataTable dtBienMueb = (DataTable)ViewState["BienesMuebles"];

                dtBienMueb.Rows[rowNum]["TIPO_BIEN"] = txtTipoBienMueble.Text;
                dtBienMueb.Rows[rowNum]["NUMERO_PLACA"] = txtPlacaBienMueble.Text;
                dtBienMueb.Rows[rowNum]["ANIO_FABRICACION"] = txtAnoFabBienMueble.Text;
                dtBienMueb.Rows[rowNum]["MARCA"] = txtMarcaBienMueble.Text;
                dtBienMueb.Rows[rowNum]["VALOR_DEL_BIEN"] = txtValBienMueble.Text;
                dtBienMueb.Rows[rowNum]["PRENDADO"] = chkPrendado.Checked ? 'S' : 'N';
                dtBienMueb.Rows[rowNum]["OBSERVACIONES"] = txtObservacionesBienMueble.Text;

                ViewState["BienesMuebles"] = dtBienMueb;
                grdBienesMuebles.DataSource = dtBienMueb;
                grdBienesMuebles.DataBind();

                txtTipoBienMueble.Text = "";
                txtPlacaBienMueble.Text = "";
                txtAnoFabBienMueble.Text = "";
                txtMarcaBienMueble.Text = "";
                txtValBienMueble.Text = "";
                chkPrendado.Checked = false;
                txtObservacionesBienMueble.Text = "";

                lblBienesMuebles.Text = "NEW";
            }
            catch (Exception ex)
            {


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : MODIFICAR BIEN MUEBLE!", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : MODIFICAR BIEN MUEBLE!");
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

    protected void btnLugTieneEfectivo_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoLugaresPopup.aspx?codigo=hidCodLBE&nombre=hidNomLBE");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('BIENESEFECT')";
        ModalPopupExtender1.Show();
    }

    protected void btnNuevoBienEfectivo_Click(object sender, EventArgs e)
    {
        txtIDEfectivo.Text = "";
        txtCodLugarTieneEfectivo.Text = "";
        txtLugarTieneEfectivo.Text = "";
        txtInstitucionFinancieraEfectivo.Text = "";
        txtTipoEfectivo.Text = "";
        ddlTipoCuenta.SelectedValue = "Corriente";
        txtNumCuentaEfectivo.Text = "";
        txtFechaInversionEfectivo.CalendarDate = System.DateTime.Today;
        txtTotalEfectivo.Text = "";
        txtObservacionEfectivo.Text = "";

        lblBienesEfectivo.Text = "NEW";

        DataTable dtEfectivo = (DataTable)ViewState["Efectivo"];
        grdBienesEfectivo.DataSource = dtEfectivo;
        grdBienesEfectivo.DataBind();
    }

    protected void btnAgregarBienEfectivo_Click(object sender, EventArgs e)
    {
        if (lblBienesEfectivo.Text == "NEW")
        {
            bool existe = false;
            if (txtFechaInversionEfectivo.CalendarDate == null)
                txtFechaInversionEfectivo.CalendarDate = DateTime.Today;
            try
            {
                DataTable dtEfectivo = (DataTable)ViewState["Efectivo"];

                for (int i = 0; i < dtEfectivo.Rows.Count; i++)
                {
                    if (txtIDEfectivo.Text.Equals(dtEfectivo.Rows[i]["ID"].ToString()))
                    {
                        existe = true;
                        OKMessageBox1.ShowMessage("El ID: " + txtIDEfectivo.Text + " ya existe, por favor ingrese un ID diferente!");
                        i = dtEfectivo.Rows.Count;
                    }
                    else { existe = false; }
                }

                if (!existe)
                {
                    dtEfectivo.Rows.Add(txtCodLugarTieneEfectivo.Text,
                        txtInstitucionFinancieraEfectivo.Text,
                        txtTipoEfectivo.Text,
                        ddlTipoCuenta.SelectedValue,
                        txtNumCuentaEfectivo.Text,
                        txtFechaInversionEfectivo.CalendarDate,
                        txtTotalEfectivo.Text,
                        txtObservacionEfectivo.Text,
                        txtIDEfectivo.Text,
                        txtLugarTieneEfectivo.Text
                        );
                    ViewState["Efectivo"] = dtEfectivo;
                    grdBienesEfectivo.DataSource = dtEfectivo;
                    grdBienesEfectivo.DataBind();
                }
                else
                {
                    txtIDEfectivo.Text = "";
                    txtCodLugarTieneEfectivo.Text = "";
                    txtLugarTieneEfectivo.Text = "";
                    txtInstitucionFinancieraEfectivo.Text = "";
                    txtTipoEfectivo.Text = "";
                    ddlTipoCuenta.SelectedValue = "Corriente";
                    txtNumCuentaEfectivo.Text = "";
                    txtFechaInversionEfectivo.CalendarDate = System.DateTime.Today;
                    txtTotalEfectivo.Text = "";
                    txtObservacionEfectivo.Text = "";

                    lblBienesEfectivo.Text = "NEW";
                }
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR NUEVO EFECTIVO!", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR NUEVO EFECTIVO!");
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
            try
            {
                int rowNum = int.Parse(lblNumGridEfectivo.Text);
                DataTable dtEfectivo = (DataTable)ViewState["Efectivo"];

                dtEfectivo.Rows[rowNum]["LUGAR_TIENE_EFEC"] = txtCodLugarTieneEfectivo.Text;
                dtEfectivo.Rows[rowNum]["INST_FINANCIERA"] = txtInstitucionFinancieraEfectivo.Text;
                dtEfectivo.Rows[rowNum]["TIPO_EFECTIVO"] = txtTipoEfectivo.Text;
                dtEfectivo.Rows[rowNum]["TIPO_CUENTA"] = ddlTipoCuenta.SelectedValue;
                dtEfectivo.Rows[rowNum]["NUMERO_CUENTA"] = txtNumCuentaEfectivo.Text;
                dtEfectivo.Rows[rowNum]["FECHA_INVERSION"] = txtFechaInversionEfectivo.CalendarDate;
                dtEfectivo.Rows[rowNum]["TOTAL"] = txtTotalEfectivo.Text;
                dtEfectivo.Rows[rowNum]["OBSERVACIONES"] = txtObservacionEfectivo.Text;
                dtEfectivo.Rows[rowNum]["ID"] = txtIDEfectivo.Text;
                dtEfectivo.Rows[rowNum]["DESCRIP_LUGAR"] = txtLugarTieneEfectivo.Text;

                ViewState["Efectivo"] = dtEfectivo;
                grdBienesEfectivo.DataSource = dtEfectivo;
                grdBienesEfectivo.DataBind();

                txtIDEfectivo.Text = "";
                txtCodLugarTieneEfectivo.Text = "";
                txtLugarTieneEfectivo.Text = "";
                txtInstitucionFinancieraEfectivo.Text = "";
                txtTipoEfectivo.Text = "";
                ddlTipoCuenta.SelectedValue = "Corriente";
                txtNumCuentaEfectivo.Text = "";
                txtFechaInversionEfectivo.CalendarDate = System.DateTime.Today;
                txtTotalEfectivo.Text = "";
                txtObservacionEfectivo.Text = "";

                lblBienesEfectivo.Text = "NEW";
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : MODIFICAR EFECTIVO!", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : MODIFICAR EFECTIVO!");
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

    protected void btnLugarPasivo_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoLugaresPopup.aspx?codigo=hidCodLPAS&nombre=hidNomLPAS");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('PASIVOS')";
        ModalPopupExtender1.Show();
    }

    protected void btnNuevoPasivo_Click(object sender, EventArgs e)
    {
        txtIDPasivos.Text = "";
        txtTipoPasivo.Text = "";
        txtCodLugPasivo.Text = "";
        txtLugPasivo.Text = "";
        txtInstitucionFinancieraAcreedoraPasivos.Text = "";
        txtTotalPasivo.Text = "";
        txtObservacionPasivos.Text = "";

        lblPasivos.Text = "NEW";

        DataTable dtPasivo = (DataTable)ViewState["Pasivo"];
        grdPasivos.DataSource = dtPasivo;
        grdPasivos.DataBind();
    }

    protected void btnAgregarPasivo_Click(object sender, EventArgs e)
    {
        if (lblPasivos.Text == "NEW")
        {
            bool existe = false;
            try
            {
                DataTable dtPasivo = (DataTable)ViewState["Pasivo"];

                for (int i = 0; i < dtPasivo.Rows.Count; i++)
                {
                    if (txtIDPasivos.Text.Equals(dtPasivo.Rows[i]["ID"].ToString()))
                    {
                        existe = true;
                        OKMessageBox1.ShowMessage("El ID: " + txtIDPasivos.Text + " ya existe, por favor ingrese un ID diferente!");
                        i = dtPasivo.Rows.Count;
                    }
                    else { existe = false; }
                }

                if (!existe)
                {
                    dtPasivo.Rows.Add(txtTipoPasivo.Text,
                        txtCodLugPasivo.Text,
                        txtInstitucionFinancieraAcreedoraPasivos.Text,
                        txtTotalPasivo.Text,
                        txtObservacionPasivos.Text,
                        txtIDPasivos.Text,
                        txtLugPasivo.Text
                        );
                    ViewState["Pasivo"] = dtPasivo;
                    grdPasivos.DataSource = dtPasivo;
                    grdPasivos.DataBind();
                }
                else
                {
                    txtIDPasivos.Text = "";
                    txtTipoPasivo.Text = "";
                    txtCodLugPasivo.Text = "";
                    txtLugPasivo.Text = "";
                    txtInstitucionFinancieraAcreedoraPasivos.Text = "";
                    txtTotalPasivo.Text = "";
                    txtObservacionPasivos.Text = "";

                    lblPasivos.Text = "NEW";
                }
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR NUEVO PASIVO!", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR NUEVO PASIVO!");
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
            try
            {
                int rowNum = int.Parse(lblNumGridPasivo.Text);
                DataTable dtPasivo = (DataTable)ViewState["Pasivo"];

                dtPasivo.Rows[rowNum]["TIPO_PASIVO"] = txtTipoPasivo.Text;
                dtPasivo.Rows[rowNum]["LUGAR_TIENE_PASIVO"] = txtCodLugPasivo.Text;
                dtPasivo.Rows[rowNum]["INST_MANT_PASIVO"] = txtInstitucionFinancieraAcreedoraPasivos.Text;
                dtPasivo.Rows[rowNum]["TOTAL"] = txtTotalPasivo.Text;
                dtPasivo.Rows[rowNum]["OBSERVACIONES"] = txtObservacionPasivos.Text;
                dtPasivo.Rows[rowNum]["ID"] = txtIDPasivos.Text;
                dtPasivo.Rows[rowNum]["DESC_LUGAR_PASIVO"] = txtLugPasivo.Text;

                ViewState["Pasivo"] = dtPasivo;
                grdPasivos.DataSource = dtPasivo;
                grdPasivos.DataBind();

                txtIDPasivos.Text = "";
                txtTipoPasivo.Text = "";
                txtCodLugPasivo.Text = "";
                txtLugPasivo.Text = "";
                txtInstitucionFinancieraAcreedoraPasivos.Text = "";
                txtTotalPasivo.Text = "";
                txtObservacionPasivos.Text = "";

                lblPasivos.Text = "NEW";
            }
            catch (Exception ex)
            {


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : MODIFICAR PASIVO!", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : MODIFICAR PASIVO!");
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

    protected void btnNuevoTarjetaCredito_Click(object sender, EventArgs e)
    {
        txtIDTarCred.Text = "";
        txtInstFinanTarjetasCredito.Text = "";
        txtNombreTarjetasCredito.Text = "";
        txtFechaExpedicionTarjetasCredito.CalendarDate = System.DateTime.Today;
        txtFechaVencimientoTarjetasCredito.CalendarDate = System.DateTime.Today;
        txtNumTarjetasCredito.Text = "";
        txtCupoOtorgadoTarjetasCredito.Text = "";
        txtObservacionesTarjetasCredito.Text = "";

        lblTarCred.Text = "NEW";

        DataTable dtTarCred = (DataTable)ViewState["TarjetasCredito"];
        grdTarjetasCredito.DataSource = dtTarCred;
        grdTarjetasCredito.DataBind();
    }

    protected void btnAgregarTarjetaCredito_Click(object sender, EventArgs e)
    {
        if (lblTarCred.Text == "NEW")
        {
            bool existe = false;
            if (txtFechaExpedicionTarjetasCredito.CalendarDate == null) { txtFechaExpedicionTarjetasCredito.CalendarDate = DateTime.Today; }

            if (txtFechaVencimientoTarjetasCredito.CalendarDate == null) { txtFechaVencimientoTarjetasCredito.CalendarDate = DateTime.Today; }

            if (txtCupoOtorgadoTarjetasCredito.Text == "" || txtCupoOtorgadoTarjetasCredito.Text == null) { txtCupoOtorgadoTarjetasCredito.Text = "1"; }

            try
            {
                DataTable dtTarCred = (DataTable)ViewState["TarjetasCredito"];

                for (int i = 0; i < dtTarCred.Rows.Count; i++)
                {
                    if (txtIDTarCred.Text.Equals(dtTarCred.Rows[i]["ID"].ToString()))
                    {
                        existe = true;
                        OKMessageBox1.ShowMessage("El ID: " + txtIDTarCred.Text + " ya existe, por favor ingrese un ID diferente!");
                        i = dtTarCred.Rows.Count;
                    }
                    else { existe = false; }
                }

                if (!existe)
                {
                    dtTarCred.Rows.Add(txtInstFinanTarjetasCredito.Text,
                        txtNombreTarjetasCredito.Text,
                        txtNumTarjetasCredito.Text,
                        txtFechaExpedicionTarjetasCredito.CalendarDate,
                        txtFechaVencimientoTarjetasCredito.CalendarDate,
                        txtCupoOtorgadoTarjetasCredito.Text,
                        txtObservacionesTarjetasCredito.Text,
                        txtIDTarCred.Text);
                    ViewState["TarjetasCredito"] = dtTarCred;
                    grdTarjetasCredito.DataSource = dtTarCred;
                    grdTarjetasCredito.DataBind();
                }
                else
                {
                    txtIDTarCred.Text = "";
                    txtInstFinanTarjetasCredito.Text = "";
                    txtNombreTarjetasCredito.Text = "";
                    txtFechaExpedicionTarjetasCredito.CalendarDate = System.DateTime.Today;
                    txtFechaVencimientoTarjetasCredito.CalendarDate = System.DateTime.Today;
                    txtNumTarjetasCredito.Text = "";
                    txtCupoOtorgadoTarjetasCredito.Text = "";
                    txtObservacionesTarjetasCredito.Text = "";

                    lblTarCred.Text = "NEW";
                }
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR NUEVA TARJETA DE CREDITO!", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR NUEVA TARJETA DE CREDITO!");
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
            try
            {
                int rowNum = int.Parse(lblNumGridTarCred.Text);
                DataTable dtTarCred = (DataTable)ViewState["TarjetasCredito"];

                dtTarCred.Rows[rowNum]["ID"] = txtIDTarCred.Text;
                dtTarCred.Rows[rowNum]["INSTITUCION_FINAN"] = txtInstFinanTarjetasCredito.Text;
                dtTarCred.Rows[rowNum]["NOMBRE_TARJETA"] = txtNombreTarjetasCredito.Text;
                dtTarCred.Rows[rowNum]["NUMERO_TARJETA"] = txtNumTarjetasCredito.Text;
                dtTarCred.Rows[rowNum]["FECHA_EXPEDICION"] = txtFechaExpedicionTarjetasCredito.CalendarDate;
                dtTarCred.Rows[rowNum]["FECHA_VENCIMIENTO"] = txtFechaVencimientoTarjetasCredito.CalendarDate;
                dtTarCred.Rows[rowNum]["CUPO_OTORGADO"] = txtCupoOtorgadoTarjetasCredito.Text;
                dtTarCred.Rows[rowNum]["OBSERVACIONES"] = txtObservacionesTarjetasCredito.Text;

                ViewState["TarjetasCredito"] = dtTarCred;
                grdTarjetasCredito.DataSource = dtTarCred;
                grdTarjetasCredito.DataBind();

                txtIDTarCred.Text = "";
                txtInstFinanTarjetasCredito.Text = "";
                txtNombreTarjetasCredito.Text = "";
                txtFechaExpedicionTarjetasCredito.CalendarDate = System.DateTime.Today;
                txtFechaVencimientoTarjetasCredito.CalendarDate = System.DateTime.Today;
                txtNumTarjetasCredito.Text = "";
                txtCupoOtorgadoTarjetasCredito.Text = "";
                txtObservacionesTarjetasCredito.Text = "";

                lblTarCred.Text = "NEW";
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : MODIFICAR TARJETA DE CREDITO!", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : MODIFICAR TARJETA DE CREDITO!");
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

    protected void btnGuardarImg_Click(object sender, EventArgs e)
    {
        lblSolicitud.Text = null;
        lblSolicitud.Text = "GRABAR";
        GuardarImagenes();
    }

    protected void btnGurdarFPRub_Click(object sender, EventArgs e)
    {
        lblSolicitudFP.Text = null;
        lblSolicitudFP.Text = "GRABAR";
        string PV_Error;
        try
        {
            if ((new clsNomina((objGeneral)Session["servidor"])).GuardarRubrosEspeciales(((objUsario)Session["usuarios"]).SCodigoEmp, txtCodEmp.Text,
                                                                                          txtCodRubro.Text, ddlTipoPagoFPR.SelectedValue, txtFormulaFP.Text, lblSolicitudFP.Text,
                                                                                          out sMensaje, out PV_Error, out sError))
            {
                if (PV_Error.Length == 0)
                {
                    btnBuscaRubDTS.Enabled = true;
                    OKMessageBox1.ShowMessage(sMensaje);
                    CargarCampos();

                    txtCodRubro.Text = null;
                    ddlTipoPagoFPR.SelectedIndex = 0;
                    txtFormulaFP.Text = null;
                    txtDescripcionRubro.Text = null;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR RUBROS ESPECIALES", PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR RUBROS ESPECIALES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR RUBROS ESPECIALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR RUBROS ESPECIALES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR RUBROS ESPECIALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR RUBROS ESPECIALES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlSucursalLabora_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoSucursalLabora.Text = ddlSucursalLabora.SelectedValue;
    }

    protected void ddlJefeInmediato_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoJefeInmediato.Text = ddlJefeInmediato.SelectedValue;
    }

    protected void lnkVerHistorial_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtCodEmp.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del empleado.");
                return;
            }

            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).HistorialEntradaSalida(txtCodEmp.Text, out sError);
            if (sError.Length == 0)
            {
                grdHistorial.DataSource = ds.Tables[0];
                grdHistorial.DataBind();

                ModalPopupExtender12.Show();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : HISTORIAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : HISTORIAL");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : HISTORIAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : HISTORIAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void lnkVerHistorialCargos_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtCodEmp.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del empleado.");
                return;
            }

            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).HistorialCargos(txtCodEmp.Text, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                   ((objUsario)Session["usuarios"]).SCodigoUser, out sPVError, out sError);
            if (sError.Length == 0)
            {
                grdHistorialCargos.DataSource = ds.Tables[0];
                grdHistorialCargos.DataBind();

                ModalPopupExtender4.Show();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : HISTORIAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : HISTORIAL");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : HISTORIAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : HISTORIAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void lnkVerHistorialEncargos_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtCodEmp.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del empleado.");
                return;
            }

            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).HistorialEncargos(txtCodEmp.Text, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                   ((objUsario)Session["usuarios"]).SCodigoUser, out sPVError, out sError);
            if (sError.Length == 0)
            {
                grdHistorialEncargos.DataSource = ds.Tables[0];
                grdHistorialEncargos.DataBind();

                ModalPopupExtender5.Show();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : HISTORIAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : HISTORIAL");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : HISTORIAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : HISTORIAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void lnkVerHistorialClimaLaboral_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtCodEmp.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del empleado.");
                return;
            }

            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).HistorialClimaLaboral(txtCodEmp.Text, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                   ((objUsario)Session["usuarios"]).SCodigoUser, out sPVError, out sError);
            if (sError.Length == 0)
            {
                grdHistorialClimaLaboral.DataSource = ds.Tables[0];
                grdHistorialClimaLaboral.DataBind();

                ModalPopupExtender6.Show();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : HISTORIAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : HISTORIAL");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : HISTORIAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : HISTORIAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void lnkVerHistorialDesempeno_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtCodEmp.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del empleado.");
                return;
            }

            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).HistorialDesempeno(txtCodEmp.Text, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                   ((objUsario)Session["usuarios"]).SCodigoUser, out sPVError, out sError);
            if (sError.Length == 0)
            {
                grdHistorialDesempeno.DataSource = ds.Tables[0];
                grdHistorialDesempeno.DataBind();

                ModalPopupExtender7.Show();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : HISTORIAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : HISTORIAL");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : HISTORIAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : HISTORIAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void VerHistorialVacaciones()
    {
        try
        {
            if (txtCodEmp.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del empleado.");
                return;
            }

            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).HistorialVacaciones(txtCodEmp.Text, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                   ((objUsario)Session["usuarios"]).SCodigoUser, out sPVError, out sError);
            if (sError.Length == 0)
            {
                grdVacaciones.DataSource = ds.Tables[1];
                grdVacaciones.DataBind();
                txtDiasDisponibles.Text = ds.Tables[0].Rows[0]["total_dias_disponibles"].ToString();
                txtNumHorasDisponibles.Text = ds.Tables[0].Rows[0]["horas_disponobles"].ToString();
                txtNumDiasGozados.Text = ds.Tables[0].Rows[0]["total_dias_utilizados"].ToString();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : HISTORIAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : HISTORIAL");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : HISTORIAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : HISTORIAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void VerHistorialAmonestaciones()
    {
        try
        {
            if (txtCodEmp.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del empleado.");
                return;
            }

            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).HistorialAmonestaciones(txtCodEmp.Text, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                   ((objUsario)Session["usuarios"]).SCodigoUser, out sPVError, out sError);
            if (sError.Length == 0)
            {
                grdHistorialAmonestacion.DataSource = ds.Tables[0];
                grdHistorialAmonestacion.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : HISTORIAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : HISTORIAL");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : HISTORIAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : HISTORIAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void chkHabEspeciales_CheckedChanged(object sender, EventArgs e)
    {
        if (chkHabEspeciales.Checked == true)
        {
            divNumeroCarnet.Visible = true;

            if (!chkSustituto.Checked && !chkDiscapacidad.Checked)
            {
                chkDiscapacidad.Checked = true;
                chkDiscapacidad_CheckedChanged(null, null);
            }
        }
        else
        {
            divNumeroCarnet.Visible = false;

            chkDiscapacidad.Checked = false;
            chkDiscapacidad_CheckedChanged(null, null);

            chkSustituto.Checked = false;
            chkSustituto_CheckedChanged(null, null);

        }

    }

    protected void chkSustituto_CheckedChanged(object sender, EventArgs e)
    {

        if (chkSustituto.Checked == true)
        {
            chkDiscapacidad.Checked = false;
            chkDiscapacidad_CheckedChanged(null, null);
            divIDSustituto.Visible = true;
            divNombreSustituto.Visible = true;
            divTipoDiscapacidad.Visible = true;
            divPorcentajeDiscapacidad.Visible = true;
            if (!chkHabEspeciales.Checked)
            {
                chkHabEspeciales.Checked = true;
                chkHabEspeciales_CheckedChanged(null, null);
            }
        }
        else
        {
            divTipoDiscapacidad.Visible = false;
            divPorcentajeDiscapacidad.Visible = false;
            divIDSustituto.Visible = false;
            divNombreSustituto.Visible = false;
        }
    }

    protected void chkDiscapacidad_CheckedChanged(object sender, EventArgs e)
    {

        if (chkDiscapacidad.Checked == true)
        {
            chkSustituto.Checked = false;
            chkSustituto_CheckedChanged(null, null);
            divTipoDiscapacidad.Visible = true;
            divPorcentajeDiscapacidad.Visible = true;
            if (!chkHabEspeciales.Checked)
            {
                chkHabEspeciales.Checked = true;
                chkHabEspeciales_CheckedChanged(null, null);
            }
        }
        else
        {
            divTipoDiscapacidad.Visible = false;
            divPorcentajeDiscapacidad.Visible = false;
            divIDSustituto.Visible = false;
            divNombreSustituto.Visible = false;
        }
    }

    protected void btnDocumentos_Click(object sender, EventArgs e)
    {
        string sActiva = "A", sElimina = "S";

        if (txtCodSocio.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el código del socio. Verifique la información.");
            return;
        }

        if (txtCodEmpNuevo.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el código del empleado. Verifique la información.");
            return;
        }

        IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + txtCodSocio.Text + "&NUMERO_OPERACION=" + txtCodEmpNuevo.Text + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + txtCodEmpNuevo.Text + "&ELIMINA=" + sElimina;
        ModalPopupExtender_DOCUFIN.Show();
    }

    protected void btnImprimirHojaVida_Click(object sender, EventArgs e)
    {
        try
        {
            clsTexto t = new clsTexto();
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\HojaVida" + sIP + "_" + ((objUsario)Session["usuarios"]).SCodigoUser + ".pdf";

            DataSet ds, dsdatos;

            try
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                ds = ((new clsInformacion(objGen)).CargarDatosSql("select * from sifv_empresas", out sError));
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : INFORMACIÓN DE LA EMPRESA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : INFORMACIÓN DE LA EMPRESA");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFORMACIÓN DE LA EMPRESA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACIÓN DE LA EMPRESA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string pdfpath = Server.MapPath("PDFs");

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Juan Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

            Doc.SetMargins(20.0f, 20.0f, 20.0f, 20f);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));

            Doc.Open();

            PdfContentByte cb = writer.DirectContent;

            string sNumeroIdentificacion;
            int aux1 = 0;

            //*****************DATOS DE LA EMPRESA**********************
            try
            {
                Font TituloNomEmpresa = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
                Font Subtitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                PdfPTable tcab = new PdfPTable(2);
                tcab.WidthPercentage = 100;
                tcab.TotalWidth = page.Width - 120;
                //tcab.LockedWidth = true;
                tcab.HorizontalAlignment = 0;
                float[] widthstcab = new float[] { .3f, .3f };
                tcab.SetWidths(widthstcab);
                tcab.SpacingBefore = 10f;


                PdfPCell celd = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp, TituloNomEmpresa));
                celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd.HorizontalAlignment = Element.ALIGN_CENTER;
                celd.Colspan = 2;
                tcab.AddCell(celd);

                PdfPCell celdROL = new PdfPCell(new Phrase("HOJA DE VIDA", Subtitulo));
                celdROL.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdROL.HorizontalAlignment = Element.ALIGN_CENTER;
                celdROL.Colspan = 2;
                tcab.AddCell(celdROL);
                //-----------------------------------------

                PdfPCell celd2 = new PdfPCell(new Phrase("FECHA: " + System.DateTime.Now.ToShortDateString(), letravalor));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_RIGHT;
                celd2.Colspan = 2;
                tcab.AddCell(celd2);

                Doc.Add(tcab);
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS ENCABEZADO ROL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS ENCABEZADO ROL");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //*********************FIN DATOS DEL LA EMPRESA***********************************


            //*********************DATOS CABECERA DEL ROL********************
            try
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                Font TituloCabecera = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
                Font SubtitulosProv = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
                Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font letDatos = FontFactory.GetFont(FontFactory.TIMES, 09, Font.NORMAL);

                PdfPTable tCabComp = new PdfPTable(4);
                tCabComp.WidthPercentage = 100;
                tCabComp.TotalWidth = page.Width - 120;
                //tCabComp.LockedWidth = true;
                tCabComp.HorizontalAlignment = 0;
                float[] widthstcabComp = new float[] { .2f, .2f, .2f, .3f };
                tCabComp.SetWidths(widthstcabComp);
                tCabComp.SpacingBefore = 10f;

                PdfPCell celd2Cab = new PdfPCell(new Phrase("Nombres y Apellidos ", Subtitulos));
                celd2Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabComp.AddCell(celd2Cab);

                PdfPCell celd3Cab = new PdfPCell(new Phrase(": " + txtNomEmp.Text + " " + txtApePatEmp.Text + " " + txtApMatEmp.Text, letDatos));
                celd3Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                celd3Cab.Colspan = 3;
                tCabComp.AddCell(celd3Cab);

                PdfPCell celd4Cab = new PdfPCell(new Phrase("Cédula ", Subtitulos));
                celd4Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabComp.AddCell(celd4Cab);

                PdfPCell celd5Cab = new PdfPCell(new Phrase(": " + txtIdEmp.Text, letDatos));
                celd5Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                celd5Cab.Colspan = 3;
                tCabComp.AddCell(celd5Cab);

                //----------------------------------------------

                PdfPCell celd6Cab = new PdfPCell(new Phrase("Dirección", Subtitulos));
                celd6Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd6Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabComp.AddCell(celd6Cab);

                PdfPCell celd7Cab = new PdfPCell(new Phrase(": " + txtCallePrincipalEmp.Text + " " + txtNumCasaEmp.Text + " " + txtCalleSecEmp.Text, letDatos));
                celd7Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                celd7Cab.Colspan = 3;
                tCabComp.AddCell(celd7Cab);

                PdfPCell celd8Cab = new PdfPCell(new Phrase("Teléfonos", Subtitulos));
                celd8Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabComp.AddCell(celd8Cab);

                PdfPCell celd9Cab = new PdfPCell(new Phrase(": " + txtTlfConv.Text + "        Celular : " + txtCel1.Text, letDatos));
                celd9Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                celd9Cab.Colspan = 3;
                tCabComp.AddCell(celd9Cab);

                Doc.Add(tCabComp);


                PdfPTable tEstuBas = new PdfPTable(5);
                tEstuBas.WidthPercentage = 100;
                tEstuBas.TotalWidth = page.Width - 120;
                //tCabComp.LockedWidth = true;
                tEstuBas.HorizontalAlignment = 0;
                float[] widthstEstuBas = new float[] { .1f, .2f, .2f, .2f, .2f };
                tEstuBas.SetWidths(widthstEstuBas);


                PdfPCell celd10Cab = new PdfPCell(new Phrase("Estudios Básicos: ", Subtitulos));
                celd10Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd10Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                celd10Cab.Colspan = 5;
                tEstuBas.AddCell(celd10Cab);

                PdfPCell celd11Cab = new PdfPCell(new Phrase(" ", Subtitulos));
                celd11Cab.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd11Cab.HorizontalAlignment = Element.ALIGN_CENTER;
                tEstuBas.AddCell(celd11Cab);

                PdfPCell celd12Cab = new PdfPCell(new Phrase("Institución", Subtitulos));
                celd12Cab.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd12Cab.HorizontalAlignment = Element.ALIGN_CENTER;
                tEstuBas.AddCell(celd12Cab);

                PdfPCell celd13Cab = new PdfPCell(new Phrase("Fecha Inicio", Subtitulos));
                celd13Cab.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd13Cab.HorizontalAlignment = Element.ALIGN_CENTER;
                tEstuBas.AddCell(celd13Cab);

                PdfPCell celd14Cab = new PdfPCell(new Phrase("Fecha Fin", Subtitulos));
                celd14Cab.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd14Cab.HorizontalAlignment = Element.ALIGN_CENTER;
                tEstuBas.AddCell(celd14Cab);

                PdfPCell celd15Cab = new PdfPCell(new Phrase("Titulo", Subtitulos));
                celd15Cab.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd15Cab.HorizontalAlignment = Element.ALIGN_CENTER;
                tEstuBas.AddCell(celd15Cab);

                PdfPCell celd16Cab = new PdfPCell(new Phrase("PRIMARIA", letDatos));
                celd16Cab.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd16Cab.HorizontalAlignment = Element.ALIGN_CENTER;
                tEstuBas.AddCell(celd16Cab);

                PdfPCell celd17Cab = new PdfPCell(new Phrase(txtNombrePrimaria.Text, letDatos));
                celd17Cab.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd17Cab.HorizontalAlignment = Element.ALIGN_CENTER;
                tEstuBas.AddCell(celd17Cab);

                PdfPCell celd18Cab = new PdfPCell(new Phrase(txtFecIniPrimaria.CalendarDateString, letDatos));
                celd18Cab.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd18Cab.HorizontalAlignment = Element.ALIGN_CENTER;
                tEstuBas.AddCell(celd18Cab);

                PdfPCell celd19Cab = new PdfPCell(new Phrase(txtFecFinPrimaria.CalendarDateString, letDatos));
                celd19Cab.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd19Cab.HorizontalAlignment = Element.ALIGN_CENTER;
                tEstuBas.AddCell(celd19Cab);

                PdfPCell celd20Cab = new PdfPCell(new Phrase(" ", letDatos));
                celd20Cab.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd20Cab.HorizontalAlignment = Element.ALIGN_CENTER;
                tEstuBas.AddCell(celd20Cab);

                PdfPCell celd21Cab = new PdfPCell(new Phrase("SECUNDARIA", letDatos));
                celd21Cab.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd21Cab.HorizontalAlignment = Element.ALIGN_CENTER;
                tEstuBas.AddCell(celd21Cab);

                PdfPCell celd23Cab = new PdfPCell(new Phrase(txtNombreSecundaria.Text, letDatos));
                celd23Cab.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd23Cab.HorizontalAlignment = Element.ALIGN_CENTER;
                tEstuBas.AddCell(celd23Cab);

                PdfPCell celd24Cab = new PdfPCell(new Phrase(txtFecIniSecundaria.CalendarDateString, letDatos));
                celd24Cab.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd24Cab.HorizontalAlignment = Element.ALIGN_CENTER;
                tEstuBas.AddCell(celd24Cab);

                PdfPCell celd25Cab = new PdfPCell(new Phrase(txtFecFinSecundaria.CalendarDateString, letDatos));
                celd25Cab.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd25Cab.HorizontalAlignment = Element.ALIGN_CENTER;
                tEstuBas.AddCell(celd25Cab);

                PdfPCell celd26Cab = new PdfPCell(new Phrase(txtTituloSecundaria.Text, letDatos));
                celd26Cab.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd26Cab.HorizontalAlignment = Element.ALIGN_CENTER;
                tEstuBas.AddCell(celd26Cab);

                Doc.Add(tEstuBas);

                PdfPTable tCabComp2 = new PdfPTable(4);
                tCabComp2.WidthPercentage = 100;
                tCabComp2.TotalWidth = page.Width - 120;
                //tCabComp.LockedWidth = true;
                tCabComp2.HorizontalAlignment = 0;
                float[] widthstcabComp2 = new float[] { .3f, .1f, .1f, .4f };
                tCabComp2.SetWidths(widthstcabComp2);

                PdfPCell cel1 = new PdfPCell(new Phrase("Estudios Suplementarios :", Subtitulos));
                cel1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cel1.HorizontalAlignment = Element.ALIGN_LEFT;
                cel1.Colspan = 4;
                tCabComp2.AddCell(cel1);

                DataSet ds4 = (new clsNomina(objGen)).ListarEstudiosSuperiores_Adicionales("Sup", txtCodEmp.Text, objUse.SCodigoEmp, out sError);

                if (ds4.Tables[0].Rows.Count > 0)
                {
                    PdfPCell cel2 = new PdfPCell(new Phrase("Institución", Subtitulos));
                    cel2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel2.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp2.AddCell(cel2);
                    PdfPCell cel3 = new PdfPCell(new Phrase("Fecha Inicio", Subtitulos));
                    cel3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel3.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp2.AddCell(cel3);
                    PdfPCell cel4 = new PdfPCell(new Phrase("Fecha Fin", Subtitulos));
                    cel4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel4.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp2.AddCell(cel4);
                    PdfPCell cel5 = new PdfPCell(new Phrase("Título", Subtitulos));
                    cel5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel5.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp2.AddCell(cel5);

                    for (int i = 0; i < ds4.Tables[0].Rows.Count; i++)
                    {

                        PdfPCell celDetCert = new PdfPCell(new Phrase(ds4.Tables[0].Rows[i]["INSTITUCION"].ToString(), letDatos));
                        celDetCert.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celDetCert.HorizontalAlignment = Element.ALIGN_LEFT;
                        tCabComp2.AddCell(celDetCert);

                        PdfPCell celDetCertCta = new PdfPCell(new Phrase(Convert.ToDateTime(ds4.Tables[0].Rows[i]["FECHA_INI"].ToString()).ToString("dd/MM/yyyy"), letDatos));
                        celDetCertCta.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celDetCertCta.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabComp2.AddCell(celDetCertCta);

                        PdfPCell celDetCert1 = new PdfPCell(new Phrase(Convert.ToDateTime(ds4.Tables[0].Rows[i]["FECHA_FIN"].ToString()).ToString("dd/MM/yyyy"), letDatos));
                        celDetCert1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celDetCert1.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabComp2.AddCell(celDetCert1);

                        PdfPCell celDetCert2 = new PdfPCell(new Phrase(ds4.Tables[0].Rows[i]["TITULO"].ToString(), letDatos));
                        celDetCert2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celDetCert2.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabComp2.AddCell(celDetCert2);
                    }
                    Doc.Add(tCabComp2);
                }
                else
                {
                    PdfPCell cel2 = new PdfPCell(new Phrase("Institución", Subtitulos));
                    cel2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel2.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp2.AddCell(cel2);
                    PdfPCell cel3 = new PdfPCell(new Phrase("Fecha Inicio", Subtitulos));
                    cel3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel3.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp2.AddCell(cel3);
                    PdfPCell cel4 = new PdfPCell(new Phrase("Fecha Fin", Subtitulos));
                    cel4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel4.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp2.AddCell(cel4);
                    PdfPCell cel5 = new PdfPCell(new Phrase("Título", Subtitulos));
                    cel5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel5.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp2.AddCell(cel5);

                    PdfPCell celDetCert = new PdfPCell(new Phrase(" ", letDatos));
                    celDetCert.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celDetCert.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCabComp2.AddCell(celDetCert);

                    PdfPCell celDetCertCta = new PdfPCell(new Phrase(" ", letDatos));
                    celDetCertCta.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celDetCertCta.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp2.AddCell(celDetCertCta);

                    PdfPCell celDetCert1 = new PdfPCell(new Phrase(" ", letDatos));
                    celDetCert1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celDetCert1.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp2.AddCell(celDetCert1);

                    PdfPCell celDetCert2 = new PdfPCell(new Phrase(" ", letDatos));
                    celDetCert2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celDetCert2.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp2.AddCell(celDetCert2);
                    Doc.Add(tCabComp2);
                }

                PdfPTable tCabComp3 = new PdfPTable(4);
                tCabComp3.WidthPercentage = 100;
                tCabComp3.TotalWidth = page.Width - 120;
                //tCabComp.LockedWidth = true;
                tCabComp3.HorizontalAlignment = 0;
                float[] widthstcabComp3 = new float[] { .3f, .1f, .1f, .4f };
                tCabComp3.SetWidths(widthstcabComp3);

                PdfPCell cel6 = new PdfPCell(new Phrase("Estudios Adicionales :", Subtitulos));
                cel6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cel6.HorizontalAlignment = Element.ALIGN_LEFT;
                cel6.Colspan = 4;
                tCabComp3.AddCell(cel6);

                DataSet ds5 = (new clsNomina(objGen)).ListarEstudiosSuperiores_Adicionales("Adi", txtCodEmp.Text, objUse.SCodigoEmp, out sError);

                if (ds5.Tables[0].Rows.Count > 0)
                {
                    PdfPCell cel7 = new PdfPCell(new Phrase("Institución", Subtitulos));
                    cel7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel7.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp3.AddCell(cel7);
                    PdfPCell cel8 = new PdfPCell(new Phrase("Fecha Inicio", Subtitulos));
                    cel8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel8.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp3.AddCell(cel8);
                    PdfPCell cel9 = new PdfPCell(new Phrase("Fecha Fin", Subtitulos));
                    cel9.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel9.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp3.AddCell(cel9);
                    PdfPCell cel10 = new PdfPCell(new Phrase("Título", Subtitulos));
                    cel10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel10.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp3.AddCell(cel10);

                    for (int i = 0; i < ds5.Tables[0].Rows.Count; i++)
                    {

                        PdfPCell cel11 = new PdfPCell(new Phrase(ds5.Tables[0].Rows[i]["INSTITUCION"].ToString(), letDatos));
                        cel11.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cel11.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabComp3.AddCell(cel11);

                        PdfPCell cel12 = new PdfPCell(new Phrase(Convert.ToDateTime(ds5.Tables[0].Rows[i]["FECHA_INI"].ToString()).ToString("dd/mm/yyyy"), letDatos));
                        cel12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cel12.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabComp3.AddCell(cel12);

                        PdfPCell cel13 = new PdfPCell(new Phrase(Convert.ToDateTime(ds5.Tables[0].Rows[i]["FECHA_FIN"].ToString()).ToString("dd/mm/yyyy"), letDatos));
                        cel13.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cel13.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabComp3.AddCell(cel13);

                        PdfPCell cel14 = new PdfPCell(new Phrase(ds5.Tables[0].Rows[i]["TITULO"].ToString(), letDatos));
                        cel14.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cel14.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabComp3.AddCell(cel14);
                    }
                    Doc.Add(tCabComp3);
                }
                else
                {
                    PdfPCell cel7 = new PdfPCell(new Phrase("Institución", Subtitulos));
                    cel7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel7.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp3.AddCell(cel7);
                    PdfPCell cel8 = new PdfPCell(new Phrase("Fecha Inicio", Subtitulos));
                    cel8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel8.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp3.AddCell(cel8);
                    PdfPCell cel9 = new PdfPCell(new Phrase("Fecha Fin", Subtitulos));
                    cel9.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel9.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp3.AddCell(cel9);
                    PdfPCell cel10 = new PdfPCell(new Phrase("Título", Subtitulos));
                    cel10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel10.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp3.AddCell(cel10);

                    PdfPCell cel11 = new PdfPCell(new Phrase(" ", letDatos));
                    cel11.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel11.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp3.AddCell(cel11);

                    PdfPCell cel12 = new PdfPCell(new Phrase(" ", letDatos));
                    cel12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel12.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp3.AddCell(cel12);

                    PdfPCell cel13 = new PdfPCell(new Phrase(" ", letDatos));
                    cel13.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel13.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp3.AddCell(cel13);

                    PdfPCell cel14 = new PdfPCell(new Phrase(" ", letDatos));
                    cel14.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel14.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp3.AddCell(cel14);

                    Doc.Add(tCabComp3);
                }


                PdfPTable tCabComp4a = new PdfPTable(6);
                tCabComp4a.WidthPercentage = 100;
                tCabComp4a.TotalWidth = page.Width - 120;
                //tCabComp.LockedWidth = true;
                tCabComp4a.HorizontalAlignment = 0;
                float[] widthstcabComp4a = new float[] { .2f, .2f, .2f, .1f, .1f, .3f };
                tCabComp4a.SetWidths(widthstcabComp4a);

                PdfPCell cel15 = new PdfPCell(new Phrase("Historial Laboral:", Subtitulos));
                cel15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cel15.HorizontalAlignment = Element.ALIGN_LEFT;
                cel15.Colspan = 6;
                tCabComp4a.AddCell(cel15);

                DataSet dshp = (new clsNomina(objGen)).ListarHistorialLaboral(txtCodEmp.Text, objUse.SCodigoEmp, out sError);

                if (dshp.Tables[0].Rows.Count > 0)
                {
                    PdfPCell cel16a = new PdfPCell(new Phrase("Empresa", Subtitulos));
                    cel16a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel16a.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4a.AddCell(cel16a);

                    PdfPCell cel17a = new PdfPCell(new Phrase("Dirección", Subtitulos));
                    cel17a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel17a.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4a.AddCell(cel17a);

                    PdfPCell cel18a = new PdfPCell(new Phrase("Teléfono", Subtitulos));
                    cel18a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel18a.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4a.AddCell(cel18a);

                    PdfPCell cel19a = new PdfPCell(new Phrase("Fecha Ingreso", Subtitulos));
                    cel19a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel19a.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4a.AddCell(cel19a);

                    PdfPCell cel19b = new PdfPCell(new Phrase("Fecha Salida", Subtitulos));
                    cel19b.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel19b.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4a.AddCell(cel19b);

                    PdfPCell cel20b = new PdfPCell(new Phrase("Cargo", Subtitulos));
                    cel20b.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel20b.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4a.AddCell(cel20b);

                    for (int i = 0; i < dshp.Tables[0].Rows.Count; i++)
                    {

                        PdfPCell cel21a = new PdfPCell(new Phrase(dshp.Tables[0].Rows[i]["NOMBRE_EMPRESA"].ToString(), letDatos));
                        cel21a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cel21a.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabComp4a.AddCell(cel21a);

                        PdfPCell cel22a = new PdfPCell(new Phrase(dshp.Tables[0].Rows[i]["DIRECCION_EMPRESA"].ToString(), letDatos));
                        cel22a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cel22a.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabComp4a.AddCell(cel22a);

                        PdfPCell cel23a = new PdfPCell(new Phrase(dshp.Tables[0].Rows[i]["TELEFONO_EMPRESA"].ToString(), letDatos));
                        cel23a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cel23a.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabComp4a.AddCell(cel23a);

                        PdfPCell cel24a = new PdfPCell(new Phrase(Convert.ToDateTime(dshp.Tables[0].Rows[i]["FECHA_INGRESO"].ToString()).ToString("dd/MM/yyyy"), letDatos));
                        cel24a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cel24a.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabComp4a.AddCell(cel24a);

                        PdfPCell cel25 = new PdfPCell(new Phrase(Convert.ToDateTime(dshp.Tables[0].Rows[i]["FECHA_SALIDA"].ToString()).ToString("dd/MM/yyyy"), letDatos));
                        cel25.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cel25.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabComp4a.AddCell(cel25);

                        PdfPCell cel26 = new PdfPCell(new Phrase(dshp.Tables[0].Rows[i]["CARGO"].ToString(), letDatos));
                        cel26.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cel26.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabComp4a.AddCell(cel26);

                    }
                    Doc.Add(tCabComp4a);
                }
                else
                {
                    PdfPCell cel16a = new PdfPCell(new Phrase("Empresa", Subtitulos));
                    cel16a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel16a.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4a.AddCell(cel16a);

                    PdfPCell cel17a = new PdfPCell(new Phrase("Dirección", Subtitulos));
                    cel17a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel17a.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4a.AddCell(cel17a);

                    PdfPCell cel18a = new PdfPCell(new Phrase("Teléfono", Subtitulos));
                    cel18a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel18a.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4a.AddCell(cel18a);

                    PdfPCell cel19a = new PdfPCell(new Phrase("Fecha Ingreso", Subtitulos));
                    cel19a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel19a.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4a.AddCell(cel19a);

                    PdfPCell cel19b = new PdfPCell(new Phrase("Fecha Salida", Subtitulos));
                    cel19b.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel19b.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4a.AddCell(cel19b);

                    PdfPCell cel20b = new PdfPCell(new Phrase("Cargo", Subtitulos));
                    cel20b.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel20b.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4a.AddCell(cel20b);

                    PdfPCell cel21a = new PdfPCell(new Phrase(" ", letDatos));
                    cel21a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel21a.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4a.AddCell(cel21a);

                    PdfPCell cel22a = new PdfPCell(new Phrase(" ", letDatos));
                    cel22a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel22a.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4a.AddCell(cel22a);

                    PdfPCell cel23a = new PdfPCell(new Phrase(" ", letDatos));
                    cel23a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel23a.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4a.AddCell(cel23a);

                    PdfPCell cel24a = new PdfPCell(new Phrase(" ", letDatos));
                    cel24a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel24a.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4a.AddCell(cel24a);

                    PdfPCell cel25 = new PdfPCell(new Phrase(" ", letDatos));
                    cel25.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel25.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4a.AddCell(cel25);

                    PdfPCell cel26 = new PdfPCell(new Phrase(" ", letDatos));
                    cel26.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel26.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4a.AddCell(cel26);
                    Doc.Add(tCabComp4a);
                }


                PdfPTable tCabComp4 = new PdfPTable(4);
                tCabComp4.WidthPercentage = 100;
                tCabComp4.TotalWidth = page.Width - 120;
                //tCabComp.LockedWidth = true;
                tCabComp4.HorizontalAlignment = 0;
                float[] widthstcabComp4 = new float[] { .3f, .3f, .1f, .1f };
                tCabComp4.SetWidths(widthstcabComp4);

                PdfPCell cel15rp = new PdfPCell(new Phrase("Referencias Personales:", Subtitulos));
                cel15rp.BorderColor = iTextSharp.text.BaseColor.WHITE;
                cel15rp.HorizontalAlignment = Element.ALIGN_LEFT;
                cel15rp.Colspan = 4;
                tCabComp4.AddCell(cel15rp);

                DataSet dsRefPer = (new clsNomina(objGen)).ListarRefPersonal(txtCodEmp.Text, objUse.SCodigoEmp, out sError);

                if (dsRefPer.Tables[0].Rows.Count > 0)
                {
                    PdfPCell cel16rp = new PdfPCell(new Phrase("Nombres", Subtitulos));
                    cel16rp.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel16rp.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4.AddCell(cel16rp);

                    PdfPCell cel17rp = new PdfPCell(new Phrase("Dirección", Subtitulos));
                    cel17rp.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel17rp.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4.AddCell(cel17rp);

                    PdfPCell cel18rp = new PdfPCell(new Phrase("Teléfono", Subtitulos));
                    cel18rp.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel18rp.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4.AddCell(cel18rp);

                    PdfPCell cel19rp = new PdfPCell(new Phrase("Parentesco", Subtitulos));
                    cel19rp.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel19rp.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4.AddCell(cel19rp);

                    for (int i = 0; i < dsRefPer.Tables[0].Rows.Count; i++)
                    {

                        PdfPCell cel21rp = new PdfPCell(new Phrase(dsRefPer.Tables[0].Rows[i]["APELLIDO_PAT"].ToString() + " " + dsRefPer.Tables[0].Rows[i]["APELLIDO_MAT"].ToString() + " " + dsRefPer.Tables[0].Rows[i]["NOMBRES"].ToString(), letDatos));
                        cel21rp.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cel21rp.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabComp4.AddCell(cel21rp);

                        PdfPCell cel22rp = new PdfPCell(new Phrase(dsRefPer.Tables[0].Rows[i]["DOMICILIO"].ToString(), letDatos));
                        cel22rp.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cel22rp.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabComp4.AddCell(cel22rp);

                        PdfPCell cel23rp = new PdfPCell(new Phrase(dsRefPer.Tables[0].Rows[i]["TELEFONO"].ToString(), letDatos));
                        cel23rp.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cel23rp.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabComp4.AddCell(cel23rp);

                        PdfPCell cel24rp = new PdfPCell(new Phrase(dsRefPer.Tables[0].Rows[i]["DESCRIP_PARENTESCO"].ToString(), letDatos));
                        cel24rp.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        cel24rp.HorizontalAlignment = Element.ALIGN_CENTER;
                        tCabComp4.AddCell(cel24rp);
                    }
                    Doc.Add(tCabComp4);
                }
                else
                {
                    PdfPCell cel16rp = new PdfPCell(new Phrase("Nombres", Subtitulos));
                    cel16rp.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel16rp.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4.AddCell(cel16rp);

                    PdfPCell cel17rp = new PdfPCell(new Phrase("Dirección", Subtitulos));
                    cel17rp.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel17rp.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4.AddCell(cel17rp);

                    PdfPCell cel18rp = new PdfPCell(new Phrase("Teléfono", Subtitulos));
                    cel18rp.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel18rp.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4.AddCell(cel18rp);

                    PdfPCell cel19rp = new PdfPCell(new Phrase("Parentesco", Subtitulos));
                    cel19rp.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel19rp.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4.AddCell(cel19rp);

                    PdfPCell cel21rp = new PdfPCell(new Phrase(" ", letDatos));
                    cel21rp.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel21rp.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4.AddCell(cel21rp);

                    PdfPCell cel22rp = new PdfPCell(new Phrase(" ", letDatos));
                    cel22rp.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel22rp.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4.AddCell(cel22rp);

                    PdfPCell cel23rp = new PdfPCell(new Phrase(" ", letDatos));
                    cel23rp.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel23rp.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4.AddCell(cel23rp);

                    PdfPCell cel24rp = new PdfPCell(new Phrase(" ", letDatos));
                    cel24rp.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cel24rp.HorizontalAlignment = Element.ALIGN_CENTER;
                    tCabComp4.AddCell(cel24rp);

                    Doc.Add(tCabComp4);
                }

            }
            catch (Exception ex)
            {
                Doc.Close();
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS CABECERA COMPRA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS CABECERA COMPRA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //*******************FIN DATOS CABECERA DEL ROL************************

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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR PDF", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR PDF");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnImprimirFormulario_Click(object sender, EventArgs e)
    {
        string sTipoPersona;
        string sTipoIdentificacion;

        string sGenero;
        string sLugarnacimiento;
        string sProfesion;

        r2d2 r = new r2d2();

        string sIP = Request.UserHostAddress;
        string fic = r.pathTemp + @"temp\FichEmp_" + sIP + ".pdf";

        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet dt, dtn, dtj, dti, dtc, dtb, dtgen, dtFluFin, dtfirmas;

        StringWriter sw = new StringWriter();
        string html = sw.ToString();

        iTextSharp.text.Document Doc = new iTextSharp.text.Document();

        iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

        PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
        //writer.PageEvent = new PDFFooter();
        Doc.Open();

        //iTextSharp.text.FontFactory.GetFont("Consolas", 9, iTextSharp.text.Font.NORMAL)
        Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD);
        Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.NORMAL);
        Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.NORMAL);
        Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
        Font letraTitulos = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
        Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.NORMAL);
        Font letracabs = FontFactory.GetFont(FontFactory.COURIER, 8, Font.ITALIC, BaseColor.WHITE);

        new BaseColor(0, 100, 191);

        PdfPTable tTitulo = new PdfPTable(1);
        tTitulo.WidthPercentage = 100;
        tTitulo.TotalWidth = page.Width - 90;
        tTitulo.LockedWidth = true;
        tTitulo.HorizontalAlignment = 0;
        float[] widthstTitulo = new float[] { .5f };
        tTitulo.SetWidths(widthstTitulo);
        tTitulo.SpacingBefore = 50f;

        PdfPTable tcab1 = new PdfPTable(1);
        tcab1.WidthPercentage = 100;
        tcab1.TotalWidth = page.Width - 90;
        //tcab1.LockedWidth = true;
        tcab1.HorizontalAlignment = 0;
        float[] widthstcab1 = new float[] { .5f };
        tcab1.SetWidths(widthstcab1);


        PdfPTable tcab2 = new PdfPTable(1);
        tcab2.WidthPercentage = 100;
        tcab2.TotalWidth = page.Width - 90;
        tcab2.HorizontalAlignment = 0;
        //tcab2.LockedWidth = true;
        float[] widthstcab2 = new float[] { .5f };
        tcab2.SetWidths(widthstcab2);


        PdfPTable tcab3 = new PdfPTable(1);
        tcab3.WidthPercentage = 100;
        tcab3.TotalWidth = page.Width - 90;
        tcab3.HorizontalAlignment = 0;
        //tcab3.LockedWidth = true;
        float[] widthstcab3 = new float[] { .5f };
        tcab3.SetWidths(widthstcab3);

        PdfPTable tcab4 = new PdfPTable(1);
        tcab4.WidthPercentage = 100;
        tcab4.TotalWidth = page.Width - 90;
        tcab4.HorizontalAlignment = 0;
        //tcab4.LockedWidth = true;
        float[] widthstcab4 = new float[] { .5f };
        tcab4.SetWidths(widthstcab4);

        PdfPTable tcab5 = new PdfPTable(1);
        tcab5.WidthPercentage = 100;
        tcab5.TotalWidth = page.Width - 90;
        tcab5.HorizontalAlignment = 0;
        //tcab5.LockedWidth = true;
        float[] widthstcab5 = new float[] { .5f };
        tcab5.SetWidths(widthstcab5);
        tTitulo.SpacingBefore = 02f;
        tTitulo.SpacingAfter = 02f;

        PdfPTable tcab6 = new PdfPTable(1);
        tcab6.WidthPercentage = 100;
        tcab6.TotalWidth = page.Width - 90;
        tcab6.HorizontalAlignment = 0;
        //tcab6.LockedWidth = true;
        float[] widthstcab6 = new float[] { .5f };
        tcab6.SetWidths(widthstcab6);

        PdfPTable tcab6a = new PdfPTable(1);
        tcab6a.WidthPercentage = 100;
        tcab6a.TotalWidth = page.Width - 90;
        tcab6a.HorizontalAlignment = 0;
        //tcab6.LockedWidth = true;
        float[] widthstcab6a = new float[] { .5f };
        tcab6a.SetWidths(widthstcab6a);

        PdfPTable tcab7 = new PdfPTable(2);
        tcab7.WidthPercentage = 100;
        tcab7.TotalWidth = page.Width - 90;
        tcab7.HorizontalAlignment = 0;
        // tcab7.LockedWidth = true;
        float[] widthstcab7 = new float[] { .5f, .1f };
        tcab7.SetWidths(widthstcab7);

        PdfPTable tcab8 = new PdfPTable(2);
        tcab8.WidthPercentage = 100;
        tcab8.TotalWidth = page.Width - 90;
        tcab8.HorizontalAlignment = 0;
        // tcab8.LockedWidth = true;
        float[] widthstcab8 = new float[] { .5f, .1f };
        tcab8.SetWidths(widthstcab8);

        PdfPTable tcab9 = new PdfPTable(2);
        tcab9.WidthPercentage = 100;
        tcab9.TotalWidth = page.Width - 90;
        tcab9.HorizontalAlignment = 0;
        tcab9.LockedWidth = true;
        float[] widthstcab9 = new float[] { .5f, .1f };
        tcab9.SetWidths(widthstcab9);

        PdfPTable tcab10 = new PdfPTable(2);
        tcab10.WidthPercentage = 100;
        tcab10.TotalWidth = page.Width - 90;
        tcab10.HorizontalAlignment = 0;
        tcab10.LockedWidth = true;
        float[] widthstcab10 = new float[] { .5f, .1f };
        tcab10.SetWidths(widthstcab10);

        PdfPTable tcab11 = new PdfPTable(2);
        tcab11.WidthPercentage = 100;
        tcab11.TotalWidth = page.Width - 90;
        tcab11.HorizontalAlignment = 0;
        tcab11.LockedWidth = true;
        float[] widthstcab11 = new float[] { .5f, .1f };
        tcab11.SetWidths(widthstcab11);

        PdfPTable tcab12 = new PdfPTable(2);
        tcab12.WidthPercentage = 100;
        tcab12.TotalWidth = page.Width - 90;
        tcab12.HorizontalAlignment = 0;
        tcab12.LockedWidth = true;
        float[] widthstcab12 = new float[] { .5f, .1f };
        tcab12.SetWidths(widthstcab12);

        PdfPTable tcab13 = new PdfPTable(2);
        tcab13.WidthPercentage = 100;
        tcab13.TotalWidth = page.Width - 90;
        tcab13.HorizontalAlignment = 0;
        tcab13.LockedWidth = true;
        float[] widthstcab13 = new float[] { .5f, .1f };
        tcab13.SetWidths(widthstcab13);

        PdfPTable tcab14 = new PdfPTable(1);
        tcab14.WidthPercentage = 100;
        tcab14.TotalWidth = page.Width - 90;
        tcab14.HorizontalAlignment = 0;
        tcab14.LockedWidth = true;
        float[] widthstcab14 = new float[] { .5f };
        tcab14.SetWidths(widthstcab14);

        PdfPTable tsolIng = new PdfPTable(3);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
        tsolIng.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
        tsolIng.TotalWidth = page.Width - 90;                 //Le damos el tamaño de la tabla
                                                              // tsolIng.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
        tsolIng.HorizontalAlignment = 0;
        float[] widthstsolIng = new float[] { .1f, .2f, .3f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
        tsolIng.SetWidths(widthstsolIng);                            //Agregamos los anchos a nuestra tabla

        PdfPTable tsolIng1 = new PdfPTable(2);
        tsolIng1.WidthPercentage = 100;
        tsolIng1.TotalWidth = page.Width - 90;
        tsolIng1.HorizontalAlignment = 0;
        float[] widthstsolIng1 = new float[] { .3f, .5f };
        tsolIng1.SetWidths(widthstsolIng1);
        //tsolIng1.SpacingBefore = 10f;

        PdfPTable tsolIng2 = new PdfPTable(2);
        tsolIng2.WidthPercentage = 100;
        tsolIng2.TotalWidth = page.Width - 90;
        tsolIng2.HorizontalAlignment = 0;
        float[] widthstsolIng2 = new float[] { .3f, .5f };
        tsolIng2.SetWidths(widthstsolIng2);
        tsolIng2.SpacingAfter = 10f;

        PdfPTable tsolIng3 = new PdfPTable(2);
        tsolIng3.WidthPercentage = 100;
        tsolIng3.TotalWidth = page.Width - 90;
        tsolIng3.HorizontalAlignment = 0;
        float[] widthstsolIng3 = new float[] { .3f, .5f };
        tsolIng3.SetWidths(widthstsolIng3);

        PdfPTable tsolIng4 = new PdfPTable(2);
        tsolIng4.WidthPercentage = 100;
        tsolIng4.TotalWidth = page.Width - 90;
        tsolIng4.HorizontalAlignment = 0;
        float[] widthstsolIng4 = new float[] { .3f, .5f };
        tsolIng4.SetWidths(widthstsolIng4);

        PdfPTable tsolIng5a = new PdfPTable(2);
        tsolIng5a.WidthPercentage = 100;
        tsolIng5a.TotalWidth = page.Width - 90;
        tsolIng5a.HorizontalAlignment = 0;
        float[] widthstsolIng5a = new float[] { .3f, .5f };
        tsolIng5a.SetWidths(widthstsolIng5a);

        PdfPTable tsolIng5b = new PdfPTable(2);
        tsolIng5b.WidthPercentage = 100;
        tsolIng5b.TotalWidth = page.Width - 90;
        tsolIng5b.HorizontalAlignment = 0;
        float[] widthstsolIng5b = new float[] { .3f, .5f };
        tsolIng5b.SetWidths(widthstsolIng5b);

        PdfPTable tsolIng5c = new PdfPTable(2);
        tsolIng5c.WidthPercentage = 100;
        tsolIng5c.TotalWidth = page.Width - 90;
        tsolIng5c.HorizontalAlignment = 0;
        float[] widthstsolIng5c = new float[] { .3f, .5f };
        tsolIng5c.SetWidths(widthstsolIng5c);

        PdfPTable tsolIng5d = new PdfPTable(2);
        tsolIng5d.WidthPercentage = 100;
        tsolIng5d.TotalWidth = page.Width - 90;
        tsolIng5d.HorizontalAlignment = 0;
        float[] widthstsolIng5d = new float[] { .3f, .5f };
        tsolIng5d.SetWidths(widthstsolIng5d);

        PdfPTable tsolIng5e = new PdfPTable(2);
        tsolIng5e.WidthPercentage = 100;
        tsolIng5e.TotalWidth = page.Width - 90;
        tsolIng5e.HorizontalAlignment = 0;
        float[] widthstsolIng5e = new float[] { .3f, .5f };
        tsolIng5e.SetWidths(widthstsolIng5e);

        PdfPTable tsolIng5f = new PdfPTable(2);
        tsolIng5f.WidthPercentage = 100;
        tsolIng5f.TotalWidth = page.Width - 90;
        tsolIng5f.HorizontalAlignment = 0;
        float[] widthstsolIng5f = new float[] { .3f, .5f };
        tsolIng5f.SetWidths(widthstsolIng5f);

        PdfPTable tsolIng5g = new PdfPTable(2);
        tsolIng5g.WidthPercentage = 100;
        tsolIng5g.TotalWidth = page.Width - 90;
        tsolIng5g.HorizontalAlignment = 0;
        float[] widthstsolIng5g = new float[] { .3f, .5f };
        tsolIng5g.SetWidths(widthstsolIng5g);

        PdfPTable tsolIng5h = new PdfPTable(2);
        tsolIng5h.WidthPercentage = 100;
        tsolIng5h.TotalWidth = page.Width - 90;
        tsolIng5h.HorizontalAlignment = 0;
        float[] widthstsolIng5h = new float[] { .3f, .5f };
        tsolIng5h.SetWidths(widthstsolIng5h);

        PdfPTable tsolIng5i = new PdfPTable(2);
        tsolIng5i.WidthPercentage = 100;
        tsolIng5i.TotalWidth = page.Width - 90;
        tsolIng5i.HorizontalAlignment = 0;
        float[] widthstsolIng5i = new float[] { .5f, .5f };
        tsolIng5i.SetWidths(widthstsolIng5i);

        PdfPTable tsolIng5j = new PdfPTable(2);
        tsolIng5j.WidthPercentage = 100;
        tsolIng5j.TotalWidth = page.Width - 90;
        tsolIng5j.HorizontalAlignment = 0;
        float[] widthstsolIng5j = new float[] { .3f, .5f };
        tsolIng5j.SetWidths(widthstsolIng5j);


        PdfPTable tsolIng7 = new PdfPTable(5);
        tsolIng7.WidthPercentage = 100;
        tsolIng7.HorizontalAlignment = 0;
        float[] widthstsolIng7 = new float[] { .2f, .2f, .2f, .2f, .2f };
        tsolIng7.SetWidths(widthstsolIng7);

        PdfPTable tsolIng8 = new PdfPTable(5);
        tsolIng8.WidthPercentage = 100;
        tsolIng8.HorizontalAlignment = 0;
        float[] widthstsolIng8 = new float[] { .2f, .2f, .2f, .2f, .2f };
        tsolIng8.SetWidths(widthstsolIng8);

        PdfPTable tsolIng9 = new PdfPTable(5);
        tsolIng9.WidthPercentage = 100;
        tsolIng9.HorizontalAlignment = 0;
        float[] widthstsolIng9 = new float[] { .2f, .2f, .2f, .2f, .2f };
        tsolIng9.SetWidths(widthstsolIng9);

        PdfPTable tsolIng10 = new PdfPTable(5);
        tsolIng10.WidthPercentage = 100;
        tsolIng10.HorizontalAlignment = 0;
        float[] widthstsolIng10 = new float[] { .2f, .2f, .2f, .2f, .2f };
        tsolIng10.SetWidths(widthstsolIng10);

        PdfPTable tsolIng11 = new PdfPTable(5);
        tsolIng11.WidthPercentage = 100;
        tsolIng11.HorizontalAlignment = 0;
        float[] widthstsolIng11 = new float[] { .2f, .2f, .2f, .2f, .2f };
        tsolIng11.SetWidths(widthstsolIng11);

        PdfPTable tbenefi = new PdfPTable(3);
        tbenefi.WidthPercentage = 100;
        tbenefi.HorizontalAlignment = 0;
        float[] widthstbenefi = new float[] { .04f, .04f, .03f };
        tbenefi.SetWidths(widthstbenefi);



        ////---------------Tablas Flujo de Informacion Socios----------------////

        PdfPTable tfinf = new PdfPTable(2);
        tfinf.WidthPercentage = 20;
        tfinf.HorizontalAlignment = 0;
        float[] widths = new float[] { .3f, .1f };
        tfinf.SetWidths(widths);
        //tfinf.SpacingBefore = 20f;
        //tfinf.SpacingAfter = 30f;

        PdfPTable tfinf1 = new PdfPTable(2);
        tfinf1.WidthPercentage = 20;
        tfinf1.HorizontalAlignment = 1;
        float[] widths1 = new float[] { .3f, .1f };
        tfinf1.SetWidths(widths1);

        PdfPTable tfinf2 = new PdfPTable(2);
        tfinf2.WidthPercentage = 100;
        tfinf2.TotalWidth = page.Width - 20;
        tfinf2.HorizontalAlignment = 0;
        float[] widths2 = new float[] { .3f, .1f };
        tfinf2.SetWidths(widths2);

        PdfPTable tfinf3 = new PdfPTable(2);
        tfinf3.WidthPercentage = 100;
        tfinf3.TotalWidth = page.Width - 20;
        //tfinf3.LockedWidth = true;
        tfinf3.HorizontalAlignment = 1;
        float[] widths3 = new float[] { .3f, .1f };
        tfinf3.SetWidths(widths3);

        PdfPTable tfinf4 = new PdfPTable(1);
        tfinf4.WidthPercentage = 100;
        tfinf4.TotalWidth = page.Width - 330;
        //tfinf3.LockedWidth = true;
        tfinf4.HorizontalAlignment = 1;
        float[] widths4 = new float[] { .2f };
        tfinf4.SetWidths(widths4);
        tfinf4.SpacingAfter = 20f;


        PdfPTable tfinf4a = new PdfPTable(1);
        tfinf4a.WidthPercentage = 100;
        tfinf4a.TotalWidth = page.Width - 330;
        //tfinf3.LockedWidth = true;
        tfinf4a.HorizontalAlignment = 1;
        float[] widths4a = new float[] { .2f };
        tfinf4a.SetWidths(widths4a);
        tfinf4a.SpacingAfter = 20f;

        PdfPTable tfinf6 = new PdfPTable(2);
        tfinf6.WidthPercentage = 100;
        tfinf6.TotalWidth = page.Width - 90;
        tfinf6.HorizontalAlignment = 0;
        float[] widths6 = new float[] { .3f, .3f };
        tfinf6.SetWidths(widths6);
        //tfinf6.SpacingAfter = 20f;


        PdfPTable tfinf7 = new PdfPTable(2);
        tfinf7.WidthPercentage = 100;
        tfinf7.TotalWidth = page.Width - 90;
        tfinf7.HorizontalAlignment = 0;
        float[] widths7 = new float[] { .3f, .3f };
        tfinf7.SetWidths(widths7);
        //tfinf7.SpacingBefore = 40f;
        //tfinf7.SpacingAfter = 20f;


        PdfPTable tfinf8 = new PdfPTable(2);
        tfinf8.WidthPercentage = 100;
        tfinf8.TotalWidth = page.Width - 90;
        tfinf8.HorizontalAlignment = 2;
        float[] widths8 = new float[] { .3f, .3f };
        tfinf8.SetWidths(widths8);
        tfinf8.SpacingAfter = 20f;

        PdfPTable tfinf9 = new PdfPTable(2);
        tfinf9.WidthPercentage = 100;
        tfinf9.TotalWidth = page.Width - 90;
        tfinf9.HorizontalAlignment = 2;
        float[] widths9 = new float[] { .3f, .3f };
        tfinf9.SetWidths(widths9);
        tfinf9.SpacingAfter = 20f;


        ////----------------------------------------------------------------////

        sError = "";
        DataSet ds = (new clsNomina(objGen)).CargarEmpleados(objUse.SCodigoEmp, txtCodEmp.Text, out sError);

        DataSet ds1 = (new clsNomina(objGen)).P_LST_ESTUDIOS_GEN(txtCodEmp.Text, objUse.SCodigoEmp, out sError);

        DataSet ds2 = (new clsNomina(objGen)).ListarEstudiosSuperiores_Adicionales("Sup", txtCodEmp.Text, objUse.SCodigoEmp, out sError);

        DataSet ds3 = (new clsNomina(objGen)).ListarEstudiosSuperiores_Adicionales("Adi", txtCodEmp.Text, objUse.SCodigoEmp, out sError);


        DataSet dsCargasF = (new clsNomina(objGen)).ListarDatosHijos(txtCodEmp.Text, objUse.SCodigoEmp, out sError);

        DataSet dsRefPer = (new clsNomina(objGen)).ListarRefPersonal(txtCodEmp.Text, objUse.SCodigoEmp, out sError);


        string sActivos, sPasivos, sPatrimonio, sIngresos, Egresos;

        string Mensaje;
        //DataSet dtSo = (new clsInformacion(objGen)).CargarDatosP_RECUPERA_SOCIOS(ds.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString(), objUse.SCodigoEmp, out Mensaje, out sError);

        dtFluFin = (new clsInformacion(objGen)).p_FlujoInfoFin(objUse.SCodigoEmp, ds.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString(), out sActivos, out sPasivos,
                                                                out sPatrimonio, out sIngresos, out Egresos, out sError);



        decimal sPasivoPatrimonio = Convert.ToDecimal(sPasivos) + Convert.ToDecimal(sPatrimonio);
        decimal sIngresosEgresos = Convert.ToDecimal(sIngresos) - Convert.ToDecimal(Egresos);

        DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad from sifv_sucursales WHERE codigo_sucursal =" + objUse.SCodSuc, out sError));
        string sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString();

        //if (txtTipoPersona.Text.Trim().Equals("1"))
        //{
        DataSet d2 = ((new clsInformacion(objGen)).CargarDatosSql("select descripcion from socios_lugares WHERE codigo =" + ds.Tables[0].Rows[0]["LUGAR_DIR"].ToString(), out sError));
        sLugarnacimiento = d2.Tables[0].Rows[0]["descripcion"].ToString();

        //    DataSet d3 = ((new clsInformacion(objGen)).CargarDatosSql("select descripcion from socios_profesiones WHERE codigo_profesion =" + dtn.Tables[0].Rows[0]["CODIGO_PROFESION"].ToString(), out sError));
        //    sProfesion = d3.Tables[0].Rows[0]["descripcion"].ToString();
        //}


        //string sDia = Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_vencimiento"].ToString()).Day.ToString();
        //string sMes = Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_vencimiento"].ToString()).Month.ToString();
        //string sAnio = Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_vencimiento"].ToString()).Year.ToString();

        ///// TIPO DE IDENTIFICACION /////
        if (ds.Tables[0].Rows[0]["CODIGO_IDENTIFICACION"].ToString().Trim().Equals("C"))
        {
            sTipoIdentificacion = "CÉDULA";
        }
        if (ds.Tables[0].Rows[0]["CODIGO_IDENTIFICACION"].ToString().Trim().Equals("P"))
        {
            sTipoIdentificacion = "PASAPORTE";
        }
        if (ds.Tables[0].Rows[0]["CODIGO_IDENTIFICACION"].ToString().Trim().Equals("R"))
        {
            sTipoIdentificacion = "RUC";
        }

        ////// ESTADO CIVIL /////

        string sEstadoCivil;

        if (ds.Tables[0].Rows[0]["CODIGO_ESTADO_CIVIL"].ToString().Trim().Equals("1"))
        {
            sEstadoCivil = "CASADO(A)";
        }
        else
            if (ds.Tables[0].Rows[0]["CODIGO_ESTADO_CIVIL"].ToString().Trim().Equals("2"))
        {
            sEstadoCivil = "SOLTERO(A)";
        }
        else
                if (ds.Tables[0].Rows[0]["CODIGO_ESTADO_CIVIL"].ToString().Trim().Equals("4"))
        {
            sEstadoCivil = "VIUDO(A)";
        }
        else
                    if (ds.Tables[0].Rows[0]["CODIGO_ESTADO_CIVIL"].ToString().Trim().Equals("3"))
        {
            sEstadoCivil = "DIVORCIADO(A)";
        }
        else
                        if (ds.Tables[0].Rows[0]["CODIGO_ESTADO_CIVIL"].ToString().Trim().Equals("5"))
        {
            sEstadoCivil = "UNIÓN LIBRE";
        }

        ///// GENERO /////

        if (ds.Tables[0].Rows[0]["GENERO"].ToString().Trim().Equals("M"))
        {
            sGenero = "MASCULINO";
        }
        else
        {
            sGenero = "FEMENINO";
        }

        string sDiscapacidad;

        if (ds.Tables[0].Rows[0]["TIPO_DISCAPACIDAD"].ToString().Trim().Length > 0)
        {
            sDiscapacidad = "SI";
        }
        else
        {
            sDiscapacidad = "NO";
        }


        Font LetTitulo = FontFactory.GetFont(FontFactory.TIMES, 15, Font.BOLDITALIC, BaseColor.BLACK);
        Font LetTitulopeq = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.BLACK);
        Font LetTitulopeqBlanco = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, BaseColor.WHITE);
        Font LetTitulopeqAzul = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD, new BaseColor(0, 100, 191));
        Font LetDatpeq = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL, BaseColor.BLACK);

        PdfPTable tTitCuadro1 = new PdfPTable(1);
        tTitCuadro1.WidthPercentage = 100;
        //tTitCuadro.TotalWidth = page.Width - 80;
        tTitCuadro1.HorizontalAlignment = 0;
        float[] widthstTitCuadro1 = new float[] { .5f };
        tTitCuadro1.SetWidths(widthstTitCuadro1);

        PdfPTable tTit2 = new PdfPTable(2);
        tTit2.WidthPercentage = 100;
        tTit2.TotalWidth = page.Width - 90;
        tTit2.HorizontalAlignment = 0;
        float[] widthsTit2 = new float[] { .5f, .2f };
        tTit2.SetWidths(widthsTit2);

        iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\LogoFichaEmp.png");
        imagen.BorderWidth = 0;
        imagen.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
        imagen.UseVariableBorders = true;
        imagen.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
        float percentage = 0.0f;
        percentage = 100 / imagen.Width;
        imagen.ScalePercent(percentage * 100);
        imagen.ScaleAbsolute(523, 70);
        //imagen.ScaleAbsolute(90, 50);

        PdfPCell celdaImg = new PdfPCell((imagen));
        celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
        celdaImg.UseVariableBorders = true;
        celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
        celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
        celdaImg.PaddingTop = 0f;
        celdaImg.PaddingBottom = 0f;
        celdaImg.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
        celdaImg.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
        tTitCuadro1.AddCell(celdaImg);

        //tTitCuadro.AddCell(celda1);

        Doc.Add(tTitCuadro1);

        PdfPCell cellcab0a = new PdfPCell(new Phrase("Antes de completar este formulario lea detenidamente lo siguiente:", LetTitulopeq));
        cellcab0a.UseVariableBorders = true;
        cellcab0a.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
        cellcab0a.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
        cellcab0a.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
        cellcab0a.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
        cellcab0a.HorizontalAlignment = Element.ALIGN_LEFT;
        tcab1.AddCell(cellcab0a);

        PdfPCell cellcab0b = new PdfPCell(new Phrase("1  La información solicitada debe ser completada con letra imprenta, de manera integra y veraz, omitiendo tachones y enmendaduras.\n"
        + "2  El TRABAJADOR o TRABAJADORA, están obligados a presentar los documentos originales y certificados que respalde la información declarada, ajunto a este formulario.\n"
        + "3  En caso de necesitar mas espacio para la descripción de información adicional, usar otro formulario y detallar únicamente los datos faltantes.", LetDatpeq));
        cellcab0b.UseVariableBorders = true;
        cellcab0b.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
        cellcab0b.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
        cellcab0b.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
        cellcab0b.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
        cellcab0b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        tcab1.AddCell(cellcab0b);


        Doc.Add(tcab1);


        PdfPTable tBloq = new PdfPTable(6);
        tBloq.WidthPercentage = 100;
        tBloq.HorizontalAlignment = 0;
        float[] widthstBloq = new float[] { .3f, .08f, .2f, .08f, .2f, .08f };
        tBloq.SetWidths(widthstBloq);

        PdfPCell cl0 = new PdfPCell(new Phrase("1.- TIPO DE ACCIÓN DE PERSONAL", LetTitulopeqBlanco));
        cl0.BorderColor = iTextSharp.text.BaseColor.BLACK;
        cl0.BackgroundColor = new BaseColor(0, 100, 191);
        cl0.HorizontalAlignment = Element.ALIGN_CENTER;
        cl0.Colspan = 6;
        tBloq.AddCell(cl0);

        PdfPCell cl1 = new PdfPCell(new Phrase("Por favor, solo escoja una de las siguientes opciones:", LetTitulopeq));
        cl1.UseVariableBorders = true;
        cl1.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
        cl1.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
        cl1.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
        cl1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
        cl1.HorizontalAlignment = Element.ALIGN_LEFT;
        cl1.Colspan = 6;
        tBloq.AddCell(cl1);

        PdfPCell cl2 = new PdfPCell(new Phrase("Ingreso a la Cooperativa", LetTitulopeq));
        cl2.UseVariableBorders = true;
        cl2.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
        cl2.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
        cl2.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
        cl2.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
        cl2.HorizontalAlignment = Element.ALIGN_CENTER;
        tBloq.AddCell(cl2);

        PdfPCell cl3 = new PdfPCell(new Phrase("[   ]", LetTitulopeq));
        cl3.UseVariableBorders = true;
        cl3.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
        cl3.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
        cl3.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
        cl3.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
        cl3.HorizontalAlignment = Element.ALIGN_CENTER;
        tBloq.AddCell(cl3);

        PdfPCell cl4 = new PdfPCell(new Phrase("Salida de la Cooperativa", LetTitulopeq));
        cl4.UseVariableBorders = true;
        cl4.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
        cl4.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
        cl4.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
        cl4.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
        cl4.HorizontalAlignment = Element.ALIGN_LEFT;
        tBloq.AddCell(cl4);

        PdfPCell cl5 = new PdfPCell(new Phrase("[   ]", LetTitulopeq));
        cl5.UseVariableBorders = true;
        cl5.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
        cl5.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
        cl5.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
        cl5.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
        cl5.HorizontalAlignment = Element.ALIGN_CENTER;
        tBloq.AddCell(cl5);

        PdfPCell cl6 = new PdfPCell(new Phrase("Actualización de Datos", LetTitulopeq));
        cl6.UseVariableBorders = true;
        cl6.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
        cl6.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
        cl6.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
        cl6.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
        cl6.HorizontalAlignment = Element.ALIGN_LEFT;
        tBloq.AddCell(cl6);

        PdfPCell cl7 = new PdfPCell(new Phrase("[   ]", LetTitulopeq));
        cl7.UseVariableBorders = true;
        cl7.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
        cl7.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
        cl7.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
        cl7.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
        cl7.HorizontalAlignment = Element.ALIGN_CENTER;
        tBloq.AddCell(cl7);

        PdfPCell cl8 = new PdfPCell(new Phrase("Lugar y fecha de llenado del formulario: ", LetTitulopeq));
        cl8.HorizontalAlignment = Element.ALIGN_LEFT;
        cl8.UseVariableBorders = true;
        cl8.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;
        cl8.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
        cl8.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
        cl8.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
        tBloq.AddCell(cl8);

        PdfPCell cl9 = new PdfPCell(new Phrase("   ", LetTitulopeq));
        cl9.HorizontalAlignment = Element.ALIGN_CENTER;
        cl9.UseVariableBorders = true;
        cl9.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
        cl9.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
        cl9.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
        cl9.BorderColorBottom = iTextSharp.text.BaseColor.BLACK;
        cl9.Colspan = 5;
        tBloq.AddCell(cl9);

        Doc.Add(tBloq);

        PdfPTable tsolIng5 = new PdfPTable(5);
        tsolIng5.WidthPercentage = 100;
        tsolIng5.HorizontalAlignment = 0;
        float[] widthstsolIng5 = new float[] { .2f, .2f, .2f, .2f, .2f };
        tsolIng5.SetWidths(widthstsolIng5);

        PdfPCell cl10 = new PdfPCell(new Phrase("2.- DATOS GENERALES DEL TRABAJADOR O TRABAJADORA", LetTitulopeqBlanco));
        cl10.BorderColor = iTextSharp.text.BaseColor.BLACK;
        cl10.BackgroundColor = new BaseColor(0, 100, 191);
        cl10.HorizontalAlignment = Element.ALIGN_CENTER;
        cl10.Colspan = 5;
        tsolIng5.AddCell(cl10);

        /// Cabeceras
        PdfPCell celd0 = new PdfPCell(new Phrase("Cédula de Identidad", LetTitulopeqAzul));
        celd0.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd0.BackgroundColor = new BaseColor(221, 235, 247);
        celd0.HorizontalAlignment = Element.ALIGN_LEFT;
        tsolIng5.AddCell(celd0);

        PdfPCell celd1 = new PdfPCell(new Phrase("Apellido Paterno", LetTitulopeqAzul));
        celd1.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd1.BackgroundColor = new BaseColor(221, 235, 247);
        celd1.HorizontalAlignment = Element.ALIGN_CENTER;
        tsolIng5.AddCell(celd1);

        PdfPCell celd2 = new PdfPCell(new Phrase("Apellido Materno", LetTitulopeqAzul));
        celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd2.BackgroundColor = new BaseColor(221, 235, 247);
        celd2.HorizontalAlignment = Element.ALIGN_CENTER;
        tsolIng5.AddCell(celd2);

        PdfPCell celd3 = new PdfPCell(new Phrase("Nombres", LetTitulopeqAzul));
        celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd3.BackgroundColor = new BaseColor(221, 235, 247);
        celd3.HorizontalAlignment = Element.ALIGN_CENTER;
        tsolIng5.AddCell(celd3);

        PdfPCell celd4 = new PdfPCell(new Phrase("Nacionalidad", LetTitulopeqAzul));
        celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd4.BackgroundColor = new BaseColor(221, 235, 247);
        celd4.HorizontalAlignment = Element.ALIGN_CENTER;
        tsolIng5.AddCell(celd4);

        ///datos
        PdfPCell celd5 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["NUMERO_IDENTIFICACION"].ToString(), LetDatpeq));
        celd5.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd5.HorizontalAlignment = Element.ALIGN_LEFT;
        tsolIng5.AddCell(celd5);

        PdfPCell celd6 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString(), LetDatpeq));
        celd6.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd6.HorizontalAlignment = Element.ALIGN_LEFT;
        tsolIng5.AddCell(celd6);

        PdfPCell celd7 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString(), LetDatpeq));
        celd7.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd7.HorizontalAlignment = Element.ALIGN_LEFT;
        tsolIng5.AddCell(celd7);

        PdfPCell celd8 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString(), LetDatpeq));
        celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd8.HorizontalAlignment = Element.ALIGN_LEFT;
        tsolIng5.AddCell(celd8);

        PdfPCell celd9 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["NACIONALIDAD"].ToString(), LetDatpeq));
        celd9.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd9.HorizontalAlignment = Element.ALIGN_LEFT;
        tsolIng5.AddCell(celd9);

        ///cabeceras
        PdfPCell celd10 = new PdfPCell(new Phrase("Fecha Nacmiento", LetTitulopeqAzul));
        celd10.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd10.BackgroundColor = new BaseColor(221, 235, 247);
        celd10.HorizontalAlignment = Element.ALIGN_CENTER;
        tsolIng5.AddCell(celd10);

        PdfPCell celd11 = new PdfPCell(new Phrase("Lugar Nacimiento", LetTitulopeqAzul));
        celd11.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd11.BackgroundColor = new BaseColor(221, 235, 247);
        celd11.HorizontalAlignment = Element.ALIGN_CENTER;
        tsolIng5.AddCell(celd11);

        PdfPCell celd12 = new PdfPCell(new Phrase("Género", LetTitulopeqAzul));
        celd12.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd12.BackgroundColor = new BaseColor(221, 235, 247);
        celd12.HorizontalAlignment = Element.ALIGN_CENTER;
        tsolIng5.AddCell(celd12);

        PdfPCell celd13 = new PdfPCell(new Phrase("Estado Civil", LetTitulopeqAzul));
        celd13.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd13.BackgroundColor = new BaseColor(221, 235, 247);
        celd13.HorizontalAlignment = Element.ALIGN_CENTER;
        celd13.Colspan = 4;
        tsolIng5.AddCell(celd13);

        ///datos
        PdfPCell celd14 = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[0].Rows[0]["FECNACI"].ToString()).ToLongDateString(), LetDatpeq));
        celd14.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd14.HorizontalAlignment = Element.ALIGN_LEFT;
        tsolIng5.AddCell(celd14);

        PdfPCell celd15 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["DESCRIP_LUG_NACI"].ToString(), LetDatpeq));
        celd15.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd15.HorizontalAlignment = Element.ALIGN_LEFT;
        tsolIng5.AddCell(celd15);

        PdfPCell celd16 = new PdfPCell(new Phrase(sGenero, LetDatpeq));
        celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd16.HorizontalAlignment = Element.ALIGN_LEFT;
        tsolIng5.AddCell(celd16);

        PdfPCell celd17 = new PdfPCell(new Phrase(ddlEstadoCivil.SelectedItem.Text, LetDatpeq));
        celd17.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd17.HorizontalAlignment = Element.ALIGN_LEFT;
        celd17.Colspan = 4;
        tsolIng5.AddCell(celd17);

        ///Cabeceras
        PdfPCell celd18 = new PdfPCell(new Phrase("Nro. Cargas", LetTitulopeqAzul));
        celd18.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd18.BackgroundColor = new BaseColor(221, 235, 247);
        celd18.HorizontalAlignment = Element.ALIGN_CENTER;
        tsolIng5.AddCell(celd18);

        PdfPCell celd19 = new PdfPCell(new Phrase("Tipo Sangre", LetTitulopeqAzul));
        celd19.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd19.BackgroundColor = new BaseColor(221, 235, 247);
        celd19.HorizontalAlignment = Element.ALIGN_CENTER;
        tsolIng5.AddCell(celd19);

        PdfPCell celd20 = new PdfPCell(new Phrase("Posee Discapacidad", LetTitulopeqAzul));
        celd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd20.BackgroundColor = new BaseColor(221, 235, 247);
        celd20.HorizontalAlignment = Element.ALIGN_CENTER;
        tsolIng5.AddCell(celd20);

        PdfPCell celd21 = new PdfPCell(new Phrase("Tipo de Discapacidad", LetTitulopeqAzul));
        celd21.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd21.BackgroundColor = new BaseColor(221, 235, 247);
        celd21.HorizontalAlignment = Element.ALIGN_CENTER;
        tsolIng5.AddCell(celd21);

        PdfPCell celd22 = new PdfPCell(new Phrase("Carnet Conadis", LetTitulopeqAzul));
        celd22.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd22.BackgroundColor = new BaseColor(221, 235, 247);
        celd22.HorizontalAlignment = Element.ALIGN_CENTER;
        tsolIng5.AddCell(celd22);

        ///datos
        PdfPCell celd23 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["MCLI_CARGAS_FAMI"].ToString(), LetDatpeq));
        celd23.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd23.HorizontalAlignment = Element.ALIGN_LEFT;
        tsolIng5.AddCell(celd23);

        PdfPCell celd24 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["TIPO_SANGRE"].ToString(), LetDatpeq));
        celd24.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd24.HorizontalAlignment = Element.ALIGN_LEFT;
        tsolIng5.AddCell(celd24);

        PdfPCell celd25 = new PdfPCell(new Phrase(sDiscapacidad, LetDatpeq));
        celd25.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd25.HorizontalAlignment = Element.ALIGN_LEFT;
        tsolIng5.AddCell(celd25);

        PdfPCell celd26 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["TIPO_DISCAPACIDAD"].ToString(), LetDatpeq));
        celd26.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd26.HorizontalAlignment = Element.ALIGN_LEFT;
        tsolIng5.AddCell(celd26);

        PdfPCell celd27 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["NRO_CARNET_CONADIS"].ToString(), LetDatpeq));
        celd27.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd27.HorizontalAlignment = Element.ALIGN_LEFT;
        tsolIng5.AddCell(celd27);

        ///cabeceras
        PdfPCell celd28 = new PdfPCell(new Phrase("Proceso Actual de Trabajo", LetTitulopeqAzul));
        celd28.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd28.BackgroundColor = new BaseColor(221, 235, 247);
        celd28.HorizontalAlignment = Element.ALIGN_CENTER;
        celd28.Colspan = 2;
        tsolIng5.AddCell(celd28);

        PdfPCell celd29 = new PdfPCell(new Phrase("Cargo Actual", LetTitulopeqAzul));
        celd29.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd29.BackgroundColor = new BaseColor(221, 235, 247);
        celd29.HorizontalAlignment = Element.ALIGN_CENTER;
        celd29.Colspan = 2;
        tsolIng5.AddCell(celd29);

        PdfPCell celd30 = new PdfPCell(new Phrase("Fecha de Ingreso", LetTitulopeqAzul));
        celd30.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd30.BackgroundColor = new BaseColor(221, 235, 247);
        celd30.HorizontalAlignment = Element.ALIGN_CENTER;
        celd30.Colspan = 3;
        tsolIng5.AddCell(celd30);

        ///datos
        PdfPCell celd31 = new PdfPCell(new Phrase("        ", LetTitulopeqAzul));
        celd31.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd31.HorizontalAlignment = Element.ALIGN_LEFT;
        celd31.Colspan = 2;
        tsolIng5.AddCell(celd31);

        PdfPCell celd32 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["descripcion_cargo"].ToString(), LetDatpeq));
        celd32.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd32.HorizontalAlignment = Element.ALIGN_LEFT;
        celd32.Colspan = 2;
        tsolIng5.AddCell(celd32);

        PdfPCell celd33 = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_INGRESO"].ToString()).ToShortDateString(), LetDatpeq));
        celd33.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd33.HorizontalAlignment = Element.ALIGN_LEFT;
        celd33.Colspan = 3;
        tsolIng5.AddCell(celd33);

        Doc.Add(tsolIng5);


        PdfPTable tsolIng6 = new PdfPTable(6);
        tsolIng6.WidthPercentage = 100;
        tsolIng6.HorizontalAlignment = 0;
        float[] widthstsolIng6 = new float[] { .2f, .2f, .1f, .2f, .2f, .2f };

        tsolIng6.SetWidths(widthstsolIng6);
        PdfPCell celd34 = new PdfPCell(new Phrase("2.1- DOMICILIO O RESIDENCIA DEL TRABAJADOR O TRABAJADORA", LetTitulopeqBlanco));
        celd34.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd34.BackgroundColor = new BaseColor(0, 100, 191);
        celd34.HorizontalAlignment = Element.ALIGN_CENTER;
        celd34.Colspan = 6;
        tcab2.AddCell(celd34);

        ///cabeceras
        PdfPCell celd35 = new PdfPCell(new Phrase("Tipo de Vivienda", LetTitulopeqAzul));
        celd35.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd35.BackgroundColor = new BaseColor(221, 235, 247);
        celd35.HorizontalAlignment = Element.ALIGN_CENTER;
        tsolIng6.AddCell(celd35);

        PdfPCell celd36 = new PdfPCell(new Phrase("Tipo de Propiedad", LetTitulopeqAzul));
        celd36.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd36.BackgroundColor = new BaseColor(221, 235, 247);
        celd36.HorizontalAlignment = Element.ALIGN_CENTER;
        tsolIng6.AddCell(celd36);

        PdfPCell celd36a = new PdfPCell(new Phrase("Cantón", LetTitulopeqAzul));
        celd36a.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd36a.BackgroundColor = new BaseColor(221, 235, 247);
        celd36a.HorizontalAlignment = Element.ALIGN_CENTER;
        tsolIng6.AddCell(celd36a);

        PdfPCell celd37 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["CANTON"].ToString(), LetDatpeq));
        celd37.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd37.HorizontalAlignment = Element.ALIGN_CENTER;
        tsolIng6.AddCell(celd37);

        PdfPCell celd37a = new PdfPCell(new Phrase("Ciudad", LetTitulopeqAzul));
        celd37a.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd37a.BackgroundColor = new BaseColor(221, 235, 247);
        celd37a.HorizontalAlignment = Element.ALIGN_CENTER;
        tsolIng6.AddCell(celd37a);

        PdfPCell celd37b = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["CANTON"].ToString(), LetDatpeq));
        celd37b.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd37b.HorizontalAlignment = Element.ALIGN_CENTER;
        tsolIng6.AddCell(celd37b);

        ///datos
        PdfPCell celd38 = new PdfPCell(new Phrase(ddlTipoPropiedadVive.SelectedItem.Text, LetDatpeq));
        celd38.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd38.HorizontalAlignment = Element.ALIGN_CENTER;
        celd38.Colspan = 1;
        tsolIng6.AddCell(celd38);

        PdfPCell celd39 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["TIPO_PROPIEDAD_VIVE"].ToString(), LetDatpeq));
        celd39.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd39.HorizontalAlignment = Element.ALIGN_CENTER;
        tsolIng6.AddCell(celd39);

        PdfPCell celd39a = new PdfPCell(new Phrase("Parroquia", LetTitulopeqAzul));
        celd39a.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd39a.BackgroundColor = new BaseColor(221, 235, 247);
        celd39a.HorizontalAlignment = Element.ALIGN_CENTER;
        tsolIng6.AddCell(celd39a);

        PdfPCell celd39b = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["PARROQUIA"].ToString(), LetDatpeq));
        celd39b.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd39b.HorizontalAlignment = Element.ALIGN_CENTER;
        tsolIng6.AddCell(celd39b);

        PdfPCell celd39c = new PdfPCell(new Phrase("Barrio", LetTitulopeqAzul));
        celd39c.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd39c.BackgroundColor = new BaseColor(221, 235, 247);
        celd39c.HorizontalAlignment = Element.ALIGN_CENTER;
        tsolIng6.AddCell(celd39c);

        PdfPCell celd39d = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["COMUNIDAD"].ToString(), LetDatpeq));
        celd39d.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd39d.HorizontalAlignment = Element.ALIGN_CENTER;
        tsolIng6.AddCell(celd39d);

        PdfPCell celd39e = new PdfPCell(new Phrase(" ", LetDatpeq));
        celd39e.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd39e.BackgroundColor = new BaseColor(221, 235, 247);
        celd39e.HorizontalAlignment = Element.ALIGN_CENTER;
        tsolIng6.AddCell(celd39e);

        PdfPCell celd39f = new PdfPCell(new Phrase(" ", LetDatpeq));
        celd39f.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd39f.BackgroundColor = new BaseColor(221, 235, 247);
        celd39f.HorizontalAlignment = Element.ALIGN_CENTER;
        tsolIng6.AddCell(celd39f);

        PdfPCell celd39g = new PdfPCell(new Phrase("Sector", LetTitulopeqAzul));
        celd39g.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd39g.BackgroundColor = new BaseColor(221, 235, 247);
        celd39g.HorizontalAlignment = Element.ALIGN_CENTER;
        tsolIng6.AddCell(celd39g);

        PdfPCell celd40 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["SECTOR"].ToString(), LetDatpeq));
        celd40.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd40.HorizontalAlignment = Element.ALIGN_LEFT;
        celd40.Colspan = 3;
        tsolIng6.AddCell(celd40);

        ///cabeceras
        PdfPCell celd41 = new PdfPCell(new Phrase("Calle Principal", LetTitulopeqAzul));
        celd41.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd41.BackgroundColor = new BaseColor(221, 235, 247);
        celd41.HorizontalAlignment = Element.ALIGN_CENTER;
        celd41.Colspan = 2;
        tsolIng6.AddCell(celd41);

        PdfPCell celd42 = new PdfPCell(new Phrase("Número", LetTitulopeqAzul));
        celd42.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd42.BackgroundColor = new BaseColor(221, 235, 247);
        celd42.HorizontalAlignment = Element.ALIGN_CENTER;
        celd42.Colspan = 1;
        tsolIng6.AddCell(celd42);

        PdfPCell celd43 = new PdfPCell(new Phrase("Calle Transversal", LetTitulopeqAzul));
        celd43.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd43.BackgroundColor = new BaseColor(221, 235, 247);
        celd43.HorizontalAlignment = Element.ALIGN_CENTER;
        celd43.Colspan = 3;
        tsolIng6.AddCell(celd43);

        ///datos
        PdfPCell celd44 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["CALLE_PRIN"].ToString(), LetDatpeq));
        celd44.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd44.HorizontalAlignment = Element.ALIGN_LEFT;
        celd44.Colspan = 2;
        tsolIng6.AddCell(celd44);

        PdfPCell celd45 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["NUMEROCASA"].ToString(), LetDatpeq));
        celd45.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd45.HorizontalAlignment = Element.ALIGN_LEFT;
        celd45.Colspan = 1;
        tsolIng6.AddCell(celd45);

        PdfPCell celd46 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["CALLE_SECU"].ToString(), LetDatpeq));
        celd46.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd46.HorizontalAlignment = Element.ALIGN_LEFT;
        celd46.Colspan = 3;
        tsolIng6.AddCell(celd46);

        ///cabeceras
        PdfPCell celd47 = new PdfPCell(new Phrase("Referencia del Domicilio", LetTitulopeqAzul));
        celd47.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd47.BackgroundColor = new BaseColor(221, 235, 247);
        celd47.HorizontalAlignment = Element.ALIGN_CENTER;
        celd47.Colspan = 2;
        tsolIng6.AddCell(celd47);

        PdfPCell celd48 = new PdfPCell(new Phrase("Teléfono Fijo", LetTitulopeqAzul));
        celd48.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd48.BackgroundColor = new BaseColor(221, 235, 247);
        celd48.HorizontalAlignment = Element.ALIGN_CENTER;
        celd48.Colspan = 1;
        tsolIng6.AddCell(celd48);

        PdfPCell celd49 = new PdfPCell(new Phrase("Celular", LetTitulopeqAzul));
        celd49.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd49.BackgroundColor = new BaseColor(221, 235, 247);
        celd49.HorizontalAlignment = Element.ALIGN_CENTER;
        celd49.Colspan = 1;
        tsolIng6.AddCell(celd49);

        PdfPCell celd50 = new PdfPCell(new Phrase("Correo electrónico", LetTitulopeqAzul));
        celd50.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd50.BackgroundColor = new BaseColor(221, 235, 247);
        celd50.HorizontalAlignment = Element.ALIGN_CENTER;
        celd50.Colspan = 2;
        tsolIng6.AddCell(celd50);

        ///datos
        PdfPCell celd51 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["SECTOR"].ToString(), LetDatpeq));
        celd51.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd51.HorizontalAlignment = Element.ALIGN_LEFT;
        celd51.Colspan = 2;
        tsolIng6.AddCell(celd51);

        PdfPCell celd52 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["TELEFONO_CONV"].ToString(), LetDatpeq));
        celd52.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd52.HorizontalAlignment = Element.ALIGN_LEFT;
        celd52.Colspan = 1;
        tsolIng6.AddCell(celd52);

        PdfPCell celd53 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["TELEFONO_CEL1"].ToString() + " / " + ds.Tables[0].Rows[0]["TELEFONO_CEL2"].ToString(), LetDatpeq));
        celd53.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd53.HorizontalAlignment = Element.ALIGN_LEFT;
        celd53.Colspan = 1;
        tsolIng6.AddCell(celd53);

        PdfPCell celd54 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["EMAIL"].ToString(), LetDatpeq));
        celd54.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd54.HorizontalAlignment = Element.ALIGN_LEFT;
        celd54.Colspan = 2;
        tsolIng6.AddCell(celd54);

        Doc.Add(tsolIng6);

        PdfPTable tBloq1 = new PdfPTable(20);
        tBloq1.WidthPercentage = 100;
        tBloq1.HorizontalAlignment = 0;
        float[] widthstBloq1 = new float[] { .06f, .06f, .06f, .06f, .06f, .06f, .06f, .06f, .06f, .06f, .06f, .06f, .06f, .06f, .06f, .06f, .06f, .06f, .06f, .07f };
        tBloq1.SetWidths(widthstBloq1);

        PdfPCell celd54a = new PdfPCell(new Phrase("Servicios que Cuenta el Domicilio", LetTitulopeqAzul));
        celd54a.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd54a.BackgroundColor = new BaseColor(221, 235, 247);
        celd54a.HorizontalAlignment = Element.ALIGN_CENTER;
        celd54a.Colspan = 20;
        tBloq1.AddCell(celd54a);

        PdfPCell celd54b = new PdfPCell(new Phrase("Agua", LetDatpeq));
        celd54b.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd54b.HorizontalAlignment = Element.ALIGN_LEFT;
        tBloq1.AddCell(celd54b);

        PdfPCell celd54c = new PdfPCell(new Phrase(" ", LetDatpeq));
        celd54c.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd54c.HorizontalAlignment = Element.ALIGN_LEFT;
        tBloq1.AddCell(celd54c);

        PdfPCell celd54d = new PdfPCell(new Phrase("Luz", LetDatpeq));
        celd54d.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd54d.HorizontalAlignment = Element.ALIGN_LEFT;
        tBloq1.AddCell(celd54d);

        PdfPCell celd54e = new PdfPCell(new Phrase(" ", LetDatpeq));
        celd54e.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd54e.HorizontalAlignment = Element.ALIGN_LEFT;
        tBloq1.AddCell(celd54e);

        PdfPCell celd54f = new PdfPCell(new Phrase("Teléfono", LetDatpeq));
        celd54f.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd54f.HorizontalAlignment = Element.ALIGN_LEFT;
        celd54f.Colspan = 2;
        tBloq1.AddCell(celd54f);

        PdfPCell celd54g = new PdfPCell(new Phrase(" ", LetDatpeq));
        celd54g.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd54g.HorizontalAlignment = Element.ALIGN_LEFT;
        tBloq1.AddCell(celd54g);

        PdfPCell celd54h = new PdfPCell(new Phrase("Alcatarillado", LetDatpeq));
        celd54h.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd54h.HorizontalAlignment = Element.ALIGN_LEFT;
        celd54h.Colspan = 2;
        tBloq1.AddCell(celd54h);

        PdfPCell celd54i = new PdfPCell(new Phrase(" ", LetDatpeq));
        celd54i.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd54i.HorizontalAlignment = Element.ALIGN_LEFT;
        tBloq1.AddCell(celd54i);

        PdfPCell celd54j = new PdfPCell(new Phrase("Internet", LetDatpeq));
        celd54j.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd54j.HorizontalAlignment = Element.ALIGN_LEFT;
        celd54j.Colspan = 2;
        tBloq1.AddCell(celd54j);

        PdfPCell celd54k = new PdfPCell(new Phrase(" ", LetDatpeq));
        celd54k.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd54k.HorizontalAlignment = Element.ALIGN_LEFT;
        tBloq1.AddCell(celd54k);

        PdfPCell celd54l = new PdfPCell(new Phrase("TV Pagada", LetDatpeq));
        celd54l.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd54l.HorizontalAlignment = Element.ALIGN_LEFT;
        celd54l.Colspan = 2;
        tBloq1.AddCell(celd54l);

        PdfPCell celd54m = new PdfPCell(new Phrase(" ", LetDatpeq));
        celd54m.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd54m.HorizontalAlignment = Element.ALIGN_LEFT;
        tBloq1.AddCell(celd54m);

        PdfPCell celd54n = new PdfPCell(new Phrase("Otros", LetDatpeq));
        celd54n.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd54n.HorizontalAlignment = Element.ALIGN_LEFT;
        tBloq1.AddCell(celd54n);

        PdfPCell celd54o = new PdfPCell(new Phrase(" ", LetDatpeq));
        celd54o.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd54o.HorizontalAlignment = Element.ALIGN_LEFT;
        celd54o.Colspan = 3;
        tBloq1.AddCell(celd54o);

        PdfPCell celd54p = new PdfPCell(new Phrase("2.1.1- CROQUIS DE DOMICILIO O RESIDENCIA DEL TRABAJADOR O TRABAJADORA", LetTitulopeqBlanco));
        celd54p.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd54p.BackgroundColor = new BaseColor(0, 100, 191);
        celd54p.HorizontalAlignment = Element.ALIGN_CENTER;
        celd54p.Colspan = 20;
        tBloq1.AddCell(celd54p);

        for (int i = 1; i < 20; i++)
        {
            PdfPCell celblq1 = new PdfPCell(new Phrase(" ", LetDatpeq));
            celblq1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celblq1.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq1.AddCell(celblq1);

            PdfPCell celblq2 = new PdfPCell(new Phrase(" ", LetDatpeq));
            celblq2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celblq2.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq1.AddCell(celblq2);

            PdfPCell celblq3 = new PdfPCell(new Phrase(" ", LetDatpeq));
            celblq3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celblq3.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq1.AddCell(celblq3);

            PdfPCell celblq4 = new PdfPCell(new Phrase(" ", LetDatpeq));
            celblq4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celblq4.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq1.AddCell(celblq4);

            PdfPCell celblq5 = new PdfPCell(new Phrase(" ", LetDatpeq));
            celblq5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celblq5.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq1.AddCell(celblq5);

            PdfPCell celblq6 = new PdfPCell(new Phrase(" ", LetDatpeq));
            celblq6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celblq6.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq1.AddCell(celblq6);

            PdfPCell celblq7 = new PdfPCell(new Phrase(" ", LetDatpeq));
            celblq7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celblq7.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq1.AddCell(celblq7);

            PdfPCell celblq8 = new PdfPCell(new Phrase(" ", LetDatpeq));
            celblq8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celblq8.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq1.AddCell(celblq8);

            PdfPCell celblq9 = new PdfPCell(new Phrase(" ", LetDatpeq));
            celblq9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celblq9.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq1.AddCell(celblq9);

            PdfPCell celblq10 = new PdfPCell(new Phrase(" ", LetDatpeq));
            celblq10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celblq10.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq1.AddCell(celblq10);

            PdfPCell celblq11 = new PdfPCell(new Phrase(" ", LetDatpeq));
            celblq11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celblq11.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq1.AddCell(celblq11);

            PdfPCell celblq12 = new PdfPCell(new Phrase(" ", LetDatpeq));
            celblq12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celblq12.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq1.AddCell(celblq12);

            PdfPCell celblq13 = new PdfPCell(new Phrase(" ", LetDatpeq));
            celblq13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celblq13.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq1.AddCell(celblq13);

            PdfPCell celblq14 = new PdfPCell(new Phrase(" ", LetDatpeq));
            celblq14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celblq14.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq1.AddCell(celblq14);

            PdfPCell celblq15 = new PdfPCell(new Phrase(" ", LetDatpeq));
            celblq15.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celblq15.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq1.AddCell(celblq15);

            PdfPCell celblq16 = new PdfPCell(new Phrase(" ", LetDatpeq));
            celblq16.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celblq16.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq1.AddCell(celblq16);

            PdfPCell celblq17 = new PdfPCell(new Phrase(" ", LetDatpeq));
            celblq17.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celblq17.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq1.AddCell(celblq17);

            PdfPCell celblq18 = new PdfPCell(new Phrase(" ", LetDatpeq));
            celblq18.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celblq18.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq1.AddCell(celblq18);

            PdfPCell celblq19 = new PdfPCell(new Phrase(" ", LetDatpeq));
            celblq19.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celblq19.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq1.AddCell(celblq19);

            PdfPCell celblq20 = new PdfPCell(new Phrase(" ", LetDatpeq));
            celblq20.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celblq20.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq1.AddCell(celblq20);
        }
        Doc.Add(tBloq1);

        PdfPTable tBloq2 = new PdfPTable(5);
        tBloq2.WidthPercentage = 100;
        tBloq2.HorizontalAlignment = 0;
        float[] widthstBloq2 = new float[] { .1f, .3f, /*.1f, */.1f, .1f, .2f };
        tBloq2.SetWidths(widthstBloq2);


        PdfPCell celblq21 = new PdfPCell(new Phrase("2.2- FORMACIÓN ACADÉMICA DEL TRABAJADOR O TRABAJADORA", LetTitulopeqBlanco));
        celblq21.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celblq21.BackgroundColor = new BaseColor(0, 100, 191);
        celblq21.HorizontalAlignment = Element.ALIGN_CENTER;
        celblq21.Colspan = 6;
        tBloq2.AddCell(celblq21);

        ///cabeceras
        PdfPCell cbDos = new PdfPCell(new Phrase("Nivel de instrucción", LetTitulopeqAzul));
        cbDos.BorderColor = iTextSharp.text.BaseColor.BLACK;
        cbDos.BackgroundColor = new BaseColor(221, 235, 247);
        cbDos.HorizontalAlignment = Element.ALIGN_CENTER;
        tBloq2.AddCell(cbDos);

        PdfPCell cbDos1 = new PdfPCell(new Phrase("Nombre de la institución", LetTitulopeqAzul));
        cbDos1.BorderColor = iTextSharp.text.BaseColor.BLACK;
        cbDos1.BackgroundColor = new BaseColor(221, 235, 247);
        cbDos1.HorizontalAlignment = Element.ALIGN_CENTER;
        tBloq2.AddCell(cbDos1);

        //PdfPCell cbDos2 = new PdfPCell(new Phrase("País", LetTitulopeqAzul));
        //cbDos2.BorderColor = iTextSharp.text.BaseColor.BLACK;
        //cbDos2.BackgroundColor = new BaseColor(221, 235, 247);
        //cbDos2.HorizontalAlignment = Element.ALIGN_CENTER;
        //tBloq2.AddCell(cbDos2);

        PdfPCell cbDos3 = new PdfPCell(new Phrase("Fecha Inicio", LetTitulopeqAzul));
        cbDos3.BorderColor = iTextSharp.text.BaseColor.BLACK;
        cbDos3.BackgroundColor = new BaseColor(221, 235, 247);
        cbDos3.HorizontalAlignment = Element.ALIGN_CENTER;
        tBloq2.AddCell(cbDos3);

        PdfPCell cbDos4 = new PdfPCell(new Phrase("Fecha de Graduación", LetTitulopeqAzul));
        cbDos4.BorderColor = iTextSharp.text.BaseColor.BLACK;
        cbDos4.BackgroundColor = new BaseColor(221, 235, 247);
        cbDos4.HorizontalAlignment = Element.ALIGN_CENTER;
        tBloq2.AddCell(cbDos4);

        PdfPCell cbDos4a = new PdfPCell(new Phrase("Titulo obtenido (En caso de estar cursando estudio en cualquiera de estos niveles, colocar la frase En Curso)", LetTitulopeqAzul));
        cbDos4a.BorderColor = iTextSharp.text.BaseColor.BLACK;
        cbDos4a.BackgroundColor = new BaseColor(221, 235, 247);
        cbDos4a.HorizontalAlignment = Element.ALIGN_CENTER;
        cbDos4a.Rowspan = 2;
        tBloq2.AddCell(cbDos4a);

        ///datos estudios primarios
        ///
        if (ds1.Tables[0].Rows.Count != 0)
        {

            PdfPCell cbDos5 = new PdfPCell(new Phrase(" Primaria ", letravalor));
            cbDos5.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbDos5.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq2.AddCell(cbDos5);

            PdfPCell cbDos6 = new PdfPCell(new Phrase(ds1.Tables[0].Rows[0]["PRIMARIA_NOMBRE_INST"].ToString(), letravalor));
            cbDos6.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbDos6.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq2.AddCell(cbDos6);

            //PdfPCell cbDos7 = new PdfPCell(new Phrase(ds1.Tables[0].Rows[0]["pais_prim"].ToString(), letravalor));
            //cbDos7.BorderColor = new BaseColor(0, 100, 191);
            //cbDos7.HorizontalAlignment = Element.ALIGN_LEFT;
            //tBloq2.AddCell(cbDos7);

            PdfPCell cbDos8 = new PdfPCell(new Phrase(Convert.ToDateTime(ds1.Tables[0].Rows[0]["primaria_fecha_ini"].ToString()).ToString("dd/MM/yyyy"), letravalor));
            cbDos8.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbDos8.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq2.AddCell(cbDos8);

            PdfPCell cbDos9 = new PdfPCell(new Phrase(Convert.ToDateTime(ds1.Tables[0].Rows[0]["primaria_fecha_fin"].ToString()).ToString("dd/MM/yyyy"), letravalor));
            cbDos9.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbDos9.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq2.AddCell(cbDos9);

        }
        else
        {
            PdfPCell cbDos5 = new PdfPCell(new Phrase(" ", letravalor));
            cbDos5.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbDos5.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq2.AddCell(cbDos5);

            PdfPCell cbDos6 = new PdfPCell(new Phrase(" ", letravalor));
            cbDos6.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbDos6.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq2.AddCell(cbDos6);

            //PdfPCell cbDos7 = new PdfPCell(new Phrase(ds1.Tables[0].Rows[0]["pais_prim"].ToString(), letravalor));
            //cbDos7.BorderColor = new BaseColor(0, 100, 191);
            //cbDos7.HorizontalAlignment = Element.ALIGN_LEFT;
            //tBloq2.AddCell(cbDos7);

            PdfPCell cbDos8 = new PdfPCell(new Phrase(" ", letravalor));
            cbDos8.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbDos8.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq2.AddCell(cbDos8);

            PdfPCell cbDos9 = new PdfPCell(new Phrase(" ", letravalor));
            cbDos9.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbDos9.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq2.AddCell(cbDos9);

        }

        /// Estudios Secundarios
        if (ds1.Tables[0].Rows.Count != 0)
        {

            PdfPCell cbDos10 = new PdfPCell(new Phrase(" Secundaria ", letravalor));
            cbDos10.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbDos10.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq2.AddCell(cbDos10);

            PdfPCell cbDos11 = new PdfPCell(new Phrase(ds1.Tables[0].Rows[0]["SECUNDARIA_NOMBRE_INST"].ToString(), letravalor));
            cbDos11.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbDos11.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq2.AddCell(cbDos11);

            //PdfPCell cbDos12 = new PdfPCell(new Phrase(ds1.Tables[0].Rows[0]["pais_prim"].ToString(), letravalor));
            //cbDos12.BorderColor = new BaseColor(0, 100, 191);
            //cbDos12.HorizontalAlignment = Element.ALIGN_LEFT;
            //tBloq2.AddCell(cbDos12);

            PdfPCell cbDos13 = new PdfPCell(new Phrase(Convert.ToDateTime(ds1.Tables[0].Rows[0]["secundaria_fecha_ini"].ToString()).ToString("dd/MM/yyyy"), letravalor));
            cbDos13.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbDos13.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq2.AddCell(cbDos13);

            PdfPCell cbDos14 = new PdfPCell(new Phrase(Convert.ToDateTime(ds1.Tables[0].Rows[0]["secundaria_fecha_fin"].ToString()).ToString("dd/MM/yyyy"), letravalor));
            cbDos14.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbDos14.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq2.AddCell(cbDos14);

            PdfPCell cbDos15 = new PdfPCell(new Phrase(ds1.Tables[0].Rows[0]["secundaria_titulo"].ToString(), letravalor));
            cbDos15.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbDos15.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq2.AddCell(cbDos15);
        }
        else
        {
            PdfPCell cbDos10 = new PdfPCell(new Phrase("  ", letravalor));
            cbDos10.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbDos10.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq2.AddCell(cbDos10);

            PdfPCell cbDos11 = new PdfPCell(new Phrase(" ", letravalor));
            cbDos11.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbDos11.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq2.AddCell(cbDos11);

            //PdfPCell cbDos12 = new PdfPCell(new Phrase(ds1.Tables[0].Rows[0]["pais_prim"].ToString(), letravalor));
            //cbDos12.BorderColor = new BaseColor(0, 100, 191);
            //cbDos12.HorizontalAlignment = Element.ALIGN_LEFT;
            //tBloq2.AddCell(cbDos12);

            PdfPCell cbDos13 = new PdfPCell(new Phrase(" ", letravalor));
            cbDos13.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbDos13.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq2.AddCell(cbDos13);

            PdfPCell cbDos14 = new PdfPCell(new Phrase(" ", letravalor));
            cbDos14.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbDos14.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq2.AddCell(cbDos14);

            PdfPCell cbDos15 = new PdfPCell(new Phrase(" ", letravalor));
            cbDos15.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbDos15.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq2.AddCell(cbDos15);
        }

        /// estudios Superiores tSAniosEstSup
        if (ds2.Tables[0].Rows.Count != 0)
        {
            for (int i = 0; i < ds2.Tables[0].Rows.Count; i++)
            {

                PdfPCell cbDos16 = new PdfPCell(new Phrase(" Superior ", letravalor));
                cbDos16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cbDos16.HorizontalAlignment = Element.ALIGN_LEFT;
                tBloq2.AddCell(cbDos16);

                PdfPCell cbDos17 = new PdfPCell(new Phrase(ds2.Tables[0].Rows[i]["INSTITUCION"].ToString(), letravalor));
                cbDos17.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cbDos17.HorizontalAlignment = Element.ALIGN_LEFT;
                tBloq2.AddCell(cbDos17);

                PdfPCell cbDos19 = new PdfPCell(new Phrase(Convert.ToDateTime(ds2.Tables[0].Rows[i]["fecha_ini"].ToString()).ToString("dd/MM/yyyy"), letravalor));
                cbDos19.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cbDos19.HorizontalAlignment = Element.ALIGN_LEFT;
                tBloq2.AddCell(cbDos19);

                PdfPCell cbDos20 = new PdfPCell(new Phrase(Convert.ToDateTime(ds2.Tables[0].Rows[i]["fecha_fin"].ToString()).ToString("dd/MM/yyyy"), letravalor));
                cbDos20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cbDos20.HorizontalAlignment = Element.ALIGN_LEFT;
                tBloq2.AddCell(cbDos20);

                PdfPCell cbDos21 = new PdfPCell(new Phrase(ds2.Tables[0].Rows[i]["TITULO"].ToString(), letravalor));
                cbDos21.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cbDos21.HorizontalAlignment = Element.ALIGN_LEFT;
                tBloq2.AddCell(cbDos21);
            }
        }
        else
        {
            PdfPCell cbDos16 = new PdfPCell(new Phrase(" ", letravalor));
            cbDos16.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbDos16.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq2.AddCell(cbDos16);

            PdfPCell cbDos17 = new PdfPCell(new Phrase(" ", letravalor));
            cbDos17.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbDos17.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq2.AddCell(cbDos17);

            PdfPCell cbDos19 = new PdfPCell(new Phrase(" ", letravalor));
            cbDos19.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbDos19.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq2.AddCell(cbDos19);

            PdfPCell cbDos20 = new PdfPCell(new Phrase(" ", letravalor));
            cbDos20.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbDos20.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq2.AddCell(cbDos20);

            PdfPCell cbDos21 = new PdfPCell(new Phrase(" ", letravalor));
            cbDos21.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbDos21.HorizontalAlignment = Element.ALIGN_LEFT;
            tBloq2.AddCell(cbDos21);
        }

        Doc.Add(tBloq2);

        if (ddlEstadoCivil.SelectedValue.Trim().Equals("1") || ddlEstadoCivil.SelectedValue.Trim().Equals("5"))
        {
            PdfPTable tBloq3 = new PdfPTable(7);
            tBloq3.WidthPercentage = 100;
            tBloq3.HorizontalAlignment = 0;
            float[] widthstBloq3 = new float[] { .1f, .2f, .2f, .1f, .1f, .1f, .1f };
            tBloq3.SetWidths(widthstBloq3);


            PdfPCell cbTres0 = new PdfPCell(new Phrase("3- DATOS DE CÓNYUGE O CONVIVIENTE (Si aplica)", LetTitulopeqBlanco));
            cbTres0.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres0.BackgroundColor = new BaseColor(0, 100, 191);
            cbTres0.HorizontalAlignment = Element.ALIGN_CENTER;
            cbTres0.Colspan = 7;
            tBloq3.AddCell(cbTres0);


            ///cabeceras
            PdfPCell cbTres1 = new PdfPCell(new Phrase("Cédula de Identidad", LetTitulopeqAzul));
            cbTres1.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres1.BackgroundColor = new BaseColor(221, 235, 247);
            cbTres1.HorizontalAlignment = Element.ALIGN_CENTER;
            tBloq3.AddCell(cbTres1);

            PdfPCell cbTres2 = new PdfPCell(new Phrase("Nombres completos", LetTitulopeqAzul));
            cbTres2.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres2.BackgroundColor = new BaseColor(221, 235, 247);
            cbTres2.HorizontalAlignment = Element.ALIGN_CENTER;
            cbTres2.Colspan = 2;
            tBloq3.AddCell(cbTres2);

            PdfPCell cbTres3 = new PdfPCell(new Phrase("Fecha Nacimiento", LetTitulopeqAzul));
            cbTres3.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres3.BackgroundColor = new BaseColor(221, 235, 247);
            cbTres3.HorizontalAlignment = Element.ALIGN_CENTER;
            tBloq3.AddCell(cbTres3);

            PdfPCell cbTres4 = new PdfPCell(new Phrase("Estado Civil", LetTitulopeqAzul));
            cbTres4.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres4.BackgroundColor = new BaseColor(221, 235, 247);
            cbTres4.HorizontalAlignment = Element.ALIGN_CENTER;
            tBloq3.AddCell(cbTres4);

            PdfPCell cbTres5 = new PdfPCell(new Phrase("Tipo Sangre", LetTitulopeqAzul));
            cbTres5.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres5.BackgroundColor = new BaseColor(221, 235, 247);
            cbTres5.HorizontalAlignment = Element.ALIGN_CENTER;
            tBloq3.AddCell(cbTres5);

            PdfPCell cbTres6 = new PdfPCell(new Phrase("Discapacidad", LetTitulopeqAzul));
            cbTres6.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres6.BackgroundColor = new BaseColor(221, 235, 247);
            cbTres6.HorizontalAlignment = Element.ALIGN_CENTER;
            tBloq3.AddCell(cbTres6);

            ///datos
            PdfPCell cbTres7 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["NUMERO_ID_CONY"].ToString(), letravalor));
            cbTres7.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres7.HorizontalAlignment = Element.ALIGN_CENTER;
            tBloq3.AddCell(cbTres7);

            PdfPCell cbTres8 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["MCLI_APELLIDOS_CONY"].ToString() + " " + ds.Tables[0].Rows[0]["MCLI_NOMBRES_CONY"].ToString(), letravalor));
            cbTres8.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres8.HorizontalAlignment = Element.ALIGN_CENTER;
            cbTres8.Colspan = 2;
            tBloq3.AddCell(cbTres8);

            PdfPCell cbTres9 = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[0].Rows[0]["MCLI_FECNACI_CONY"].ToString()).ToString("dd/mm/yyyy"), letravalor));
            cbTres9.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres9.HorizontalAlignment = Element.ALIGN_CENTER;
            tBloq3.AddCell(cbTres9);

            PdfPCell cbTres10 = new PdfPCell(new Phrase(ddlEstadoCivil.SelectedItem.Text, letravalor));
            cbTres10.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres10.HorizontalAlignment = Element.ALIGN_CENTER;
            tBloq3.AddCell(cbTres10);

            PdfPCell cbTres11 = new PdfPCell(new Phrase(" ", letravalor));
            cbTres11.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres11.HorizontalAlignment = Element.ALIGN_CENTER;
            tBloq3.AddCell(cbTres11);

            PdfPCell cbTres12 = new PdfPCell(new Phrase(" ", letravalor));
            cbTres12.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres12.HorizontalAlignment = Element.ALIGN_CENTER;
            tBloq3.AddCell(cbTres12);

            ///cabeceras
            ///
            PdfPCell cbTres13 = new PdfPCell(new Phrase("Nivel de Educación", LetTitulopeqAzul));
            cbTres13.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres13.BackgroundColor = new BaseColor(221, 235, 247);
            cbTres13.HorizontalAlignment = Element.ALIGN_CENTER;
            cbTres13.Colspan = 2;
            tBloq3.AddCell(cbTres13);

            PdfPCell cbTres14 = new PdfPCell(new Phrase("Titulo Obtenido", LetTitulopeqAzul));
            cbTres14.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres14.BackgroundColor = new BaseColor(221, 235, 247);
            cbTres14.HorizontalAlignment = Element.ALIGN_CENTER;
            cbTres14.Colspan = 2;
            tBloq3.AddCell(cbTres14);

            PdfPCell cbTres15 = new PdfPCell(new Phrase("Profesión", LetTitulopeqAzul));
            cbTres15.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres15.BackgroundColor = new BaseColor(221, 235, 247);
            cbTres15.HorizontalAlignment = Element.ALIGN_CENTER;
            cbTres15.Colspan = 2;
            tBloq3.AddCell(cbTres15);

            PdfPCell cbTres16 = new PdfPCell(new Phrase("Ocupación o Cargo", LetTitulopeqAzul));
            cbTres16.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres16.BackgroundColor = new BaseColor(221, 235, 247);
            cbTres16.HorizontalAlignment = Element.ALIGN_CENTER;
            tBloq3.AddCell(cbTres16);


            ///datos
            PdfPCell cbTres17 = new PdfPCell(new Phrase(ddlInstruccionCony.SelectedItem.Text, letravalor));
            cbTres17.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres17.HorizontalAlignment = Element.ALIGN_CENTER;
            cbTres17.Colspan = 2;
            tBloq3.AddCell(cbTres17);

            PdfPCell cbTres18 = new PdfPCell(new Phrase(ddlProfCony.SelectedItem.Text, letravalor));
            cbTres18.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres18.HorizontalAlignment = Element.ALIGN_CENTER;
            cbTres18.Colspan = 2;
            tBloq3.AddCell(cbTres18);

            PdfPCell cbTres19 = new PdfPCell(new Phrase(ddlProfCony.SelectedItem.Text, letravalor));
            cbTres19.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres19.HorizontalAlignment = Element.ALIGN_CENTER;
            cbTres19.Colspan = 2;
            tBloq3.AddCell(cbTres19);

            PdfPCell cbTres20 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["CARGO_CONY"].ToString(), letravalor));
            cbTres20.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres20.HorizontalAlignment = Element.ALIGN_CENTER;
            tBloq3.AddCell(cbTres20);

            Doc.Add(tBloq3);
        }
        else
        {
            PdfPTable tBloq3 = new PdfPTable(7);
            tBloq3.WidthPercentage = 100;
            tBloq3.HorizontalAlignment = 0;
            float[] widthstBloq3 = new float[] { .1f, .2f, .2f, .1f, .1f, .1f, .1f };
            tBloq3.SetWidths(widthstBloq3);


            PdfPCell cbTres0 = new PdfPCell(new Phrase("3- DATOS DE CÓNYUGE O CONVIVIENTE (Si aplica)", LetTitulopeqBlanco));
            cbTres0.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres0.BackgroundColor = new BaseColor(0, 100, 191);
            cbTres0.HorizontalAlignment = Element.ALIGN_CENTER;
            cbTres0.Colspan = 7;
            tBloq3.AddCell(cbTres0);


            ///cabeceras
            PdfPCell cbTres1 = new PdfPCell(new Phrase("Cédula de Identidad", LetTitulopeqAzul));
            cbTres1.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres1.BackgroundColor = new BaseColor(221, 235, 247);
            cbTres1.HorizontalAlignment = Element.ALIGN_CENTER;
            tBloq3.AddCell(cbTres1);

            PdfPCell cbTres2 = new PdfPCell(new Phrase("Nombres completos", LetTitulopeqAzul));
            cbTres2.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres2.BackgroundColor = new BaseColor(221, 235, 247);
            cbTres2.HorizontalAlignment = Element.ALIGN_CENTER;
            cbTres2.Colspan = 2;
            tBloq3.AddCell(cbTres2);

            PdfPCell cbTres3 = new PdfPCell(new Phrase("Fecha Nacimiento", LetTitulopeqAzul));
            cbTres3.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres3.BackgroundColor = new BaseColor(221, 235, 247);
            cbTres3.HorizontalAlignment = Element.ALIGN_CENTER;
            tBloq3.AddCell(cbTres3);

            PdfPCell cbTres4 = new PdfPCell(new Phrase("Estado Civil", LetTitulopeqAzul));
            cbTres4.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres4.BackgroundColor = new BaseColor(221, 235, 247);
            cbTres4.HorizontalAlignment = Element.ALIGN_CENTER;
            tBloq3.AddCell(cbTres4);

            PdfPCell cbTres5 = new PdfPCell(new Phrase("Tipo Sangre", LetTitulopeqAzul));
            cbTres5.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres5.BackgroundColor = new BaseColor(221, 235, 247);
            cbTres5.HorizontalAlignment = Element.ALIGN_CENTER;
            tBloq3.AddCell(cbTres5);

            PdfPCell cbTres6 = new PdfPCell(new Phrase("Discapacidad", LetTitulopeqAzul));
            cbTres6.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres6.BackgroundColor = new BaseColor(221, 235, 247);
            cbTres6.HorizontalAlignment = Element.ALIGN_CENTER;
            tBloq3.AddCell(cbTres6);

            ///datos
            PdfPCell cbTres7 = new PdfPCell(new Phrase(" ", letravalor));
            cbTres7.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres7.HorizontalAlignment = Element.ALIGN_CENTER;
            tBloq3.AddCell(cbTres7);

            PdfPCell cbTres8 = new PdfPCell(new Phrase(" ", letravalor));
            cbTres8.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres8.HorizontalAlignment = Element.ALIGN_CENTER;
            cbTres8.Colspan = 2;
            tBloq3.AddCell(cbTres8);

            PdfPCell cbTres9 = new PdfPCell(new Phrase(" ", letravalor));
            cbTres9.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres9.HorizontalAlignment = Element.ALIGN_CENTER;
            tBloq3.AddCell(cbTres9);

            PdfPCell cbTres10 = new PdfPCell(new Phrase(" ", letravalor));
            cbTres10.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres10.HorizontalAlignment = Element.ALIGN_CENTER;
            tBloq3.AddCell(cbTres10);

            PdfPCell cbTres11 = new PdfPCell(new Phrase(" ", letravalor));
            cbTres11.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres11.HorizontalAlignment = Element.ALIGN_CENTER;
            tBloq3.AddCell(cbTres11);

            PdfPCell cbTres12 = new PdfPCell(new Phrase(" ", letravalor));
            cbTres12.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres12.HorizontalAlignment = Element.ALIGN_CENTER;
            tBloq3.AddCell(cbTres12);

            ///cabeceras
            ///
            PdfPCell cbTres13 = new PdfPCell(new Phrase("Nivel de Educación", LetTitulopeqAzul));
            cbTres13.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres13.BackgroundColor = new BaseColor(221, 235, 247);
            cbTres13.HorizontalAlignment = Element.ALIGN_CENTER;
            cbTres13.Colspan = 2;
            tBloq3.AddCell(cbTres13);

            PdfPCell cbTres14 = new PdfPCell(new Phrase("Titulo Obtenido", LetTitulopeqAzul));
            cbTres14.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres14.BackgroundColor = new BaseColor(221, 235, 247);
            cbTres14.HorizontalAlignment = Element.ALIGN_CENTER;
            cbTres14.Colspan = 2;
            tBloq3.AddCell(cbTres14);

            PdfPCell cbTres15 = new PdfPCell(new Phrase("Profesión", LetTitulopeqAzul));
            cbTres15.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres15.BackgroundColor = new BaseColor(221, 235, 247);
            cbTres15.HorizontalAlignment = Element.ALIGN_CENTER;
            cbTres15.Colspan = 2;
            tBloq3.AddCell(cbTres15);

            PdfPCell cbTres16 = new PdfPCell(new Phrase("Ocupación o Cargo", LetTitulopeqAzul));
            cbTres16.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres16.BackgroundColor = new BaseColor(221, 235, 247);
            cbTres16.HorizontalAlignment = Element.ALIGN_CENTER;
            tBloq3.AddCell(cbTres16);


            ///datos
            PdfPCell cbTres17 = new PdfPCell(new Phrase(" ", letravalor));
            cbTres17.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres17.HorizontalAlignment = Element.ALIGN_CENTER;
            cbTres17.Colspan = 2;
            tBloq3.AddCell(cbTres17);

            PdfPCell cbTres18 = new PdfPCell(new Phrase(" ", letravalor));
            cbTres18.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres18.HorizontalAlignment = Element.ALIGN_CENTER;
            cbTres18.Colspan = 2;
            tBloq3.AddCell(cbTres18);

            PdfPCell cbTres19 = new PdfPCell(new Phrase(" ", letravalor));
            cbTres19.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres19.HorizontalAlignment = Element.ALIGN_CENTER;
            cbTres19.Colspan = 2;
            tBloq3.AddCell(cbTres19);

            PdfPCell cbTres20 = new PdfPCell(new Phrase(" ", letravalor));
            cbTres20.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres20.HorizontalAlignment = Element.ALIGN_CENTER;
            tBloq3.AddCell(cbTres20);

            Doc.Add(tBloq3);

        }


        try
        {
            PdfPTable tBloq4 = new PdfPTable(5);
            tBloq4.WidthPercentage = 100;
            tBloq4.HorizontalAlignment = 0;
            float[] widthstBloq4 = new float[] { .1f, .3f, .1f, .1f, .1f };
            tBloq4.SetWidths(widthstBloq4);


            if (dsCargasF.Tables[0].Rows.Count != 0)
            {
                PdfPCell cbTres0 = new PdfPCell(new Phrase("3.1- DATOS DE LOS HIJOS (Si aplica)", LetTitulopeqBlanco));
                cbTres0.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cbTres0.BackgroundColor = new BaseColor(0, 100, 191);
                cbTres0.HorizontalAlignment = Element.ALIGN_CENTER;
                cbTres0.Colspan = 5;
                tBloq4.AddCell(cbTres0);

                ///cabeceras
                PdfPCell celd84 = new PdfPCell(new Phrase("Cédula de Identidad", LetTitulopeqAzul));
                celd84.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd84.BackgroundColor = new BaseColor(221, 235, 247);
                celd84.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq4.AddCell(celd84);

                PdfPCell celd85 = new PdfPCell(new Phrase("Nombres Completos", LetTitulopeqAzul));
                celd85.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd85.BackgroundColor = new BaseColor(221, 235, 247);
                celd85.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq4.AddCell(celd85);

                PdfPCell celd86 = new PdfPCell(new Phrase("Lugar y Fecha Nacimiento", LetTitulopeqAzul));
                celd86.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd86.BackgroundColor = new BaseColor(221, 235, 247);
                celd86.HorizontalAlignment = Element.ALIGN_CENTER;
                celd86.Colspan = 2;
                tBloq4.AddCell(celd86);

                //PdfPCell celd87 = new PdfPCell(new Phrase("Edad", LetTitulopeqAzul));
                //celd87.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celd87.BackgroundColor = new BaseColor(221, 235, 247);
                //celd87.HorizontalAlignment = Element.ALIGN_CENTER;
                //tBloq4.AddCell(celd87);

                PdfPCell celd88 = new PdfPCell(new Phrase("Parentesco", LetTitulopeqAzul));
                celd88.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd88.BackgroundColor = new BaseColor(221, 235, 247);
                celd88.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq4.AddCell(celd88);


                //dtn.Tables[0].Rows[0]["CARGAS_FAMILIARES"].ToString()
                for (int i = 0; i < dsCargasF.Tables[0].Rows.Count; i++)
                {

                    ///datos
                    PdfPCell celd89 = new PdfPCell(new Phrase(dsCargasF.Tables[0].Rows[i]["NUMERO_IDENTIFICACION"].ToString(), letravalor));
                    celd89.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd89.HorizontalAlignment = Element.ALIGN_CENTER;
                    tBloq4.AddCell(celd89);

                    PdfPCell celd90 = new PdfPCell(new Phrase(dsCargasF.Tables[0].Rows[i]["APELLIDO_PAT"].ToString()
                                                                  + " " + dsCargasF.Tables[0].Rows[i]["APELLIDO_MAT"].ToString()
                                                                  + " " + dsCargasF.Tables[0].Rows[i]["NOMBRES"].ToString(), letravalor));
                    celd90.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd90.HorizontalAlignment = Element.ALIGN_CENTER;
                    tBloq4.AddCell(celd90);

                    PdfPCell celd91 = new PdfPCell(new Phrase(dsCargasF.Tables[0].Rows[i]["DESCRIP_LUGAR_NACIMIENTO"].ToString() + ", " + Convert.ToDateTime(dsCargasF.Tables[0].Rows[i]["FECHA_NACIMIENTO"].ToString()).ToShortDateString(), letravalor));
                    celd91.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd91.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd91.Colspan = 2;
                    tBloq4.AddCell(celd91);

                    //PdfPCell celd92 = new PdfPCell(new Phrase(Convert.ToDateTime(dsCargasF.Tables[0].Rows[i]["FECHA_NACIMIENTO"].ToString()).ToShortDateString(), letravalor));
                    //celd92.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    //celd92.HorizontalAlignment = Element.ALIGN_CENTER;
                    //tBloq4.AddCell(celd92);

                    PdfPCell celd93 = new PdfPCell(new Phrase(dsCargasF.Tables[0].Rows[i]["OBSERVACIONES"].ToString(), letravalor));
                    celd93.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd93.HorizontalAlignment = Element.ALIGN_CENTER;
                    tBloq4.AddCell(celd93);

                }
                Doc.Add(tBloq4);
            }
            else
            {
                PdfPCell cbTres0 = new PdfPCell(new Phrase("3.1- DATOS DE LOS HIJOS (Si aplica)", LetTitulopeqBlanco));
                cbTres0.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cbTres0.BackgroundColor = new BaseColor(0, 100, 191);
                cbTres0.HorizontalAlignment = Element.ALIGN_CENTER;
                cbTres0.Colspan = 5;
                tBloq4.AddCell(cbTres0);

                ///cabeceras
                PdfPCell celd84 = new PdfPCell(new Phrase("Cédula de Identidad", LetTitulopeqAzul));
                celd84.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd84.BackgroundColor = new BaseColor(221, 235, 247);
                celd84.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq4.AddCell(celd84);

                PdfPCell celd85 = new PdfPCell(new Phrase("Nombres Completos", LetTitulopeqAzul));
                celd85.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd85.BackgroundColor = new BaseColor(221, 235, 247);
                celd85.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq4.AddCell(celd85);

                PdfPCell celd86 = new PdfPCell(new Phrase("Lugar y Fecha Nacimiento", LetTitulopeqAzul));
                celd86.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd86.BackgroundColor = new BaseColor(221, 235, 247);
                celd86.HorizontalAlignment = Element.ALIGN_CENTER;
                celd86.Colspan = 2;
                tBloq4.AddCell(celd86);

                //PdfPCell celd87 = new PdfPCell(new Phrase("Edad", LetTitulopeqAzul));
                //celd87.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celd87.BackgroundColor = new BaseColor(221, 235, 247);
                //celd87.HorizontalAlignment = Element.ALIGN_CENTER;
                //tBloq4.AddCell(celd87);

                PdfPCell celd88 = new PdfPCell(new Phrase("Parentesco", LetTitulopeqAzul));
                celd88.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd88.BackgroundColor = new BaseColor(221, 235, 247);
                celd88.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq4.AddCell(celd88);

                ///datos
                PdfPCell celd89 = new PdfPCell(new Phrase(" ", letravalor));
                celd89.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd89.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq4.AddCell(celd89);

                PdfPCell celd90 = new PdfPCell(new Phrase(" ", letravalor));
                celd90.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd90.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq4.AddCell(celd90);

                PdfPCell celd91 = new PdfPCell(new Phrase(" ", letravalor));
                celd91.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd91.HorizontalAlignment = Element.ALIGN_CENTER;
                celd91.Colspan = 2;
                tBloq4.AddCell(celd91);

                //PdfPCell celd92 = new PdfPCell(new Phrase(Convert.ToDateTime(dsCargasF.Tables[0].Rows[i]["FECHA_NACIMIENTO"].ToString()).ToShortDateString(), letravalor));
                //celd92.BorderColor = iTextSharp.text.BaseColor.BLACK;
                //celd92.HorizontalAlignment = Element.ALIGN_CENTER;
                //tBloq4.AddCell(celd92);

                PdfPCell celd93 = new PdfPCell(new Phrase(" ", letravalor));
                celd93.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd93.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq4.AddCell(celd93);

                Doc.Add(tBloq4);
            }

        }
        catch { }

        try
        {
            PdfPTable tBloq5 = new PdfPTable(5);
            tBloq5.WidthPercentage = 100;
            tBloq5.HorizontalAlignment = 0;
            float[] widthstBloq5 = new float[] { .3f, .2f, .1f, .1f, .1f };
            tBloq5.SetWidths(widthstBloq5);

            if (dsRefPer.Tables[0].Rows.Count != 0)
            {
                PdfPCell cbTres0 = new PdfPCell(new Phrase("4.- REFERENCIAS PERSONALES", LetTitulopeqBlanco));
                cbTres0.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cbTres0.BackgroundColor = new BaseColor(0, 100, 191);
                cbTres0.HorizontalAlignment = Element.ALIGN_CENTER;
                cbTres0.Colspan = 5;
                tBloq5.AddCell(cbTres0);

                PdfPCell celd95 = new PdfPCell(new Phrase("Detallar referencias de dos familiares que no vivan con usted:", LetTitulopeqAzul));
                celd95.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd95.BackgroundColor = new BaseColor(221, 235, 247);
                celd95.HorizontalAlignment = Element.ALIGN_CENTER;
                celd95.Colspan = 5;
                tBloq5.AddCell(celd95);
                ///cabeceras
                PdfPCell celd95a = new PdfPCell(new Phrase("Nombres Completos del Familiar", LetTitulopeqAzul));
                celd95a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd95a.BackgroundColor = new BaseColor(221, 235, 247);
                celd95a.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq5.AddCell(celd95a);

                PdfPCell celd96 = new PdfPCell(new Phrase("Dirección de Domicilio", LetTitulopeqAzul));
                celd96.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd96.BackgroundColor = new BaseColor(221, 235, 247);
                celd96.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq5.AddCell(celd96);

                PdfPCell celd97 = new PdfPCell(new Phrase("Parentesco", LetTitulopeqAzul));
                celd97.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd97.BackgroundColor = new BaseColor(221, 235, 247);
                celd97.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq5.AddCell(celd97);

                PdfPCell celd97a = new PdfPCell(new Phrase("Lugar de Trabajo", LetTitulopeqAzul));
                celd97a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd97a.BackgroundColor = new BaseColor(221, 235, 247);
                celd97a.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq5.AddCell(celd97a);

                PdfPCell celd97b = new PdfPCell(new Phrase("Teléfono", LetTitulopeqAzul));
                celd97b.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd97b.BackgroundColor = new BaseColor(221, 235, 247);
                celd97b.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq5.AddCell(celd97b);

                for (int i = 0; i < dsRefPer.Tables[0].Rows.Count; i++)
                {
                    ///datos
                    PdfPCell celd98 = new PdfPCell(new Phrase(dsRefPer.Tables[0].Rows[i]["APELLIDO_PAT"].ToString()
                                                              + " " + dsRefPer.Tables[0].Rows[i]["APELLIDO_MAT"].ToString()
                                                              + " " + dsRefPer.Tables[0].Rows[i]["NOMBRES"].ToString(), letravalor));
                    celd98.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd98.HorizontalAlignment = Element.ALIGN_CENTER;
                    tBloq5.AddCell(celd98);

                    PdfPCell celd99 = new PdfPCell(new Phrase(dsRefPer.Tables[0].Rows[i]["DOMICILIO"].ToString(), letravalor));
                    celd99.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd99.HorizontalAlignment = Element.ALIGN_CENTER;
                    tBloq5.AddCell(celd99);

                    PdfPCell celd99a = new PdfPCell(new Phrase(dsRefPer.Tables[0].Rows[i]["DESCRIP_PARENTESCO"].ToString(), letravalor));
                    celd99a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd99a.HorizontalAlignment = Element.ALIGN_CENTER;
                    tBloq5.AddCell(celd99a);


                    PdfPCell celd100 = new PdfPCell(new Phrase(dsRefPer.Tables[0].Rows[i]["DESCRIP_LUGAR_TRABAJO"].ToString(), letravalor));
                    celd100.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd100.HorizontalAlignment = Element.ALIGN_CENTER;
                    tBloq5.AddCell(celd100);

                    PdfPCell celd100a = new PdfPCell(new Phrase(dsRefPer.Tables[0].Rows[i]["TELEFONO"].ToString(), letravalor));
                    celd100a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd100a.HorizontalAlignment = Element.ALIGN_CENTER;
                    tBloq5.AddCell(celd100a);
                }

                Doc.Add(tBloq5);
            }
            else
            {
                PdfPCell cbTres0 = new PdfPCell(new Phrase("4.- REFERENCIAS PERSONALES", LetTitulopeqBlanco));
                cbTres0.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cbTres0.BackgroundColor = new BaseColor(0, 100, 191);
                cbTres0.HorizontalAlignment = Element.ALIGN_CENTER;
                cbTres0.Colspan = 5;
                tBloq5.AddCell(cbTres0);

                PdfPCell celd95 = new PdfPCell(new Phrase("Detallar referencias de dos familiares que no vivan con usted:", LetTitulopeqAzul));
                celd95.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd95.BackgroundColor = new BaseColor(221, 235, 247);
                celd95.HorizontalAlignment = Element.ALIGN_CENTER;
                celd95.Colspan = 5;
                tBloq5.AddCell(celd95);
                ///cabeceras
                PdfPCell celd95a = new PdfPCell(new Phrase("Nombres Completos del Familiar", LetTitulopeqAzul));
                celd95a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd95a.BackgroundColor = new BaseColor(221, 235, 247);
                celd95a.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq5.AddCell(celd95a);

                PdfPCell celd96 = new PdfPCell(new Phrase("Dirección de Domicilio", LetTitulopeqAzul));
                celd96.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd96.BackgroundColor = new BaseColor(221, 235, 247);
                celd96.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq5.AddCell(celd96);

                PdfPCell celd97 = new PdfPCell(new Phrase("Parentesco", LetTitulopeqAzul));
                celd97.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd97.BackgroundColor = new BaseColor(221, 235, 247);
                celd97.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq5.AddCell(celd97);

                PdfPCell celd97a = new PdfPCell(new Phrase("Lugar de Trabajo", LetTitulopeqAzul));
                celd97a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd97a.BackgroundColor = new BaseColor(221, 235, 247);
                celd97a.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq5.AddCell(celd97a);

                PdfPCell celd97b = new PdfPCell(new Phrase("Teléfono", LetTitulopeqAzul));
                celd97b.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd97b.BackgroundColor = new BaseColor(221, 235, 247);
                celd97b.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq5.AddCell(celd97b);

                ///datos
                PdfPCell celd98 = new PdfPCell(new Phrase(" ", letravalor));
                celd98.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd98.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq5.AddCell(celd98);

                PdfPCell celd99 = new PdfPCell(new Phrase(" ", letravalor));
                celd99.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd99.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq5.AddCell(celd99);

                PdfPCell celd99a = new PdfPCell(new Phrase(" ", letravalor));
                celd99a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd99a.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq5.AddCell(celd99a);


                PdfPCell celd100 = new PdfPCell(new Phrase(" ", letravalor));
                celd100.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd100.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq5.AddCell(celd100);

                PdfPCell celd100a = new PdfPCell(new Phrase(" ", letravalor));
                celd100a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd100a.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq5.AddCell(celd100a);

                Doc.Add(tBloq5);
            }
        }
        catch { }

        try
        {
            DataSet dshp = (new clsNomina(objGen)).ListarHistorialLaboral(txtCodEmp.Text, objUse.SCodigoEmp, out sError);
            PdfPTable tBloq6 = new PdfPTable(6);
            tBloq6.WidthPercentage = 100;
            tBloq6.HorizontalAlignment = 0;
            float[] widthstBloq6 = new float[] { .2f, .3f, .1f, .1f, .2f, .1f };
            tBloq6.SetWidths(widthstBloq6);

            if (dshp.Tables[0].Rows.Count != 0)
            {
                PdfPCell cbTres0 = new PdfPCell(new Phrase("5.- EXPERIENCIA LABORAL (Llenar desde el más reciente hacia atrás cronológicamente)", LetTitulopeqBlanco));
                cbTres0.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cbTres0.BackgroundColor = new BaseColor(0, 100, 191);
                cbTres0.HorizontalAlignment = Element.ALIGN_CENTER;
                cbTres0.Colspan = 6;
                tBloq6.AddCell(cbTres0);

                ///cabeceras
                PdfPCell celd95 = new PdfPCell(new Phrase("Nombre de la empresa", LetTitulopeqAzul));
                celd95.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd95.BackgroundColor = new BaseColor(221, 235, 247);
                celd95.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq6.AddCell(celd95);

                PdfPCell celd96 = new PdfPCell(new Phrase("Cargo desempeñado", LetTitulopeqAzul));
                celd96.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd96.BackgroundColor = new BaseColor(221, 235, 247);
                celd96.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq6.AddCell(celd96);

                PdfPCell celd97 = new PdfPCell(new Phrase("Fecha Inicio Labores", LetTitulopeqAzul));
                celd97.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd97.BackgroundColor = new BaseColor(221, 235, 247);
                celd97.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq6.AddCell(celd97);

                PdfPCell celd97a = new PdfPCell(new Phrase("Fecha Fin Labores", LetTitulopeqAzul));
                celd97a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd97a.BackgroundColor = new BaseColor(221, 235, 247);
                celd97a.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq6.AddCell(celd97a);

                PdfPCell celd97b = new PdfPCell(new Phrase("Nombre Pers. referencia", LetTitulopeqAzul));
                celd97b.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd97b.BackgroundColor = new BaseColor(221, 235, 247);
                celd97b.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq6.AddCell(celd97b);

                PdfPCell celd97c = new PdfPCell(new Phrase("Teléfono", LetTitulopeqAzul));
                celd97c.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd97c.BackgroundColor = new BaseColor(221, 235, 247);
                celd97c.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq6.AddCell(celd97c);


                for (int i = 0; i < dshp.Tables[0].Rows.Count; i++)
                {
                    ///datos
                    PdfPCell celd98 = new PdfPCell(new Phrase(dshp.Tables[0].Rows[i]["NOMBRE_EMPRESA"].ToString(), letravalor));
                    celd98.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd98.HorizontalAlignment = Element.ALIGN_CENTER;
                    tBloq6.AddCell(celd98);

                    PdfPCell celd99 = new PdfPCell(new Phrase(dshp.Tables[0].Rows[i]["CARGO"].ToString(), letravalor));
                    celd99.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd99.HorizontalAlignment = Element.ALIGN_CENTER;
                    tBloq6.AddCell(celd99);

                    PdfPCell celd99a = new PdfPCell(new Phrase(Convert.ToDateTime(dshp.Tables[0].Rows[i]["FECHA_INGRESO"].ToString()).ToString("dd/MM/yyyy"), letravalor));
                    celd99a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd99a.HorizontalAlignment = Element.ALIGN_CENTER;
                    tBloq6.AddCell(celd99a);


                    PdfPCell celd100 = new PdfPCell(new Phrase(Convert.ToDateTime(dshp.Tables[0].Rows[i]["FECHA_SALIDA"].ToString()).ToString("dd/MM/yyyy"), letravalor));
                    celd100.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd100.HorizontalAlignment = Element.ALIGN_CENTER;
                    tBloq6.AddCell(celd100);

                    PdfPCell celd100a = new PdfPCell(new Phrase(dshp.Tables[0].Rows[i]["NOMBRE_CONTACTO"].ToString(), letravalor));
                    celd100a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd100a.HorizontalAlignment = Element.ALIGN_CENTER;
                    tBloq6.AddCell(celd100a);

                    PdfPCell celd100b = new PdfPCell(new Phrase(dshp.Tables[0].Rows[i]["TELEFONO_EMPRESA"].ToString(), letravalor));
                    celd100b.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd100b.HorizontalAlignment = Element.ALIGN_CENTER;
                    tBloq6.AddCell(celd100b);

                }

                Doc.Add(tBloq6);
            }
            else
            {
                PdfPCell cbTres0 = new PdfPCell(new Phrase("5.- EXPERIENCIA LABORAL (Llenar desde el más reciente hacia atrás cronológicamente)", LetTitulopeqBlanco));
                cbTres0.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cbTres0.BackgroundColor = new BaseColor(0, 100, 191);
                cbTres0.HorizontalAlignment = Element.ALIGN_CENTER;
                cbTres0.Colspan = 6;
                tBloq6.AddCell(cbTres0);

                ///cabeceras
                PdfPCell celd95 = new PdfPCell(new Phrase("Nombre de la empresa", LetTitulopeqAzul));
                celd95.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd95.BackgroundColor = new BaseColor(221, 235, 247);
                celd95.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq6.AddCell(celd95);

                PdfPCell celd96 = new PdfPCell(new Phrase("Cargo desempeñado", LetTitulopeqAzul));
                celd96.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd96.BackgroundColor = new BaseColor(221, 235, 247);
                celd96.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq6.AddCell(celd96);

                PdfPCell celd97 = new PdfPCell(new Phrase("Fecha Inicio Labores", LetTitulopeqAzul));
                celd97.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd97.BackgroundColor = new BaseColor(221, 235, 247);
                celd97.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq6.AddCell(celd97);

                PdfPCell celd97a = new PdfPCell(new Phrase("Fecha Fin Labores", LetTitulopeqAzul));
                celd97a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd97a.BackgroundColor = new BaseColor(221, 235, 247);
                celd97a.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq6.AddCell(celd97a);

                PdfPCell celd97b = new PdfPCell(new Phrase("Nombre Pers. referencia", LetTitulopeqAzul));
                celd97b.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd97b.BackgroundColor = new BaseColor(221, 235, 247);
                celd97b.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq6.AddCell(celd97b);

                PdfPCell celd97c = new PdfPCell(new Phrase("Teléfono", LetTitulopeqAzul));
                celd97c.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd97c.BackgroundColor = new BaseColor(221, 235, 247);
                celd97c.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq6.AddCell(celd97c);

                ///datos
                PdfPCell celd98 = new PdfPCell(new Phrase(" ", letravalor));
                celd98.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd98.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq6.AddCell(celd98);

                PdfPCell celd99 = new PdfPCell(new Phrase(" ", letravalor));
                celd99.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd99.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq6.AddCell(celd99);

                PdfPCell celd99a = new PdfPCell(new Phrase(" ", letravalor));
                celd99a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd99a.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq6.AddCell(celd99a);


                PdfPCell celd100 = new PdfPCell(new Phrase(" ", letravalor));
                celd100.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd100.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq6.AddCell(celd100);

                PdfPCell celd100a = new PdfPCell(new Phrase(" ", letravalor));
                celd100a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd100a.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq6.AddCell(celd100a);

                PdfPCell celd100b = new PdfPCell(new Phrase(" ", letravalor));
                celd100b.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd100b.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq6.AddCell(celd100b);

                Doc.Add(tBloq6);
            }
        }
        catch { }


        try
        {
            PdfPTable tBloq6a = new PdfPTable(5);
            tBloq6a.WidthPercentage = 100;
            tBloq6a.HorizontalAlignment = 0;
            float[] widthstBloq6a = new float[] { .3f, .3f, .1f, .1f, .2f };
            tBloq6a.SetWidths(widthstBloq6a);

            if (ds3.Tables[0].Rows.Count != 0)
            {
                PdfPCell cbTres0 = new PdfPCell(new Phrase("6.- CURSOS CAPACITACIÓN (Llenar los cursos más relevantes desde el más reciente hacia atrás cronológicamente)", LetTitulopeqBlanco));
                cbTres0.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cbTres0.BackgroundColor = new BaseColor(0, 100, 191);
                cbTres0.HorizontalAlignment = Element.ALIGN_CENTER;
                cbTres0.Colspan = 5;
                tBloq6a.AddCell(cbTres0);

                ///cabeceras
                PdfPCell celd95 = new PdfPCell(new Phrase("Empresa Capacitación", LetTitulopeqAzul));
                celd95.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd95.BackgroundColor = new BaseColor(221, 235, 247);
                celd95.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq6a.AddCell(celd95);

                PdfPCell celd96 = new PdfPCell(new Phrase("Nombre Capacitación", LetTitulopeqAzul));
                celd96.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd96.BackgroundColor = new BaseColor(221, 235, 247);
                celd96.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq6a.AddCell(celd96);

                PdfPCell celd97 = new PdfPCell(new Phrase("Fecha Inicio", LetTitulopeqAzul));
                celd97.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd97.BackgroundColor = new BaseColor(221, 235, 247);
                celd97.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq6a.AddCell(celd97);

                PdfPCell celd97a = new PdfPCell(new Phrase("Fecha Fin ", LetTitulopeqAzul));
                celd97a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd97a.BackgroundColor = new BaseColor(221, 235, 247);
                celd97a.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq6a.AddCell(celd97a);

                PdfPCell celd97b = new PdfPCell(new Phrase("Total Horas", LetTitulopeqAzul));
                celd97b.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd97b.BackgroundColor = new BaseColor(221, 235, 247);
                celd97b.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq6a.AddCell(celd97b);

                ///Estudios Adicionales
                for (int i = 0; i < ds3.Tables[0].Rows.Count; i++)
                {

                    PdfPCell cbDos23 = new PdfPCell(new Phrase(ds3.Tables[0].Rows[i]["INSTITUCION"].ToString(), letravalor));
                    cbDos23.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    tBloq2.HorizontalAlignment = Element.ALIGN_LEFT;
                    tBloq6a.AddCell(cbDos23);

                    PdfPCell cbDos26 = new PdfPCell(new Phrase(ds3.Tables[0].Rows[i]["TITULO"].ToString(), letravalor));
                    cbDos26.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cbDos26.HorizontalAlignment = Element.ALIGN_LEFT;
                    tBloq6a.AddCell(cbDos26);

                    PdfPCell cbDos24 = new PdfPCell(new Phrase(Convert.ToDateTime(ds3.Tables[0].Rows[i]["fecha_Ini"].ToString()).ToString("dd/MM/yyyy"), letravalor));
                    cbDos24.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cbDos24.HorizontalAlignment = Element.ALIGN_LEFT;
                    tBloq6a.AddCell(cbDos24);

                    PdfPCell cbDos25 = new PdfPCell(new Phrase(Convert.ToDateTime(ds3.Tables[0].Rows[i]["fecha_fin"].ToString()).ToString("dd/MM/yyyy"), letravalor));
                    cbDos25.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cbDos25.HorizontalAlignment = Element.ALIGN_LEFT;
                    tBloq6a.AddCell(cbDos25);

                    PdfPCell cbDos22 = new PdfPCell(new Phrase(ds3.Tables[0].Rows[i]["numero_horas"].ToString(), letravalor));
                    cbDos22.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    cbDos22.HorizontalAlignment = Element.ALIGN_LEFT;
                    tBloq6a.AddCell(cbDos22);
                }
                Doc.Add(tBloq6a);
            }
            else
            {
                PdfPCell cbTres0 = new PdfPCell(new Phrase("6.- CURSOS CAPACITACIÓN (Llenar los cursos más relevantes desde el más reciente hacia atrás cronológicamente)", LetTitulopeqBlanco));
                cbTres0.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cbTres0.BackgroundColor = new BaseColor(0, 100, 191);
                cbTres0.HorizontalAlignment = Element.ALIGN_CENTER;
                cbTres0.Colspan = 5;
                tBloq6a.AddCell(cbTres0);

                ///cabeceras
                PdfPCell celd95 = new PdfPCell(new Phrase("Empresa Capacitación", LetTitulopeqAzul));
                celd95.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd95.BackgroundColor = new BaseColor(221, 235, 247);
                celd95.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq6a.AddCell(celd95);

                PdfPCell celd96 = new PdfPCell(new Phrase("Nombre Capacitación", LetTitulopeqAzul));
                celd96.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd96.BackgroundColor = new BaseColor(221, 235, 247);
                celd96.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq6a.AddCell(celd96);

                PdfPCell celd97 = new PdfPCell(new Phrase("Fecha Inicio", LetTitulopeqAzul));
                celd97.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd97.BackgroundColor = new BaseColor(221, 235, 247);
                celd97.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq6a.AddCell(celd97);

                PdfPCell celd97a = new PdfPCell(new Phrase("Fecha Fin ", LetTitulopeqAzul));
                celd97a.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd97a.BackgroundColor = new BaseColor(221, 235, 247);
                celd97a.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq6a.AddCell(celd97a);

                PdfPCell celd97b = new PdfPCell(new Phrase("Total Horas", LetTitulopeqAzul));
                celd97b.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd97b.BackgroundColor = new BaseColor(221, 235, 247);
                celd97b.HorizontalAlignment = Element.ALIGN_CENTER;
                tBloq6a.AddCell(celd97b);

                ///Estudios Adicionales

                PdfPCell cbDos23 = new PdfPCell(new Phrase(" ", letravalor));
                cbDos23.BorderColor = iTextSharp.text.BaseColor.BLACK;
                tBloq2.HorizontalAlignment = Element.ALIGN_LEFT;
                tBloq6a.AddCell(cbDos23);

                PdfPCell cbDos26 = new PdfPCell(new Phrase(" ", letravalor));
                cbDos26.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cbDos26.HorizontalAlignment = Element.ALIGN_LEFT;
                tBloq6a.AddCell(cbDos26);

                PdfPCell cbDos24 = new PdfPCell(new Phrase(" ", letravalor));
                cbDos24.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cbDos24.HorizontalAlignment = Element.ALIGN_LEFT;
                tBloq6a.AddCell(cbDos24);

                PdfPCell cbDos25 = new PdfPCell(new Phrase(" ", letravalor));
                cbDos25.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cbDos25.HorizontalAlignment = Element.ALIGN_LEFT;
                tBloq6a.AddCell(cbDos25);

                PdfPCell cbDos22 = new PdfPCell(new Phrase(" ", letravalor));
                cbDos22.BorderColor = iTextSharp.text.BaseColor.BLACK;
                cbDos22.HorizontalAlignment = Element.ALIGN_LEFT;
                tBloq6a.AddCell(cbDos22);

                Doc.Add(tBloq6a);
            }
        }
        catch { }


        try
        {
            PdfPTable tBloq7 = new PdfPTable(2);
            tBloq7.WidthPercentage = 100;
            tBloq7.HorizontalAlignment = 0;
            float[] widthstBloq7 = new float[] { .3f, .3f };
            tBloq7.SetWidths(widthstBloq7);


            PdfPCell cbTres0 = new PdfPCell(new Phrase("FORMULARIO CONOZCA A SU EMPLEADO\n"
             + "La información proporcionada en este formulario es de carácter confidencial,  misma que será usada para fines de Control Interno.\n"
             + "6.- INFORMACIÓN PATRIMONIAL O DECLARACIÓN DE BIENES", LetTitulopeqBlanco));
            cbTres0.BorderColor = iTextSharp.text.BaseColor.BLACK;
            cbTres0.BackgroundColor = new BaseColor(0, 100, 191);
            cbTres0.HorizontalAlignment = Element.ALIGN_CENTER;
            cbTres0.Colspan = 2;
            tBloq7.AddCell(cbTres0);

            Doc.Add(tBloq7);
        }
        catch { }

        //      PdfPCell celd101 = new PdfPCell(new Phrase(" ", letracabs));
        //celd101.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        //celd101.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
        //celd101.HorizontalAlignment = Element.ALIGN_CENTER;
        //celd101.Colspan = 2;


        //PdfPCell celd102 = new PdfPCell(new Phrase(" ", letracabs));
        //celd102.BorderColor = iTextSharp.text.BaseColor.WHITE;
        //celd102.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
        //celd102.HorizontalAlignment = Element.ALIGN_CENTER;
        //celd102.Colspan = 2;

        //PdfPCell celd103 = new PdfPCell(new Phrase(" ", letracabs));
        //celd103.BorderColor = iTextSharp.text.BaseColor.WHITE;
        //celd103.BackgroundColor = iTextSharp.text.BaseColor.WHITE;
        //celd103.HorizontalAlignment = Element.ALIGN_CENTER;
        //celd103.Colspan = 2;

        /////flujo de información financiera
        ////Doc.NewPage();

        //PdfPCell cellcab6a = new PdfPCell(new Phrase("INFORMACIÓN PATRIMONIAL O DECLARACIÓN DE BIENES", letracabs));
        //cellcab6a.BorderColor = new BaseColor(0, 100, 191);
        //cellcab6a.BackgroundColor = new BaseColor(0, 100, 191);
        //cellcab6a.HorizontalAlignment = Element.ALIGN_CENTER;

        //tcab6a.AddCell(cellcab6a);


        //Activos 
        // PdfPCell cellCod = new PdfPCell(new Phrase(" ", letraTabla)); cellCod.BorderColor = iTextSharp.text.BaseColor.WHITE; cellCod.Colspan = 1;
        PdfPCell cellDes = new PdfPCell(new Phrase(" ", letraTabla));
        cellDes.BorderColor = iTextSharp.text.BaseColor.WHITE;
        //cellDes.Colspan = 3;
        tfinf.AddCell(cellDes);

        PdfPCell cellVal = new PdfPCell(new Phrase(" ", letraTabla));
        cellVal.BorderColor = iTextSharp.text.BaseColor.WHITE;
        tfinf.AddCell(cellVal);

        PdfPCell cellTotA = new PdfPCell(new Paragraph("                                           TOTAL ACTIVOS    " + Convert.ToDecimal(sActivos).ToString("###,##0.00"), letravalorTot));
        cellTotA.BorderColor = iTextSharp.text.BaseColor.WHITE;

        PdfPCell cellTotP = new PdfPCell(new Paragraph("                                           TOTAL PASIVOS    " + Convert.ToDecimal(sPasivos).ToString("###,##0.00"), letravalorTot));
        cellTotP.BorderColor = iTextSharp.text.BaseColor.WHITE;

        PdfPCell cellTotI = new PdfPCell(new Paragraph("                                           TOTAL INGRESOS   " + Convert.ToDecimal(sIngresos).ToString("###,##0.00"), letravalorTot));
        cellTotI.BorderColor = iTextSharp.text.BaseColor.WHITE;

        PdfPCell cellTotG = new PdfPCell(new Paragraph("                                           TOTAL EGRESOS    " + Convert.ToDecimal(Egresos).ToString("###,##0.00"), letravalorTot));
        cellTotG.BorderColor = iTextSharp.text.BaseColor.WHITE;

        //PATRIMONIO
        PdfPCell cellPat = new PdfPCell(new Paragraph("PATRIMONIO (Activos - Pasivos)  " + "$ " + Convert.ToDecimal(sPatrimonio).ToString("###,##0.00"), letravalorPat)); cellPat.BorderColor = iTextSharp.text.BaseColor.WHITE;
        PdfPCell cellPasPat = new PdfPCell(new Paragraph(" TOTAL PASIVO + PATRIMONIO " + "$ " + Convert.ToDecimal(sPasivoPatrimonio).ToString("###,##0.00"), letravalorPat)); cellPasPat.BorderColor = iTextSharp.text.BaseColor.WHITE;

        //INGRESOS-EGRESOS
        PdfPCell cellIngEgr = new PdfPCell(new Paragraph("TOTAL INGRESOS - EGRESOS  " + "$ " + Convert.ToDecimal(sIngresosEgresos).ToString("###,##0.00"), letravalorPat)); cellIngEgr.BorderColor = iTextSharp.text.BaseColor.WHITE;

        //ACTIVO
        //tfinf.AddCell(cellCod);


        //PASIVO
        //tfinf1.AddCell(cellCod);
        tfinf1.AddCell(cellDes);
        tfinf1.AddCell(cellVal);
        //INGRESO
        //tfinf2.AddCell(cellCod);
        tfinf2.AddCell(cellDes);
        tfinf2.AddCell(cellVal);
        //GASTOS
        // tfinf3.AddCell(cellCod);
        tfinf3.AddCell(cellDes);
        tfinf3.AddCell(cellVal);

        //ACTIVOS
        foreach (DataRow fila in dtFluFin.Tables[0].Rows)
        {
            //tfinf.AddCell(new PdfPCell(new Paragraph(fila[0].ToString(), letravalor))); 
            tfinf.AddCell(new PdfPCell(new Paragraph(fila[1].ToString(), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
            tfinf.AddCell(new PdfPCell(new Paragraph("$  " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;

        }
        //PASIVOS 
        foreach (DataRow fila in dtFluFin.Tables[1].Rows)
        {
            //tfinf1.AddCell(new PdfPCell(new Paragraph(fila[0].ToString(), letravalor)));
            tfinf1.AddCell(new PdfPCell(new Paragraph(fila[1].ToString(), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
            tfinf1.AddCell(new PdfPCell(new Paragraph("$  " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;

        }
        //INGRESOS
        foreach (DataRow fila in dtFluFin.Tables[2].Rows)
        {
            //tfinf2.AddCell(new PdfPCell(new Paragraph(fila[0].ToString(), letravalor)));
            tfinf2.AddCell(new PdfPCell(new Paragraph(fila[1].ToString(), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
            tfinf2.AddCell(new PdfPCell(new Paragraph("$  " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
        }
        //GASTOS
        foreach (DataRow fila in dtFluFin.Tables[3].Rows)
        {
            //tfinf3.AddCell(new PdfPCell(new Paragraph(fila[0].ToString(), letravalor)));
            tfinf3.AddCell(new PdfPCell(new Paragraph(fila[1].ToString(), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
            tfinf3.AddCell(new PdfPCell(new Paragraph("$  " + Convert.ToDecimal(fila[2].ToString()).ToString("###,##0.00"), letravalor))).BorderColor = iTextSharp.text.BaseColor.WHITE;
        }

        tfinf8.AddCell(cellTotA);
        tfinf8.AddCell(cellTotP);
        tfinf9.AddCell(cellTotI);
        tfinf9.AddCell(cellTotG);


        PdfPCell cell = new PdfPCell(new Phrase("ACTIVO", LetTitulopeqBlanco));
        cell.BorderColor = iTextSharp.text.BaseColor.BLACK;
        cell.BackgroundColor = new BaseColor(0, 100, 191);
        cell.HorizontalAlignment = Element.ALIGN_CENTER;
        tfinf6.AddCell(cell);

        PdfPCell cell1 = new PdfPCell(new Phrase("PASIVO", LetTitulopeqBlanco));
        cell1.BorderColor = iTextSharp.text.BaseColor.BLACK;
        cell1.BackgroundColor = new BaseColor(0, 100, 191);
        cell1.HorizontalAlignment = Element.ALIGN_CENTER;
        tfinf6.AddCell(cell1);

        PdfPCell cell2 = new PdfPCell(new Phrase("INGRESOS", LetTitulopeqBlanco));
        cell2.BorderColor = iTextSharp.text.BaseColor.BLACK;
        cell2.BackgroundColor = new BaseColor(0, 100, 191);
        cell2.HorizontalAlignment = Element.ALIGN_CENTER;
        tfinf7.AddCell(cell2);

        PdfPCell cell3 = new PdfPCell(new Phrase("EGRESOS", LetTitulopeqBlanco));
        cell3.BorderColor = iTextSharp.text.BaseColor.BLACK;
        cell3.BackgroundColor = new BaseColor(0, 100, 191);
        cell3.HorizontalAlignment = Element.ALIGN_CENTER;
        tfinf7.AddCell(cell3);


        tfinf4.AddCell(cellPat).HorizontalAlignment = Element.ALIGN_RIGHT;
        tfinf4.AddCell(cellPasPat).HorizontalAlignment = Element.ALIGN_RIGHT;
        tfinf4a.AddCell(cellIngEgr).HorizontalAlignment = Element.ALIGN_RIGHT;


        PdfPCell celda = new PdfPCell((tfinf));
        celda.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celda.HorizontalAlignment = Element.ALIGN_LEFT;
        tfinf6.AddCell(celda);

        PdfPCell celda1 = new PdfPCell((tfinf1));
        celda1.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celda1.HorizontalAlignment = Element.ALIGN_RIGHT;
        tfinf6.AddCell(celda1);

        PdfPCell celda2 = new PdfPCell((tfinf2));
        celda2.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celda2.HorizontalAlignment = Element.ALIGN_LEFT;
        tfinf7.AddCell(celda2);

        PdfPCell celda3 = new PdfPCell((tfinf3));
        celda3.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celda3.HorizontalAlignment = Element.ALIGN_RIGHT;
        tfinf7.AddCell(celda3);

        Doc.Add(tfinf6); Doc.Add(tfinf8); Doc.Add(tfinf4); Doc.Add(tfinf7); Doc.Add(tfinf9); Doc.Add(tfinf4a);

        ///

        PdfPCell celd104 = new PdfPCell(new Phrase("DECLARACIÓN Y AUTORIZACIÓN", LetTitulopeqBlanco));
        celd104.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd104.BackgroundColor = new BaseColor(0, 100, 191);
        celd104.HorizontalAlignment = Element.ALIGN_CENTER;
        celd104.Colspan = 2;

        //  tcab7.AddCell(celd101);
        //  tcab7.AddCell(celd102);
        //   tcab7.AddCell(celd103);
        tcab7.AddCell(celd104);
        Doc.Add(tcab7);

        PdfPCell celd105 = new PdfPCell(new Phrase("\n\nYo, " + txtNombreEmpleado.Text
        + " con número de identidad " + txtIdEmp.Text + " declaro bajo juramento que los datos suministrados en este formulario"
        + " son verídicos y correctos; por tanto autorizo a la Cooperativa CREA. Ltda. a realizar cualquier tipo de investigación"
        + " o verficación de los mismos, y en caso de existir errores o inconsistencias me comprometo a justificar documentadamente"
        + " dicha información.\n\n\n"
        + "Conozco y acepto que es mi obligación, durante la vigencia de mi relación laboral"
        + " con la compañia, actualizar anualmente mis datos personales; asi como comunicar y documentar de manera inmediata al Proceso"
        + " de Talento Humano, cualquier cambio en la información que hubiere proporcionado.\n\n"
        + "Además, declaro libre y voluntariamente, que no tengo vínculos con narcotráfico, lavado"
        + " de activos, finaciamiento al terrorismo u otro tipo de actividades ilícitas tipificadas en la LEY DE PREVENCIÓN, DETECCIÓN Y"
        + " ERRADICACIÓN DEL DELITO DE LAVADO DE ACTIVOS Y FINANCIAMIENTO DE DELITOS.\n\n\n"
        + "                                                                           __________________________________________\n\n"
        + "                                                                                        " + txtNombreEmpleado.Text + "\n", letraFirmas));
        celd105.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd105.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        celd105.Colspan = 3;

        tsolIng.AddCell(celd105);
        Doc.Add(tsolIng);

        PdfPCell celd106 = new PdfPCell(new Phrase("PARA USO EXCLUSIVO DE DEL PERSONAL DEL PROCESO DE TALENTO HUMANO QUE VERIFICO LA INFORMACIÓN", LetTitulopeqBlanco));
        celd106.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd106.BackgroundColor = new BaseColor(0, 100, 191);
        celd106.HorizontalAlignment = Element.ALIGN_CENTER;
        celd106.Colspan = 2;

        tcab8.AddCell(celd106);
        Doc.Add(tcab8);

        ///cabeceras
        PdfPCell celd107 = new PdfPCell(new Phrase("Nombres y Apellidos Completos", LetTitulopeqAzul));
        celd107.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd107.BackgroundColor = new BaseColor(221, 235, 247);
        celd107.HorizontalAlignment = Element.ALIGN_CENTER;
        celd107.Colspan = 2;
        tsolIng11.AddCell(celd107);

        PdfPCell celd108 = new PdfPCell(new Phrase("Firma", LetTitulopeqAzul));
        celd108.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd108.BackgroundColor = new BaseColor(221, 235, 247);
        celd108.HorizontalAlignment = Element.ALIGN_CENTER;
        celd108.Colspan = 2;
        tsolIng11.AddCell(celd108);

        PdfPCell celd109 = new PdfPCell(new Phrase("Fecha Verificación", LetTitulopeqAzul));
        celd109.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd109.BackgroundColor = new BaseColor(221, 235, 247);
        celd109.HorizontalAlignment = Element.ALIGN_CENTER;
        tsolIng11.AddCell(celd109);

        ///datos
        PdfPCell celd110 = new PdfPCell(new Phrase(txtNombreEmpleado.Text, letravalor));
        celd110.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd110.HorizontalAlignment = Element.ALIGN_LEFT;
        celd110.Colspan = 2;
        tsolIng11.AddCell(celd110);

        PdfPCell celd111 = new PdfPCell(new Phrase("  ", letravalor));
        celd111.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd111.HorizontalAlignment = Element.ALIGN_LEFT;
        celd111.Colspan = 2;
        tsolIng11.AddCell(celd111);

        PdfPCell celd112 = new PdfPCell(new Phrase(DateTime.Now.ToString("dddd, dd MMMM/yyyy HH:mm:ss zzz "), letravalor));
        celd112.BorderColor = iTextSharp.text.BaseColor.BLACK;
        celd112.HorizontalAlignment = Element.ALIGN_LEFT;
        tsolIng11.AddCell(celd112);

        Doc.Add(tsolIng11);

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

    #region CALCULA TIEMPO LABORABLES
    private void _calculaTiempoLaboral(string sFechaInicio, string sFechaFin, out string sTiempo, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        sTiempo = "";

        try
        {
            if (sFechaInicio.Length == 0 || sFechaFin.Length == 0)
                return;

            DataSet ds = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select f_calcula_edad_socio(to_date('" + sFechaInicio + "','dd/MM/yyyy'), to_date('" + sFechaFin + "','dd/MM/yyyy')) tiempo from dual", out sError);
            if (sError.Length == 0)
            {
                sTiempo = ds.Tables[0].Rows[0]["tiempo"].ToString();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CALCULAR TIEMPO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CALCULAR TIEMPO");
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

            sEtiqueta = "Exception : CALCULAR TIEMPO";
            sMensajeError = "Ha ocurrido un error al momento procesar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void txtFechaIngresoHistorialLaboral_TextChanged(object sender, EventArgs e)
    {
        string sTiempo, sMensajeError, sEtiqueta;

        _calculaTiempoLaboral(txtFechaIngresoHistorialLaboral.Text, txtFechaSalidaHistorialLaboral.Text, out sTiempo, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            lblTiempoLaboral.Text = sTiempo;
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

    protected void txtFechaSalidaHistorialLaboral_TextChanged(object sender, EventArgs e)
    {
        string sTiempo, sMensajeError, sEtiqueta;

        _calculaTiempoLaboral(txtFechaIngresoHistorialLaboral.Text, txtFechaSalidaHistorialLaboral.Text, out sTiempo, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            lblTiempoLaboral.Text = sTiempo;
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
    #endregion

    protected void btnBuscaPersonaReemplaza_Click(object sender, EventArgs e)
    {
        Iframe3.Attributes.Add("src", "PopupListadoEmpleados.aspx");
        ModalPopupExtender3.OnOkScript = "NewExpanseOkayPR()";
        ModalPopupExtender3.OnCancelScript = "CancelarPR()";
        ModalPopupExtender3.Show();
    }

    protected void btnBuscarEmpReemplaza_Click(object sender, EventArgs e)
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsNomina(objGen)).BusquedaEmpleados(txtFiltro.Text, "APE", out sError);
            if (sError.Length == 0)
            {
                if (dt.Tables[0].Rows[0][0].ToString() == "ok")
                {
                    pnlBuscaEmpleados.Visible = true;
                    grdEmpleados.DataSource = dt.Tables[1];
                    grdEmpleados.DataBind();
                }
                else
                {
                    //OKMessageBox1.ShowMessage(dt.Tables[0].Rows[0][0].ToString(), "MENSAJE BD : BUSCA EMPLEADOS");
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSCA EMPLEADOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSCA EMPLEADOS " + dt.Tables[0].Rows[0][0].ToString());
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCA EMPLEADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCA EMPLEADOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCA EMPLEADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCA EMPLEADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdEmpleados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        String estado = e.CommandName;
        if (estado == "seleccionar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());

            txtCodigoPersonaReemplaza.Text = ((Label)grdEmpleados.Rows[rowNum].FindControl("lblCodigoEmpleadoGRDEMP")).Text;
            txtNombrePersonaReemplaza.Text = ((Label)grdEmpleados.Rows[rowNum].FindControl("lblApellidoPaternoGRDEMP")).Text + " " +
                                             ((Label)grdEmpleados.Rows[rowNum].FindControl("lblApellidoMaternoGRDEMP")).Text + " " +
                                             ((Label)grdEmpleados.Rows[rowNum].FindControl("lblNombresGRDEMP")).Text;
            txtFiltro.Text = "";
            pnlBuscaEmpleados.Visible = false;
        }

    }

    protected void chkModificaInfoCA_CheckedChanged(object sender, EventArgs e)
    {
        ddlCargoActual.SelectedIndex = 0;
        ddlCargoActual_SelectedIndexChanged(null, null);
        txtFechaIniCA.Text = "";
        txtFechaFinCA.Text = "";
        txtSucursalCargo.Text = "";
        txtGrupoDeTrabajo.Text= "";
        txtNivelJerarquico.Text = "";

        ddlCargoNuevo.SelectedIndex = 0;
        ddlCargoNuevo_SelectedIndexChanged(null, null);
        txtFechaIniCargoNuevo.Text = "";
        txtFechaFinCargoNuevo.Text = "";
        //ddlSucursales.SelectedIndex = 0;
        ddlGrupoDeTrabajo.SelectedIndex = 0;
        ddlNivelJerarquico.SelectedIndex = 0; 

        pnlMoviCarga.Enabled = false;

        if (chkModificaInfoCA.Checked == true)
            pnlMoviCarga.Enabled = true;
    }

    protected void chkModificaInfoEncargos_CheckedChanged(object sender, EventArgs e)
    {

        actualizarDatosEncargo();
        TextCodigoCargoMovimiento.Text = "1";
        checkActualizaFechaEncargo.Checked = false;
        txtFechaIniEncargo.Text = "";
        txtFechaFinEncargo.Text = "";
        ddlSucursalesEncargo.SelectedIndex = 0;
        ddlCargoEncargos.SelectedIndex = 0;
        txtCodigoPersonaReemplaza.Text = "";
        txtNombrePersonaReemplaza.Text = "";
        txtFiltro.Text = "";
        pnlEncargos.Enabled = false;

        if (chkModificaInfoEncargos.Checked == true)
            pnlEncargos.Enabled = true;
    }

    protected void chkModificaClimaLaboral_CheckedChanged(object sender, EventArgs e)
    {
        txtFechaAplicaCliLab.Text = "";
        txtNotaObtPersonaProc.Text = "";
        ddlSucursalEvaluaciones.SelectedIndex = 0;
        pnlClimaLaboral.Enabled = false;

        if (chkModificaClimaLaboral.Checked == true)
            pnlClimaLaboral.Enabled = true;

    }

    protected void chkModificaDesempeno_CheckedChanged(object sender, EventArgs e)
    {
        txtFechaAplicaDesem.Text = "";
        txtNotaObtEvaluaciones.Text = "";
        ddlSucursalesDesem.SelectedIndex = 0;
        txtNotaGeneral.Text = "";
        pnlDesempeno.Enabled = false;

        if (chkModificaDesempeno.Checked == true)
            pnlDesempeno.Enabled = true;
    }

    protected void chkModificaAmonestaciones_CheckedChanged(object sender, EventArgs e)
    {
        txtFechaAmonestacion.Text = "";
        ddlTipoAmonestacion.SelectedIndex = 0;
        txtMotivoAmonestacion.Text = "";
        pnlAmonestaciones.Enabled = false;

        if (chkModificaAmonestaciones.Checked == true)
            pnlAmonestaciones.Enabled = true;
    }

    protected void ddlCargoActual_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListaOficinaLabora(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                var er = ds.Tables[0].Select("CODIGO_CARGO = " + ddlCargoNuevo.SelectedValue.ToString());
                if (er[0][2].ToString() != "")
                {
                    chkMoviPersonalCargoVinculadoActual.Checked = (er[0][2].ToString() == "S") ? true : false; 

                }


            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void ddlCargoNuevo_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListaOficinaLabora(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                var er = ds.Tables[0].Select("CODIGO_CARGO = " + ddlCargoNuevo.SelectedValue.ToString());
                if (er[0][2].ToString() != "")
                {
                    chkMoviPersonalCargoVinculadoNuevo.Checked = (er[0][2].ToString() == "S") ? true : false;
                }

            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "Error al obtener cargos");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.Message, "Error al obtener cargos");
        }
    }


    protected void auxButVinculado_Click(object sender, EventArgs e)
    {
        if (txtAuxVinculado.Text == "True")
        {
            chkEsVinculado.Checked = true;
            chkMoviPersonalCargoVinculadoActual.Checked = true; 
        }
        else
        {
            chkEsVinculado.Checked = false;
            chkMoviPersonalCargoVinculadoActual.Checked = false;
        }
    }

    void obtenerAgencias()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        DataSet ds = ((new clsInformacion(objGen).CargarDatosSql("select codigo_sucursal,descripcion " +
                                                                                           "from sifv_sucursales " +
                                                                                           "where codigo_empresa = 1", out sError)));
        if (sError.Trim().Length == 0)
        {
            ddlSucursales.DataValueField = "codigo_sucursal";
            ddlSucursales.DataTextField = "descripcion";

            ddlSucursales.DataSource = ds.Tables[0];
            ddlSucursales.DataBind();


            ddlSucursalesEncargo.DataValueField = "codigo_sucursal";
            ddlSucursalesEncargo.DataTextField = "descripcion";

            ddlSucursalesEncargo.DataSource = ds.Tables[0];
            ddlSucursalesEncargo.DataBind();


            ddlSucursalesCambioLugarDeTrabajo.DataValueField = "codigo_sucursal";
            ddlSucursalesCambioLugarDeTrabajo.DataTextField = "descripcion";

            ddlSucursalesCambioLugarDeTrabajo.DataSource = ds.Tables[0];
            ddlSucursalesCambioLugarDeTrabajo.DataBind();
        }
        else
        {
            OKMessageBox1.ShowMessage(sError, "Error al recuperar agencias");
        }

    }

    protected void buscarSocio_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoObtenerSocio.aspx?tipo=1");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayObtenerSocio()";
        ModalPopupExtender1.Show();
    }

    void obtenerActividadCargoIIES()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        DataSet ds = (new clsNomina(objGen)).CargarEmpleados(objUse.SCodigoEmp, "30", out sError);
        if (sError.Trim().Length == 0)
        {
            ddlActividadCargoIEES.DataValueField = "codigo";
            ddlActividadCargoIEES.DataTextField = "descripcion";

            ddlActividadCargoIEES.DataSource = ds.Tables[5];
            ddlActividadCargoIEES.DataBind();

            ListItem listItem = new ListItem("SIN VALOR", "");
            ddlActividadCargoIEES.Items.Add(listItem);
        }
        else
        {
            OKMessageBox1.ShowMessage(sError, "Error al obtener actividades iees");
        }
    }


    protected void ddlCargoActual_SelectedIndexChanged1(object sender, EventArgs e)
    {
        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListaOficinaLabora(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {

                var er = ds.Tables[0].Select("CODIGO_CARGO = " + ddlCargoActual.SelectedValue.ToString());
                if (er[0][2].ToString() != "")
                {
                    chkMoviPersonalCargoVinculadoActual.Checked = (er[0][2].ToString() == "S") ? true : false; 
                    chckEsVinculadoCambioLugarTrabajo.Checked = (er[0][2].ToString() == "S") ? true : false;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "Error al obtener cargos");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.Message, "Error al obtener cargos");
        }
    }


    void creacionPdf(out string nombrePdf)
    {
        r2d2 rRuta = new r2d2();
        DataSet dsHistorial;
        nombrePdf = "";
        try
        {
            clsTexto t = new clsTexto();
            string fic = r.pathTemp + @"temp\CambiosAccionPersonal" + (Directory.GetFiles(r.pathTemp + @"temp", "*.*", SearchOption.AllDirectories).Length + 1).ToString() + "_" + ((objUsario)Session["usuarios"]).SCodigoUser + ".pdf";

            DataSet ds, dsdatos;

            //dsHistorial = (new clsNomina((objGeneral)Session["servidor"])).HistorialEncargos(txtCodEmp.Text, ((objUsario)Session["usuarios"]).SCodigoEmp,  ((objUsario)Session["usuarios"]).SCodigoUser, out sPVError, out sError);
            try
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                ds = ((new clsInformacion(objGen)).CargarDatosSql("select * from sifv_empresas", out sError));
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : INFORMACIÓN DE LA EMPRESA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : INFORMACIÓN DE LA EMPRESA");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFORMACIÓN DE LA EMPRESA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {

                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACIÓN DE LA EMPRESA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }



            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string pdfpath = Server.MapPath("PDFs");

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Juan Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

            Doc.SetMargins(60.0f, 60.0f, 35.0f, 20f);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));

            Doc.Open();

            PdfContentByte cb = writer.DirectContent;

            string sNumeroIdentificacion;
            int aux1 = 0;
            DateTime dFechaFinEncargo;
            //****************ENCARGO DE FUNCIONES******************
            if (chkModificaInfoEncargos.Checked == true)//if (dsHistorial.Tables[0].Rows.Count != 0)
            {
                //dFechaFinEncargo = Convert.ToDateTime(dsHistorial.Tables[0].Rows[0]["fecha_fin_encargo"].ToString());

                //if (dFechaFinEncargo > Convert.ToDateTime(System.DateTime.Today))

                try
                {
                    Font TituloNomEmpresa = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
                    Font Subtitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                    Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                    PdfPTable tcab = new PdfPTable(2);
                    tcab.WidthPercentage = 100;
                    tcab.TotalWidth = page.Width - 120;
                    //tcab.LockedWidth = true;
                    tcab.HorizontalAlignment = 0;
                    float[] widthstcab = new float[] { .3f, .3f };
                    tcab.SetWidths(widthstcab);
                    tcab.SpacingBefore = 10f;


                    PdfPTable tTitCuadro = new PdfPTable(2);
                    tTitCuadro.WidthPercentage = 100;
                    tTitCuadro.HorizontalAlignment = 0;
                    float[] widthsTitCuadro = new float[] { .2f, .5f };
                    tTitCuadro.SetWidths(widthsTitCuadro);


                    iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\CreaLogo.png");
                    imagen.BorderWidth = 0;
                    imagen.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                    float percentage = 0.0f;
                    percentage = 100 / imagen.Width;
                    imagen.ScalePercent(percentage * 100);
                    //imagen.ScaleAbsolute(150, 70);
                    imagen.ScaleAbsolute(100, 70);

                    PdfPCell celdaImg = new PdfPCell((imagen));
                    celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
                    celdaImg.UseVariableBorders = true;
                    celdaImg.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                    celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                    celdaImg.PaddingTop = 1f;
                    celdaImg.PaddingBottom = 1f;
                    celdaImg.Colspan = 2;
                    //celdaImg.PaddingLeft = 1f;
                    celdaImg.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    tTitCuadro.AddCell(celdaImg);


                    Doc.Add(tTitCuadro);

                    PdfPCell celdROL = new PdfPCell(new Phrase("ACCIÓN DE PERSONAL NRO. 001-2023\n" +
                            "ENCARGO DE FUNCIONES\n\n", Subtitulo));
                    celdROL.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdROL.HorizontalAlignment = Element.ALIGN_CENTER;
                    celdROL.Colspan = 2;
                    tcab.AddCell(celdROL);
                    //-----------------------------------------

                    PdfPCell celd2 = new PdfPCell(new Phrase("Cuenca, " + System.DateTime.Now.ToLongDateString().Split(',')[1], letravalor));
                    celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd2.Colspan = 2;
                    tcab.AddCell(celd2);

                    Doc.Add(tcab);
                }
                catch (Exception ex)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS ENCABEZADO ROL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS ENCABEZADO ROL");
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
                    objGeneral objGen = (objGeneral)Session["servidor"];
                    objUsario objUse = (objUsario)Session["usuarios"];

                    Font TituloCabecera = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
                    Font SubtitulosProv = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
                    Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                    Font letDatos = FontFactory.GetFont(FontFactory.TIMES, 09, Font.NORMAL);

                    PdfPTable tCabComp = new PdfPTable(4);
                    tCabComp.WidthPercentage = 100;
                    tCabComp.TotalWidth = page.Width - 120;
                    //tCabComp.LockedWidth = true;
                    tCabComp.HorizontalAlignment = 0;
                    float[] widthstcabComp = new float[] { .2f, .2f, .2f, .3f };
                    tCabComp.SetWidths(widthstcabComp);
                    tCabComp.SpacingBefore = 10f;

                    //PdfPCell celd2Cab = new PdfPCell(new Phrase("Nombres y Apellidos ", Subtitulos));
                    //celd2Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    //celd2Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    //tCabComp.AddCell(celd2Cab);

                    PdfPCell celd3Cab = new PdfPCell(new Phrase(txtNomEmp.Text + " " + txtApePatEmp.Text + " " + txtApMatEmp.Text + "\n"
                    + ddlCargoActual.SelectedItem.Text.ToUpper() + "\n\n\n", Subtitulos));
                    celd3Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd3Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd3Cab.Colspan = 4;
                    tCabComp.AddCell(celd3Cab);

                    PdfPCell celd4Cab = new PdfPCell(new Phrase("Presente .- \n\n" +
                    "De mi Consideración: \r\n\r\n\n\n", letDatos));
                    celd4Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd4Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd4Cab.Colspan = 4;
                    tCabComp.AddCell(celd4Cab);



                    Phrase p1 = new Phrase("Reciba un atento saludo y deseos de éxito en sus labores cotidianas. Además " +
                                    "me complace en comunicarle que desde el " + Convert.ToDateTime(txtFechaIniEncargo.Text).ToLongDateString().Split(',')[1] + ", ha sido designado en calidad de encargado para la función de "
                                    , letDatos);
                    p1.Add(new Chunk(ddlCargoEncargos.SelectedItem.Text.ToUpper(), Subtitulos));
                    p1.Add(new Phrase(" de la Agencia " + ddlSucursalesEncargo.SelectedItem.Text + ", en vista de su positiva trayectoria " +
                         "y valía profesional así como su excelente preparación académica, desempeñando las funciones inherentes al cargo con eficacia y responsabilidad.\r\n\r\n\r\n\r\n", letDatos));

                    PdfPCell celd4 = new PdfPCell(p1);
                    celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    celd4.Colspan = 4;
                    tCabComp.AddCell(celd4);



                    //PdfPCell celd5Cab = new PdfPCell(new Phrase("Reciba un atento saludo y deseos de éxito en sus labores cotidianas. Además " +
                    //    "me complace en comunicarle que desde el " + Convert.ToDateTime(txtFechaIniEncargo.Text).ToLongDateString() + " hasta "
                    //    + Convert.ToDateTime(txtFechaFinEncargo.Text).ToLongDateString() + ", ha sido designado en calidad de encargado para la función de " +
                    //     ddlCargoEncargos.SelectedItem.Text.ToUpper() + " de la Agencia " + ddlSucursalesEncargo.SelectedItem.Text + ", en vista de su positiva trayectoria " +
                    //     "y valía profesional así como su excelente preparación académica, desempeñando las funciones inherentes al cargo con eficacia y responsabilidad.\r\n\r\n\r\n\r\n", letDatos));
                    //celd5Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    //celd5Cab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    //celd5Cab.Colspan = 4;
                    //tCabComp.AddCell(celd5Cab);



                    PdfPCell celd123456 = new PdfPCell(new Phrase("Éxitos en sus nuevas funciones.\n\n\n\n\n", letDatos));
                    celd123456.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd123456.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd123456.Colspan = 4;
                    tCabComp.AddCell(celd123456);

                    //----------------------------------------------

                    PdfPCell celd6Cab = new PdfPCell(new Phrase("Atentamente;\n\n\n\n\n", letDatos));
                    celd6Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd6Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd6Cab.Colspan = 4;
                    tCabComp.AddCell(celd6Cab);

                    PdfPCell celd7Cab = new PdfPCell(new Phrase("Eco. Patricia Pillacela C.", letDatos));
                    celd7Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd7Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd7Cab.Colspan = 4;
                    tCabComp.AddCell(celd7Cab);

                    PdfPCell celd8Cab = new PdfPCell(new Phrase("GERENTE GENERAL CREA LTDA.\n\n\n\n", Subtitulos));
                    celd8Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd8Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd8Cab.Colspan = 4;
                    tCabComp.AddCell(celd8Cab);




                    Phrase p2 = new Phrase("Yo "
                               , letDatos);
                    p2.Add(new Chunk(txtNomEmp.Text.ToUpper() + " " + txtApePatEmp.Text.ToUpper() + " " + txtApMatEmp.Text.ToUpper(), Subtitulos));
                    p2.Add(new Phrase(" expreso mi más sentida gratitud hacia la Gerencia, por haberme confiado en calidad de encargado, la función de "));
                    p2.Add(new Chunk(ddlCargoEncargos.SelectedItem.Text.ToUpper(), Subtitulos));
                    p2.Add(new Phrase(" de la Agencia " + ddlSucursalesEncargo.SelectedItem.Text + ".  Considero que la oportudidad brindada incentiva mi desarrollo profesional e incrementa mi capacidad para " +
                                      "asumir nuevos retos, al tiempo que acepto prestar mis servicios dentro de esta función con eficacia, eficiencia y efectividad.\r\n\r\n\r\n\r\n", letDatos));

                    PdfPCell celd9Cab = new PdfPCell(p2);
                    celd9Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9Cab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    celd9Cab.Colspan = 4;
                    tCabComp.AddCell(celd9Cab);


                    PdfPCell celd10Cab = new PdfPCell(new Phrase("Atentamente;\n\n\n\n\n", letDatos));
                    celd10Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd10Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd10Cab.Colspan = 4;
                    tCabComp.AddCell(celd10Cab);

                    PdfPCell celd11Cab = new PdfPCell(new Phrase(txtNomEmp.Text.ToUpper() + " " + txtApePatEmp.Text.ToUpper() + " " + txtApMatEmp.Text.ToUpper() + "\n"
                    + ddlCargoActual.SelectedItem.Text.ToUpper(), Subtitulos));
                    celd11Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd11Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd11Cab.Colspan = 4;
                    tCabComp.AddCell(celd11Cab);

                    Doc.Add(tCabComp);

                }
                catch (Exception ex)
                {
                    Doc.Close();
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS CABECERA COMPRA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS CABECERA COMPRA");
                        return;
                    }
                    else
                    {
                        throw new Exception(sMensajeErrorAUDI);
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

            }
            //************FIN ENCARGO DE FUNCIONES******************

            //*********************CAMBIO DE LUGAR DE TRABAJO********************
            if (chckCambioLugarDeTrabajo.Checked == true)
            {
                try
                {
                    Font TituloNomEmpresa = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
                    Font Subtitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                    Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                    PdfPTable tcab = new PdfPTable(2);
                    tcab.WidthPercentage = 100;
                    tcab.TotalWidth = page.Width - 120;
                    //tcab.LockedWidth = true;
                    tcab.HorizontalAlignment = 0;
                    float[] widthstcab = new float[] { .3f, .3f };
                    tcab.SetWidths(widthstcab);
                    tcab.SpacingBefore = 10f;


                    //PdfPCell celd = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp, TituloNomEmpresa));
                    //celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    //celd.HorizontalAlignment = Element.ALIGN_CENTER;
                    //celd.Colspan = 2;
                    //tcab.AddCell(celd);
                    Doc.NewPage();



                    PdfPTable tTitCuadro = new PdfPTable(2);
                    tTitCuadro.WidthPercentage = 100;
                    tTitCuadro.HorizontalAlignment = 0;
                    float[] widthsTitCuadro = new float[] { .2f, .5f };
                    tTitCuadro.SetWidths(widthsTitCuadro);


                    iTextSharp.text.Image imagen = iTextSharp.text.Image.GetInstance(r.pathTemp + @"\imagenes\CreaLogo.png");
                    imagen.BorderWidth = 0;
                    imagen.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                    float percentage = 0.0f;
                    percentage = 100 / imagen.Width;
                    imagen.ScalePercent(percentage * 100);
                    //imagen.ScaleAbsolute(150, 70);
                    imagen.ScaleAbsolute(100, 70);

                    PdfPCell celdaImg = new PdfPCell((imagen));
                    celdaImg.HorizontalAlignment = Element.ALIGN_CENTER;
                    celdaImg.UseVariableBorders = true;
                    celdaImg.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    celdaImg.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                    celdaImg.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                    celdaImg.PaddingTop = 1f;
                    celdaImg.PaddingBottom = 1f;
                    celdaImg.Colspan = 2;
                    //celdaImg.PaddingLeft = 1f;
                    celdaImg.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    tTitCuadro.AddCell(celdaImg);


                    Doc.Add(tTitCuadro);

                    PdfPCell celdROL = new PdfPCell(new Phrase("ACCIÓN DE PERSONAL NRO. 009-2023\n" +
                        "CAMBIO DE LUGAR DE TRABAJO\n\n", Subtitulo));
                    celdROL.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdROL.HorizontalAlignment = Element.ALIGN_CENTER;
                    celdROL.Colspan = 2;
                    tcab.AddCell(celdROL);
                    //-----------------------------------------

                    PdfPCell celd2 = new PdfPCell(new Phrase("Cuenca, " + System.DateTime.Now.ToLongDateString().Split(',')[1], letravalor));
                    celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celd2.Colspan = 2;
                    tcab.AddCell(celd2);

                    Doc.Add(tcab);
                }
                catch (Exception ex)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS ENCABEZADO ROL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS ENCABEZADO ROL");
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
                    objGeneral objGen = (objGeneral)Session["servidor"];
                    objUsario objUse = (objUsario)Session["usuarios"];

                    Font TituloCabecera = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
                    Font SubtitulosProv = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
                    Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                    Font letDatos = FontFactory.GetFont(FontFactory.TIMES, 09, Font.NORMAL);

                    PdfPTable tCabComp = new PdfPTable(4);
                    tCabComp.WidthPercentage = 100;
                    tCabComp.TotalWidth = page.Width - 120;
                    //tCabComp.LockedWidth = true;
                    tCabComp.HorizontalAlignment = 0;
                    float[] widthstcabComp = new float[] { .2f, .2f, .2f, .3f };
                    tCabComp.SetWidths(widthstcabComp);
                    tCabComp.SpacingBefore = 10f;

                    //PdfPCell celd2Cab = new PdfPCell(new Phrase("Nombres y Apellidos ", Subtitulos));
                    //celd2Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    //celd2Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    //tCabComp.AddCell(celd2Cab);

                    PdfPCell celd3Cab = new PdfPCell(new Phrase(txtNomEmp.Text + " " + txtApePatEmp.Text + " " + txtApMatEmp.Text + "\n"
                    + ddlCargoCambioLugarDeTrabajo.SelectedItem.Text.ToUpper() + "\n\n\n", Subtitulos));
                    celd3Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd3Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd3Cab.Colspan = 4;
                    tCabComp.AddCell(celd3Cab);

                    PdfPCell celd4Cab = new PdfPCell(new Phrase("Presente .- \n\n" +
                    "De mi Consideración: \r\n\r\n\n\n", letDatos));
                    celd4Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd4Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd4Cab.Colspan = 4;
                    tCabComp.AddCell(celd4Cab);

                    PdfPCell celd5Cab = new PdfPCell(new Phrase("Reciba un atento saludo y deseos de éxito en sus labores cotidianas. Además " +
                    "me complace en comunicarle que a partir del " + Convert.ToDateTime(txtFechaInicioCambioLugarDeTrabajo.Text).ToLongDateString().Split(',')[1] + " con fundamento en el fortalecimiento de las estrategias de mercado y negocio de esta " +
                    "institución financiera, ha sido designado para el cambio de su lugar de trabajo, requiriéndose de su contingente de apoyo en la Agencia " + ddlSucursalesCambioLugarDeTrabajo.SelectedItem.Text.ToUpper() +
                    ", en las funciones que viene desempeñando, en vista de su positiva trayectoria y valía profesional, así como por su desempeño presentado en las funciones inherentes " +
                    "al cargo con eficiencia y responsabilidad\n\n " +
                    "Éxitos en sus nuevas funciones.\r\n\r\n", letDatos));
                    celd5Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd5Cab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    celd5Cab.Colspan = 4;
                    tCabComp.AddCell(celd5Cab);

                    //----------------------------------------------

                    PdfPCell celd6Cab = new PdfPCell(new Phrase("Atentamente;\n\n\n\n\n", letDatos));
                    celd6Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd6Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd6Cab.Colspan = 4;
                    tCabComp.AddCell(celd6Cab);

                    PdfPCell celd7Cab = new PdfPCell(new Phrase("Eco. Patricia Pillacela C.", letDatos));
                    celd7Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd7Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd7Cab.Colspan = 4;
                    tCabComp.AddCell(celd7Cab);

                    PdfPCell celd8Cab = new PdfPCell(new Phrase("GERENTE GENERAL CREA LTDA.\n\n\n\n", Subtitulos));
                    celd8Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd8Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd8Cab.Colspan = 4;
                    tCabComp.AddCell(celd8Cab);


                    Phrase p3 = new Phrase("Yo "
                              , letDatos);
                    p3.Add(new Chunk(txtNomEmp.Text.ToUpper() + " " + txtApePatEmp.Text.ToUpper() + " " + txtApMatEmp.Text.ToUpper() , Subtitulos));
                    p3.Add(new Phrase(" expreso mi más sentida gratitud hacia la Gerencia, Considero que la oportunidad brindada incentiva mi desarrollo profesional e incrementa " +
                    "mi capacidad para asumir nuevos retos, al tiempo que acepto prestar mis servicios dentro de esta función con eficacia, eficiencia y efectividad.\r\n\r\n\r\n\r\n", letDatos));

                    PdfPCell celd9Cab = new PdfPCell(p3);
                    celd9Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9Cab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    celd9Cab.Colspan = 4;
                    tCabComp.AddCell(celd9Cab);


                    //PdfPCell celd9Cab = new PdfPCell(new Phrase("Yo, " + txtNomEmp.Text + " " + txtApePatEmp.Text + " " + txtApMatEmp.Text +
                    //" expreso mi más sentida gratitud hacia la Gerencia, Considero que la oportunidad brindada incentiva mi desarrollo profesional e incrementa " +
                    //"mi capacidad para asumir nuevos retos, al tiempo que acepto prestar mis servicios dentro de esta función con eficacia, eficiencia y efectividad.\r\n\r\n\r\n\r\n", letDatos));
                    //celd9Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    //celd9Cab.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    //celd9Cab.Colspan = 4;
                    //tCabComp.AddCell(celd9Cab);

                    PdfPCell celd10Cab = new PdfPCell(new Phrase("Atentamente;\n\n\n\n\n\n\n\n", letDatos));
                    celd10Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd10Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd10Cab.Colspan = 4;
                    tCabComp.AddCell(celd10Cab);

                    PdfPCell celd11Cab = new PdfPCell(new Phrase(txtNomEmp.Text + " " + txtApePatEmp.Text + " " + txtApMatEmp.Text + "\n"
                    + ddlCargoCambioLugarDeTrabajo.SelectedItem.Text.ToUpper(), Subtitulos));
                    celd11Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd11Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd11Cab.Colspan = 4;
                    tCabComp.AddCell(celd11Cab);

                    Doc.Add(tCabComp);

                }
                catch (Exception ex)
                {
                    Doc.Close();
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS CABECERA COMPRA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS CABECERA COMPRA");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            //*******************FIN DATOS CAMBIO DE LUGAR DE TRABAJO************************

            if (chckCambioLugarDeTrabajo.Checked == false && chkModificaInfoEncargos.Checked == false)
            {
                return;
            }
            else
            {
                System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new StringReader(html));
                Doc.Close();
                string path = fic;
                //WebClient client = new WebClient();
                //Byte[] buffer = client.DownloadData(path);

                //if (buffer != null)
                //{
                //    Response.ContentType = "application/pdf";

                //    Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                //    Response.TransmitFile(path);
                //}  

                sw.Flush();
                sw.Dispose();
                sw.Close();

                nombrePdf = fic;
            }

        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR PDF", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR PDF");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    void envioDeCorreo()
    {
        string sEtiqueta = "";
        string sMensajeError = "";
        string pdfSalida;

        creacionPdf(out pdfSalida);


        if (pdfSalida == "" || pdfSalida == null)
        {
            return;
        }

         (new clsValidacion()).envioCorreoCargoEncargo((objGeneral)Session["servidor"], "19", "Cambio de Cargo/Encargo", "", txtEmail.Text, "CREA LTDA.", "true", pdfSalida, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR_ENVIO_CORREO", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
        }

        /*(new clsValidacion()).envioCorreo((objGeneral)Session["servidor"],
                                          "14",
                                          "Cambio de Cargo/Encargo",
                                          txtEmail.Text,
                                          "CREA LTDA",
                                          "true",
                                          pdfSalida,
                                          out sMensajeError,
                                          out sEtiqueta
                                          );

        if (sMensajeError.Trim().Length > 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
        }*/
    }

    protected void ddlTipoAmonestacion_SelectedIndexChanged(object sender, EventArgs e)
    {
        PnlAmonestacion.Visible = ddlTipoAmonestacion.SelectedValue == "3" ? true : false;
    }

    protected void chckCambioLugarDeTrabajo_CheckedChanged(object sender, EventArgs e)
    {
        if (chckCambioLugarDeTrabajo.Checked == false)
        {
            txtFechaInicioCambioLugarDeTrabajo.Text = "";
            txtFechaFinCambioLugarDeTrabajo.Text = "";
            ddlSucursalesCambioLugarDeTrabajo.SelectedIndex = 0;
            ddlGrupoTrabajoCambioLugarTrabajo.SelectedIndex = 0;
            ddlNivelJerarquicoCambioLugarTrabajo.SelectedIndex = 0;
        }
        pnlCambioLugarTrabajo.Enabled = chckCambioLugarDeTrabajo.Checked ? true : false; 

    }

    protected void chckAplicaBonificacion_CheckedChanged(object sender, EventArgs e)
    {
        if (!chckAplicaBonificacion.Checked)
        {
            ddlBonificacionEduacion.Enabled = false;
            ddlBonificacionEduacion.SelectedIndex = 0;
        }
        else
        {
            ddlBonificacionEduacion.Enabled = true;
        }
    }

    #region RIESGOS VINCULADOS

    private void verificaCargoVincualdo(string codigoCargo,out string viculado, out string mensajeError, out string etiqueta)
    {
        etiqueta = "";
        mensajeError = "";
        viculado = "";

        try
        {
            DataSet ds = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select * from Act_Cargos where codigo_cargo = " + codigoCargo + "", out sError);
            if (sError.Length == 0)
            {
                viculado = ds.Tables[0].Rows[0]["CARGO_VINCULADO"].ToString().Trim();
            }
            else
            {
                etiqueta = "Exception: VERIFICA CARGO VINCULADO";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: VERIFICA CARGO VINCULADO";
            mensajeError = "" + ex;
        }
    }

    protected void ddlCargoEncargos_SelectedIndexChanged(object sender, EventArgs e)
    {
        string viculado, mensajeError, etiqueta;
        TextCodigoCargoMovimiento.Text = ddlCargoEncargos.SelectedValue;
        verificaCargoVincualdo(ddlCargoEncargos.SelectedValue, out viculado, out mensajeError, out etiqueta);
        if (mensajeError.Length == 0)
        {
            if (viculado == "S")
                chkEncargoVinculado.Checked = true;
            else
                chkEncargoVinculado.Checked = false;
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

    #region VACACIONES NUEVO FORMATO
    void listCapacitaciones(out string mensajeError, out string etiqueta)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = (new clsNomina(objGen)).listaCapacitaciones(txtCodEmp.Text, out sPVError, out sError);

            if (sError.Trim().Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    dsNominas.dtNominaCapacitacionesDataTable dtCapacitaciones = new dsNominas.dtNominaCapacitacionesDataTable();
                    dtCapacitaciones.Merge(ds.Tables[0], true, MissingSchemaAction.Ignore);
                    ViewState.Add("Capacitaciones", dtCapacitaciones);

                    grdCapacitaciones.DataSource = dtCapacitaciones;
                    grdCapacitaciones.DataBind();
                }
                else
                {
                    etiqueta = "MENSAJE_BD: LISTA CAPACITACIONES";
                    mensajeError = sPVError;
                }
            }
            else
            {
                etiqueta = "ERROR: LISTA CAPACITACIONES";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: LISTA CAPACITACIONES";
            mensajeError = "" + ex;
        }
    }

    private void listaEstSuperiores(out string mensajeError, out string etiqueta)
    {
        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).listaTipoEstSuperior(out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlTipoEstudiosSup.DataTextField = "descripcion_tipo_est";
                    ddlTipoEstudiosSup.DataValueField = "codigo_tipo_est_sup";
                    ddlTipoEstudiosSup.DataSource = ds.Tables[0];
                    ddlTipoEstudiosSup.DataBind();
                }
                else
                {
                    etiqueta = "ERROR : TIPO EST. SUPERIORES";
                    mensajeError = sError;
                }
            }
            else
            {
                etiqueta = "MENSAJE_BD : TIPO EST. SUPERIORES";
                mensajeError = sPVError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception : TIPO EST. SUPERIORES";
            mensajeError = "" + ex;
        }
    }

    protected void btnNuevoCap_Click(object sender, EventArgs e)
    {
        txtIdCapacitacion.Text = "";
        txtIdCapacitacion.Enabled = true;
        txtInstitucion.Text = "";
        txtTemaCapacitacion.Text = "";
        txtNumeroHorasCap.Text = "";
        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtObservacionesCap.Text = "";
        lblNewCapacitaciones.Text = "NEW";
    }

    protected void btnAgregarCap_Click(object sender, EventArgs e)
    {
        string mensajeError;

        if (txtIdCapacitacion.Text.Trim().Length == 0 || txtInstitucion.Text.Trim().Length == 0 || txtTemaCapacitacion.Text.Trim().Length == 0 ||
            txtNumeroHorasCap.Text.Trim().Length == 0 || TxtFechaInicial.Text.Trim().Length == 0 ||
            txtFechaFinal.Text.Trim().Length == 0 || txtObservacionesCap.Text.Trim().Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que completar la información.", "CAPACITACIONES");
            return;
        }

        (new clsValidacion()).ValidaFecha("2", txtFechaFinal.Text, txtFechaFinal.Text, out mensajeError);
        if (mensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "VALIDA FECHAS", mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "VALIDA FECHAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        if (lblNewCapacitaciones.Text == "NEW")
        {
            try
            {
                DataTable dtCapacitaciones = (DataTable)ViewState["Capacitaciones"];

                for (int i = 0; i < dtCapacitaciones.Rows.Count; i++)
                {
                    if (txtIdCapacitacion.Text.Equals(dtCapacitaciones.Rows[i]["ID_CAPACITACION"].ToString()))
                    {
                        OKMessageBox1.ShowMessage("El ID: " + txtIdCapacitacion.Text + " ya existe, por favor ingrese un ID diferente.");
                        i = dtCapacitaciones.Rows.Count;
                        return;
                    }
                }

                dtCapacitaciones.Rows.Add(txtInstitucion.Text,//--INSTITUCION
                                          txtTemaCapacitacion.Text,//--TEMA_CAPACITACION
                                          txtNumeroHorasCap.Text,//--NUMERO_HORAS
                                          TxtFechaInicial.Text,//--FECHA_INICIO
                                          txtFechaFinal.Text,//--FECHA_FIN
                                          txtObservacionesCap.Text,//--OBSERVACIONES
                                          txtIdCapacitacion.Text //--ID_CAPACITACION
                                          );
                ViewState["Capacitaciones"] = dtCapacitaciones;
                grdCapacitaciones.DataSource = dtCapacitaciones;
                grdCapacitaciones.DataBind();

                btnNuevoCap_Click(null, null);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR NUEVA CAPACITACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR NUEVA CAPACITACIÓN");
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
            try
            {
                int rowNum = int.Parse(lblNumGRDCapacitacion.Text);
                DataTable dtCapacitaciones = (DataTable)ViewState["Capacitaciones"];

                dtCapacitaciones.Rows[rowNum]["INSTITUCION"] = txtInstitucion.Text;
                dtCapacitaciones.Rows[rowNum]["TEMA_CAPACITACION"] = txtTemaCapacitacion.Text;
                dtCapacitaciones.Rows[rowNum]["NUMERO_HORAS"] = txtNumeroHorasCap.Text;
                dtCapacitaciones.Rows[rowNum]["FECHA_INICIO"] = TxtFechaInicial.Text;
                dtCapacitaciones.Rows[rowNum]["FECHA_FIN"] = txtFechaFinal.Text;
                dtCapacitaciones.Rows[rowNum]["OBSERVACIONES"] = txtObservacionesCap.Text;
                dtCapacitaciones.Rows[rowNum]["ID_CAPACITACION"] = txtIdCapacitacion.Text;

                ViewState["Capacitaciones"] = dtCapacitaciones;
                grdCapacitaciones.DataSource = dtCapacitaciones;
                grdCapacitaciones.DataBind();

                btnNuevoCap_Click(null, null);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : MODIFICAR CAPACITACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : MODIFICAR CAPACITACIÓN");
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

    protected void grdCapacitaciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName.ToString() == "seleccionar")
        {
            try
            {
                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdCapacitaciones.Rows[index];

                for (int i = 0; i < grdCapacitaciones.Rows.Count; i++)
                    grdCapacitaciones.Rows[i].BackColor = System.Drawing.Color.White;

                grdCapacitaciones.Rows[index].BackColor = System.Drawing.Color.Yellow;

                lblNewCapacitaciones.Text = "MOD";
                lblNumGRDCapacitacion.Text = index.ToString();

                txtIdCapacitacion.Text = ((Label)grdCapacitaciones.Rows[index].FindControl("lblIDGRDCAP")).Text;
                txtIdCapacitacion.Enabled = false;
                txtInstitucion.Text = ((Label)grdCapacitaciones.Rows[index].FindControl("lblInstitucionGRDCAP")).Text;
                txtTemaCapacitacion.Text = ((Label)grdCapacitaciones.Rows[index].FindControl("lblTemaCapacitacionGRDCAP")).Text;
                txtNumeroHorasCap.Text = ((Label)grdCapacitaciones.Rows[index].FindControl("lblNumeroHorasGRDCAP")).Text;
                TxtFechaInicial.Text = ((Label)grdCapacitaciones.Rows[index].FindControl("lblFechaIncioGRDCAP")).Text;
                txtFechaFinal.Text = ((Label)grdCapacitaciones.Rows[index].FindControl("lblFechaFinGRDCAP")).Text;
                txtObservacionesCap.Text = ((Label)grdCapacitaciones.Rows[index].FindControl("lblObservacionesGRDCAP")).Text;
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR CAPACITACIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR CAPACITACIONES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName.ToString() == "eliminar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                DataTable dtCapacitaciones = (DataTable)ViewState["Capacitaciones"];
                dtCapacitaciones.Rows.RemoveAt(rowNum);
                ViewState["Capacitaciones"] = dtCapacitaciones;
                grdCapacitaciones.DataSource = dtCapacitaciones;
                grdCapacitaciones.DataBind();
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR CAPACITACIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR CAPACITACIONES");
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

    protected void txtCodigoCargo_TextChanged(object sender, EventArgs e)
    {
        ddlCargoActual.SelectedValue = txtCodigoCargo.Text;
    }
    #endregion    

    protected void checkActualizaFechaEncargo_CheckedChanged(object sender, EventArgs e)
    {
        pnlEncargos.Enabled = true;
        chkModificaInfoEncargos.Checked = false;
        TextCodigoCargoMovimiento.Enabled = false;

        txtFechaIniEncargo.Text = lblFechaInicialCargoActual.Text;
        txtFechaFinEncargo.Text = lblFechaFinCargoActual.Text;
        ddlSucursalesEncargo.SelectedValue =lblSucursalCargoActual.Text;
        ddlCargoEncargos.SelectedValue = lblCargoActual.Text;
        ddlCargoEncargos_SelectedIndexChanged(null, null);
        txtCodigoPersonaReemplaza.Text = lblCodigoPersonaRemplazaCargoActual.Text;
        txtNombrePersonaReemplaza.Text = lblNombrePersonaRemplazaCargoActual.Text;

        txtFechaIniEncargo.Enabled = false;
        txtFechaFinEncargo.Enabled = true;
        ddlSucursalesEncargo.Enabled = false;
        ddlCargoEncargos.Enabled = false;
        txtCodigoPersonaReemplaza.Enabled = false;
        txtNombrePersonaReemplaza.Enabled = false;
        txtFiltro.Enabled = false;
        btnBuscarEmpReemplaza.Enabled = false;

        /*if (checkActualizaFechaEncargo.Checked == true)
            pnlEncargos.Enabled = true;*/

    }

    void actualizarDatosEncargo()
    {
        txtFechaIniEncargo.Enabled = true;
        txtFechaFinEncargo.Enabled = true;
        ddlSucursalesEncargo.Enabled = true;
        ddlCargoEncargos.Enabled = true;
        txtCodigoPersonaReemplaza.Enabled = true;
        txtNombrePersonaReemplaza.Enabled = false;
        txtFiltro.Enabled = true;
        btnBuscarEmpReemplaza.Enabled = true;
    }
}