using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Diagnostics;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatosActivosFijos;
using CapaDeDatosSuministros;
using CapaDeValidacion;

public partial class ActivosFijos_ActAnulacionSoliActivosSuministros : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ACTFIJO_ELI_ACT_SUMI";

    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        if (!IsPostBack)
        {
            rblTipoBusqueda_SelectedIndexChanged(null, null);
            pnlProveedor.Visible = false;

            grdComprasAutorizadas.Visible = false;
            grdTramiteComprasSum.Visible = false;

            lblNumeroRegistroGRD.Text = "0";
            lblNumeroRegSumiGRD.Text = "0";
        }
    }

    private void ListaSolicitudActivos(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        
        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaComprasAutorizadas(rblTipoBusqueda.SelectedValue, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                txtNumeroTramitaComp.Text, TxtFechaInicial.Text, txtFechaFinal.Text, txtCodigoProveedor.Text,"30",
                                                                                out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdComprasAutorizadas.DataSource = ds.Tables[0];
                    grdComprasAutorizadas.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : BUSCAR ACTIVOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : BUSCAR ACTIVOS";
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

            

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR ACTIVOS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR ACTIVOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    public void BuscarTramitesCompras(string sTipoBusqueda, string sCodigoTramite, string sFechaInicial, string sFechaFinal,
                                  out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            lblNumeroRegistroGRD.Text = "0";
            lblNumeroRegSumiGRD.Text = "0";

            DataSet ds = (new clsSuministros((objGeneral)Session["servidor"])).ListaCompraSuministrosPendientes(sTipoBusqueda, sCodigoTramite, sFechaInicial, sFechaFinal, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdTramiteComprasSum.DataSource = ds.Tables[0];
                    grdTramiteComprasSum.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : BUSCA SUMINISTROS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : BUCAR SUMINISTROS";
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR SUMINISTROS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR SUMINISTROS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }


    private void EliminaActivosSuministros(string sCodigoTramiteCompra, string sCodigoProveedor, string sObservaciones, 
                                           string sActivoSuministros, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            if ((new clsActivosFijos((objGeneral)Session["servidor"])).EliminaSoliActivosSuministros(sCodigoTramiteCompra, sCodigoProveedor,
                                                                       sObservaciones, sActivoSuministros, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                       ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                       ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                       out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : ELIMINA";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : ELIMINA";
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

            

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;

        EliminaActivosSuministros(lblCodigoTramiteCompra.Text, lblCodigoProveedor.Text, lblObservaciones.Text, lblActivoSuministros.Text, 
                                  out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            if (rblActivosSuministros.SelectedValue == "A")
            {
                ListaSolicitudActivos(out sMensajeError, out sEtiqueta);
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
                BuscarTramitesCompras(rblTipoBusqueda.SelectedValue, txtNumeroTramitaComp.Text, TxtFechaInicial.Text, txtFechaFinal.Text, out sMensajeError, out sEtiqueta);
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

            OKMessageBox1.ShowMessage("La Solicitud se eliminó exitosamente...");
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

    private void DetalleActivos(string sCodigoTramiteCompra, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaDetalleActivosFijos(sCodigoTramiteCompra, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdDetalleActivos.DataSource = ds.Tables[0];
                    grdDetalleActivos.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DETALLE ACTIVOS FIJOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DETALLE ACTIVOS FIJOS";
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

          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: DETALLE ACTIVOS FIJOS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLE ACTIVOS FIJOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void DetalleSuministros(string sCodigoTramiteCompra, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsSuministros((objGeneral)Session["servidor"])).ListaDetalleSuministros(sCodigoTramiteCompra, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdSuministros.DataSource = ds.Tables[0];
                    grdSuministros.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DETALLE SUMINISTROS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DETALLE SUMINISTROS";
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLE SUMINISTROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLE SUMINISTROS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void rblActivosSuministros_SelectedIndexChanged(object sender, EventArgs e)
    {
        grdComprasAutorizadas.Visible = false;
        grdTramiteComprasSum.Visible = false;

        lblNumeroRegistroGRD.Text = "0";
        lblNumeroRegSumiGRD.Text = "0";
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        pnlProveedor.Enabled = false;
        txtNumeroTramitaComp.Enabled = false;
        pnlFechas.Enabled = false;

        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        txtCodigoProveedor.Text = null;
        lblProveedor.Text = null;
        lblProveedor.Text = null;
        txtNumeroTramitaComp.Text = null;

        if (rblTipoBusqueda.SelectedValue == "PROV")
            pnlProveedor.Enabled = true;

        if (rblTipoBusqueda.SelectedValue == "COD")
            txtNumeroTramitaComp.Enabled = true;

        if (rblTipoBusqueda.SelectedValue == "FEC")
            pnlFechas.Enabled = true;
    }

    protected void grdComprasAutorizadas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sMensajeError, sEtiqueta;

        if (e.CommandName == "eliminar_activos")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdComprasAutorizadas.Rows[int.Parse(lblNumeroRegistroGRD.Text)].BackColor = System.Drawing.Color.White;
                grdComprasAutorizadas.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumeroRegistroGRD.Text = rowNum.ToString();

                lblCodigoTramiteCompra.Text = ((Label)grdComprasAutorizadas.Rows[rowNum].FindControl("lblNumeroTramiteCompraGRDCOMPAUTO")).Text;
                lblCodigoProveedor.Text = ((Label)grdComprasAutorizadas.Rows[rowNum].FindControl("lblCodigoProveedorGRDCOMPAUTO")).Text;
                lblObservaciones.Text = ((TextBox)grdComprasAutorizadas.Rows[rowNum].FindControl("txtObservacionesGRDCOMPAUTO")).Text;

                if (lblCodigoTramiteCompra.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede eliminar debido a que no existe código de tramite de compra...");
                    return;
                }

                if (lblCodigoProveedor.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede eliminar debido a que no existe código del proveedor...");
                    return;
                }

                if (lblObservaciones.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones de la eliminación...");
                    return;
                }

                lblActivoSuministros.Text = "A";

                SINOMessageBox1.ShowMessage("¿Esta seguro de eliminar la solicitud de compra?");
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONA REGISTRO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONA REGISTRO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "DetalleActivos")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());

            DetalleActivos(((Label)grdComprasAutorizadas.Rows[rowNum].FindControl("lblNumeroTramiteCompraGRDCOMPAUTO")).Text, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
                ModalPopupExtender2.Show();
            else
                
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

    protected void grdTramiteComprasSum_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sMensajeError, sEtiqueta;

        if (e.CommandName == "eliminar_suministro")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdTramiteComprasSum.Rows[int.Parse(lblNumeroRegSumiGRD.Text)].BackColor = System.Drawing.Color.White;
                grdTramiteComprasSum.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumeroRegSumiGRD.Text = rowNum.ToString();

                lblCodigoTramiteCompra.Text = ((Label)grdTramiteComprasSum.Rows[rowNum].FindControl("lblCodigoTramiteGRDCOMSUM")).Text;
                lblCodigoProveedor.Text = ((Label)grdTramiteComprasSum.Rows[rowNum].FindControl("lblProvCodigoGRDCOMSUM")).Text;
                lblObservaciones.Text = ((TextBox)grdTramiteComprasSum.Rows[rowNum].FindControl("txtObservacionesGRDCOMSUM")).Text;

                if (lblCodigoTramiteCompra.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede eliminar debido a que no existe código de tramite de compra...");
                    return;
                }

                if (lblCodigoProveedor.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede eliminar debido a que no existe código del proveedor...");
                    return;
                }

                if (lblObservaciones.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones de la eliminación...");
                    return;
                }

                lblActivoSuministros.Text = "S";


                SINOMessageBox1.ShowMessage("¿Esta seguro de eliminar la solicitud de compra?");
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONA REGISTRO SUMINISTRO", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONA REGISTRO SUMINISTRO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "DetalleSuministros")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                DetalleSuministros(((Label)grdTramiteComprasSum.Rows[rowNum].FindControl("lblCodigoTramiteGRDCOMSUM")).Text, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                    ModalPopupExtender3.Show();
                else
                   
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
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLE SUMINISTROS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLE SUMINISTROS");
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

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        string sValidaFechas = (new clsValidacion().ValidaFecha("2", TxtFechaInicial.Text, txtFechaFinal.Text, out sMensajeError));
        if (sMensajeError.Length != 0)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "VALIDA FECHAS", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "VALIDA FECHAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        grdComprasAutorizadas.Visible = false;
        grdTramiteComprasSum.Visible = false;

        grdComprasAutorizadas.DataSource = "";
        grdComprasAutorizadas.DataBind();

        grdTramiteComprasSum.DataSource = "";
        grdTramiteComprasSum.DataBind();



        if (rblActivosSuministros.SelectedValue == "A")
        {
            grdComprasAutorizadas.Visible = true;
            ListaSolicitudActivos(out sMensajeError, out sEtiqueta);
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
            grdTramiteComprasSum.Visible = true;
            BuscarTramitesCompras(rblTipoBusqueda.SelectedValue, txtNumeroTramitaComp.Text, TxtFechaInicial.Text, txtFechaFinal.Text, out sMensajeError, out sEtiqueta);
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
    }

    protected void cmdBuscarProveedor_Click(object sender, EventArgs e)
    {
        
    }
}