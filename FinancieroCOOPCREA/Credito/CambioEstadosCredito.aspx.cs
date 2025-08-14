using CapaDatosObjetos;
using CapaDeDatosCredito;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Credito_CambioEstadosCredito : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CAMBIA_ESTADO_CREDITO";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ddlNuevoEstadoCredito_SelectedIndexChanged(null, null);
        }
    }

    protected void btnBuscarCreditos_Click(object sender, EventArgs e)
    {
        ModalPopupExtender4.Show();
    }

    protected void txtNumeroCredito_TextChanged(object sender, EventArgs e)
    {
        try
        {
            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_BUSCACREDITO(((objUsario)Session["usuarios"]).SCodigoEmp,
                                        txtNumeroCredito.Text, txtCodigoSocio.Text, txtCodigoProducto.Text, "1", out sError);
            if (sError.Length == 0)
            {
                lblCodigoSocio.Text = dt.Tables[0].Rows[0]["codigo_socio"].ToString();
                lblCedulaSocio.Text = dt.Tables[1].Rows[0]["numero_identificacion"].ToString();
                lblNombreSocio.Text = dt.Tables[1].Rows[0]["nombressocio"].ToString();
                
                ddlEstadoActualCred.SelectedValue = dt.Tables[0].Rows[0]["estado_cred"].ToString();
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RECUPERAR LA INFORMACIÓN DEL CRÉDITO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RECUPERAR LA INFORMACIÓN DEL CRÉDITO");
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

          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RECUPERAR LA INFORMACIÓN DEL CRÉDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RECUPERAR LA INFORMACIÓN DEL CRÉDITO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnCambioEstado_Click(object sender, EventArgs e)
    {
        string sPv_Error;
        try
        {
            if (txtNumeroCredito.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el número de crédito para realizar el cambio de estado...");
                return;
            }

            if (ddlNuevoEstadoCredito.SelectedValue.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccio el estado al que desea cambiar el crédito...");
                return;
            }

            if (ddlNuevoEstadoCredito.SelectedValue == "E")
            {
                if (txtObservaciones.Text.Length < 5)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones");
                    return;
                }
            }

                if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).CambioEstadosCreditos(txtNumeroCredito.Text,((objUsario)Session["usuarios"]).SCodigoUser, 
                                                                               ddlNuevoEstadoCredito.SelectedValue, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodAge, 
                                                                               ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SNombreMaquina,txtObservaciones.Text, 
                                                                               out sPv_Error, out sError))
            {
                if (sPv_Error.Length == 0)
                {
                    txtNumeroCredito_TextChanged(null, null);
                    OKMessageBox1.ShowMessage("El cambio de estado se ha realizado exitosamente...");
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR CAMBIO ESTADO CRÉDITO", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR CAMBIO ESTADO CRÉDITO");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR CAMBIO ESTADO CRÉDITO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR CAMBIO ESTADO CRÉDITO");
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

         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR CAMBIO ESTADO CRÉDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR CAMBIO ESTADO CRÉDITO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    #region CREDITOS ELIMINADOS
    protected void ddlNuevoEstadoCredito_SelectedIndexChanged(object sender, EventArgs e)
    {
        divObservaciones.Visible = false;
        txtObservaciones.Text = "";

        if (ddlNuevoEstadoCredito.SelectedValue == "E")
            divObservaciones.Visible = true;
    }
    #endregion
}