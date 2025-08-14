using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDatosObjetos;
using CapaDeDatosAdminContratosProv;
using CapaDeValidacion;

public partial class AdministracionContratosProv_BandejaContratosCancelacion : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ADN_CONTRA_BAN_ORDEN_PAGO";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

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
            DataSet ds = (new clsAdministracionProveedores((objGeneral)Session["servidor"])).BandejaContratosCancela(((objUsario)Session["usuarios"]).SCodigoEmp, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                grdContratosCancelados.DataSource = ds.Tables[0];
                grdContratosCancelados.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTA BANDEJA CONTRATOS POR CANCELAR";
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

            sEtiqueta = "Exception :  LISTA BANDEJA CONTRATOS POR CANCELAR";
            sMensajeError = "Ha ocurrido un error al momento de obtener los datos para la bandeja..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    protected void ddlEstadoGRDCONCAN_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblCodigoProveedor.Text = null;

            for (int i = 0; i < grdContratosCancelados.Rows.Count; i++)
            {
                if (((DropDownList)grdContratosCancelados.Rows[i].FindControl("ddlEstadoGRDCONCAN")).SelectedValue == "0")
                {
                    grdContratosCancelados.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
                    ((TextBox)grdContratosCancelados.Rows[i].FindControl("txtObservacionesGRDCONCAN")).Enabled = false;
                }
                else
                {
                    ((TextBox)grdContratosCancelados.Rows[i].FindControl("txtObservacionesGRDCONCAN")).Enabled = true;

                    if (((DropDownList)grdContratosCancelados.Rows[i].FindControl("ddlEstadoGRDCONCAN")).SelectedValue == "C")
                    {
                        lblCodigoProveedor.Text = ((Label)grdContratosCancelados.Rows[i].FindControl("lblCodigoProveedorSecGRDCONCAN")).Text;
                        grdContratosCancelados.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#F3F781");
                    }

                    if (((DropDownList)grdContratosCancelados.Rows[i].FindControl("ddlEstadoGRDCONCAN")).SelectedValue == "E")
                        grdContratosCancelados.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#F79F81");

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


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  SELECCIONAR ESTADOS BANDEJAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  SELECCIONAR ESTADOS BANDEJAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;

            DataTable dt = new DataTable("PAGOS_CONTTRATOS");


            dt.Columns.Add("Pv_estado_OP");
            dt.Columns.Add("Pn_CodigoContratoSecuencia");
            dt.Columns.Add("Pv_ProvCodigo");
            dt.Columns.Add("Pn_OrdenCuota");
            dt.Columns.Add("Pv_ObservacionesFinaliza");

            for (int i = 0; i < grdContratosCancelados.Rows.Count; i++)
            {
                if (((DropDownList)grdContratosCancelados.Rows[i].FindControl("ddlEstadoGRDCONCAN")).SelectedValue != "0")
                {
                    DataRow dw = dt.NewRow();

                    dw["Pv_estado_OP"] = ((DropDownList)grdContratosCancelados.Rows[i].FindControl("ddlEstadoGRDCONCAN")).SelectedValue;
                    dw["Pn_CodigoContratoSecuencia"] = ((Label)grdContratosCancelados.Rows[i].FindControl("lblCodigoContratoSecuenciaGRDCONCAN")).Text;
                    dw["Pv_ProvCodigo"] = ((Label)grdContratosCancelados.Rows[i].FindControl("lblCodigoProveedorSecGRDCONCAN")).Text;
                    dw["Pn_OrdenCuota"] = ((Label)grdContratosCancelados.Rows[i].FindControl("lblOrdenCuotaGRDCONCAN")).Text;
                    dw["Pv_ObservacionesFinaliza"] = ((TextBox)grdContratosCancelados.Rows[i].FindControl("txtObservacionesGRDCONCAN")).Text;

                    dt.Rows.Add(dw);
                }
            }

            if (dt.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado ningun pago para la cacelación o eliminación...");
                return;
            }

            if ((new clsAdministracionProveedores((objGeneral)Session["servidor"])).ActualizaPagoContrato(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, dt, out sPV_Error, out sError))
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR PAGOS CONTRATOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR PAGOS CONTRATO");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR PAGOS CONTRATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR PAGOS CONTRATO");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR CONTRATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR CONTRATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdContratosCancelados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ingreso_compras")
        {
            try
            {
                if (lblCodigoProveedor.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede realizar la compra porque no esta habilitado el registro...");
                    return;
                }
                int rowNum = int.Parse(e.CommandArgument.ToString());

                string sNumeroFactura = ".-.-.";
                string sCodigoProveedor = ((Label)grdContratosCancelados.Rows[rowNum].FindControl("lblCodigoProveedorSecGRDCONCAN")).Text;
                string sFechaFactura = System.DateTime.Now.ToString("dd/MM/yyy");
                string sTotalFactura = "";
                string sNumeroAutorizacion = "";

                IframeDOCUPDF.Attributes["src"] = "../Compras/Compras.aspx?Activar=2" + "&sNumeroFactura=" + sNumeroFactura +
                                                                             "&sCodigoProveedor=" + sCodigoProveedor +
                                                                             "&sFechaFactura=" + sFechaFactura +
                                                                             "&sTotalFactura=" + sTotalFactura +
                                                                             "&sNumeroAutorizacion=" + sNumeroAutorizacion;
                ModalPopupExtender_DOCUPDF.Show();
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
}