using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosCredito;
using System.Data;
using System.Diagnostics;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "D13_F_CRE_PAG_AUTO";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            optGeneral_CheckedChanged(null, null);
        }
    }

    protected void cmdBuscarSocio_Click(object sender, EventArgs e)
    {
        if (txtCodigoSocio.Text.Trim().Length == 0)
            return;
        try
        {
            DataSet dt = (new clsConsultas((objGeneral)Session["servidor"])).CargarDatosP_DATOS_CREDITOS(((objUsario)Session["usuarios"]).SCodigoEmp, txtCodigoSocio.Text, out sError);
            lblNombres.Text = dt.Tables[0].Rows[0]["NOMBRE_SOCIO"].ToString();
        }
        catch
        {
            lblNombres.Text = "No Existe El Socio";
        }
    }
    protected void optPorSocio_CheckedChanged(object sender, EventArgs e)
    {
        Panel11.Style.Add("display", "");
    }
    protected void optGeneral_CheckedChanged(object sender, EventArgs e)
    {
        txtCodigoSocio.Text = "";
        lblNombres.Text = "";
        Panel11.Style.Add("display", "none");
    }
    protected void cmdPagosAutomaticos_Click(object sender, EventArgs e)
    {
        try
        {
            string sCodigoSocio = "0";
            if (txtCodigoSocio.Text.Trim().Length > 0)
                sCodigoSocio = txtCodigoSocio.Text;
            string sMensajeError;

            if ((new clsConsultas((objGeneral)Session["servidor"])).CargarDatosP_PAGCREAUT(out sMensajeError, out sError))
            {
                if (sMensajeError.Trim().Length > 0)
                { 
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : PAGOS AUTOMATICOS", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : PAGOS AUTOMATICOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
                }
                else

                    OKMessageBox1.ShowMessage("Proceso Generado Exitosamente");
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : PAGOS AUTOMATICOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : PAGOS AUTOMATICOS");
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : PAGOS AUTOMATICOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : PAGOS AUTOMATICOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }
    protected void cmdDebitoCtas_Click(object sender, EventArgs e)
    {
        try
        {
            string sCodigoSocio = "0";
            if (txtCodigoSocio.Text.Trim().Length > 0)
                sCodigoSocio = txtCodigoSocio.Text;

            string sFecha = DateTime.Today.ToString(clsVariables.SFormatoFecha);
            string sMensajeError;

            if ((new clsConsultas((objGeneral)Session["servidor"])).CargarDatosP_GENERA_TRANSACCIONES_AUTO(((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                        sCodigoSocio, sFecha, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                        out sMensajeError, out sError))
            {
                if (sMensajeError.Trim().Length > 0)
                { 
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_DB : DÉBITOS AUTOMATICOS", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DEBITOS AUTOMATICOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                } 
                }
            else
                OKMessageBox1.ShowMessage("Proceso generado Exitosamente");
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DÉBITOS AUTOMATICOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DÉBITOS AUTOMATICOS");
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DÉBITOS AUTOMATICOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DÉBITOS AUTOMATICOS");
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