using CapaDatosObjetos;
using CapaDeDatosCaja;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeValidacion;
using iTextSharp.text;
using iTextSharp.text.pdf;

public partial class Caja_CajaRegistroBilletes : System.Web.UI.Page
{
    r2d2 r = new r2d2();
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CAJA_REG_BILLETES";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            _TipoServicios(out sMensajeError, out sEtiqueta);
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

            rblTipoBusqueda_SelectedIndexChanged(null, null);

            _DatosRegistro(out sMensajeError, out sEtiqueta);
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

            TabContainer1.ActiveTabIndex = 0;

            dsCaja.dtRegistroBilletesDataTable dtSerie = new dsCaja.dtRegistroBilletesDataTable();
            ViewState.Add("denominacion", dtSerie);
            grdSeries.DataSource = dtSerie;
            grdSeries.DataBind();

            txtTotBilletes100.Text = "0";
            txtTotBilletes50.Text = "0";
            txtTotal.Text = "0.00";

            btnImprimir.Enabled = false;
        }
    }

    private void _TipoServicios(out string sMensajeError, out string sEtiqueta)
    {
        string sError;

        sMensajeError = "";
        sEtiqueta = "";
        string PV_Error;
        try
        {
            DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).ListaTipoServicio("26", out PV_Error, out sError);
            if (sError.Length == 0)
            {
                if (PV_Error.Length == 0)
                {
                    ddlTipoServicio.DataValueField = "codigo_campo";
                    ddlTipoServicio.DataTextField = "descripcion_campo";

                    ddlTipoServicio.DataSource = ds.Tables[0];
                    ddlTipoServicio.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : TIPO SERVICIOS";
                    sMensajeError = PV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : TIPO SERVICIOS";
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

            sEtiqueta = "Exception : TIPO SERVICIOS";
            sMensajeError = "Ha ocurrido un error al momento de obtener la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void Generar(int sNumDeno100, int sNumDeno50, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataTable dtDetalle = (DataTable)ViewState["denominacion"];
            ViewState["denominacion"] = dtDetalle;
            dtDetalle.Clear();

            if (sNumDeno100 > 0)
            {
                for (int i = 0; i < sNumDeno100; i++)
                {

                    dtDetalle.Rows.Add("0",//**SECUENCIA
                                          "1",//***CODIGO_DESGLOSE
                                          "",//***NUMERO_SERIE_BILLETES
                                          "100",//***VALOR
                                          "BILLETES"//--DENOMINACION
                                          );
                }
            }

            if (sNumDeno50 > 0)
            {
                for (int i = 0; i < sNumDeno50; i++)
                {
                    dtDetalle.Rows.Add("0",//**SECUENCIA
                                          "2",//***CODIGO_DESGLOSE
                                          "",//***NUMERO_SERIE_BILLETES
                                          "50",//***VALOR
                                          "BILLETES"//--DENOMINACION
                                          );
                }
            }


            ViewState["denominacion"] = dtDetalle;
            grdSeries.DataSource = dtDetalle;
            grdSeries.DataBind();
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

            sEtiqueta = "Exception : GENERAR REGISTROS";
            sMensajeError = "Ha ocurrido un error al momento de generar el registro." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void CalcularTotal(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            int sNumSerie100 = 0, sNumSerie50 = 0, sSuma = 0;

            if (txtTotBilletes100.Text.Length != 0)
                sNumSerie100 = int.Parse(txtTotBilletes100.Text);

            if (txtTotBilletes50.Text.Length != 0)
                sNumSerie50 = int.Parse(txtTotBilletes50.Text);

            sNumSerie100 = sNumSerie100 * 100;
            sNumSerie50 = sNumSerie50 * 50;

            sSuma = sNumSerie100 + sNumSerie50;

            txtTotal.Text = sSuma.ToString("#####0.00");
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

            sEtiqueta = "Exception : CALCULAR TOTAL";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void _DatosRegistro(out string sMensajeError, out string sEtiqueta)
    {
        string sError;

        sMensajeError = "";
        sEtiqueta = "";
        string PV_Error;
        try
        {
            DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).BusquedaRegBilletes(rblTipoBusqueda.SelectedValue, txtSecuenciaBusqueda.Text.Length == 0 ? "0" : txtSecuenciaBusqueda.Text, TxtFechaInicial.Text, txtFechaFinal.Text,
                                                                        ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                        out PV_Error, out sError);
            if (sError.Length == 0)
            {
                if (PV_Error.Length == 0)
                {
                    grdBusquedaRegistros.DataSource = ds.Tables[0];
                    grdBusquedaRegistros.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : REGISTRO BILLETES";
                    sMensajeError = PV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : REGISTRO BILLETES";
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

            sEtiqueta = "Exception : REGISTRO BILLETES";
            sMensajeError = "Ha ocurrido un error al momento de obtener la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void txtTotBilletes50_TextChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        if (txtTotBilletes100.Text.Length == 0)
            txtTotBilletes100.Text = "0";
        else
        {
            if (Convert.ToDecimal(txtTotBilletes100.Text) < 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar un valor mayor a cero(0).");
                return;
            }
        }

        if (txtTotBilletes50.Text.Length == 0)
            txtTotBilletes50.Text = "0";
        else
        {
            if (Convert.ToDecimal(txtTotBilletes50.Text) < 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar un valor mayor a cero(0).");
                return;
            }
        }

        Generar(int.Parse(txtTotBilletes100.Text), int.Parse(txtTotBilletes50.Text), out sMensajeError, out sEtiqueta);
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

        CalcularTotal(out sMensajeError, out sEtiqueta);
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

    protected void txtTotBilletes100_TextChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        if (txtTotBilletes100.Text.Length == 0)
            txtTotBilletes100.Text = "0";
        else
        {
            if (Convert.ToDecimal(txtTotBilletes100.Text) < 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar un valor mayor a cero(0).");
                return;
            }
        }

        if (txtTotBilletes50.Text.Length == 0)
            txtTotBilletes50.Text = "0";
        else
        {
            if (Convert.ToDecimal(txtTotBilletes50.Text) < 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar un valor mayor a cero(0).");
                return;
            }
        }

        Generar(int.Parse(txtTotBilletes100.Text), int.Parse(txtTotBilletes50.Text), out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
        }

        CalcularTotal(out sMensajeError, out sEtiqueta);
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

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        try
        {
            int aux100 = 0, aux50 = 0;

            DataTable dtDetalle = (DataTable)ViewState["denominacion"];

            for (int i = 0; i < grdSeries.Rows.Count; i++)
            {
                dtDetalle.Rows[i]["SECUENCIA"] = "0";
                dtDetalle.Rows[i]["CODIGO_DESGLOSE"] = ((Label)grdSeries.Rows[i].FindControl("lblCodigoGRDSERIES")).Text;
                dtDetalle.Rows[i]["NUMERO_SERIE_BILLETES"] = ((TextBox)grdSeries.Rows[i].FindControl("txtSerieGRDSERIES")).Text;
                dtDetalle.Rows[i]["VALOR"] = ((Label)grdSeries.Rows[i].FindControl("lblValorGRDSERIES")).Text;
                dtDetalle.Rows[i]["DENOMINACION"] = ((Label)grdSeries.Rows[i].FindControl("lblDenominacionGRDSERIES")).Text;
            }

            dtDetalle.Rows.Add("0",//**SECUENCIA
                               rblDenominacion.SelectedValue,//***CODIGO_DESGLOSE
                               "",//***NUMERO_SERIE_BILLETES
                               rblDenominacion.SelectedItem,//***VALOR
                               "BILLETES"//--DENOMINACION
                               );

            ViewState["denominacion"] = dtDetalle;
            grdSeries.DataSource = dtDetalle;
            grdSeries.DataBind();


            for (int i = 0; i < dtDetalle.Rows.Count; i++)
            {
                if (dtDetalle.Rows[i]["codigo_desglose"].ToString() == "1")
                    aux100 = aux100 + 1;

                if (dtDetalle.Rows[i]["codigo_desglose"].ToString() == "2")
                    aux50 = aux50 + 1;
            }

            txtTotBilletes100.Text = aux100.ToString();
            txtTotBilletes50.Text = aux50.ToString();

            CalcularTotal(out sMensajeError, out sEtiqueta);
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdSeries_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminarGRD")
        {
            try
            {
                string sMensajeError, sEtiqueta;

                int aux100 = 0, aux50 = 0;

                DataTable dtDetalle = (DataTable)ViewState["denominacion"];
                ViewState["denominacion"] = dtDetalle;

                int rowNum = int.Parse(e.CommandArgument.ToString());
                dtDetalle.Rows.RemoveAt(rowNum);

                for (int i = 0; i < dtDetalle.Rows.Count; i++)
                {
                    if (dtDetalle.Rows[i]["codigo_desglose"].ToString() == "1")
                        aux100 = aux100 + 1;

                    if (dtDetalle.Rows[i]["codigo_desglose"].ToString() == "2")
                        aux50 = aux50 + 1;
                }

                txtTotBilletes100.Text = aux100.ToString();
                txtTotBilletes50.Text = aux50.ToString();

                CalcularTotal(out sMensajeError, out sEtiqueta);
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

                ViewState["denominacion"] = dtDetalle;
                grdSeries.DataSource = dtDetalle;
                grdSeries.DataBind();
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELMINAR REGISTRO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELMINAR REGISTRO");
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
        Response.Redirect("CajaRegistroBilletes.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sPVError, sError, sOUTSecuencia, sMensajeError;

        try
        {
            DataTable dt = new DataTable("SERIES");

            dt.Columns.Add("CODIGO_DESGLOSE");
            dt.Columns.Add("NUMERO_SERIE_BILLETES");
            dt.Columns.Add("VALOR");
            dt.Columns.Add("DENOMINACION");

            for (int i = 0; i < grdSeries.Rows.Count; i++)
            {
                DataRow dw = dt.NewRow();
                dw["CODIGO_DESGLOSE"] = ((Label)grdSeries.Rows[i].Cells[0].FindControl("lblCodigoGRDSERIES")).Text;
                dw["NUMERO_SERIE_BILLETES"] = ((TextBox)grdSeries.Rows[i].Cells[0].FindControl("txtSerieGRDSERIES")).Text;
                dw["VALOR"] = ((Label)grdSeries.Rows[i].Cells[0].FindControl("lblValorGRDSERIES")).Text;
                dw["DENOMINACION"] = ((Label)grdSeries.Rows[i].Cells[0].FindControl("lblDenominacionGRDSERIES")).Text;

                dt.Rows.Add(dw);
            }

            if (ddlTipoServicio.SelectedValue == "0")
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar un tipo de servicio.");
                return;
            }
            if (ddlTipoIdentificacion.SelectedValue != "P")
            {
                (new clsValidacion()).ValidaCedulaRUC(txtIndentificacion.Text, (objGeneral)Session["servidor"], out sMensajeError);
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError);
                    return;
                }
            }

            if (txtNombres.Text.Length == 0 || txtApellidos.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar los nombres y apellidos.");
                return;
            }

            if (txtTotBilletes50.Text.Length != 0 && txtTotBilletes100.Text.Length !=0)
            {
                if (Convert.ToDecimal(txtTotBilletes50.Text) <= 0 && Convert.ToDecimal(txtTotBilletes100.Text) <=0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar la cantidad de billetes de 100 o de 50 dolares.");
                    return;
                }
            }

            if(txtTotal.Text.Length!=0)
            {
                if (Convert.ToDecimal(txtTotal.Text) <= 0)
                {
                    OKMessageBox1.ShowMessage("No se puede guardar la información con el total en cero(0). Verifique la información.");
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("No existe el total de la transacción. Verifique la información");
                return;
            }

            if (dt.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar la serie de los billetes.");
                return;
            }

            if ((new clsCaja((objGeneral)Session["servidor"])).GuardarRegistroBilletes("GRABAR",ddlTipoServicio.SelectedValue,
                                                                ddlTipoIdentificacion.SelectedValue,txtIndentificacion.Text,txtNombres.Text,txtApellidos.Text,
                                                                txtTotBilletes50.Text,txtTotBilletes100.Text,txtTotal.Text,txtObservaciones.Text,((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina, dt,
                                                                out sOUTSecuencia, out sPVError, out sError))
            {
                if (sError.Length == 0)
                {
                    if (sPVError.Length == 0)
                    {
                        lblNumeroRegistro.Text = sOUTSecuencia;
                        btnGuardar.Enabled = false;
                        btnImprimir.Enabled = true;
                        OKMessageBox1.ShowMessage("La informacion se guardo exitosamente");
                    }
                    else
                    {
                        //OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : GUARDAR");
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR" + sError + sPVError);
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
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR" +sError +sPVError);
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

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        pnlFechas.Enabled = false;
        pnlNumeroRegistro.Enabled = false;

        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        if (rblTipoBusqueda.SelectedValue=="FEC")
            pnlFechas.Enabled = true;

        if (rblTipoBusqueda.SelectedValue == "COD")
            pnlNumeroRegistro.Enabled = true;
    }

    protected void grdBusquedaRegistros_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "verRegistro")
        {
            string sPV_Error, sError;

            try
            {
                for (int i = 0; i < grdBusquedaRegistros.Rows.Count; i++)
                    grdBusquedaRegistros.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdBusquedaRegistros.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                lblNumeroRegistro.Text = ((Label)grdBusquedaRegistros.Rows[sNUMROW].FindControl("lblSecuenciaPagoGRDREG")).Text;

                DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).BusquedaRegBilletes("CD", lblNumeroRegistro.Text.Length == 0 ? "0" : lblNumeroRegistro.Text, "01/01/1900", "01/01/1900",
                                                                        ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                        out sPV_Error, out sError);
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        ddlTipoServicio.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_SERVICIO"].ToString();
                        ddlTipoIdentificacion.SelectedValue = ds.Tables[0].Rows[0]["TIPO_IDENTIFICACION"].ToString();
                        txtIndentificacion.Text = ds.Tables[0].Rows[0]["NUMERO_IDENTIFICACION"].ToString();
                        txtApellidos.Text = ds.Tables[0].Rows[0]["APELLIDOS_CLIENTE"].ToString();
                        txtNombres.Text = ds.Tables[0].Rows[0]["NOMBRE_CLIENTE"].ToString();
                        txtTotBilletes100.Text = ds.Tables[0].Rows[0]["DENOMINACION_100"].ToString();
                        txtTotBilletes50.Text = ds.Tables[0].Rows[0]["DENOMINACION_50"].ToString();
                        txtTotal.Text = ds.Tables[0].Rows[0]["MONTO_TOTAL"].ToString();
                        txtObservaciones.Text = ds.Tables[0].Rows[0]["OBSERVACIONES"].ToString();

                        dsCaja.dtRegistroBilletesDataTable dtSerie = new dsCaja.dtRegistroBilletesDataTable();
                        dtSerie.Merge(ds.Tables[1], true, MissingSchemaAction.Ignore);
                        ViewState.Add("denominacion", dtSerie);
                        grdSeries.DataSource = dtSerie;
                        grdSeries.DataBind();

                        TabContainer1.ActiveTabIndex = 0;

                        btnImprimir.Enabled = true;
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : RECUPERAR INFORMACION", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : RECUPERAR INFORMACION");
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
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RECUPERAR INFORMACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RECUPERAR INFORMACION");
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

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VER REGISTROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VER REGISTROS");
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

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        _DatosRegistro(out sMensajeError, out sEtiqueta);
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

    protected void btnImprimir_Click(object sender, EventArgs e)
    {
        string sPV_Error, sError;

        try
        {
            DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).BusquedaRegBilletes("CD", lblNumeroRegistro.Text.Length == 0 ? "0" : lblNumeroRegistro.Text, "01/01/1900", "01/01/1900",
                                                                        ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                        out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS IMPRESION", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS IMPRESION");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS IMPRESION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS IMPRESION");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            if (ds.Tables[0].Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No existe información para imprimir.");
                return;
            }


            clsTexto t = new clsTexto();
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\AnexoSeries_" + sIP + ".pdf";

            //********INICIO PDF*******
            System.IO.StringWriter sw = new System.IO.StringWriter();
            string html = sw.ToString();

            string pdfpath = Server.MapPath("PDFs");

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");


            Doc.SetMargins(40.0f, 40.0f, 90.0f, 60f);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            try
            {
                PdfWriter writer = PdfWriter.GetInstance(Doc, new System.IO.FileStream(fic, System.IO.FileMode.Create));


                Doc.Open();

                PdfContentByte cb = writer.DirectContent;

                Font letraTabla = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
                Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 16, Font.BOLD);
                Font letravalorencabeza = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
                Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
                Font letraestado = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);

                PdfPTable tcab = new PdfPTable(4);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
                tcab.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
                tcab.TotalWidth = page.Width - 120;                 //Le damos el tamaño de la tabla
                tcab.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
                tcab.HorizontalAlignment = 0;
                float[] widthstcab = new float[] { .2f, .2f, .2f, .2f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
                tcab.SetWidths(widthstcab);                            //Agregamos los anchos a nuestra tabla
                tcab.SpacingBefore = 10f;
                //tfinf.SpacingAfter = 30f;

                PdfPTable tDetSeries = new PdfPTable(6);
                tDetSeries.WidthPercentage = 100;
                tDetSeries.HorizontalAlignment = 0;
                float[] widths = new float[] { .1f, .1f, .1f, .1f, .1f, .2f };
                tDetSeries.SetWidths(widths);
                //tDetComp.SpacingAfter = 01f;

                PdfPTable tDetSeries1 = new PdfPTable(4);
                tDetSeries1.WidthPercentage = 100;
                tDetSeries1.HorizontalAlignment = 0;
                float[] widthtDetSeries1 = new float[] { .06f, .3f, .1f, .1f };
                tDetSeries1.SetWidths(widthtDetSeries1);

                PdfPTable tDetSeries50 = new PdfPTable(6);
                tDetSeries50.WidthPercentage = 100;
                tDetSeries50.HorizontalAlignment = 0;
                float[] widths50 = new float[] { .1f, .1f, .1f, .1f, .1f, .2f };
                tDetSeries50.SetWidths(widths50);

                PdfPTable ttotales = new PdfPTable(4);
                ttotales.WidthPercentage = 100;
                ttotales.TotalWidth = page.Width - 90;
                // ttotales.LockedWidth = true;
                ttotales.HorizontalAlignment = 0;
                float[] widthsttotales = new float[] { .06f, .3f, .1f, .1f };
                ttotales.SetWidths(widthsttotales);


                PdfPTable tRecuadro = new PdfPTable(3);
                tRecuadro.WidthPercentage = 100;
                tRecuadro.TotalWidth = page.Width - 90;
                float[] widthstRecuadro = new float[] { .4f, .05f, .4f };
                tRecuadro.SetWidths(widthstRecuadro);

                PdfPTable tPie = new PdfPTable(3);
                tPie.WidthPercentage = 100;
                tPie.TotalWidth = page.Width - 90;
                //tPie.LockedWidth = true;
                tPie.HorizontalAlignment = 0;
                float[] widthstNomenclatura = new float[] { .2f, .2f, .2f };
                tPie.SetWidths(widthstNomenclatura);
                tPie.SpacingBefore = 10f;
                //tfinf.SpacingAfter = 30f;

                PdfPTable tPie1 = new PdfPTable(3);
                tPie1.WidthPercentage = 90;
                tPie1.TotalWidth = page.Width - 90;
                //tPie.LockedWidth = true;
                tPie1.HorizontalAlignment = 0;
                float[] widthstNomenclatura1 = new float[] { .2f, .2f, .2f };
                tPie1.SetWidths(widthstNomenclatura1);
                tPie1.SpacingBefore = 10f;

                PdfPCell celd1 = new PdfPCell(new Phrase("DETALLE DE BILLETES DE ALTA DENOMINACION\n\n", letravalorTot));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_CENTER;
                celd1.Colspan = 4;
                tcab.AddCell(celd1);

                PdfPCell celd2a = new PdfPCell(new Phrase("Nro. Comprobante : ", letravalor));
                celd2a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab.AddCell(celd2a);

                PdfPCell celd3a = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["SECUENCIA"].ToString(), letravalor));
                celd3a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab.AddCell(celd3a);

                PdfPCell celd4a = new PdfPCell(new Phrase("Nro. Movimiento : ", letravalor));
                celd4a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab.AddCell(celd4a);

                PdfPCell celd5a = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["SECUENCIA"].ToString(), letravalor));
                celd5a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab.AddCell(celd5a);


                PdfPCell celd6a = new PdfPCell(new Phrase("Socio : ", letravalor));
                celd6a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd6a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab.AddCell(celd6a);

                PdfPCell celd7a = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["APELLIDOS_CLIENTE"].ToString() + " " + ds.Tables[0].Rows[0]["NOMBRE_CLIENTE"].ToString(), letravalor));
                celd7a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab.AddCell(celd7a);

                PdfPCell celd8a = new PdfPCell(new Phrase("Servicio : ", letravalor));
                celd8a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab.AddCell(celd8a);

                PdfPCell celd9a = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["descripcion_servicio"].ToString(), letravalor));
                celd9a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab.AddCell(celd9a);

                PdfPCell celd10a = new PdfPCell(new Phrase("Observaciones : ", letravalor));
                celd10a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd10a.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab.AddCell(celd10a);

                PdfPCell celd11a = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["OBSERVACIONES"].ToString() + "\n\n", letravalor));
                celd11a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd11a.HorizontalAlignment = Element.ALIGN_LEFT;
                celd11a.Colspan = 3;
                tcab.AddCell(celd11a);

                Doc.Add(tcab);


                //************************FIN CABECERA***********************

                //********************INICIO DETALLE*****************************


                int cabecera100 = 0;

                for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                {
                    if (cabecera100 == 0)

                    {
                        PdfPCell celd1a = new PdfPCell(new Phrase("DETALLE DE BILLETES DE $100.00 DOLARES Y $50.00 DOLARES\n\n", letravalorencabeza));
                        celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1a.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd1a.Colspan = 6;
                        tDetSeries.AddCell(celd1a);

                        PdfPCell celd2 = new PdfPCell(new Phrase("FECHA DE TRANSACCIÓN", letravalor));
                        celd2.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd2.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        //   celd2.Colspan = 3;
                        tDetSeries.AddCell(celd2);

                        PdfPCell celd3 = new PdfPCell(new Phrase("Nro. ID DEPOSITANTE", letravalor));
                        celd3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd3.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd3.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        //celd2a.Colspan = 2;
                        tDetSeries.AddCell(celd3);

                        PdfPCell celd4 = new PdfPCell(new Phrase("Nro. ID TITULAR DE LA CUENTA.", letravalor));
                        celd4.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd4.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd4.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        //celd2a.Colspan = 2;
                        tDetSeries.AddCell(celd4);

                        PdfPCell celd5 = new PdfPCell(new Phrase("VALOR DEL DEPÓSITO", letravalor));
                        celd5.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd5.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd5.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        // celd3.Colspan = 3;
                        tDetSeries.AddCell(celd5);

                        PdfPCell celd6 = new PdfPCell(new Phrase("MONTO DEP. BILLETES USD.", letravalor));
                        celd6.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd6.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd6.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        tDetSeries.AddCell(celd6);

                        PdfPCell celd7 = new PdfPCell(new Phrase("Nro. DE SERIES DE LOS BILLETES", letravalor));
                        celd7.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd7.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd7.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        //celd4.Colspan = 3;
                        tDetSeries.AddCell(celd7);
                    }

                    PdfPCell celd8 = new PdfPCell(new Phrase(Convert.ToDateTime(Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_REGISTRO"].ToString()).ToString("dd/MM/yyyy")).ToShortDateString(), letravalor));
                    celd8.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd8.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd8.UseVariableBorders = true;
                    celd8.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    celd8.BorderColorLeft = iTextSharp.text.BaseColor.BLACK;

                    tDetSeries.AddCell(celd8);

                    PdfPCell celd9 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["NUMERO_IDENTIFICACION"].ToString(), letravalor));
                    celd9.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd9.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd9.UseVariableBorders = true;
                    celd9.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    //celd4.Colspan = 3;
                    tDetSeries.AddCell(celd9);

                    PdfPCell celd10 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["NUMERO_IDENTIFICACION"].ToString(), letravalor));
                    celd10.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd10.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd10.UseVariableBorders = true;
                    celd10.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tDetSeries.AddCell(celd10);

                    PdfPCell celd11 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[0].Rows[0]["MONTO_TOTAL"].ToString()).ToString("##,##0.00"), letravalor));
                    celd11.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd11.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd11.UseVariableBorders = true;
                    celd11.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    //celd4.Colspan = 3;
                    tDetSeries.AddCell(celd11);

                    PdfPCell celd12 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["VALOR"].ToString(), letravalor));
                    celd12.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd12.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd12.UseVariableBorders = true;
                    celd12.BorderColorRight = iTextSharp.text.BaseColor.BLACK;
                    tDetSeries.AddCell(celd12);

                    PdfPCell celd13 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["NUMERO_SERIE_BILLETES"].ToString(), letravalor));
                    celd13.BorderColor = iTextSharp.text.BaseColor.BLACK;
                    celd13.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetSeries.AddCell(celd13);
                    cabecera100 = 1;
                }
                
                PdfPCell celd14 = new PdfPCell(new Phrase(" ", letravalor));
                celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd14.HorizontalAlignment = Element.ALIGN_CENTER;
                celd14.Colspan = 4;
                celd14.UseVariableBorders = true;
                celd14.BorderColorTop = iTextSharp.text.BaseColor.BLACK;

                tDetSeries1.AddCell(celd14);

                Doc.Add(tDetSeries);
                Doc.Add(tDetSeries50);
                Doc.Add(tDetSeries1);

                PdfPCell celd14a = new PdfPCell(new Phrase("\nPara Constacia Firman : \n\n\n\n", letravalor));
                celd14a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd14a.HorizontalAlignment = Element.ALIGN_LEFT;
                celd14a.Colspan = 3;
                tRecuadro.AddCell(celd14a);


                PdfPCell celd15 = new PdfPCell(new Phrase("___________________________________________\n\n"
                + "PERSONA QUE REALIZA LA TRANSACCIÓN\n"
                + "NOMBRES :   " + ds.Tables[0].Rows[0]["APELLIDOS_CLIENTE"].ToString() + " " + ds.Tables[0].Rows[0]["NOMBRE_CLIENTE"].ToString()
                + "\nCI    :   " + ds.Tables[0].Rows[0]["NUMERO_IDENTIFICACION"].ToString(), letravalor));
                celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd15.HorizontalAlignment = Element.ALIGN_LEFT;
                tRecuadro.AddCell(celd15);

                PdfPCell celd16 = new PdfPCell(new Phrase(" ", letravalor));
                celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd16.HorizontalAlignment = Element.ALIGN_CENTER;
                tRecuadro.AddCell(celd16);

                PdfPCell celd17 = new PdfPCell(new Phrase("___________________________________________\n\n"
                + "FUNCIONARIO DE LA COOPERATIVA\n"
                + "NOMBRES :   " + ds.Tables[0].Rows[0]["nombre_usuario"].ToString()
                + "\nCI    :   ", letravalor));
                celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd17.HorizontalAlignment = Element.ALIGN_LEFT;
                tRecuadro.AddCell(celd17);

                Doc.Add(tRecuadro);
            }
            catch (Exception ex)
            {

            }

            System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new System.IO.StringReader(html));

            Doc.Close();
            string path = fic;
            System.Net.WebClient client = new System.Net.WebClient();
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR");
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