using CapaDatosExtremeMediator;
using CapaDatosExtremeMediator.Modelos.Generales;
using CapaDatosObjetos;
using CapaDatosPagoServicios;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Caja_CierreCajasServicios : System.Web.UI.Page
{
    
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
    const string CODIGO_OPCION = "CIERRE_CAJAS";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta, sSucursal;
            if (((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "ASIS_OPE" &&
                ((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "SUP_OPERA" &&
                ((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "DIR_OP")
            {
                OKMessageBox2.ShowMessage("Estimado usuario no tiene permisos para esta opción." + ((objUsario)Session["usuarios"]).SCodigoRol);
                return;
            }

            DataTable respuesta = institucionesAnulacion(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
            else
            {
                ddlInstitucionesAnulacion.DataSource = respuesta;
                ddlInstitucionesAnulacion.DataTextField = "Descripcion";
                ddlInstitucionesAnulacion.DataValueField = "Id";
                ddlInstitucionesAnulacion.DataBind();
            }

            DataTable respuestaCierre = institucionesCierre(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
            else
            {
                ddlInstitucionesCierre.DataSource = respuestaCierre;
                ddlInstitucionesCierre.DataTextField = "Descripcion";
                ddlInstitucionesCierre.DataValueField = "Id";
                ddlInstitucionesCierre.DataBind();
            }

            lblProcedimientoCierre.Text = "";
        }
    }

    private DataTable institucionesAnulacion(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sPVError, sError;

        DataTable dtcuentas = new DataTable();

        dtcuentas.Columns.Add("Id");
        dtcuentas.Columns.Add("Descripcion");

        try
        {
            DataSet ds = (new clsCierreAnulacionCajas((objGeneral)Session["servidor"])).EntidadesAnulacion(out sPVError, out sError);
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
                sEtiqueta = "MENSAJE BD : CREDENCIALES";
                sMensajeError = sPVError;
                return null;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: ConciliacionServicios.");

            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "INFORME AL SISTEMA";
            return null;
        }
    }

    private DataTable institucionesCierre(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sPVError, sError;

        DataTable dtcuentas = new DataTable();

        dtcuentas.Columns.Add("Id");
        dtcuentas.Columns.Add("Descripcion");

        try
        {
            DataSet ds = (new clsCierreAnulacionCajas((objGeneral)Session["servidor"])).EntidadesCierre(out sPVError, out sError);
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
                sEtiqueta = "MENSAJE BD : CREDENCIALES";
                sMensajeError = sPVError;
                return null;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: ConciliacionServicios.");

            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "INFORME AL SISTEMA";
            return null;
        }
    }

    private void ejecutarCierre(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sPVError, sError;

        DataTable dtcuentas = new DataTable();

        dtcuentas.Columns.Add("Id");
        dtcuentas.Columns.Add("Descripcion");

        try
        {
            DataSet ds = (new clsCierreAnulacionCajas((objGeneral)Session["servidor"])).cerrarCajaServicios(Convert.ToDateTime(txtFechaInicial.Text), lblProcedimientoCierre.Text, out sPVError, out sError);
            if (sError.Length == 0 && sPVError.Length == 0)
            {
                sEtiqueta = "EXITOSO";
                sMensajeError = "Cierre realizado con exito";
                //return null;
            }
            else
            {
                sEtiqueta = "MENSAJE BD : CREDENCIALES";
                sMensajeError = sPVError +" "+ sError;
               // return null;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: ConciliacionServicios.");

            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "INFORME AL SISTEMA";
           // return null;
        }
    }
    protected void ddlInstitucionesCierre_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sError="";
        lblProcedimientoCierre.Text = "";       

        DatosProductosCierre(ddlInstitucionesCierre.SelectedValue, out sError);
        if (sError.Length != 0)
        {
            OKMessageBox1.ShowMessage("Error al obtener productos " + "<br>" +
                          "Mensaje: " + sError + "<br>" +
                          "INFORMAR AL SISTEMA ", "ERROR");
            return;
        }
    }

    protected void ddlInstitucionesAnulacion_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sError = "", svalor="";
        lblProcedimientoCierre.Text = "";
        string fechacompleta = DateTime.Now.ToString("dd/MM/yyyy");

        ObtenerTotales(fechacompleta, ddlInstitucionesAnulacion.SelectedValue, out svalor);

        txtTotalAnulacion.Text = svalor;

        DatosProductosAnulacion(ddlInstitucionesAnulacion.SelectedValue, out sError);
        if (sError.Length != 0)
        {
            OKMessageBox1.ShowMessage("Error al obtener productos " + "<br>" +
                          "Mensaje: " + sError + "<br>" +
                          "INFORMAR AL SISTEMA ", "ERROR");
            return;
        }
    }

    private void ObtenerTotales(string fechacompleta, string sCodigoId, out string valor)
    {
        string sPVError;

        string sError = "", sTotal = "";
        valor="";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];            

            DataSet dt = (new clsCierreAnulacionCajas(objGen)).totalEntidad(sCodigoId, fechacompleta, out sTotal, out sPVError, out sError);
            if (sError.Length == 0)
            {
                valor = sTotal;
            }
            else
            {
                log.Error("Ha ocurrido un error al momento de seleccionar el tipo de busqueda. Mensaje de Error: " + sError + " Proyecto: Etapa.");
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], sCodigoId, this.GetType().Name, "0", "0", "ERROR : CARGAR TIPOS SERVICIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR TOTAL SERVICIO");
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
            int linea = frame.GetFileLineNumber();



            log.Error("Ha ocurrido un error al momento de seleccionar el tipo de busqueda. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Etapa.");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], sCodigoId, this.GetType().Name, "0", "0", "Exception : CARGAR TIPOS SERVICIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR TOTAL SERVICIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    private void DatosProductosCierre(string sCodigoId, out string sError)
    {
        string sPVError;

        sError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dt = (new clsConsultaPagoServicios(objGen)).CodigosMediator(sCodigoId, out sPVError, out sError);
            if (sError.Length == 0)
            {
                lblCodCierre.Text = dt.Tables[0].Rows[0]["CODIGO_CIERRE"].ToString();
                lblTipCodCierre.Text = dt.Tables[0].Rows[0]["TIPO_SERVICIO_CIERRE"].ToString();
                lblProcedimientoCierre.Text = dt.Tables[0].Rows[0]["PROCEDURE_CIERRE"].ToString();
            }
            else
            {
                log.Error("Ha ocurrido un error al momento de seleccionar el tipo de busqueda. Mensaje de Error: " + sError + " Proyecto: Etapa.");
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], sCodigoId, this.GetType().Name, "0", "0", "ERROR : CARGAR TIPOS SERVICIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR TIPOS SERVICIOS");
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
            int linea = frame.GetFileLineNumber();



            log.Error("Ha ocurrido un error al momento de seleccionar el tipo de busqueda. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Etapa.");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], sCodigoId, this.GetType().Name, "0", "0", "Exception : CARGAR TIPOS SERVICIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR TIPOS SERVICIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void DatosProductosAnulacion(string sCodigoId, out string sError)
    {
        string sPVError;

        sError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dt = (new clsConsultaPagoServicios(objGen)).CodigosMediator(sCodigoId, out sPVError, out sError);
            if (sError.Length == 0)
            {
                lblCodAnulacion.Text = dt.Tables[0].Rows[0]["CODIGO_ANULACION_CAJA"].ToString();
                lblTipCodAnulacion.Text = dt.Tables[0].Rows[0]["TIPO_SERVICIO_ANULACION_CAJA"].ToString();
                lblProcedimientoCierre.Text = "";
            }
            else
            {
                log.Error("Ha ocurrido un error al momento de seleccionar el tipo de busqueda. Mensaje de Error: " + sError + " Proyecto: Etapa.");
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], sCodigoId, this.GetType().Name, "0", "0", "ERROR : CARGAR TIPOS SERVICIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR TIPOS SERVICIOS");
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
            int linea = frame.GetFileLineNumber();



            log.Error("Ha ocurrido un error al momento de seleccionar el tipo de busqueda. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Etapa.");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], sCodigoId, this.GetType().Name, "0", "0", "Exception : CARGAR TIPOS SERVICIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR TIPOS SERVICIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        string MsgError, CodeError, secuenciasList = "";
        List<secuencias> RespuestaDatos = null;
        List<secuencias> secuenciaPagosList = new List<secuencias>();
        string maquinaIP = ConfigurationManager.AppSettings["canalVentanilla"];
        string fechacompleta = DateTime.Now.ToString("yyyy/MM/dd");

        try
        {
            string sMsgError = "", sMappedRespCode = "", sRetCode = "", sParametros = "";

            if (txtTotalAnulacion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No hay monto para la anulación, informar a sistemas", "Completar Datos");
                return;
            }

            secuenciaPagosList.Add(new secuencias()
            {
                secEntidad = txtTotalAnulacion.Text,
                secCREA = fechacompleta
            });

            SecuenciaPagos secuenciaPagos = new SecuenciaPagos();

            secuenciaPagos.secuencias = secuenciaPagosList;
            secuenciasList = encriptarJson(secuenciaPagos);
            // sParametros = parametrosLoja();

            RespuestaDatos = (new clsConsultas((objGeneral)Session["servidor"])).consultaEntidades<List<secuencias>>(maquinaIP, lblCodAnulacion.Text,
                                                                    lblTipCodAnulacion.Text, "", secuenciasList, "", ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                    out sMsgError, out sMappedRespCode, out sRetCode);

           
            if (sRetCode.Equals("0"))
            {

                OKMessageBox1.ShowMessage("Se realizo la anulación de la caja exitosamente", "CORRECTO");
            }
            else
            {
                log.Error("Ha ocurrido un error al momento de realizar la consulta. Mensaje de Error: " + sMsgError + " Proyecto: Loja");
                OKMessageBox1.ShowMessage(sMsgError, "INFORMACIÓN");

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CONSULTA", sMsgError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);


            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();



            log.Error("Ha ocurrido un error al momento de realizar la consulta. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Loja");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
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

    protected void btnCerrarCaja_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        ejecutarCierre(out sMensajeError, out sEtiqueta);

        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
        return;
        
    }

    protected void btnConsultarValor_Click(object sender, EventArgs e)
    {
        string svalor = "";        
        ObtenerTotales(txtFechaInicial.Text, ddlInstitucionesCierre.SelectedValue, out svalor);

        txtTotalCierre.Text = svalor;

    }

}