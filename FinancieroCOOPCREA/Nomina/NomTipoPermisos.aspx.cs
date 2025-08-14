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

public partial class Nomina_NomTipoPermisos : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "NOM_MANT_TIPO_PERMISOS";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            RecuperarDatosDetalleCompra(out sMensajeError, out sEtiqueta);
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

            lblNumRegGRD.Text = "0";
        }
    }

    public void RecuperarDatosDetalleCompra(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListaTipoPermisos("DES", "", out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdPermisos.DataSource = ds.Tables[0];
                    grdPermisos.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA PERMISOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA PERMISOS";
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

            sEtiqueta = "Exception : LISTA PERMISOS";
            sMensajeError = "Ha ocurrido un error al momento de listar los permisos..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    public void GuardarEliminar(string sAccion, string sNombrePermiso, string sAdjuntaDocumento, string sCodigoPermisoInput,
                               out string sCodigoPermisoOUT, out string sMensajeError, out string sEtiqueta)
    {
        sCodigoPermisoOUT = "";
        sEtiqueta = "";
        sMensajeError = "";
        lblNumRegGRD.Text = "0";
        try
        {
            if ((new clsNomina((objGeneral)Session["servidor"])).GuardarTipoPermisos(sAccion, sNombrePermiso, sAdjuntaDocumento, sCodigoPermisoInput,
                                                                 out sCodigoPermisoOUT, out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD :" + sAccion + " TRAMITE";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : " + sAccion + " TRAMITE";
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

            sEtiqueta = "Exception : " + sAccion + " TRAMITE";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información ..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        lblCodigo.Text = null;
        txtDescripcion.Text = null;
        rblAdjuntaDocumento.SelectedValue = "S";
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sCodigoPermisoOUT, sMensajeError, sEtiqueta;

        GuardarEliminar("GRABAR", txtDescripcion.Text, rblAdjuntaDocumento.SelectedValue, lblCodigo.Text, out sCodigoPermisoOUT,
                       out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            lblCodigo.Text = sCodigoPermisoOUT;
            OKMessageBox1.ShowMessage("La información se ha guardado exitosamente...");

            RecuperarDatosDetalleCompra(out sMensajeError, out sEtiqueta);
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

    protected void grdPermisos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                grdPermisos.Rows[int.Parse(lblNumRegGRD.Text)].BackColor = System.Drawing.Color.White;

                int sNumROW = int.Parse(e.CommandArgument.ToString());

                lblNumRegGRD.Text = sNumROW.ToString();

                lblCodigo.Text = ((Label)grdPermisos.Rows[sNumROW].FindControl("lblCodigoPermisoGRDPER")).Text;
                txtDescripcion.Text = ((Label)grdPermisos.Rows[sNumROW].FindControl("lblDescripcionPermisoGRDPER")).Text;
                rblAdjuntaDocumento.SelectedValue = ((Label)grdPermisos.Rows[sNumROW].FindControl("lblAdjuntaDocumentoGRDPER")).Text;

                grdPermisos.Rows[sNumROW].BackColor = System.Drawing.Color.Yellow;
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR");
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
            string sCodigoPermisoOUT, sMensajeError, sEtiqueta;
            try
            {
                int sRowNum = int.Parse(e.CommandArgument.ToString());

                GuardarEliminar("ELIMINAR", "", "", ((Label)grdPermisos.Rows[sRowNum].FindControl("lblCodigoPermisoGRDPER")).Text, out sCodigoPermisoOUT,
                       out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    lblCodigo.Text = sCodigoPermisoOUT;
                    OKMessageBox1.ShowMessage("La información se ha eliminado exitosamente...");

                    RecuperarDatosDetalleCompra(out sMensajeError, out sEtiqueta);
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

                    btnNuevo_Click(null, null);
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
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR ELMINAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR ELMINAR");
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