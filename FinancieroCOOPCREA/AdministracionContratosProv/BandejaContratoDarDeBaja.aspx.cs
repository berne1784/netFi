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

public partial class AdministracionContratosProv_BandejaContratoDarDeBaja : System.Web.UI.Page
{
    string sPV_Error, sError;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            TabContainer1.ActiveTabIndex = 0;

            ListaBandejaContratos(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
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

    protected void btnGuardaBajaContratos_Click(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;

            DataTable dt = new DataTable("BAJACONTRATOS");

            dt.Columns.Add("Pn_CodigoContratoSecuencia");
            dt.Columns.Add("Pv_ProvCodigo");
            dt.Columns.Add("Pv_EstadoContrato");
            dt.Columns.Add("Pv_Observaciones");

            for (int i = 0; i < grdContratosBaja.Rows.Count; i++)
            {
                if (((CheckBox)grdContratosBaja.Rows[i].FindControl("chkSeleccionaGRDCONBAJA")).Checked == true)
                {
                    DataRow dw = dt.NewRow();

                    dw["Pn_CodigoContratoSecuencia"] = ((Label)grdContratosBaja.Rows[i].FindControl("lblCodigoContratoSecuenciaGRDCONBAJA")).Text;
                    dw["Pv_ProvCodigo"] = ((Label)grdContratosBaja.Rows[i].FindControl("lblCodigoProveedorSecGRDCONBAJA")).Text;
                    dw["Pv_EstadoContrato"] = ((DropDownList)grdContratosBaja.Rows[i].FindControl("ddlEstadosGRDCONPEN")).SelectedValue;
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
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : GUARDAR BAJA CONTRATOS");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : GUARDAR BAJA CONTRATOS");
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento procesar la información..." + "<br>" +
                              "Mensaje de Error: " + ex.Message + "<br>" +
                              "Número Línea: " + linea, "Exception :  GUARDAR BAJA CONTRATOS");
        }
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
}