using AjaxControlToolkit;
using CapaDatosObjetos;
using CapaDeDatosAdministracionTarjetas;
using CapaDeDatosCompras;
using CapaDeDatosSuministros;
using CapaDeValidacion;
using ClosedXML.Excel;
using iTextSharp.text.pdf.codec.wmf;
using System;
using System.Activities.DurableInstancing;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AdministracionTarjetas_AdminDescargaTarjetasAprobadas : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ADMIN_DES_TAR_APROB";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            string mensajeError, etiqueta;
            
            TabContainer1.ActiveTabIndex = 0;
            rblTipoBusqueda_SelectedIndexChanged(null, null);

            listaSolicitudes(out mensajeError, out etiqueta);
            if (mensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, etiqueta);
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

    private void listaSolicitudes(out string mensajeError, out string etiqueta)
    {
        string sPV_Error, sError;

        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = (new clsAdministracionTarjetas((objGeneral)Session["servidor"])).listaTarjetasTCAprobadas(out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdSolicitudesTC.DataSource = ds.Tables[0];
                    grdSolicitudesTC.DataBind();

                    txtSoliAprobadas.Text = grdSolicitudesTC.Rows.Count.ToString();
                }
                else
                {
                    etiqueta = "MENSAJE_BD : BUSCAR SOLICITUD TC";
                    mensajeError = sPV_Error;
                }
            }
            else
            {
                etiqueta = "ERROR : BUSCAR SOLICITUD TC";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception : BUSCAR SOLICITUD TC";
            mensajeError = "" + ex;
        }
    }

    private void listaDescargas(string codigoDescarga, out string mensajeError, out string etiqueta)
    {
        string sPV_Error, sError;

        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = ((new clsAdministracionTarjetas((objGeneral)Session["servidor"])).buquedaDescargasTarjetas("CD", txtFechaInicial.Text,
                                                                                           txtFechaFinal.Text, codigoDescarga, out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    txtCodigoDescarga.Text = ds.Tables[0].Rows[0]["ADM_TAR_DES_CODIGO"].ToString();
                    txtSoliAprobadas.Text = ds.Tables[0].Rows[0]["NUMERO_SOLI_APROBADAS"].ToString();
                    txtCantEntrega.Text = ds.Tables[0].Rows[0]["CANT_TAR_ENTREGADA"].ToString();
                    txtCantidadDanio.Text = ds.Tables[0].Rows[0]["CANT_TAR_DANIO"].ToString();
                    txtObservaciones.Text = ds.Tables[0].Rows[0]["OBSERVACIONES"].ToString();

                    grdSolicitudesTC.DataSource = ds.Tables[1];
                    grdSolicitudesTC.DataBind();

                    if (ds.Tables[0].Rows[0]["ESTADO"].ToString() == "P")
                    {
                        btnGuardar.Enabled = true;
                        btnGenDescarga.Enabled = true;
                        txtCantEntrega.Enabled = true;
                        txtCantidadDanio.Enabled = true;
                        txtObservaciones.Enabled = true;
                        lblEstadoDescarga.Text = "PENDIENTE";
                        
                    }
                    else
                    {
                        btnGuardar.Enabled = false;
                        btnGenDescarga.Enabled = false;
                        txtCantEntrega.Enabled = false;
                        txtCantidadDanio.Enabled = false;
                        txtObservaciones.Enabled = false;
                        lblEstadoDescarga.Text = "GENERADO";
                    }

                    TabContainer1.ActiveTabIndex = 0;
                }
                else
                {
                    etiqueta = "MENSAJE_BD : RECUPERA DESCARGA";
                    mensajeError = sPV_Error;
                }
            }
            else
            {
                etiqueta = "ERROR : RECUPERA DESCARGA";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception : RECUPERA DESCARGA";
            mensajeError = "" + ex;
        }
    }

    protected void grdSolicitudesTC_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onclick", "myButton_onclick(" + e.Row.RowIndex + ")");

            string sPV_Error, sError;

            try
            {
                DataSet ds = ((new clsAdministracionTarjetas((objGeneral)Session["servidor"])).listObservacionesTarAprob("32", out sPV_Error, out sError));
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlObservacionesGRDSOLITC");
                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "descripcion_campo";
                        DropDownList1.DataValueField = "codigo_campo";
                        DropDownList1.DataBind();

                        DropDownList1.SelectedValue = ((Label)e.Row.FindControl("lblCodigoObsGRDSOLITC")).Text;


                        DropDownList DropDownList2 = (DropDownList)e.Row.FindControl("ddlImpresionGRDSOLITC");
                        DropDownList2.SelectedValue = ((Label)e.Row.FindControl("lblImpresionSINOGRDSOLITC")).Text;
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: CARGAR OBSERVACIONES", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: CARGAR OBSERVACIONES");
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

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: CARGAR OBSERVACIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: CARGAR OBSERVACIONES");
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


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  CARGAR OBSERVACIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CARGAR OBSERVACIONES");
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

    protected void chkSeleccionaPend_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            int i = int.Parse(txtNumeroRegistro.Text);

            if (((CheckBox)grdSolicitudesTC.Rows[i].FindControl("chkSeleccionaPend")).Checked == true)
            {
                ((DropDownList)grdSolicitudesTC.Rows[i].FindControl("ddlImpresionGRDSOLITC")).Enabled = true;
                ((DropDownList)grdSolicitudesTC.Rows[i].FindControl("ddlObservacionesGRDSOLITC")).Enabled = true;
            }
            else
            {
                ((DropDownList)grdSolicitudesTC.Rows[i].FindControl("ddlImpresionGRDSOLITC")).SelectedIndex = 0;
                ((DropDownList)grdSolicitudesTC.Rows[i].FindControl("ddlObservacionesGRDSOLITC")).SelectedIndex = 0;

                ((DropDownList)grdSolicitudesTC.Rows[i].FindControl("ddlImpresionGRDSOLITC")).Enabled = false;
                ((DropDownList)grdSolicitudesTC.Rows[i].FindControl("ddlObservacionesGRDSOLITC")).Enabled = false;
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONA SOLICITUDES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONA SOLICITUDES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlImpresionGRDSOLITC_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            txtCantidadDanio.Text = "0";

            int i = int.Parse(txtNumeroRegistro.Text);

            if (((DropDownList)grdSolicitudesTC.Rows[i].FindControl("ddlImpresionGRDSOLITC")).SelectedValue == "S")
            {
                ((DropDownList)grdSolicitudesTC.Rows[i].FindControl("ddlObservacionesGRDSOLITC")).SelectedValue = "3";
                ((DropDownList)grdSolicitudesTC.Rows[i].FindControl("ddlObservacionesGRDSOLITC")).Enabled = false;
            }
            else
            {
                ((DropDownList)grdSolicitudesTC.Rows[i].FindControl("ddlObservacionesGRDSOLITC")).SelectedValue = "-1";
                ((DropDownList)grdSolicitudesTC.Rows[i].FindControl("ddlObservacionesGRDSOLITC")).Enabled = true;
            }

            for (int j = 0; j < grdSolicitudesTC.Rows.Count; j++)
            {
                if (((DropDownList)grdSolicitudesTC.Rows[j].FindControl("ddlImpresionGRDSOLITC")).SelectedValue == "N")
                    txtCantidadDanio.Text = (int.Parse(txtCantidadDanio.Text) + 1).ToString();
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONA IMPRESIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONA IMPRESIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlObservacionesGRDSOLITC_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            int i = int.Parse(txtNumeroRegistro.Text);

            if (((DropDownList)grdSolicitudesTC.Rows[i].FindControl("ddlImpresionGRDSOLITC")).SelectedValue == "S")
            {
                if (((DropDownList)grdSolicitudesTC.Rows[i].FindControl("ddlObservacionesGRDSOLITC")).SelectedValue != "3")
                {
                    ((DropDownList)grdSolicitudesTC.Rows[i].FindControl("ddlObservacionesGRDSOLITC")).SelectedValue = "-1";
                    
                    OKMessageBox1.ShowMessage("Tiene que seleccionar el tipo de observación correcta.");
                    return;
                }
            }
            else
            {
                if (((DropDownList)grdSolicitudesTC.Rows[i].FindControl("ddlObservacionesGRDSOLITC")).SelectedValue == "3")
                {
                    ((DropDownList)grdSolicitudesTC.Rows[i].FindControl("ddlObservacionesGRDSOLITC")).SelectedValue = "-1";

                    OKMessageBox1.ShowMessage("Tiene que seleccionar el tipo de observación correcta.");
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONA IMPRESIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONA IMPRESIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("AdminDescargaTarjetasAprobadas.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string outPutAdmTarDesCodigo, sPVError, sError, mensajeError, etiqueta;
        
        try
        {
            DataTable dt = new DataTable("DETALLE");

            dt.Columns.Add("NUMERO_SOLICITUD");
            dt.Columns.Add("IMPRESION");
            dt.Columns.Add("CODIGO_OBSERVACION");

            if (txtSoliAprobadas.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar la cantidad de solicitudes aprobadas.");
                return;
            }

            if (txtCantEntrega.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar la cantidad entregada.");
                return;
            }

            if (txtCantidadDanio.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar la cantidad de tarjetas daño.");
                return;
            }

            if (txtObservaciones.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones.");
                return;
            }

            for (int i = 0; i < grdSolicitudesTC.Rows.Count; i++)
            {
                if (((CheckBox)grdSolicitudesTC.Rows[i].FindControl("chkSeleccionaPend")).Checked == true)
                {
                    if (((DropDownList)grdSolicitudesTC.Rows[i].Cells[0].FindControl("ddlImpresionGRDSOLITC")).SelectedValue == "-1")
                    {
                        OKMessageBox1.ShowMessage("Tiene que seleccionar si la impresión fue correcta.");
                        return;
                    }

                    if (((DropDownList)grdSolicitudesTC.Rows[i].Cells[0].FindControl("ddlObservacionesGRDSOLITC")).SelectedValue == "-1")
                    {
                        OKMessageBox1.ShowMessage("Tiene que seleccionar el tipo de observaciones.");
                        return;
                    }

                    DataRow dw = dt.NewRow();

                    dw["NUMERO_SOLICITUD"] = ((Label)grdSolicitudesTC.Rows[i].FindControl("lblNumeroSolicitudGRDSOLITC")).Text;
                    dw["IMPRESION"] = ((DropDownList)grdSolicitudesTC.Rows[i].FindControl("ddlImpresionGRDSOLITC")).SelectedValue;
                    dw["CODIGO_OBSERVACION"] = ((DropDownList)grdSolicitudesTC.Rows[i].FindControl("ddlObservacionesGRDSOLITC")).SelectedValue;

                    dt.Rows.Add(dw);
                }
            }

            if ((new clsAdministracionTarjetas((objGeneral)Session["servidor"])).guardarSoliTarAprob("GRABAR", txtSoliAprobadas.Text, txtCantEntrega.Text, txtCantidadDanio.Text,
                                                                                                     txtObservaciones.Text, "P", ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                                     ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina, txtCodigoDescarga.Text, dt, out outPutAdmTarDesCodigo, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    txtCodigoDescarga.Text = outPutAdmTarDesCodigo;

                    OKMessageBox1.ShowMessage("La informacion se guardo exitosamente");
                    listaDescargas(outPutAdmTarDesCodigo, out mensajeError, out etiqueta);
                    if (mensajeError.Length != 0)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, etiqueta);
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR SOLICITUDES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR SOLICITUDES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR SOLICITUDES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR SOLICITUDES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR SOLICITUDES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR SOLICITUDES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnGenDescarga_Click(object sender, EventArgs e)
    {
        string sPVError, sError, mensajeError, etiqueta;

        try
        {
            if (txtCodigoDescarga.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el codigo de la descarga.");
                return;
            }

            if ((new clsAdministracionTarjetas((objGeneral)Session["servidor"])).generarDescarga(txtCodigoDescarga.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                                 ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("El proceso se realizo exitosamente");
                    listaDescargas(txtCodigoDescarga.Text, out mensajeError, out etiqueta);
                    if (mensajeError.Length != 0)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, etiqueta);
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR DESCARGA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR DESCARGA");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR DESCARGA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR DESCARGA");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR DESCARGA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR DESCARGA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnExcel_Click(object sender, EventArgs e)
    {
        string sPV_Error, sError;

        try
        {
            if (txtCodigoDescarga.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código de la descarga.");
                return;
            }

            DataSet ds = ((new clsAdministracionTarjetas((objGeneral)Session["servidor"])).buquedaDescargasTarjetas("EX", "01/01/1900",
                                                                                           "01/01/1900", txtCodigoDescarga.Text, out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    string ruta = @"C:\tempRepDesTC";

                    string sFile = "Reporte_descarga_tarjetas_" + DateTime.Now.Ticks.ToString();

                    Directory.CreateDirectory(ruta);

                    var workbook = new XLWorkbook();
                    var worksheet = workbook.Worksheets.Add("DATOS");

                    int aux1 = 1;

                    worksheet.Cell("A" + aux1).SetValue("REPORTE DESCARGA DE TARJETAS APROBADAS").Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
                    worksheet.Range("A" + aux1, "Q" + aux1).Merge();
                    aux1++;

                    worksheet.Cell("A" + aux1).SetValue("CODIGO DESCARGA: " + ds.Tables[0].Rows[0]["ADM_TAR_DES_CODIGO"].ToString()).Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
                    worksheet.Range("A" + aux1, "Q" + aux1).Merge();
                    aux1++;

                    worksheet.Cell("A" + aux1).SetValue("SOLI. APROBADAS: " + ds.Tables[0].Rows[0]["NUMERO_SOLI_APROBADAS"].ToString()).Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
                    worksheet.Range("A" + aux1, "Q" + aux1).Merge();
                    aux1++;

                    worksheet.Cell("A" + aux1).SetValue("CANTIDAD ENTREGADAS: " + ds.Tables[0].Rows[0]["CANT_TAR_ENTREGADA"].ToString()).Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
                    worksheet.Range("A" + aux1, "Q" + aux1).Merge();
                    aux1++;

                    worksheet.Cell("A" + aux1).SetValue("CANTIDAD TARJETAS DAÑADAS: " + ds.Tables[0].Rows[0]["CANT_TAR_DANIO"].ToString()).Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
                    worksheet.Range("A" + aux1, "Q" + aux1).Merge();
                    aux1++;

                    worksheet.Cell("A" + aux1).SetValue("OBSERVACIONES: " + ds.Tables[0].Rows[0]["OBSERVACIONES"].ToString()).Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
                    worksheet.Range("A" + aux1, "Q" + aux1).Merge();
                    aux1++;

                    worksheet.Cell("A" + aux1).InsertTable(ds.Tables[1].AsEnumerable());
                    worksheet.Columns().AdjustToContents();
                    workbook.SaveAs(@"" + ruta + "\\"+ sFile + ".xlsx");
                    
                    Response.Redirect("~/printxls.aspx?archivo=" + ruta + "\\"+ sFile + ".xlsx", false);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DESCARGA EXCEL", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DESCARGA EXCEL");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DESCARGA EXCEL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DESCARGA EXCEL");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DESCARGA EXCEL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DESCARGA EXCEL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        txtCodigoDesBusqueda.Text = "";
        divCodigoBusqueda.Visible = false;
        divFechas.Visible = false;

        if (rblTipoBusqueda.SelectedValue == "FEC")
            divFechas.Visible = true;

        if (rblTipoBusqueda.SelectedValue == "COD")
            divCodigoBusqueda.Visible = true;
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sPV_Error, sError;

        try
        {
            DataSet ds = ((new clsAdministracionTarjetas((objGeneral)Session["servidor"])).buquedaDescargasTarjetas(rblTipoBusqueda.SelectedValue, txtFechaInicial.Text,
                                                                                            txtFechaFinal.Text, txtCodigoDesBusqueda.Text.Length == 0 ? "-1" : txtCodigoDesBusqueda.Text, out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdBusquedaDescargas.DataSource = ds.Tables[0];
                    grdBusquedaDescargas.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSQUEDA DESCARGA", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSQUEDA DESCARGA");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSQUEDA DESCARGA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSQUEDA DESCARGA");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSQUEDA DESCARGA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSQUEDA DESCARGA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdBusquedaDescargas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            string mensajeError, etiqueta, codigoDescarga;

            try
            {
                for (int i = 0; i < grdBusquedaDescargas.Rows.Count; i++)
                    grdBusquedaDescargas.Rows[i].BackColor = System.Drawing.Color.White;


                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdBusquedaDescargas.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
                codigoDescarga = ((Label)grdBusquedaDescargas.Rows[rowNum].FindControl("lblNumeroDescargaGRDBD")).Text;

                listaDescargas(codigoDescarga, out mensajeError, out etiqueta);
                if (mensajeError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, etiqueta);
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONA DESCARGA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONA DESCARGA");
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