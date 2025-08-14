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
using CapaDeDatosSeguridades;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Net;
using CapaDeValidacion;

public partial class ActivosFijos_SolicitudCompra : System.Web.UI.Page
{
    string sPv_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "SolicitudCompra";

    r2d2 r = new r2d2();
    protected void Page_Load(object sender, EventArgs e)
    {
        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_OkButtonPressed);
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            txtCodigoTipoDocumento.Enabled = false;
            txtCodigoBien.Enabled = false;
            txtCodigoDepartamento.Enabled = false;
            txtCodigoUsuario.Enabled = false;
            txtCodigoUsuarioDestino.Enabled = false;

            TxtFechaSolicitud.Text = System.DateTime.Now.ToShortDateString();

            DatosAutorizacion(out sMensajeError, out sEtiqueta);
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

            ListaParametros(out sMensajeError, out sEtiqueta);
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

            ListarUsuariosDestino(out sMensajeError, out sEtiqueta);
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

            TipoDocumento(out sMensajeError, out sEtiqueta);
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

            ListGruposBienes(out sMensajeError, out sEtiqueta);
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

            _Categorias(out sMensajeError, out sEtiqueta);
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

            dsActivosFijos.dtDetalleSolicitudCompraDataTable dtDetalle = new dsActivosFijos.dtDetalleSolicitudCompraDataTable();
            ViewState.Add("detalle", dtDetalle);
            grDetalleSolicitud.DataSource = dtDetalle;
            grDetalleSolicitud.DataBind();

            lblNewDetalle.Text = "NEW";
        }
    }

    public void BotonesEnabled(bool b)
    {
        btnGuardar.Enabled = b;
        btnEliminar.Enabled = b;
        btnBuscar.Enabled = b;
        btnImprimir.Enabled = b;
    }

    public void DatosAutorizacion(out string sMensajeError, out string sEtiqueta)
    {
        string sAutorizado = "";
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsActivosFijos((objGeneral)Session["servidor"])).AutorizaUsuario(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser,out sAutorizado, out sPv_Error,out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length == 0)
                {
                    if (sAutorizado == "N")
                    {
                        sEtiqueta = "MENSAJE";
                        sMensajeError = "El Usuario " + ((objUsario)Session["usuarios"]).SCodigoUser + " no tiene permiso para realizar la Solicitud del Activo Fijo.";
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : USUARIO AUTORIZADO";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : USUARIO AUTORIZADO";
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : USUARIO AUTORIZADO", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : USUARIO AUTORIZADO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void ListaParametros(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaPrioridades("6", out sError);
            if (sError.Length == 0)
            {
                ddlPrioridad.DataValueField = "CODIGO_CAMPO1";
                ddlPrioridad.DataTextField = "DESCRIPCION_CAMPO";

                ddlPrioridad.DataSource = dt.Tables[0];
                ddlPrioridad.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR PARAMETROS";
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR PARAMETROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR PARAMETROS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void _Categorias(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsActivosFijos((objGeneral)Session["servidor"]))._listaCategoriasSoftware(out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                ddlCategorias.DataValueField = "CODIGO_CATEGORIA";
                ddlCategorias.DataTextField = "DESCRIPCION_CATEGORIA";

                ddlCategorias.DataSource = dt.Tables[0];
                ddlCategorias.DataBind();

                ddlCategorias_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : CATEGORIAS";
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR PARAMETROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR PARAMETROS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void _Software(string sCodigoCategoria, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsActivosFijos((objGeneral)Session["servidor"]))._listaSoftware(sCodigoCategoria,out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                ddlSoftware.DataValueField = "CODIGO_SOFTWARE";
                ddlSoftware.DataTextField = "DESCRIPCION_SOFTWARE";

                ddlSoftware.DataSource = dt.Tables[0];
                ddlSoftware.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : SOFTWARE";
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR SOFTWARE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR SOFTWARE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void TipoDocumento(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsActivosFijos((objGeneral)Session["servidor"])).Tipo_documentos(((objUsario)Session["usuarios"]).SCodigoEmp, "SOLICOMPRA", out sError);
            if (sError.Length == 0)
            {
                ddTipoDocumento.DataValueField = "TIPO_DOC_CODIGO";
                ddTipoDocumento.DataTextField = "TIPO_DOC_DESCRIP";

                ddTipoDocumento.DataSource = dt.Tables[0];
                ddTipoDocumento.DataBind();

                ddTipoDocumento_SelectedIndexChanged(null, null);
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

    private void ListGruposBienes(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaGruposBienes(((objUsario)Session["usuarios"]).SCodigoEmp, ddTipoDocumento.SelectedValue,out sError);
            if (sError.Length == 0)
            {
                ddlBienesServicios.DataValueField = "GB_CODIGO";
                ddlBienesServicios.DataTextField = "GB_DESCRIPCION";

                ddlBienesServicios.DataSource = dt.Tables[0];
                ddlBienesServicios.DataBind();

                ddlBienesServicios_SelectedIndexChanged(null, null);
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR BIENES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR BIENES");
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR BIENES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR BIENES");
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
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR DEPARTAMENTOS";
                sMensajeError = sError;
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

    public void ListaUsuarios(string sCodigoDepartamento,out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaUsuariosDep(((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoDepartamento, out sError);
            if (sError.Length == 0)
            {
                ddlUsuarios.DataValueField = "codigo_usuario";
                ddlUsuarios.DataTextField = "usu_nombres";

                ddlUsuarios.DataSource = dt.Tables[0];
                ddlUsuarios.DataBind();

                if (ddTipoDocumento.SelectedValue == "31")
                {
                    for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                    {
                        if (dt.Tables[0].Rows[i]["bdg_tipo"].ToString() == "S")
                            lblCodigoTipoBodeguero.Text = dt.Tables[0].Rows[i]["CODIGO_USUARIO"].ToString();
                    }

                    ddlUsuarios.SelectedValue = lblCodigoTipoBodeguero.Text;
                }

                ddlUsuarios_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR USUARIOS";
                sMensajeError = sError;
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

    public void ListarUsuariosDestino(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaUsuariosSistema(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlUsuarioDestino.DataValueField = "CODIGO_USUARIO";
                ddlUsuarioDestino.DataTextField = "NOMBRE_USUARIO";

                ddlUsuarioDestino.DataSource = dt.Tables[0];
                ddlUsuarioDestino.DataBind();

                ddlUsuarioDestino_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR USUARIOS DESTINOS";
                sMensajeError = sError;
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR USUARIOS DESTINOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR USUARIOS DESTINOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void GuardarCabeceraDetalle(string sAccion,string sEstado,DataTable dt,out string sOutNumeroSolicitud, out string sMensajeError, out string sEtiqueta)
    {
        sOutNumeroSolicitud = "";
        sEtiqueta = "";
        sMensajeError = "";
        
        try
        {
            if ((new clsActivosFijos((objGeneral)Session["servidor"])).GuardarSolicitudCompra(sAccion, ((objUsario)Session["usuarios"]).SCodigoEmp, 
                                                                       ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                       txtCodigoTipoDocumento.Text,txtMotivo.Text,ddlUsuarioDestino.SelectedValue, sEstado, lblNumeroSolicitud.Text, 
                                                                       dt, out sOutNumeroSolicitud,out sPv_Error, out sError))
            {
                if (sPv_Error.Length != 0)
                {
                    sEtiqueta = "ERROR : "+ sAccion + " SOLICITUD";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "MENSAJE_BD : "+ sAccion + " SOLICITUD";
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

           

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : " + sAccion + " SOLICITUD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : " + sAccion + " SOLICITUD");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void RecuperarDatosCabeceraDetalle(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ConsultaSolicitud(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser, "CD", txtCodigoTipoDocumento.Text, lblNumeroSolicitud.Text, "01/01/1900", "01/01/1900", out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length == 0)
                {
                    lblEstado.Text = ds.Tables[0].Rows[0]["ESTADO"].ToString();
                    lblEstadoDescripcion.Text = ds.Tables[0].Rows[0]["DESCRIPCION_ESTADO"].ToString();
                    if (ds.Tables[0].Rows[0]["ESTADO"].ToString() == "E")
                        lblEstadoDescripcion.ForeColor = System.Drawing.Color.DarkRed;
                    else
                        lblEstadoDescripcion.ForeColor = System.Drawing.ColorTranslator.FromHtml("#000066");

                    ddTipoDocumento.SelectedValue = ds.Tables[0].Rows[0]["TIPO_DOC_CODIGO"].ToString();
                    ddTipoDocumento_SelectedIndexChanged(null, null);
                    TxtFechaSolicitud.Text = ds.Tables[0].Rows[0]["FECHA"].ToString();
                    ddlUsuarioDestino.SelectedValue = ds.Tables[0].Rows[0]["USUARIO_DESTINO"].ToString();

                    if (ddTipoDocumento.SelectedValue != "31")
                        ddlUsuarioDestino_SelectedIndexChanged(null, null);
                    
                    txtMotivo.Text = ds.Tables[0].Rows[0]["MOTIVO"].ToString();

                    //***DETALLE***
                    dsActivosFijos.dtDetalleSolicitudCompraDataTable dtDetalle = new dsActivosFijos.dtDetalleSolicitudCompraDataTable();
                    dtDetalle.Merge(ds.Tables[1], true, MissingSchemaAction.Ignore);
                    ViewState.Add("detalle", dtDetalle);
                    grDetalleSolicitud.DataSource = dtDetalle;
                    grDetalleSolicitud.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : RECUPERAR SOLICITUD";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : RECUPERAR SOLICITUD";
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RECUPERAR SOLICITUD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RECUPERAR SOLICITUD");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public class PDFFooter : PdfPageEventHelper
    {
        // This is the contentbyte object of the writer
        PdfContentByte cb, img;
        // we will put the final number of pages in a template
        PdfTemplate template;
        // this is the BaseFont we are going to use for the header / footer
        BaseFont bf = null;
        // This keeps track of the creation time
        DateTime PrintTime = DateTime.Now;
        #region Properties
        private string _Title;
        public string Title
        {
            get { return _Title; }
            set { _Title = value; }
        }

        private string _HeaderLeft;
        public string HeaderLeft
        {
            get { return _HeaderLeft; }
            set { _HeaderLeft = value; }
        }
        private string _HeaderRight;
        public string HeaderRight
        {
            get { return _HeaderRight; }
            set { _HeaderRight = value; }
        }
        private Font _HeaderFont;
        public Font HeaderFont
        {
            get { return _HeaderFont; }
            set { _HeaderFont = value; }
        }
        private Font _FooterFont;
        public Font FooterFont
        {
            get { return _FooterFont; }
            set { _FooterFont = value; }
        }
        #endregion
        // write on top of document
        public override void OnOpenDocument(PdfWriter writer, Document document)
        {
            //base.OnOpenDocument(writer, document);
            /*PdfPTable tabFot = new PdfPTable(new float[] { 1F });
            tabFot.SpacingAfter = 10F;
            PdfPCell cell;
            tabFot.TotalWidth = 300F;
            cell = new PdfPCell(new Phrase("Header"));
            tabFot.AddCell(cell);
            tabFot.WriteSelectedRows(0, -1, 150, document.Top, writer.DirectContent);*/

            try
            {
                PrintTime = DateTime.Now;
                bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                cb = writer.DirectContent;
                template = cb.CreateTemplate(50, 50);
            }
            catch (DocumentException de)
            {
            }
            catch (System.IO.IOException ioe)
            {
            }

        }

        // write on start of each page
        public override void OnStartPage(PdfWriter writer, Document Doc)
        {
            base.OnStartPage(writer, Doc);
            Rectangle pageSize = Doc.PageSize;

            if (HeaderLeft + HeaderRight != string.Empty)
            {
                PdfPTable HeaderTable = new PdfPTable(2);
                HeaderTable.DefaultCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                HeaderTable.TotalWidth = pageSize.Width - 80;
                HeaderTable.SetWidthPercentage(new float[] { 45, 45 }, pageSize);

                PdfPCell HeaderLeftCell = new PdfPCell(new Phrase(8, HeaderLeft, HeaderFont));
                HeaderLeftCell.Padding = 5;
                HeaderLeftCell.PaddingBottom = 8;
                HeaderLeftCell.BorderWidthRight = 0;
                HeaderTable.AddCell(HeaderLeftCell);
                PdfPCell HeaderRightCell = new PdfPCell(new Phrase(8, HeaderRight, HeaderFont));
                HeaderRightCell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                HeaderRightCell.Padding = 5;
                HeaderRightCell.PaddingBottom = 8;
                HeaderRightCell.BorderWidthLeft = 0;
                HeaderTable.AddCell(HeaderRightCell);
                cb.SetRGBColorFill(0, 0, 0);
                HeaderTable.WriteSelectedRows(0, -1, pageSize.GetLeft(40), pageSize.GetTop(50), cb);
            }


        }

        // write on end of each page
        int cont, suma;
        public override void OnEndPage(PdfWriter writer, Document Doc)
        {
            //******************NUMERACION  DE PAGINAS*************************
            r2d2 rRuta = new r2d2();
            base.OnEndPage(writer, Doc);
            int pageN = writer.PageNumber;
            String text = "Pagina " + pageN + " de ";
            float len = bf.GetWidthPoint(text, 8);
            Rectangle pageSize = Doc.PageSize;
            cb.SetRGBColorFill(100, 100, 100);
            cb.BeginText();
            cb.SetFontAndSize(bf, 8);
            cb.SetTextMatrix(pageSize.GetRight(100), pageSize.GetBottom(30));
            cb.ShowText(text);
            cb.EndText();
            cb.AddTemplate(template, pageSize.GetRight(100) + len, pageSize.GetBottom(30));

            //********************FIN NUMERACION DE PAGINA************************************

            //********************DATOS CABECERA**********************************************

            ///   PARA IMAGEN EN CABECERA
            Rectangle page = Doc.PageSize;
            // Step 2 - create two column table;
            PdfPTable head = new PdfPTable(1);
            head.TotalWidth = page.Width / 8;


            // add header image; PdfPCell() overload sizes image to fit cell

            //*****PRODUCCION

            // PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(@"C:\vimasistem\COOP_CREA_NET\financiero\imagenes\CreaLogo.png"), true);
            PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(rRuta.pathTemp + @"\imagenes\CreaLogo.png"), true);
            imghead.HorizontalAlignment = Element.ALIGN_RIGHT;

            imghead.Border = Rectangle.NO_BORDER;
            head.AddCell(imghead);

            // write (write) table to PDF document;
            // WriteSelectedRows() requires you to specify absolute position!
            //head.WriteSelectedRows(0, -1, page.Width / 8, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);
            head.WriteSelectedRows(0, -1,page.Width / 2 + 200, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);

            //*************************FIN DATOS CABECERA*********************************************
        }

        //write on close of document
        public override void OnCloseDocument(PdfWriter writer, Document document)
        {
            //base.OnCloseDocument(writer, document);
            base.OnCloseDocument(writer, document);
            template.BeginText();
            template.SetFontAndSize(bf, 8);
            template.SetTextMatrix(0, 0);
            template.ShowText("" + (writer.PageNumber - 1));
            template.EndText();

        }
    }

    public void ImprimirPDF()
    {
        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ConsultaSolicitud(((objUsario)Session["usuarios"]).SCodigoEmp, 
                                                                                ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser, "CD", txtCodigoTipoDocumento.Text, 
                                                                                lblNumeroSolicitud.Text, "01/01/1900", "01/01/1900", out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length != 0)
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE BD : RECUPERAR INFORMACIÓN", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE BD : RECUPERAR INFORMACIÓN");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RECUPERAR INFORMACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: RECUPERAR INFORMACIÓN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }



            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\SolicitudActivoFijo_" + lblNumeroSolicitud.Text + "_" + sIP + ".pdf";

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string pdfpath = Server.MapPath("PDFs");

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");


            Doc.SetMargins(10.0f, 10.0f, 50.0f, 20f);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            writer.PageEvent = new PDFFooter();
            Doc.Open();

            PdfContentByte cb = writer.DirectContent;


            //*****************DATOS EMPRESA**********************
            try
            {
                Font TituloNomEmpresa = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
                Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);

                PdfPTable tcab = new PdfPTable(1);
                tcab.WidthPercentage = 100;
                tcab.TotalWidth = page.Width - 120;
                tcab.HorizontalAlignment = 0;
                float[] widthstcab = new float[] { .3f };
                tcab.SetWidths(widthstcab);
                tcab.SpacingBefore = 10f;

                PdfPCell celd1 = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp, TituloNomEmpresa));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_CENTER;
                tcab.AddCell(celd1);

                PdfPCell celd2 = new PdfPCell(new Phrase("Oficina: " + ((objUsario)Session["usuarios"]).SNomAge, letravalor));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                tcab.AddCell(celd2);

                PdfPCell celd3 = new PdfPCell(new Phrase("Solicitud de Activo Fijo Nro.: " + ds.Tables[0].Rows[0]["NUMERO_SOLICITUD"].ToString(), letravalor));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_CENTER;
                tcab.AddCell(celd3);

                Doc.Add(tcab);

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

               

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS EMPRESA", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS EMPRESA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }

                
            }
            //*****************FIN DATOS EMPRESA**********************


            //*****************DATOS CABECERA**********************
            try
            {
                Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font letras = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                PdfPTable tcab1 = new PdfPTable(4);
                tcab1.WidthPercentage = 100;
                tcab1.TotalWidth = page.Width - 120;
                tcab1.HorizontalAlignment = 0;
                float[] widthstcab1 = new float[] { .2f, .3f, .1f, .3f };
                tcab1.SetWidths(widthstcab1);
                tcab1.SpacingBefore = 10f;

                PdfPCell celd1 = new PdfPCell(new Phrase("Tipo Documento: ", Subtitulos));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd1);

                PdfPCell celd2 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["TIPO_DOC_CODIGO"].ToString() + " " + ds.Tables[0].Rows[0]["TIPO_DOC_DESCRIP"].ToString(), letras));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd2);

                PdfPCell celd3 = new PdfPCell(new Phrase("Fecha: ", Subtitulos));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd3);

                PdfPCell celd4 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["FECHA"].ToString(), letras));
                celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd4);

                //-----------------------------

                PdfPCell celd5 = new PdfPCell(new Phrase("Usuario Destino: ", Subtitulos));
                celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd5);

                PdfPCell celd6 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["USUARIO_DESTINO"].ToString() + " " + ds.Tables[0].Rows[0]["USU_NOMBRE_DESTINO"].ToString(), letras));
                celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd6);

                PdfPCell celd7 = new PdfPCell(new Phrase("Motivo: ", Subtitulos));
                celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd7);

                PdfPCell celd8 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["MOTIVO"].ToString(), letras));
                celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd8);

                Doc.Add(tcab1);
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

              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS CABECERA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS CABECERA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //*****************FIN DATOS CABECERA**********************

            Chunk c0 = new Chunk
            ("\n", FontFactory.GetFont("TIMES", 8, Font.BOLD));
            Paragraph p0 = new Paragraph();
            p0.SpacingBefore = 02f;
            p0.Alignment = Element.ALIGN_LEFT;
            p0.Add(c0);
            Doc.Add(p0);

            //************************DETALLE********************
            try
            {
                Font SubtitulosCabDet = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);

                PdfPTable tDetPago = new PdfPTable(9);
                tDetPago.WidthPercentage = 100;
                tDetPago.TotalWidth = page.Width - 90;
                tDetPago.HorizontalAlignment = 0;
                float[] widthstDetPago = new float[] { .05f, .2f, .05f, .2f, .1f, .2f, .1f, .3f, .1f };
                tDetPago.SetWidths(widthstDetPago);

                PdfPCell celdDet1 = new PdfPCell(new Phrase("", SubtitulosCabDet));
                celdDet1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdDet1.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetPago.AddCell(celdDet1);

                PdfPCell celdDet2 = new PdfPCell(new Phrase("Departamento" + "\n", SubtitulosCabDet));
                celdDet2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdDet2.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetPago.AddCell(celdDet2);

                PdfPCell celdDet3 = new PdfPCell(new Phrase("" + "\n", SubtitulosCabDet));
                celdDet3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdDet3.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetPago.AddCell(celdDet3);

                PdfPCell celdDet4 = new PdfPCell(new Phrase("Usuario" + "\n", SubtitulosCabDet));
                celdDet4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdDet4.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetPago.AddCell(celdDet4);

                PdfPCell celdDet5 = new PdfPCell(new Phrase("" + "\n", SubtitulosCabDet));
                celdDet5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdDet5.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetPago.AddCell(celdDet5);

                PdfPCell celdDet6 = new PdfPCell(new Phrase("Bienes" + "\n", SubtitulosCabDet));
                celdDet6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdDet6.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetPago.AddCell(celdDet6);

                PdfPCell celdDet7 = new PdfPCell(new Phrase("Cantidad" + "\n", SubtitulosCabDet));
                celdDet7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdDet7.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetPago.AddCell(celdDet7);

                PdfPCell celdDet8 = new PdfPCell(new Phrase("Descripción" + "\n", SubtitulosCabDet));
                celdDet8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdDet8.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetPago.AddCell(celdDet8);

                PdfPCell celdDet9 = new PdfPCell(new Phrase("Prioridad" + "\n", SubtitulosCabDet));
                celdDet9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdDet9.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetPago.AddCell(celdDet9);

                Doc.Add(tDetPago);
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLE ETIQUETA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLE ETIQUETA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //************************FIN DETALLE PAGO PREOVEEDORES********************


            PdfPTable tRecuadro = new PdfPTable(1);
            tRecuadro.WidthPercentage = 100;
            tRecuadro.TotalWidth = page.Width - 90;
            float[] widthstRecuadro = new float[] { .4f, };
            tRecuadro.SetWidths(widthstRecuadro);


            //**********************************INFORMACION DETALLE PAGO PROVEEDORES****************************
            try
            {
                Font LetraContenido = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);

                PdfPTable tDetInfo = new PdfPTable(9);
                tDetInfo.WidthPercentage = 100;
                tDetInfo.TotalWidth = page.Width - 90;
                tDetInfo.HorizontalAlignment = 0;
                float[] widthstDetInfo = new float[] { .05f, .2f, .05f, .2f, .1f, .2f, .1f, .3f, .1f };
                tDetInfo.SetWidths(widthstDetInfo);

                for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                {
                    PdfPCell celd1Det = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["DEP_CODIGO"].ToString(), LetraContenido));
                    celd1Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd1Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInfo.AddCell(celd1Det);

                    PdfPCell celd2Det = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["DEP_DESCRIPCION"].ToString(), LetraContenido));
                    celd2Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2Det.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetInfo.AddCell(celd2Det);

                    PdfPCell celd3Det = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["USUARIO_DESTINO"].ToString(), LetraContenido));
                    celd3Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd3Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInfo.AddCell(celd3Det);

                    PdfPCell celd4Det = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["USU_NOMBRES"].ToString(), LetraContenido));
                    celd4Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd4Det.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetInfo.AddCell(celd4Det);

                    PdfPCell celd5Det = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["GB_CODIGO"].ToString(), LetraContenido));
                    celd5Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd5Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInfo.AddCell(celd5Det);

                    PdfPCell celd5CueCod1 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["GB_DESCRIPCION"].ToString(), LetraContenido));
                    celd5CueCod1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd5CueCod1.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetInfo.AddCell(celd5CueCod1);

                    PdfPCell celd6Det = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["CANTIDAD"].ToString(), LetraContenido));
                    celd6Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd6Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInfo.AddCell(celd6Det);

                    PdfPCell celd7Det = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["DESCRIPCION"].ToString(), LetraContenido));
                    celd7Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd7Det.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetInfo.AddCell(celd7Det);

                    PdfPCell celd8CueCod1 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["DESCRIPCION_PRIORIDAD"].ToString(), LetraContenido));
                    celd8CueCod1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd8CueCod1.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetInfo.AddCell(celd8CueCod1);
                }

                PdfPCell celda = new PdfPCell((tDetInfo));
                celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celda.HorizontalAlignment = Element.ALIGN_CENTER;
                celda.BorderWidth = 1f;
                tRecuadro.AddCell(celda);

                Doc.Add(tRecuadro);

            }
            catch (Exception ex)
            {
                Doc.Close();

                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

            

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLE DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLE DATOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //**********************************FIN INFORMACION DETALLE PAGO PROVEEDORES****************************


            //************************************FIRMAS******************************************
            try
            {
                Font LetraFirmas = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);

                PdfPTable tFirmas = new PdfPTable(1);
                tFirmas.WidthPercentage = 100;
                tFirmas.TotalWidth = page.Width - 120;
                tFirmas.HorizontalAlignment = 0;
                float[] widthstFirmas = new float[] { .2f };
                tFirmas.SetWidths(widthstFirmas);
                tFirmas.SpacingBefore = 10f;

                PdfPCell celdFirm1 = new PdfPCell(new Phrase("\n\n" + "___________________________", LetraFirmas));
                celdFirm1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFirm1.HorizontalAlignment = Element.ALIGN_CENTER;
                tFirmas.AddCell(celdFirm1);

               
                //------------------------------------------------------------

                PdfPCell celdFirm5 = new PdfPCell(new Phrase("Elaborado " + "\n\n" +
                                                              ds.Tables[0].Rows[0]["NOMBRE_USUARIO_ELABORA"].ToString(), LetraFirmas));
                celdFirm5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFirm5.HorizontalAlignment = Element.ALIGN_CENTER;
                tFirmas.AddCell(celdFirm5);

                Doc.Add(tFirmas);
            }
            catch (Exception ex)
            {
                Doc.Close();
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : FIRMAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : FIRMAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //************************************FIN FIRMAS******************************************


            Chunk c1 = new Chunk
            ("Fecha de Impresión: " + System.DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), FontFactory.GetFont("TIMES", 8, Font.BOLD));
            Paragraph p1 = new Paragraph();
            p1.SpacingBefore = 02f;
            p1.Alignment = Element.ALIGN_LEFT;
            p1.Add(c1);
            Doc.Add(p1);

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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

          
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

    public void NuevoDetalle()
    {
        if (ddTipoDocumento.SelectedValue != "31")
        {
            ddlDepartamentos_SelectedIndexChanged(null, null);
        }

        ddlBienesServicios.SelectedIndex = 0;
        ddlBienesServicios_SelectedIndexChanged(null, null);
        txtDescipcionDetalle.Text = null;
        ddlPrioridad.SelectedIndex = 0;
        txtCantidad.Text = null;
        lblNewDetalle.Text = "NEW";

        if (ddTipoDocumento.SelectedValue != "31")
            ddlUsuarioDestino_SelectedIndexChanged(null, null);
    }

    void omb_OkButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/Default2.aspx");
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sOutNumeroSolicitud, sMensajeError, sEtiqueta;

        if (lblNumeroSolicitud.Text.Length != 0)
        {
            GuardarCabeceraDetalle("ELIMINAR", "N", null, out sOutNumeroSolicitud, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                lblNumeroSolicitud.Text = sOutNumeroSolicitud;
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
            OKMessageBox1.ShowMessage("No se puede eliminar la Solicitud debido a que no existe el número...");
        }
    }

    protected void ddlDepartamentos_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        txtCodigoDepartamento.Text = ddlDepartamentos.SelectedValue;

        ListaUsuarios(txtCodigoDepartamento.Text, out sMensajeError, out sEtiqueta);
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

    protected void ddlUsuarios_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoUsuario.Text = ddlUsuarios.SelectedValue;
    }

    protected void ddlBienesServicios_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoBien.Text = ddlBienesServicios.SelectedValue;
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        if (txtCodigoDepartamento.Text.Length != 0 && txtCodigoUsuario.Text.Length != 0 && txtCodigoBien.Text.Length != 0 &&
            txtCantidad.Text.Length != 0 && txtDescipcionDetalle.Text.Length != 0 && ddlPrioridad.SelectedValue.Length != 0)
        {
            if (ddTipoDocumento.SelectedValue == "31")
            {
                if (ddlCategorias.SelectedValue == "0")
                {
                    OKMessageBox1.ShowMessage("Tiene que seleccionar la categoria");
                    return;
                }

                if (ddlSoftware.SelectedValue == "0")
                {
                    OKMessageBox1.ShowMessage("Tiene que seleccionar el tipo de software");
                    return;
                }

                if (ddlAmortizacion.SelectedValue == "0")
                {
                    OKMessageBox1.ShowMessage("Tiene que seleccionar el tipo de amortización");
                    return;
                }
            }


            if (lblNewDetalle.Text == "NEW")
            {
                try
                {
                    DataTable dtDetalle = (DataTable)ViewState["detalle"];

                    dtDetalle.Rows.Add(txtCodigoDepartamento.Text,//--DEP_CODIGO
                                       ddlDepartamentos.SelectedItem,//--DEP_DESCRIPCION
                                       txtCodigoUsuario.Text,//--CODIGO_USUARIO
                                       ddlUsuarios.SelectedItem,//--USU_NOMBRES
                                       txtCodigoBien.Text,//--GB_CODIGO
                                       ddlBienesServicios.SelectedItem,//--GB_DESCRIPCION
                                       txtDescipcionDetalle.Text,//--DESCRIPCION
                                       ddlPrioridad.SelectedValue,//--PRIORIDAD
                                       txtCantidad.Text,//--CANTIDAD
                                       ddlPrioridad.SelectedItem,//--
                                       ddlCategorias.SelectedValue,//--CODIGO_CATEGORIA
                                       ddlCategorias.SelectedItem,//--DESCRIPCION_CATEGORIA
                                       ddlSoftware.SelectedValue,//--CODIGO_SOFTWARE
                                       ddlSoftware.SelectedItem,//--DESCRIPCION_SOFTWARE
                                       ddlAmortizacion.SelectedValue,//--AMORTIZACION
                                       ddlAmortizacion.SelectedItem//--DECRIPCION_AMORTIZACION
                                       );

                    ViewState["detalle"] = dtDetalle;
                    grDetalleSolicitud.DataSource = dtDetalle;
                    grDetalleSolicitud.DataBind();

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
            else
            {
                try
                {
                    int rowNum = Convert.ToInt32(lblNumeroGRID.Text);
                    DataTable dtdetalle = (DataTable)ViewState["detalle"];

                    dtdetalle.Rows[rowNum]["DEP_CODIGO"] = txtCodigoDepartamento.Text;
                    dtdetalle.Rows[rowNum]["DEP_DESCRIPCION"] = ddlDepartamentos.SelectedItem;
                    dtdetalle.Rows[rowNum]["USUARIO_DESTINO"] = txtCodigoUsuario.Text;
                    dtdetalle.Rows[rowNum]["USU_NOMBRES"] = ddlUsuarios.SelectedItem;
                    dtdetalle.Rows[rowNum]["GB_CODIGO"] = txtCodigoBien.Text;
                    dtdetalle.Rows[rowNum]["GB_DESCRIPCION"] = ddlBienesServicios.SelectedItem;
                    dtdetalle.Rows[rowNum]["DESCRIPCION"] = txtDescipcionDetalle.Text;
                    dtdetalle.Rows[rowNum]["PRIORIDAD"] = ddlPrioridad.SelectedValue;
                    dtdetalle.Rows[rowNum]["CANTIDAD"] = txtCantidad.Text;
                    dtdetalle.Rows[rowNum]["DESCRIPCION_PRIORIDAD"] = ddlPrioridad.SelectedItem;
                    dtdetalle.Rows[rowNum]["CODIGO_CATEGORIA"] = ddlCategorias.SelectedValue;
                    dtdetalle.Rows[rowNum]["DESCRIPCION_CATEGORIA"] = ddlCategorias.SelectedItem;
                    dtdetalle.Rows[rowNum]["CODIGO_SOFTWARE"] = ddlSoftware.SelectedValue;
                    dtdetalle.Rows[rowNum]["DESCRIPCION_SOFTWARE"] = ddlSoftware.SelectedItem;
                    dtdetalle.Rows[rowNum]["AMORTIZACION"] = ddlAmortizacion.SelectedValue;
                    dtdetalle.Rows[rowNum]["DESCRIPCION_AMORTIZACION"] = ddlAmortizacion.SelectedItem;

                    ViewState["detalle"] = dtdetalle;
                    grDetalleSolicitud.DataSource = dtdetalle;
                    grDetalleSolicitud.DataBind();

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
            OKMessageBox1.ShowMessage("Tiene que completar la información para ingresar le detalle...");
        }
    }

    protected void grDetalleSolicitud_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if(e.CommandName== "seleccionar")
        {
            try
            {
                for (int i = 0; i < grDetalleSolicitud.Rows.Count; i++)
                    grDetalleSolicitud.Rows[i].BackColor = System.Drawing.Color.White;


                lblNewDetalle.Text = "MODIFICA";

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grDetalleSolicitud.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumeroGRID.Text = rowNum.ToString();

                ddlDepartamentos.SelectedValue = ((Label)grDetalleSolicitud.Rows[rowNum].FindControl("lblCodigoDepartamentoGRDDEP")).Text;
                ddlDepartamentos_SelectedIndexChanged(null, null);
                ddlUsuarios.SelectedValue = ((Label)grDetalleSolicitud.Rows[rowNum].FindControl("lblCodigoUsuarioGRDDEP")).Text;
                ddlUsuarios_SelectedIndexChanged(null, null);
                ddlBienesServicios.SelectedValue = ((Label)grDetalleSolicitud.Rows[rowNum].FindControl("lblCodigoBienServicioGRDDEP")).Text;
                ddlBienesServicios_SelectedIndexChanged(null, null);
                txtCantidad.Text = ((Label)grDetalleSolicitud.Rows[rowNum].FindControl("lblCantidadGRDDEP")).Text;
                txtDescipcionDetalle.Text = ((Label)grDetalleSolicitud.Rows[rowNum].FindControl("lblDescripcionGRDDEP")).Text;
                ddlPrioridad.SelectedValue = ((Label)grDetalleSolicitud.Rows[rowNum].FindControl("lblPrioridadGRDDEP")).Text;

                ddlCategorias.SelectedValue = ((Label)grDetalleSolicitud.Rows[rowNum].FindControl("lblCodigoCategoriadGRDDEP")).Text;
                ddlCategorias_SelectedIndexChanged(null, null);

                ddlSoftware.SelectedValue = ((Label)grDetalleSolicitud.Rows[rowNum].FindControl("lblCodigoSoftwareGRDDEP")).Text;

                ddlAmortizacion.SelectedValue = ((Label)grDetalleSolicitud.Rows[rowNum].FindControl("lblAmortizacionGRDDEP")).Text;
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

          
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR DETALLE");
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
                grDetalleSolicitud.DataSource = dtDetalle;
                grDetalleSolicitud.DataBind();
                
                NuevoDetalle();
            }
            catch(Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR DETALLE");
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

    protected void ddTipoDocumento_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        divSoftware.Visible = false;
        divVersion.Visible = false;
        divAmortizacion.Visible = false;
        ddlDepartamentos.Enabled = true;
        ddlAmortizacion.SelectedIndex = 0;

        txtCodigoTipoDocumento.Text = ddTipoDocumento.SelectedValue;

        if (txtCodigoTipoDocumento.Text == "31")
        {
            divSoftware.Visible = true;
            divVersion.Visible = true;
            divAmortizacion.Visible = true;

            ddlDepartamentos.Enabled = false;
            ddlDepartamentos.SelectedValue = "010";
            ddlDepartamentos_SelectedIndexChanged(null, null);
        }

        ListGruposBienes(out sMensajeError, out sEtiqueta);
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

    protected void ddlUsuarioDestino_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            ddlUsuarioDestino.SelectedValue = ((objUsario)Session["usuarios"]).SCodigoUser;
            txtCodigoUsuarioDestino.Text = ddlUsuarioDestino.SelectedValue;

            char[] delimiterChars = { ':' };
            string[] words = ddlUsuarioDestino.SelectedItem.ToString().Split(delimiterChars);

            if (words[0].Length != 0)
            {
                ddlDepartamentos.SelectedValue = words[0];
                ddlDepartamentos_SelectedIndexChanged(null, null);

                ddlUsuarios.SelectedValue = txtCodigoUsuarioDestino.Text;
                ddlUsuarios_SelectedIndexChanged(null, null);

                BotonesEnabled(true);
            }
            else
            {
                OKMessageBox1.ShowMessage("El Usuario seleccionado no esta asignado a ningun departamento...");
                BotonesEnabled(true);
            }
        }
        catch (Exception ex)
        {
            BotonesEnabled(false);
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELMINAR DETALLE", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELMINAR DETALLE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("SolicitudActivoFijo.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sOutNumeroSolicitud, sMensajeError, sEtiqueta;

        if (txtCodigoTipoDocumento.Text.Length == 0 || TxtFechaSolicitud.Text.Length == 0 ||
            txtCodigoUsuarioDestino.Text.Length == 0 || txtMotivo.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que completar la información de la solicitud para guardarla");
            return;
        }

        if (grDetalleSolicitud.Rows.Count == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que ingresar el detalle de la Solicitud...");
            return;
        }

        GuardarCabeceraDetalle("GRABAR", "N", (DataTable)ViewState["detalle"], out sOutNumeroSolicitud,out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            lblNumeroSolicitud.Text = sOutNumeroSolicitud;
            OKMessageBox1.ShowMessage("La Solicitud se ha guardado exitosamente...");

            RecuperarDatosCabeceraDetalle(out sMensajeError, out sEtiqueta);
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

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta Seguro de ELIMINAR la solicitud de Activo Fijo?");
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "PopupBusquedaSolicitudActivoFijo.aspx");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayf()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

    protected void txtNumeroSolicitud_TextChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        lblNumeroSolicitud.Text = txtNumeroSolicitud.Text;
        ddTipoDocumento.SelectedValue = txtCodigoTipoDocumento.Text;
        RecuperarDatosCabeceraDetalle(out sMensajeError, out sEtiqueta);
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

    protected void btnImprimir_Click(object sender, EventArgs e)
    {
        if (lblNumeroSolicitud.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Para imprimir tiene que guardar la solicitud o recuperarla.");
            return;
        }

        ImprimirPDF();
    }

    protected void ddlCategorias_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        _Software(ddlCategorias.SelectedValue, out sMensajeError, out sEtiqueta);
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
}