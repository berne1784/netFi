using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDeDatosLavadoActivos;
using CapaDatosObjetos;
using CapaDeValidacion;

public partial class LavadoActivos_MantenimientoAlertas : System.Web.UI.Page
{

    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "LA_MANT_ALER_TIP_PERSONA";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;
            DataSet ds;

            TipoPersona(out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                lblNumRegAlerta.Text = "0";

                ddlTipoPersona.DataValueField = "CODIGO_TIPO_PERSONA";
                ddlTipoPersona.DataTextField = "DESCRIPCION";

                ddlTipoPersona.DataSource = ds.Tables[0];
                ddlTipoPersona.DataBind();

                ddlTipoPersona_SelectedIndexChanged(null, null);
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
    }

    private void ListaAlertas(string sCodigoTipoPersona, out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        ds = null;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            ds = (new clsLavadoActivos((objGeneral)Session["servidor"])).ConsultaAlertas(sCodigoTipoPersona, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : LISTA ALERTAS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA ALERTAS";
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

            sEtiqueta = "Exception : LISTA ALERTAS";
            sMensajeError = "Ha ocurrido un error al momento de cargar el listado de las alertas." + " <br/> " +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void TipoPersona(out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        ds = null;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            ds = (new clsLavadoActivos((objGeneral)Session["servidor"])).TipoDePersonas(out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : DATOS TIPO PERSONA";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS TIPO PERSONA";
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

            sEtiqueta = "Exception : DATOS TIPO PERSONA";
            sMensajeError = "Ha ocurrido un error al momento de cargar los datos del tipo de persona." + " <br/> " +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void GuardarAlertas(string sAccion, string sCodigoTipoPersona, string sCodigoAlerta, string sDescripcion,
                                out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            if ((new clsLavadoActivos((objGeneral)Session["servidor"])).GrabarAlertasDiligenciadas(sAccion, ((objUsario)Session["usuarios"]).SCodigoUser,sCodigoTipoPersona, sCodigoAlerta, sDescripcion, out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : PROCESAR ALERTAS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : PROCESAR ALERTAS";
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

            sEtiqueta = "Exception : PROCESAR ELIMINAR ALERTAS";
            sMensajeError = "Ha ocurrido un error al momento de procesar los datos..." + "<br/>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void grdAlertas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                grdAlertas.Rows[int.Parse(lblNumRegAlerta.Text)].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdAlertas.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumRegAlerta.Text = rowNum.ToString();

                ddlTipoPersona.SelectedValue = ((Label)grdAlertas.Rows[rowNum].FindControl("lblCodigoTipoPersonaGRDALERTA")).Text;
                txtCodigoTipoPersona.Text = ddlTipoPersona.SelectedValue;

                lblCodigoAlerta.Text = ((Label)grdAlertas.Rows[rowNum].FindControl("lblCodigoAlertaGRDALERTA")).Text;
                txtAlerta.Text = ((Label)grdAlertas.Rows[rowNum].FindControl("lblDescripcionAlertaGRDALERTA")).Text;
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR ALERTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR ALERTAS");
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

    protected void ddlTipoPersona_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds;

        txtCodigoTipoPersona.Text = ddlTipoPersona.SelectedValue;

        ListaAlertas(txtCodigoTipoPersona.Text, out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            grdAlertas.DataSource = ds.Tables[0];
            grdAlertas.DataBind();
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

        lblCodigoAlerta.Text = null;
        txtAlerta.Text = null;
        lblNumRegAlerta.Text = "0";
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        lblNumRegAlerta.Text = "0";

        ddlTipoPersona.SelectedIndex = 0;
        ddlTipoPersona_SelectedIndexChanged(null, null);

        txtAlerta.Text = null;
        lblCodigoAlerta.Text = null;
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds;

        lblNumRegAlerta.Text = "0";

        if (txtCodigoTipoPersona.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No se puede guardar la información porque no existe el tipo de persona...");
            return;
        }

        if (txtAlerta.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe la descripción de la alerta...");
            return;
        }

        GuardarAlertas("GRABAR", txtCodigoTipoPersona.Text, lblCodigoAlerta.Text, txtAlerta.Text, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            OKMessageBox1.ShowMessage("Los datos se guardaron exitosamente...");

            ListaAlertas(txtCodigoTipoPersona.Text, out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                grdAlertas.DataSource = ds.Tables[0];
                grdAlertas.DataBind();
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
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta+" "+"GUARDAR");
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
        string sMensajeError, sEtiqueta;
        DataSet ds;

        lblNumRegAlerta.Text = "0";

        if (txtCodigoTipoPersona.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No se puede eliminar la información porque no existe el tipo de persona...");
            return;
        }


        if (lblCodigoAlerta.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que seleccionar una alerta para eliminar la información ...");
            return;
        }

        GuardarAlertas("ELIMINAR", txtCodigoTipoPersona.Text, lblCodigoAlerta.Text, txtAlerta.Text, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            OKMessageBox1.ShowMessage("Los datos se eliminaron exitosamente...");

            ListaAlertas(txtCodigoTipoPersona.Text, out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                grdAlertas.DataSource = ds.Tables[0];
                grdAlertas.DataBind();

                lblNumRegAlerta.Text = "0";

                txtAlerta.Text = null;
                lblCodigoAlerta.Text = null;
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
           // OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta + " " + "ELIMINAR");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta+ " "+"ELIMINAR");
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