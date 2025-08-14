using CapaDatosObjetos;
using CapaDeValidacion;
using iTextSharp.text.pdf.codec.wmf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatosTarjetasCredito;
using CapaDeDatosWSMunicipioCuenca;
using System.Diagnostics;
using System.Data.SqlClient;
using System.Runtime.Remoting;
using CapaDatosExtremeMediator.Modelos.Generales;

public partial class TarjetasCredito_TCSolicitudMasivo : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "";
    r2d2 r = new r2d2();

    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_OkButtonPressed);

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            if (((objUsario)Session["usuarios"]).SCodSuc == "0")
            {
                OKMessageBox2.ShowMessage("No se puede ingresar con la sucursal 0 Administración General.");
                return;
            }

            btnGenerar.Enabled = false;

            TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            btnBuscar_Click(null, null);
        }
    }

    void omb_OkButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/Default2.aspx");
    }

    private void generarSecuencia(out string sSecuencia, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sSecuencia = "";
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsProcedimientosTarjetasCredito(objGen)).secuenciaCargaMasiva(out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    sSecuencia = ds.Tables[0].Rows[0]["SECUENCIA"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : SECUENCIA";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : SECUENCIA";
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

            sEtiqueta = "Exception : SECUENCIA";
            sMensajeError = "Ha ocurrido un error al momento de generar la secuencia." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void buscaCabecera(out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            grdDetalle.DataSource = null;
            grdDetalle.DataBind();

            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsProcedimientosTarjetasCredito(objGen)).busquedaCargaMasiva("FE", TxtFechaInicial.Text, txtFechaFinal.Text, "0", ddlEstadosBusca.SelectedValue, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdCabecera.DataSource = ds.Tables[0];
                    grdCabecera.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DATOS CABECERA";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS CABECERA";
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

            sEtiqueta = "Exception : DATOS CABECERA";
            sMensajeError = "Ha ocurrido un error al momento de generar la secuencia." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void buscaDetalle(string numeroCarga, out string sMensajeError, out string sEtiqueta)
    {
        string sError, sPVError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).busquedaCargaMasiva("DE", "01/01/1900", "01/01/1900", numeroCarga, "P", out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdDetalle.DataSource = ds.Tables[0];
                    grdDetalle.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE BD : DATOS DETALLE";
                    sMensajeError = sPVError;

                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS DETALLE";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : DATOS DETALLE";
            sMensajeError = "" + ex;
        }
    }

    private void eliminarCargar(string numeroCarga, string codigoSocio, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;
        string outCodigoSocio;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("C1");
            dt.Columns.Add("C2");
            dt.Columns.Add("C3");
            dt.Columns.Add("C4");
            dt.Columns.Add("C5");
            dt.Columns.Add("C6");
            dt.Columns.Add("C7");
            dt.Columns.Add("C8");
            dt.Columns.Add("C9");
            dt.Columns.Add("C10");
            dt.Columns.Add("C11");
            dt.Columns.Add("C12");
            dt.Columns.Add("C13");

            DataRow dw = dt.NewRow();

            dw["C1"] = codigoSocio;
            dw["C2"] = "2";
            dw["C3"] = "3";
            dw["C4"] = "4";
            dw["C5"] = "5";
            dw["C6"] = "6";
            dw["C7"] = "7";
            dw["C8"] = "8";
            dw["C9"] = "9";
            dw["C10"] = "10";
            dw["C11"] = "11";
            dw["C12"] = "12";
            dw["C13"] = "13";

            dt.Rows.Add(dw);

            objGeneral objGen = (objGeneral)Session["servidor"];

            if ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).guardaCargaMasiva("ELIMINAR", dt, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                            ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                            numeroCarga, out outCodigoSocio, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : ELIMINAR";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : ELIMINAR";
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

            sEtiqueta = "Exception : ELIMINAR";
            sMensajeError = "Ha ocurrido un error al momento de generar la secuencia." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string mensajeError, etiqueta;

        //--NOTA: Se envia el numero de carga y -1 para eliminar toda la carga.
        eliminarCargar(lblNumeroCarga.Text, "-1", out mensajeError, out etiqueta);
        if (mensajeError.Length == 0)
        {
            OKMessageBox1.ShowMessage("La carga se elimino exitosamente.");

            buscaCabecera(out mensajeError, out etiqueta);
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

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        string mensajeError, etiqueta;

        eliminarCargar(lblNumeroCarga.Text, lblCodigoSocio.Text, out mensajeError, out etiqueta);
        if (mensajeError.Length == 0)
        {
            buscaDetalle(lblNumeroCargaDet.Text, out mensajeError, out etiqueta);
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

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("TCSolicitudMasiva.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        try
        {
            string mensajeError, etiqueta, outCodigoSocio, sPV_Error, sError, secuencia;

            DataTable dt;

            if (fUploadArchivo.HasFile)
            {
                (new clsValidacion()).CargarArchivo(fUploadArchivo, "xlsx", r.pathTemp + @"\temp\", out dt, out mensajeError, out etiqueta);
                if (mensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(mensajeError, etiqueta);
                    return;
                }

                generarSecuencia(out secuencia, out mensajeError, out etiqueta);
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

                if ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).guardaCargaMasiva("GRABAR", dt, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                            ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                            secuencia, out outCodigoSocio, out sPV_Error, out sError))
                {
                    if (sPV_Error.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("La información se guardo exitosamente");

                        grdDetalle.DataSource = null;
                        grdDetalle.DataBind();

                        buscaCabecera(out mensajeError, out etiqueta);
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
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
            else
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado ningun archivo...");
            }
        }
        catch (Exception ex)
        {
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

    protected void grdCabecera_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string mensajeError, etiqueta;

        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdCabecera.Rows.Count; i++)
                    grdCabecera.Rows[i].BackColor = System.Drawing.Color.White;

                int numRow = int.Parse(e.CommandArgument.ToString());

                grdCabecera.Rows[numRow].BackColor = System.Drawing.Color.Yellow;
                lblNumeroCargaDet.Text = ((Label)grdCabecera.Rows[numRow].FindControl("lblNumeroCargaGRDCAB")).Text;

                if (((Label)grdCabecera.Rows[numRow].FindControl("lblEstadoGRDCAB")).Text == "P")
                    btnGenerar.Enabled = true;
                else
                    btnGenerar.Enabled = false;

                buscaDetalle(((Label)grdCabecera.Rows[numRow].FindControl("lblNumeroCargaGRDCAB")).Text, out mensajeError, out etiqueta);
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "eliminar_carga")
        {
            try
            {
                for (int i = 0; i < grdCabecera.Rows.Count; i++)
                    grdCabecera.Rows[i].BackColor = System.Drawing.Color.White;

                int numRow = int.Parse(e.CommandArgument.ToString());

                grdCabecera.Rows[numRow].BackColor = System.Drawing.Color.Yellow;

                lblNumeroCarga.Text = ((Label)grdCabecera.Rows[numRow].FindControl("lblNumeroCargaGRDCAB")).Text;

                if (lblNumeroCarga.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe el número de carga.");
                    return;
                }

                SINOMessageBox1.ShowMessage("¿Esta seguro de eliminar al carga seleccionada?");
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CABECERA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CABECERA");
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

    protected void grdDetalle_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar_carga")
        {
            string estado = "";
            try
            {
                for (int i = 0; i < grdDetalle.Rows.Count; i++)
                    grdDetalle.Rows[i].BackColor = System.Drawing.Color.White;

                int numRow = int.Parse(e.CommandArgument.ToString());

                grdDetalle.Rows[numRow].BackColor = System.Drawing.Color.Yellow;

                lblNumeroCarga.Text = ((Label)grdDetalle.Rows[numRow].FindControl("lblNumeroCargaGRDDET")).Text;
                lblCodigoSocio.Text = ((Label)grdDetalle.Rows[numRow].FindControl("lblCodigoSocioGRDDET")).Text;
                estado = ((Label)grdDetalle.Rows[numRow].FindControl("lblEstadoGRDDET")).Text;

                if (estado != "P")
                {
                    OKMessageBox1.ShowMessage("Solo se pueden eliminar solicitudes pendientes.");
                    return;
                }

                if (lblNumeroCarga.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe el número de carga.");
                    return;
                }

                if (lblCodigoSocio.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe el codigo del socio.");
                    return;
                }

                SINOMessageBox2.ShowMessage("¿Esta seguro de eliminar el registro seleccionado?");
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR DETALLE");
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

    protected void btnGenerar_Click(object sender, EventArgs e)
    {
        string sPV_Error, sError, codigoSocio, fechaSolicitud, codigoUsuEjecutivo, numeroCuenta, tipoCobro, cupoSoicitado, bin,
               tipoPago, nombrePlastico, lugarDireccion, direccion, tieneGarante, estadoTC, Observaciones, email, vinculado, numeroCarga = "",
               mensajeError, etiqueta, mensaje = "";

        try
        {
            if (lblNumeroCargaDet.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar un registro para la carga.");
                return;
            }

            for (int i = 0; i < grdDetalle.Rows.Count; i++)
            {
                if (((Label)grdDetalle.Rows[i].FindControl("lblEstadoGRDDET")).Text == "P")
                {
                    numeroCarga = ((Label)grdDetalle.Rows[i].FindControl("lblNumeroCargaGRDDET")).Text;
                    codigoSocio = ((Label)grdDetalle.Rows[i].FindControl("lblCodigoSocioGRDDET")).Text;
                    fechaSolicitud = DateTime.Now.ToString("dd/MM/yyyy");
                    codigoUsuEjecutivo = ((Label)grdDetalle.Rows[i].FindControl("lblCodUsuEjecutivoGRDDET")).Text;
                    numeroCuenta = ((Label)grdDetalle.Rows[i].FindControl("lblNumeroCuentaGRDDET")).Text;
                    tipoCobro = ((Label)grdDetalle.Rows[i].FindControl("lblCodigoTipoCobroGRDDET")).Text;
                    cupoSoicitado = ((Label)grdDetalle.Rows[i].FindControl("lblCupoSolicitadoGRDDET")).Text;
                    bin = ((Label)grdDetalle.Rows[i].FindControl("lblBinGRDDET")).Text;
                    tipoPago = ((Label)grdDetalle.Rows[i].FindControl("lblCodigoTipoPagoGRDDET")).Text;
                    nombrePlastico = ((Label)grdDetalle.Rows[i].FindControl("lblNombrePlasticoPagoGRDDET")).Text;
                    lugarDireccion = ((Label)grdDetalle.Rows[i].FindControl("lblLugarDireccionGRDDET")).Text;
                    direccion = ((Label)grdDetalle.Rows[i].FindControl("lblDireccionGRDDET")).Text;
                    tieneGarante = "N";
                    estadoTC = "P";
                    Observaciones = ((Label)grdDetalle.Rows[i].FindControl("lblObservacionGRDDET")).Text;
                    email = ((Label)grdDetalle.Rows[i].FindControl("lblmailGRDDET")).Text;
                    vinculado = ((Label)grdDetalle.Rows[i].FindControl("lblVinculadoGRDDET")).Text;

                    if ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).generarCargaMasiva(((objUsario)Session["usuarios"]).SCodigoEmp, "NEW", codigoSocio,
                                                                                                fechaSolicitud, codigoUsuEjecutivo, numeroCuenta, tipoCobro, cupoSoicitado, bin, tipoPago,
                                                                                                nombrePlastico, lugarDireccion, direccion, tieneGarante, estadoTC, Observaciones,
                                                                                                ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                                email, vinculado, ((objUsario)Session["usuarios"]).SNombreMaquina, ((objUsario)Session["usuarios"]).SCodigoUser, "4",
                                                                                                out sPV_Error, out sError))
                    {
                        if (sPV_Error.Length != 0)
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                mensaje = mensaje + " CODIGO SOCIO: " + codigoSocio + " - " + sMensajeAUDI;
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
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            mensaje = mensaje + " CODIGO SOCIO: " + codigoSocio + " - " + sMensajeAUDI;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }
                }
            }
            if (mensaje.Length == 0)
            {
                OKMessageBox1.ShowMessage("El proceso se ejecuto exitosamente");

                buscaDetalle(numeroCarga, out mensajeError, out etiqueta);
                if (mensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(mensajeError, etiqueta);
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(mensaje);
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string mensajeError, etiqueta;

        buscaCabecera(out mensajeError, out etiqueta);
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

    protected void lnkDescargarformato_Click(object sender, EventArgs e)
    {
        string rutaArhivo = r.pathTemp + @"\pdfTC\PlantillaCargaMasiva.xlsx";

        Response.Redirect("~/printxls.aspx?archivo=" + rutaArhivo + "");
    }
}