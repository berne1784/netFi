using CapaDatosExtremeMediator.Modelos.MunicipioGualaceo;
using CapaDatosObjetos;
using CapaDeDatosTarjetasCredito;
using CapaDeValidacion;
using ClosedXML.Excel;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class TarjetasCredito_TCParametrizacionDebitoAutomatico : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    string sError, sPVError;
    const string CODIGO_OPCION = "TAR_CRED_PARAMS_BATCH";
    const int codigoProducto = 101;

    private HeaderBatch header;
    private List<BodyBatch> listBody;

    private IApiClientBatch _apiClientBatch;

    protected void Page_Init(object sender, EventArgs e)
    {
        _apiClientBatch = new ApiClientBatch(); // Inyección manual
    }


    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        //SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        //SINOMessageBox3.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI3ButtonPressed);

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            lblCodigoCabecera.Text = "";
            lblCodigoDetalle.Text = "";
            lblCodigoBatchId.Text = "";
            lblCabeceraDetalle.Text = "";
            ddlSegundos.SelectedValue = "00";
            lblMensajeApiUpdateConfigBatch.Text = "";
            lblMensajeApiUpdateCronBatch.Text = "";
            this.ObtieneFechaPago();

            //Fecha inicial de consulta
            txtFechaConsulta.Text = DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaConsulta_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaConsulta.Text);
            btnConsultar_Click(null, null);
        }
    }

    private void CargarHorasCorte(string codigoBatchCab, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        log.Info("Inicia cargar horas corte....\n");
        try
        {
            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).ObtenerDatosBatch(codigoProducto.ToString(), codigoBatchCab, out sPVError, out sError);

            if (sError.Length > 0)
            {
                sEtiqueta = "HORAS CORTE";
                sMensajeError = sError;
            }
            else if (sPVError.Length > 0)
            {
                sEtiqueta = "HORAS CORTE";
                sMensajeError = sPVError;
            }
            else
            {
                lblCodigoBatchId.Text = ds.Tables[0].Rows[0]["CODIGO_BATCH_ID"].ToString();
                lblCodigoCabecera.Text = ds.Tables[0].Rows[0]["CODIGO_BATCH_CABECERA"].ToString();
                grdListaHorasCorte.DataSource = ds.Tables[1];
                grdListaHorasCorte.DataBind();

                //Lleno informacion Hedaer Conf Batch
                header = new HeaderBatch()
                {
                    codigoBatchCabecera = int.Parse(ds.Tables[0].Rows[0]["CODIGO_BATCH_CABECERA"].ToString()),
                    codigoBatchId = int.Parse(ds.Tables[0].Rows[0]["CODIGO_BATCH_ID"].ToString()),
                    codigoEmpresa = int.Parse(ds.Tables[0].Rows[0]["CODIGO_EMPRESA"].ToString()),
                    codigoMoneda = int.Parse(ds.Tables[0].Rows[0]["CODIGO_MONEDA"].ToString()),
                    codigoActFinanciera = int.Parse(ds.Tables[0].Rows[0]["CODIGO_ACT_FINANCIERA"].ToString()),
                    codigoProducto = int.Parse(ds.Tables[0].Rows[0]["CODIGO_PRODUCTO"].ToString()),
                    diasMes = ds.Tables[0].Rows[0]["DIAMES"].ToString(),
                    mes = ds.Tables[0].Rows[0]["MES"].ToString(),
                    diaSemana = ds.Tables[0].Rows[0]["DIASEMANA"].ToString(),
                    anio = ds.Tables[0].Rows[0]["ANIO"].ToString(),
                    codigoUsuario = int.Parse(ds.Tables[0].Rows[0]["CODIGO_USUARIO"].ToString()),
                    descripcion = ds.Tables[0].Rows[0]["DESCRIPCION"].ToString()
                };

                // Guardar datos en la sesión
                HttpContext.Current.Session["Header"] = header;

                //Lleno informacion Body list Conf Batch
                if (ds.Tables[1].Rows.Count > 0)
                {
                    listBody = new List<BodyBatch>();

                    for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                    {
                        BodyBatch body = new BodyBatch()
                        {
                            codigoBatchDetalle = int.Parse(ds.Tables[1].Rows[i]["CODIGO_BATCH_DETALLE"].ToString()),
                            codigoBatchCabecera = int.Parse(ds.Tables[1].Rows[i]["CODIGO_BATCH_CABECERA"].ToString()),
                            hora = ds.Tables[1].Rows[i]["HORA"].ToString(),
                            minutos = ds.Tables[1].Rows[i]["MINUTOS"].ToString(),
                            segundos = ds.Tables[1].Rows[i]["SEGUNDOS"].ToString()
                        };

                        listBody.Add(body);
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

            sEtiqueta = "Exception : HORARIO BATCH";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void btnEjecutarBatch_Click(object sender, EventArgs e)
    {
        if (!chbxEjecutarBatch.Checked && !chbxEjecutarBatchMora.Checked)
        {
            OKMessageBox1.ShowMessage("Debe seleccionar un proceso de batch a ejecutar.", "Información");
            return;
        }

        try
        {
            string url = string.Empty;

            //---Ejecuta el batch de cobros, 5 de cada mes que la fecha de pago tope
            if (chbxEjecutarBatch.Checked)
            {
                url = _apiClientBatch.getURLApiBatch("payment-online", 2);
                var respJson = _apiClientBatch.SendRequest<String>(url, "", Method.GET);

                if (respJson == null)
                {
                    OKMessageBox1.ShowMessage("Ha ocurrido un error al ejecutar el pago Online!", "Información");
                    return;
                }

                if (respJson.status == 200)
                {
                    OKMessageBox1.ShowMessage(respJson.data, "Información");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(respJson.message, "Información");
                    return;
                }
            }

            //---Ejecuta el batch de cobros que estan en mora
            if (chbxEjecutarBatchMora.Checked)
            {
                url = _apiClientBatch.getURLApiBatch("payment-online", 1);
                var respJson = _apiClientBatch.SendRequest<String>(url, "", Method.GET);

                if (respJson == null)
                {
                    OKMessageBox1.ShowMessage("Ha ocurrido un error al ejecutar el pago Online!", "Información");
                    return;
                }

                if (respJson.status == 200)
                {
                    OKMessageBox1.ShowMessage(respJson.data, "Información");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(respJson.message, "Información");
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.Message, "Exception");
        }
    }

    protected void grdListaHorasCorte_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdListaHorasCorte.Rows.Count; i++)
                    grdListaHorasCorte.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdListaHorasCorte.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                ddlHora.SelectedValue = ((Label)grdListaHorasCorte.Rows[rowNum].FindControl("lblHoraGRDLSTHORA")).Text;
                ddlMinutos.SelectedValue = ((Label)grdListaHorasCorte.Rows[rowNum].FindControl("lblMinutosGRDLSTHORA")).Text;
                ddlSegundos.SelectedValue = ((Label)grdListaHorasCorte.Rows[rowNum].FindControl("lblSegundosGRDLSTHORA")).Text;
                lblCodigoCabecera.Text = ((Label)grdListaHorasCorte.Rows[rowNum].FindControl("lblCodigoCabeceraGRDLSTHORA")).Text;
                lblCodigoDetalle.Text = ((Label)grdListaHorasCorte.Rows[rowNum].FindControl("lblCodigoDetalleGRDLSTHORA")).Text;
                lblCabeceraDetalle.Text = "DETALLE";

                btnGuardar.Text = "Actualizar";
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR HORA CORTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR HORA CORTE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "eliminar")
        {
            try
            {
                for (int i = 0; i < grdListaHorasCorte.Rows.Count; i++)
                    grdListaHorasCorte.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdListaHorasCorte.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                ddlHora.SelectedValue = ((Label)grdListaHorasCorte.Rows[rowNum].FindControl("lblHoraGRDLSTHORA")).Text;
                ddlMinutos.SelectedValue = ((Label)grdListaHorasCorte.Rows[rowNum].FindControl("lblMinutosGRDLSTHORA")).Text;
                ddlSegundos.SelectedValue = ((Label)grdListaHorasCorte.Rows[rowNum].FindControl("lblSegundosGRDLSTHORA")).Text;
                lblCodigoCabecera.Text = ((Label)grdListaHorasCorte.Rows[rowNum].FindControl("lblCodigoCabeceraGRDLSTHORA")).Text;
                lblCodigoDetalle.Text = ((Label)grdListaHorasCorte.Rows[rowNum].FindControl("lblCodigoDetalleGRDLSTHORA")).Text;

                //OKMessageBox1.ShowMessage(lblCodigoHorario.Text + " - " + lblCodigoBatchId.Text);
                //return;

                SINOMessageBox1.ShowMessage("¿Está seguro de **ELIMINAR** la hora seleccionada? <br> <br>" +
                        "<div style='text-align: center;'>" + // Contenedor para centrar la tabla
                            "<table border='1' style='margin: auto;'>" + // Usamos margin: auto para centrar
                                "<tr>" +
                                    "<th style='width: 100px; font-weight: bold;'>Hora</th>" +
                                    "<th style='width: 100px; font-weight: bold;'>Minutos</th>" +
                                    "<th style='width: 100px; font-weight: bold;'>Segundos</th>" +
                                "</tr>" +
                                "<tr>" +
                                    "<td style='width: 100px; text-align: center;'>" + ddlHora.SelectedItem.Value + "</td>" +
                                    "<td style='width: 100px; text-align: center;'>" + ddlMinutos.SelectedItem.Value + "</td>" +
                                    "<td style='width: 100px; text-align: center;'>" + ddlSegundos.SelectedItem.Value + "</td>" +
                                "</tr>" +
                            "</table>" +
                        "</div>");
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception  : ELIMINAR BIEN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception  : ELIMINAR BIEN");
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
        ElimnarHorarioBatch();
    }

    protected void RegistrarHorarioBatch()
    {

        log.Info("AGREGAR HORARIO CONF BATCH \n");

        string logActualizaBatchCab = String.Format("DATA CABECERA>>> CODIGO_USUARIO: {0}. CODIGO_CABECERA: {1}. CODIGO_BATCH_ID: {2} \n", ((objUsario)Session["usuarios"]).SCodigoUser, lblCodigoCabecera.Text, lblCodigoBatchId.Text);
        string logActualizaBatchDet = String.Format("DATA NEW DETALLE>>> HORA: {0}. MINUTOS: {1}. SEGUNDOS: {2} \n", ddlHora.SelectedItem.Value, ddlMinutos.SelectedItem.Value, ddlSegundos.SelectedItem.Value);
        log.Info(logActualizaBatchCab);

        listBody = new List<BodyBatch>()
        {
            new BodyBatch()
            {
                codigoBatchDetalle = 0,
                codigoBatchCabecera = int.Parse(lblCodigoCabecera.Text),
                hora = ddlHora.SelectedItem.Value,
                minutos =ddlMinutos.SelectedItem.Value,
                segundos = ddlSegundos.SelectedItem.Value
            }
        };

        // Recuperar el objeto de la sesión
        var header = HttpContext.Current.Session["Header"] as HeaderBatch;

        if (header != null)
        {
            // Modificar el campo codigoUsuario
            header.codigoUsuario = int.Parse(((objUsario)Session["usuarios"]).SCodigoUser);

            // Guardar nuevamente el objeto en la sesión
            HttpContext.Current.Session["Header"] = header;
        }

        var responseAddItems = this.addItemsConfBatch();

        if (responseAddItems.status != 200)
        {
            OKMessageBox1.ShowMessage(handleMessageError(), "Error");
        }
    }

    protected void ActualizarHorarioBatch()
    {
        log.Info("ACTUALIZAR HORARIO BATCH \n");
        string logActualizaBatchCab = String.Format("DATA CABECERA>>> CODIGO_USUARIO: {0}. CODIGO_CABECERA: {1}. CODIGO_BATCH_ID: {2} \n", ((objUsario)Session["usuarios"]).SCodigoUser, lblCodigoCabecera.Text, lblCodigoBatchId.Text);
        string logActualizaBatchDet = String.Format("DATA DETALLE>>> CODIGO_DETALLE: {0}. HORA: {1}. MINUTOS: {2}. SEGUNDOS: {3} \n", lblCodigoDetalle.Text, ddlHora.SelectedItem.Value, ddlMinutos.SelectedItem.Value, ddlSegundos.SelectedItem.Value);
        log.Info(logActualizaBatchCab);
        log.Info(logActualizaBatchDet);

        listBody = new List<BodyBatch>()
        {
            new BodyBatch()
            {
                codigoBatchDetalle = int.Parse(lblCodigoDetalle.Text),
                codigoBatchCabecera = int.Parse(lblCodigoCabecera.Text),
                hora = ddlHora.SelectedItem.Value,
                minutos =ddlMinutos.SelectedItem.Value,
                segundos = ddlSegundos.SelectedItem.Value
            }
        };

        // Recuperar el objeto de la sesión
        var header = HttpContext.Current.Session["Header"] as HeaderBatch;

        if (header != null)
        {
            // Modificar el campo codigoUsuario
            header.codigoUsuario = int.Parse(((objUsario)Session["usuarios"]).SCodigoUser);

            // Guardar nuevamente el objeto en la sesión
            HttpContext.Current.Session["Header"] = header;
        }

        sError = String.Empty;
        sEtiquetaAUDI = String.Empty;

        //Actualiza Cabecera y Detalle del Batch
        var resultUpdate = this.updateConfBatch();
        if (resultUpdate.status != 200)
        {
            OKMessageBox1.ShowMessage(handleMessageError(), "Error");
            return;
        }

        string sMensajeError, sEtiqueta;
        CargarHorasCorte(ddlConfBatch.SelectedValue, out sMensajeError, out sEtiqueta);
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

        this.ResetDropDownList();
        if (btnGuardar.Text.ToUpper().Equals("ACTUALIZAR"))
            btnGuardar.Text = "Guardar";

        if (resultUpdate.status == 200)
        {
            lblMensajeApiUpdateConfigBatch.Text = resultUpdate.data.mesageUpdate;
            //Actualizar el Cron del Batch
            ActualizarCronBatch();
        }
        else
        {
            lblMensajeApiUpdateCronBatch.Text = "El CRON del batch se mantiene.";
        }
    }

    protected void ElimnarHorarioBatch()
    {
        log.Info("ELIMINAR HORARIO BATCH \n");

        listBody = new List<BodyBatch>()
        {
            new BodyBatch()
            {
                codigoBatchDetalle = int.Parse(lblCodigoDetalle.Text),
                codigoBatchCabecera = int.Parse(lblCodigoCabecera.Text),
                hora = ddlHora.SelectedItem.Value,
                minutos =ddlMinutos.SelectedItem.Value,
                segundos = ddlSegundos.SelectedItem.Value
            }
        };

        var deleteItems = this.deleteConfBatch();


        if (200 == deleteItems.status)
        {
            lblMensajeApiUpdateConfigBatch.Text = deleteItems.data;
            string sMensajeError, sEtiqueta;

            CargarHorasCorte(ddlConfBatch.SelectedValue, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquetaAUDI);
                    return;
                }
                else
                {

                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            ActualizarCronBatch();

            this.ResetDropDownList();
        }
        else
        {
            OKMessageBox1.ShowMessage(deleteItems.message, "Error Elminar");
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        btnGuardar.Text = "Guardar";
        Response.Redirect("~/TarjetasCredito/TCParametrizacionDebitoAutomatico.aspx");
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        ddlSegundos.SelectedValue = "00";
        if (ddlHora.SelectedValue == "-1")
        {
            OKMessageBox1.ShowMessage("Ingrese la hora a registrar", "Información");
            return;
        }

        if (ddlMinutos.SelectedValue == "-1")
        {
            OKMessageBox1.ShowMessage("Ingrese minutos a registrar", "Información");
            return;
        }

        if (ddlSegundos.SelectedValue == "-1")
        {
            OKMessageBox1.ShowMessage("Ingrese segundos a registrar", "Información");
            return;
        }

        if (btnGuardar.Text.ToUpper().Equals("GUARDAR"))
        {
            this.RegistrarHorarioBatch();
            lblCabeceraDetalle.Text = "DETALLE";
        }
        else if (btnGuardar.Text.ToUpper().Equals("ACTUALIZAR"))
        {
            this.ActualizarHorarioBatch();
        }
    }

    protected void ListarPendientesOKPagosBatch()
    {
        try
        {
            String fechaConsultaSelect = txtFechaConsulta_CalendarExtender.SelectedDate.Value.ToString(clsVariables.SFormatoFecha);
            log.Info(String.Format("Ingresa consultar Resumen Batch: FCONSULTA: {0} \n", fechaConsultaSelect));
            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).ListadoEjecucionPagosBatch(fechaConsultaSelect, out sError);
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  TOTAL PAGOS BATCH", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  TOTAL PAGOS BATCH");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                if (ds.Tables[0].Rows[i]["TIPO"].ToString().Equals("OK"))
                    txtCorrectasBatch.Text = ds.Tables[0].Rows[i]["TOTAL"].ToString();

                if (ds.Tables[0].Rows[i]["TIPO"].ToString().Equals("PENDIENTE"))
                    txtPendientesBatch.Text = ds.Tables[0].Rows[i]["TOTAL"].ToString();

                if (ds.Tables[0].Rows[i]["TIPO"].ToString().Equals("ERROR"))
                    txtError.Text = ds.Tables[0].Rows[i]["TOTAL"].ToString();
            }

            if (txtCorrectasBatch.Text == "0" && txtPendientesBatch.Text == "0" && txtError.Text == "0" && txtTotales.Text == "0")
            {
                OKMessageBox1.ShowMessage("No existe información de pagos para la fecha de consulta.", "Información");
                return;
            }

            txtTotales.Text = (int.Parse(txtCorrectasBatch.Text) + int.Parse(txtPendientesBatch.Text) + int.Parse(txtError.Text)).ToString();
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TOTAL PAGOS BATCH", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCA TOTAL PAGOS BATCH");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ObtieneFechaPago()
    {
        try
        {
            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).ObtenerFechaPago(out sError);
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : FECHA PAGO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : FECHA PAGO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            txtFechaPago.Text = ds.Tables[0].Rows[0]["FECHA_PAGO"].ToString();
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : FECHA PAGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : FECHA PAGO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnExportar_Click(object sender, EventArgs e)
    {
        string fechaPagoCiclo = string.Empty;

        if (txtCorrectasBatch.Text == "0" && txtPendientesBatch.Text == "0" && txtError.Text == "0" && txtTotales.Text == "0")
        {
            OKMessageBox1.ShowMessage("No existe información para la fecha de consulta o realice nueva consulta", "Información");
            return;
        }

        #region Para obtener la fecha de pago ciclo segun la fecha de consulta
        try
        {
            if (String.IsNullOrEmpty(txtFechaConsulta.Text)) return;

            sError = string.Empty;
            clsProcedimientosTarjetasCredito procTC = new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"]);
            DataSet dsFechas = procTC.ObtenerFechaPago(out sError, txtFechaConsulta.Text);

            if (!String.IsNullOrEmpty(sError))
            {
                OKMessageBox1.ShowMessage(sError, "Fecha Pago");
                return;
            }

            DateTime fpago = DateTime.Parse(dsFechas.Tables[0].Rows[0]["FECHA_PAGO"].ToString());
            DateTime fpagoCicloActual = DateTime.Parse(txtFechaPago.Text);

            if (fpago == fpagoCicloActual)
            {
                fechaPagoCiclo = txtFechaPago.Text;
            }
            else
            {
                fechaPagoCiclo = dsFechas.Tables[0].Rows[0]["FECHA_PAGO"].ToString();
            }
        }
        catch (Exception ex)
        {
            log.Error("Exception Fecha Pago: " + ex.Message + "\n");
            OKMessageBox1.ShowMessage("Ha ocurrido un error al obtener al fecha de pago del ciclo", "Exception");
            return;
        }
        #endregion

        try
        {
            txtFechaConsulta_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaConsulta.Text);
            String fechaConsultaSelect = txtFechaConsulta_CalendarExtender.SelectedDate.Value.ToString(clsVariables.SFormatoFecha);
            log.Info(String.Format("Ingresa generar Reporte Pagos Batch: FCONSULTA: {0}, FPAGOCICLO: {1} \n", fechaConsultaSelect, fechaPagoCiclo));

            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).ListadoReportePagosBatch(fechaPagoCiclo, fechaConsultaSelect, out sError);
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  LISTA PAGOS BATCH", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  LISTA PAGOS BATCH");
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
                OKMessageBox1.ShowMessage(String.Format("Lamentablemente, en el día {0} no se han registrado pagos por Batch.", fechaConsultaSelect), "Reporte Pagos");
                return;
            }

            string ruta = @"C:\tempPagosBatch";

            string sFile = "", nombreArchivo = "Reporte_" + ((objUsario)Session["usuarios"]).SCodigoUser + "_" + DateTime.Now.Ticks.ToString() + ".xlsx";

            Directory.CreateDirectory(ruta);

            var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("PAGOS TC");

            int aux1 = 1;

            worksheet.Cell("A" + aux1).SetValue("REPORTE DE PAGOS DE TARJETAS DE CRÉDITO").Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
            worksheet.Range("A" + aux1, "I" + aux1).Merge();
            aux1++;

            worksheet.Cell("A" + aux1).InsertTable(ds.Tables[0].AsEnumerable());
            worksheet.Columns().AdjustToContents();
            sFile = @"" + ruta + "\\" + nombreArchivo;
            workbook.SaveAs(@"" + sFile);

            Response.Redirect("~/printxls.aspx?archivo=" + sFile, false);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : EXCEL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCA PAGOS BATCH");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void ActualizarCronBatch()
    {
        log.Info("Inicia proceso Actualizar Cron Batch\n");
        lblMensajeApiUpdateCronBatch.Text = "";

        try
        {
            // Obtener la información del batch
            List<string> crons = ObtenerCronBatch();

            if (crons == null || crons.Count == 0)
            {
                OKMessageBox1.ShowMessage("No se encontraron cron para actualizar.", "Actualizar Cron");
                return;
            }

            // Actualizar el CRON en el sistema de TC
            bool isUpdated = ActualizarCronBatchTC(crons);

            if (!isUpdated)
            {
                log.Error("Ha ocurrido un error al actualizar la información");
                //OKMessageBox1.ShowMessage("Ha ocurrido un error al actualizar la información", "Información");
                OKMessageBox1.ShowMessage(handleMessageError(), "Información");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(handleMessageError(), "Información");
                return;
            }
        }
        catch (Exception ex)
        {
            log.Error("Error al actualizar el cron batch", ex);
            lblMensajeApiUpdateCronBatch.Text = ex.Message;
            OKMessageBox1.ShowMessage(handleMessageError(), "Información");
            return;
        }
    }

    protected void ddlConfBatch_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        pnlListaHorasCorteBatch.Visible = false;
        this.ResetDropDownList();
        HttpContext.Current.Session.Remove("Header");

        if (ddlConfBatch.SelectedValue == "0")
        {
            grdListaHorasCorte.DataSource = null;
            grdListaHorasCorte.DataBind();
        }
        else
        {
            CargarHorasCorte(ddlConfBatch.SelectedValue, out sMensajeError, out sEtiqueta);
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
            pnlListaHorasCorteBatch.Visible = true;
        }
    }

    protected void ResetDropDownList()
    {
        ddlHora.SelectedValue = "-1";
        ddlMinutos.SelectedValue = "-1";
        ddlSegundos.SelectedValue = "-1";
    }

    protected ResponseApiBatch<UpdateBatchModel> updateConfBatch()
    {
        lblMensajeApiUpdateConfigBatch.Text = "";
        lblCodeApiUpdateConfigBatch.Text = "";
        var respApiConfBatch = new ResponseApiBatch<UpdateBatchModel>();

        try
        {
            //Consumo WS que actualizar el CRON al Batch de TC
            string url = _apiClientBatch.getURLApiCreaCommons("configurations/update");

            // Recuperar datos de la sesión
            HeaderBatch header = (HeaderBatch)HttpContext.Current.Session["Header"];

            HaeaderBodyBatchRequest request = new HaeaderBodyBatchRequest()
            {
                header = header,
                listBody = listBody
            };

            var jsonRequest = new JavaScriptSerializer().Serialize(request);

            var respApi = _apiClientBatch.SendRequest<UpdateBatchModel>(url, jsonRequest, Method.PUT);

            if (respApi == null)
            {
                lblCodeApiUpdateConfigBatch.Text = "1";
                lblMensajeApiUpdateConfigBatch.Text = "Ha ocurrido un error al actualizar la informacion";

                respApiConfBatch = new ResponseApiBatch<UpdateBatchModel>()
                {
                    status = 500,
                    message = "Ha ocurrido un error al actualizar la informacion"
                };

                return respApiConfBatch;
            }
            else
            {
                if (200 == respApi.status)
                {
                    if (respApi.data.update)
                    {
                        lblMensajeApiUpdateConfigBatch.Text = respApi.data.mesageUpdate;
                        respApiConfBatch = respApi;

                        return respApiConfBatch;
                    }
                }
                else
                {
                    lblMensajeApiUpdateConfigBatch.Text = respApi.message ?? "No se pudo actualizar la configuración";

                    respApiConfBatch = new ResponseApiBatch<UpdateBatchModel>()
                    {
                        status = 500,
                        message = "Ha ocurrido un error al actualizar la informacion"
                    };
                    return respApiConfBatch;
                }
            }
        }
        catch (Exception e)
        {
            lblMensajeApiUpdateConfigBatch.Text = e.Message;
            lblMensajeApiUpdateCronBatch.Text = "Se mantiene el horario de las tarea programadas.";

            respApiConfBatch = new ResponseApiBatch<UpdateBatchModel>()
            {
                status = 500,
                message = e.Message
            };

            return respApiConfBatch;
        }

        return respApiConfBatch;
    }

    protected ResponseApiBatch<String> deleteConfBatch()
    {
        lblMensajeApiUpdateConfigBatch.Text = "";
        lblCodeApiUpdateConfigBatch.Text = "";
        var respApiConfBatch = new ResponseApiBatch<String>();

        try
        {
            //Consumo WS que actualizar el CRON al Batch de TC
            string url = _apiClientBatch.getURLApiCreaCommons("configurations/body-items/delete");

            // Recuperar datos de la sesión
            HeaderBatch header = (HeaderBatch)HttpContext.Current.Session["Header"];
            header.codigoUsuario = int.Parse(((objUsario)Session["usuarios"]).SCodigoUser);

            var requestObject = new DeleteItemsBodyBatchRequest()
            {
                header = header,
                listBody = listBody
            };

            var jsonRequest = new JavaScriptSerializer().Serialize(requestObject);

            var respApi = _apiClientBatch.SendRequest<String>(url, jsonRequest, Method.POST);

            if (respApi == null)
            {
                lblCodeApiUpdateConfigBatch.Text = "1";
                lblMensajeApiUpdateConfigBatch.Text = "Ha ocurrido un error al eliminar la hora seleccionada " + ddlHora.SelectedValue;

                respApiConfBatch = new ResponseApiBatch<String>()
                {
                    status = 500,
                    message = "Ha ocurrido un error al actualizar la informacion"
                };

                return respApiConfBatch;
            }

            respApiConfBatch = respApi;
        }
        catch (Exception e)
        {
            lblMensajeApiUpdateConfigBatch.Text = e.Message;
            lblMensajeApiUpdateCronBatch.Text = "Se mantiene el horario de las tarea programadas.";
            OKMessageBox1.ShowMessage(handleMessageError(), "Exception");

            respApiConfBatch = new ResponseApiBatch<String>()
            {
                status = 500,
                message = e.Message
            };

            return respApiConfBatch;
        }

        return respApiConfBatch;
    }

    protected ResponseApiBatch<UpdateBatchModel> addItemsConfBatch()
    {
        lblMensajeApiUpdateConfigBatch.Text = "";
        lblCodeApiUpdateConfigBatch.Text = "";
        var respApiConfBatch = new ResponseApiBatch<UpdateBatchModel>();

        try
        {
            //Consumo WS que actualizar el CRON al Batch de TC
            string sUrl = _apiClientBatch.getURLApiCreaCommons("configurations/body-items/add");

            // Recuperar datos de la sesión
            HeaderBatch header = (HeaderBatch)HttpContext.Current.Session["Header"];

            var requestObject = new AddItemsBodyBatchRequest()
            {
                codeBatchId = header.codigoBatchId,
                codeHeaderBatchId = header.codigoBatchCabecera,
                codeUserDelete = long.Parse(((objUsario)Session["usuarios"]).SCodigoUser),
                listBodyBatch = listBody
            };

            var jsonRequest = new JavaScriptSerializer().Serialize(requestObject);

            var respApi = _apiClientBatch.SendRequest<UpdateBatchModel>(sUrl, jsonRequest, Method.POST);

            if (respApi == null)
            {
                lblCodeApiUpdateConfigBatch.Text = "1";
                lblMensajeApiUpdateConfigBatch.Text = "Ha ocurrido un error al agregar la hora seleccionada " + ddlHora.SelectedValue;

                respApiConfBatch = new ResponseApiBatch<UpdateBatchModel>()
                {
                    status = 1,
                    message = "Ha ocurrido un error al actualizar la informacion"
                };

                return respApiConfBatch;
            }

            respApiConfBatch = respApi;

            if (200 == respApi.status)
            {
                lblMensajeApiUpdateConfigBatch.Text = respApi.data.mesageUpdate;
                string sMensajeError, sEtiqueta;

                CargarHorasCorte(ddlConfBatch.SelectedValue, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        respApiConfBatch = new ResponseApiBatch<UpdateBatchModel>()
                        {
                            status = 500,
                            message = sMensajeAUDI
                        };
                        return respApiConfBatch;
                    }
                    else
                    {
                        respApiConfBatch = new ResponseApiBatch<UpdateBatchModel>()
                        {
                            status = 500,
                            message = sMensajeErrorAUDI
                        };
                        return respApiConfBatch;
                    }
                }

                ActualizarCronBatch();

                this.ResetDropDownList();
            }
        }
        catch (Exception e)
        {
            lblMensajeApiUpdateConfigBatch.Text = e.Message;
            lblMensajeApiUpdateCronBatch.Text = "Se mantiene el horario de las tarea programadas.";
            OKMessageBox1.ShowMessage(handleMessageError(), "Exception");

            respApiConfBatch = new ResponseApiBatch<UpdateBatchModel>()
            {
                status = 500,
                message = e.Message
            };

            return respApiConfBatch;
        }

        return respApiConfBatch;
    }

    private List<string> ObtenerCronBatch()
    {
        List<string> crons = new List<string>();

        // Obtener la información del batch
        clsProceduresConfBatch procBatch = new clsProceduresConfBatch((objGeneral)Session["servidor"]);
        string sError = string.Empty;
        DataSet dsInfoBatchProd = procBatch.GetConfBatchProducto(Convert.ToInt32(lblCodigoBatchId.Text), Convert.ToInt32(lblCodigoCabecera.Text), out sError);

        // Verificar si hay errores en la obtención de datos
        if (!string.IsNullOrEmpty(sError))
        {
            log.Info("sError ObtenerCronBatch: " + sError + "\n");
            OKMessageBox1.ShowMessage(sError, "Actualizar Cron");
            return null;
        }

        // Crear los cron en el formato adecuado
        foreach (DataRow row in dsInfoBatchProd.Tables[1].Rows)
        {
            string cron = CrearCron(row, dsInfoBatchProd.Tables[0].Rows[0]);
            crons.Add(cron);
        }

        return crons;
    }

    private string CrearCron(DataRow bodyRow, DataRow headerRow)
    {
        return string.Format("{0} {1} {2} {3} {4} {5} {6}",
            bodyRow["SEGUNDOS"],
            bodyRow["MINUTOS"],
            bodyRow["HORA"],
            headerRow["DIAMES"],
            headerRow["MES"],
            headerRow["DIASEMANA"],
            headerRow["ANIO"]);
    }

    private bool ActualizarCronBatchTC(List<string> crons)
    {
        lblMensajeApiUpdateCronBatch.Text = "";
        string nameTask = int.Parse(ddlConfBatch.SelectedValue) == 1 ? "batch_tc_mora" : "batch_tc";
        string sUrl = _apiClientBatch.getURLApiBatch("update-cron", int.Parse(ddlConfBatch.SelectedValue));

        JsonRequestUpdateCron request = new JsonRequestUpdateCron()
        {
            nameTask = nameTask,
            newCrons = crons
        };

        string jsonRequest = new JavaScriptSerializer().Serialize(request);

        var respApi = _apiClientBatch.SendRequest<String>(sUrl, jsonRequest, Method.POST);

        if (respApi != null)
            lblMensajeApiUpdateCronBatch.Text = respApi.data;

        return respApi != null;
    }

    protected string handleMessageError()
    {
        string hours = "<div>" + "<p style= 'color: blue; font-weight: bold;'>HORAS PROGRAMADAS: </p> " + lblMensajeApiUpdateConfigBatch.Text + "</div>";
        string cron = "<div>" + "<p style= 'color: blue; font-weight: bold;'>TAREA PROGRAMADA: </p> " + lblMensajeApiUpdateCronBatch.Text + "</div>";

        string showError = String.IsNullOrEmpty(lblMensajeApiUpdateCronBatch.Text) ? String.Format("{0}", hours) : String.Format("{0} <br> {1}", hours, cron);

        return showError;
    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        txtFechaConsulta_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaConsulta.Text);

        this.ListarPendientesOKPagosBatch();
    }

}