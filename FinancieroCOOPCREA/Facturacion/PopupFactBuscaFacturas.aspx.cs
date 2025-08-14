using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosFacturacion;
using CapaDatosObjetos;
using CapaDeValidacion;

public partial class Facturacion_PopupFactBuscaFacturas : System.Web.UI.Page
{
    string sError, sPV_Error, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "PopupFactBuscaFacturas";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            lblNumRegGRD.Text = "0";
            rblTipoBusqueda_SelectedIndexChanged(null, null);
        }
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        divNombreID.Visible = false;
        divFechas.Visible = false;
        divNroFactura.Visible = false;

        txtFiltro.Text = "";
        txtEstablecimiento.Text = "";
        txtPuntoEmision.Text = "";
        txtSecuencial.Text = "";

        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        if (rblTipoBusqueda.SelectedValue == "NOM" || rblTipoBusqueda.SelectedValue == "ID")
            divNombreID.Visible = true;

        if (rblTipoBusqueda.SelectedValue == "FE")
            divFechas.Visible = true;

        if (rblTipoBusqueda.SelectedValue == "NF")
            divNroFactura.Visible = true;
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet ds = (new clsNotaCredito((objGeneral)Session["servidor"]))._listaFacturas(rblTipoBusqueda.SelectedValue,txtFiltro.Text,TxtFechaInicial.Text,
                                                                                txtFechaFinal.Text,"",txtEstablecimiento.Text,txtPuntoEmision.Text,txtSecuencial.Text,
                                                                                out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdFacturas.DataSource = ds.Tables[0];
                    grdFacturas.DataBind();
                }
                else
                {
                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSCA FACTURAS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSCA FACTURAS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCA FACTURAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCA FACTURAS");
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
        
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCA FACTURAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCA FACTURAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdFacturas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdFacturas.Rows[int.Parse(lblNumRegGRD.Text)].BackColor = System.Drawing.Color.White;

                grdFacturas.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumRegGRD.Text = rowNum.ToString();

                string sParametros = ((Label)grdFacturas.Rows[rowNum].FindControl("lblNumeroFacturaGRDFACT")).Text + "-" + ((Label)grdFacturas.Rows[rowNum].FindControl("lblDocumentoGRDFACT")).Text;

                ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + sParametros + "');</script>", false);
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
    }

    protected void txtEstablecimiento_TextChanged(object sender, EventArgs e)
    {
        txtEstablecimiento.Text = txtEstablecimiento.Text.PadLeft(3, '0');
    }

    protected void txtPuntoEmision_TextChanged(object sender, EventArgs e)
    {
        txtPuntoEmision.Text = txtPuntoEmision.Text.PadLeft(3, '0');
    }

    protected void txtSecuencial_TextChanged(object sender, EventArgs e)
    {
        txtSecuencial.Text = txtSecuencial.Text.PadLeft(9, '0');
    }
}