using CapaDatosObjetos;
using CapaDeDatosHipotecas;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Hipotecas_BandejaJuridico : System.Web.UI.Page
{
    string sPVError, sError, sMensaje, sEtiqueta, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "BAND_JURIDICO";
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
            CargarBandeja("P", "01/01/2020", "01/01/2020", out sMensaje, out sEtiqueta);
            if (sMensaje.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    private void CargarBandeja(string sOpcion, string sFechaIni, string sFechaFin, out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";

        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUser = (objUsario)Session["usuarios"];

        try
        {
            DataSet ds = (new clsSolicitudHipotecas(objGen)).ListarBandejaSolicitudes("AJ", objUser.SCodigoUser, sOpcion, "0", sFechaIni, sFechaFin, out sPVError, out sError);
            if (sError.Length != 0)
            {
                sMensaje = sError;
                sEtiqueta = "ERROR : CARGAR BANDEJA";
                return;
            }

            if (sPVError.Length != 0)
            {
                sMensaje = sPVError;
                sEtiqueta = "MENSAJE_BD : CARGAR BANDEJA";
                return;
            }

            grdSolicitudes.DataSource = ds.Tables[0];
            grdSolicitudes.DataBind();
        }
        catch (Exception ex)
        {
            sMensaje = "Ha ocurrido un problema al cargar las bandejas. " + ex.Message;
            sEtiqueta = "Exception: CARGAR BANDEJA";
        }
    }

    protected void grdSolicitudes_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUser = (objUsario)Session["usuarios"];

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                string sqlAgencia = @"select codigo_estado codigo_campo, descripcion descripcion_campo 
                                      from cred_estados_hipo
                                      where codigo_tipo=1";
                string sqlJuridico = @"select codigo_estado codigo_campo, descripcion descripcion_campo 
                                      from cred_estados_hipo
                                      where codigo_tipo=2";
                DataSet ds = (new clsSolicitudHipotecas(objGen)).CargarSql(sqlAgencia, out sError);
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("cmbEstadoGRDSOLICITUDES");
                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "descripcion_campo";
                        DropDownList1.DataValueField = "codigo_campo";
                        DropDownList1.DataBind();

                        DropDownList1.SelectedValue = ((Label)e.Row.FindControl("lblEstadoGRDSOLICITUDES")).Text;
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  CARGAR ESTADOS GRID", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  CARGAR ESTADOS GRID");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                ds = (new clsSolicitudHipotecas(objGen)).CargarSql(sqlJuridico, out sError);
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("cmbEstadoJuridicoGRDSOLICITUDES");
                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "descripcion_campo";
                        DropDownList1.DataValueField = "codigo_campo";
                        DropDownList1.DataBind();

                        DropDownList1.SelectedValue = ((Label)e.Row.FindControl("lblEstadoJuridicoGRDSOLICITUDES")).Text;
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  CARGAR ESTADOS GRID", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  CARGAR ESTADOS GRID");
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  CARGAR ESTADOS GRID", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CARGAR ESTADOS GRID");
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

    protected void grdSolicitudes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Digitalizacion")
        {
            const string sCodigoOpcion = "GEST_HIPOTECAS";
            const string sSubCodigo = "SOLI_HIPOTECAS";
            //string sSubCodigo = "BANDEJA_HIPOTECAS";
            string sActiva = "N", sElimina = "N";

            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string sNumeroCredito = ((Label)row.FindControl("lblNumeroCreditoGRDSOLICITUDES")).Text;
                string sCodigoSocio = ((Label)row.FindControl("lblCodSocioGRDSOLICITUDES")).Text;
                string sCodigoMinuta = ((Label)row.FindControl("lblCodigoHipotecaGRDSOLICITUDES")).Text;

                IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + sCodigoSocio + "&NUMERO_OPERACION=" + sNumeroCredito + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + "0" + "&ELIMINA=" + sElimina + "&CODIGO_GRUPO=" + sCodigoMinuta;
                ModalPopupExtender_DOCUFIN.Show();
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DIGITALIZACION BANDEJA DE SOLICITUDES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DIGITALIZACION BANDEJA DE SOLICITUDES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if(e.CommandName == "DigitEstadoJefeAge")
        {
            const string sCodigoOpcion = "GEST_HIPOTECAS";           
            string sSubCodigo = "BANDEJA_HIPOTECAS";
            string sActiva = "N", sElimina = "N";

            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string sNumeroCredito = ((Label)row.FindControl("lblNumeroCreditoGRDSOLICITUDES")).Text;
                string sCodigoSocio = ((Label)row.FindControl("lblCodSocioGRDSOLICITUDES")).Text;

                IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + sCodigoSocio + "&NUMERO_OPERACION=" + sNumeroCredito + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + "0" + "&ELIMINA=" + sElimina;
                ModalPopupExtender_DOCUFIN.Show();
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: DIGITALIZACION BANDEJA DE SOLICITUDES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: DIGITALIZACION BANDEJA DE SOLICITUDES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "GrabarEstado")
        {
            GridViewRow row = (GridViewRow)(((Button)e.CommandSource).NamingContainer);
            string sNumeroCredito = ((Label)row.FindControl("lblNumeroCreditoGRDSOLICITUDES")).Text;
            string sCodigoEstado = ((DropDownList)row.FindControl("cmbEstadoJuridicoGRDSOLICITUDES")).SelectedValue;
            string sEstadoAnterior = ((Label)row.FindControl("lblEstadoJuridicoGRDSOLICITUDES")).Text;
            string sEstadoAgencia = ((Label)row.FindControl("lblEstadoGRDSOLICITUDES")).Text;
            string sCodigoMinuta = ((Label)row.FindControl("lblCodigoHipotecaGRDSOLICITUDES")).Text;
            string sObservacionesJuridico = ((TextBox)row.FindControl("txtObservacionesJuridicoGRDSOLICITUDES")).Text;
            string fechaSolicitud = ((Label)row.FindControl("lblFechaSolicitudGRDSOLICITUDES")).Text;
            string codigoMinuta = ((Label)row.FindControl("lblCodigoHipotecaGRDSOLICITUDES")).Text;

            int codigoEstado = Convert.ToInt16(sCodigoEstado);
            int estadoAnterior = Convert.ToInt16(sEstadoAnterior);
            int estadoAgencia = Convert.ToInt16(sEstadoAgencia);

            if (sCodigoEstado == "5")//--Elimina la solicitud.
            {
                if (sObservacionesJuridico.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones.");
                    return;
                }

                if ((new clsSolicitudHipotecas((objGeneral)Session["servidor"]))._eliminaSolicitudes(sNumeroCredito, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                 fechaSolicitud, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                 ((objUsario)Session["usuarios"]).SCodSuc, sObservacionesJuridico, codigoMinuta, out sPVError, out sError))
                {
                    if (sPVError.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("La solicitud se anulo exitosamente.");

                        CargarBandeja("P", "01/01/2020", "01/01/2020", out sMensaje, out sEtiqueta);
                        if (sMensaje.Length != 0)
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELMINAR", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELMINAR");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELMINAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELMINAR");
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
                if (estadoAnterior > codigoEstado)
                {
                    OKMessageBox1.ShowMessage("No se puede volver a un estado anterior.");
                    return;
                }

                if (codigoEstado == 3 && estadoAnterior != 2 && estadoAnterior != codigoEstado)
                {
                    OKMessageBox1.ShowMessage("No se puede grabar en estado 'Entregado a Jefatura de Agencia' porque aun no se envia a notaria.");
                    return;
                }

                /*if (codigoEstado == 4 && (estadoAnterior != 3 || estadoAgencia < 3) && estadoAnterior != codigoEstado)
                {
                    OKMessageBox1.ShowMessage("No se puede grabar en estado 'Archivo' porque aun no ha sido entregado a custodio ni entregado al socio por parte de Jefatura de Agencia.");
                    return;
                }*/



                string sMensaje, sEtiqueta;

                ModificarSolicitud(sNumeroCredito, sCodigoEstado, sCodigoMinuta, sObservacionesJuridico, sCodigoMinuta, out sMensaje, out sEtiqueta);
                OKMessageBox1.ShowMessage(sMensaje, sEtiqueta);

                CargarBandeja("P", "01/01/2020", "01/01/2020", out sMensaje, out sEtiqueta);
                if (sMensaje.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
    }

    private void ModificarSolicitud(string sNumeroCredito, string sCodigoEstado, string sCodigoGrupo, string sObservacionesJuridico, string tipoMinuta, out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";

        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUser = (objUsario)Session["usuarios"];

        try
        {
            bool grabar = (new clsSolicitudHipotecas(objGen)).ModificarSolicitudHipoteca("2", sNumeroCredito, sCodigoEstado, objUser.SCodigoUser,
                sCodigoGrupo, objUser.SCodigoEmp, objUser.SNombreMaquina, sObservacionesJuridico, tipoMinuta, out sPVError, out sError);

            if (!grabar || sError.Length != 0)
            {
                sMensaje = sError;
                sEtiqueta = "ERROR : MODIFICAR SOLICITUD";
                return;
            }

            if (sPVError.Length != 0)
            {
                sMensaje = sPVError;
                sEtiqueta = "MENSAJE_BD : MODIFICAR SOLICITUD";
                return;
            }

            sMensaje = "Solicitud Modificada exitosamente.";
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

            sMensaje = "Ha ocurrido un error al momento de modificar la solicitud." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Numero Linea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName + "<br>";
            sEtiqueta = "Excepcion: MODIFICAR SOLICITUD";
        }
    }

    protected void btnVerReporte_Click(object sender, EventArgs e)
    {
        IframeREPORTE.Attributes["src"] = "./ReporteHipotecas.aspx";
        ModalPopupExtender_REPORTE.Show();
    }
}