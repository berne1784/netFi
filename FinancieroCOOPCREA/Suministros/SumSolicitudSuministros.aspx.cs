using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDatosObjetos;
using CapaDeDatosSuministros;
using CapaDeValidacion;
using CapaDeDatosActivosFijos;

public partial class Suministros_SumSolicitudSuministros : System.Web.UI.Page
{
    string sPv_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "SUM_SOLI_SUMINISTROS";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        if (!IsPostBack)
        {
            if (Session["usuarios"] == null)
            {
                Response.Redirect("~/Default.aspx");
            }

            string sMensajeError, sEtiqueta;

            lblCodigoUsuarioSolicitante.Text = ((objUsario)Session["usuarios"]).SCodigoUser;
            lblNombreSolicitante.Text = ((objUsario)Session["usuarios"]).SNomApe;

            txtFecha.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtCodigoDepartamento.Enabled = false;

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

            ListaDepartamentosSoli(out sMensajeError, out sEtiqueta);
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

            dsSuministros.dtDetalleSuministrosDataTable dtDetalle = new dsSuministros.dtDetalleSuministrosDataTable();
            ViewState.Add("detalleSum", dtDetalle);
            grdSuministros.DataSource = dtDetalle;
            grdSuministros.DataBind();

            lblNewDetalle.Text = "NEW";
            txtCodigoDestino.Enabled = false;
            txtCodigoSubDestino.Enabled = false;
            ddlDestino.Enabled = false;
            ddlSubDestino.Enabled = false;

            ddlTipoSolicitud.Enabled = false;

            if (((objUsario)Session["usuarios"]).SCodigoRol == "CONTAFIN" || 
                ((objUsario)Session["usuarios"]).SCodigoRol == "ANL_PROV" ||
                ((objUsario)Session["usuarios"]).SCodigoRol == "ASIS_PROV")
            {
                ddlTipoSolicitud.Enabled = true;
            }
            else
            {
                ddlTipoSolicitud.SelectedValue = "D";
            }
        }
    }

    public void ListaParametros(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaPrioridades("15", out sError);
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

    public void ListaDepartamentosSoli(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsSuministros((objGeneral)Session["servidor"])).ListaDepartamentosSoli(out sPv_Error, out sError);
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

    public void ListaDestinoSuministro(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        ddlSubDestino.DataSource = null;
        ddlSubDestino.DataBind();

        try
        {
            DataSet ds = (new clsSuministros((objGeneral)Session["servidor"])).ListaDestino("18",ddlDepartamentos.SelectedValue,out sPv_Error,out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length == 0)
                {
                    ddlDestino.DataValueField = "CODIGO_CAMPO1";
                    ddlDestino.DataTextField = "DESCRIPCION_CAMPO";

                    ddlDestino.DataSource = ds.Tables[0];
                    ddlDestino.DataBind();

                    ddlDestino_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DESTINO";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DESTINO";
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "E", "Exception : DESTINO" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DESTINO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void ListaSubDestinoSuministro(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        ddlSubDestino.DataSource = null;
        ddlSubDestino.DataBind();

        try
        {
            DataSet ds = (new clsSuministros((objGeneral)Session["servidor"])).ListaSubDestino("19",ddlDestino.SelectedValue, out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length == 0)
                {
                    ddlSubDestino.DataValueField = "CODIGO_CAMPO1";
                    ddlSubDestino.DataTextField = "DESCRIPCION_CAMPO";

                    ddlSubDestino.DataSource = ds.Tables[0];
                    ddlSubDestino.DataBind();

                    ddlSubDestino_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : SUBDESTINO";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : SUBDESTINO";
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

            

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "E", "Exception : SUBDESTINO" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SUBDESTINO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void BuscarSuministros(string sTipoBusqueda, string sCodigoDescripcion, string sFechaInicial, string sFechaFinal,
                                  out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsSuministros((objGeneral)Session["servidor"])).BuscarSuministros(sTipoBusqueda, sCodigoDescripcion, sFechaInicial, sFechaFinal, out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length == 0)
                {
                    lblNombreProducto.Text = ds.Tables[0].Rows[0]["PROD_DESCRIPCION"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : BUSCAR SUMINISTROS";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : BUCAR SUMINISTROS";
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

         

            


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "E", "Exception : BUSCAR SUMINISTROS" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR SUMINISTROS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void BuscaProductos(string sTipoBusqueda, string sCodigoDescripcion, string sDepartamentoCodigo, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsSuministros((objGeneral)Session["servidor"])).ListaProductoSolicitud(sTipoBusqueda, sCodigoDescripcion,sDepartamentoCodigo, out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length == 0)
                {
                    grdProductos.DataSource = ds.Tables[0];
                    grdProductos.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : BUSCAR PRODUCTOS";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : BUCAR PRODUCTOS";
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "E", "Exception : BUSCAR PRODUCTOSS" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR PRODUCTOS");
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
        txtCodigoProducto.Text = null;
        lblNombreProducto.Text = null;
        txtCantidad.Text = null;
    }

    public void GuardarEliminarSolicitud(string sAccion, string sCodigoUsuarioSolicitante, string sFechaSolicitud, string sObservaciones,
                                         string sEstado, string sCodigoPrioridad, string sInputCodigSolicitud, string sCodigoDepartamento, DataTable dt, 
                                         string sCodigoDestino, string sCodigoSubdestino, out string sOutPutCodigoSolicitud, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        sOutPutCodigoSolicitud = "";
        try
        {
            if ((new clsSuministros((objGeneral)Session["servidor"])).GuardarSolicitud(sAccion, sCodigoUsuarioSolicitante, sFechaSolicitud, sObservaciones,
                                                                      sEstado, sCodigoPrioridad, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                      ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                      ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                      sInputCodigSolicitud, sCodigoDepartamento, dt, sCodigoDestino,sCodigoSubdestino,ddlTipoSolicitud.SelectedValue,
                                                                      out sOutPutCodigoSolicitud, out sPv_Error, out sError))
            {
                if (sPv_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : " + sAccion + " SOLICITUD";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : " + sAccion + " SOLICITUD";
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

            

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "E", "Exception : " + sAccion + " SOLICITUD" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    public void RecueperarInformacion(string sCodigoSolicitud, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        
        try
        {
            DataSet ds = (new clsSuministros((objGeneral)Session["servidor"])).BuscarSolicitud("CD",sCodigoSolicitud,((objUsario)Session["usuarios"]).SCodigoUser,"01/01/1900","01/01/1900", out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length == 0)
                {
                    //*****CACBECERA****
                    lblNumeroSolicitud.Text = ds.Tables[0].Rows[0]["sum_codigo_solicitud"].ToString();
                    lblEstado.Text = ds.Tables[0].Rows[0]["descripcion_estado"].ToString();
                    lblCodigoUsuarioSolicitante.Text = ds.Tables[0].Rows[0]["codigo_usu_solicitante"].ToString();
                    lblNombreSolicitante.Text = ds.Tables[0].Rows[0]["nombres_usuairo_soli"].ToString();
                    txtFecha.Text = ds.Tables[0].Rows[0]["fecha_solicitud"].ToString();
                    ddlPrioridad.Text = ds.Tables[0].Rows[0]["codigo_prioridad"].ToString();
                    ddlDepartamentos.SelectedValue = ds.Tables[0].Rows[0]["dep_codigo"].ToString();
                    ddlDepartamentos_SelectedIndexChanged(null, null);
                    txtObservaciones.Text = ds.Tables[0].Rows[0]["observaciones"].ToString();
                    ddlDestino.SelectedValue= ds.Tables[0].Rows[0]["codigo_destino"].ToString();
                    ddlDestino_SelectedIndexChanged(null, null);
                    ddlSubDestino.SelectedValue = ds.Tables[0].Rows[0]["codigo_subdestino"].ToString();
                    ddlSubDestino_SelectedIndexChanged(null, null);

                    //*****DETALLE****
                    dsSuministros.dtDetalleSuministrosDataTable dtDetalle = new dsSuministros.dtDetalleSuministrosDataTable();
                    dtDetalle.Merge(ds.Tables[1], true, MissingSchemaAction.Ignore);
                    ViewState.Add("detalleSum", dtDetalle);
                    grdSuministros.DataSource = dtDetalle;
                    grdSuministros.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : RECUPERAR DATOS";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : RECUPERAR DATOS";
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

         

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "E", "Exception : RECUPERAR DATOS" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RECUPERAR DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sEtiqueta, sMensajeError, sOutPutCodigoSolcitud;

        GuardarEliminarSolicitud("ELIMINAR", lblCodigoUsuarioSolicitante.Text, txtFecha.Text, txtObservaciones.Text, "P",
                                 ddlPrioridad.SelectedValue, lblNumeroSolicitud.Text,ddlDepartamentos.SelectedValue, null, 
                                 ddlDestino.SelectedValue,ddlSubDestino.SelectedValue,out sOutPutCodigoSolcitud,
                                 out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            OKMessageBox1.ShowMessage("La Solcitud se elimino exitosamente...");

            RecueperarInformacion(lblNumeroSolicitud.Text, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta,  sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void btnBuscaProducto_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        grdProductos.DataSource = null;
        grdProductos.DataBind();
        rblTipoBusqueda.SelectedIndex = 0;
        rblTipoBusqueda_SelectedIndexChanged(null, null);

        BuscaProductos(rblTipoBusqueda.SelectedValue, txtCodigoDescripcion.Text, ddlDepartamentos.SelectedValue, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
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

        ModalPopupExtender3.Show();
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        if (txtCodigoProducto.Text.Length == 0 || lblNombreProducto.Text.Length == 0) 
        {
            OKMessageBox1.ShowMessage("No existe los datos del producto...");
            return;
        }

        if (txtCantidad.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que ingresar la cantidad...");
            return;
        }

        if (lblNewDetalle.Text == "NEW")
        {
            for (int i = 0; i < grdSuministros.Rows.Count; i++)
            {
                if (((Label)grdSuministros.Rows[i].FindControl("lblCodigoSuministroGRDSUM")).Text == txtCodigoProducto.Text)
                {
                    OKMessageBox1.ShowMessage("No se puede agregar el suministro debido a que ya se encuentra en le detalle.");
                    return;
                }
            }


            try
            {
                DataTable dtDetalle = (DataTable)ViewState["detalleSum"];

                dtDetalle.Rows.Add(txtCodigoProducto.Text,//--PROD_CODIGO
                                   lblNombreProducto.Text,//--PROD_DESCRIPCION
                                   txtCantidad.Text//--CANTIDAD
                                   );

                ViewState["detalleSum"] = dtDetalle;
                grdSuministros.DataSource = dtDetalle;
                grdSuministros.DataBind();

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

             
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "E", "Exception : AGREGAR NUEVO DETALLE" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
                if (lblCodigoProductoAUX.Text != txtCodigoProducto.Text)
                {
                    for (int i = 0; i < grdSuministros.Rows.Count; i++)
                    {
                        if (((Label)grdSuministros.Rows[i].FindControl("lblCodigoSuministroGRDSUM")).Text == txtCodigoProducto.Text)
                        {
                            OKMessageBox1.ShowMessage("No se puede agregar el suministro debido a que ya se encuentra en le detalle.");
                            return;
                        }
                    }
                }

                int rowNum = Convert.ToInt32(lblNumeroGRID.Text);
                DataTable dtdetalle = (DataTable)ViewState["detalleSum"];

                dtdetalle.Rows[rowNum]["PROD_CODIGO"] = txtCodigoProducto.Text;
                dtdetalle.Rows[rowNum]["PROD_DESCRIPCION"] = lblNombreProducto.Text;
                dtdetalle.Rows[rowNum]["CANTIDAD"] = txtCantidad.Text;

                ViewState["detalleSum"] = dtdetalle;
                grdSuministros.DataSource = dtdetalle;
                grdSuministros.DataBind();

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

                

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "E", "Exception : ACTUALIZAR DETALLE" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void grdSuministros_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdSuministros.Rows.Count; i++)
                    grdSuministros.Rows[i].BackColor = System.Drawing.Color.White;


                lblNewDetalle.Text = "MODIFICA";

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdSuministros.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumeroGRID.Text = rowNum.ToString();

                lblCodigoProductoAUX.Text = ((Label)grdSuministros.Rows[rowNum].FindControl("lblCodigoSuministroGRDSUM")).Text;
                txtCodigoProducto.Text = ((Label)grdSuministros.Rows[rowNum].FindControl("lblCodigoSuministroGRDSUM")).Text;
                lblNombreProducto.Text = ((Label)grdSuministros.Rows[rowNum].FindControl("lblDescripcionSuministroGRDSUM")).Text;
                txtCantidad.Text = ((Label)grdSuministros.Rows[rowNum].FindControl("lblCantidadGRDSUM")).Text;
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

             
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "E", "Exception : SELECCIONAR REGISTRO" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
                DataTable dtDetalle = (DataTable)ViewState["detalleSum"];
                dtDetalle.Rows.RemoveAt(rowNum);
                ViewState["detalleSum"] = dtDetalle;
                grdSuministros.DataSource = dtDetalle;
                grdSuministros.DataBind();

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

            
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "E", "Exception : ELIMINAR REGISTRO" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("SumSolicitudSuministros.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sOutPutCodigoSolcitud, sMensajeError, sEtiqueta;

        if (lblCodigoUsuarioSolicitante.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No se puede guardar la solicitud debido a que no existe la información del Solicitante...");
            return;
        }

        string sValidafecha = (new clsValidacion().ValidaFecha("1", txtFecha.Text, "", out sMensajeError));
        if (sMensajeError.Length != 0)
        {
           
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA FECHAS", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA FECHAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        if (ddlPrioridad.SelectedValue.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe información de la prioridad de la solicitud...");
            return;
        }

        if (grdSuministros.Rows.Count == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que ingresar los suministros de la solicitud...");
            return;
        }

        if (ddlDestino.SelectedValue.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el código del destino...");
            return;
        }

        if(ddlDepartamentos.SelectedValue == "004" && ddlDestino.SelectedValue != "A")
        {
            if (ddlSubDestino.SelectedValue.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del Subdestino...");
                return;
            }
        }

        GuardarEliminarSolicitud("GRABAR", lblCodigoUsuarioSolicitante.Text, txtFecha.Text, txtObservaciones.Text, "P", 
                                 ddlPrioridad.SelectedValue, lblNumeroSolicitud.Text, ddlDepartamentos.SelectedValue, (DataTable)ViewState["detalleSum"], 
                                 ddlDestino.SelectedValue,ddlSubDestino.SelectedValue,out sOutPutCodigoSolcitud, 
                                 out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            lblNumeroSolicitud.Text = sOutPutCodigoSolcitud;
            RecueperarInformacion(lblNumeroSolicitud.Text, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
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
            OKMessageBox1.ShowMessage("La Solicitud se ha guardado exitosamente...");
        }
        else
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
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
        SINOMessageBox1.ShowMessage("¿Esta seguro de eliminar la solicitud?");
    }

    protected void btnBuscaNombreProducto_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        BuscarSuministros("COD", txtCodigoProducto.Text, "01/01/1900", "01/01/1900", out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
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

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        Iframe2.Attributes.Add("src", "PopupSumBuscaSolicitud.aspx");
        ModalPopupExtender2.OnOkScript = "NewExpanseOkayS()";
        ModalPopupExtender2.OnCancelScript = "CancelarS()";
        ModalPopupExtender2.Show();
    }

    protected void txtNumeroSolicitud_TextChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        lblNumeroSolicitud.Text = txtNumeroSolicitud.Text;

        RecueperarInformacion(lblNumeroSolicitud.Text, out sMensajeError, out sEtiqueta);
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

    protected void ddlDepartamentos_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        txtCodigoDepartamento.Text = ddlDepartamentos.SelectedValue;

        ListaDestinoSuministro(out sMensajeError, out sEtiqueta);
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

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblEtiquetaCodDescrip.Text = null;
        txtCodigoDescripcion.Text = null;
        txtCodigoDescripcion.Enabled = false;

        if (rblTipoBusqueda.SelectedValue == "DES")
        {
            lblEtiquetaCodDescrip.Text = "Descripción";
            txtCodigoDescripcion.Enabled = true;
        }

        if (rblTipoBusqueda.SelectedValue == "COD")
        {
            lblEtiquetaCodDescrip.Text = "Código";
            txtCodigoDescripcion.Enabled = true;
        }

        ModalPopupExtender3.Show();
    }

    protected void btnBuscaProductos_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        grdProductos.DataSource = null;
        grdProductos.DataBind();

        try
        {
            if (rblTipoBusqueda.SelectedValue == "DES")
            {
                if (txtCodigoDescripcion.Text.Length == 0)
                {
                    ModalPopupExtender3.Show();
                    lblMensajeBuscaProductos.Text = "Tiene que ingresar la descripción del suministro...";
                    return;
                }
            }

            if (rblTipoBusqueda.SelectedValue == "COD")
            {
                if (txtCodigoDescripcion.Text.Length == 0)
                {
                    ModalPopupExtender3.Show();
                    lblMensajeBuscaProductos.Text = "Tiene que ingresar el código del suministro...";
                    return;
                }
            }


            BuscaProductos(rblTipoBusqueda.SelectedValue, txtCodigoDescripcion.Text,ddlDepartamentos.SelectedValue,out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                ModalPopupExtender3.Show();
                lblMensajeBuscaProductos.Text = sEtiqueta + "<br>" + sMensajeError;
                return;
            }
            else
            {
                ModalPopupExtender3.Show();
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

            ModalPopupExtender3.Show();


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR SUMINISTROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR SUMINISTROS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnCargarProductos_Click(object sender, EventArgs e)
    {
        string sProductosAgregados = "";
        try
        {
            for (int i = 0; i < grdProductos.Rows.Count; i++)
            {
                if (((TextBox)grdProductos.Rows[i].FindControl("txtCantidadSolicitadaGRDSUM")).Text.Length != 0 && 
                    Convert.ToDecimal(((TextBox)grdProductos.Rows[i].FindControl("txtCantidadSolicitadaGRDSUM")).Text) > 0)
                {
                    DataTable dtDetalle = (DataTable)ViewState["detalleSum"];

                    DataRow[] resulta = dtDetalle.Select("PROD_CODIGO='" + ((Label)grdProductos.Rows[i].FindControl("lblCodigoSuministroGRDSUM")).Text + "'");

                    if (resulta.Count() == 0)
                    {
                        dtDetalle.Rows.Add(((Label)grdProductos.Rows[i].FindControl("lblCodigoSuministroGRDSUM")).Text,//--PROD_CODIGO
                                           ((Label)grdProductos.Rows[i].FindControl("lblDescripcionSuministroGRDSUM")).Text,//--PROD_DESCRIPCION
                                           ((TextBox)grdProductos.Rows[i].FindControl("txtCantidadSolicitadaGRDSUM")).Text//--CANTIDAD
                                           );

                        ViewState["detalleSum"] = dtDetalle;
                        grdSuministros.DataSource = dtDetalle;
                        grdSuministros.DataBind();
                    }
                    else
                    {
                        sProductosAgregados = sProductosAgregados + ((Label)grdProductos.Rows[i].FindControl("lblCodigoSuministroGRDSUM")).Text + " "
                                                                  + ((Label)grdProductos.Rows[i].FindControl("lblDescripcionSuministroGRDSUM")).Text + "<br>";
                    }
                }
            }

            if (sProductosAgregados.Length != 0)
            {
                OKMessageBox1.ShowMessage("Los siguientes productos no se cargaron debido a que ya se agrego anteriormente.<br>" +
                                          "" + sProductosAgregados);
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

            ModalPopupExtender3.Show();
            lblMensajeBuscaProductos.Text = "Exception : CARGAR SUMINISTROS<br>" +
                                            "Ha ocurrido un error al momento de cargar los suministros..." + "<br>" +
                                            "Mensaje de Error: " + ex.Message + "<br>" +
                                            "Número Línea: " + linea;

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR SUMINISTROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR SUMINISTROS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlDestino_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        txtCodigoDestino.Text = ddlDestino.SelectedValue;

        ListaSubDestinoSuministro(out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            return;
        }
    }

    protected void ddlSubDestino_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoSubDestino.Text = ddlSubDestino.SelectedValue;
    }
}