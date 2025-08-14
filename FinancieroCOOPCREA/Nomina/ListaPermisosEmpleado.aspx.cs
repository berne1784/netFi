using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Diagnostics;
using System.Data;
using CapaDeDatosNomina;
using CapaDatosObjetos;
using CapaDeValidacion;

public partial class Nomina_ListaPermisosEmpleado : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    string sCodigoOpcion = "NOM_LST_PERMISOS_EMPLE";
    string sSubCodigo = "NON_DOC_EMP";
    const string CODIGO_OPCION = "NOM_LST_PERMISOS_EMPLE";

    string sPV_Error, sError;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sCodigoEmpleado, sNombreEmpleado, sCodigoCargo, sCodigoSocio, sMensajeError, sEtiqueta;

            DatosEmpleadoSocio(out sCodigoEmpleado, out sNombreEmpleado, out sCodigoCargo, out sCodigoSocio,out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                lblCodigoEmpleado.Text = sCodigoEmpleado;
                lblNombreEmpleado.Text = sNombreEmpleado;
                lblCodigoSocio.Text = sCodigoSocio;

                ListaTipoPermisos(sCodigoEmpleado, out sMensajeError, out sEtiqueta);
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
                if (sEtiqueta == "MENSAJE")
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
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

            lblNumeroRegistrosGRD.Text = "0";
        }
    }

    private void DatosEmpleadoSocio(out string sCodigoEmpleado, out string sNombreEmpleado, out string sCodigoCargo,out string sCodigoSocio, out string sMensajerror, out string sEtiqueta)
    {
        string sPV_Error, sError = "";
        sCodigoEmpleado = "";
        sNombreEmpleado = "";
        sCodigoCargo = "";
        sCodigoSocio = "";
        sEtiqueta = "";
        sMensajerror = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet ds = (new clsNomina(objGen)).DatosEmpleado(((objUsario)Session["usuarios"]).SCodigoUser, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        sCodigoEmpleado = ds.Tables[0].Rows[0]["codigo_empleado"].ToString();
                        sNombreEmpleado = ds.Tables[0].Rows[0]["nombre_empleado"].ToString();
                        sCodigoCargo = ds.Tables[0].Rows[0]["codigo_cargo"].ToString();
                        sCodigoSocio = ds.Tables[0].Rows[0]["codigo_socio"].ToString();
                    }
                    else
                    {
                        sEtiqueta = "MENSAJE";
                        sMensajerror = "No se ha encontrado ningun registro.<br>" +
                                       "Esto se debe a que no se encuntra registrado como empleado o su información no coincide con su perfil de usuario.<br>" +
                                       "Por favor realizar su ingreso como empleado o actualizar su información de usuario.";
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DATOS EMPLEADO";
                    sMensajerror = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS EMPLEADO";
                sMensajerror = sError;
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

            sEtiqueta = "Exception : DATOS EMPLEADO";
            sMensajerror = "Ha ocurrido un error al momento de obtener los datos del empleado..." + "<br>" +
                           "Mensaje de Error: " + ex.Message + "<br>" +
                           "Número Línea: " + linea;
        }
    }

    public void ListaTipoPermisos(string sCodigoEmpleado, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListaPermisosEmpleados(((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoEmpleado, out sPV_Error, out sError);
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

    protected void grdListaPermisos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "digitalizacion")
        {
            try
            {
                string sActiva = "A";

                grdListaPermisos.Rows[int.Parse(lblNumeroRegistrosGRD.Text)].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                lblNumeroRegistrosGRD.Text = rowNum.ToString();

                string sNumeroSolicitud = ((Label)grdListaPermisos.Rows[rowNum].FindControl("lblNumeroSolicitudGRDLSTPERMI")).Text;

                grdListaPermisos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                if (lblCodigoEmpleado.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede subir los documentos debido a que no existe el código del empleado");
                    return;
                }

                if (lblCodigoSocio.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede subir los documentos debido a que no existe el código del socio");
                    return;
                }

                if (sNumeroSolicitud.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede subir los documentos debido a que no existe el número de solicitud");
                    return;
                }

                IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + lblCodigoSocio.Text + "&NUMERO_OPERACION=" + sNumeroSolicitud + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + lblCodigoEmpleado.Text;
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

           
           
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SUBIR DOCUMENTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SUBIR DOCUMENTOS");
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