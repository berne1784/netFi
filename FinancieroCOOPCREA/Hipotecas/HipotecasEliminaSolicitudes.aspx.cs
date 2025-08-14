using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosHipotecas;
using CapaDeValidacion;

public partial class Hipotecas_HipotecasEliminaSolicitudes : System.Web.UI.Page
{
    string sError, sPVError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ELIMINA_SOLI";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        }
    }

    private void ListarReporte(out string sEtiqueta, out string sMensaje)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUser = (objUsario)Session["usuarios"];
        sEtiqueta = "";
        sMensaje = "";

        try
        {
            DataSet ds = (new clsSolicitudHipotecas(objGen)).ListarBandejaSolicitudes("USU", objUser.SCodigoUser, "L", "0", TxtFechaInicial.Text, txtFechaFinal.Text, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdSolicitudes.DataSource = ds.Tables[0];
                    grdSolicitudes.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD: Listar Reporte";
                    sMensaje = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR: Listar Reporte";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Excepcion: Listar Reporte";
            sMensaje = ex + "";
        }
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sEtiqueta, sMensajeError;

        ListarReporte(out sEtiqueta, out sMensajeError);
        if(sMensajeError.Length!=0)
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

    protected void grdSolicitudes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sNumeroCredito, sFechaSolicitud, sObservaciones, sEtiqueta, sMensajeError, codigoMinuta, estadoJA, estadoJU;

        if (e.CommandName == "eliminar")
        {
            try
            {
                int sROWNUM = int.Parse(e.CommandArgument.ToString());

                sNumeroCredito = ((Label)grdSolicitudes.Rows[sROWNUM].FindControl("lblNumeroCreditoGRDSOLICITUDES")).Text;
                sFechaSolicitud = ((Label)grdSolicitudes.Rows[sROWNUM].FindControl("lblFechaSolicitudGRDSOLICITUDES")).Text;
                sObservaciones = ((TextBox)grdSolicitudes.Rows[sROWNUM].FindControl("txtObservacionesEliminaGRDSOLICITUDES")).Text;
                codigoMinuta = ((Label)grdSolicitudes.Rows[sROWNUM].FindControl("lblCodigoHipotecaGRDSOLICITUDES")).Text;
                estadoJA = ((Label)grdSolicitudes.Rows[sROWNUM].FindControl("lblEstadoGRDSOLICITUDES")).Text;
                estadoJU = ((Label)grdSolicitudes.Rows[sROWNUM].FindControl("lblEstadoJuridicoGRDSOLICITUDES")).Text;

                if (estadoJA != "1")
                {
                    OKMessageBox1.ShowMessage("Solo se pueden eliminar solicitudes pendientes.");
                    return;
                }

                if (estadoJU != "1")
                {
                    OKMessageBox1.ShowMessage("No se puede eliminar una solicitud que fue procesada por el juridico.");
                    return;
                }


                if (sObservaciones.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones.");
                    return;
                }

                if ((new clsSolicitudHipotecas((objGeneral)Session["servidor"]))._eliminaSolicitudes(sNumeroCredito,((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                 sFechaSolicitud, ((objUsario)Session["usuarios"]).SNombreMaquina, 
                                                                                 ((objUsario)Session["usuarios"]).SCodSuc,sObservaciones, codigoMinuta, out sPVError, out sError))
                {
                    if (sPVError.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("La solicitud se anulo exitosamente.");

                        ListarReporte(out sEtiqueta, out sMensajeError);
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELMINAR",sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELMINAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELMINAR");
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
}