using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosCompras;
using CapaDatosObjetos;
using System.Diagnostics;
using System.IO;
using ClosedXML.Excel;
using CapaDeValidacion;

public partial class Compras_ConsultaCajaChica : System.Web.UI.Page
{
    string sPv_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CAJACHICA";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI111ButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI222ButtonPressed);

        if (!IsPostBack)
        {
            TxtFechaInicial.Text = System.DateTime.Now.ToShortDateString();
            txtFechaFinal.Text = System.DateTime.Now.ToShortDateString();

            ddlEstado_SelectedIndexChanged(null, null);
        }
    }

    private void ListaTiposCajaChica(string sEstado,string sFechaInicial, string sFechaFinal, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            lblNumRegistroCC.Text = "0";

            DataSet ds = (new clsCompras((objGeneral)Session["servidor"])).DatosCajaChica(sEstado, sFechaInicial,sFechaFinal,out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length == 0)
                {
                    grdDatosCajaChica.DataSource = ds.Tables[0];
                    grdDatosCajaChica.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DATOS CAJA CHICA";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS CAJA CHICA";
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

            sEtiqueta = "Exception : DATOS CAJA CHICA";
            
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

    private void ListaDetalleCajaChica(string sNumeroCajaChica, string sCodigoCaja, string sCodigoSucursal, string sCodigoAgencia, string sCodigoEmpresa,string sEstadoCajaChica,out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        ds = null;

        lblNumRegDetCajaChica.Text = "0";
        try
        {
            ds = (new clsCompras((objGeneral)Session["servidor"])).DetalleCajaChica(sNumeroCajaChica, sCodigoCaja, sCodigoSucursal, sCodigoAgencia, sCodigoEmpresa, sEstadoCajaChica,out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : DETALLE CAJA CHICA";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DETALLE CAJA CHICA";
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

            sEtiqueta = "Exception : DETALLE CAJA CHICA";
            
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

    private void EliminaCajaChica(string sNumeroCajaChica, string sCosigoCajaChica, string sTipo, string sNumeroCompra, string sAsientoContable, string sPeriodo, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            if ((new clsCompras((objGeneral)Session["servidor"])).ElminaDetCajaChica(sNumeroCajaChica, sCosigoCajaChica, sTipo, sNumeroCompra,
                                                                                     sAsientoContable, sPeriodo, out sPv_Error, out sError))
            {
                if (sPv_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : ELIMINAR DETALLE DE CAJA CHICA";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : ELIMINAR DETALLE DE CAJA CHICA";
                sMensajeError = sPv_Error;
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

            sEtiqueta = "Exception : ELMINAR DETALLE CAJA CHICA";
      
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

    private void SumaDetalleCajaChica(out decimal sSumaCompras, out decimal sSumaComprobantes, out decimal sTotalRetenciones, out decimal sTotalAcredita, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        sSumaCompras = 0;
        sSumaComprobantes = 0;
        sTotalRetenciones = 0;
        sTotalAcredita = 0;

        try
        {
            for (int i = 0; i < grdDetCajaChica.Rows.Count; i++)
            {
                if (((Label)grdDetCajaChica.Rows[i].FindControl("lblTipoGRDDETCAJACHICA")).Text == "C")
                    sSumaCompras += Convert.ToDecimal(((Label)grdDetCajaChica.Rows[i].FindControl("lblValorContabilizarGRDDETCAJACHICA")).Text);
                else
                    sSumaComprobantes += Convert.ToDecimal(((Label)grdDetCajaChica.Rows[i].FindControl("lblValorContabilizarGRDDETCAJACHICA")).Text);


                sTotalRetenciones += Convert.ToDecimal(((Label)grdDetCajaChica.Rows[i].FindControl("lblRetencionesGRDDETCAJACHICA")).Text);
                sTotalAcredita += Convert.ToDecimal(((Label)grdDetCajaChica.Rows[i].FindControl("lblTotalGRDDETCAJACHICA")).Text);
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

            sEtiqueta = "Exception : SUMA DETALLE CAJA CHICA";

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

    void omb_SI111ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;

        DataSet ds = new DataSet();

        if (lblNumeroCajaChica.Text.Length == 0 || lblCodigoCajaChicaEli.Text.Length == 0 || lblTipoEli.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No se puede eliminar le detalle de la caja chica verificar los datos.");
            return;
        }

        if (lblPeriodoEli.Text.Length == 0)
            lblPeriodoEli.Text = "0";

        EliminaCajaChica(lblNumeroCajaChica.Text, lblCodigoCajaChicaEli.Text, lblTipoEli.Text, lblNumeroCompraEli.Text,
                         lblAsientoContableEli.Text, lblPeriodoEli.Text, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            OKMessageBox1.ShowMessage("El detalle de la Caja Chica se ha eliminado exitosamente.");

            ListaDetalleCajaChica(lblNumeroCajaChica.Text, lblCodigoCajaChica.Text, lblCodigoSucursal.Text, lblCodigoAgencia.Text, ((objUsario)Session["usuarios"]).SCodigoEmp,lblEstadoCaja.Text,out ds,
                                      out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                grdDetCajaChica.DataSource = ds.Tables[0];
                grdDetCajaChica.DataBind();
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

    void omb_SI222ButtonPressed(object sender, EventArgs args)
    {
        try
        {
            if (lblNumeroCajaChica.Text.Length == 0 || lblDescripcionCaja.Text.Length == 0 || lblTotalAcreditar.Text.Length == 0 ||
                lblCodigoCajaChica.Text.Length == 0 || lblCodigoSucursal.Text.Length == 0 || lblCodigoAgencia.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede realizar el cierre de la caja chica por que la información no esta completa.");
                return;
            }

            if ((new clsCompras((objGeneral)Session["servidor"])).CerrarCajaChica(lblNumeroCajaChica.Text, lblDescripcionCaja.Text, lblTotalAcreditar.Text,
                                                                  lblCodigoCajaChica.Text, lblCodigoSucursal.Text, lblCodigoAgencia.Text,((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                  ((objUsario)Session["usuarios"]).SCodigoUser, out sPv_Error, out sError))
            {
                if (sPv_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("El Cierre de la caja se ha realizado exitosamente.");
                }
                else
                {
                 
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CERRAR CAJA CHICA", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CERRAR CAJA CHICA");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CERRAR CAJA CHICA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CERRAR CAJA CHICA");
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CERRAR CAJA CHICA", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CERRAR CAJA CHICA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlEstado_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        txtCodigoEstado.Text = ddlEstado.SelectedValue;

        ListaTiposCajaChica(txtCodigoEstado.Text,TxtFechaInicial.Text,txtFechaFinal.Text, out sMensajeError, out sEtiqueta);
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

        grdDetCajaChica.DataSource = null;
        grdDetCajaChica.DataBind();
    }

    protected void grdDatosCajaChica_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                string sMensajeError, sEtiqueta;

                DataSet ds = new DataSet();

                decimal sSumaCompras = 0, sSumaComprobantes = 0, sTotalRetenciones = 0, sTotalAcredita = 0;

                grdDatosCajaChica.Rows[int.Parse(lblNumRegistroCC.Text)].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdDatosCajaChica.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumRegistroCC.Text = rowNum.ToString();

                lblNumeroCajaChica.Text = ((Label)grdDatosCajaChica.Rows[rowNum].FindControl("lblNumCajaChicaGRDDATCAJACHICA")).Text;

                lblDescripcionCaja.Text = ((Label)grdDatosCajaChica.Rows[rowNum].FindControl("lblDescripcionGRDDATCAJACHICA")).Text;
                lblCodigoSucursal.Text = ((Label)grdDatosCajaChica.Rows[rowNum].FindControl("lblCodigoSucursalGRDDATCAJACHICA")).Text;
                lblCodigoAgencia.Text = ((Label)grdDatosCajaChica.Rows[rowNum].FindControl("lblCodigoAgenciaGRDDATCAJACHICA")).Text;
                lblCodigoCajaChica.Text = ((Label)grdDatosCajaChica.Rows[rowNum].FindControl("lblCodigoCajaGRDDATCAJACHICA")).Text;
                lblEstadoCaja.Text = ((Label)grdDatosCajaChica.Rows[rowNum].FindControl("lblEstadoGRDDATCAJACHICA")).Text;

                ListaDetalleCajaChica(lblNumeroCajaChica.Text, lblCodigoCajaChica.Text, lblCodigoSucursal.Text, lblCodigoAgencia.Text, ((objUsario)Session["usuarios"]).SCodigoEmp,lblEstadoCaja.Text,out ds,
                                      out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    grdDetCajaChica.DataSource = ds.Tables[0];
                    grdDetCajaChica.DataBind();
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

                SumaDetalleCajaChica(out sSumaCompras, out sSumaComprobantes, out sTotalRetenciones, out sTotalAcredita, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    lblTotalContaCompras.Text = Convert.ToDecimal(sSumaCompras).ToString();
                    lblTotalContaComprob.Text = Convert.ToDecimal(sSumaComprobantes).ToString();

                    lblTotalRetenciones.Text = Convert.ToDecimal(sTotalRetenciones).ToString();
                    lblTotalAcreditar.Text = Convert.ToDecimal(sTotalAcredita).ToString();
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

              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR CAJA CHICA", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR CAJA CHICA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "cerrar")
        {
            try
            {
                grdDatosCajaChica.Rows[int.Parse(lblNumRegistroCC.Text)].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdDatosCajaChica.Rows[rowNum].BackColor = System.Drawing.Color.GreenYellow;

                lblNumRegistroCC.Text = rowNum.ToString();

                lblNumeroCajaChica.Text = ((Label)grdDatosCajaChica.Rows[rowNum].FindControl("lblNumCajaChicaGRDDATCAJACHICA")).Text;
                lblDescripcionCaja.Text = ((Label)grdDatosCajaChica.Rows[rowNum].FindControl("lblDescripcionGRDDATCAJACHICA")).Text;
                lblCodigoSucursal.Text = ((Label)grdDatosCajaChica.Rows[rowNum].FindControl("lblCodigoSucursalGRDDATCAJACHICA")).Text;
                lblCodigoAgencia.Text = ((Label)grdDatosCajaChica.Rows[rowNum].FindControl("lblCodigoAgenciaGRDDATCAJACHICA")).Text;
                lblCodigoCajaChica.Text = ((Label)grdDatosCajaChica.Rows[rowNum].FindControl("lblCodigoCajaGRDDATCAJACHICA")).Text;
                lblEstadoCaja.Text = ((Label)grdDatosCajaChica.Rows[rowNum].FindControl("lblEstadoGRDDATCAJACHICA")).Text;

                if (lblEstadoCaja.Text == "C" || lblEstadoCaja.Text == "E")
                {
                    OKMessageBox1.ShowMessage("No se puede ejecutar el cierre de caja...");
                    return;
                }

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "COMPROBANTESCC", "NuevaPestanaConprobantesCC('" + lblNumeroCajaChica.Text + "','" + lblCodigoCajaChica.Text + "','" + lblDescripcionCaja.Text + "','" + lblCodigoSucursal.Text + "','" + lblCodigoAgencia.Text + "','" + lblTotalAcreditar.Text + "');", true);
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

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR CAJA CHICA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR CAJA CHICA");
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

    protected void grdDetCajaChica_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            try
            {
                grdDetCajaChica.Rows[int.Parse(lblNumRegDetCajaChica.Text)].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdDetCajaChica.Rows[rowNum].BackColor = System.Drawing.Color.DarkRed;

                lblNumRegDetCajaChica.Text = rowNum.ToString();

                lblCodigoCajaChicaEli.Text = ((Label)grdDetCajaChica.Rows[rowNum].FindControl("lblCodigoCajaGRDDETCAJACHICA")).Text;
                lblTipoEli.Text = ((Label)grdDetCajaChica.Rows[rowNum].FindControl("lblTipoGRDDETCAJACHICA")).Text;
                lblNumeroCompraEli.Text = ((LinkButton)grdDetCajaChica.Rows[rowNum].FindControl("lnkBtnNumCompraGRDDETCAJACHICA")).Text;
                lblAsientoContableEli.Text = ((LinkButton)grdDetCajaChica.Rows[rowNum].FindControl("lnkBtnAsientoContaGRDDETCAJACHICA")).Text;
                lblPeriodoEli.Text = ((Label)grdDetCajaChica.Rows[rowNum].FindControl("lblPeriodGRDDETCAJACHICA")).Text;

                SINOMessageBox1.ShowMessage("¿Esta seguro de eliminar el detalle de la Caja Chica?");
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

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR CAJA CHICA ELIMINA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR CAJA CHICA ELIMINA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "contable")
        {
            try
            {
                string periodo, sCodigoSucursal;

                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string id = ((LinkButton)row.FindControl("lnkBtnAsientoContaGRDDETCAJACHICA")).Text;

                sCodigoSucursal = "0";
                periodo = ((Label)row.FindControl("lblPeriodGRDDETCAJACHICA")).Text;

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "COMPROBANTES", "NuevaPestanaContabilidad('" + id + "','" + sCodigoSucursal + "','" + periodo + "');", true);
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR COMPROBANTE CONTABLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR COMPROBANTE CONTABLE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "compra")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string idCompra = ((LinkButton)row.FindControl("lnkBtnNumCompraGRDDETCAJACHICA")).Text;

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "COMPRAS", "NuevaPestanaCompras('" + idCompra + "');", true);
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR COMPRA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR COMPRA");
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

    protected void btnActualizar_Click(object sender, EventArgs e)
    {
        Response.Redirect("ConsultaCajaChica.aspx");
    }

    protected void btnExcel_Click(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;

            DataSet ds = new DataSet();

            ListaDetalleCajaChica(lblNumeroCajaChica.Text, lblCodigoCajaChica.Text, lblCodigoSucursal.Text, lblCodigoAgencia.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, lblEstadoCaja.Text, out ds,
                                      out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            string ruta = @"C:\tempDetalleCajaChica";
            string sFile = "";

            Directory.CreateDirectory(ruta);

            var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Detalle de Caja Chica");

            int aux1 = 1;

            worksheet.Cell("A" + aux1).SetValue(lblDescripcionCaja.Text + " Número: " + lblNumeroCajaChica.Text).Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
            worksheet.Range("A" + aux1, "Q" + aux1).Merge();
            aux1++;

            worksheet.Cell("A" + aux1).InsertTable(ds.Tables[0].AsEnumerable());
            worksheet.Columns().AdjustToContents();
            workbook.SaveAs(@"" + ruta + "\\DetalleCajaChica.xlsx");
            sFile = @"" + ruta + "\\DetalleCajaChica.xlsx";

            Response.Redirect("~/printxls.aspx?archivo=" + ruta + "\\DetalleCajaChica.xlsx", false);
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ARCHIVO EXCEL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ARCHIVO EXCEL");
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