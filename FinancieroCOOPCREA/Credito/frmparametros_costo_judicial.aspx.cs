using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatosCredito;
using CapaDatosObjetos;
using System.Data;
using System.Diagnostics;
using CapaDeValidacion;

public partial class Default4 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "MANT_PROC_JUDI";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");


        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            btnNuevo_Click(null, null);

            EstadosCostosJudiciales(out sMensajeError, out sEtiqueta);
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

    private void EstadosCostosJudiciales(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sPV_Error;
        try
        {
            DataSet ds = (new clsParCostoJudicial((objGeneral)Session["servidor"])).EstadosCostosJudiciales(out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    ddlEstado.DataValueField = "CODIGO_CAMPO1";
                    ddlEstado.DataTextField = "DESCRIPCION_CAMPO";

                    ddlEstado.DataSource = ds.Tables[0];
                    ddlEstado.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTAR ESTADOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR ESTADOS";
                sMensajeError = sError;
            }
        }
        catch(Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : LISTAR ESTADOS";
            sMensajeError = "Ha ocurrido un error al momento de Listar los estados" + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }
    protected void cmdBuscar_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet dt = (new clsParCostoJudicial((objGeneral)Session["servidor"])).CargaP_CostoJudicial("", txtNomBus.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            grdCostJudiciales.DataSource = dt.Tables[0];
            grdCostJudiciales.DataBind();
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR COSTOS JUDICIALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR COSTOS JUDICIALES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void grdCostJudiciales_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                string sCodigo = ((Label)grdCostJudiciales.Rows[rowNum].FindControl("lblCodigo")).Text;
                DataSet dt = (new clsParCostoJudicial((objGeneral)Session["servidor"])).CargaP_CostoJudicial(sCodigo, "", ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
                txtCodigo.Text = dt.Tables[0].Rows[0]["cj_codigo"].ToString();
                txtDescripcion.Text = dt.Tables[0].Rows[0]["cj_descripcion"].ToString();
                txtOrden.Text = dt.Tables[0].Rows[0]["cj_orden"].ToString();
                try
                {
                    ddlEstado.SelectedValue = dt.Tables[0].Rows[0]["CJ_ESTADO"].ToString();
                }
                catch (Exception ex)
                {
                    ddlEstado.SelectedIndex = 0;
                    OKMessageBox1.ShowMessage("Tiene que Actualizar el estado...");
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
   
    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        txtCodigo.Text = "NEW";
        txtDescripcion.Text = "";
        txtOrden.Text = "";
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sMensaje, sCodDev, sPV_Error;
        if ((new clsParCostoJudicial((objGeneral)Session["servidor"])).GrabarP_CostoJudicial(txtCodigo.Text, ((objUsario)Session["usuarios"]).SCodigoUser, txtDescripcion.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, txtOrden.Text, ddlEstado.SelectedValue,
                                                                "GRABAR", out sCodDev, out sMensaje, out sPV_Error,out sError))
        {
            if (sPV_Error.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensaje);
                txtCodigo.Text = sCodDev;
            }
            else
            {
           
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR COSTO JUDICIAL", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR COSTO JUDICIAL");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR COSTO JUDICIAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR COSTO JUDICIAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        string sMensaje, sCodDev, sPV_Error;
        if ((new clsParCostoJudicial((objGeneral)Session["servidor"])).GrabarP_CostoJudicial(txtCodigo.Text, ((objUsario)Session["usuarios"]).SCodigoUser, txtDescripcion.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, txtOrden.Text, ddlEstado.SelectedValue,
                                                                "ELIMINAR", out sCodDev, out sMensaje, out sPV_Error,out sError))
        {
            if (sPV_Error.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensaje);
            }
            else
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELIMINAR COSTO JUDICIAL", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELIMINAR COSTO JUDICIAL");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINAR COSTO JUDICIAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINAR COSTO JUDICIAL");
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