using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDatosDAL;
using CapaDeDatosSeguridades;

public partial class configuraciones_ConfigProdCaptaciones : System.Web.UI.Page
{
    string sError, sPVError;
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox3.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI3ButtonPressed);
        SINOMessageBox4.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI4ButtonPressed);
        SINOMessageBox4.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO4ButtonPressed);
        SINOMessageBox5.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI5ButtonPressed);
        SINOMessageBox5.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO5ButtonPressed);
        SINOMessageBox6.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI6ButtonPressed);
        SINOMessageBox6.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO6ButtonPressed);
        SINOMessageBox7.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI7ButtonPressed);
        SINOMessageBox7.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO7ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            CargarMoneda();
            ListarProdColocaciones();

            //*****DATOS PROD TRANSA
            ListaProdTransa();

            ListarParamConfig();

            TabContainer1.ActiveTabIndex = 0;

            TabContainer3.Tabs[0].Visible = false;
            TabContainer3.Tabs[1].Visible = false;
            TabContainer3.Tabs[2].Visible = false;
            TabContainer3.Tabs[3].Visible = false;

            pnlConfiguraTasa.Visible = false;
            PnlMora.Visible = false;
            PnlCupos.Visible = false;
            PnlRubros.Visible = false;

            pnlTransacciones.Visible = false;

            DatosTransacciones();
            ParametrosMora();

            lblNewRubTransa.Text = "NEW";
            lblNewParamMora.Text = "NEW";

            lblCodigoOpcion.Text = "H10_CONFIG_COLOCACIONES";
            lblDescripcionOpcion.Text = "Configuración de Productos Colocaciones";
        }
    }

    public void Auditoria(string sCodOpcion, string sDescripOpcioc, string sAccion)
    {
        try
        {
            if ((new clsAuditoria((objGeneral)Session["servidor"])).GuardarAuditoria(((objUsario)Session["usuarios"]).SCodigoUser, sCodOpcion, sDescripOpcioc,
                                                                                                        sAccion, ((objUsario)Session["usuarios"]).SNombreMaquina, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : AUDITORIA");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : AUDITORIA");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : AUDITORIA");
        }
    }

    void DatosTransacciones()
    {
        dtConfiguraciones.datosrubrostransaDataTable dtRubTransa = new dtConfiguraciones.datosrubrostransaDataTable();
        ViewState.Add("detalle", dtRubTransa);
        grdRubrosTransa.DataSource = dtRubTransa;
        grdRubrosTransa.DataBind();
    }

    void ParametrosMora()
    {
        dtConfiguraciones.ParametrosMoraDataTable dtParamMora = new dtConfiguraciones.ParametrosMoraDataTable();
        ViewState.Add("DetalleMora", dtParamMora);
        grdParamMora.DataSource = dtParamMora;
        grdParamMora.DataBind();
    }

    //************************************************************************************************************************************************************
    //****************FUNCIONES PARA LISTADO DE PRODUCTOS DE CREDITO , PRODUCTOS TRANSA., TRANSACCIONES, Y CONCEPTOS*************
    void CargarMoneda()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosMoneda(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlMoneda.DataValueField = "codigo_moneda";
                ddlMoneda.DataTextField = "descripcion_moneda";
                ddlMoneda.DataSource = dt.Tables[0];
                ddlMoneda.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR MONEDA");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : CARGAR DATOS");
        }
    }

    void ListarProdColocaciones()
    {
        try
        {
            DataSet ds = (new clsProductosColocaciones((objGeneral)Session["servidor"])).ListProdColocaciones(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue, out sError);
            if (sError.Length == 0)
            {
                grdProductoColocaciones.DataSource = ds.Tables[0];
                grdProductoColocaciones.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR PRODUCTOS COLOCACIONES");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR PRODUCTOS COLOCACIONES");
        }
    }

    void ListaProdTransa()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = (new clsProductosColocaciones(objGen)).ListaProdTransa(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue.ToString(), out sError);
            if (sError.Length == 0)
            {
                ddlProducto.DataValueField = "CODIGO_PRODUCTO";
                ddlProducto.DataTextField = "producto";

                ddlProducto.DataSource = ds.Tables[0];
                ddlProducto.DataBind();

                ddlProducto_SelectedIndexChanged(null, null);
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : LISTA DE PRODUCTOS TRANSA.");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex,"Exception : LISTA DE PROCUTOS TRANSA.");
        }
    }

    void ListaTransacciones()
    {
        try
        {
             objGeneral objGen = (objGeneral)Session["servidor"];

             DataSet ds = (new clsProductosColocaciones(objGen)).ListaTransacciones(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue.ToString(), txtCodProdTransa.Text, out sError);
            if (sError.Length == 0)
            {
                ddlTransacciones.DataValueField = "codigo_transaccion";
                ddlTransacciones.DataTextField = "descripcion";

                ddlTransacciones.DataSource = ds.Tables[0];
                ddlTransacciones.DataBind();

                ddlTransacciones_SelectedIndexChanged(null, null);
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR TRANSACCIONES");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex , "Exeption : LISTAR TRANSACCIONES");
        }
    }

    void ListaConceptos()
    {
        try
        {
            if (txtCodProdTransa.Text.Length != 0 && txtCodTransa.Text.Length != 0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet ds = (new clsProductosColocaciones(objGen)).ListaConceptos(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue.ToString(), txtCodProdTransa.Text, txtCodTransa.Text, "", "0", out sError);
                if (sError.Length == 0)
                {
                    ddlConceptos.DataValueField = "codigo_concepto";
                    ddlConceptos.DataTextField = "descripcion";

                    ddlConceptos.DataSource = ds.Tables[0];
                    ddlConceptos.DataBind();

                    ddlConceptos_SelectedIndexChanged(null, null);
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR CONCEPTOS");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Verificar el Código de Producto y Transacción...");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex , "Exception : LISTAR CONCEPTOS");
        }
    }

    //***************FIN FUNCIONES PARA LISTADO DE PRODUCTOS DE CREDITO , PRODUCTOS TRANSA., TRANSACCIONES, Y CONCEPTOS*************
    //*******************************************************************************************************************************************************


    //***************************************************************************************************************
    //************************FUNCIONES PARA LISTAR, VALIDAR, AGREGAR Y ELININAR PARAM. CONFIG.*************
    void ListarParamConfig()
    {
        try
        {
            DataSet ds = (new clsProductosColocaciones((objGeneral)Session["servidor"])).ListParamConfiguracion(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                grdParamDisponibles.DataSource = ds.Tables[0];
                grdParamDisponibles.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR PARAMETROS DISPONIBLES");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR PARAMETROS DISPONIBLES");
        }
    }

    void ListParamAsigProd()
    {
        try
        {
            if (lblCodProdColocaciones.Text.Length != 0)
            {
                DataSet ds = (new clsProductosColocaciones((objGeneral)Session["servidor"])).ListParamConfiProducto(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue, lblCodProdColocaciones.Text, out sError);
                if (sError.Length == 0)
                {
                    grdParamAisgnados.DataSource = ds.Tables[0];
                    grdParamAisgnados.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR PARAMETROS ASIGNADOS");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Seleccionar un Producto...");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR PARAMETROS ASIGNADOS");
        }
    }

    void AsignarParametrosColocaciones(out string MensajeError)
    {
        MensajeError = "";
        try
        {

            for (int i = 0; i < grdParamDisponibles.Rows.Count; i++)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];

                if (((CheckBox)grdParamDisponibles.Rows[i].FindControl("chkSelecciona")).Checked)
                {

                    if ((new clsProductosColocaciones(objGen)).GuardarAsignacionParamConfig(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, ddlMoneda.SelectedValue, lblCodProdColocaciones.Text, ((Label)grdParamDisponibles.Rows[i].FindControl("lblCodColocacionGRD")).Text, lblSoliAsigna.Text, out sPVError, out sError))
                    {
                        if (sPVError.Length != 0)
                        {
                            MensajeError = "MENSAJE BD : ASIGNAR PARAMETROS <br>" + sPVError + "<br>" +
                                                 "Código Prod.: " + lblCodProdColocaciones.Text + "<br>" +
                                                 "Código Colocación: " + ((Label)grdParamDisponibles.Rows[i].FindControl("lblCodColocacionGRD")).Text +
                                                 "Descripcion: " + ((Label)grdParamDisponibles.Rows[i].FindControl("lblDesColocacionGRD")).Text;
                            return;
                        }
                    }
                    else
                    {
                        MensajeError = "ERROR : GUARDAR ROL OPCIONES <br>" + sError + "<br>" +
                                                 "Código Prod.: " + lblCodProdColocaciones.Text + "<br>" +
                                                 "Código Colocación: " + ((Label)grdParamDisponibles.Rows[i].FindControl("lblCodColocacionGRD")).Text +
                                                 "Descripcion: " + ((Label)grdParamDisponibles.Rows[i].FindControl("lblDesColocacionGRD")).Text;
                        return;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            MensajeError = "" + ex;
            return;
        }
    }

    void EliminarParametrosColocaciones(out string MensajeError)
    {
        MensajeError = "";
        try
        {
            for (int i = 0; i < grdParamAisgnados.Rows.Count; i++)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];

                if (((CheckBox)grdParamAisgnados.Rows[i].FindControl("chkSeleccionaAsig")).Checked)
                {

                    if ((new clsProductosColocaciones(objGen)).GuardarAsignacionParamConfig(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, ddlMoneda.SelectedValue, lblCodProdColocaciones.Text, ((Label)grdParamAisgnados.Rows[i].FindControl("lblCodColocaAsigGRD")).Text, lblSoliAsigna.Text, out sPVError, out sError))
                    {
                        if (sPVError.Length != 0)
                        {
                            MensajeError = "MENSAJE BD : ELIMINAR PARAMETROS <br>" + sPVError + "<br>" +
                                                 "Código Prod.: " + ((Label)grdParamAisgnados.Rows[i].FindControl("lblCodProdAsigGRD")).Text + "<br>" +
                                                 "Código Colocación: " + ((Label)grdParamAisgnados.Rows[i].FindControl("lblCodColocaAsigGRD")).Text +
                                                 "Descripcion: " + ((Label)grdParamAisgnados.Rows[i].FindControl("lblDescColocaAsigGRD")).Text;
                            return;
                        }
                    }
                    else
                    {
                        MensajeError = "ERROR : ELIMINAR PARAMETROS <br>" + sError + "<br>" +
                                                 "Código Prod.: " + ((Label)grdParamAisgnados.Rows[i].FindControl("lblCodProdAsigGRD")).Text + "<br>" +
                                                 "Código Colocación: " + ((Label)grdParamAisgnados.Rows[i].FindControl("lblCodColocaAsigGRD")).Text +
                                                 "Descripcion: " + ((Label)grdParamAisgnados.Rows[i].FindControl("lblDescColocaAsigGRD")).Text;
                        return;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            MensajeError = "" + ex;
            return;
        }
    }

    public void ValidaOpcionesSeleccionados(out string val, out string error)
    {
        val = "";
        error = "";
        try
        {
            for (int i = 0; i < grdParamDisponibles.Rows.Count; i++)
            {
                if (((CheckBox)grdParamDisponibles.Rows[i].FindControl("chkSelecciona")).Checked)
                {
                    val = "1";
                }
            }
            return;
        }
        catch (Exception ex)
        {
            error = "Exception : VALIDAR OPCIONES<br>" + ex;
            return;
        }
    }

    public void ValidaOpcionesSeleccionadosElimina(out string val, out string error)
    {
        val = "";
        error = "";
        try
        {
            for (int i = 0; i < grdParamAisgnados.Rows.Count; i++)
            {
                if (((CheckBox)grdParamAisgnados.Rows[i].FindControl("chkSeleccionaAsig")).Checked)
                {
                    val = "1";
                }
            }
            return;
        }
        catch (Exception ex)
        {
            error = "Exception : VALIDAR OPCIONES<br>" + ex;
            return;
        }
    }

    public void QuitarCheck(out string val, out string error)
    {
        val = "";
        error = "";
        try
        {
            for (int i = 0; i < grdParamDisponibles.Rows.Count; i++)
            {
                if (((CheckBox)grdParamDisponibles.Rows[i].FindControl("chkSelecciona")).Checked == true)
                {
                    ((CheckBox)grdParamDisponibles.Rows[i].FindControl("chkSelecciona")).Checked = false;
                }
            }
            return;
        }
        catch (Exception ex)
        {
            error = "Exception : QUITAR CHECK<br>" + ex;
            return;
        }
    }

    public void QuitarCheckParamAsig(out string val, out string error)
    {
        val = "";
        error = "";
        try
        {
            for (int i = 0; i < grdParamAisgnados.Rows.Count; i++)
            {
                if (((CheckBox)grdParamAisgnados.Rows[i].FindControl("chkSeleccionaAsig")).Checked == true)
                {
                    ((CheckBox)grdParamAisgnados.Rows[i].FindControl("chkSeleccionaAsig")).Checked = false;
                }
            }
            return;
        }
        catch (Exception ex)
        {
            error = "Exception : QUITAR CHECK PARAM. ASIG<br>" + ex;
            return;
        }
    }


    //********************************************FIN FUNCIONES PARA LISTAR, VALIDAR, AGREGAR Y ELININAR PARAM. CONFIG. *************
    //***************************************************************************************************************




    //***************************************************************************************************************
    //********************************************FUNCIONES PARA MANTENIMIENTO TASAS DE INTERES *************
    void ListarTasaInteres()
    {
        try
        {
            if (lblCodProdColocaciones.Text.Length != 0)
            {
                if (lblCodColocacion.Text.Length != 0)
                {
                    DataSet ds = (new clsProductosColocaciones((objGeneral)Session["servidor"])).ListaTasaProducto(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue, lblCodProdColocaciones.Text, lblCodColocacion.Text, out sError);
                    if (sError.Length == 0)
                    {
                        grdConfigTasaProductos.DataSource = ds.Tables[0];
                        grdConfigTasaProductos.DataBind();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sError, "ERROR : LISTA TASA");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("Tiene que Selccionar un Parametro...");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar un Producto....");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTA TASA");
        }
    }

    void GuardarTasaInteres()
    {
        DateTime date;
        string sCodigoTasa;
        try
        {
            if (txtTasa.Text.Length != 0 && ddlTipoVP.SelectedValue.Length != 0 && ddlPeriodicidad.SelectedValue.Length != 0 &&
                txtFecDesde.Text.Length != 0 && txtFecHasta.Text.Length != 0 && ddlModInteres.SelectedValue.Length != 0)
            {
                if (DateTime.TryParseExact(txtFecDesde.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                    System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFecHasta.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                    System.Globalization.DateTimeStyles.None, out date))
                {
                    if (Convert.ToDateTime(txtFecDesde.Text) > Convert.ToDateTime(txtFecHasta.Text))
                    {
                        OKMessageBox1.ShowMessage("La Fecha Inicial no puede ser Mayor a la Fecha Final...");
                        return;
                    }
                    objGeneral objGen = (objGeneral)Session["servidor"];

                    if ((new clsProductosColocaciones(objGen)).GuardarTasaProducto(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, ddlMoneda.SelectedValue,
                                                                                   lblCodProdColocaciones.Text, lblCodColocacion.Text, ddlTipoVP.SelectedValue,
                                                                                   ddlPeriodicidad.SelectedValue, lblCodTasaInt.Text, txtTasa.Text, txtFecDesde.Text,
                                                                                   txtFecHasta.Text, ddlModInteres.SelectedValue, lblSoliInteres.Text, out sCodigoTasa, out sPVError, out sError))
                    {
                        if (sPVError.Length == 0)
                        {
                            if (lblSoliInteres.Text == "GRABAR")
                            {
                                Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "GRABAR_TASA_INTERES");
                                OKMessageBox1.ShowMessage("La Configuración del Interes se Guardo Exitosamente...");
                                ListarTasaInteres();

                                lblCodTasaInt.Text = sCodigoTasa;
                            }
                            else
                            {
                                Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR_TASA_INTERES");
                                OKMessageBox1.ShowMessage("La Configuración del Interes se Elimino Exitosamente...");
                                ListarTasaInteres();
                            }
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : GUARDAR CONFIG. TASA INTERES");
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sError, "ERROR : GUARDAR CONFIG. TASA INTERES");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("Una de las Fechas no Tiene el Formato Correcto...(dd/MM/yyyy)");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Completar los Datos para el Ingreso de la Tasa de Interes...");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : GUARDAR PARAMETROS CONFIGURACION");
        }
    }
    //********************************************FIN FUNCIONES PARA MANTENIMIENTO TASAS DE INTERES *************
    //***************************************************************************************************************


    //***************************************************************************************************************
    //********************************************FUNCIONES PARA MANTENIMIENTO DE MORA *************
    void ListarMoraInteres()
    {
        try
        {
            if (lblCodProdColocaciones.Text.Length != 0)
            {
                if (lblCodColocacion.Text.Length != 0)
                {
                    DataSet ds = (new clsProductosColocaciones((objGeneral)Session["servidor"])).ListaMoraProductos(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue, lblCodProdColocaciones.Text, lblCodColocacion.Text, out sError);
                    if (sError.Length == 0)
                    {
                        grdMora.DataSource = ds.Tables[0];
                        grdMora.DataBind();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR MORA");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("Tiene que Selccionar un Parametro...");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar un Producto....");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR MORA");
        }
    }

    void ListParamMora()
    {
        try
        {
            if (lblCodGrupProd.Text.Length != 0)
            {
                DataSet ds = (new clsProductosColocaciones((objGeneral)Session["servidor"])).ListaParamMora(lblCodGrupProd.Text, out sPVError, out sError);
                if (sError.Length == 0)
                {
                    if (sPVError.Length == 0)
                    {
                        dtConfiguraciones.ParametrosMoraDataTable dtParamMora = new dtConfiguraciones.ParametrosMoraDataTable();
                        dtParamMora.Merge(ds.Tables[0], true, MissingSchemaAction.Ignore);
                        ViewState.Add("DetalleMora", dtParamMora);
                        grdParamMora.DataSource = dtParamMora;
                        grdParamMora.DataBind();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sPVError , "MENSAJE BD : LISTAR PARAM. MORA");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR PARAM. MORA");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar un Producto....");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR PARAM. MORA");
        }
    }

    void GuardarMoraProd()
    {
        DateTime date;
        string sCodigoMora;
        try
        {
            if (txtTasaMora.Text.Length != 0 && ddlValPorcMora.SelectedValue.Length != 0 && ddlPeriodicidadMora.SelectedValue.Length != 0 &&
                txtFechaDesdeMora.Text.Length != 0 && txtFechaHastMora.Text.Length != 0)
            {
                if (DateTime.TryParseExact(txtFechaDesdeMora.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                    System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaHastMora.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                    System.Globalization.DateTimeStyles.None, out date))
                {
                    if (Convert.ToDateTime(txtFechaDesdeMora.Text) > Convert.ToDateTime(txtFechaHastMora.Text))
                    {
                        OKMessageBox1.ShowMessage("La Fecha Inicial no puede ser Mayor a la Fecha Final...");
                        return;
                    }
                    objGeneral objGen = (objGeneral)Session["servidor"];

                    DataSet ds = new DataSet();

                    DataTable dt = new DataTable("ParamMora");

                    dt.Columns.Add("Pn_codigo_grupo");
                    dt.Columns.Add("Pn_dias_mora_ini");
                    dt.Columns.Add("Pn_dias_mora_fin");
                    dt.Columns.Add("Pn_recargo_mpra");

                    if (grdParamMora.Rows.Count != 0)
                    {
                        for (int i = 0; i < grdParamMora.Rows.Count; i++)
                        {
                            DataRow dw = dt.NewRow();

                            dw["Pn_codigo_grupo"] = ((Label)grdParamMora.Rows[i].FindControl("lblCodGrupoGRDPARAMMORA")).Text;
                            dw["Pn_dias_mora_ini"] = ((Label)grdParamMora.Rows[i].FindControl("lblDiasMoraGRDPARAMMORA")).Text;
                            dw["Pn_dias_mora_fin"] = ((Label)grdParamMora.Rows[i].FindControl("lblDiasMoraFinGRDPARAMMORA")).Text;
                            dw["Pn_recargo_mpra"] = ((Label)grdParamMora.Rows[i].FindControl("lblRecargoMoraGRDPARAMMORA")).Text;

                            dt.Rows.Add(dw);
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Tiene que Ingresar los Parámetros de la Mora....");
                        return;
                    }

                    ds.Tables.Add(dt);

                    if ((new clsProductosColocaciones(objGen)).GuardarMoraProducto(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, ddlMoneda.SelectedValue,
                                                                                   lblCodProdColocaciones.Text, lblCodColocacion.Text, lblCodigoMoraInt.Text,
                                                                                   ddlValPorcMora.SelectedValue, ddlPeriodicidadMora.SelectedValue, txtTasaMora.Text,
                                                                                   txtFechaDesdeMora.Text, txtFechaHastMora.Text, lblSolicitudMora.Text,ds ,out sCodigoMora, out sPVError, out sError))
                    {
                        if (sPVError.Length == 0)
                        {
                            if (lblSolicitudMora.Text == "GRABAR")
                            {
                                Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "GRABAR_MORA");
                                OKMessageBox1.ShowMessage("La Configuración de la Mora se Guardo Exitosamente...");
                                ListarMoraInteres();
                                ListParamMora();
                                lblCodigoMoraInt.Text = sCodigoMora;
                            }
                            else
                            {
                                Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR_MORA");
                                OKMessageBox1.ShowMessage("La Configuración de la Mora se Elimino Exitosamente...");
                                ListarMoraInteres();
                            }
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : GUARDAR CONFIG. MORA");
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sError, "ERROR : GUARDAR CONFIG. MORA");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("Una de las Fechas no Tiene el Formato Correcto...(dd/MM/yyyy)");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Completar los Datos para el Ingreso de la Mora...");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : GUARDAR CONFIG. MORA");
        }
    }



    //********************************************FIN FUNCIONES PARA MANTENIMIENTO DE MORA *************
    //***************************************************************************************************************


    //***************************************************************************************************************
    //********************************************FUNCIONES PARA MANTENIMIENTO DE CUPOS *************
    void ListarCuposProductos()
    {
        try
        {
            if (lblCodProdColocaciones.Text.Length != 0)
            {
                if (lblCodColocacion.Text.Length != 0)
                {
                    DataSet ds = (new clsProductosColocaciones((objGeneral)Session["servidor"])).ListaCupoProductos(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue, lblCodProdColocaciones.Text, lblCodColocacion.Text, out sError);
                    if (sError.Length == 0)
                    {
                        grdCupos.DataSource = ds.Tables[0];
                        grdCupos.DataBind();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR CUPOS");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("Tiene que Selccionar un Parametro...");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar un Producto....");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR CUPOS");
        }
    }

    void GuardarCuposProd()
    {
        DateTime date;
        string sCodigoCupo;
        try
        {
            if (txtDesdeCupo.Text.Length != 0 && txtHAstaCupo.Text.Length != 0 && txtFechaIniCupo.Text.Length != 0 && txtFechaFinalCupo.Text.Length != 0 &&
                txtPlazoMesIniCupo.Text.Length != 0 && txtPlazoMesFinCupo.Text.Length != 0)
            {
                if (DateTime.TryParseExact(txtFechaIniCupo.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                    System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinalCupo.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                    System.Globalization.DateTimeStyles.None, out date))
                {
                    if (Convert.ToDecimal(txtDesdeCupo.Text) > Convert.ToDecimal(txtHAstaCupo.Text))
                    {
                        OKMessageBox1.ShowMessage("El Valor de Cupo Incial no puede ser Mayor al Valor del Cupo Final...");
                        return;
                    }

                    if (Convert.ToDateTime(txtFechaIniCupo.Text) > Convert.ToDateTime(txtFechaFinalCupo.Text))
                    {
                        OKMessageBox1.ShowMessage("La Fecha Inicial no puede ser Mayor a la Fecha Final...");
                        return;
                    }

                    if (int.Parse(txtPlazoMesIniCupo.Text) > int.Parse(txtPlazoMesFinCupo.Text))
                    {
                        OKMessageBox1.ShowMessage("EL Plazo Inicial no puede ser Mayor al Plazo Final...");
                        return;
                    }

                    objGeneral objGen = (objGeneral)Session["servidor"];

                    if ((new clsProductosColocaciones(objGen)).GuardarCupoProducto(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, ddlMoneda.SelectedValue,
                                                                                   lblCodProdColocaciones.Text, lblCodColocacion.Text, lblCodigoCupoInt.Text,
                                                                                   txtDesdeCupo.Text, txtHAstaCupo.Text, txtFechaIniCupo.Text, txtFechaFinalCupo.Text,
                                                                                   txtPlazoMesIniCupo.Text, txtPlazoMesFinCupo.Text, lblSolicitudCupo.Text, out sCodigoCupo, out sPVError, out sError))
                    {
                        if (sPVError.Length == 0)
                        {
                            if (lblSolicitudCupo.Text == "GRABAR")
                            {
                                Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "GRABAR_CUPOS");
                                OKMessageBox1.ShowMessage("La Configuración de Cupos se Guardo Exitosamente...");
                                ListarCuposProductos();

                                lblCodigoCupoInt.Text = sCodigoCupo;
                            }
                            else
                            {
                                Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR");
                                OKMessageBox1.ShowMessage("La Configuración de Cupos se Elimino Exitosamente...");
                                ListarCuposProductos();
                            }
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : GUARDAR CONFIG. CUPOS");
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sError, "ERROR : GUARDAR CONFIG. CUPOS");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("Una de las Fechas no Tiene el Formato Correcto...(dd/MM/yyyy)");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Completar los Datos para el Ingreso del Cupo...");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : GUARDAR CONFIG. CUPOS");
        }
    }

    //********************************************FIN FUNCIONES PARA MANTENIMIENTO DE CUPOS *************
    //***************************************************************************************************************



    //***************************************************************************************************************
    //********************************************FUNCIONES PARA MANTENIMIENTO DE RUBROS *************
    void ListarRubros()
    {
        try
        {
            if (lblCodProdColocaciones.Text.Length != 0)
            {
                if (lblCodColocacion.Text.Length != 0)
                {
                    DataSet ds = (new clsProductosColocaciones((objGeneral)Session["servidor"])).ListaRubrosProductos(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue, lblCodProdColocaciones.Text, lblCodColocacion.Text, out sError);
                    if (sError.Length == 0)
                    {
                        grdRubros.DataSource = ds.Tables[0];
                        grdRubros.DataBind();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR RUBROS");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("Tiene que Selccionar un Parametro...");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar un Producto....");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR RUBROS");
        }
    }

    void ListarRubrosTransa()
    {
        try
        {
            if (lblCodRubroInt.Text.Length != 0)
            {
                    DataSet ds = (new clsProductosColocaciones((objGeneral)Session["servidor"])).ListaTransaRubros(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue, lblCodRubroInt.Text, out sError);
                    if (sError.Length == 0)
                    {
                        dtConfiguraciones.datosrubrostransaDataTable dtRubTransa = new dtConfiguraciones.datosrubrostransaDataTable();
                        dtRubTransa.Merge(ds.Tables[0], true, MissingSchemaAction.Ignore);
                        ViewState.Add("detalle", dtRubTransa);
                        grdRubrosTransa.DataSource = dtRubTransa;
                        grdRubrosTransa.DataBind();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR RUBRO TRANSA.");
                    }
            }
            else
            {
                OKMessageBox1.ShowMessage("Verificar el Código de Rubro...");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR RUBRO TRANSA.");
        }
    }

    void GuardarRubrosProd()
    {
        DateTime date;
        string sCodigoRubro;
        try
        {
            if (txtDescripRubros.Text.Length != 0 && ddlTipoRubro.SelectedValue.Length != 0 && txtAbreviadoRubro.Text.Length != 0 && ddlPorcValorRubro.SelectedValue.Length != 0 && txtValorRubro.Text.Length != 0 && ddlTipoCuentaRubro.SelectedValue.Length != 0 &&
                ddlFormaAplicaRubro.SelectedValue.Length != 0 && txtFechaIniRubros.Text.Length != 0 && txtFechaFinRubros.Text.Length != 0 && ddlTipoCalculoRubro.SelectedValue.Length != 0 && ddlObtieneDatosRubros.SelectedValue.Length != 0 &&
                ddlModValorRubros.SelectedValue.Length != 0 && ddlSumValRubros.SelectedValue.Length != 0 && ddlFormaCalRubros.SelectedValue.Length != 0 && ddlCalSalInsoRubros.SelectedValue.Length != 0)
            {
                if (DateTime.TryParseExact(txtFechaIniRubros.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                    System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinRubros.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                    System.Globalization.DateTimeStyles.None, out date))
                {
                    if (Convert.ToDateTime(txtFechaIniRubros.Text) > Convert.ToDateTime(txtFechaFinRubros.Text))
                    {
                        OKMessageBox1.ShowMessage("La Fecha Inicial no puede ser Mayor a la Fecha Final...");
                        return;
                    }

                    objGeneral objGen = (objGeneral)Session["servidor"];

                    DataSet dtA = new DataSet();

                    DataTable dt = new DataTable("ConfigTransa");

                    dt.Columns.Add("Pn_Codigo_Producto");
                    dt.Columns.Add("Pn_Codigo_Transaccion");
                    dt.Columns.Add("Pn_Codigo_Concepto");
                    dt.Columns.Add("Pn_Tipo");

                    if (ddlTipoCuentaRubro.SelectedValue == "S")
                    {
                        if (grdRubrosTransa.Rows.Count != 0)
                        {
                            for (int i = 0; i < grdRubrosTransa.Rows.Count; i++)
                            {
                                DataRow dw = dt.NewRow();

                                dw["Pn_Codigo_Producto"] = ((Label)grdRubrosTransa.Rows[i].FindControl("lblCodProdGRDRUBTRANSA")).Text;
                                dw["Pn_Codigo_Transaccion"] = ((Label)grdRubrosTransa.Rows[i].FindControl("lblCodTransaGRDRUBTRANSA")).Text;
                                dw["Pn_Codigo_Concepto"] = ((Label)grdRubrosTransa.Rows[i].FindControl("lblCodConcepGRDRUBTRANSA")).Text;
                                dw["Pn_Tipo"] = ((Label)grdRubrosTransa.Rows[i].FindControl("lblCodTipoGRDRUBTRANSA")).Text;

                                dt.Rows.Add(dw);
                            }
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage("Para Guardar el Rubro tiene que ingrear la configuración de las Transacciones...");
                            return;
                        }
                    }
                    
                    dtA.Tables.Add(dt);

                    if ((new clsProductosColocaciones(objGen)).GuardarRubrosProducto(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue,
                                                                                   lblCodProdColocaciones.Text, lblCodColocacion.Text, lblCodRubroInt.Text,
                                                                                   txtDescripRubros.Text, ddlTipoRubro.SelectedValue, txtAbreviadoRubro.Text,
                                                                                   ddlPorcValorRubro.SelectedValue, txtValorRubro.Text, ddlTipoCuentaRubro.SelectedValue,
                                                                                   ddlFormaAplicaRubro.SelectedValue, txtFechaIniRubros.Text, txtFechaFinRubros.Text,
                                                                                   ddlTipoCalculoRubro.SelectedValue, ddlObtieneDatosRubros.SelectedValue,
                                                                                   ddlModValorRubros.SelectedValue, ddlSumValRubros.SelectedValue, ddlFormaCalRubros.SelectedValue,
                                                                                   ddlCalSalInsoRubros.SelectedValue, lblSolicitaRubros.Text,dtA,out sCodigoRubro,
                                                                                   out sPVError, out sError))
                    {
                        if (sPVError.Length == 0)
                        {
                            if (lblSolicitaRubros.Text == "GRABAR")
                            {
                                Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "GRABAR_RUBROS");
                                OKMessageBox1.ShowMessage("La Configuración de Rubros se Guardo Exitosamente...");
                                ListarRubros();
                                ListarRubrosTransa();
                                lblCodRubroInt.Text = sCodigoRubro;
                            }
                            else
                            {
                                Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR_RUBROS");
                                OKMessageBox1.ShowMessage("La Configuración de Rubros se Elimino Exitosamente...");
                                ListarRubros();
                            }
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : GUARDAR CONFIG. RUBROS");
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sError, "ERROR : GUARDAR CONFIG. RUBROS");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("Una de las Fechas no Tiene el Formato Correcto...(dd/MM/yyyy)");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Completar los Datos para el Ingreso del Rubro...");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : GUARDAR CONFIG. RUBROS");
        }
    }   

    //********************************************FIN FUNCIONES PARA MANTENIMIENTO DE RUBROS *************
    //***************************************************************************************************************


    //***************************************************************************************************************
    //********************************************EVENTOS MANTENIMIENTO DE PRODUCTOS COLOCACIONES*************

    protected void grdProductoColocaciones_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblActElimina.Text = null;
            lblActElimina.Text = "1";

            lblCodProdColocaciones.Text = ((Label)grdProductoColocaciones.SelectedRow.FindControl("lblCodigoProColocacionesGRD")).Text;
            lblCodGrupProd.Text = ((Label)grdProductoColocaciones.SelectedRow.FindControl("lblCodGrupoProdColoGRD")).Text;

            ListParamAsigProd();

            TabContainer3.ActiveTabIndex = 0;
            TabContainer3.Tabs[0].Visible = false;
            TabContainer3.Tabs[1].Visible = false;
            TabContainer3.Tabs[2].Visible = false;
            TabContainer3.Tabs[3].Visible = false;

            grdConfigTasaProductos.DataSource = null;
            grdConfigTasaProductos.DataBind();

            grdMora.DataSource = null;
            grdMora.DataBind();

            grdCupos.DataSource = null;
            grdCupos.DataBind();

            grdRubros.DataSource = null;
            grdRubros.DataBind();

            omb_NO4ButtonPressed(null, null);
            omb_NO5ButtonPressed(null, null);
            omb_NO6ButtonPressed(null, null);
            omb_NO7ButtonPressed(null, null);

            pnlConfiguraTasa.Visible = false;
            PnlMora.Visible = false;
            PnlCupos.Visible = false;
            PnlRubros.Visible = false;

            TabContainer1.ActiveTabIndex = 1;
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exceprion : SELECCIONAR PRODUCTOS COLOCACIONES");
        }
    }

    //***************************************************************************************************************
    //********************************************FIN EVENTOS MANTENIMIENTO DE PRODUCTOS COLOCACIONES*************

    protected void chkSelecciona_CheckedChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < grdParamDisponibles.Rows.Count; i++)
        {
            if (((CheckBox)grdParamDisponibles.Rows[i].FindControl("chkSelecciona")).Checked)
            {
                grdParamDisponibles.Rows[i].BackColor = System.Drawing.Color.FromArgb(124, 252, 10);
            }
            else
            {
                grdParamDisponibles.Rows[i].BackColor = System.Drawing.Color.White;
            }
        }
    }

    void omb_SI3ButtonPressed(object sender, EventArgs args)
    {
        string Error2, Error1, val;
        lblSoliAsigna.Text = null;
        ValidaOpcionesSeleccionadosElimina(out val, out Error1);
        if (Error1.Length == 0)
        {
            if (val == "1")
            {
                lblSoliAsigna.Text = "ELIMINAR";
                EliminarParametrosColocaciones(out Error2);
                if (Error2.Length == 0)
                {
                    Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR_PARAM_SELECIONADOS");
                    OKMessageBox1.ShowMessage("Los Parámetros se Eliminaron Correctamente...");
                    ListParamAsigProd();
                }
                else
                {
                    OKMessageBox1.ShowMessage(Error2);
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("No se ha Seleccionado Ningun Parametro para la Eliminación...");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage(Error1);
        }
    }

    void omb_SI4ButtonPressed(object sender, EventArgs args)
    {
        if (lblEliminaTasa.Text == "1")
        {
            lblSoliInteres.Text = null;
            lblSoliInteres.Text = "ELIMINAR";
            GuardarTasaInteres();
            omb_NO4ButtonPressed(null, null);
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Selccionar un Registro para la Eliminación...");
        }
    }

    void omb_NO4ButtonPressed(object sender, EventArgs args)
    {
        txtTasa.Text = null;
        ddlTipoVP.SelectedIndex = 0;
        ddlPeriodicidad.SelectedIndex = 0;
        txtFecDesde.Text = null;
        txtFecHasta.Text = null;
        ddlModInteres.SelectedIndex = 0;
        lblEliminaTasa.Text = null;
        lblCodTasaInt.Text = null;
    }

    void omb_SI5ButtonPressed(object sender, EventArgs args)
    {
        if (lblEliminaMora.Text == "1")
        {
            lblSolicitudMora.Text = null;
            lblSolicitudMora.Text = "ELIMINAR";
            GuardarMoraProd();
            omb_NO5ButtonPressed(null, null);
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Selccionar un Registro para la Eliminación...");
        }
    }

    void omb_NO5ButtonPressed(object sender, EventArgs args)
    {
        lblEliminaMora.Text = null;
        lblCodigoMoraInt.Text = null;
        txtTasaMora.Text = null;
        ddlValPorcMora.SelectedIndex = 0;
        ddlPeriodicidadMora.SelectedIndex = 0;
        txtFechaDesdeMora.Text = null;
        txtFechaHastMora.Text = null;
    }

    void omb_SI6ButtonPressed(object sender, EventArgs args)
    {
        if (lblEliminaCupo.Text == "1")
        {
            lblEliminaMora.Text = null;
            lblSolicitudCupo.Text = null;
            lblSolicitudCupo.Text = "ELIMINAR";
            GuardarCuposProd();

            omb_NO6ButtonPressed(null, null);
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Selccionar un Registro para la Eliminación...");
        }
    }

    void omb_NO6ButtonPressed(object sender, EventArgs args)
    {
        lblCodigoCupoInt.Text = null;
        txtDesdeCupo.Text = null;
        txtHAstaCupo.Text = null;
        txtFechaIniCupo.Text = null;
        txtFechaFinalCupo.Text = null;
        txtPlazoMesIniCupo.Text = null;
        txtPlazoMesFinCupo.Text = null;
    }

    void omb_SI7ButtonPressed(object sender, EventArgs args)
    {
        if (lblEliminaRubros.Text == "1")
        {
            lblEliminaRubros.Text = null;
            lblSolicitaRubros.Text = "ELIMINAR";
            GuardarRubrosProd();

            omb_NO7ButtonPressed(null, null);
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Selecccionar un Registro para la Eliminación...");
        }
    }

    void omb_NO7ButtonPressed(object sender, EventArgs args)
    {
        lblCodRubroInt.Text = null;
        txtDescripRubros.Text = null;
        ddlTipoRubro.SelectedIndex = 0;
        txtAbreviadoRubro.Text = null;
        ddlPorcValorRubro.SelectedIndex = 0;
        txtValorRubro.Text = null;
        ddlTipoCuentaRubro.SelectedIndex = 0;
        ddlFormaAplicaRubro.SelectedIndex = 0;
        txtFechaIniRubros.Text = null;
        txtFechaFinRubros.Text = null;
        ddlTipoCalculoRubro.SelectedIndex = 0;
        ddlObtieneDatosRubros.SelectedIndex = 0;
        ddlModValorRubros.SelectedIndex = 0;
        ddlSumValRubros.SelectedIndex = 0;
        ddlFormaCalRubros.SelectedIndex = 0;
        ddlCalSalInsoRubros.SelectedIndex = 0;

        ddlTipoTransaRubro.SelectedIndex = 0;
        ddlTipoTransaRubro.SelectedValue = "1";
        ddlProducto.SelectedIndex = 0;
        ddlProducto_SelectedIndexChanged(null, null);
        ddlTransacciones.SelectedIndex = 0;
        ddlTransacciones_SelectedIndexChanged(null, null);
        ddlConceptos.SelectedIndex = 0;
        ddlConceptos_SelectedIndexChanged(null, null);        
    }    

    protected void chkSeleccionaAsig_CheckedChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < grdParamAisgnados.Rows.Count; i++)
        {
            if (((CheckBox)grdParamAisgnados.Rows[i].FindControl("chkSeleccionaAsig")).Checked)
            {
                grdParamAisgnados.Rows[i].BackColor = System.Drawing.Color.Red;
            }
            else
            {
                grdParamAisgnados.Rows[i].BackColor = System.Drawing.Color.White;
            }
        }
    }
    protected void grdConfigTasaProductos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            lblEliminaTasa.Text = null;
            try
            {
                lblEliminaTasa.Text = "1";
                for (int i = 0; i < grdConfigTasaProductos.Rows.Count; i++)
                    grdConfigTasaProductos.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdConfigTasaProductos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodTasaInt.Text = ((Label)grdConfigTasaProductos.Rows[rowNum].FindControl("lblCodInteresGRD")).Text;
                txtTasa.Text = ((Label)grdConfigTasaProductos.Rows[rowNum].FindControl("lblTasaCONFGRD")).Text;
                ddlTipoVP.SelectedValue = ((Label)grdConfigTasaProductos.Rows[rowNum].FindControl("lblTipoVPCONFGRD")).Text;
                ddlPeriodicidad.SelectedValue = ((Label)grdConfigTasaProductos.Rows[rowNum].FindControl("lblPeriodicidadCONFGRD")).Text;
                txtFecDesde.Text = Convert.ToDateTime(((Label)grdConfigTasaProductos.Rows[rowNum].FindControl("lblFechaDesdeCONFGRD")).Text).ToString("dd/MM/yyyy");
                txtFecHasta.Text = Convert.ToDateTime(((Label)grdConfigTasaProductos.Rows[rowNum].FindControl("lblFechaDesdeHastaCONFGRD")).Text).ToString("dd/MM/yyyy");
                ddlModInteres.SelectedValue = ((Label)grdConfigTasaProductos.Rows[rowNum].FindControl("lblModInteresCONFGRD")).Text;
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR TASA INTERES");
            }
        }
        if (e.CommandName == "eliminar")
        {
            for (int i = 0; i < grdConfigTasaProductos.Rows.Count; i++)
                grdConfigTasaProductos.Rows[i].BackColor = System.Drawing.Color.White;

            int rowNum = int.Parse(e.CommandArgument.ToString());

            grdConfigTasaProductos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

            txtTasa.Text = ((Label)grdConfigTasaProductos.Rows[rowNum].FindControl("lblTasaCONFGRD")).Text;
            ddlTipoVP.SelectedValue = ((Label)grdConfigTasaProductos.Rows[rowNum].FindControl("lblTipoVPCONFGRD")).Text;
            ddlPeriodicidad.SelectedValue = ((Label)grdConfigTasaProductos.Rows[rowNum].FindControl("lblPeriodicidadCONFGRD")).Text;
            txtFecDesde.Text = Convert.ToDateTime(((Label)grdConfigTasaProductos.Rows[rowNum].FindControl("lblFechaDesdeCONFGRD")).Text).ToString("dd/MM/yyyy");
            txtFecHasta.Text = Convert.ToDateTime(((Label)grdConfigTasaProductos.Rows[rowNum].FindControl("lblFechaDesdeHastaCONFGRD")).Text).ToString("dd/MM/yyyy");
            ddlModInteres.SelectedValue = ((Label)grdConfigTasaProductos.Rows[rowNum].FindControl("lblModInteresCONFGRD")).Text;

            SINOMessageBox4.ShowMessage("¿Esta seguro de que desea Eliminar la Configuración de la Tasa de Interes?");
        }
    }
    
    protected void grdMora_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            lblEliminaMora.Text = null;
            try
            {
                lblEliminaMora.Text = "1";
                for (int i = 0; i < grdMora.Rows.Count; i++)
                    grdMora.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdMora.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodigoMoraInt.Text = ((Label)grdMora.Rows[rowNum].FindControl("lblCodMoraGRD")).Text;
                txtTasaMora.Text = ((Label)grdMora.Rows[rowNum].FindControl("lblTasaMoraGRD")).Text;
                ddlValPorcMora.SelectedValue = ((Label)grdMora.Rows[rowNum].FindControl("lblValPorcMoraGRD")).Text;
                ddlPeriodicidadMora.SelectedValue = ((Label)grdMora.Rows[rowNum].FindControl("lblPeriodicidadMoraGRD")).Text;
                txtFechaDesdeMora.Text = Convert.ToDateTime(((Label)grdMora.Rows[rowNum].FindControl("lblFecDesdeMoraGRD")).Text).ToString("dd/MM/yyyy");
                txtFechaHastMora.Text = Convert.ToDateTime(((Label)grdMora.Rows[rowNum].FindControl("lblFecHastaMoraGRD")).Text).ToString("dd/MM/yyyy");
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR MORA");
            }
        }
    }
    protected void grdCupos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            lblEliminaCupo.Text = null;
            try
            {
                lblEliminaCupo.Text = "1";
                for (int i = 0; i < grdCupos.Rows.Count; i++)
                    grdCupos.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdCupos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodigoCupoInt.Text = ((Label)grdCupos.Rows[rowNum].FindControl("lblCodCupoGRD")).Text;
                txtDesdeCupo.Text = ((Label)grdCupos.Rows[rowNum].FindControl("lblDesdeCuposGRD")).Text;
                txtHAstaCupo.Text = ((Label)grdCupos.Rows[rowNum].FindControl("lblHastaCuposGRD")).Text;
                txtFechaIniCupo.Text = Convert.ToDateTime(((Label)grdCupos.Rows[rowNum].FindControl("lblFechaIniCuposGRD")).Text).ToString("dd/MM/yyyy");
                txtFechaFinalCupo.Text = Convert.ToDateTime(((Label)grdCupos.Rows[rowNum].FindControl("lblFechaFinCuposGRD")).Text).ToString("dd/MM/yyyy");
                txtPlazoMesIniCupo.Text = ((Label)grdCupos.Rows[rowNum].FindControl("lblPlaMesIniCuposGRD")).Text;
                txtPlazoMesFinCupo.Text = ((Label)grdCupos.Rows[rowNum].FindControl("lblPlaMesFinCuposGRD")).Text;
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR MORA");
            }
        }
    }

    protected void grdRubros_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            lblEliminaRubros.Text = null;
            try
            {
                lblEliminaRubros.Text = "1";
                for (int i = 0; i < grdRubros.Rows.Count; i++)
                    grdRubros.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdRubros.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodRubroInt.Text = ((Label)grdRubros.Rows[rowNum].FindControl("lblCodigoRubroGRD")).Text;
                txtDescripRubros.Text = ((Label)grdRubros.Rows[rowNum].FindControl("lblDescripRubroGRD")).Text;
                ddlTipoRubro.SelectedValue = ((Label)grdRubros.Rows[rowNum].FindControl("lblTipoRubroGRD")).Text;
                txtAbreviadoRubro.Text = ((Label)grdRubros.Rows[rowNum].FindControl("lblAbreRubroGRD")).Text;
                ddlPorcValorRubro.SelectedValue = ((Label)grdRubros.Rows[rowNum].FindControl("lblPorcValorGRD")).Text;
                txtValorRubro.Text = ((Label)grdRubros.Rows[rowNum].FindControl("lblValorRubroGRD")).Text;
                ddlTipoCuentaRubro.SelectedValue = ((Label)grdRubros.Rows[rowNum].FindControl("lblTipCuentaGRD")).Text;
                ddlTipoCuentaRubro_SelectedIndexChanged(null, null);
                ddlFormaAplicaRubro.SelectedValue = ((Label)grdRubros.Rows[rowNum].FindControl("lblFormaAplicaGRD")).Text;
                txtFechaIniRubros.Text = Convert.ToDateTime(((Label)grdRubros.Rows[rowNum].FindControl("lblFecIniRubroGRD")).Text).ToString("dd/MM/yyyy");
                txtFechaFinRubros.Text = Convert.ToDateTime(((Label)grdRubros.Rows[rowNum].FindControl("lblFechaFinalRubroGRD")).Text).ToString("dd/MM/yyyy");
                ddlTipoCalculoRubro.SelectedValue = ((Label)grdRubros.Rows[rowNum].FindControl("lblTipCalculoRubroGRD")).Text;
                ddlObtieneDatosRubros.SelectedValue = ((Label)grdRubros.Rows[rowNum].FindControl("lblObtieneDatosRubrosGRD")).Text;
                ddlModValorRubros.SelectedValue = ((Label)grdRubros.Rows[rowNum].FindControl("lblModValorRubroGRD")).Text;
                ddlSumValRubros.SelectedValue = ((Label)grdRubros.Rows[rowNum].FindControl("lblSumValSoliRubroGRD")).Text;
                ddlFormaCalRubros.SelectedValue = ((Label)grdRubros.Rows[rowNum].FindControl("lblFormaCalculoRubroGRd")).Text;
                ddlCalSalInsoRubros.SelectedValue = ((Label)grdRubros.Rows[rowNum].FindControl("lblCalSalInsolutoRubroGRD")).Text;

                ListarRubrosTransa();
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR RUBROS");
            }
        }
    }
    protected void grdParamAisgnados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                string Valida, Error;
                for (int i = 0; i < grdParamAisgnados.Rows.Count; i++)
                    grdParamAisgnados.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdParamAisgnados.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                omb_NO4ButtonPressed(null, null);
                omb_NO5ButtonPressed(null, null);
                omb_NO6ButtonPressed(null, null);
                omb_NO7ButtonPressed(null, null);

                lblTituloParametros.Text = null;

                lblCodColocacion.Text = ((Label)grdParamAisgnados.Rows[rowNum].FindControl("lblCodColocaAsigGRD")).Text;

                DatosTransacciones();

                if (lblCodColocacion.Text == "1")
                {
                    lblTituloParametros.Text = "INFORMACIÓN DE LA TASA DE INTERES DEL PRODUCTO";

                    TabContainer3.Tabs[0].Visible = true;
                    TabContainer3.Tabs[1].Visible = false;
                    TabContainer3.Tabs[2].Visible = false;
                    TabContainer3.Tabs[3].Visible = false;

                    pnlConfiguraTasa.Visible = true;
                    PnlMora.Visible = false;
                    PnlCupos.Visible = false;
                    PnlRubros.Visible = false;

                    pnlTransacciones.Visible = false;

                    ListarTasaInteres();
                }
                else
                {
                    if (lblCodColocacion.Text == "2")
                    {
                        lblTituloParametros.Text = "INFORMACIÓN DE LA MORA DEL PRODUCTO";

                        TabContainer3.Tabs[0].Visible = false;
                        TabContainer3.Tabs[1].Visible = true;
                        TabContainer3.Tabs[2].Visible = false;
                        TabContainer3.Tabs[3].Visible = false;

                        pnlConfiguraTasa.Visible = false;
                        PnlMora.Visible = true;
                        PnlCupos.Visible = false;
                        PnlRubros.Visible = false;

                        pnlTransacciones.Visible = false;

                        ListarMoraInteres();

                        ListParamMora();
                    }
                    else
                    {
                        if (lblCodColocacion.Text == "6")
                        {
                            lblTituloParametros.Text = "INFORMACIÓN DE LA CUPOS DEL PRODUCTO";

                            TabContainer3.Tabs[0].Visible = false;
                            TabContainer3.Tabs[1].Visible = false;
                            TabContainer3.Tabs[2].Visible = true;
                            TabContainer3.Tabs[3].Visible = false;

                            pnlConfiguraTasa.Visible = false;
                            PnlMora.Visible = false;
                            PnlCupos.Visible = true;
                            PnlRubros.Visible = false;

                            pnlTransacciones.Visible = false;

                            ListarCuposProductos();
                        }
                        else
                        {
                            if (lblCodColocacion.Text == "9")
                            {
                                lblTituloParametros.Text = "INFORMACIÓN DE LOS RUBROS DEL PRDUCTO";

                                TabContainer3.Tabs[0].Visible = false;
                                TabContainer3.Tabs[1].Visible = false;
                                TabContainer3.Tabs[2].Visible = false;
                                TabContainer3.Tabs[3].Visible = true;

                                pnlConfiguraTasa.Visible = false;
                                PnlMora.Visible = false;
                                PnlCupos.Visible = false;
                                PnlRubros.Visible = true;

                                ddlTipoCuentaRubro_SelectedIndexChanged(null, null);

                                ListarRubros();
                            }
                            else
                            {
                                pnlConfiguraTasa.Visible = false;
                                PnlMora.Visible = false;
                                PnlCupos.Visible = false;
                                PnlRubros.Visible = false;

                                pnlTransacciones.Visible = false;

                                TabContainer3.Tabs[0].Visible = false;
                                TabContainer3.Tabs[1].Visible = false;
                                TabContainer3.Tabs[2].Visible = false;
                                TabContainer3.Tabs[3].Visible = false;
                            }
                        }
                    }
                }

                QuitarCheckParamAsig(out Valida, out Error);
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR PARAM. ASIGNADOS");
            }
        }
    }

    protected void Buttoni_Click(object sender, EventArgs e)
    {
        /*ListarProdColocaciones();
        ListarParamConfig();*/
        Response.Redirect("~/Configuraciones/ConfigProdColocaciones.aspx");
    }

    protected void ddlProducto_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodProdTransa.Text = ddlProducto.SelectedValue;
        ListaTransacciones();
    }
    protected void ddlTransacciones_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodTransa.Text = ddlTransacciones.SelectedValue;
        ListaConceptos();
    }
    protected void ddlConceptos_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodConcepto.Text = ddlConceptos.SelectedValue;
    }
    protected void ddlTipoCuentaRubro_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlTipoCuentaRubro.SelectedValue == "S")
        {
            pnlTransacciones.Visible = true;
        }
        else 
        {
            pnlTransacciones.Visible = false;
        }
    }
    void NuevaTransa()
    {
        ddlProducto.SelectedIndex = 0;
        ddlProducto_SelectedIndexChanged(null, null);
        ddlTransacciones.SelectedIndex = 0;
        ddlTransacciones_SelectedIndexChanged(null, null);
        ddlConceptos.SelectedIndex = 0;
        ddlConceptos_SelectedIndexChanged(null, null);
        lblNewRubTransa.Text = "NEW";
    }
    protected void grdRubrosTransa_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdRubrosTransa.Rows.Count; i++)
                    grdRubrosTransa.Rows[i].BackColor = System.Drawing.Color.White;

               
                lblNewRubTransa.Text = "MODIFICA";
                int rowNum = int.Parse(e.CommandArgument.ToString());

                lblNumGrid.Text = rowNum.ToString();
                DataTable dtRubTransa = (DataTable)ViewState["detalle"];

                ddlTipoTransaRubro.SelectedValue = dtRubTransa.Rows[rowNum]["TIPO"].ToString();

                ddlProducto.SelectedValue = dtRubTransa.Rows[rowNum]["CODIGO_PRODUCTO"].ToString();
                ddlProducto_SelectedIndexChanged(null, null);

                ddlTransacciones.SelectedValue = dtRubTransa.Rows[rowNum]["CODIGO_TRANSACCION"].ToString();
                ddlTransacciones_SelectedIndexChanged(null, null);

                ddlConceptos.SelectedValue = dtRubTransa.Rows[rowNum]["CODIGO_CONCEPTO"].ToString();
                ddlConceptos_SelectedIndexChanged(null, null);

                grdRubrosTransa.Rows[rowNum].BackColor = System.Drawing.Color.Yellow; 
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex,"Exceptio : SELECCIONAR TRANSACCIONES");
            }
        }
        if (e.CommandName == "eliminar")
        {
            try
            {                
                int rowNum = int.Parse(e.CommandArgument.ToString());
                DataTable dtRubTransa = (DataTable)ViewState["detalle"];
                dtRubTransa.Rows.RemoveAt(rowNum);
                ViewState["detalle"] = dtRubTransa;
                grdRubrosTransa.DataSource = dtRubTransa;
                grdRubrosTransa.DataBind();
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : ELIMINAR TRANSACCIONES");
                return;
            }
        }
    }

    void NuevoParamMora()
    {
        txtDiasMoraIniParamMora.Text = null;
        txtDiasMoraFinParamMora.Text = null;
        txtRecargoMoraParamMora.Text = null;
        lblNewParamMora.Text = "NEW";
    }
    protected void grdParamMora_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdParamMora.Rows.Count; i++)
                    grdParamMora.Rows[i].BackColor = System.Drawing.Color.White;


                lblNewParamMora.Text = "MODIFICA";
                int rowNum = int.Parse(e.CommandArgument.ToString());

                lblNumGrdMora.Text = rowNum.ToString();
                DataTable dtParamMora = (DataTable)ViewState["DetalleMora"];

                lblCodGrupProd.Text = dtParamMora.Rows[rowNum]["CODIGO_GRUPO"].ToString();
                txtDiasMoraIniParamMora.Text = dtParamMora.Rows[rowNum]["DIAS_MORA_INI"].ToString();
                txtDiasMoraFinParamMora.Text = dtParamMora.Rows[rowNum]["DIAS_MORA_FIN"].ToString();
                txtRecargoMoraParamMora.Text = dtParamMora.Rows[rowNum]["RECARGO_MORA"].ToString();

                grdParamMora.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exceptio : SELECCIONAR PARAM. MORA");
            }
        }
        if (e.CommandName == "eliminar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                DataTable dtParamMora = (DataTable)ViewState["DetalleMora"];
                dtParamMora.Rows.RemoveAt(rowNum);
                ViewState["DetalleMora"] = dtParamMora;
                grdParamMora.DataSource = dtParamMora;
                grdParamMora.DataBind();

                NuevoParamMora();
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : ELIMINAR PARAM. MORA");
                return;
            }
        }
    }

    protected void btnMantenimientoProd_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "MantProdCreditos.aspx");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

    protected void btnMantParamConfig_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "MantParamConfiguracion.aspx");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        string Error2, Error1, val;
        lblSoliAsigna.Text = null;
        ValidaOpcionesSeleccionados(out val, out Error1);
        if (Error1.Length == 0)
        {
            if (val == "1")
            {
                if (lblCodProdColocaciones.Text.Length != 0)
                {
                    lblSoliAsigna.Text = "GRABAR";
                    AsignarParametrosColocaciones(out Error2);
                    if (Error2.Length == 0)
                    {
                        Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "AGREGAR_PARAM_CONFIG");
                        OKMessageBox1.ShowMessage("Los Parámetros se Asignaron Correctamente...");
                        ListParamAsigProd();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(Error2);
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("Tiene que Selccionar un Producto para Agregar los Parámetros de Configuración...");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("No se ha Seleccionado Ningun Parametro...");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage(Error1);
        }
    }

    protected void btnEliminarAsig_Click(object sender, EventArgs e)
    {
        SINOMessageBox3.ShowMessage("¿Esta Seguro de Eliminar los Parámetros Seleccionado?");
    }

    protected void btnNuevaTasa_Click(object sender, EventArgs e)
    {
        omb_NO4ButtonPressed(null, null);
    }

    protected void btnGuardarTasa_Click(object sender, EventArgs e)
    {
        lblSoliInteres.Text = null;
        lblSoliInteres.Text = "GRABAR";
        GuardarTasaInteres();
    }

    protected void btnEliminarTasa_Click(object sender, EventArgs e)
    {
        SINOMessageBox4.ShowMessage("¿Esta seguro de Eliminar la Configuración de la Tasa de Interes?");
    }

    protected void btnAgregarParamMora_Click(object sender, EventArgs e)
    {
        try
        {
            if (lblCodGrupProd.Text.Length != 0 && txtDiasMoraIniParamMora.Text.Length != 0 && txtDiasMoraFinParamMora.Text.Length != 0 && txtRecargoMoraParamMora.Text.Length != 0)
            {
                if (lblNewParamMora.Text == "NEW")
                {
                    if (int.Parse(txtDiasMoraIniParamMora.Text) > int.Parse(txtDiasMoraFinParamMora.Text))
                    {
                        OKMessageBox1.ShowMessage("El Día Inicial no puede ser Mayor al Día Final...");
                        return;
                    }

                    DataTable dtParamMora = (DataTable)ViewState["DetalleMora"];

                    dtParamMora.Rows.Add(lblCodGrupProd.Text, txtDiasMoraIniParamMora.Text, txtDiasMoraFinParamMora.Text, txtRecargoMoraParamMora.Text);
                    ViewState["DetalleMora"] = dtParamMora;
                    grdParamMora.DataSource = dtParamMora;
                    grdParamMora.DataBind();

                    NuevoParamMora();
                }
                else
                {
                    if (int.Parse(txtDiasMoraIniParamMora.Text) > int.Parse(txtDiasMoraFinParamMora.Text))
                    {
                        OKMessageBox1.ShowMessage("El Día Inicial no puede ser Mayor al Día Final...");
                        return;
                    }

                    int rowNum = Convert.ToInt32(lblNumGrdMora.Text);

                    DataTable dtParamMora = (DataTable)ViewState["DetalleMora"];

                    dtParamMora.Rows[rowNum]["CODIGO_GRUPO"] = lblCodGrupProd.Text;
                    dtParamMora.Rows[rowNum]["DIAS_MORA_INI"] = txtDiasMoraIniParamMora.Text;
                    dtParamMora.Rows[rowNum]["DIAS_MORA_FIN"] = txtDiasMoraFinParamMora.Text;
                    dtParamMora.Rows[rowNum]["RECARGO_MORA"] = txtRecargoMoraParamMora.Text;

                    ViewState["detalle"] = dtParamMora;
                    grdParamMora.DataSource = dtParamMora;
                    grdParamMora.DataBind();

                    lblNewParamMora.Text = "NEW";
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que completar los datos para el Ingreso del Parametro...");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : AGREGAR PARAM. MORA");
        }
    }

    protected void btnNuevoMora_Click(object sender, EventArgs e)
    {
        omb_NO5ButtonPressed(null, null);
    }

    protected void btnGuardarMora_Click(object sender, EventArgs e)
    {
        lblSolicitudMora.Text = null;
        lblEliminaMora.Text = null;
        lblSolicitudMora.Text = "GRABAR";
        GuardarMoraProd();
    }

    protected void btnEliminarMora_Click(object sender, EventArgs e)
    {
        SINOMessageBox5.ShowMessage("¿Esta seguro de Eliminar la Configuración de la Mora?");
    }

    protected void btnNuevoCupo_Click(object sender, EventArgs e)
    {
        omb_NO6ButtonPressed(null, null);
    }

    protected void btnGuardarCupo_Click(object sender, EventArgs e)
    {
        lblSolicitudCupo.Text = null;
        lblEliminaCupo.Text = null;
        lblSolicitudCupo.Text = "GRABAR";
        GuardarCuposProd();
    }

    protected void btnEliminarCupo_Click(object sender, EventArgs e)
    {
        SINOMessageBox6.ShowMessage("¿Esta seguro de Eliminar la Configuración del Cupo?");
    }

    protected void btnNuevoRubros_Click(object sender, EventArgs e)
    {
        omb_NO7ButtonPressed(null, null);
    }

    protected void btnGuardarRubros_Click(object sender, EventArgs e)
    {
        lblEliminaRubros.Text = null;
        lblSolicitaRubros.Text = "GRABAR";
        GuardarRubrosProd();
    }

    protected void btnEliminarRubro_Click(object sender, EventArgs e)
    {
        SINOMessageBox7.ShowMessage("¿Esta seguro de Elimnar al Configuración del Rubro?");
    }

    protected void btnAgregarRubTransa_Click(object sender, EventArgs e)
    {
        try
        {
            if (ddlTipoTransaRubro.SelectedValue.Length != 0 && txtCodProdTransa.Text.Length != 0 && txtCodTransa.Text.Length != 0 && txtCodConcepto.Text.Length != 0)
            {
                if (lblNewRubTransa.Text == "NEW")
                {
                    DataTable dtRubTransa = (DataTable)ViewState["detalle"];

                    dtRubTransa.Rows.Add(ddlTipoTransaRubro.SelectedValue, ddlTipoTransaRubro.SelectedItem, txtCodProdTransa.Text, ddlProducto.SelectedItem, txtCodTransa.Text, ddlTransacciones.SelectedItem, txtCodConcepto.Text, ddlConceptos.SelectedItem);
                    ViewState["detalle"] = dtRubTransa;
                    grdRubrosTransa.DataSource = dtRubTransa;
                    grdRubrosTransa.DataBind();

                    NuevaTransa();
                }
                else
                {
                    int rowNum = Convert.ToInt32(lblNumGrid.Text);

                    DataTable dtRubTransa = (DataTable)ViewState["detalle"];

                    dtRubTransa.Rows[rowNum]["TIPO"] = ddlTipoTransaRubro.SelectedValue;
                    dtRubTransa.Rows[rowNum]["DESCRIPCION_TIPO"] = ddlTipoTransaRubro.SelectedItem;
                    dtRubTransa.Rows[rowNum]["CODIGO_PRODUCTO"] = ddlProducto.SelectedValue;
                    dtRubTransa.Rows[rowNum]["DESCRIPCION_PROD"] = ddlProducto.SelectedItem;
                    dtRubTransa.Rows[rowNum]["CODIGO_TRANSACCION"] = ddlTransacciones.SelectedValue;
                    dtRubTransa.Rows[rowNum]["DESCRIPCION_TRANSAC"] = ddlTransacciones.SelectedItem;
                    dtRubTransa.Rows[rowNum]["CODIGO_CONCEPTO"] = ddlConceptos.SelectedValue;
                    dtRubTransa.Rows[rowNum]["DESCRIPCION_CONCEPTO"] = ddlConceptos.SelectedItem;

                    ViewState["detalle"] = dtRubTransa;
                    grdRubrosTransa.DataSource = dtRubTransa;
                    grdRubrosTransa.DataBind();

                    lblNewRubTransa.Text = "NEW";

                    NuevaTransa();
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Los datos no esta Completos....");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : AGREGAR TRANSACCIONES");
        }
    }
}
