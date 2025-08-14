using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Diagnostics;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosCredito;
using CapaDeValidacion;

public partial class Credito_CredAutorizacionReprogramacion : System.Web.UI.Page
{
    string sPV_Error = "", sError = "", sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CRED_AUTO_CRED_REPRO";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            DevuelveDatosCreditos(out sMensajeError, out sEtiqueta);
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

    private void ReprogramacionTabla(string sNumeroCredito, string sDiasGracia,string sPeriodoGracia, string sCuotaAdicional, string sGenera, string sNumCuotasDist, string sTipoTabla,string sDiferimientoAdi, out string sMensajeError, out string sEtiqueta)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            grdTablaReprogramada.DataSource = null;
            grdTablaReprogramada.DataBind();

            DataSet ds = (new clsSolicitudCredito(objGen)).ReprogramarTabla(sNumeroCredito, sDiasGracia,sPeriodoGracia, sCuotaAdicional, sGenera, sNumCuotasDist,
                                                                            sTipoTabla, ((objUsario)Session["usuarios"]).SCodigoUser, sDiferimientoAdi,((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                            out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdTablaReprogramada.DataSource = ds.Tables[0];
                    grdTablaReprogramada.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : GENERAR REPROGRAMACIÓN";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GENERAR REPROGRAMACIÓN";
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

            sEtiqueta = "Exception : GENERAR REPROGRAMACIÓN";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    private void GuardarAutorizacion(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            if (txtObservaciones.Text.Length == 0)
            {
                sMensajeError = "Tiene que ingresar las observaciones.";
                return;
            }
            
            DataTable dt = new DataTable();

            dt.Columns.Add("Pn_Numero_credito");
            dt.Columns.Add("Pn_codigo_socio");
            dt.Columns.Add("Pv_observaciones");


            for (int i = 0; i < grdCreditosPendientes.Rows.Count; i++)
            {
                if (((CheckBox)grdCreditosPendientes.Rows[i].FindControl("chkSeleccionaPend")).Checked == true)
                {
                    if (((Label)grdCreditosPendientes.Rows[i].FindControl("lblNumeroCreditoGRDCREDPEN")).Text.Length == 0 ||
                        ((Label)grdCreditosPendientes.Rows[i].FindControl("lblCodigoSocioGRDCREDPEN")).Text.Length==0)
                    {
                        sMensajeError = "Uno de los créditos seleccionados no tiene la información completa. Por favor revisa la información.";
                        return;
                    }

                    DataRow dw = dt.NewRow();

                    dw["Pn_Numero_credito"] = ((Label)grdCreditosPendientes.Rows[i].FindControl("lblNumeroCreditoGRDCREDPEN")).Text;
                    dw["Pn_codigo_socio"] = ((Label)grdCreditosPendientes.Rows[i].FindControl("lblCodigoSocioGRDCREDPEN")).Text;
                    dw["Pv_observaciones"] = txtObservaciones.Text;

                    dt.Rows.Add(dw);
                }
            }

            if (dt.Rows.Count == 0)
            {
                sEtiqueta = "MENSAJE";
                sMensajeError="No se ha seleccionado ningun crédito para la Autorización.";
                return;
            }
            
            if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).GuardaAutorizacion(((objUsario)Session["usuarios"]).SCodigoEmp,"A",((objUsario)Session["usuarios"]).SCodigoUser,dt, out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR AUTORIZACIÓN";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR AUTORIZACIÓN";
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

            sEtiqueta = "Exception : GUARDAR AUTORIZACIÓN";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    private void DevuelveDatosCreditos(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsSolicitudCredito((objGeneral)Session["servidor"])).ConsultaReprogramacion(((objUsario)Session["usuarios"]).SCodigoEmp,"S",out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                grdCreditosPendientes.DataSource = ds.Tables[0];
                grdCreditosPendientes.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CRÉDITOS";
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

            sEtiqueta = "Exception : LISTA CRÉDITOS";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        GuardarAutorizacion(out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            DevuelveDatosCreditos(out sMensajeError, out sEtiqueta);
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
            txtObservaciones.Text = "";
            OKMessageBox1.ShowMessage("Los créditos se autorizaron exitosamente.");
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
        SINOMessageBox1.ShowMessage("¿Esta seguro de eliminar la Soliciud de Reprogramación de Crédito?");
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;

        int aux = 0;
        try
        {
            if (txtObservaciones.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones.");
                return;
            }

            DataTable dt = new DataTable();

            dt.Columns.Add("Pn_Numero_credito");
            dt.Columns.Add("Pn_codigo_socio");
            dt.Columns.Add("Pv_observaciones");


            for (int i = 0; i < grdCreditosPendientes.Rows.Count; i++)
            {
                if (((CheckBox)grdCreditosPendientes.Rows[i].FindControl("chkSeleccionaPend")).Checked == true)
                {
                    if (((Label)grdCreditosPendientes.Rows[i].FindControl("lblNumeroCreditoGRDCREDPEN")).Text.Length == 0 ||
                        ((Label)grdCreditosPendientes.Rows[i].FindControl("lblCodigoSocioGRDCREDPEN")).Text.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Uno de los créditos seleccionados no tiene la información completa. Por favor revisa la información.");
                        return;
                    }

                    DataRow dw = dt.NewRow();

                    dw["Pn_Numero_credito"] = ((Label)grdCreditosPendientes.Rows[i].FindControl("lblNumeroCreditoGRDCREDPEN")).Text;
                    dw["Pn_codigo_socio"] = ((Label)grdCreditosPendientes.Rows[i].FindControl("lblCodigoSocioGRDCREDPEN")).Text;
                    dw["Pv_observaciones"] = txtObservaciones.Text;

                    dt.Rows.Add(dw);

                    aux++;
                }
            }

            if (aux == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar una solicitud para eliminarla.");
                return;
            }

            if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).GuardaAutorizacion(((objUsario)Session["usuarios"]).SCodigoEmp, "E", ((objUsario)Session["usuarios"]).SCodigoUser, dt, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    txtObservaciones.Text = "";
                    OKMessageBox1.ShowMessage("La Solicitud se elimino exitosamente.");

                    DevuelveDatosCreditos(out sMensajeError, out sEtiqueta);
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
                  
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELIMINAR AUTORIZACIÓN", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELIMINAR AUTORIZACIÓN");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINAR AUTORIZACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINAR AUTORIZACIÓN");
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR AUTORIZACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR AUTORIZACIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdCreditosPendientes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "selecc")
        {
            try
            {
                string sMensajeError, sEtiqueta;

                for (int i = 0; i < grdCreditosPendientes.Rows.Count; i++)
                    grdCreditosPendientes.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdCreditosPendientes.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                if (((Label)grdCreditosPendientes.Rows[rowNum].FindControl("lblNumeroCreditoGRDCREDPEN")).Text.Length == 0 ||
                    ((Label)grdCreditosPendientes.Rows[rowNum].FindControl("lblDiasGraciaGRDCREDPEN")).Text.Length == 0 ||
                    ((Label)grdCreditosPendientes.Rows[rowNum].FindControl("lblPeridosGraciaGRDCREDPEN")).Text.Length == 0 ||
                    ((Label)grdCreditosPendientes.Rows[rowNum].FindControl("lblTiempoAdicionalReproGRDCREDPEN")).Text.Length == 0 ||
                    ((Label)grdCreditosPendientes.Rows[rowNum].FindControl("lblDiasGraciaGRDCREDPEN")).Text.Length == 0 ||
                    ((Label)grdCreditosPendientes.Rows[rowNum].FindControl("lblDiferimientoAdiGRDCREDPEN")).Text.Length == 0 ||
                    ((Label)grdCreditosPendientes.Rows[rowNum].FindControl("lblCuotasDistribuirGRDCREDPEN")).Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe la información para generar la tabla.");
                    return;
                }

                //--dias de gracia 0 = P  y si es diferente de cero va H en el parametro sTipoTabla
                string sDiasGracia = "", sTipoTabla;
                sDiasGracia = ((Label)grdCreditosPendientes.Rows[rowNum].FindControl("lblDiasGraciaGRDCREDPEN")).Text;

                if (sDiasGracia == "0")
                    sTipoTabla = "P";
                else
                    sTipoTabla = "H";

                ReprogramacionTabla(((Label)grdCreditosPendientes.Rows[rowNum].FindControl("lblNumeroCreditoGRDCREDPEN")).Text,
                                     ((Label)grdCreditosPendientes.Rows[rowNum].FindControl("lblDiasGraciaGRDCREDPEN")).Text,
                                     ((Label)grdCreditosPendientes.Rows[rowNum].FindControl("lblPeridosGraciaGRDCREDPEN")).Text,
                                     ((Label)grdCreditosPendientes.Rows[rowNum].FindControl("lblTiempoAdicionalReproGRDCREDPEN")).Text,
                                     "C",
                                     ((Label)grdCreditosPendientes.Rows[rowNum].FindControl("lblCuotasDistribuirGRDCREDPEN")).Text,
                                     sTipoTabla, ((Label)grdCreditosPendientes.Rows[rowNum].FindControl("lblDiferimientoAdiGRDCREDPEN")).Text, out sMensajeError, out sEtiqueta);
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
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

             
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VER TABLA REPROGRAMADA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VER TABLA REPROGRAMADA");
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