using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDatosObjetos;
using CapaDeDatosCompras;
using CapaDeValidacion;

public partial class Compras_PopupCajaChica : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "PopupCajaChica";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;
            ListaTiposCajaChica(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            lblNumeroCompra.Text = Request.QueryString["sNumeroCompra"].ToString();
            lblTotalCompras.Text = Request.QueryString["sTotalCompra"].ToString();
            lblTipo.Text = Request.QueryString["sTipo"].ToString();
            lblAsientoContable.Text = Request.QueryString["sAsientoContable"].ToString();
            lblPeriodoContable.Text = Request.QueryString["sPeriodoContable"].ToString();
        }
    }

    private void ListaTiposCajaChica(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            string sPv_Error;

            DataSet ds = (new clsCompras((objGeneral)Session["servidor"])).ConsultaCajaChica(out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length == 0)
                {
                    grdCajaChica.DataSource = ds.Tables[0];
                    grdCajaChica.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA TIPOS CAJA CHICA";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA TIPOS CAJA CHICA";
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

            sEtiqueta = "Exception : LISTA TIPOS CAJA CHICA";
           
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

    protected void grdCajaChica_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdCajaChica.Rows.Count; i++)
                    grdCajaChica.Rows[i].BackColor = System.Drawing.Color.White;


                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdCajaChica.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodigoSucursal.Text = ((Label)grdCajaChica.Rows[rowNum].FindControl("lblCodigoSucursalGRDCAJACHICA")).Text;
                lblCodigoAgencia.Text = ((Label)grdCajaChica.Rows[rowNum].FindControl("lblCodigoAgenciaGRDCAJACHICA")).Text;
                lblCodigoCajaChica.Text = ((Label)grdCajaChica.Rows[rowNum].FindControl("lblCodigoCajaGRDCAJACHICA")).Text;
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

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR TIPOS CAJA CHICA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR TIPOS CAJA CHICA");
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

    protected void btnAsignar_Click(object sender, EventArgs e)
    {
        string sPV_Error;
        try
        {
            if (lblNumeroCompra.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede guardar la asignación por que no existe el número de compra.");
                return;
            }

            if (lblCodigoSucursal.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código de la Sucursal.");
                return;
            }

            if (lblCodigoAgencia.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código de la Agencia.");
                return;
            }

            if (lblCodigoCajaChica.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código de la Caja Chica.");
                return;
            }

            if (lblAsientoContable.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el asiento contable.");
                return;
            }

            if (lblPeriodoContable.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el periodo contable.");
                return;
            }

            if ((new clsCompras((objGeneral)Session["servidor"])).GuardarAsignacionCompras(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, lblCodigoSucursal.Text, lblCodigoAgencia.Text,
                                                                                           lblCodigoCajaChica.Text, lblNumeroCompra.Text, lblTotalCompras.Text,
                                                                                           txtObservaciones.Text, "A",lblTipo.Text,lblAsientoContable.Text,lblPeriodoContable.Text, 
                                                                                           out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La Asignación se ha realizado Exitosamente.");
                }
                else
                {
                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR ASIGNACIÓN COMPRAS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR ASIGNACIÓN COMPRAS");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR ASIGNACIÓN COMPRAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR ASIGNACIÓN COMPRAS");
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

         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA TIPOS CAJA CHICA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA TIPOS CAJA CHICA");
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