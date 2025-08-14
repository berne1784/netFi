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

public partial class AdministracionContratosProv_BandejaLider : System.Web.UI.Page
{
    string sPV_Error, sError;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            ListaBandejaContratosLider(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
        }
    }

    private void ListaBandejaContratosLider(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsAdministracionProveedores((objGeneral)Session["servidor"])).ListaContratosLider(out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                grdContratosLider.DataSource = ds.Tables[0];
                grdContratosLider.DataBind();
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
                            "Número Línea: " + linea;
        }
    }

    protected void grdContratosLider_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onclick", "myButton_onclick(" + e.Row.RowIndex + ")");
        }
    }

    protected void chkSelec_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            int i = int.Parse(txtNumeroRegistro.Text);

            ((TextBox)grdContratosLider.Rows[i].FindControl("txtObservacionesGRDCONLIDER")).Text = null;

            ((DropDownList)grdContratosLider.Rows[i].FindControl("ddlEstadosGRDCONLIDER")).SelectedIndex = 0;

            if (((CheckBox)grdContratosLider.Rows[i].FindControl("chkSelec")).Checked == true)
            {
                ((DropDownList)grdContratosLider.Rows[i].FindControl("ddlEstadosGRDCONLIDER")).Enabled = true;
                ((TextBox)grdContratosLider.Rows[i].FindControl("txtObservacionesGRDCONLIDER")).Enabled = true;
            }
            else
            {
                ((DropDownList)grdContratosLider.Rows[i].FindControl("ddlEstadosGRDCONLIDER")).Enabled = false;
                ((TextBox)grdContratosLider.Rows[i].FindControl("txtObservacionesGRDCONLIDER")).Enabled = false;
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de seleccionar el contrato..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea, "Exception :  SELECCIONAR CONTRATOS");
        }
    }

    protected void btnActualizar_Click(object sender, EventArgs e)
    {
        string sMensajeError = "", sEtiqueta = "";

        try
        {
            lblNUMRegContratosPend.Text = "0";

            DataTable dt = new DataTable("CONTRATOS");

            dt.Columns.Add("Pn_CodigoContratoSecuencia");
            dt.Columns.Add("Pv_Estado_Transito");
            dt.Columns.Add("Pv_Observaciones");

            for (int i = 0; i < grdContratosLider.Rows.Count; i++)
            {
                if (((CheckBox)grdContratosLider.Rows[i].FindControl("chkSelec")).Checked == true)
                {
                    if (((DropDownList)grdContratosLider.Rows[i].FindControl("ddlEstadosGRDCONLIDER")).SelectedValue != "-1")
                    {
                        if (((TextBox)grdContratosLider.Rows[i].FindControl("txtObservacionesGRDCONLIDER")).Text.Length == 0)
                        {
                            OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones del contrato Nro: " + ((Label)grdContratosLider.Rows[i].FindControl("lblCodigoContratoSecuenciaGRDCONLIDER")).Text);
                            return;
                        }

                        DataRow dw = dt.NewRow();

                        dw["Pn_CodigoContratoSecuencia"] = ((Label)grdContratosLider.Rows[i].FindControl("lblCodigoContratoSecuenciaGRDCONLIDER")).Text;
                        dw["Pv_Estado_Transito"] = ((DropDownList)grdContratosLider.Rows[i].FindControl("ddlEstadosGRDCONLIDER")).SelectedValue;
                        dw["Pv_Observaciones"] = ((TextBox)grdContratosLider.Rows[i].FindControl("txtObservacionesGRDCONLIDER")).Text;

                        dt.Rows.Add(dw);
                    }
                }
            }

            if ((new clsAdministracionProveedores((objGeneral)Session["servidor"])).ActualizaContratoLider(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, dt, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Los contratos se actualizaron exitosamente...");

                    ListaBandejaContratosLider(out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                        return;
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : ACTUALIZAR CONTRATOS");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : ACTUALIZAR CONTRATOS");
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de actualizar los contratos..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea, "Exception :  ACTUALIZAR CONTRATOS");
        }
    }
}