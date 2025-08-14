using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDatosObjetos;
using CapaDeDatosSuministros;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Net;
using CapaDeValidacion;

public partial class Suministros_SumBandejaSolicitudSuministros : System.Web.UI.Page
{
    r2d2 r = new r2d2();

    string sPv_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "SUM_MANT_SUMINISTROS";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;
            DataSet ds;

            BuscarSuministros("CAB", "-1", out sMensajeError, out sEtiqueta);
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

            ListaSuministrosDevolucion("FE", "", "01/01/1900", System.DateTime.Now.ToString("dd/MM/yyyy"), out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                grdDevolucion.DataSource = ds.Tables[0];
                grdDevolucion.DataBind();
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

            lblNumeroGRID.Text = "0";
            TabContainer1.ActiveTabIndex = 0;
            lblNumRowGRDDEV.Text = "0";
        }

    }

    public void BuscarSuministros(string sTipoBusqueda, string sCodigoSolicitud, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsSuministros((objGeneral)Session["servidor"])).ListaSolicitudBadeja(sTipoBusqueda, sCodigoSolicitud, ((objUsario)Session["usuarios"]).SCodigoUser, out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length == 0)
                {
                    if (sTipoBusqueda == "CAB")
                    {
                        grdSolicitud.DataSource = ds.Tables[0];
                        grdSolicitud.DataBind();
                    }

                    if (sTipoBusqueda == "DET")
                    {
                        grdDetalle.DataSource = ds.Tables[0];
                        grdDetalle.DataBind();

                        #region CAMBIOS SUMINISTROS
                        for (int i = 0; i < grdDetalle.Rows.Count; i++)
                            ((TextBox)grdDetalle.Rows[i].FindControl("txtEntregarGRDDET")).Text = ((TextBox)grdDetalle.Rows[i].FindControl("txtCantidadProductoSoliGRDDET")).Text;
                        #endregion

                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : BUSCAR SOLICITUD";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : BUCAR SOLICITUD";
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

            sEtiqueta = "Exception : BUSCAR SOLICITUD";

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    public void ListaSuministrosDevolucion(string sTipoBusqueda, string sSumCodigoDevolucion, string sFechaInicial, string sFechaFinal,
                                           out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        ds = null;

        try
        {
            ds = (new clsSuministros((objGeneral)Session["servidor"])).DevolucionSuministrosBandeja(sTipoBusqueda, sSumCodigoDevolucion,
                                                                               ((objUsario)Session["usuarios"]).SCodigoUser, sFechaInicial, sFechaFinal,
                                                                               out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : LISTA SUMINISTROS DEVOLUCIÓN";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA SUMINISTROS DEVOLUCIÓN";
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

            sEtiqueta = "Exception : LISTA SUMINISTROS DEVOLUCIÓN";


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    public void RecepcionDevolucion(string sTipoBusqueda, string sSumCodigoDevolucion, string sFechaInicial, string sFechaFinal,
                                           out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        ds = null;

        try
        {
            ds = (new clsSuministros((objGeneral)Session["servidor"])).BuscaRecepcionDevolucion(sTipoBusqueda, sSumCodigoDevolucion, ((objUsario)Session["usuarios"]).SCodigoUser, sFechaInicial, sFechaFinal,
                                                                               out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : LISTA RECEPCIÓN DEVOLUCIÓN";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA RECEPCIÓN DEVOLUCIÓN";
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

            sEtiqueta = "Exception : LISTA RECEPCIÓN DEVOLUCIÓN";

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
    protected void grdSolicitud_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            string sMensajeError, sEtiqueta;

            try
            {
                grdSolicitud.Rows[int.Parse(lblNumeroGRID.Text)].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdSolicitud.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumeroGRID.Text = rowNum.ToString();

                lblNumeroSolicitud.Text = ((Label)grdSolicitud.Rows[rowNum].FindControl("lblNumeroSolicitudGRDSOLI")).Text;

                BuscarSuministros("DET", ((Label)grdSolicitud.Rows[rowNum].FindControl("lblNumeroSolicitudGRDSOLI")).Text, out sMensajeError, out sEtiqueta);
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


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR SOLICITUD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR SOLICITUD");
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

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        try
        {
            string sEstado = "", sEstadoEntrega = "", sEstadoCompra = "", sMensajeError, sEtiqueta;
            Decimal sSumaEntregar = 0;

            DataTable dtT = new DataTable();

            dtT.Columns.Add("pv_estado");
            dtT.Columns.Add("pn_cantidad_entregar");
            dtT.Columns.Add("pv_estado_entrega");
            dtT.Columns.Add("pn_cantidad_compra");
            dtT.Columns.Add("pv_estado_compra");
            dtT.Columns.Add("pn_num_registro");
            dtT.Columns.Add("pv_prod_codigo");

            for (int i = 0; i < grdDetalle.Rows.Count; i++)
            {
                if (((TextBox)grdDetalle.Rows[i].FindControl("txtEntregarGRDDET")).Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar la cantidad a entregar.<br>" +
                                              "Suministro: " + ((Label)grdDetalle.Rows[i].FindControl("lblCodigoProductoSoliGRDDET")).Text + " " +
                                                               ((Label)grdDetalle.Rows[i].FindControl("lblDescripcionProductoSoliGRDDET")).Text);
                    return;
                }

                if (((TextBox)grdDetalle.Rows[i].FindControl("txtRealizarCompraGRDDET")).Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar la cantidad para realizar la compra.<br>" +
                                              "Suministro: " + ((Label)grdDetalle.Rows[i].FindControl("lblCodigoProductoSoliGRDDET")).Text + " " +
                                                               ((Label)grdDetalle.Rows[i].FindControl("lblDescripcionProductoSoliGRDDET")).Text);
                    return;
                }


                if (Convert.ToDecimal(((TextBox)grdDetalle.Rows[i].FindControl("txtEntregarGRDDET")).Text) > Convert.ToDecimal(((TextBox)grdDetalle.Rows[i].FindControl("txtCantidadProductoSoliGRDDET")).Text))
                {
                    OKMessageBox1.ShowMessage("La cantidad a entregar es mayor a la catidad requerida.<br>" +
                                              "Cantidad Requerida: " + ((TextBox)grdDetalle.Rows[i].FindControl("txtCantidadProductoSoliGRDDET")).Text + "<br>" +
                                              "Cantidad a Entregar: " + ((TextBox)grdDetalle.Rows[i].FindControl("txtEntregarGRDDET")).Text + "<br>" +
                                              "Suministro: " + ((Label)grdDetalle.Rows[i].FindControl("lblCodigoProductoSoliGRDDET")).Text + " " +
                                                               ((Label)grdDetalle.Rows[i].FindControl("lblDescripcionProductoSoliGRDDET")).Text);
                    return;
                }

                if (Convert.ToDecimal(((TextBox)grdDetalle.Rows[i].FindControl("txtRealizarCompraGRDDET")).Text) > Convert.ToDecimal(((TextBox)grdDetalle.Rows[i].FindControl("txtCantidadProductoSoliGRDDET")).Text))
                {
                    OKMessageBox1.ShowMessage("La cantidad para realizar la compra es mayor a la catidad requerida.<br>" +
                                              "Cantidad Requerida: " + ((TextBox)grdDetalle.Rows[i].FindControl("txtCantidadProductoSoliGRDDET")).Text + "<br>" +
                                              "Cantidad para Realizar Compra: " + ((TextBox)grdDetalle.Rows[i].FindControl("txtRealizarCompraGRDDET")).Text + "<br>" +
                                              "Suministro: " + ((Label)grdDetalle.Rows[i].FindControl("lblCodigoProductoSoliGRDDET")).Text + " " +
                                                               ((Label)grdDetalle.Rows[i].FindControl("lblDescripcionProductoSoliGRDDET")).Text);
                    return;
                }

                if (Convert.ToDecimal(((TextBox)grdDetalle.Rows[i].FindControl("txtEntregarGRDDET")).Text) >
                    Convert.ToDecimal(((Label)grdDetalle.Rows[i].FindControl("lblStockProductoSoliGRDDET")).Text))
                {
                    OKMessageBox1.ShowMessage("No dispone la cantidad de " + ((TextBox)grdDetalle.Rows[i].FindControl("txtEntregarGRDDET")).Text + " en stock.<br>" +
                                              "Cantidad Disponible: " + ((Label)grdDetalle.Rows[i].FindControl("lblStockProductoSoliGRDDET")).Text + "<br>" +
                                              "Producto: " + ((Label)grdDetalle.Rows[i].FindControl("lblCodigoProductoSoliGRDDET")).Text + " " + ((Label)grdDetalle.Rows[i].FindControl("lblDescripcionProductoSoliGRDDET")).Text);
                    return;
                }

                sSumaEntregar = Convert.ToDecimal(((TextBox)grdDetalle.Rows[i].FindControl("txtRealizarCompraGRDDET")).Text) + Convert.ToDecimal(((TextBox)grdDetalle.Rows[i].FindControl("txtEntregarGRDDET")).Text);

                if (sSumaEntregar > Convert.ToDecimal(((TextBox)grdDetalle.Rows[i].FindControl("txtCantidadProductoSoliGRDDET")).Text))
                {
                    OKMessageBox1.ShowMessage("No se puede superar la cantidad requerida.<br>" +
                                              "Suministro: " + ((Label)grdDetalle.Rows[i].FindControl("lblCodigoProductoSoliGRDDET")).Text + " " +
                                                               ((Label)grdDetalle.Rows[i].FindControl("lblDescripcionProductoSoliGRDDET")).Text);
                    return;
                }


                if (int.Parse(((TextBox)grdDetalle.Rows[i].FindControl("txtEntregarGRDDET")).Text) != 0 || int.Parse(((TextBox)grdDetalle.Rows[i].FindControl("txtRealizarCompraGRDDET")).Text) != 0)
                    sEstado = "T";//--TRAMITADO
                else
                    sEstado = "N";//--NEGADO


                if (int.Parse(((TextBox)grdDetalle.Rows[i].FindControl("txtEntregarGRDDET")).Text) != 0)
                    sEstadoEntrega = "P";
                else
                    sEstadoEntrega = "";


                if (int.Parse(((TextBox)grdDetalle.Rows[i].FindControl("txtRealizarCompraGRDDET")).Text) != 0)
                    sEstadoCompra = "C";
                else
                    sEstadoCompra = "";


                DataRow dw = dtT.NewRow();

                dw["pv_estado"] = sEstado;
                dw["pn_cantidad_entregar"] = ((TextBox)grdDetalle.Rows[i].FindControl("txtEntregarGRDDET")).Text;
                dw["pv_estado_entrega"] = sEstadoEntrega;
                dw["pn_cantidad_compra"] = ((TextBox)grdDetalle.Rows[i].FindControl("txtRealizarCompraGRDDET")).Text;
                dw["pv_estado_compra"] = sEstadoCompra;
                dw["pn_num_registro"] = ((Label)grdDetalle.Rows[i].FindControl("lblNumeroRegistroGRDDET")).Text;
                dw["pv_prod_codigo"] = ((Label)grdDetalle.Rows[i].FindControl("lblCodigoProductoSoliGRDDET")).Text;

                dtT.Rows.Add(dw);
            }

            if (lblNumeroSolicitud.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado ninguna solicitud para guardar el detalle...");
                return;
            }

            if ((new clsSuministros((objGeneral)Session["servidor"])).ActualizaDetalleSuminitros(lblNumeroSolicitud.Text, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                       ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SNombreMaquina, dtT,
                                                                       out sPv_Error, out sError))
            {
                if (sPv_Error.Length == 0)
                {
                    BuscarSuministros("DET", lblNumeroSolicitud.Text, out sMensajeError, out sEtiqueta);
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

                    BuscarSuministros("CAB", "-1", out sMensajeError, out sEtiqueta);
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

                    OKMessageBox1.ShowMessage("El detalle se ha guardado exitosamente...");
                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DETALLE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR DETALLE");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR DETALLE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR DETALLE");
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


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR DETALLE", ex.Message + " - " + sPv_Error + " - " + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR DETALLE");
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
        SINOMessageBox1.ShowMessage("¿Esta seguro de guardar la información?");
    }

    protected void btnVerifaExistencia_Click(object sender, EventArgs e)
    {
        btnGuardar.Enabled = true;
        try
        {
            for (int i = 0; i < grdDetalle.Rows.Count; i++)
            {
                if (Convert.ToDecimal(((TextBox)grdDetalle.Rows[i].FindControl("txtEntregarGRDDET")).Text) > Convert.ToDecimal(((TextBox)grdDetalle.Rows[i].FindControl("txtCantidadProductoSoliGRDDET")).Text))
                {
                    btnGuardar.Enabled = false;
                    OKMessageBox1.ShowMessage("La cantidad a entregar es mayor a la catidad requerida.<br>" +
                                              "Cantidad Requerida: " + ((TextBox)grdDetalle.Rows[i].FindControl("txtCantidadProductoSoliGRDDET")).Text + "<br>" +
                                              "Cantidad a Entregar: " + ((TextBox)grdDetalle.Rows[i].FindControl("txtEntregarGRDDET")).Text + "<br>" +
                                              "Suministro: " + ((Label)grdDetalle.Rows[i].FindControl("lblCodigoProductoSoliGRDDET")).Text + " " +
                                                               ((Label)grdDetalle.Rows[i].FindControl("lblDescripcionProductoSoliGRDDET")).Text);
                    return;
                }

                if (Convert.ToDecimal(((TextBox)grdDetalle.Rows[i].FindControl("txtRealizarCompraGRDDET")).Text) > Convert.ToDecimal(((TextBox)grdDetalle.Rows[i].FindControl("txtCantidadProductoSoliGRDDET")).Text))
                {
                    btnGuardar.Enabled = false;
                    OKMessageBox1.ShowMessage("La cantidad para realizar la compra es mayor a la catidad requerida.<br>" +
                                              "Cantidad Requerida: " + ((Label)grdDetalle.Rows[i].FindControl("txtCantidadProductoSoliGRDDET")).Text + "<br>" +
                                              "Cantidad para Realizar Compra: " + ((TextBox)grdDetalle.Rows[i].FindControl("txtRealizarCompraGRDDET")).Text + "<br>" +
                                              "Suministro: " + ((Label)grdDetalle.Rows[i].FindControl("lblCodigoProductoSoliGRDDET")).Text + " " +
                                                               ((Label)grdDetalle.Rows[i].FindControl("lblDescripcionProductoSoliGRDDET")).Text);
                    return;
                }

                if (Convert.ToDecimal(((TextBox)grdDetalle.Rows[i].FindControl("txtEntregarGRDDET")).Text) >
                    Convert.ToDecimal(((Label)grdDetalle.Rows[i].FindControl("lblStockProductoSoliGRDDET")).Text))
                {
                    btnGuardar.Enabled = false;
                    OKMessageBox1.ShowMessage("No dispone la cantidad de " + ((TextBox)grdDetalle.Rows[i].FindControl("txtEntregarGRDDET")).Text + " en stock.<br>" +
                                              "Cantidad Disponible: " + ((Label)grdDetalle.Rows[i].FindControl("lblStockProductoSoliGRDDET")).Text + "<br>" +
                                              "Producto: " + ((Label)grdDetalle.Rows[i].FindControl("lblCodigoProductoSoliGRDDET")).Text + " " + ((Label)grdDetalle.Rows[i].FindControl("lblDescripcionProductoSoliGRDDET")).Text);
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



            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : EXISTENCIA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : EXISTENCIA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdDevolucion_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds = null;

        if (e.CommandName == "detalle")
        {
            try
            {
                grdDevolucion.Rows[int.Parse(lblNumRowGRDDEV.Text)].BackColor = System.Drawing.Color.White;

                int sNumROW = int.Parse(e.CommandArgument.ToString());

                lblNumRowGRDDEV.Text = sNumROW.ToString();
                lblCodigoDevolucion.Text = ((Label)grdDevolucion.Rows[sNumROW].FindControl("lblCodigoDevolucionSumiGRDRECSUM")).Text;
                lblUsuarioDevuelve.Text = ((Label)grdDevolucion.Rows[sNumROW].FindControl("lblCodigoUsuarioDevuelveGRDRECSUM")).Text + " " +
                                          ((Label)grdDevolucion.Rows[sNumROW].FindControl("lblNombreUsuarioDevuelveGRDRECSUM")).Text;
                lblSucursalDevuelve.Text = ((Label)grdDevolucion.Rows[sNumROW].FindControl("lblCodigoSucursalDevuelveGRDRECSUM")).Text + " " +
                                           ((Label)grdDevolucion.Rows[sNumROW].FindControl("lblNombreSucursalDevuelveGRDRECSUM")).Text;
                lblObservacionesDevuelve.Text = ((Label)grdDevolucion.Rows[sNumROW].FindControl("lblObservacionesGRDRECSUM")).Text;

                lblCodigoSubdestino.Text = ((Label)grdDevolucion.Rows[sNumROW].FindControl("lblCodigoSubDestinoGRDRECSUM")).Text;

                ListaSuministrosDevolucion("CD", ((Label)grdDevolucion.Rows[sNumROW].FindControl("lblCodigoDevolucionSumiGRDRECSUM")).Text, "01/01/1900", "01/01/1900", out ds, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    grdDetalleDevolucion.DataSource = ds.Tables[0];
                    grdDetalleDevolucion.DataBind();

                    chkDevolverTodo.Checked = true;
                    chkDevolverTodo_CheckedChanged(null, null);
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                }

                grdDevolucion.Rows[sNumROW].BackColor = System.Drawing.Color.Yellow;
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


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR DEVOLUCION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR DEVOLUCION");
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

    protected void chkDevolverTodo_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            for (int i = 0; i < grdDetalleDevolucion.Rows.Count; i++)
            {
                if (chkDevolverTodo.Checked == true)
                {
                    ((TextBox)grdDetalleDevolucion.Rows[i].FindControl("txtCantidadRecibeDETREGRD")).Enabled = false;
                    ((TextBox)grdDetalleDevolucion.Rows[i].FindControl("txtCantidadRecibeDETREGRD")).Text = ((Label)grdDetalleDevolucion.Rows[i].FindControl("lblCantidadDETREGRD")).Text;

                }
                else
                {
                    ((TextBox)grdDetalleDevolucion.Rows[i].FindControl("txtCantidadRecibeDETREGRD")).Enabled = true;
                    ((TextBox)grdDetalleDevolucion.Rows[i].FindControl("txtCantidadRecibeDETREGRD")).Text = "0";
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


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR TODO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR TODO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnValidarCantidad_Click(object sender, EventArgs e)
    {
        btnRecibir.Enabled = true;
        try
        {
            for (int i = 0; i < grdDetalleDevolucion.Rows.Count; i++)
            {
                if (Convert.ToDecimal(((TextBox)grdDetalleDevolucion.Rows[i].FindControl("txtCantidadRecibeDETREGRD")).Text) > Convert.ToDecimal(((Label)grdDetalleDevolucion.Rows[i].FindControl("lblCantidadDETREGRD")).Text))
                {
                    btnRecibir.Enabled = false;
                    OKMessageBox1.ShowMessage("La cantidad que recibe no puede ser mayor a la cantidad de la devolución" + "<br>" +
                                              "Producto: " + ((Label)grdDetalleDevolucion.Rows[i].FindControl("lblCodigoRecepcionGRD")).Text + " " +
                                                             ((Label)grdDetalleDevolucion.Rows[i].FindControl("lblNombreProductoDETREGRD")).Text);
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


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VALIDAR CANTIDAD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VALIDAR CANTIDAD");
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
        string sMensajeError, sEtiqueta;
        DataSet ds = null;

        btnRecibir.Enabled = true;
        chkDevolverTodo.Enabled = true;
        grdDetalleDevolucion.Visible = true;
        grdDetalleRecepDev.Visible = false;

        lblCodigoDevolucion.Text = null;
        lblUsuarioDevuelve.Text = null;
        lblSucursalDevuelve.Text = null;
        lblObservacionesDevuelve.Text = null;
        txtObservacionesRecepcion.Text = null;

        ListaSuministrosDevolucion("FE", "", "01/01/1900", System.DateTime.Now.ToString("dd/MM/yyyy"), out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            grdDevolucion.DataSource = ds.Tables[0];
            grdDevolucion.DataBind();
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

        lblNumRowGRDDEV.Text = "0";
    }

    protected void btnRecibir_Click(object sender, EventArgs e)
    {
        Decimal sTotalIngresos = 0;
        string sCodigoDocumentoIngreso = "";
        try
        {
            if (lblCodigoDevolucion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el codigo de la devolución verifique la información...");
                return;
            }

            if (txtObservacionesRecepcion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones...");
                return;
            }

            DataTable dtT = new DataTable();

            dtT.Columns.Add("PROD_CODIGO");
            dtT.Columns.Add("CANTIDAD");
            dtT.Columns.Add("COSTO");
            dtT.Columns.Add("TOTAL");

            for (int i = 0; i < grdDetalleDevolucion.Rows.Count; i++)
            {
                DataRow dw = dtT.NewRow();

                dw["PROD_CODIGO"] = ((Label)grdDetalleDevolucion.Rows[i].FindControl("lblCodigoRecepcionGRD")).Text;
                dw["CANTIDAD"] = ((TextBox)grdDetalleDevolucion.Rows[i].FindControl("txtCantidadRecibeDETREGRD")).Text;
                dw["COSTO"] = ((Label)grdDetalleDevolucion.Rows[i].FindControl("lblCostoUnitarioDETREGRD")).Text;
                dw["TOTAL"] = Convert.ToDecimal(Convert.ToDecimal(((TextBox)grdDetalleDevolucion.Rows[i].FindControl("txtCantidadRecibeDETREGRD")).Text) * Convert.ToDecimal(((Label)grdDetalleDevolucion.Rows[i].FindControl("lblCostoUnitarioDETREGRD")).Text)).ToString();

                sTotalIngresos = sTotalIngresos + Convert.ToDecimal(Convert.ToDecimal(((TextBox)grdDetalleDevolucion.Rows[i].FindControl("txtCantidadRecibeDETREGRD")).Text) * Convert.ToDecimal(((Label)grdDetalleDevolucion.Rows[i].FindControl("lblCostoUnitarioDETREGRD")).Text));

                dtT.Rows.Add(dw);
            }


            if (lblCodigoSubdestino.Text == "S")//--Cuando es de socios
            {

                if ((new clsSuministros((objGeneral)Session["servidor"])).RecibirDevolucionSocios(((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                     ((objUsario)Session["usuarios"]).SCodigoUser, "S", "S",
                                                                      ((objUsario)Session["usuarios"]).SNombreMaquina, lblCodigoDevolucion.Text,
                                                                     "R", txtObservacionesRecepcion.Text, dtT, out sPv_Error, out sError))
                {
                    if (sPv_Error.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("La recepción se realizó exitosamente...");
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sPv_Error, "MENSAJE BD : RECIBIR DEVOLUCIÓN");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : RECIBIR DEVOLUCIÓN");
                }
            }
            else
            {
                if ((new clsSuministros((objGeneral)Session["servidor"])).RecibirDevolucion(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                         ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                         ((objUsario)Session["usuarios"]).SCodigoUser, "NEW", "INGRESO POR DEVOLUCION", "04",
                                                                         System.DateTime.Now.ToString("dd/MM/yyyy"), "Ingreso por devolucion de la Sucursal: " + ((objUsario)Session["usuarios"]).SCodSuc + " " + ((objUsario)Session["usuarios"]).SNomSuc + " Devolucion # " + lblCodigoDevolucion.Text,
                                                                         sTotalIngresos.ToString(), ((objUsario)Session["usuarios"]).SNombreMaquina, lblCodigoDevolucion.Text,
                                                                         out sCodigoDocumentoIngreso, "R", txtObservacionesRecepcion.Text, dtT, out sPv_Error, out sError))
                {
                    if (sPv_Error.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("La recepción se realizó exitosamente...");
                    }
                    else
                    {

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : RECIBIR DEVOLUCIÓN", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : RECIBIR DEVOLUCIÓN");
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

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : RECIBIR DEVOLUCIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RECIBIR DEVOLUCIÓN");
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RECIBIR DEVOLUCIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RECIBIR DEVOLUCIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscarRecepDev_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "PopupSumBuscaRecepcionDevolucion.aspx");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayBR()";
        ModalPopupExtender1.OnCancelScript = "CancelarBR()";
        ModalPopupExtender1.Show();
    }

    protected void txtCodigoRecepcionDev_TextChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds = null;

        lblCodigoDevolucion.Text = txtCodigoRecepcionDev.Text;
        RecepcionDevolucion("CD", lblCodigoDevolucion.Text, "01/01/1900", "01/01/1900", out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            if (ds.Tables[0].Rows.Count != 0)
            {
                lblUsuarioDevuelve.Text = ds.Tables[0].Rows[0]["codigo_usuario"].ToString() + " " + ds.Tables[0].Rows[0]["nombre_usuario"].ToString();
                lblSucursalDevuelve.Text = ds.Tables[0].Rows[0]["codigo_sucursal"].ToString() + " " + ds.Tables[0].Rows[0]["descripcion_sucursal"].ToString();
                lblObservacionesDevuelve.Text = ds.Tables[0].Rows[0]["observaciones"].ToString();
                txtObservacionesRecepcion.Text = ds.Tables[0].Rows[0]["observaciones_recep_dev"].ToString();

                grdDetalleRecepDev.DataSource = ds.Tables[1];
                grdDetalleRecepDev.DataBind();

                btnRecibir.Enabled = false;
                chkDevolverTodo.Enabled = false;
                grdDetalleDevolucion.Visible = false;
            }
            else
            {
                OKMessageBox1.ShowMessage("No se ha encontrado ningun registro...");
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

    public class PDFFooter : PdfPageEventHelper
    {
        // This is the contentbyte object of the writer
        PdfContentByte cb, img;
        // we will put the final number of pages in a template
        PdfTemplate template;
        // this is the BaseFont we are going to use for the header / footer
        BaseFont bf = null;
        // This keeps track of the creation time
        DateTime PrintTime = DateTime.Now;
        #region Properties
        private string _Title;
        public string Title
        {
            get { return _Title; }
            set { _Title = value; }
        }

        private string _HeaderLeft;
        public string HeaderLeft
        {
            get { return _HeaderLeft; }
            set { _HeaderLeft = value; }
        }
        private string _HeaderRight;
        public string HeaderRight
        {
            get { return _HeaderRight; }
            set { _HeaderRight = value; }
        }
        private Font _HeaderFont;
        public Font HeaderFont
        {
            get { return _HeaderFont; }
            set { _HeaderFont = value; }
        }
        private Font _FooterFont;
        public Font FooterFont
        {
            get { return _FooterFont; }
            set { _FooterFont = value; }
        }
        #endregion
        // write on top of document
        public override void OnOpenDocument(PdfWriter writer, Document document)
        {
            try
            {
                PrintTime = DateTime.Now;
                bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                cb = writer.DirectContent;
                template = cb.CreateTemplate(50, 50);
            }
            catch (DocumentException de)
            {
            }
            catch (System.IO.IOException ioe)
            {
            }

        }

        // write on start of each page
        public override void OnStartPage(PdfWriter writer, Document Doc)
        {
            base.OnStartPage(writer, Doc);
            Rectangle pageSize = Doc.PageSize;

            if (HeaderLeft + HeaderRight != string.Empty)
            {
                PdfPTable HeaderTable = new PdfPTable(2);
                HeaderTable.DefaultCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                HeaderTable.TotalWidth = pageSize.Width - 80;
                HeaderTable.SetWidthPercentage(new float[] { 45, 45 }, pageSize);

                PdfPCell HeaderLeftCell = new PdfPCell(new Phrase(8, HeaderLeft, HeaderFont));
                HeaderLeftCell.Padding = 5;
                HeaderLeftCell.PaddingBottom = 8;
                HeaderLeftCell.BorderWidthRight = 0;
                HeaderTable.AddCell(HeaderLeftCell);
                PdfPCell HeaderRightCell = new PdfPCell(new Phrase(8, HeaderRight, HeaderFont));
                HeaderRightCell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                HeaderRightCell.Padding = 5;
                HeaderRightCell.PaddingBottom = 8;
                HeaderRightCell.BorderWidthLeft = 0;
                HeaderTable.AddCell(HeaderRightCell);
                cb.SetRGBColorFill(0, 0, 0);
                HeaderTable.WriteSelectedRows(0, -1, pageSize.GetLeft(40), pageSize.GetTop(50), cb);
            }
        }

        // write on end of each page
        int cont, suma;
        public override void OnEndPage(PdfWriter writer, Document Doc)
        {
            //******************NUMERACION  DE PAGINAS*************************
            r2d2 rRuta = new r2d2();
            base.OnEndPage(writer, Doc);
            int pageN = writer.PageNumber;
            String text = "Pagina " + pageN + " de ";
            float len = bf.GetWidthPoint(text, 8);
            Rectangle pageSize = Doc.PageSize;
            cb.SetRGBColorFill(100, 100, 100);
            cb.BeginText();
            cb.SetFontAndSize(bf, 8);
            cb.SetTextMatrix(pageSize.GetRight(100), pageSize.GetBottom(30));
            cb.ShowText(text);
            cb.EndText();
            cb.AddTemplate(template, pageSize.GetRight(100) + len, pageSize.GetBottom(30));

            //********************FIN NUMERACION DE PAGINA************************************

            //********************DATOS CABECERA**********************************************

            ///   PARA IMAGEN EN CABECERA
            Rectangle page = Doc.PageSize;
            // Step 2 - create two column table;
            PdfPTable head = new PdfPTable(1);
            head.TotalWidth = page.Width / 8;

            //*****PRODUCCION
            PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(rRuta.pathTemp + @"\imagenes\CreaLogo.png"), true);
            imghead.HorizontalAlignment = Element.ALIGN_RIGHT;

            imghead.Border = Rectangle.NO_BORDER;
            head.AddCell(imghead);

            head.WriteSelectedRows(0, -1, page.Width / 8, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);

            //*************************FIN DATOS CABECERA*********************************************
        }

        //write on close of document
        public override void OnCloseDocument(PdfWriter writer, Document document)
        {
            //base.OnCloseDocument(writer, document);
            base.OnCloseDocument(writer, document);
            template.BeginText();
            template.SetFontAndSize(bf, 8);
            template.SetTextMatrix(0, 0);
            template.ShowText("" + (writer.PageNumber - 1));
            template.EndText();

        }
    }

    protected void btnImprimirDev_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds = null;

        try
        {
            if (lblCodigoDevolucion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede imprimir debido a que no existe el código de la devolución...");
                return;
            }

            RecepcionDevolucion("CD", lblCodigoDevolucion.Text, "01/01/1900", "01/01/1900", out ds, out sMensajeError, out sEtiqueta);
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

            //---INICIO PDF
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\RecepcionDevolucion_" + sIP + "-" + lblCodigoDevolucion.Text + ".pdf";

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(30.0f, 30.0f, 60f, 30f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            writer.PageEvent = new PDFFooter();

            Doc.Open();

            Chunk Titulo = new Chunk("DEVOLUCIÓN DE SUMINISTROS", FontFactory.GetFont("Verdana", 14, Font.BOLD));
            Paragraph pTitulo3 = new Paragraph();
            pTitulo3.Alignment = Element.ALIGN_CENTER;
            pTitulo3.Add(Titulo);
            Doc.Add(pTitulo3);

            Chunk NroRecepcion = new Chunk("NÚMERO:" + ds.Tables[0].Rows[0]["sum_codigo_devolucion"].ToString(), FontFactory.GetFont("Verdana", 12, Font.BOLD));
            Paragraph pRecep3 = new Paragraph();
            pRecep3.Alignment = Element.ALIGN_CENTER;
            pRecep3.Add(NroRecepcion);
            Doc.Add(pRecep3);

            //----DATOS USUARIO ORIGEN
            PdfPTable tDetInfUsuOri = new PdfPTable(2);
            tDetInfUsuOri.WidthPercentage = 100;
            tDetInfUsuOri.TotalWidth = page.Width - 90;
            tDetInfUsuOri.HorizontalAlignment = 0;
            float[] widthstDetInfUsuOri = new float[] { .1f, .3f };
            tDetInfUsuOri.SetWidths(widthstDetInfUsuOri);

            try
            {
                Font LetTitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font LetNormal = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                PdfPCell celd01 = new PdfPCell(new Phrase("Usuario:", LetTitulos));
                celd01.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd01.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetInfUsuOri.AddCell(celd01);

                PdfPCell celd02 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["codigo_usuario"].ToString() + " " + ds.Tables[0].Rows[0]["nombre_usuario"].ToString(), LetNormal));
                celd02.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd02.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetInfUsuOri.AddCell(celd02);
                //----

                //----
                PdfPCell celd03 = new PdfPCell(new Phrase("Sucursal:", LetTitulos));
                celd03.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd03.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetInfUsuOri.AddCell(celd03);

                PdfPCell celd04 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["codigo_sucursal"].ToString() + " " + ds.Tables[0].Rows[0]["descripcion_sucursal"].ToString(), LetNormal));
                celd04.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd04.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetInfUsuOri.AddCell(celd04);
                //----

                //----
                PdfPCell celd05 = new PdfPCell(new Phrase("Fecha:", LetTitulos));
                celd05.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd05.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetInfUsuOri.AddCell(celd05);

                PdfPCell celd06 = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_devolucion"].ToString()).ToString("dd/MM/yyyy"), LetNormal));
                celd06.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd06.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetInfUsuOri.AddCell(celd06);
                //----

                //----
                PdfPCell celd07 = new PdfPCell(new Phrase("Motivo:", LetTitulos));
                celd07.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd07.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetInfUsuOri.AddCell(celd07);

                PdfPCell celd08 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["observaciones"].ToString(), LetNormal));
                celd08.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd08.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetInfUsuOri.AddCell(celd08);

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


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR USUARIO ORIGEN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR USUARIO ORIGEN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            //----DATOS USUARIO DESTINO
            PdfPTable tDetInfUsuDest = new PdfPTable(2);
            tDetInfUsuDest.WidthPercentage = 100;
            tDetInfUsuDest.TotalWidth = page.Width - 90;
            tDetInfUsuDest.HorizontalAlignment = 0;
            float[] widthstDetInfUsuDest = new float[] { .1f, .3f };
            tDetInfUsuDest.SetWidths(widthstDetInfUsuDest);

            try
            {
                Font LetTitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font LetNormal = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                PdfPCell celd01 = new PdfPCell(new Phrase("Usuario:", LetTitulos));
                celd01.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd01.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetInfUsuDest.AddCell(celd01);

                PdfPCell celd02 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["Codigo_Usu_Recep_Dev"].ToString() + " " + ds.Tables[0].Rows[0]["nombre_usuario_recep"].ToString(), LetNormal));
                celd02.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd02.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetInfUsuDest.AddCell(celd02);
                //----

                //----
                PdfPCell celd03 = new PdfPCell(new Phrase("Sucursal:", LetTitulos));
                celd03.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd03.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetInfUsuDest.AddCell(celd03);

                PdfPCell celd04 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["codigo_suc_recep_dev"].ToString() + " " + ds.Tables[0].Rows[0]["sucursal_recep"].ToString(), LetNormal));
                celd04.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd04.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetInfUsuDest.AddCell(celd04);
                //----

                //----
                PdfPCell celd05 = new PdfPCell(new Phrase("Fecha:", LetTitulos));
                celd05.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd05.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetInfUsuDest.AddCell(celd05);

                PdfPCell celd06 = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_sis_recep_dev"].ToString()).ToString("dd/MM/yyyy"), LetNormal));
                celd06.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd06.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetInfUsuDest.AddCell(celd06);
                //----

                //----
                PdfPCell celd07 = new PdfPCell(new Phrase("Observación:", LetTitulos));
                celd07.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd07.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetInfUsuDest.AddCell(celd07);

                PdfPCell celd08 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["observaciones_recep_dev"].ToString(), LetNormal));
                celd08.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd08.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetInfUsuDest.AddCell(celd08);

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



                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR USUARIO ORIGEN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR USUARIO ORIGEN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            try
            {
                Font LetTitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font LetNormal = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);

                //**************DATOS CABECERA************************
                PdfPTable DatCab = new PdfPTable(2);
                DatCab.WidthPercentage = 100;
                DatCab.TotalWidth = page.Width - 60;
                DatCab.LockedWidth = true;
                DatCab.HorizontalAlignment = 0;
                float[] widthstDatCred = new float[] { .3f, .3f };
                DatCab.SetWidths(widthstDatCred);
                DatCab.SpacingBefore = 10f;

                //---------------
                PdfPCell celd01 = new PdfPCell(new Phrase("USUARIO ORIGEN", LetTitulos));
                celd01.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd01.HorizontalAlignment = Element.ALIGN_CENTER;
                DatCab.AddCell(celd01);

                PdfPCell celd02 = new PdfPCell(new Phrase("USUARIO DESTINO", LetNormal));
                celd02.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd02.HorizontalAlignment = Element.ALIGN_CENTER;
                DatCab.AddCell(celd02);
                //-----

                //-----
                PdfPCell celda = new PdfPCell((tDetInfUsuOri));
                celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celda.HorizontalAlignment = Element.ALIGN_CENTER;
                celda.BorderWidth = 1f;
                DatCab.AddCell(celda);
                //-----

                //-----
                PdfPCell celda1 = new PdfPCell((tDetInfUsuDest));
                celda1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celda1.HorizontalAlignment = Element.ALIGN_CENTER;
                celda1.BorderWidth = 1f;
                DatCab.AddCell(celda1);

                Doc.Add(DatCab);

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



                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR CABECERA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR CABECERA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            //-----CABECERA DETALLE--
            try
            {
                Font TituloCabDet = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
                Font SubtitulosCabDet = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);

                PdfPTable tDetCab = new PdfPTable(3);
                tDetCab.WidthPercentage = 100;
                tDetCab.TotalWidth = page.Width - 90;
                tDetCab.HorizontalAlignment = 0;
                float[] widthstDetComp = new float[] { .1f, .3f, .1f };
                tDetCab.SetWidths(widthstDetComp);
                tDetCab.SpacingBefore = 10f;

                PdfPCell celd1Det = new PdfPCell(new Phrase("Código" + "\n", SubtitulosCabDet));
                celd1Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetCab.AddCell(celd1Det);

                PdfPCell celd2Det = new PdfPCell(new Phrase("Descripción" + "\n", SubtitulosCabDet));
                celd2Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd2Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetCab.AddCell(celd2Det);

                PdfPCell celd3Det = new PdfPCell(new Phrase("Cantidad" + "\n", SubtitulosCabDet));
                celd3Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd3Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetCab.AddCell(celd3Det);

                Doc.Add(tDetCab);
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR CABECERA DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR CABECERA DETALLE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            PdfPTable tRecuadro = new PdfPTable(1);
            tRecuadro.WidthPercentage = 100;
            tRecuadro.TotalWidth = page.Width - 90;
            float[] widthstRecuadro = new float[] { .3f };
            tRecuadro.SetWidths(widthstRecuadro);

            //---DATAS DETALLE---
            try
            {
                Font LetraContenido = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                PdfPTable tDetInf = new PdfPTable(3);
                tDetInf.WidthPercentage = 100;
                tDetInf.TotalWidth = page.Width - 90;
                tDetInf.HorizontalAlignment = 0;
                float[] widthstDetInfComp = new float[] { .1f, .3f, .1f };
                tDetInf.SetWidths(widthstDetInfComp);

                for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                {
                    PdfPCell celd1Det = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["prod_codigo"].ToString(), LetraContenido));
                    celd1Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd1Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInf.AddCell(celd1Det);

                    PdfPCell celd2Det = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["prod_descripcion"].ToString(), LetraContenido));
                    celd2Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2Det.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetInf.AddCell(celd2Det);

                    PdfPCell celd3Det = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["cantidad_recep_dev"].ToString(), LetraContenido));
                    celd3Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd3Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInf.AddCell(celd3Det);
                }

                PdfPCell celda = new PdfPCell((tDetInf));
                celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celda.HorizontalAlignment = Element.ALIGN_CENTER;
                celda.BorderWidth = 1f;
                tRecuadro.AddCell(celda);

                Doc.Add(tRecuadro);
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



                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR  DETALLE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            //---FIRMAS---
            try
            {
                Font LetraFirmas = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);

                PdfPTable tFirmas = new PdfPTable(2);
                tFirmas.WidthPercentage = 100;
                tFirmas.TotalWidth = page.Width - 120;
                tFirmas.HorizontalAlignment = 0;
                float[] widthstFirmasComp = new float[] { .2f, .2f };
                tFirmas.SetWidths(widthstFirmasComp);
                tFirmas.SpacingBefore = 10f;

                PdfPCell celd1Fir1 = new PdfPCell(new Phrase("\n\n" + "______________________________" + "\n"
                                                                       + "ENTREGA" + "\n"
                                                                       + ds.Tables[0].Rows[0]["nombre_usuario"].ToString(), LetraFirmas));
                celd1Fir1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1Fir1.HorizontalAlignment = Element.ALIGN_CENTER;
                tFirmas.AddCell(celd1Fir1);

                PdfPCell celd1Fir2 = new PdfPCell(new Phrase("\n\n" + "______________________________" + "\n"
                                                                       + "RECIBE" + "\n"
                                                                       + ds.Tables[0].Rows[0]["nombre_usuario_recep"].ToString(), LetraFirmas));
                celd1Fir2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1Fir2.HorizontalAlignment = Element.ALIGN_CENTER;
                tFirmas.AddCell(celd1Fir2);

                Doc.Add(tFirmas);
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



                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR FIRMAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR FIRMAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            Doc.Close();
            string path = fic;
            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";

                Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                Response.TransmitFile(path);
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



            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR DEVOLUCION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR DEVOLUCION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    #region CAMBIOS SUMINISTROS
    protected void grdDetalle_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
            e.Row.Attributes.Add("onclick", "myButton_onclick(" + e.Row.RowIndex + ")");
    }

    protected void chkModCant_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            for (int i = 0; i < grdDetalle.Rows.Count; i++)
            {
                if (chkModCant.Checked == true)
                    ((TextBox)grdDetalle.Rows[i].FindControl("txtCantidadProductoSoliGRDDET")).Enabled = true;
                else
                    ((TextBox)grdDetalle.Rows[i].FindControl("txtCantidadProductoSoliGRDDET")).Enabled = false;
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CHK MOD. CANTIDADES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CHK MOD. CANTIDADES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnVerificarStockGrid_Click(object sender, EventArgs e)
    {
        int cantidadMod = 0, cantidadStock = 0;

        try
        {
            cantidadMod = int.Parse(((TextBox)grdDetalle.Rows[int.Parse(txtNumeroRegistro.Text)].FindControl("txtCantidadProductoSoliGRDDET")).Text);
            cantidadStock = int.Parse(((Label)grdDetalle.Rows[int.Parse(txtNumeroRegistro.Text)].FindControl("lblStockProductoSoliGRDDET")).Text);

            if (cantidadMod <= 0)
            {
                ((TextBox)grdDetalle.Rows[0].FindControl("txtCantidadProductoSoliGRDDET")).Text = ((Label)grdDetalle.Rows[0].FindControl("lblCantidadProductoSoliGRDDET")).Text;
                ((TextBox)grdDetalle.Rows[int.Parse(txtNumeroRegistro.Text)].FindControl("txtEntregarGRDDET")).Text = ((Label)grdDetalle.Rows[0].FindControl("lblCantidadProductoSoliGRDDET")).Text;

                OKMessageBox1.ShowMessage("La cantidad tiene que ser mayor a cero.");
                return;
            }


            if (cantidadMod > cantidadStock)
            {
                ((TextBox)grdDetalle.Rows[0].FindControl("txtCantidadProductoSoliGRDDET")).Text = ((Label)grdDetalle.Rows[0].FindControl("lblCantidadProductoSoliGRDDET")).Text;
                ((TextBox)grdDetalle.Rows[int.Parse(txtNumeroRegistro.Text)].FindControl("txtEntregarGRDDET")).Text = ((Label)grdDetalle.Rows[0].FindControl("lblCantidadProductoSoliGRDDET")).Text;

                OKMessageBox1.ShowMessage("La cantidad ingresada tiene que ser igual o menor al stock");
                return;
            }

            ((TextBox)grdDetalle.Rows[int.Parse(txtNumeroRegistro.Text)].FindControl("txtEntregarGRDDET")).Text = ((TextBox)grdDetalle.Rows[int.Parse(txtNumeroRegistro.Text)].FindControl("txtCantidadProductoSoliGRDDET")).Text;
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VERIFICA CANTIDADES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VERIFICA CANTIDADES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    #endregion


}