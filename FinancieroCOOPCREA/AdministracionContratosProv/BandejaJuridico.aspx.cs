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

public partial class AdministracionContratosProv_BandejaJuridico : System.Web.UI.Page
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

            lblNUMRegContratosPend.Text = "0";
            lblNUMRegContratosAprob.Text = "0";
        }
    }

    private void ListaBandejaContratos(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsAdministracionProveedores((objGeneral)Session["servidor"])).ListaContratosIngresado(out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                grdContratosPendientes.DataSource = ds.Tables[0];
                grdContratosPendientes.DataBind();

                grdContratosAprobados.DataSource = ds.Tables[1];
                grdContratosAprobados.DataBind();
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

    protected void grdContratosPendientes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                grdContratosPendientes.Rows[int.Parse(lblNUMRegContratosPend.Text)].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdContratosPendientes.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNUMRegContratosPend.Text = rowNum.ToString();

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "CONTRATOS", "NuevaPestana('" + ((Label)grdContratosPendientes.Rows[rowNum].FindControl("lblCodigoContratoSecuenciaGRDCONPEN")).Text + "');", true);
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

            for (int i = 0; i < grdContratosPendientes.Rows.Count; i++)
            {
                if (((DropDownList)grdContratosPendientes.Rows[i].FindControl("ddlEstadosGRDCONPEN")).SelectedValue != "-1")
                {
                    DataRow dw = dt.NewRow();

                    dw["Pn_CodigoContratoSecuencia"] = ((Label)grdContratosPendientes.Rows[i].FindControl("lblCodigoContratoSecuenciaGRDCONPEN")).Text;
                    dw["Pv_Estado_Transito"] = ((DropDownList)grdContratosPendientes.Rows[i].FindControl("ddlEstadosGRDCONPEN")).SelectedValue;

                    dt.Rows.Add(dw);
                }
            }

            if ((new clsAdministracionProveedores((objGeneral)Session["servidor"])).ActualizaContratoJur(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, dt, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Los contratos se actualizaron exitosamente...");

                    ListaBandejaContratos(out sMensajeError, out sEtiqueta);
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

    protected void grdContratosAprobados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                grdContratosAprobados.Rows[int.Parse(lblNUMRegContratosAprob.Text)].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdContratosAprobados.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNUMRegContratosAprob.Text = rowNum.ToString();

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "CONTRATOS", "NuevaPestana('" + ((Label)grdContratosAprobados.Rows[rowNum].FindControl("lblCodigoContratoSecuenciaGRDCONAPROB")).Text + "');", true);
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
    }
}