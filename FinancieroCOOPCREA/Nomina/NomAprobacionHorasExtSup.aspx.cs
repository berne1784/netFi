using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosNomina;
using CapaDeValidacion;

public partial class Nomina_NomAprobacionHorasExtSup : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "NOM_AP_HOR_EXT_SUP";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            listaLideres(out sMensajeError, out sEtiqueta);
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

    private void listaLideres(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sError;

        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).listaLideres(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    ddlEmpleadoLider.DataValueField = "CODEMPL";
                    ddlEmpleadoLider.DataTextField = "NOMBRES";

                    ddlEmpleadoLider.DataSource = ds.Tables[0];
                    ddlEmpleadoLider.DataBind();

                    ddlEmpleadoLider_SelectedIndexChanged(null, null);
                }
                
            }
            else
            {
                sEtiqueta = "ERROR : LISTA";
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

            sEtiqueta = "Exception : LISTA";
            sMensajeError = "Ha ocurrido un error al momento de recuperar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void listaHorasExtSup(string sCodigoEmpleadoLider, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sError, sPV_Error;

        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).listaHorasExtraSupleAprobacion(((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoEmpleadoLider,out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                grdPersonal.DataSource = ds.Tables[0];
                grdPersonal.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTA";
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

            sEtiqueta = "Exception : LISTA";
            sMensajeError = "Ha ocurrido un error al momento de recuperar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void ddlEmpleadoLider_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        txtCodigoEmpLider.Text = ddlEmpleadoLider.SelectedValue;
        listaHorasExtSup(txtCodigoEmpLider.Text, out sMensajeError, out sEtiqueta);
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

    protected void grdPersonal_RowDataBound(object sender, GridViewRowEventArgs e)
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

            if (((CheckBox)grdPersonal.Rows[i].FindControl("chkSelec")).Checked == true)
            {
                grdPersonal.Rows[i].BackColor = System.Drawing.Color.Yellow;

                ((TextBox)grdPersonal.Rows[i].FindControl("txtObservacionesAprobacionGRD")).Enabled = true;
            }
            else
            {
                grdPersonal.Rows[i].BackColor = System.Drawing.Color.White;

                ((TextBox)grdPersonal.Rows[i].FindControl("txtObservacionesAprobacionGRD")).Enabled = false;

                ((TextBox)grdPersonal.Rows[i].FindControl("txtObservacionesAprobacionGRD")).Text = "";
            }
        }
        catch (Exception ex)
        {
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

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        try
        {
            string sPv_Error, sError, sMensajeError, sEtiqueta;

            DataTable dtT = new DataTable();

            dtT.Columns.Add("pn_numero_solicitud");
            dtT.Columns.Add("pn_codigo_empleado_Lider");
            dtT.Columns.Add("pn_codigo_empleado");
            dtT.Columns.Add("pn_Horas_Extraordinarias");
            dtT.Columns.Add("pn_horas_suplementarias");
            dtT.Columns.Add("pv_Aprobacion_observaciones");


            for (int i = 0; i < grdPersonal.Rows.Count; i++)
            {
                DataRow dw = dtT.NewRow();

                dw["pn_numero_solicitud"] = ((Label)grdPersonal.Rows[i].FindControl("lblNumSolicitudGRD")).Text;
                dw["pn_codigo_empleado_Lider"] = ((Label)grdPersonal.Rows[i].FindControl("lblCodigoEmpleadoLiderGRD")).Text;
                dw["pn_codigo_empleado"] = ((Label)grdPersonal.Rows[i].FindControl("lblCodigoEmpleadoGRD")).Text;
                dw["pn_Horas_Extraordinarias"] = ((Label)grdPersonal.Rows[i].FindControl("lblNumHorasExtraGRD")).Text;
                dw["pn_horas_suplementarias"] = ((Label)grdPersonal.Rows[i].FindControl("lblNumHorasSupleGRD")).Text;
                dw["pv_Aprobacion_observaciones"] = ((TextBox)grdPersonal.Rows[i].FindControl("txtObservacionesAprobacionGRD")).Text;

                dtT.Rows.Add(dw);
            }

            if(dtT.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No hay informacion para guardar", "Atencion");
                return;
            }

            if ((new clsNomina((objGeneral)Session["servidor"])).guardarAprobacionHorasExtrasSuple(((objUsario)Session["usuarios"]).SCodigoUser, dtT, out sPv_Error, out sError))
            {
                if (sPv_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La información se guardó exitosamente");
                    listaHorasExtSup(txtCodigoEmpLider.Text, out sMensajeError, out sEtiqueta);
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

                    btnGuardar.Enabled = false;
                }
                else
                {
                  
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void obtenerCodigoEmpleadoLider()
    {

        string sError;
        DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).empleadoLider(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, out sError);
        if (sError.Length == 0)
        {
            if (ds.Tables[0].Rows.Count != 0)
            {
                txtCodigoEmpLider.Text = ds.Tables[0].Rows[0]["CODIGO_EMPLEADO"].ToString();
            }
            else
            {
                OKMessageBox1.ShowMessage("Error al obtener codigo Empleado lioder", sError);
                return;
            }
        }
    }
}