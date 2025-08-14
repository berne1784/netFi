using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDatosObjetos;
using CapaDeDatosNomina;
using CapaDeValidacion;

public partial class Nomina_ListaPermisos : System.Web.UI.Page
{
    
    string sCodigoOpcion = "NOM_LST_PERMISOS_EMPLE";
    string sSubCodigo = "NON_DOC_EMP";
    

    string sPV_Error, sError,sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "NOM_CONSULTA_PERMISOS";


    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            rblTipoBusqueda_SelectedIndexChanged(null, null);
        }
    }

    public void ListaTipoPermisos(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            string sValidaFechas = (new clsValidacion().ValidaFecha("2", TxtFechaInicial.Text, txtFechaFinal.Text, out sMensajeError));
            if (sMensajeError.Length != 0)
                return;

            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListaPermisosTodos(((objUsario)Session["usuarios"]).SCodigoEmp,TxtFechaInicial.Text,txtFechaFinal.Text,ddlDocumentos.SelectedValue,rblTipoBusqueda.SelectedValue, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdListaPermisos.DataSource = ds.Tables[0];
                    grdListaPermisos.DataBind();

                    lblNumeroRegistrosGRD.Text = "0";
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : PERMISOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : PERMISOS";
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

            sEtiqueta = "Exception : PERMISOS";
            sMensajeError = "Ha ocurrido un error al momento de listar los permisos." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlDocumentos.Enabled = false;
        ddlDocumentos.SelectedIndex = 0;
        pnlFechas.Enabled = false;
        TxtFechaInicial.Text = System.DateTime.Now.ToShortDateString();
        txtFechaFinal.Text = System.DateTime.Now.ToShortDateString();

        if (rblTipoBusqueda.SelectedValue == "F")
            pnlFechas.Enabled = true;

        if (rblTipoBusqueda.SelectedValue == "D")
            ddlDocumentos.Enabled = true;
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        ListaTipoPermisos(out sMensajeError, out sEtiqueta);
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

    protected void grdListaPermisos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "descargar")
        {
            try
            {
                string sActiva = "I";

                grdListaPermisos.Rows[int.Parse(lblNumeroRegistrosGRD.Text)].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                lblNumeroRegistrosGRD.Text = rowNum.ToString();

                string sNumeroSolicitud = ((Label)grdListaPermisos.Rows[rowNum].FindControl("lblCodigoSolicitudGRDLSTPERMI")).Text;
                string sCodigoEmpleado = ((Label)grdListaPermisos.Rows[rowNum].FindControl("lblCodigoEmpleadoGRDLSTPERMI")).Text;
                string sCodigoSocio = ((Label)grdListaPermisos.Rows[rowNum].FindControl("lblCodigoSocioGRDLSTPERMI")).Text;

                grdListaPermisos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                if (sCodigoEmpleado.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede subir los documentos debido a que no existe el código del empleado");
                    return;
                }

                if (sCodigoSocio.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede subir los documentos debido a que no existe el código del socio");
                    return;
                }

                if (sNumeroSolicitud.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede subir los documentos debido a que no existe el número de solicitud");
                    return;
                }

                IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + sCodigoSocio + "&NUMERO_OPERACION=" + sNumeroSolicitud + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + sCodigoEmpleado;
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

               

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VER DOCUMENTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VER DOCUMENTOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "mail")
        {
            try
            {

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

           
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ENVIAR EMAIL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ENVIAR EMAIL");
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