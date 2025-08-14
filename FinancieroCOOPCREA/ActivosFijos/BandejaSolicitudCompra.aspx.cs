using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosActivosFijos;
using CapaDeValidacion;

public partial class ActivosFijos_BandejaSolicitudCompra : System.Web.UI.Page
{
    string sPv_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "BandejaSolicitudCompra";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            TxtFechaInicial.Text = System.DateTime.Now.ToShortDateString();
            txtFechaFinal.Text = System.DateTime.Now.ToShortDateString();

            Sucursales(out sMensajeError, out sEtiqueta);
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

            rblTipoBusqueda_SelectedIndexChanged(null, null);
        }
    }

    public void Sucursales(out string sMensajeError, out string sEtiqueta)
    {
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
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR SUCURSALES";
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR SUCURSALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA SUCURSALES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void RecuperarDatos(string sSucursal, string sTipoBusqueda, string sFechaIncial, string sFechaFinal, out DataSet ds,out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        ds = null;

        try
        {
            ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ConsultaBandeja(((objUsario)Session["usuarios"]).SCodigoEmp,sSucursal, ((objUsario)Session["usuarios"]).SCodigoUser, sTipoBusqueda, "", "0", sFechaIncial, sFechaFinal, out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length != 0)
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

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlSucursales.Enabled = false;
        ddlSucursales.SelectedIndex = 0;

        if(rblTipoBusqueda.SelectedValue=="S")
            ddlSucursales.Enabled = true;
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds;

        try
        {
            RecuperarDatos(ddlSucursales.SelectedValue,rblTipoBusqueda.SelectedValue, TxtFechaInicial.Text, txtFechaFinal.Text, out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                grdListaSolicitudCompra.DataSource = ds.Tables[0];
                grdListaSolicitudCompra.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS BANDEJA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS BANDEJA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdListaSolicitudCompra_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "detalle")
        {
            int RowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigoDocumento = ((Label)grdListaSolicitudCompra.Rows[RowNum].FindControl("lblTipoDocumentoGRDSOLICOM")).Text;
            string sNumeroSolicitud = ((Label)grdListaSolicitudCompra.Rows[RowNum].FindControl("lblNumeroSolicitudGRDSOLICOM")).Text;

            IframeDET.Attributes["src"] = "PopupDetalleSolicitudCompra.aspx?sCodigoDocumento=" + sCodigoDocumento + "&sNumeroSolicitud=" + sNumeroSolicitud;
            ModalPopupExtenderDET.Show();
        }
    }
}