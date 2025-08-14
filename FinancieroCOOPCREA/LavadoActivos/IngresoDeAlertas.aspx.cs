using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatosLavadoActivos;
using CapaDeDatos;
using CapaDeValidacion;

public partial class LavadoActivos_IngresoDeAlertas : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "REGISTRO_ALERTAS";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;
            DataSet ds;

            txtFecha.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            TabContainer2.ActiveTabIndex = 0;

            TipoPersona(out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlTipoPersona.DataValueField = "CODIGO_TIPO_PERSONA";
                ddlTipoPersona.DataTextField = "DESCRIPCION";

                ddlTipoPersona.DataSource = ds.Tables[0];
                ddlTipoPersona.DataBind();

                ddlTipoPersona_SelectedIndexChanged(null, null);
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
    }

    private void TipoPersona(out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        ds = null;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            ds = (new clsLavadoActivos((objGeneral)Session["servidor"])).TipoDePersonas(out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : DATOS TIPO PERSONA";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS TIPO PERSONA";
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

            sEtiqueta = "Exception : DATOS TIPO PERSONA";
            sMensajeError = "Ha ocurrido un error al momento de cargar los datos del tipo de persona." + " <br/> " +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void ListaAlertas(string sCodigoTipoPersona, out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        ds = null;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            ds = (new clsLavadoActivos((objGeneral)Session["servidor"])).ConsultaAlertas(sCodigoTipoPersona, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : LISTA ALERTAS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA ALERTAS";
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

            sEtiqueta = "Exception : LISTA ALERTAS";
            sMensajeError = "Ha ocurrido un error al momento de cargar el listado de las alertas." + " <br/> " +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void GuardarAlertas(string sAccion, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoUsuario, string sCodigoIpoPersona,
                                string sCodigoAlerta, string sCodigoSocio, string sNumeroId, string sNombres, string sObservaciones, string sCodigoTerminal,
                                string sNumeroAlertaInput, out string OutPutNumeroAlerta, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        OutPutNumeroAlerta = "";

        try
        {
            if ((new clsLavadoActivos((objGeneral)Session["servidor"])).GrabarAlertas(sAccion, sCodigoEmpresa, sCodigoSucursal, sCodigoUsuario,
                                                                                       sCodigoIpoPersona, sCodigoAlerta, sCodigoSocio, sNumeroId, sNombres,
                                                                                       sObservaciones, sCodigoTerminal, sNumeroAlertaInput,
                                                                                       out OutPutNumeroAlerta, out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR ALERTAS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR ALERTAS";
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

            sEtiqueta = "Exception : GUARDAR ELIMINAR ALERTAS";
            sMensajeError = "Ha ocurrido un error al momento de procesar los datos..." + "<br/>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void ListaBuscaAlertas(string sFechaInicial, string sFechaFinal, out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        ds = null;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            ds = (new clsLavadoActivos((objGeneral)Session["servidor"])).ConsultaRegistroAlertas(sFechaInicial, sFechaFinal, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : BUSCA ALERTAS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : BUSCA ALERTAS";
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

            sEtiqueta = "Exception : BUSCA ALERTAS";
            sMensajeError = "Ha ocurrido un error al momento de cargar el listado de las alertas." + " <br/> " +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void limpiar()
    {
        lblNumeroRegistro.Text = null;
        txtFecha.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        ddlTipoPersona.SelectedIndex = 0;
        ddlTipoPersona_SelectedIndexChanged(null, null);
        txtObservaciones.Text = null;
        lblCodigoAlerta.Text = null;
        lblDescripccionAlerta.Text = null;
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sOutPutNumeroAlerta, sMensajeError, sEtiqueta;
        DataSet ds;

        if (lblNumeroRegistro.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el número de registro o no se ha seleccionado ningun registro para la eliminacion.");
            return;
        }

        GuardarAlertas("ELIMNAR", ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser,
                      txtCodigoTipoPersona.Text, lblCodigoAlerta.Text, txtCodigoSocio.Text, txtCedula.Text, txtNombreSocio.Text, txtObservaciones.Text,
                      ((objUsario)Session["usuarios"]).SNombreMaquina, lblNumeroRegistro.Text, out sOutPutNumeroAlerta, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            btnGuardar.Enabled = false;
            lblNumeroRegistro.Text = sOutPutNumeroAlerta;
            OKMessageBox1.ShowMessage("Los datos se eliminaro exitosamente.");

            ListaBuscaAlertas(TxtFechaInicial.Text, txtFechaFinal.Text, out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                grdBuscaAlertas.DataSource = ds.Tables[0];
                grdBuscaAlertas.DataBind();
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
            limpiar();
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

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("IngresoDeAlertas.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sOutPutNumeroAlerta, sMensajeError, sEtiqueta;
        DataSet ds;

        if (txtCodigoTipoPersona.Text == "1")
        {
            if (txtCodigoSocio.Text.Length == 0 || txtCedula.Text.Length == 0 || txtNombreSocio.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar los datos de socio.");
                return;
            }
        }
        else
        {
            if (txtNombreSocio.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el Nombre.");
                return;
            }
        }

        string sValidaCedula = (new clsValidacion()).ValidaCedulaRUC(txtCedula.Text, (objGeneral)Session["servidor"], out sMensajeError);
        if (sMensajeError.Length != 0)
        {
        
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA CÉDULA", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA CÉDULA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        if (lblCodigoAlerta.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que seleccionar una alerta para guardar la información.");
            return;
        }

        GuardarAlertas("GRABAR", ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser,
                      txtCodigoTipoPersona.Text, lblCodigoAlerta.Text, txtCodigoSocio.Text, txtCedula.Text, txtNombreSocio.Text, txtObservaciones.Text,
                      ((objUsario)Session["usuarios"]).SNombreMaquina, lblNumeroRegistro.Text, out sOutPutNumeroAlerta, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            lblNumeroRegistro.Text = sOutPutNumeroAlerta;
            OKMessageBox1.ShowMessage("Los datos de guardaron exitosamente.");

            ListaBuscaAlertas(TxtFechaInicial.Text, txtFechaFinal.Text, out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                grdBuscaAlertas.DataSource = ds.Tables[0];
                grdBuscaAlertas.DataBind();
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
        SINOMessageBox1.ShowMessage("¿Esta seguro de eliminar la alerta?");
    }

    protected void btnBuscaSocio_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "../ListadoSocioPopupIngre.aspx?tipo=1");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

    protected void txtCodigoSocio_TextChanged(object sender, EventArgs e)
    {
        try
        {
            txtCedula.Text = null;
            txtNombreSocio.Text = null;

            r2d2 rd = new r2d2();
            List<string> L = rd.sith(txtCodigoSocio.Text);
            txtCodigoSocio.Text = L[0].ToString();

            //DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres nombres_socio, mcli_numero_id  from socios where codigo_socio=" + txtCodigoSocio.Text, out sError));
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select nombres_socio, mcli_numero_id  from v_datos_socios where codigo_socio = " + txtCodigoSocio.Text, out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    txtNombreSocio.Text = ds.Tables[0].Rows[0]["nombres_socio"].ToString();
                    txtCedula.Text = ds.Tables[0].Rows[0]["mcli_numero_id"].ToString();
                }
                else
                {
                    txtCodigoSocio.Text = null;
                    OKMessageBox1.ShowMessage("El códito del socio ingresado esta incorrecto.");
                }
            }
            else
            {
                txtCodigoSocio.Text = null;
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS DEL SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS DEL SOCIO");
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
            txtCodigoSocio.Text = null;
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS DEL SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS DEL SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlTipoPersona_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds;

        lblNumRegAlerta.Text = "0";

        txtCodigoTipoPersona.Text = ddlTipoPersona.SelectedValue;
        lblEtiquetaTipoPersona.Text = ddlTipoPersona.SelectedItem.ToString();

        txtCodigoSocio.Enabled = false;
        txtCedula.Enabled = false;
        txtNombreSocio.Enabled = false;

        btnBuscaSocio.Enabled = false;

        txtCodigoSocio.Text = null;
        txtCedula.Text = null;
        txtNombreSocio.Text = null;

        if (txtCodigoTipoPersona.Text == "1")
        {
            txtCodigoSocio.Enabled = true;
            btnBuscaSocio.Enabled = true;
        }
        else
        {
            txtCedula.Enabled = true;
            txtNombreSocio.Enabled = true;
        }

        ListaAlertas(txtCodigoTipoPersona.Text, out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            grdAlertas.DataSource = ds.Tables[0];
            grdAlertas.DataBind();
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

    protected void grdAlertas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                grdAlertas.Rows[int.Parse(lblNumRegAlerta.Text)].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdAlertas.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumRegAlerta.Text = rowNum.ToString();

                lblCodigoAlerta.Text = ((Label)grdAlertas.Rows[rowNum].FindControl("lblCodigoAlertaGRDALERTA")).Text;
                lblDescripccionAlerta.Text = ((Label)grdAlertas.Rows[rowNum].FindControl("lblDescripcionAlertaGRDALERTA")).Text;
            }
            catch (Exception ex)
            {
                txtCodigoSocio.Text = null;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR ALERTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR ALERTAS");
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

    protected void grdBuscaAlertas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                grdBuscaAlertas.Rows[int.Parse(lblNumeroRegBusca.Text)].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdBuscaAlertas.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumeroRegBusca.Text = rowNum.ToString();

                lblNumeroRegistro.Text = ((Label)grdBuscaAlertas.Rows[rowNum].FindControl("lblNumeroAlertaGRDBUSALERTA")).Text;
                txtFecha.Text = Convert.ToDateTime(((Label)grdBuscaAlertas.Rows[rowNum].FindControl("lblFechaGRDBUSALERTA")).Text).ToString("dd/MM/yyyy");
                ddlTipoPersona.SelectedValue = ((Label)grdBuscaAlertas.Rows[rowNum].FindControl("lblCodTipoPersonaGRDBUSALERTA")).Text;
                ddlTipoPersona_SelectedIndexChanged(null, null);
                txtCodigoSocio.Text = ((Label)grdBuscaAlertas.Rows[rowNum].FindControl("lblCodigosSocioGRDBUSALERTA")).Text;
                txtCedula.Text = ((Label)grdBuscaAlertas.Rows[rowNum].FindControl("lblNumeroIdGRDBUSALERTA")).Text;
                txtNombreSocio.Text = ((Label)grdBuscaAlertas.Rows[rowNum].FindControl("lblNombreSocioGRDBUSALERTA")).Text;
                txtObservaciones.Text = ((Label)grdBuscaAlertas.Rows[rowNum].FindControl("lblObservacionesGRDBUSALERTA")).Text;
                lblCodigoAlerta.Text = ((Label)grdBuscaAlertas.Rows[rowNum].FindControl("lblCodigoAlertaGRDBUSALERTA")).Text;
                lblDescripccionAlerta.Text = ((Label)grdBuscaAlertas.Rows[rowNum].FindControl("lblDescripcionAlertaGRDBUSALERTA")).Text;

                TabContainer2.ActiveTabIndex = 0;
            }
            catch (Exception ex)
            {
                txtCodigoSocio.Text = null;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR BUSCA ALERTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR BUSCA ALERTAS");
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

    protected void btBuscarAlertas_Click(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;
            DataSet ds;
            lblNumeroRegBusca.Text = "0";

            ListaBuscaAlertas(TxtFechaInicial.Text, txtFechaFinal.Text, out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                grdBuscaAlertas.DataSource = ds.Tables[0];
                grdBuscaAlertas.DataBind();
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
        catch (Exception ex)
        {
            txtCodigoSocio.Text = null;
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCA ALERTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCA ALERTAS");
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