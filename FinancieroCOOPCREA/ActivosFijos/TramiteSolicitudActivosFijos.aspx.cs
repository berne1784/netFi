using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDatosObjetos;
using CapaDeDatosActivosFijos;
using CapaDeDatosCompras;
using CapaDeValidacion;
using Org.BouncyCastle.Asn1;

public partial class ActivosFijos_TramiteSolicitudActivosFijos : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    string sCodigoOpcion = "ACTFIJO_TRAMITE_SOLI";
    string sSubCodigo = "ACTFIJO_TRAMITE";
    const string CODIGO_OPCION = "ACTFIJO_TRAMITE_SOLI";

    protected void Page_Load(object sender, EventArgs e)
    {
        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb21_OkButtonPressed);
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI11ButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox3.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI3ButtonPressed);

        if (!IsPostBack)
        {
            string sCodigoDepartamento, codigoSucLabora, sMensajeError, sEtiqueta;
            DataSet ds = null;
            TabContainer1.ActiveTabIndex = 0;
            lblNumeroRegistro.Text = "0";

            txtCodigoDepartamento.Enabled = false;
            ddlDepartamentos.Enabled = false;

            txtCodigoDepartamentoAsig.Enabled = false;
            txtCodigoUsuarioAsigna.Enabled = false;

            ddlDepartamentoAsigna.Enabled = false;

            try
            {
                listaSucursales(out sMensajeError, out sEtiqueta);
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

                sDatosBodeguero(out sMensajeError, out sEtiqueta);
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

                ListDepartamentos(out sMensajeError, out sEtiqueta);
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

                ListarUsuarios(out sMensajeError, out sEtiqueta);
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

                CargoDepUsuario(txtCodigoUsuario.Text, out sCodigoDepartamento,out codigoSucLabora, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length != 0)
                {
                    if (sMensajeError != "MENSAJE")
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
                        SINOMessageBox1.ShowMessage("El Usuario Seleccionado no esta Asignado a Ningun Departamento. ¿Desea ir a la Definición de Usuario?");
                        return;
                    }
                }
                else
                {
                    ddlDepartamentoAsigna.SelectedValue = sCodigoDepartamento;
                    ddlDepartamentoAsigna_SelectedIndexChanged(null, null);

                    ddlDepartamentos.SelectedValue = sCodigoDepartamento;
                    ddlDepartamentos_SelectedIndexChanged(null, null);
                }

                dsActivosFijos.dtAsignacionBienesDataTable dtDetalle = new dsActivosFijos.dtAsignacionBienesDataTable();
                ViewState.Add("detalle", dtDetalle);
                grdDetalleActivos.DataSource = dtDetalle;
                grdDetalleActivos.DataBind();

                dsActivosFijos.dtDetalleDevolucionDataTable dtDetalleDevolucion = new dsActivosFijos.dtDetalleDevolucionDataTable();
                ViewState.Add("detalleDevolucion", dtDetalleDevolucion);
                grdDetalleDevolucion.DataSource = dtDetalleDevolucion;
                grdDetalleDevolucion.DataBind();

                lblNewDetalle.Text = "NEW";

                rblActivosBienesControl_SelectedIndexChanged(null, null);
                rblActivoBienesControlDev_SelectedIndexChanged(null, null);
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex);
                return;
            }
        }
    }

    private void listaSucursales(out string mensajeError, out string etiqueta)
    {
        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaSucursales(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlSucursalAct.DataValueField = "CODIGO_SUCURSAL";
                ddlSucursalAct.DataTextField = "DESCRIPCION";

                ddlSucursalAct.DataSource = ds.Tables[0];
                ddlSucursalAct.DataBind();

                ddlSucursalAct_SelectedIndexChanged(null, null);

                ddlSucursales.DataValueField = "CODIGO_SUCURSAL";
                ddlSucursales.DataTextField = "DESCRIPCION";

                ddlSucursales.DataSource = ds.Tables[0];
                ddlSucursales.DataBind();

                ddlSucursales_SelectedIndexChanged(null, null);
            }
            else
            {
                etiqueta = "ERROR : LISTAR SUCURSALES";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception : LISTAR SUCURSALES";
            mensajeError = ""  + ex;
        }
    }

    public void RecuperaBienesControl(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaBienesControl(out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdListaBienesControl.DataSource = ds.Tables[0];
                    grdListaBienesControl.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : BIENES DE CONTROL";
                    sMensajeError = "";
                }
            }
            else
            {
                sEtiqueta = "ERROR : BIENES DE CONTROL";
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BIENES DE CONTROL", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BIENES DE CONTROL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void sDatosBodeguero(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).DatosUsuarioBodeguero(((objUsario)Session["usuarios"]).SCodigoUser, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        sEtiqueta = "MENSAJE";
                        sMensajeError = "Ud no se encuentra registrado como bodeguero...";
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : VERIFICAR BODEGUERO";
                    sMensajeError = "";
                }
            }
            else
            {
                sEtiqueta = "ERROR : VERIFICAR BODEGUERO";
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VERIFICAR BODEGUERO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VERIFICAR BODEGUERO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void RecuperarDatosDetalle(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaActivosFijosEntrega("A", "E", ((objUsario)Session["usuarios"]).SCodigoUser,"30", out sError);
            if (sError.Length == 0)
            {
                grDetalleSolicitud.DataSource = ds.Tables[0];
                grDetalleSolicitud.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : RECUPERAR DETALLE ASIGNACIÓN BIENES";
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RECUPERAR DETALLE ASIGNACIÓN BIENES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RECUPERAR DETALLE ASIGNACIÓN BIENES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void ListaActivosDisponibles(string sTipoBusqueda, string sCodigoGrupoBien, string sCodigoEstadoBien, out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        ds = null;

        try
        {
            ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaActivosDisponibles(sTipoBusqueda, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, sCodigoGrupoBien, sCodigoEstadoBien, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : ACTVOS DISPONIBLES";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : ACTVOS DISPONIBLES";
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ACTVOS DISPONIBLES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ACTVOS DISPONIBLES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    public void NuevoDetalle()
    {
        txtObservaciones.Text = null;
    }

    public void ListaActivosAsignacionDevolucion(string sTipoBusqueda,string sTipoProceso, string sAbDocumento, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaActivosAsigDevo(sTipoBusqueda, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                sAbDocumento,sTipoProceso, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sTipoBusqueda == "C")
                {
                    grdBienesDevolucionCab.DataSource = ds.Tables[0];
                    grdBienesDevolucionCab.DataBind();
                }
                else
                {
                    grdBienesDevolucion.DataSource = ds.Tables[0];
                    grdBienesDevolucion.DataBind();
                }
            }
            else
            {
                sEtiqueta = "ERROR : ACTIVOS DEVOLUCIÓN";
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ACTVOS DEVOLUCION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ACTVOS DEVOLUCION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void Guardar(string sTipoProceso, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sSecuencia;

        try
        {
            Secuencia(out sSecuencia, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                return;
            }

            if ((new clsActivosFijos((objGeneral)Session["servidor"])).ActualizaAutorizacionCompra("P", ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                        ((objUsario)Session["usuarios"]).SNombreMaquina, sSecuencia, sTipoProceso,(DataTable)ViewState["detalle"], out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE BD : GUARDAR";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR";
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void ListDepartamentos(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaDepartamentos(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlDepartamentos.DataValueField = "DEP_CODIGO";
                ddlDepartamentos.DataTextField = "DEP_DESCRIPCION";

                ddlDepartamentos.DataSource = dt.Tables[0];
                ddlDepartamentos.DataBind();

                ddlDepartamentos_SelectedIndexChanged(null, null);

                //--

                ddlDepartamentoAsigna.DataValueField = "DEP_CODIGO";
                ddlDepartamentoAsigna.DataTextField = "DEP_DESCRIPCION";

                ddlDepartamentoAsigna.DataSource = dt.Tables[0];
                ddlDepartamentoAsigna.DataBind();

                ddlDepartamentoAsigna_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR DEPARTAMENTOS";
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

           

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR DEPARTAMENTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR DEPARTAMENTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void ListarUsuarios(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).UsuarioActivos(out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    ddlUsuarios.DataValueField = "CODIGO_USUARIO";
                    ddlUsuarios.DataTextField = "NOMBRE_USUARIO";

                    ddlUsuarios.DataSource = ds.Tables[0];
                    ddlUsuarios.DataBind();

                    ddlUsuarios_SelectedIndexChanged(null, null);

                    //--

                    ddlUsuariosAsigna.DataValueField = "CODIGO_USUARIO";
                    ddlUsuariosAsigna.DataTextField = "NOMBRE_USUARIO";

                    ddlUsuariosAsigna.DataSource = ds.Tables[0];
                    ddlUsuariosAsigna.DataBind();

                    ddlUsuariosAsigna_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTAR USUARIOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR USUARIOS";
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR USUARIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR USUARIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void CargoDepUsuario(string sCodigoUsuario, out string sCodigoDepartamento,out string codigoSucLabora, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        sCodigoDepartamento = "";
        codigoSucLabora = "";

        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).datosUsuarioActivos(sCodigoUsuario,out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (ds.Tables[0].Rows[0]["DEP_CODIGO"].ToString().Length != 0)
                    {
                        sCodigoDepartamento = ds.Tables[0].Rows[0]["DEP_CODIGO"].ToString();
                        codigoSucLabora = ds.Tables[0].Rows[0]["codigo_sucursal_labora"].ToString();
                    }
                    else
                    {
                        sEtiqueta = "";
                        sMensajeError = "MENSAJE";
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : SELECCIONAR DEPARTAMENTO";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : SELECCIONAR DEPARTAMENTO";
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR DEPARTAMENTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR DEPARTAMENTO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void Secuencia(out string sSecuecia, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        sSecuecia = "";

        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).SecuencialAsignacion(out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    sSecuecia = ds.Tables[0].Rows[0]["secuencia"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : SECUENCIA";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : SECUENCIAL";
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SECUENCIAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SECUENCIAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void GuardarAsignacionDevolucion(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sSecuencia = "";
        try
        {
            DataTable dt = new DataTable("Bienes");

            dt.Columns.Add("NUMERO_SOLICITUD");
            dt.Columns.Add("ID");
            dt.Columns.Add("CANTIDAD");
            dt.Columns.Add("OBSERVACIONES");
            dt.Columns.Add("BIE_CODIGO");
            dt.Columns.Add("CODIGO_USUARIO_ASIGNA");

            if (txtObservacionesAsig.Text.Length == 0)
            {
                sEtiqueta = "MENSAJE";
                sMensajeError = "Tiene que ingresar las observaciones...";
                return;
            }

            for (int i = 0; i < grdDetalleDevolucion.Rows.Count; i++)
            {
                DataRow dw = dt.NewRow();

                dw["NUMERO_SOLICITUD"] = "-1";
                dw["ID"] = "-1";
                dw["CANTIDAD"] = "1";
                dw["OBSERVACIONES"] = txtObservacionesAsig.Text;
                dw["BIE_CODIGO"] = ((Label)grdDetalleDevolucion.Rows[i].FindControl("lblBienCodigoGRDBIEDEVDET")).Text;
                dw["CODIGO_USUARIO_ASIGNA"] = txtCodigoUsuario.Text;

                dt.Rows.Add(dw);
            }

            if (dt.Rows.Count == 0)
            {
                sEtiqueta = "MENSAJE";
                sMensajeError = "No se ha seleccionado ningun bien para la asignación...";
                return;
            }

            Secuencia(out sSecuencia, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                return;
            }

            if ((new clsActivosFijos((objGeneral)Session["servidor"])).ActualizaAutorizacionCompra("P", ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                        ((objUsario)Session["usuarios"]).SNombreMaquina, sSecuencia, rblActivoBienesControlDev.SelectedValue,dt, out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR";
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

           

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb21_OkButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/Default2.aspx");
    }

    void omb_SI11ButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/Seguridades/UsuariosSistema.aspx?CodUsu=" + txtCodigoUsuario.Text);
    }

    protected void grDetalleSolicitud_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds = null;
        if (e.CommandName == "selecionar")
        {
            try
            {
                /*dsActivosFijos.dtAsignacionBienesDataTable dtDetalle = new dsActivosFijos.dtAsignacionBienesDataTable();
                ViewState.Add("detalle", dtDetalle);
                grdDetalleActivos.DataSource = dtDetalle;
                grdDetalleActivos.DataBind();*/

                lblNewDetalle.Text = "NEW";

                grDetalleSolicitud.Rows[int.Parse(lblNumeroRegistro.Text)].BackColor = System.Drawing.Color.White;

                int sRowNum = int.Parse(e.CommandArgument.ToString());
                lblNumeroRegistro.Text = sRowNum.ToString();

                grDetalleSolicitud.Rows[sRowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumeroSolicitud.Text = ((Label)grDetalleSolicitud.Rows[sRowNum].FindControl("lblNumeroSolicitudGRDDEP")).Text;
                lblNumeroID.Text = ((Label)grDetalleSolicitud.Rows[sRowNum].FindControl("lblIdGRDDEP")).Text;
                lblCantidad.Text = ((Label)grDetalleSolicitud.Rows[sRowNum].FindControl("lblCantidadGRDDEP")).Text;
                lblAuxCantidad.Text = ((Label)grDetalleSolicitud.Rows[sRowNum].FindControl("lblCantidadGRDDEP")).Text;
                ddlUsuariosAsigna.SelectedValue = ((Label)grDetalleSolicitud.Rows[sRowNum].FindControl("lblCodigoUsuarioGRDDEP")).Text;
                ddlUsuariosAsigna_SelectedIndexChanged(null, null);

                ddlDepartamentoAsigna.SelectedValue = ((Label)grDetalleSolicitud.Rows[sRowNum].FindControl("lblCodigoDepartamentoGRDDEP")).Text;
                ddlDepartamentoAsigna_SelectedIndexChanged(null, null);

                string sBienes = ((Label)grDetalleSolicitud.Rows[sRowNum].FindControl("lblCodigoBienServicioGRDDEP")).Text;

                ListaActivosDisponibles("G", sBienes, "N", out ds, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    ddlActivos.DataValueField = "BIE_CODIGO";
                    ddlActivos.DataTextField = "BIE_DESCRIPCION";
                    ddlActivos.DataSource = ds;
                    ddlActivos.DataBind();

                    ddlActivos_SelectedIndexChanged(null, null);
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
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

            

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR ACTIVO FIJO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR ACTIVO FIJO");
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
        decimal sCantidad = 1, sSumaCantidad = 0;

        if (lblNumeroSolicitud.Text.Length != 0 && lblNumeroID.Text.Length != 0 &&
            lblCantidad.Text.Length != 0 && txtCodigoActivo.Text.Length != 0)
        {
            if (lblNewDetalle.Text == "NEW")
            {
                try
                {
                    for (int i = 0; i < grdDetalleActivos.Rows.Count; i++)
                    {
                        if (txtCodigoActivo.Text == ((Label)grdDetalleActivos.Rows[i].FindControl("lblBienCodigoGRDDETACT")).Text)
                        {
                            OKMessageBox1.ShowMessage("No se puede agregar un activo que se ha ingresado anteriormente...");
                            return;
                        }
                    }


                    for (int i = 0; i < grdDetalleActivos.Rows.Count; i++)
                    {
                        if (((Label)grdDetalleActivos.Rows[i].FindControl("lblNumeroSolicitudGRDDETACT")).Text == lblNumeroSolicitud.Text &&
                            ((Label)grdDetalleActivos.Rows[i].FindControl("lblCodigoUsuAsigaGRDDETACT")).Text == ddlUsuariosAsigna.SelectedValue)
                            sSumaCantidad = sSumaCantidad + Convert.ToDecimal(((Label)grdDetalleActivos.Rows[i].FindControl("lblCantidadGRDDETACT")).Text);
                    }

                    if (Convert.ToDecimal(lblCantidad.Text) == sSumaCantidad)
                    {
                        OKMessageBox1.ShowMessage("No se puede agregar mas activos, por favor seleccionar otra solicitud");
                        return;
                    }

                    DataTable dtDetalle = (DataTable)ViewState["detalle"];

                    dtDetalle.Rows.Add(lblNumeroSolicitud.Text,//--NUMERO_SOLICITUD
                                       lblNumeroID.Text,//--ID
                                       sCantidad,//--CANTIDAD

                                       rblActivosBienesControl.SelectedValue == "A" ? "Asignacion de activos fijos" : lblObservacionesBC.Text,//txtObservaciones.Text,//--OBSERVACIONES
                                       rblActivosBienesControl.SelectedValue == "A" ? txtCodigoActivo.Text : lblBieCodigoBC.Text,//--BIE_CODIGO
                                       rblActivosBienesControl.SelectedValue == "A" ? ddlActivos.SelectedItem.ToString() : lblBieDescripBC.Text,//--BIE_DESCRIPCION
                                       
                                       ddlUsuariosAsigna.SelectedValue,//--CODIGO_USUARIO_ASIGNA
                                       ddlUsuariosAsigna.SelectedItem//--USUARIO_ASIGNA
                                       );

                    ViewState["detalle"] = dtDetalle;
                    grdDetalleActivos.DataSource = dtDetalle;
                    grdDetalleActivos.DataBind();

                    NuevoDetalle();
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

                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR NUEVO DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR NUEVO DETALLE");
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
                    int rowNum = Convert.ToInt32(lblNumeroGRID.Text);
                    DataTable dtdetalle = (DataTable)ViewState["detalle"];

                    if (dtdetalle.Rows[rowNum]["BIE_CODIGO"].ToString() != txtCodigoActivo.Text)
                    {
                        for (int i = 0; i < grdDetalleActivos.Rows.Count; i++)
                        {
                            if (txtCodigoActivo.Text == ((Label)grdDetalleActivos.Rows[i].FindControl("lblBienCodigoGRDDETACT")).Text)
                            {
                                OKMessageBox1.ShowMessage("No se puede agregar un activo que se ha ingresado anteriormente...");
                                return;
                            }
                        }
                    }

                    dtdetalle.Rows[rowNum]["NUMERO_SOLICITUD"] = lblNumeroSolicitud.Text;
                    dtdetalle.Rows[rowNum]["ID"] = lblNumeroID.Text;
                    dtdetalle.Rows[rowNum]["CANTIDAD"] = sCantidad;
                    dtdetalle.Rows[rowNum]["OBSERVACIONES"] = txtObservaciones.Text;
                    dtdetalle.Rows[rowNum]["BIE_CODIGO"] = txtCodigoActivo.Text;
                    dtdetalle.Rows[rowNum]["BIE_DESCRIPCION"] = ddlActivos.SelectedItem;

                    ViewState["detalle"] = dtdetalle;
                    grdDetalleActivos.DataSource = dtdetalle;
                    grdDetalleActivos.DataBind();

                    lblNewDetalle.Text = "NEW";
                    NuevoDetalle();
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

                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ACTUALIZAR DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ACTUALIZAR DETALLE");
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
            OKMessageBox1.ShowMessage("Tiene que completar la información del detalle...");
        }
    }

    protected void txtCodigoActivo_TextChanged(object sender, EventArgs e)
    {
        try
        {
            btnAgregar.Enabled = true;
            ddlActivos.SelectedValue = txtCodigoActivo.Text;
        }
        catch (Exception ex)
        {
            btnAgregar.Enabled = false;
            OKMessageBox1.ShowMessage("El codigo del activo ingresado es incorrecto. Por favor digitelo nuevamente...");
        }
    }

    protected void ddlActivos_SelectedIndexChanged(object sender, EventArgs e)
    {
        btnAgregar.Enabled = true;
        txtCodigoActivo.Text = ddlActivos.SelectedValue;
    }

    protected void grdDetalleActivos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdDetalleActivos.Rows.Count; i++)
                    grdDetalleActivos.Rows[i].BackColor = System.Drawing.Color.White;


                lblNewDetalle.Text = "MODIFICA";

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdDetalleActivos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumeroGRID.Text = rowNum.ToString();

                lblNumeroSolicitud.Text = ((Label)grdDetalleActivos.Rows[rowNum].FindControl("lblNumeroSolicitudGRDDETACT")).Text;
                lblNumeroID.Text = ((Label)grdDetalleActivos.Rows[rowNum].FindControl("lblIDGRDDETACT")).Text;
                txtObservaciones.Text = ((Label)grdDetalleActivos.Rows[rowNum].FindControl("lblObservacionsGRDDETACT")).Text;
                txtCodigoActivo.Text = ((Label)grdDetalleActivos.Rows[rowNum].FindControl("lblBienCodigoGRDDETACT")).Text;
                ddlActivos.SelectedValue = txtCodigoActivo.Text;
                ddlUsuariosAsigna.SelectedValue = ((Label)grdDetalleActivos.Rows[rowNum].FindControl("lblCodigoUsuAsigaGRDDETACT")).Text;
                ddlUsuariosAsigna_SelectedIndexChanged(null, null);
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR REGISTRO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR REGISTRO");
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
                grdDetalleActivos.DataSource = dtDetalle;
                grdDetalleActivos.DataBind();

                NuevoDetalle();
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

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR REGISTRO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR REGISTRO");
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

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        try
        {
            decimal sSumaCantidad = 0;
            string sTipoProceso = "", sMensajeError, sEtiqueta;

            if (rblActivosBienesControl.SelectedValue == "A")
            {
                /*for (int i = 0; i < grdDetalleActivos.Rows.Count; i++)
                    sSumaCantidad = sSumaCantidad + Convert.ToDecimal(((Label)grdDetalleActivos.Rows[i].FindControl("lblCantidadGRDDETACT")).Text);

                if (Convert.ToDecimal(lblCantidad.Text) != sSumaCantidad)
                {
                    OKMessageBox1.ShowMessage("Antes de guardar tiene que asignar todos los bienes...");
                    return;
                }*/

                sTipoProceso = "A";
            }
            else
            {
                sTipoProceso = "B";
            }

            if (txtCodigoUsuarioAsigna.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del usuario para la asignación...");
                return;
            }

            Guardar(sTipoProceso, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                btnGuardar.Enabled = false;
                OKMessageBox1.ShowMessage("El detalle se ha guardado exitosamente...");
            }
            else
            {
                btnGuardar.Enabled = true;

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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR INFORMACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR INFORMACION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }


    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        SINOMessageBox2.ShowMessage("Esta seguro de que desea guardar la asignación?");
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("TramiteSolicitudActivosFijos.aspx");
    }

    protected void grdBienesRechazados_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            ((DropDownList)e.Row.FindControl("ddlEstadosGRD")).SelectedValue = ((Label)e.Row.FindControl("lblEstadoGRDBIERECHA")).Text;
        }
    }

    protected void grdBienesDevolucion_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
                e.Row.Attributes.Add("onclick", "myButton_onclick(" + e.Row.RowIndex + ")");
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: BIENES DEVOLUCIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BIENES DEVOLUCIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    protected void ddlUsuarios_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sCodigoDepartamento, codigoSucLabora, sMensajeError, sEtiqueta;

        txtCodigoUsuario.Text = ddlUsuarios.SelectedValue;

        CargoDepUsuario(txtCodigoUsuario.Text,out sCodigoDepartamento,out codigoSucLabora, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            if (sMensajeError != "MENSAJE")
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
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
                SINOMessageBox1.ShowMessage("El Usuario Seleccionado no esta Asignado a Ningun Departamento. ¿Desea ir a la Definición de Usuario?");
                return;
            }
        }
        else
        {
            ddlDepartamentos.SelectedValue = sCodigoDepartamento;
            ddlDepartamentos_SelectedIndexChanged(null, null);

            ddlSucursales.SelectedValue = codigoSucLabora;
            ddlSucursales_SelectedIndexChanged(null, null);
        }
    }

    protected void ddlDepartamentos_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoDepartamento.Text = ddlDepartamentos.SelectedValue;
    }

    protected void ddlSucursales_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoSucursal.Text = ddlSucursales.SelectedValue;
    }

    void omb_SI3ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;

        GuardarAsignacionDevolucion(out sMensajeError, out sEtiqueta);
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
            btnGuardarAsig.Enabled = false;

            ListaActivosAsignacionDevolucion("C", rblActivoBienesControlDev.SelectedValue, "", out sMensajeError, out sEtiqueta);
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
            grdBienesDevolucion.DataSource = null;
            grdBienesDevolucion.DataBind();
            OKMessageBox1.ShowMessage("La Asignación se ha realizado exitosamente...");
        }
    }

    protected void btnGuardarAsig_Click(object sender, EventArgs e)
    {
        SINOMessageBox3.ShowMessage("Esta seguro que desea guardar la asignación?");
    }

    protected void btnNuevoAsig_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        ddlUsuarios.SelectedIndex = 0;
        ddlUsuarios_SelectedIndexChanged(null, null);

        rblActivoBienesControlDev.SelectedValue = "A";

        btnGuardarAsig.Enabled = true;
        txtObservacionesAsig.Text = null;

        ListaActivosAsignacionDevolucion("C", rblActivoBienesControlDev.SelectedValue, "", out sMensajeError, out sEtiqueta);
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

        grdBienesDevolucion.DataSource = null;
        grdBienesDevolucion.DataBind();
    }

    protected void ddlDepartamentoAsigna_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoDepartamentoAsig.Text = ddlDepartamentoAsigna.SelectedValue;
    }

    protected void ddlUsuariosAsigna_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sCodigoDepartamento, codigoSucLabora, sMensajeError, sEtiqueta;

        txtCodigoUsuarioAsigna.Text = ddlUsuariosAsigna.SelectedValue;

        CargoDepUsuario(txtCodigoUsuarioAsigna.Text, out sCodigoDepartamento, out codigoSucLabora,out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            if (sMensajeError != "MENSAJE")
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
                SINOMessageBox1.ShowMessage("El Usuario Seleccionado no esta Asignado a Ningun Departamento. ¿Desea ir a la Definición de Usuario?");
                return;
            }
        }
        else
        {
            ddlDepartamentoAsigna.SelectedValue = sCodigoDepartamento;
            ddlDepartamentoAsigna_SelectedIndexChanged(null, null);

            ddlSucursalAct.SelectedValue = codigoSucLabora;
            ddlSucursalAct_SelectedIndexChanged(null, null);
        }
    }

    protected void grdBienesDevolucionCab_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sMensajeError, sEtiqueta;

        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdBienesDevolucionCab.Rows.Count; i++)
                    grdBienesDevolucionCab.Rows[i].BackColor = System.Drawing.Color.White;

                int sNumROW = int.Parse(e.CommandArgument.ToString());

                ListaActivosAsignacionDevolucion("D","", ((Label)grdBienesDevolucionCab.Rows[sNumROW].FindControl("lblAbDocumentoGRDDEVCAB")).Text, out sMensajeError, out sEtiqueta);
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

                grdBienesDevolucionCab.Rows[sNumROW].BackColor = System.Drawing.Color.Yellow;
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR DOCUMENTO", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR DOCUMENTO");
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

    protected void grdDetalleDevolucion_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                DataTable dtDetalleDevolucion = (DataTable)ViewState["detalleDevolucion"];
                dtDetalleDevolucion.Rows.RemoveAt(rowNum);
                ViewState["detalleDevolucion"] = dtDetalleDevolucion;

                grdDetalleDevolucion.DataSource = dtDetalleDevolucion;
                grdDetalleDevolucion.DataBind();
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

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR ACTIVO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR ACTIVO");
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

    protected void lnkbtnEliminarTodo_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dtDetalleDevolucion = (DataTable)ViewState["detalleDevolucion"];

            for (int i = 0; i < grdDetalleDevolucion.Rows.Count; i++)
                dtDetalleDevolucion.Rows.RemoveAt(0);


            ViewState["detalleDevolucion"] = dtDetalleDevolucion;

            grdDetalleDevolucion.DataSource = dtDetalleDevolucion;
            grdDetalleDevolucion.DataBind();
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: ELIMINAR TODOS LOS ACTIVO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR TODOS LOS ACTIVO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void lnkbtnAgregar_Click(object sender, EventArgs e)
    {
        string sActivosAgregado = "";
        try
        {
            for (int i = 0; i < grdBienesDevolucion.Rows.Count; i++)
            {
                grdBienesDevolucion.Rows[i].BackColor = System.Drawing.Color.Yellow;

                DataTable dtDetalleDevolucion = (DataTable)ViewState["detalleDevolucion"];

                DataRow[] resulta = dtDetalleDevolucion.Select("BIE_CODIGO='" + ((Label)grdBienesDevolucion.Rows[i].FindControl("lblBienCodigoGRDBIEDEV")).Text + "'");

                if (resulta.Count() == 0)
                {
                    dtDetalleDevolucion.Rows.Add(((Label)grdBienesDevolucion.Rows[i].FindControl("lblBienCodigoGRDBIEDEV")).Text,//--BIE_CODIGO
                                                 ((Label)grdBienesDevolucion.Rows[i].FindControl("lblBienDescripcionGRDBIEDEV")).Text,//--BIE_DESCRIPCION
                                                 ((Label)grdBienesDevolucion.Rows[i].FindControl("lblBienValorGRDBIEDEV")).Text//--BIE_VALOR
                                                 );

                    ViewState["detalleDevolucion"] = dtDetalleDevolucion;
                    grdDetalleDevolucion.DataSource = dtDetalleDevolucion;
                    grdDetalleDevolucion.DataBind();
                }
                else
                {
                    sActivosAgregado = sActivosAgregado + " " + ((Label)grdBienesDevolucion.Rows[i].FindControl("lblBienCodigoGRDBIEDEV")).Text + " " +
                                                          " " + ((Label)grdBienesDevolucion.Rows[i].FindControl("lblBienDescripcionGRDBIEDEV")).Text + "<br>";
                }
            }

            if (sActivosAgregado.Length != 0)
            {
                OKMessageBox1.ShowMessage("Los siguientes activos ya se agregaron anteriormente." + "<br>" + sActivosAgregado);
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

           

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR TODO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR TODO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdBienesDevolucion_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "agregar")
        {
            string sActivosAgregado = "";

            try
            {
                int sNumROW = int.Parse(e.CommandArgument.ToString());

                grdBienesDevolucion.Rows[sNumROW].BackColor = System.Drawing.Color.Yellow;

                DataTable dtDetalleDevolucion = (DataTable)ViewState["detalleDevolucion"];

                DataRow[] resulta = dtDetalleDevolucion.Select("BIE_CODIGO='" + ((Label)grdBienesDevolucion.Rows[sNumROW].FindControl("lblBienCodigoGRDBIEDEV")).Text + "'");

                if (resulta.Count() == 0)
                {
                    dtDetalleDevolucion.Rows.Add(((Label)grdBienesDevolucion.Rows[sNumROW].FindControl("lblBienCodigoGRDBIEDEV")).Text,//--BIE_CODIGO
                                             ((Label)grdBienesDevolucion.Rows[sNumROW].FindControl("lblBienDescripcionGRDBIEDEV")).Text,//--BIE_DESCRIPCION
                                             ((Label)grdBienesDevolucion.Rows[sNumROW].FindControl("lblBienValorGRDBIEDEV")).Text//--BIE_VALOR
                                             );

                    ViewState["detalleDevolucion"] = dtDetalleDevolucion;
                    grdDetalleDevolucion.DataSource = dtDetalleDevolucion;
                    grdDetalleDevolucion.DataBind();
                }
                else
                {
                    sActivosAgregado = sActivosAgregado + " " + ((Label)grdBienesDevolucion.Rows[sNumROW].FindControl("lblBienCodigoGRDBIEDEV")).Text + " " +
                                                              " " + ((Label)grdBienesDevolucion.Rows[sNumROW].FindControl("lblBienDescripcionGRDBIEDEV")).Text + "<br>";
                }

                if (sActivosAgregado.Length != 0)
                {
                    OKMessageBox1.ShowMessage("El Activos seleccionado ya se agregaron anteriormente." + "<br>" + sActivosAgregado);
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

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR BIENES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR BIENES");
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

    protected void rblActivosBienesControl_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        lblNumeroSolicitud.Text = null;
        lblNumeroID.Text = null;
        lblCantidad.Text = null;
        lblAuxCantidad.Text = null;
        ddlUsuariosAsigna.SelectedIndex = 0;
        ddlUsuariosAsigna_SelectedIndexChanged(null, null);

        ddlActivos.DataSource = "";
        ddlActivos.DataBind();
        txtCodigoActivo.Text = null;
        txtObservaciones.Text = null;

        grDetalleSolicitud.DataSource = null;
        grDetalleSolicitud.DataBind();

        grdListaBienesControl.DataSource = null;
        grdListaBienesControl.DataBind();

        dsActivosFijos.dtAsignacionBienesDataTable dtDetalle = new dsActivosFijos.dtAsignacionBienesDataTable();
        ViewState.Add("detalle", dtDetalle);
        grdDetalleActivos.DataSource = dtDetalle;
        grdDetalleActivos.DataBind();

        grDetalleSolicitud.Visible = false;
        grdListaBienesControl.Visible = false;
        divDatosActivos.Visible = false;

        if (rblActivosBienesControl.SelectedValue == "A")
        {
            RecuperarDatosDetalle(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                grDetalleSolicitud.Visible = true;
                divDatosActivos.Visible = true;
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
        else
        {
            RecuperaBienesControl(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
                grdListaBienesControl.Visible = true;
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
    }

    protected void grdListaBienesControl_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "agregar")
        {
            try
            {
                int sROWNUM = int.Parse(e.CommandArgument.ToString());

                for (int i = 0; i < grdDetalleActivos.Rows.Count; i++)
                {
                    if (((Label)grdListaBienesControl.Rows[sROWNUM].FindControl("lblCodigoBienGRDBIECON")).Text == ((Label)grdDetalleActivos.Rows[i].FindControl("lblBienCodigoGRDDETACT")).Text)
                    {
                        OKMessageBox1.ShowMessage("No se puede agregar un Bien que se ingreso anteriormente...");
                        return;
                    }
                }

                DataTable dtDetalle = (DataTable)ViewState["detalle"];

                dtDetalle.Rows.Add("-1",//--NUMERO_SOLICITUD
                                   "-1",//--ID
                                   "1",//--CANTIDAD
                                   ((TextBox)grdListaBienesControl.Rows[sROWNUM].FindControl("txtDescripcionBienGRDBIECON")).Text,//--OBSERVACIONES
                                   ((Label)grdListaBienesControl.Rows[sROWNUM].FindControl("lblCodigoBienGRDBIECON")).Text,//--BIE_CODIGO
                                   ((Label)grdListaBienesControl.Rows[sROWNUM].FindControl("lblDescripcionBienGRDBIECON")).Text//--BIE_DESCRIPCION
                                   );

                ViewState["detalle"] = dtDetalle;
                grdDetalleActivos.DataSource = dtDetalle;
                grdDetalleActivos.DataBind();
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR NUEVO DETALLE", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR NUEVO DETALLE");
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
                int sROWNUM = int.Parse(e.CommandArgument.ToString());

                for (int i = 0; i < grdDetalleActivos.Rows.Count; i++)
                {
                    if (((Label)grdListaBienesControl.Rows[sROWNUM].FindControl("lblCodigoBienGRDBIECON")).Text == ((Label)grdDetalleActivos.Rows[i].FindControl("lblBienCodigoGRDDETACT")).Text)
                    {
                        OKMessageBox1.ShowMessage("No se puede agregar un Bien que se ingreso anteriormente...");
                        return;
                    }
                }

                lblNumeroSolicitud.Text = "-1";
                lblNumeroID.Text = "-1";
                lblCantidad.Text = "1";
                lblAuxCantidad.Text = "1";

                lblObservacionesBC.Text = ((TextBox)grdListaBienesControl.Rows[sROWNUM].FindControl("txtDescripcionBienGRDBIECON")).Text;
                lblBieCodigoBC.Text = ((Label)grdListaBienesControl.Rows[sROWNUM].FindControl("lblCodigoBienGRDBIECON")).Text;
                txtCodigoActivo.Text = ((Label)grdListaBienesControl.Rows[sROWNUM].FindControl("lblCodigoBienGRDBIECON")).Text;
                lblBieDescripBC.Text = ((Label)grdListaBienesControl.Rows[sROWNUM].FindControl("lblDescripcionBienGRDBIECON")).Text;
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


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR NUEVO DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR NUEVO DETALLE");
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

    protected void grdDetalleActivos_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (rblActivosBienesControl.Text == "A")
                    e.Row.Cells[5].Visible = true;
                else
                    e.Row.Cells[5].Visible = false;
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void rblActivoBienesControlDev_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        grdBienesDevolucion.DataSource = "";
        grdBienesDevolucion.DataBind();

        ListaActivosAsignacionDevolucion("C", rblActivoBienesControlDev.SelectedValue, "", out sMensajeError, out sEtiqueta);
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

    protected void ddlSucursalAct_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodSucAc.Text = ddlSucursalAct.SelectedValue;
    }
}