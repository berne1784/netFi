using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDeDatosAdminContratosProv;
using CapaDeDatosCompras;
using CapaDatosObjetos;
using CapaDeValidacion;

public partial class AdministracionContratosProv_BandejaContratos : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ADN_CONTRA_BANDEJA";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            TabContainer1.ActiveTabIndex = 0;

            ListaBandejaContratos(out sMensajeError, out sEtiqueta);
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

    private void ListaBandejaContratos(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsAdministracionProveedores((objGeneral)Session["servidor"])).BandejaContratos(out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                grdContratosPendientes.DataSource = ds.Tables[0];
                grdContratosPendientes.DataBind();

                grdContratosCancelados.DataSource = ds.Tables[1];
                grdContratosCancelados.DataBind();

                grdContratosBaja.DataSource = ds.Tables[0];
                grdContratosBaja.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTA BANDEJA CONTRATOS";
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

            sEtiqueta = "Exception :  LISTA BANDEJA CONTRATOS";
            sMensajeError = "Ha ocurrido un error al momento de obtener los datos para la bandeja..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void ListaPagosPendientesCancelados(string sCodigoContratoSecuencia, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsAdministracionProveedores((objGeneral)Session["servidor"])).BandejaContratosPagos(((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoContratoSecuencia, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                grdPagosPendientes.DataSource = ds.Tables[0];
                grdPagosPendientes.DataBind();

                grdPagosCancelados.DataSource = ds.Tables[1];
                grdPagosCancelados.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : PAGOS PENDIENTES CANCELADOS";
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

            sEtiqueta = "Exception :  PAGOS PENDIENTES CANCELADOS";
            sMensajeError = "Ha ocurrido un error al momento de obtener el detalle de los pagos..." + "<br>" +
                            "Mensaje de Error: " + ex + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    protected void grdContratosPendientes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                string sMensajeError, sEtiqueta;

                grdContratosPendientes.Rows[int.Parse(lblNUMRegContratosPend.Text)].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdContratosPendientes.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNUMRegContratosPend.Text = rowNum.ToString();

                lblCodigoSecuenciaContrato.Text = ((Label)grdContratosPendientes.Rows[rowNum].FindControl("lblCodigoContratoSecuenciaGRDCONPEN")).Text;
                lblCodigoProveedor.Text = ((Label)grdContratosPendientes.Rows[rowNum].FindControl("lblCodigoProveedorSecGRDCONPEN")).Text;

                lblMensaje.Text = null;
                ListaPagosPendientesCancelados(lblCodigoSecuenciaContrato.Text, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    ModalPopupExtender1.Show();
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  SELECCIONAR CONTRATOS PENDIENTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  SELECCIONAR CONTRATOS PENDIENTES");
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

    protected void btnGuardarPagoPend_Click(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;

            DataTable dt = new DataTable("PAGOS");

            if (lblCodigoProveedor.Text.Length == 0)
            {
                lblMensaje.Text = "No existe el código del proveedor...";
                ModalPopupExtender1.Show();
                return;
            }

            dt.Columns.Add("Pn_CodigoContratoSecuencia");
            dt.Columns.Add("Pn_OrdenCuota");
            dt.Columns.Add("Pn_ValorCuota");
            dt.Columns.Add("Pv_Observaciones");

            for (int i = 0; i < grdPagosPendientes.Rows.Count; i++)
            {
                if (((CheckBox)grdPagosPendientes.Rows[i].FindControl("chkSelecciona")).Checked == true)
                {
                    DataRow dw = dt.NewRow();

                    dw["Pn_CodigoContratoSecuencia"] = ((Label)grdPagosPendientes.Rows[i].FindControl("lblCodigoContratoGRDPAGPEN")).Text;
                    dw["Pn_OrdenCuota"] = ((Label)grdPagosPendientes.Rows[i].FindControl("lblOrdenCuotaGRDPAGPEN")).Text;
                    dw["Pn_ValorCuota"] = ((Label)grdPagosPendientes.Rows[i].FindControl("lblValorPagoGRDPAGPEN")).Text;
                    dw["Pv_Observaciones"] = ((TextBox)grdPagosPendientes.Rows[i].FindControl("txtObservacionesGRDPAGPEN")).Text;

                    dt.Rows.Add(dw);
                }
            }

            if (dt.Rows.Count == 0)
            {
                lblMensaje.Text = "No se ha seleccionado ningun pago pendiente...";
                ModalPopupExtender1.Show();
                return;
            }

            if ((new clsAdministracionProveedores((objGeneral)Session["servidor"])).GuardarPagoContrato("I", ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                    ((objUsario)Session["usuarios"]).SCodigoEmp, lblCodigoProveedor.Text,
                                                                                    dt, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    lblMensaje.Text = "La información se ha guardado exitosamente";
                    ListaPagosPendientesCancelados(lblCodigoSecuenciaContrato.Text, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        //lblMensaje.Text = sEtiqueta + "<br>" + sMensajeError;
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta + " " + sMensajeError, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + sEtiqueta + "<br>" + sMensajeError;

                            return;
                        }
                        else
                        {

                            lblMensaje.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                            return;
                        }
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR PAGOS PENDIENTES", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " MENSAJE_BD : GUARDAR PAGOS PENDIENTES " + sPV_Error;

                        return;
                    }
                    else
                    {

                        lblMensaje.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                        return;
                    }
                }
            }
            else
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR PAGOS PENDIENTES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " ERROR : GUARDAR PAGOS PENDIENTES " + sError;

                    return;
                }
                else
                {

                    lblMensaje.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                    return;
                }
            }

            ModalPopupExtender1.Show();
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

            /*lblMensaje.Text = "Exception :  GUARDAR PAGOS PENDIENTES" + "<br>" +
                              "Ha ocurrido un error al momento de guardar los pagos pendientes..." + "<br>" +
                              "Mensaje de Error: " + ex.Message + "<br>" +
                              "Número Línea: " + linea + "<br>" +
                              "Nombre del Archivo: " + fileName;*/
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR PAGOS PENDIENTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : GUARDAR PAGOS PENDIENTES "+ex.Message;

                return;
            }
            else
            {

                lblMensaje.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }

    protected void chkSelecciona_CheckedChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < grdPagosPendientes.Rows.Count; i++)
        {
            if (((CheckBox)grdPagosPendientes.Rows[i].FindControl("chkSelecciona")).Checked == true)
            {
                grdPagosPendientes.Rows[i].BackColor = System.Drawing.Color.Yellow;
                ((TextBox)grdPagosPendientes.Rows[i].FindControl("txtObservacionesGRDPAGPEN")).Enabled = true;
            }
            else
            {
                grdPagosPendientes.Rows[i].BackColor = System.Drawing.Color.White;
                ((TextBox)grdPagosPendientes.Rows[i].FindControl("txtObservacionesGRDPAGPEN")).Text = null;
                ((TextBox)grdPagosPendientes.Rows[i].FindControl("txtObservacionesGRDPAGPEN")).Enabled = false;
            }
        }

        ModalPopupExtender1.Show();
    }

    protected void chkSeleccionaGRDCONBAJA_CheckedChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < grdContratosBaja.Rows.Count; i++)
        {
            if (((CheckBox)grdContratosBaja.Rows[i].FindControl("chkSeleccionaGRDCONBAJA")).Checked == true)
            {
                grdContratosBaja.Rows[i].BackColor = System.Drawing.Color.Yellow;
                ((TextBox)grdContratosBaja.Rows[i].FindControl("txtObservacionesGRDCONBAJA")).Enabled = true;
            }
            else
            {
                grdContratosBaja.Rows[i].BackColor = System.Drawing.Color.White;
                ((TextBox)grdContratosBaja.Rows[i].FindControl("txtObservacionesGRDCONBAJA")).Text = null;
                ((TextBox)grdContratosBaja.Rows[i].FindControl("txtObservacionesGRDCONBAJA")).Enabled = false;
            }
        }
    }

    protected void btnGuardaBajaContratos_Click(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;

            DataTable dt = new DataTable("BAJACONTRATOS");

            dt.Columns.Add("Pn_CodigoContratoSecuencia");
            dt.Columns.Add("Pv_ProvCodigo");
            dt.Columns.Add("Pv_Observaciones");

            for (int i = 0; i < grdContratosBaja.Rows.Count; i++)
            {
                if (((CheckBox)grdContratosBaja.Rows[i].FindControl("chkSeleccionaGRDCONBAJA")).Checked == true)
                {
                    DataRow dw = dt.NewRow();

                    dw["Pn_CodigoContratoSecuencia"] = ((Label)grdContratosBaja.Rows[i].FindControl("lblCodigoContratoSecuenciaGRDCONBAJA")).Text;
                    dw["Pv_ProvCodigo"] = ((Label)grdContratosBaja.Rows[i].FindControl("lblCodigoProveedorSecGRDCONBAJA")).Text;
                    dw["Pv_Observaciones"] = ((TextBox)grdContratosBaja.Rows[i].FindControl("txtObservacionesGRDCONBAJA")).Text;

                    dt.Rows.Add(dw);
                }
            }

            if (dt.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado ningun contrato...");
                return;
            }

            if ((new clsAdministracionProveedores((objGeneral)Session["servidor"])).BajaDeContrato(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                    ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                    dt, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La información se ha guardado exitosamente");
                    ListaBandejaContratos(out sMensajeError, out sEtiqueta);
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR BAJA CONTRATOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR BAJA CONTRATOS");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR BAJA CONTRATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR BAJA CONTRATOS");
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

            /*lblMensaje.Text = "Exception :  GUARDAR BAJA CONTRATOS" + "<br>" +
                              "Ha ocurrido un error al momento procesar la información..." + "<br>" +
                              "Mensaje de Error: " + ex.Message + "<br>" +
                              "Número Línea: " + linea + "<br>" +
                              "Nombre del Archivo: " + fileName;*/
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR BAJA CONTRATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " Exception : GUARDAR BAJA CONTRATOS "+ex.Message;

                return;
            }
            else
            {

                lblMensaje.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }
}