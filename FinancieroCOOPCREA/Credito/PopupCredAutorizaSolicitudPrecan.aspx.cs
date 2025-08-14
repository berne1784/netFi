using CapaDatosObjetos;
using CapaDeDatosCredito;
using CapaDeValidacion;
using CapaSPI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Credito_PopupCredAutorizaSolicitudPrecan : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;

    const string CODIGO_OPCION = "PopupCredAutorizaSolicitudPrecan";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            lblNumeroCreditoSoli.Text = Request.QueryString["NUMERO_CREDITO"];

            if (lblNumeroCreditoSoli.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar un crédito.");
                return;
            }

            lblAccion.Text = "GRABAR";

            divDatosInstituciones.Visible = false;
            ddlTipInsFinan.Enabled = false;
            txtValorInstitucion.Enabled = false;
            txtNomBusInsFinanciera.Enabled = false;
            btnBuscar.Enabled = false;

            txtNomBusInsFinanciera.Text = null;
            txtValorInstitucion.Text = null;

            grdBusquedaInsituciones.DataSource = null;
            grdBusquedaInsituciones.DataBind();

            CargarTiposInstituciones();
            ListaConceptos();
            listaEstados();

            recuperaSolicitud(lblNumeroCreditoSoli.Text, out sMensajeError, out sEtiqueta);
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

    #region PRECANCELACION DE CREDITO
    private void listaEstados()
    {
        string sPV_Error;
        DataTable dt = new DataTable("ESTADOS");

        try
        {
            dt.Columns.Add("CODIGO_CAMPO1");
            dt.Columns.Add("DESCRIPCION_CAMPO");

            DataSet ds = (new clsPagosCredito((objGeneral)Session["servidor"])).estadoPrecancela("27", out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    //--DIR_NEG = Director de negocios
                    //--ASIS_NEG = Asistente de Negocios.
                    //--ANL_CRED = Analista de credito.
                    //--Tienen la opcion de eliminar las solicitudes.
                    if (((objUsario)Session["usuarios"]).SCodigoRol == "DIR_NEG" || ((objUsario)Session["usuarios"]).SCodigoRol == "ASIS_NEG" || ((objUsario)Session["usuarios"]).SCodigoRol == "ANL_CRED")
                    {
                        ddlEstados.DataTextField = "DESCRIPCION_CAMPO";
                        ddlEstados.DataValueField = "CODIGO_CAMPO1";

                        ddlEstados.DataSource = ds.Tables[0];
                        ddlEstados.DataBind();
                    }
                    else
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            if (ds.Tables[0].Rows[i]["CODIGO_CAMPO1"].ToString() != "E")
                            {
                                DataRow dw = dt.NewRow();

                                dw["CODIGO_CAMPO1"] = ds.Tables[0].Rows[i]["CODIGO_CAMPO1"].ToString();
                                dw["DESCRIPCION_CAMPO"] = ds.Tables[0].Rows[i]["DESCRIPCION_CAMPO"].ToString();

                                dt.Rows.Add(dw);

                                ddlEstados.DataTextField = "DESCRIPCION_CAMPO";
                                ddlEstados.DataValueField = "CODIGO_CAMPO1";

                                ddlEstados.DataSource = dt;
                                ddlEstados.DataBind();
                            }
                        }
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTA ESTADOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTA ESTADOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA ESTADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA ESTADOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: LISTA ESTADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA ESTADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    private void ListaConceptos()
    {
        try
        {
            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).ListaConceptos(out sError);
            if (sError.Length == 0)
            {
                ddlConceptoPrecancelacion.DataTextField = "CONCEPTO";
                ddlConceptoPrecancelacion.DataValueField = "CODIGO";

                ddlConceptoPrecancelacion.DataSource = dt.Tables[0];
                ddlConceptoPrecancelacion.DataBind();

                ddlConceptoPrecancelacion_SelectedIndexChanged(1, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA CONCEPTOS", "" + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA CONCEPTOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: LISTA CONCEPTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA CONCEPTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void CargarTiposInstituciones()
    {
        string sPVError;

        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsSPI(objGen)).ListarTiposInstitucionesSPI1(out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlTipInsFinan.DataValueField = "CODIGO";
                    ddlTipInsFinan.DataTextField = "DESCRIPCION";
                    ddlTipInsFinan.DataSource = dt.Tables[0];
                    ddlTipInsFinan.DataBind();

                    txtCodTipInsFinan.Text = ddlTipInsFinan.SelectedValue;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPVError);
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR TIPOS INSTITUCIONES SPI1");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR TIPOS INSTITUCIONES SPI1");
        }

    }

    private void cargaSubconceptos(string sCodigo, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = (new clsPagosCredito(objGen)).listaSubConceptos(sCodigo, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlSubConceptos.DataValueField = "CODIGO_SUBCONCE_PRE";
                    ddlSubConceptos.DataTextField = "DESCRIPCION";
                    ddlSubConceptos.DataSource = ds.Tables[0];
                    ddlSubConceptos.DataBind();

                    ddlSubConceptos_SelectedIndexChanged(1, null);

                    if (ds.Tables[0].Rows.Count == 0)
                        divSubConceptos.Visible = false;
                    else
                        divSubConceptos.Visible = true;
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD: LISTA SUBCONCEPTOS";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR: LISTA SUBCONCEPTOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception: LISTA SUBCONCEPTOS";
            sMensajeError = "" + ex;
        }

    }

    private void recuperaSolicitud(string sNumeroCredito, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            ddlConceptoPrecancelacion.Enabled = true;
            ddlSubConceptos.Enabled = true;
            ddlTipInsFinan.Enabled = true;
            txtValorInstitucion.Enabled = true;
            btnBuscar.Visible = true;
            grdBusquedaInsituciones.Enabled = true;
            btnRegistrarPago.Visible = true;

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = (new clsPagosCredito(objGen)).datosSolicitudPrecancela(sNumeroCredito, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count == 0)
                        return;

                    lblNumeroSolicitud.Text = ds.Tables[0].Rows[0]["codigo_soli_precancela"].ToString();
                    ddlConceptoPrecancelacion.SelectedValue = ds.Tables[0].Rows[0]["cod_concep_precancela"].ToString();
                    ddlConceptoPrecancelacion_SelectedIndexChanged(2, null);

                    if (divSubConceptos.Visible == true)
                    {
                        ddlSubConceptos.SelectedValue = ds.Tables[0].Rows[0]["codigo_subconce_pre"].ToString();
                        ddlSubConceptos_SelectedIndexChanged(2, null);
                    }

                    txtObsPrecancelacion.Text = ds.Tables[0].Rows[0]["OBSERVACIONES"].ToString();

                    if (ddlConceptoPrecancelacion.SelectedValue == "1")
                    {
                        ddlTipInsFinan.SelectedValue = ds.Tables[1].Rows[0]["codigo"].ToString();
                        txtCodTipInsFinan.Text = ddlTipInsFinan.SelectedValue;
                        txtValorInstitucion.Text = ds.Tables[1].Rows[0]["monto_cancelar"].ToString();

                        grdBusquedaInsituciones.DataSource = ds.Tables[1];
                        grdBusquedaInsituciones.DataBind();

                        lblCuentaCorrienteIns.Text = ((Label)grdBusquedaInsituciones.Rows[0].FindControl("lblCtaCorrienteGRDINS")).Text;
                    }

                    if (ds.Tables[0].Rows[0]["estado"].ToString() == "P")
                        lblEstado.Text = "PENDIENTE";

                    if (ds.Tables[0].Rows[0]["estado"].ToString() == "A")
                        lblEstado.Text = "AUTORIZADO";

                    if (ds.Tables[0].Rows[0]["estado"].ToString() == "N")
                        lblEstado.Text = "NEGADO";

                    if (ds.Tables[0].Rows[0]["estado"].ToString() == "E")
                        lblEstado.Text = "ELIMINADO";

                    ddlEstados.SelectedValue = ds.Tables[0].Rows[0]["estado"].ToString();

                    if (ds.Tables[0].Rows[0]["estado"].ToString() != "P")
                    {
                        txtObsPrecancelacion.Text = ds.Tables[0].Rows[0]["observaciones_act"].ToString();
                        ddlConceptoPrecancelacion.Enabled = false;
                        ddlSubConceptos.Enabled = false;
                        ddlTipInsFinan.Enabled = false;
                        txtValorInstitucion.Enabled = false;
                        btnBuscar.Visible = false;
                        grdBusquedaInsituciones.Enabled = false;
                        btnRegistrarPago.Visible = false;
                        txtObsPrecancelacion.Enabled = false;
                    }

                    lblAccion.Text = "ACTUALIZAR";
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD: RECUPERA SOLICITUD";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR: RECUPERA SOLICITUD";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception: RECUPERA SOLICITUD";
            sMensajeError = "" + ex;
        }
    }

    protected void ddlConceptoPrecancelacion_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        txtCodCeptoPrecancelacion.Text = ddlConceptoPrecancelacion.SelectedValue;

        divDatosInstituciones.Visible = false;
        if (ddlConceptoPrecancelacion.SelectedValue == "1")
        {
            ddlTipInsFinan.Enabled = true;
            txtValorInstitucion.Enabled = true;
            txtNomBusInsFinanciera.Enabled = true;
            btnBuscar.Enabled = true;
            divDatosInstituciones.Visible = true;
        }

        cargaSubconceptos(ddlConceptoPrecancelacion.SelectedValue, out sMensajeError, out sEtiqueta);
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

    protected void ddlTipInsFinan_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodTipInsFinan.Text = ddlTipInsFinan.SelectedValue;
    }

    protected void ddlSubConceptos_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoSubconceptos.Text = ddlSubConceptos.SelectedValue;
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sPVError;

        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsSPI(objGen)).BuscaInstitucionesSPI1(txtCodTipInsFinan.Text, txtNomBusInsFinanciera.Text, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdBusquedaInsituciones.DataSource = dt.Tables[0];
                    grdBusquedaInsituciones.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPVError);
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : BUSCA INSTITUCIONES SPI1");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : BUSCAR INSTITUCIONES SPI1");
        }
    }

    protected void grdBusquedaInsituciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdBusquedaInsituciones.Rows.Count; i++)
                    grdBusquedaInsituciones.Rows[i].BackColor = System.Drawing.Color.White;

                lblMensajeInstituciones.Text = "";
                lblMensajeInstituciones.ForeColor = System.Drawing.Color.Black;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());


                grdBusquedaInsituciones.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                lblCuentaCorrienteIns.Text = ((Label)grdBusquedaInsituciones.Rows[sNUMROW].FindControl("lblCtaCorrienteGRDINS")).Text;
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

                lblMensajeInstituciones.ForeColor = System.Drawing.Color.DarkRed;
                lblMensajeInstituciones.Text = "Exception : AGREGAR INFORMCIÓN. Ha ocurrido un error al momento de agregar la información." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea;
            }
        }
    }

    protected void btnRegistrarPago_Click(object sender, EventArgs e)
    {
        /*if (lblTipoPago.Text == "1")
            omb_SI2ButtonPressed(null, null);
        else
            omb_SI3ButtonPressed(null, null);*/
        string sPV_Error, sOutPutCodigoSolicitud, sCodigoSubconcepto, sMensajeError, sEtiqueta;
        lblMensajePrecancelaciones.Text = "";

        try
        {
            //----
            DataTable dt = new DataTable();

            dt.Columns.Add("codigo");
            dt.Columns.Add("cta_corriente");
            dt.Columns.Add("monto_cancelar");

            if (ddlConceptoPrecancelacion.SelectedValue == "1")
            {
                if (ddlTipInsFinan.SelectedValue.Length == 0 || lblCuentaCorrienteIns.Text.Length == 0 || txtValorInstitucion.Text.Length == 0)
                {
                    lblMensajePrecancelaciones.Text = "Tiene que completar la información.";
                    return;
                }

                DataRow dw = dt.NewRow();

                dw["codigo"] = ddlTipInsFinan.SelectedValue;
                dw["cta_corriente"] = lblCuentaCorrienteIns.Text;
                dw["monto_cancelar"] = txtValorInstitucion.Text;

                dt.Rows.Add(dw);
            }

            if (divSubConceptos.Visible == true)
                sCodigoSubconcepto = ddlSubConceptos.SelectedValue;
            else
                sCodigoSubconcepto = "-1";

            //----

            //----
            if (ddlEstados.SelectedValue == "P" || ddlEstados.SelectedValue == "E")
            {
                if ((new clsPagosCredito((objGeneral)Session["servidor"])).guardarSolicitudPrecancela("ACTUALIZAR", lblNumeroCreditoSoli.Text, ddlConceptoPrecancelacion.SelectedValue, sCodigoSubconcepto,
                                                                       txtObsPrecancelacion.Text,ddlEstados.SelectedValue, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                       ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                       lblNumeroSolicitud.Text, "P", dt, out sOutPutCodigoSolicitud, out sPV_Error, out sError))
                {
                    if (sPV_Error.Length == 0)
                    {
                        if (ddlEstados.SelectedValue == "P")
                        {
                            lblNumeroSolicitud.Text = sOutPutCodigoSolicitud;
                            lblMensajePrecancelaciones.Text = "La solicitud se guardo exitosamente.";

                            OKMessageBox1.ShowMessage("La solicitud se guardo exitosamente.");
                        }
                        else
                        {
                            lblMensajePrecancelaciones.Text = "La solicitud se elimino exitosamente.";

                            OKMessageBox1.ShowMessage("La solicitud se elimino exitosamente.");

                            lblEstado.Text = "ELIMINADO";

                            btnRegistrarPago.Enabled = false;
                        }
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: ACTUALIZAR SOLICITUD", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            lblMensajePrecancelaciones.Text = sMensajeAUDI;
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: ACTUALIZAR SOLICITUD", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        lblMensajePrecancelaciones.Text = sMensajeAUDI;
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
                if ((new clsPagosCredito((objGeneral)Session["servidor"])).actualizaConfirmacionSolicitud(((objUsario)Session["usuarios"]).SCodigoEmp, lblNumeroSolicitud.Text,
                                                                           lblNumeroCreditoSoli.Text, ddlEstados.SelectedValue, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                           ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                           txtObsPrecancelacion.Text, ((objUsario)Session["usuarios"]).SNombreMaquina, out sPV_Error, out sError))
                {
                    if (sPV_Error.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("La solicitud se guardo exitosamente.");
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: APROBAR SOLICITUD", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            lblMensajePrecancelaciones.Text = sMensajeAUDI;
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: APROBAR SOLICITUD", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        lblMensajePrecancelaciones.Text = sMensajeAUDI;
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: GUARDAR SOLICITUD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensajePrecancelaciones.Text = sMensajeAUDI;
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