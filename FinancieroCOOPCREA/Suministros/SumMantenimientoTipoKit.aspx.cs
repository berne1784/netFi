using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Data;
using System.Web.UI.WebControls;
using CapaDeDatosSuministros;
using CapaDatosObjetos;
using System.Diagnostics;
using CapaDeValidacion;

public partial class Suministros_SumMantenimientoTipoKit : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "SumMantenimientoTipoKit";

    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("SumMantenimientoTipoKit.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        string sOUTProdCodigo = "";

        try
        {
            if (txtDescripcion.Text.Length == 0 || ddlEstado.SelectedValue.Length == 0 || txtOrden.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que completar la información.");
                return;
            }

            if ((new clsKits((objGeneral)Session["servidor"])).GuardarTipoKits("GRABAR",lblCodigo.Text,((objUsario)Session["usuarios"]).SCodigoUser,txtDescripcion.Text,
                                                               ddlEstado.SelectedValue,txtOrden.Text,out sOUTProdCodigo,out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    lblCodigo.Text = sOUTProdCodigo;
                    OKMessageBox1.ShowMessage("La información se guardó exitosamente.");

                    Buscar("COD", lblCodigo.Text, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE_BD : GUARDAR TIPO KITS");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : GUARDAR TIPO KITS");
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR TIPO KITS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR TIPO KITS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void Buscar(string sTipoBusqueda, string sDescripcionCodigo, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sCodigoTipoKit = "", sDescripcion = "";

        try
        {
            if (sTipoBusqueda == "COD")
                sCodigoTipoKit = sDescripcionCodigo;

            if (sTipoBusqueda == "DES")
                sDescripcion = sDescripcionCodigo;


            DataSet ds = (new clsKits((objGeneral)Session["servidor"])).BuscaTipoKits(sTipoBusqueda, sCodigoTipoKit.Length == 0 ? "0" : sCodigoTipoKit, sDescripcion, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdTipoKit.DataSource = ds.Tables[0];
                    grdTipoKit.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : BUSCAR";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : BUSCAR";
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

            sEtiqueta = "Exception : BUSCAR";
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
        string sMensajeError, sEtiqueta;

        Buscar(rblTipoBusqueda.SelectedValue, txtDescripcionCodigo.Text, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta,sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
    
    protected void grdTipoKit_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdTipoKit.Rows.Count; i++)
                    grdTipoKit.Rows[i].BackColor = System.Drawing.Color.White;


                int sNUMREG = int.Parse(e.CommandArgument.ToString());

                lblCodigo.Text = ((Label)grdTipoKit.Rows[sNUMREG].FindControl("lblCodigoGRD")).Text;
                txtDescripcion.Text = ((Label)grdTipoKit.Rows[sNUMREG].FindControl("lblDescripcionGRD")).Text;
                ddlEstado.SelectedValue = ((Label)grdTipoKit.Rows[sNUMREG].FindControl("lblEstadoGRD")).Text;
                txtOrden.Text = ((Label)grdTipoKit.Rows[sNUMREG].FindControl("lblOrdenGRD")).Text;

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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
            string sOUTProdCodigo = "";

            int sNUMREG = int.Parse(e.CommandArgument.ToString());

            try
            {
                if ((new clsKits((objGeneral)Session["servidor"])).GuardarTipoKits("ELIMINAR", ((Label)grdTipoKit.Rows[sNUMREG].FindControl("lblCodigoGRD")).Text, 
                                                                  ((objUsario)Session["usuarios"]).SCodigoUser, "",
                                                                   "", "0", out sOUTProdCodigo, out sPV_Error, out sError))
                {
                    if (sPV_Error.Length == 0)
                    {
                        lblCodigo.Text = sOUTProdCodigo;
                        OKMessageBox1.ShowMessage("El registro se eliminó exitosamente.");

                        string sMensajeError, sEtiqueta;

                        Buscar("TD", "", out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length != 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                        }
                    }
                    else
                    {
                        
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELIMINAR TIPO KITS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELIMINAR TIPO KITS");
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
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINAR TIPO KITS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINAR TIPO KITS");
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR TIPO KITS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR TIPO KITS");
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