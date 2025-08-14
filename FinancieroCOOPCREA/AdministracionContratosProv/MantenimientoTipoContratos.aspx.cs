using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDeDatosAdminContratosProv;
using CapaDatosObjetos;
using CapaDeValidacion;

public partial class AdministracionContratosProv_MantenimientoTipoContratos : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "dos";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
    }

    public void ListaTipoContratos(string sTipoConsulta, string sCodigoTipoContrato, out DataSet ds,out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        
        ds = null;

        try
        {
            ds = (new clsAdministracionProveedores((objGeneral)Session["servidor"])).ListaTiposContratos(sTipoConsulta,sCodigoTipoContrato,out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : LISTA TIPO CONTRATOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA TIPO CONTRATOS";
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

            sEtiqueta = "Exception : LISTA TIPO CONTRATOS";
            sMensajeError = "Ha ocurrido un error al momento de listar los tipo de contratos..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void Guardar(string sAccion, string sCodigoTipoContrato, string sDescripcion, string sAbreviado, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        lblNumeroRegistro.Text = "0";
        try
        {
            if ((new clsAdministracionProveedores((objGeneral)Session["servidor"])).GuardarMantTipoContrato(sAccion, ((objUsario)Session["usuarios"]).SCodigoUser, sCodigoTipoContrato, sDescripcion,sAbreviado, 
                                                                                                            out sPV_Error, out sError))
            {
                if(sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR TIPO CONTRATOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR TIPO CONTRATOS";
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

            sEtiqueta = "Exception : GUARDAR TIPO CONTRATOS";
            sMensajeError = "Ha ocurrido un error al momento de listar los tipo de contratos..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void Nuevo()
    {
        txtCodigo.Text = null;
        txtDescripcion.Text = null;
        txtAbreviado.Text = null;
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds;

        if (txtCodigo.Text.Length == 0 || txtDescripcion.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que completar la información...");
            return;
        }

        Guardar("ELIMINAR", txtCodigo.Text, txtDescripcion.Text, txtAbreviado.Text,out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            OKMessageBox1.ShowMessage("Los datos se eliminaron exitosamente.");

            ListaTipoContratos(rblTipoBusqueda.SelectedValue, txtCodigoBusca.Text, out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                grdTipoContratos.DataSource = ds.Tables[0];
                grdTipoContratos.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            }
            Nuevo();
        }
        else
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Nuevo();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds;

        if (txtCodigo.Text.Length == 0 || txtDescripcion.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que completar la información...");
            return;
        }

        Guardar("GRABAR", txtCodigo.Text, txtDescripcion.Text, txtAbreviado.Text,out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            OKMessageBox1.ShowMessage("Los datos se guardaron exitosamente.");

            ListaTipoContratos(rblTipoBusqueda.SelectedValue, txtCodigoBusca.Text, out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                grdTipoContratos.DataSource = ds.Tables[0];
                grdTipoContratos.DataBind();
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

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta seguro de Eliminar el tipo de Contrato?");
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds;

        lblNumeroRegistro.Text = "0";

        ListaTipoContratos(rblTipoBusqueda.SelectedValue, txtCodigoBusca.Text, out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            grdTipoContratos.DataSource = ds.Tables[0];
            grdTipoContratos.DataBind();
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

    protected void grdTipoContratos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                grdTipoContratos.Rows[int.Parse(lblNumeroRegistro.Text)].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdTipoContratos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumeroRegistro.Text = rowNum.ToString();

                txtCodigo.Text = ((Label)grdTipoContratos.Rows[rowNum].FindControl("lblCodigoGRDTIPCON")).Text;
                txtDescripcion.Text = ((Label)grdTipoContratos.Rows[rowNum].FindControl("lblDescripcionGRDTIPCON")).Text;
                txtAbreviado.Text = ((Label)grdTipoContratos.Rows[rowNum].FindControl("lblAbreviadoGRDTIPCON")).Text;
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

         
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR TIPO DE CONTRATO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR TIPO DE CONTRATO");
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