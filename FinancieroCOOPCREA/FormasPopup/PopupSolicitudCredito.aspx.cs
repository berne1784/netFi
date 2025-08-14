using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosCredito;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatosDocumentologia;

public partial class FormasPopup_PopupSolicitudCredito : System.Web.UI.Page
{
    string sError, sPVError;
    string sCodigoOpcion = "D1_F_CRE_SOL";
    string sSubCodigo = "SOLICITUD_CREDITO";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            lblEstadoProducto.Text = "A";
            //txtCantSolSocio.Attributes.Add("onkeypress", "javascript:return ValidNum(event);");
            txtNumCreditoAux.Style.Add("display", "none");
            txtCodigoProdAux.Style.Add("display", "none");
            txtCodigoSocioAux.Style.Add("display", "none");


            txtTipoCredito.Attributes.Add("readonly", "readonly");
            txtNumCreditos.Attributes.Add("readonly", "readonly");
            txtNumCreditosOtorgados.Attributes.Add("readonly", "readonly");
            txtNumCarpetaDoc.Attributes.Add("readonly", "readonly");
            txtFecha.Attributes.Add("readonly", "readonly");
            txtNumDias.Attributes.Add("readonly", "readonly");
            txtSegmentoSB.Attributes.Add("readonly", "readonly");
            txtNumCuotas.Attributes.Add("readonly", "readonly");
            txtSAcreditado.Attributes.Add("readonly", "readonly");
            txtTasaEfectivaAnual.Attributes.Add("readonly", "readonly");
            txtTasaInteresReal.Attributes.Add("readonly", "readonly");
            txtMora.Attributes.Add("readonly", "readonly");
            txtCodigoSegmentoSB.Attributes.Add("readonly", "readonly");
            txtCantidadSolicitadaReal.Attributes.Add("readonly", "readonly");
            Panel2.Style.Add("display", "none");
            Panel3.Style.Add("display", "none");

            txtFechaInicial.Text = System.DateTime.Today.ToString("dd/MM/yyyy");
            txtFechaFinal.Text = System.DateTime.Today.ToString("dd/MM/yyyy");

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt1 = (new clsSolicitudCredito(objGen)).CargaP_MONEDA(objUse.SCodigoEmp, out sError);

            cmbMoneda.DataTextField = "descripcion_moneda";
            cmbMoneda.DataValueField = "codigo_moneda";
            cmbMoneda.DataSource = dt1.Tables[0];
            cmbMoneda.DataBind();
            cmbMoneda_SelectedIndexChanged(null, null);

            dt1 = (new clsSolicitudCredito(objGen)).CargaP_TIPO_PERSONA(objUse.SCodigoEmp, out sError);

            cmbTipoPersona.DataTextField = "descripcion";
            cmbTipoPersona.DataValueField = "codigo_tipo_cli";
            cmbTipoPersona.DataSource = dt1.Tables[0];
            cmbTipoPersona.DataBind();
            cmbTipoPersona.SelectedIndex = 0;

            dt1 = (new clsSolicitudCredito(objGen)).CargaP_ORIGEN_RECURSOS(out sError);
            cmbRecursosCreditos.DataValueField = "CODIGO";
            cmbRecursosCreditos.DataTextField = "DESCRIPCION";
            cmbRecursosCreditos.DataSource = dt1.Tables[0];
            cmbRecursosCreditos.SelectedIndex = 0;
            cmbRecursosCreditos.DataBind();

            dt1 = (new clsSolicitudCredito(objGen)).CargaP_PERIODICIDAD(objUse.SCodigoEmp, out sError);
            ViewState.Add("DTS_Periosidad", dt1.Tables[0]);
            cmbMeses.DataValueField = "codigo";
            cmbMeses.DataTextField = "descripcion";
            cmbMeses.DataSource = dt1.Tables[0];
            cmbMeses.SelectedIndex = 0;
            cmbMeses.DataBind();

            cmbTipoPersona_SelectedIndexChanged(null, null);
            cmbProducto_SelectedIndexChanged(null, null);
            cmbSectorActividad_SelectedIndexChanged(null, null);
            cmbRecursosCreditos_SelectedIndexChanged(null, null);
            cmbMeses_SelectedIndexChanged(null, null);

            try
            {
                dt1 = (new clsSolicitudCredito(objGen)).CargarEstadoOperacion(out sPVError, out sError);
                if (sPVError.Length == 0)
                {
                    if (sError.Length == 0)
                    {
                        ddlEstOperacion.DataValueField = "CODIGO";
                        ddlEstOperacion.DataTextField = "DESCRIPCION";
                        ddlEstOperacion.DataSource = dt1.Tables[0];
                        ddlEstOperacion.DataBind();

                        ddlEstOperacion_SelectedIndexChanged(null, null);
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR ESTADO OPERACION");
                        return;
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : LISTAR ESTADO OPERACION");
                    return;
                }

            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR ESTADO OPERACION");
                return;
            }

            chkTieneNegocio_CheckedChanged(null, null);
           
            TabContainer2.ActiveTabIndex = 0;

            txtNroSocio.Text = Request.QueryString["sCodSocio"];
            txtCodigoSocioAux.Text = Request.QueryString["sCodSocio"];
            txtCodigoProdAux.Text = Request.QueryString["sCodProducto"];
            txtNumCreditoAux.Text = Request.QueryString["sNumCredito"];
            BuscarSocio();
            //validar();
            cmdBuscarCredito_Click(null, null);
            string sMensajeError, sEtiqueta;

            sConsultaDocumentologia(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
        }
    }

    void ValidarDatos()
    {
        Panel8.Enabled = false;
        txtProducto.Enabled = false;
        cmbProducto.Enabled = false;
        txtCodNivelInstruc.Enabled = false;
        ddlNivelInstruccion.Enabled = false;
        txtTipoCredito.Enabled = false;
        txtNomTipoCredito.Enabled = false;
        txtCodSubSegmento.Enabled = false;
        ddlSudSegmento.Enabled = false;

    }

    private void ListaExcepcionesCredito(string sNumeroCredito, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sPV_Error;
        try
        {
            DataSet ds = (new clsSolicitudCredito((objGeneral)Session["servidor"])).ListaExcepciones(((objUsario)Session["usuarios"]).SCodigoEmp, sNumeroCredito, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdExcepciones.DataSource = ds.Tables[0];
                    grdExcepciones.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE BD : LISTA EXCEPCIONES";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA EXCEPCIONES";
                sMensajeError = "";
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTA EXCEPCIONES";
            sMensajeError = "" + ex;
        }
    }

    private void sConsultaDocumentologia(out string sMensajeError, out string sEtiquetas)
    {
        string sPV_Error;
        sEtiquetas = "";
        sMensajeError = "";
        try
        {
            DataSet ds = (new clsDocumentologia((objGeneral)Session["servidor"])).ConsultaDocumentologia(sCodigoOpcion, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        if (ds.Tables[0].Rows[0]["OPCION_JAVA"].ToString() == "S")
                            btnDocumentos.Visible = true;
                        else
                            btnDocumentos.Visible = false;
                    }
                    else
                    {
                        btnDocumentos.Visible = false;
                    }
                }
                else
                {
                    sEtiquetas = "MENSAJE BD : DOCUMENTOLOGIA";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiquetas = "ERROR : DOCUMENTOLOGIA";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiquetas = "Exception : DOCUMENTOLOGIA";
            sMensajeError = "" + ex;
        }
    }

    public void DatosInfFinanFlujoCaja(out string MensajeError, out string Etiqueta)
    {
        try
        {
            MensajeError = "";
            Etiqueta = "";
            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargarInfFinanFlujoCaja(((objUsario)Session["usuarios"]).SCodigoEmp, "1", txtNroSocio.Text, out sError);
            if (sError.Length == 0)
            {
                DataTable dtIngresos = null, dtEgresos = null;
                DataSet dtCtas = null;
                dtIngresos = CrearTablaTemporalIngresosEgresos();
                dtEgresos = CrearTablaTemporalIngresosEgresos();
                for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                {
                    dtIngresos.Rows.Add(dt.Tables[0].Rows[i]["codigo"].ToString(), dt.Tables[0].Rows[i]["descripcion"].ToString(), dt.Tables[0].Rows[i]["valor"].ToString(), dt.Tables[0].Rows[i]["observacion"].ToString());
                }

                for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
                {
                    dtEgresos.Rows.Add(dt.Tables[1].Rows[i]["codigo"].ToString(), dt.Tables[1].Rows[i]["descripcion"].ToString(), dt.Tables[1].Rows[i]["valor"].ToString(), dt.Tables[1].Rows[i]["observacion"].ToString());
                }

                dtCtas = new DataSet();
                dtCtas.Tables.Add(dtIngresos);
                dtCtas.Tables[0].TableName = "dtIngresos";
                dtCtas.Tables.Add(dtEgresos);
                dtCtas.Tables[1].TableName = "dtEgresos";
                Session["dtCtasEI"] = dtCtas;

                grdIngresos.DataSource = dtCtas.Tables[0];
                grdIngresos.DataBind();
                grdEgresos.DataSource = dtCtas.Tables[1];
                grdEgresos.DataBind();


                cmdRefrescar_Click(null, null);

                DataTable dtActivos = null, dtPasivos = null;
                dtActivos = CrearTablaTemporalIngresosEgresos();
                dtPasivos = CrearTablaTemporalIngresosEgresos();
                for (int i = 0; i < dt.Tables[2].Rows.Count; i++)
                {
                    dtActivos.Rows.Add(dt.Tables[2].Rows[i]["cue_codigo"].ToString(), dt.Tables[2].Rows[i]["descripcion"].ToString(), dt.Tables[2].Rows[i]["valor"].ToString(), dt.Tables[2].Rows[i]["observacion"].ToString());
                }

                for (int i = 0; i < dt.Tables[3].Rows.Count; i++)
                {
                    dtPasivos.Rows.Add(dt.Tables[3].Rows[i]["cue_codigo"].ToString(), dt.Tables[3].Rows[i]["descripcion"].ToString(), dt.Tables[3].Rows[i]["valor"].ToString(), dt.Tables[3].Rows[i]["observacion"].ToString());
                }


                dtCtas = new DataSet();
                dtCtas.Tables.Add(dtActivos);
                dtCtas.Tables[0].TableName = "dtActivos";
                dtCtas.Tables.Add(dtPasivos);
                dtCtas.Tables[1].TableName = "dtPasivos";
                Session["dtCtas"] = dtCtas;

                grdActivos.DataSource = dtCtas.Tables[0];
                grdActivos.DataBind();
                grdPasivos.DataSource = dtCtas.Tables[1];
                grdPasivos.DataBind();
                cmdRefrescarInfFinanciera_Click(null, null);
            }
            else
            {
                Etiqueta = "ERROR : INFO. FINAN. INFO. FLUJO CAJA";
                MensajeError = sError;
                return;
            }
        }
        catch (Exception ex)
        {
            Etiqueta = "Exception : INFO. FINAN. INFO. FLUJO CAJA";
            MensajeError = "" + ex;
            return;
        }
    }
    private void BuscarSocio()
    {
        if (txtNroSocio.Text.Trim().Length == 0)
        { }
        else
        {
            string sMensajeError, sEtiqueta;
            DatosInfFinanFlujoCaja(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            string sTotalCredito, sMensajeria, sPVError, sIdentificacion, sNombres, sCausalVinculacion;
            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_VALIDA_SOCIO(
                                ((objUsario)Session["usuarios"]).SCodigoEmp, txtNroSocio.Text, ((objUsario)Session["usuarios"]).SCodSuc,
                                ((objUsario)Session["usuarios"]).SCodigoUser, out sTotalCredito, out sMensajeria, out sPVError,
                                out sIdentificacion, out sNombres,out sCausalVinculacion, out sError);
            //lblError.Text = sPVError;
            txtNorIdentificacion.Text = sIdentificacion;
            txtNombreSocio.Text = sNombres;
            if (sPVError.Trim().Length > 0)
            {
                OKMessageBox1.ShowMessage(sPVError, "Modulo Credito");
            }
            else
            {
                if (sMensajeria.Trim().Length > 0 || sMensajeria.Trim().Equals(null))
                    OKMessageBox1.ShowMessage(sMensajeria, "Modulo Credito");
                cmbEstado.SelectedValue = "P";
                txtNumCreditos.Text = "";
                txtNumCreditosOtorgados.Text = sTotalCredito;
                txtNumCarpetaDoc.Text = "";
                txtFecha.Text = System.DateTime.Today.ToString();
                grdDetalleCuentas.DataSource = dt.Tables[0];
                grdDetalleCuentas.DataBind();

                DataSet dt1 = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_NEGOCIO(out sError);
                ViewState["P_NEGOCIO"] = dt1;
                SetInitialRow();

                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];
            }
        }
    }

    private void recuperaSector()
    {

        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        //DataSet dsec = ((new clsInformacion(objGen)).CargarDatosSql("select codigo, descripcion "
        //                                                              + "from CRED_ACT_ECO_DEST_CRE "
        //                                                              + "where trim(codigo) = '" + txtSectorActividad.Text + "'", out sError));
        DataSet dsec = ((new clsInformacion(objGen)).CargarDatosSql("select codigo, descripcion "
                                                                  + "from VIMACOOP.sifv_actividades_economicas  "
                                                                  + "where trim(codigo) = '" + txtSectorActividad.Text + "'", out sError));
        txtDescSector.Text = dsec.Tables[0].Rows[0]["descripcion"].ToString();
    }
    private ArrayList GetDummyData()
    {
        ArrayList arr = new ArrayList();
        DataTable dt = ((DataSet)ViewState["productos_capta"]).Tables[0];
        arr.Add(new System.Web.UI.WebControls.ListItem("Seleccionar", "-1"));
        for (int i = 0; i < dt.Rows.Count; i++)
            arr.Add(new System.Web.UI.WebControls.ListItem(dt.Rows[i]["descripcion"].ToString(), dt.Rows[i]["codigo_producto"].ToString()));
        return arr;
    }

    private ArrayList GetDummyDataFC(string sTipo)
    {
        ArrayList arr = new ArrayList();
        DataTable dt = null;
        if (sTipo.Equals("A"))
            dt = ((DataSet)ViewState["P_NEGOCIO"]).Tables[0];
        else if (sTipo.Equals("T"))
            dt = ((DataSet)ViewState["P_NEGOCIO"]).Tables[1];
        for (int i = 0; i < dt.Rows.Count; i++)
            arr.Add(new System.Web.UI.WebControls.ListItem(dt.Rows[i]["descripcion"].ToString(), dt.Rows[i]["codigo"].ToString()));
        return arr;
    }

    private void FillDropDownList(DropDownList ddl)
    {
        ArrayList arr = GetDummyData();
        foreach (System.Web.UI.WebControls.ListItem item in arr)
        {
            ddl.Items.Add(item);
        }
    }

    private void FillDropDownListFC(DropDownList ddl, string sTipo)
    {
        ArrayList arr = GetDummyDataFC(sTipo);
        foreach (System.Web.UI.WebControls.ListItem item in arr)
        {
            ddl.Items.Add(item);
        }
    }

    private void SetInitialRow()
    {
        DataTable dt = new DataTable();
        DataRow dr = null;

        //Define the Columns
        dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
        dt.Columns.Add(new DataColumn("Actividad", typeof(string)));
        dt.Columns.Add(new DataColumn("Tamano", typeof(string)));
        dt.Columns.Add(new DataColumn("Tipo", typeof(string)));
        dt.Columns.Add(new DataColumn("Ventas", typeof(string)));
        dt.Columns.Add(new DataColumn("CtasXCobrar", typeof(string)));
        dt.Columns.Add(new DataColumn("CompraCost", typeof(string)));
        dt.Columns.Add(new DataColumn("ManoObra", typeof(string)));
        dt.Columns.Add(new DataColumn("GastosEmpresa", typeof(string)));
        dt.Columns.Add(new DataColumn("DeudaEmpresa", typeof(string)));
        dt.Columns.Add(new DataColumn("Actividad1", typeof(string)));

        //Add a Dummy Data on Initial Load
        dr = dt.NewRow();
        dr["RowNumber"] = 1;
        dt.Rows.Add(dr);

        //Store the DataTable in ViewState
        ViewState["CurrentTable"] = dt;
        //Bind the DataTable to the Grid
        grdNegocio.DataSource = dt;
        grdNegocio.DataBind();

        ////Extract and Fill the DropDownList with Data
        DropDownList ddl1 = (DropDownList)grdNegocio.Rows[0].Cells[0].FindControl("cmbActividad");
        DropDownList ddl3 = (DropDownList)grdNegocio.Rows[0].Cells[0].FindControl("cmbTipo");
        FillDropDownListFC(ddl1, "A");
        FillDropDownListFC(ddl3, "T");

    }

    private void SetPreviousData()
    {
        int rowIndex = 0;
        if (ViewState["CurrentTable"] != null)
        {
            DataTable dt = (DataTable)ViewState["CurrentTable"];
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    //Set the Previous Selected Items on Each DropDownList on Postbacks
                    DropDownList ddl1 = (DropDownList)grdNegocio.Rows[rowIndex].Cells[1].FindControl("cmbActividad");
                    DropDownList ddl2 = (DropDownList)grdNegocio.Rows[rowIndex].Cells[2].FindControl("cmbTamano");
                    DropDownList ddl3 = (DropDownList)grdNegocio.Rows[rowIndex].Cells[3].FindControl("cmbTipo");
                    DropDownList ddl4 = (DropDownList)grdNegocio.Rows[rowIndex].Cells[10].FindControl("cmbActividad1");
                    TextBox box1 = (TextBox)grdNegocio.Rows[rowIndex].Cells[4].FindControl("txtVentas");
                    TextBox box2 = (TextBox)grdNegocio.Rows[rowIndex].Cells[5].FindControl("txtCtasxCobrar");
                    TextBox box3 = (TextBox)grdNegocio.Rows[rowIndex].Cells[6].FindControl("txtComprasCost");
                    TextBox box4 = (TextBox)grdNegocio.Rows[rowIndex].Cells[7].FindControl("txtManoObraDirecta");
                    TextBox box5 = (TextBox)grdNegocio.Rows[rowIndex].Cells[8].FindControl("txtGastosEmpresa");
                    TextBox box6 = (TextBox)grdNegocio.Rows[rowIndex].Cells[9].FindControl("txtDeudaEmpresa");

                    ////Fill the DropDownList with Data
                    FillDropDownListFC(ddl1, "A");
                    FillDropDownListFC(ddl3, "T");

                    if (i < dt.Rows.Count - 1)
                    {
                        box1.Text = dt.Rows[i]["Ventas"].ToString();
                        box2.Text = dt.Rows[i]["CtasXCobrar"].ToString();
                        box3.Text = dt.Rows[i]["CompraCost"].ToString();
                        box4.Text = dt.Rows[i]["ManoObra"].ToString();
                        box5.Text = dt.Rows[i]["GastosEmpresa"].ToString();
                        box6.Text = dt.Rows[i]["DeudaEmpresa"].ToString();

                        ddl1.ClearSelection();
                        //ddl1.Items.FindByText(dt.Rows[i]["PE"].ToString()).Selected = true;
                        ddl1.SelectedValue = dt.Rows[i]["Actividad"].ToString();
                        ddl2.ClearSelection();
                        //ddl2.Items.FindByText(dt.Rows[i]["Bancos"].ToString()).Selected = true;
                        ddl2.SelectedValue = dt.Rows[i]["Tamano"].ToString();
                        ddl3.ClearSelection();
                        //ddl3.Items.FindByText(dt.Rows[i]["PE"].ToString()).Selected = true;
                        ddl3.SelectedValue = dt.Rows[i]["Tipo"].ToString();
                        ddl4.ClearSelection();
                        //ddl4.Items.FindByText(dt.Rows[i]["Bancos"].ToString()).Selected = true;
                        ddl4.SelectedValue = dt.Rows[i]["Actividad1"].ToString();
                    }

                    rowIndex++;
                }
            }
        }
    }

    void calcularSumasFlujoCajaNegocio()
    {
        decimal dSumaV = 0, dSumaCtas = 0, dSumaComp = 0, dSumaMano = 0, dSumaGastos = 0, dSumaDeuda = 0, dUtilidad = 0;
        for (int i = 0; i < grdNegocio.Rows.Count; i++)
        {
            try
            {
                dSumaV += Convert.ToDecimal(((TextBox)grdNegocio.Rows[i].Cells[4].FindControl("txtVentas")).Text);
                dSumaCtas += Convert.ToDecimal(((TextBox)grdNegocio.Rows[i].Cells[5].FindControl("txtCtasxCobrar")).Text);
                dSumaComp += Convert.ToDecimal(((TextBox)grdNegocio.Rows[i].Cells[6].FindControl("txtComprasCost")).Text);
                dSumaMano += Convert.ToDecimal(((TextBox)grdNegocio.Rows[i].Cells[7].FindControl("txtManoObraDirecta")).Text);
                dSumaGastos += Convert.ToDecimal(((TextBox)grdNegocio.Rows[i].Cells[8].FindControl("txtGastosEmpresa")).Text);
                dSumaDeuda += Convert.ToDecimal(((TextBox)grdNegocio.Rows[i].Cells[9].FindControl("txtDeudaEmpresa")).Text);
            }
            catch { }
        }
        lblTotalVentas.Text = dSumaV.ToString();
        lblTotalCtasCobrar.Text = dSumaCtas.ToString();
        lblTotalComprarCosto.Text = dSumaComp.ToString();
        lblTotalManoDirecto.Text = dSumaMano.ToString();
        lblTotalGastoEmpresa.Text = dSumaGastos.ToString();
        lblTotalDeudaEmpresa.Text = dSumaDeuda.ToString();


        dUtilidad = (dSumaV + dSumaCtas) - (dSumaComp + dSumaMano + dSumaGastos + dSumaDeuda);
        lblUtilidadNeta.Text = dUtilidad.ToString();

        try
        {
            lblTotalIngresosGeneral.Text = (Convert.ToDecimal(lblUtilidadNeta.Text) + Convert.ToDecimal(lblTotalIngresos.Text)).ToString();
        }
        catch
        {
            lblTotalIngresosGeneral.Text = "0";
        }
    }

    DataTable CrearTablaTemporalIngresosEgresos()
    {
        DataTable dt = new DataTable();
        //Define the Columns
        dt.Columns.Add(new DataColumn("codigo", typeof(string)));
        dt.Columns.Add(new DataColumn("descripcion", typeof(string)));
        dt.Columns.Add(new DataColumn("valor", typeof(string)));
        dt.Columns.Add(new DataColumn("observacion", typeof(string)));
        return dt;
    }

    protected void cmbMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtMoneda.Text = cmbMoneda.SelectedValue.ToString();
        DataSet dt1 = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_PRODUCTOS_CAPTA(txtMoneda.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
        ViewState["productos_capta"] = dt1;
        if (txtTipoPersona.Text.Trim().Length > 0)
            cmbTipoPersona_SelectedIndexChanged(null, null);
    }

    protected void cmbTipoPersona_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoPersona.Text = cmbTipoPersona.SelectedValue.ToString();
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet dt = (new clsSolicitudCredito(objGen)).CargaP_PRODUCTOS(txtMoneda.Text, txtTipoPersona.Text, objUse.SCodigoEmp, txtCodOperacion.Text,lblEstadoProducto.Text, out sError);
        ViewState.Add("DTS_Producto", dt.Tables[0]);
        cmbProducto.DataTextField = "descripcion";
        cmbProducto.DataValueField = "codigo_producto";
        cmbProducto.DataSource = dt.Tables[0];
        cmbProducto.DataBind();
        cmbProducto_SelectedIndexChanged(null, null);
    }

    protected void cmbProducto_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            txtProducto.Text = cmbProducto.SelectedValue.ToString();

            if (txtProducto.Text.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("No Tienen Permisos de Transaciones", "Alerta");

            }
            else
            {
                DataTable dtP = (DataTable)ViewState["DTS_Producto"];
                txtTipoCredito.Text = dtP.Rows[cmbProducto.SelectedIndex]["codigo_grupo"].ToString();

                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet dt1 = (new clsSolicitudCredito(objGen)).Cargar_SubSegmento(txtTipoCredito.Text, out sError);

                ddlSudSegmento.DataValueField = "CODIGO_SUBGRUPO";
                ddlSudSegmento.DataTextField = "DESCRIPCION";
                ddlSudSegmento.DataSource = dt1.Tables[0];
                //ddlSudSegmento.SelectedIndex = 0;
                ddlSudSegmento.DataBind();

                ddlSudSegmento_SelectedIndexChanged(null, null);

                dt1 = (new clsSolicitudCredito(objGen)).CargaP_SECTOR_ECONOMICO(((objUsario)Session["usuarios"]).SCodigoEmp, txtTipoCredito.Text, out sError);
                cmbSecEconomico.DataTextField = "DESCRIPCION_SECTOR_ECONOMICO";
                cmbSecEconomico.DataValueField = "CODIGO_SECTOR_ECONOMICO";
                cmbSecEconomico.DataSource = dt1.Tables[0];
                cmbSecEconomico.SelectedIndex = 0;
                cmbSecEconomico.DataBind();
                cmbSecEconomico_SelectedIndexChanged(null, null);


                /*************************************************************************************************************
                 * *********************CODIGO AGREGADO***********************************************************************/

                if (txtTipoCredito.Text == "2" || txtTipoCredito.Text == "3" || txtTipoCredito.Text == "6")
                {
                    PanelActEco.Visible = false;
                }
                else
                {
                    PanelActEco.Visible = true;
                }
                /****************************************************************************************************************/

                txtNomTipoCredito.Text = dtP.Rows[cmbProducto.SelectedIndex]["descripcion_grupo"].ToString();
                DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_DESTINO_FINANCIERO(txtTipoCredito.Text, txtCodOperacion.Text, out sError);
                cmbDestFinanciero.DataValueField = "CODIGO";
                cmbDestFinanciero.DataTextField = "DESCRIPCION";
                cmbDestFinanciero.DataSource = dt.Tables[0];
                cmbDestFinanciero.DataBind();
                cmbDestFinanciero.SelectedIndex = 0;
                cmbDestFinanciero_SelectedIndexChanged(null, null);
            }


            try
            {
                objGeneral objGen = ((objGeneral)Session["servidor"]);
                DataSet dt1 = (new clsSolicitudCredito(objGen)).devuelveInstruccionIngresoSocio(out sError);

                if (sError.Length == 0)
                {

                    ddlNivelInstruccion.DataSource = dt1.Tables[0];
                    ddlNivelInstruccion.DataTextField = "DESCRIPCION";
                    ddlNivelInstruccion.DataValueField = "CODIGO_INSTRUCCION";
                    ddlNivelInstruccion.DataBind();

                    ddlNivelInstruccion_SelectedIndexChanged(null, null);
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR INSTRUCCION");
                    return;
                }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR INSTRUCCION");
                return;
            }


            if (txtTipoCredito.Text == "6" || txtTipoCredito.Text == "26" || txtTipoCredito.Text == "46" || txtTipoCredito.Text == "66")
            {

                lblEtiNivEst.Visible = true;
                txtCodNivelInstruc.Visible = true;
                ddlNivelInstruccion.Visible = true;
            }
            else
            {
                ddlNivelInstruccion.SelectedValue = "7";
                txtCodNivelInstruc.Text = "7";
                lblEtiNivEst.Visible = false;
                txtCodNivelInstruc.Visible = false;
                ddlNivelInstruccion.Visible = false;
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }

    }

    protected void ddlSudSegmento_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodSubSegmento.Text = ddlSudSegmento.SelectedValue.ToString();
    }

    protected void cmbDestFinanciero_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtDestFinaciero.Text = cmbDestFinanciero.SelectedValue.ToString();

        /******************************************************************************************
         * ****************CODIGO AGREGADO********************************************************/
        switch (txtTipoCredito.Text)
        {
            case "4":
                if (txtTipoCredito.Text == "4" && txtDestFinaciero.Text == "MC")
                {
                    PanelActEco.Visible = false;
                }
                else
                {
                    PanelActEco.Visible = true;
                }
                break;
        }

        /******************************************************************************************/
    }

    protected void ddlNivelInstruccion_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodNivelInstruc.Text = ddlNivelInstruccion.SelectedValue;
    }

    protected void cmbSecEconomico_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtSectorEconomico.Text = cmbSecEconomico.SelectedValue;
    }

    protected void cmbSectorActividad_SelectedIndexChanged(object sender, EventArgs e)
    {
        // txtSectorActividad.Text = cmbSectorActividad.SelectedValue;
        DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_SUBSECTOR_ACTIVIDAD(
                                                                    txtSectorActividad.Text, out sError);
        cmbSubSectorActividad.DataValueField = "CODIGO";
        cmbSubSectorActividad.DataTextField = "DESCRIPCION";
        cmbSubSectorActividad.DataSource = dt.Tables[0];
        cmbSubSectorActividad.SelectedIndex = 0;
        cmbSubSectorActividad.DataBind();
        cmbSubSectorActividad_SelectedIndexChanged(null, null);
    }

    protected void cmbSubSectorActividad_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtSubSectorActividad.Text = cmbSubSectorActividad.SelectedValue;
        DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_INDUSTRIA_NIVEL_ACTIVIDAD(
                                txtSubSectorActividad.Text, out sError);
        cmbIndNivel1.DataValueField = "CODIGO";
        cmbIndNivel1.DataTextField = "DESCRIPCION";
        cmbIndNivel1.DataSource = dt.Tables[0];
        cmbIndNivel1.SelectedIndex = 0;
        cmbIndNivel1.DataBind();
        cmbIndNivel1_SelectedIndexChanged(null, null);
    }

    protected void cmbIndNivel1_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtIndNivel1.Text = cmbIndNivel1.SelectedValue;
        DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_INDUSTRIA_NIVEL_ACTIVIDAD2(
                        txtIndNivel1.Text, out sError);
        cmbIndNivel2.DataValueField = "CODIGO";
        cmbIndNivel2.DataTextField = "DESCRIPCION";
        cmbIndNivel2.DataSource = dt.Tables[0];
        cmbIndNivel2.SelectedIndex = 0;
        cmbIndNivel2.DataBind();
        cmbIndNivel2_SelectedIndexChanged(null, null);
    }

    protected void cmbIndNivel2_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtIndNivel2.Text = cmbIndNivel2.SelectedValue;
        DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_CLASIFICACION_CREDITO(
                        txtIndNivel2.Text, out sError);
        cmbOcupar.DataValueField = "CODIGO";
        cmbOcupar.DataTextField = "DESCRIPCION";
        cmbOcupar.DataSource = dt.Tables[0];
        cmbOcupar.SelectedIndex = 0;
        cmbOcupar.DataBind();
        cmbOcupar_SelectedIndexChanged(null, null);
    }

    protected void cmbOcupar_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtOcupar.Text = cmbOcupar.SelectedValue.ToString();
    }

    protected void cmbRecursosCreditos_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtRecursosCreditos.Text = cmbRecursosCreditos.SelectedValue.ToString();
    }

    protected void cmbMeses_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dtP = (DataTable)ViewState["DTS_Periosidad"];
        txtPeriocidad.Text = dtP.Rows[cmbMeses.SelectedIndex]["codigo"].ToString();
        txtNumDias.Text = dtP.Rows[cmbMeses.SelectedIndex]["dias"].ToString();
        if (txtPlazoMeses.Text.Trim().Length > 0)
        {
            if (txtPeriocidad.Text.Equals("VC"))
                txtNumCuotas.Text = "1";
            else
                txtNumCuotas.Text = ((Convert.ToDecimal(txtPlazoMeses.Text) * 30) / Convert.ToDecimal(txtNumDias.Text)).ToString();
        }
        else
            txtNumCuotas.Text = "";
    }

    protected void ddlEstOperacion_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodOperacion.Text = ddlEstOperacion.SelectedValue;
        if (ddlEstOperacion.SelectedValue != "N")
        {
            pnlNumCred.Visible = true;
        }
        else
        {
            txtCodCredAnt.Text = null;
            pnlNumCred.Visible = false;
        }

        cmbTipoPersona_SelectedIndexChanged(null, null);
    }

    protected void chkTieneNegocio_CheckedChanged(object sender, EventArgs e)
    {
        if (chkTieneNegocio.Checked)
        {
            Panel5.Style.Add("display", "");
            Panel6.Style.Add("display", "");
        }
        else
        {
            Panel5.Style.Add("display", "none");
            Panel6.Style.Add("display", "none");
        }
    }

    protected void chkCalculaSaldo_CheckedChanged(object sender, EventArgs e)
    {
        Decimal dValor = 0;
        for (int i = 0; i < grdDetalleCuentas.Rows.Count; i++)
        {
            if (((CheckBox)grdDetalleCuentas.Rows[i].FindControl("chkCalculaSaldo")).Checked)
            {
                dValor += Convert.ToDecimal(((TextBox)grdDetalleCuentas.Rows[i].FindControl("txtSaldo")).Text); //

                //***CODIGO AGREGADO
                //cmdSaldosPromedios_Click(null, null);
            }
        }
        txtBaseCredito.Text = dValor.ToString();
    }

    protected void grdTipoProduccion_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            for (int i = 0; i < grdTipoProduccion.Rows.Count; i++)
                grdTipoProduccion.Rows[i].BackColor = System.Drawing.Color.White;

            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigo = ((Label)grdTipoProduccion.Rows[rowNum].FindControl("lblCodigoProduccion")).Text;
            string sNombre = ((Label)grdTipoProduccion.Rows[rowNum].FindControl("lblNombreProduccion")).Text;
            lblCodigoProduccion.Text = sCodigo;
            lblNombreProduccion.Text = sNombre;
            lblCodigoCostProduccion.Text = "";
            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_GENERA_INGRESOS_PROD(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                        txtMoneda.Text, txtNumCreditoAux.Text, sCodigo, out sError);
            grdIngresosProduccionEditable.DataSource = dt.Tables[0];
            grdIngresosProduccionEditable.DataBind();

            grdTipoProduccion.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
        }
    }

    protected void grdClasificacionCostos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            for (int i = 0; i < grdClasificacionCostos.Rows.Count; i++)
                grdClasificacionCostos.Rows[i].BackColor = System.Drawing.Color.White;
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigo = ((Label)grdClasificacionCostos.Rows[rowNum].FindControl("lblCodigoClasificacionCostos")).Text;
            lblCodigoCostProduccion.Text = sCodigo;
            if (lblCodigoProduccion.Text.Trim().Length > 0)
            {
                DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_GENERA_COSTOS_PROD(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                            txtMoneda.Text, txtNumCreditoAux.Text, lblCodigoProduccion.Text, sCodigo, out sError);
                grdCostosProducionEditable.DataSource = dt.Tables[0];
                grdCostosProducionEditable.DataBind();
            }

            grdClasificacionCostos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
        }
    }

    protected void cmdRefrescar_Click(object sender, EventArgs e)
    {
        DataSet dtCtas = (DataSet)Session["dtCtasEI"];
        grdIngresos.DataSource = dtCtas.Tables["dtIngresos"];
        grdIngresos.DataBind();
        grdEgresos.DataSource = dtCtas.Tables["dtEgresos"];
        grdEgresos.DataBind();
        decimal dSuma = 0;
        for (int i = 0; i < dtCtas.Tables["dtIngresos"].Rows.Count; i++)
            dSuma += Convert.ToDecimal(dtCtas.Tables["dtIngresos"].Rows[i]["valor"].ToString());
        lblTotalIngresos.Text = dSuma.ToString();
        dSuma = 0;
        for (int i = 0; i < dtCtas.Tables["dtEgresos"].Rows.Count; i++)
            dSuma += Convert.ToDecimal(dtCtas.Tables["dtEgresos"].Rows[i]["valor"].ToString());
        lblTotalGastos.Text = dSuma.ToString();

        lblSaldoNeto.Text = (Convert.ToDecimal(lblTotalIngresos.Text) - Convert.ToDecimal(lblTotalGastos.Text)).ToString();

        try
        {
            lblTotalIngresosGeneral.Text = (Convert.ToDecimal(lblUtilidadNeta.Text) + Convert.ToDecimal(lblTotalIngresos.Text)).ToString();
        }
        catch
        {
            lblTotalIngresosGeneral.Text = "0";
        }
    }

    protected void cmdRefrescarInfFinanciera_Click(object sender, EventArgs e)
    {
        DataSet dtCtas = (DataSet)Session["dtCtas"];
        grdActivos.DataSource = dtCtas.Tables["dtActivos"];
        grdActivos.DataBind();
        grdPasivos.DataSource = dtCtas.Tables["dtPasivos"];
        grdPasivos.DataBind();
        decimal dSuma = 0;
        for (int i = 0; i < dtCtas.Tables["dtActivos"].Rows.Count; i++)
            dSuma += Convert.ToDecimal(dtCtas.Tables["dtActivos"].Rows[i]["valor"].ToString());
        lblTotalActivos.Text = dSuma.ToString();
        dSuma = 0;
        for (int i = 0; i < dtCtas.Tables["dtPasivos"].Rows.Count; i++)
            dSuma += Convert.ToDecimal(dtCtas.Tables["dtPasivos"].Rows[i]["valor"].ToString());
        lblTotalPasivos.Text = dSuma.ToString();

        lblTotalPatrimonio.Text = (Convert.ToDecimal(lblTotalActivos.Text) - Convert.ToDecimal(lblTotalPasivos.Text)).ToString();

    }

    protected void cmdBuscarCredito_Click(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;

            lblEstadoProducto.Text = "T";//**T= TODOS LO PRODUCTO

            ListaExcepcionesCredito(txtNumCreditoAux.Text, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_BUSCACREDITO(((objUsario)Session["usuarios"]).SCodigoEmp,
                                        txtNumCreditoAux.Text, txtCodigoSocioAux.Text, txtCodigoProdAux.Text, txtMoneda.Text, out sError);
            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR DATOS CREDITO");
                return;
            }
            txtNumCreditos.Text = dt.Tables[0].Rows[0]["numero_credito"].ToString();
            cmbMoneda.SelectedValue = dt.Tables[0].Rows[0]["codigo_moneda"].ToString();
            cmbMoneda_SelectedIndexChanged(null, null);
            cmbTipoPersona.SelectedValue = dt.Tables[0].Rows[0]["codigo_tipo_cli"].ToString();
            cmbTipoPersona_SelectedIndexChanged(null, null);
            cmbProducto.SelectedValue = dt.Tables[0].Rows[0]["codigo_producto"].ToString();
            cmbProducto_SelectedIndexChanged(null, null);

            ddlSudSegmento.SelectedValue = dt.Tables[0].Rows[0]["codigo_subgrupo"].ToString();
            ddlSudSegmento_SelectedIndexChanged(null, null);

            txtNroSocio.Text = dt.Tables[0].Rows[0]["codigo_socio"].ToString();
            txtNorIdentificacion.Text = dt.Tables[1].Rows[0]["numero_identificacion"].ToString();
            txtNombreSocio.Text = dt.Tables[1].Rows[0]["nombressocio"].ToString();
            txtNumCreditosOtorgados.Text = dt.Tables[1].Rows[0]["totalcreditosotorgados"].ToString();
            cmbEstado.SelectedValue = dt.Tables[0].Rows[0]["estado_cred"].ToString();

            ValidarDatos();

            if (dt.Tables[0].Rows[0]["CREDITO_REESTRUCTURADO"].ToString().Length != 0)
            {
                try
                {
                    ddlEstOperacion.SelectedValue = dt.Tables[0].Rows[0]["CREDITO_REESTRUCTURADO"].ToString();
                    ddlEstOperacion_SelectedIndexChanged(null, null);
                }
                catch (Exception ex)
                {

                }
            }



            if (txtCodOperacion.Text != "N")
            {
                txtCodCredAnt.Text = null;
                if (dt.Tables[0].Rows[0]["DOCUMENTO_ANTERIOR_CREDITO"].ToString().Length != 0)
                {
                    pnlNumCred.Visible = true;
                    txtCodCredAnt.Text = dt.Tables[0].Rows[0]["DOCUMENTO_ANTERIOR_CREDITO"].ToString();

                }
                else
                {
                    txtCodCredAnt.Text = null;
                    pnlNumCred.Visible = false;
                }
            }
            else
            {
                txtCodCredAnt.Text = null;
                pnlNumCred.Visible = false;
            }



            if (dt.Tables[0].Rows[0]["DESTINO_GEOGRAFICO"].ToString().Length != 0)
            {
                txtCodDesGeografico.Text = dt.Tables[0].Rows[0]["DESTINO_GEOGRAFICO"].ToString();

                txtCodDesGeografico_TextChanged(null, null);
            }
            else
            {
                txtCodDesGeografico.Text = null;
                txtDesGeografico.Text = null;

                OKMessageBox1.ShowMessage("El Credito no tiene el destino Geografico...");
            }


            if (dt.Tables[0].Rows[0]["NIVEL_ESTUDIOS_ESPERADO"].ToString().Length != 0)
            {
                ddlNivelInstruccion.SelectedValue = dt.Tables[0].Rows[0]["NIVEL_ESTUDIOS_ESPERADO"].ToString();
                ddlNivelInstruccion_SelectedIndexChanged(null, null);
            }

            /*if (cmbEstado.SelectedValue != "P")
            {
                cmdGrabarInfTec.Enabled = false;
            }
            else
            {
                cmdGrabarInfTec.Enabled = true;
            }*/

            txtNumCarpetaDoc.Text = dt.Tables[1].Rows[0]["sec_arch_solicitud_ing"].ToString();
            txtFecha.Text = dt.Tables[0].Rows[0]["fecha_credito"].ToString();
            grdDetalleCuentas.DataSource = dt.Tables[8];
            grdDetalleCuentas.DataBind();
            chkCalculaSaldo_CheckedChanged(null, null);

            //validar();

            try
            {
                cmbDestFinanciero.SelectedValue = dt.Tables[0].Rows[0]["codigo_destino_financiero"].ToString();
                cmbDestFinanciero_SelectedIndexChanged(null, null);
            }
            catch { }

            try
            {
                cmbSecEconomico.SelectedValue = dt.Tables[0].Rows[0]["codigo_sector_economico"].ToString();
                cmbSecEconomico_SelectedIndexChanged(null, null);
            }
            catch { }



            try
            {
                txtSectorActividad.Text = dt.Tables[0].Rows[0]["codigo_sector"].ToString();
                //  cmbSectorActividad_SelectedIndexChanged(null, null); 
                recuperaSector();

                DataSet dts = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_SUBSECTOR_ACTIVIDAD(txtSectorActividad.Text, out sError);
                cmbSubSectorActividad.DataValueField = "CODIGO";
                cmbSubSectorActividad.DataTextField = "DESCRIPCION";
                cmbSubSectorActividad.DataSource = dts.Tables[0];
                cmbSubSectorActividad.SelectedIndex = 0;
                cmbSubSectorActividad.DataBind();
                cmbSubSectorActividad_SelectedIndexChanged(null, null);

            }
            catch (Exception) { }
            try
            {
                cmbSubSectorActividad.SelectedValue = dt.Tables[0].Rows[0]["codigo_subsector"].ToString();
                cmbSubSectorActividad_SelectedIndexChanged(null, null);
            }
            catch (Exception) { }

            try
            {
                cmbIndNivel1.SelectedValue = dt.Tables[0].Rows[0]["codigo_industria_nivel1"].ToString();
                cmbIndNivel1_SelectedIndexChanged(null, null);
            }
            catch (Exception) { }

            try
            {
                cmbIndNivel2.SelectedValue = dt.Tables[0].Rows[0]["codigo_industria_nivel2"].ToString();
                cmbIndNivel2_SelectedIndexChanged(null, null);
            }
            catch (Exception) { }

            try
            {
                cmbOcupar.SelectedValue = dt.Tables[0].Rows[0]["codigo_clasificacion_credito"].ToString();
                cmbOcupar_SelectedIndexChanged(null, null);
            }
            catch (Exception) { }
            txtObsDestinoCredito.Text = dt.Tables[0].Rows[0]["obs_descre"].ToString();
            cmbRecursosCreditos.SelectedValue = dt.Tables[0].Rows[0]["codigo_orirec"].ToString();
            cmbRecursosCreditos_SelectedIndexChanged(null, null);
            chkAutoDebito.Checked = dt.Tables[0].Rows[0]["deb_aut"].ToString() == "S" ? true : false;
            txtTasaEfectivaAnual.Text = dt.Tables[1].Rows[0]["tea"].ToString();
            txtTasaInteresReal.Text = dt.Tables[1].Rows[0]["tir"].ToString();
            txtMora.Text = dt.Tables[0].Rows[0]["mora"].ToString();
            txtCantSolSocio.Text = dt.Tables[0].Rows[0]["cant_soli_socio"].ToString();
            Panel2.Style.Add("display", "");
            Panel3.Style.Add("display", "");
            txtCodigoSegmentoSB.Text = dt.Tables[1].Rows[0]["codigo_tipo_Cartera"].ToString();
            txtSegmentoSB.Text = dt.Tables[1].Rows[0]["desc_tipo_cartera"].ToString();
            txtCantidadSolicitadaReal.Text = dt.Tables[0].Rows[0]["cant_soli"].ToString();
            txtTotalInversion.Text = dt.Tables[0].Rows[0]["tot_innversion"].ToString();
            //txtPlazoMeses.Text = dt.Tables[0].Rows[0]["num_cuotas"].ToString();
            cmbMeses.SelectedValue = dt.Tables[0].Rows[0]["codigo_perioc"].ToString();
            cmbMeses_SelectedIndexChanged(null, null);

            txtNumCuotas.Text = dt.Tables[0].Rows[0]["num_cuotas"].ToString();

            txtPlazoMeses.Text = ((Convert.ToDecimal(txtNumDias.Text) / 30) * Convert.ToDecimal(txtNumCuotas.Text)).ToString();

            //txtNumCuotas.Text = dt.Tables[0].Rows[0]["num_cuotas"].ToString();
            txtTasaInteres.Text = dt.Tables[0].Rows[0]["tasa_interes"].ToString();
            txtNumDiasPrimerPago.Text = dt.Tables[0].Rows[0]["numdias"].ToString();
            txtPorPignoracion.Text = dt.Tables[0].Rows[0]["porc_pig"].ToString();
            txtPeriodosGracia.Text = dt.Tables[0].Rows[0]["per_gracia"].ToString();
            cmbTablaArmotizada.SelectedValue = dt.Tables[0].Rows[0]["tab_amortiza"].ToString();
            txtSAcreditado.Text = dt.Tables[0].Rows[0]["monto_acreditado"].ToString();
            chkDiaFijo.Checked = dt.Tables[0].Rows[0]["mismodia"].ToString() == "S" ? true : false;
            chkIntFijo.Checked = dt.Tables[0].Rows[0]["interes_fijo"].ToString() == "S" ? true : false;
            chkPermanente.Checked = dt.Tables[0].Rows[0]["pigper"].ToString() == "S" ? true : false;
            chkDesemPac.Checked = dt.Tables[0].Rows[0]["desem_parc"].ToString() == "S" ? true : false;
            grdImpuestos.DataSource = dt.Tables[3];
            grdImpuestos.DataBind();
            txtTasaEfectiva.Text = dt.Tables[1].Rows[0]["tea"].ToString();
            txtTasaIntREal.Text = dt.Tables[1].Rows[0]["tir"].ToString();
            grdTablaAmortizacion.DataSource = dt.Tables[2];
            grdTablaAmortizacion.DataBind();
            grdRubrosAdicionales.DataSource = dt.Tables[4];
            grdRubrosAdicionales.DataBind();


            Double dTotFalt = 0, dTotCasol = 0, dTotSalCap = 0;
            for (int i = 0; i < dt.Tables[4].Rows.Count; i++)
            {
                dTotFalt += Convert.ToDouble(dt.Tables[4].Rows[i]["VALOR_TOTAL_FLAT"].ToString());
                dTotCasol += Convert.ToDouble(dt.Tables[4].Rows[i]["VALOR_TOTAL_DIST_CANSOL"].ToString());
                dTotSalCap += Convert.ToDouble(dt.Tables[4].Rows[i]["VALOR_TOTAL_DIST_SALCAP"].ToString());
            }
            txtTotFalt.Text = Math.Round(dTotFalt, 2).ToString();
            txtTotCansol.Text = Math.Round(dTotCasol, 2).ToString();
            txtTotSalCap.Text = Math.Round(dTotSalCap, 2).ToString();
            Double dCapitalAmort = 0, dInteresAmort = 0, dPagoAmort = 0, dRubrosAmort = 0, dTotalAmort = 0;
            for (int i = 0; i < dt.Tables[2].Rows.Count; i++)
            {
                dCapitalAmort += Convert.ToDouble(dt.Tables[2].Rows[i]["capital"].ToString());
                dInteresAmort += Convert.ToDouble(dt.Tables[2].Rows[i]["interes"].ToString());
                dPagoAmort += Convert.ToDouble(dt.Tables[2].Rows[i]["pago"].ToString());
                dRubrosAmort += Convert.ToDouble(dt.Tables[2].Rows[i]["rubros"].ToString());
                dTotalAmort += Convert.ToDouble(dt.Tables[2].Rows[i]["total"].ToString());
            }
            txtCapitalAmortizacion.Text = Math.Round(dCapitalAmort, 2).ToString();
            txtInteresAmortizacion.Text = Math.Round(dInteresAmort, 2).ToString();
            txPagoAmortizacion.Text = Math.Round(dPagoAmort, 2).ToString();
            txtRubrosAmortizacion.Text = Math.Round(dRubrosAmort, 2).ToString();
            txtTotalAmortizacion.Text = Math.Round(dTotalAmort, 2).ToString();

            Boolean ban = false;
            for (int i = 0; i < grdRubrosAdicionales.Rows.Count; i++)
            {
                DropDownList sProdCap = ((DropDownList)grdRubrosAdicionales.Rows[i].FindControl("cmbCODIGO_PRODUCTO_CAPTA"));
                if (sProdCap.Visible)
                {
                    FillDropDownList(sProdCap);
                    sProdCap.SelectedValue = "-1";
                    if (!ban)
                    {
                        sProdCap.SelectedValue = ((Label)grdRubrosAdicionales.Rows[i].FindControl("lblCODIGO_PRODUCTO_CAPTA")).Text;
                        cmbCODIGO_PRODUCTO_CAPTA_SelectedIndexChanged(sProdCap, null);
                        DropDownList sNumCuenta = ((DropDownList)grdRubrosAdicionales.Rows[i].FindControl("cmbCUEN_NUMERO_CUENTA"));
                        sNumCuenta.SelectedValue = ((Label)grdRubrosAdicionales.Rows[i].FindControl("lblCUEN_NUMERO_CUENTA")).Text;
                        ban = true;
                    }
                }
            }



            DataSet dt1 = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_NEGOCIO(out sError);
            ViewState["P_NEGOCIO"] = dt1;
            SetInitialRow();
            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
            DataRow drCurrentRow = null;

            for (int i = 0; i < dt.Tables[9].Rows.Count; i++)
            {
                drCurrentRow = dtCurrentTable.NewRow();
                drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                dtCurrentTable.Rows[i]["Actividad"] = dt.Tables[9].Rows[i]["codigo_negocio"].ToString();
                dtCurrentTable.Rows[i]["Tamano"] = dt.Tables[9].Rows[i]["tamano_negocio"].ToString();
                dtCurrentTable.Rows[i]["Tipo"] = dt.Tables[9].Rows[i]["tipo_negocio"].ToString();
                dtCurrentTable.Rows[i]["Ventas"] = dt.Tables[9].Rows[i]["ingresos_ventas_contado"].ToString();
                dtCurrentTable.Rows[i]["CtasXCobrar"] = dt.Tables[9].Rows[i]["recuperacion_ctas_cobrar"].ToString();
                dtCurrentTable.Rows[i]["CompraCost"] = dt.Tables[9].Rows[i]["compras_costos_ventas"].ToString();
                dtCurrentTable.Rows[i]["ManoObra"] = dt.Tables[9].Rows[i]["mano_obra_directa"].ToString();
                dtCurrentTable.Rows[i]["GastosEmpresa"] = dt.Tables[9].Rows[i]["gastos_empresa"].ToString();
                dtCurrentTable.Rows[i]["DeudaEmpresa"] = dt.Tables[9].Rows[i]["deuda_financieras_negocio"].ToString();
                dtCurrentTable.Rows[i]["Actividad1"] = dt.Tables[9].Rows[i]["tipo_nivel"].ToString();
                dtCurrentTable.Rows.Add(drCurrentRow);
                txtTotalEndeudamiento.Text = dt.Tables[9].Rows[i]["monto_total_endeudamiento"].ToString();
                txtCuotaMensual.Text = dt.Tables[9].Rows[i]["cuota_mensual"].ToString();
                chkTieneNegocio.Checked = dt.Tables[9].Rows[i]["tiene_negocio"].ToString() == "S" ? true : false;
            }
            chkTieneNegocio_CheckedChanged(null, null);
            grdNegocio.DataSource = dtCurrentTable;
            grdNegocio.DataBind();
            SetPreviousData();

            calcularSumasFlujoCajaNegocio();

            DataTable dtIngresos = null, dtEgresos = null;
            DataSet dtCtas = null;
            dtIngresos = CrearTablaTemporalIngresosEgresos();
            dtEgresos = CrearTablaTemporalIngresosEgresos();
            for (int i = 0; i < dt.Tables[11].Rows.Count; i++)
            {
                if (dt.Tables[11].Rows[i]["tipo"].ToString().Equals("I"))
                    dtIngresos.Rows.Add(dt.Tables[11].Rows[i]["codigo"].ToString(), dt.Tables[11].Rows[i]["descripcion"].ToString(), dt.Tables[11].Rows[i]["valor"].ToString(), dt.Tables[11].Rows[i]["observacion"].ToString());
                else
                    dtEgresos.Rows.Add(dt.Tables[11].Rows[i]["codigo"].ToString(), dt.Tables[11].Rows[i]["descripcion"].ToString(), dt.Tables[11].Rows[i]["valor"].ToString(), dt.Tables[11].Rows[i]["observacion"].ToString());
            }
            dtCtas = new DataSet();
            dtCtas.Tables.Add(dtIngresos);
            dtCtas.Tables[0].TableName = "dtIngresos";
            dtCtas.Tables.Add(dtEgresos);
            dtCtas.Tables[1].TableName = "dtEgresos";
            Session["dtCtasEI"] = dtCtas;

            grdIngresos.DataSource = dtCtas.Tables[0];
            grdIngresos.DataBind();
            grdEgresos.DataSource = dtCtas.Tables[1];
            grdEgresos.DataBind();

            cmdRefrescar_Click(null, null);

            DataTable dtActivos = null, dtPasivos = null;
            dtActivos = CrearTablaTemporalIngresosEgresos();
            dtPasivos = CrearTablaTemporalIngresosEgresos();
            for (int i = 0; i < dt.Tables[10].Rows.Count; i++)
            {
                if (dt.Tables[10].Rows[i]["tipo"].ToString().Equals("A"))
                    dtActivos.Rows.Add(dt.Tables[10].Rows[i]["cue_codigo"].ToString(), dt.Tables[10].Rows[i]["descripcion"].ToString(), dt.Tables[10].Rows[i]["valor"].ToString(), dt.Tables[10].Rows[i]["observacion"].ToString());
                else
                    dtPasivos.Rows.Add(dt.Tables[10].Rows[i]["cue_codigo"].ToString(), dt.Tables[10].Rows[i]["descripcion"].ToString(), dt.Tables[10].Rows[i]["valor"].ToString(), dt.Tables[10].Rows[i]["observacion"].ToString());
            }

            dtCtas = new DataSet();
            dtCtas.Tables.Add(dtActivos);
            dtCtas.Tables[0].TableName = "dtActivos";
            dtCtas.Tables.Add(dtPasivos);
            dtCtas.Tables[1].TableName = "dtPasivos";
            Session["dtCtas"] = dtCtas;

            grdActivos.DataSource = dtCtas.Tables[0];
            grdActivos.DataBind();
            grdPasivos.DataSource = dtCtas.Tables[1];
            grdPasivos.DataBind();
            cmdRefrescarInfFinanciera_Click(null, null);

            grdTipoProduccion.DataSource = dt.Tables[12];
            grdTipoProduccion.DataBind();

            grdClasificacionCostos.DataSource = dt.Tables[13];
            grdClasificacionCostos.DataBind();

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt11 = (new clsSolicitudCredito(objGen)).CargaP_OFICIALES_CREDITO(objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, cmbEstado.SelectedValue, out sError);
            cmbOficialCredito.DataValueField = "CODIGO_USUARIO";
            cmbOficialCredito.DataTextField = "NOMBRES";
            cmbOficialCredito.DataSource = dt11.Tables[0];

            if (!dt.Tables[0].Rows[0]["oficre"].ToString().Equals("-1"))
                cmbOficialCredito.SelectedValue = dt.Tables[0].Rows[0]["oficre"].ToString();

            cmbOficialCredito.DataBind();
            cmbOficialCredito_SelectedIndexChanged(null, null);

            txtObservaciones1.Text = dt.Tables[0].Rows[0]["obs"].ToString();
            txtObservaciones2.Text = dt.Tables[0].Rows[0]["obs_estado"].ToString();

            lblNombreProduccion.Text = "";
            lblNombreProduccion.Text = "";

            grdCincoCredito.DataSource = dt.Tables[5];
            grdCincoCredito.DataBind();

            grdScore.DataSource = dt.Tables[14];
            grdScore.DataBind();


            txtCodigoScore.Text = dt.Tables[6].Rows[0]["score_cred"].ToString();
            txtCalfA.Text = dt.Tables[6].Rows[0]["califica_a"].ToString();
            txtCalfB.Text = dt.Tables[6].Rows[0]["califica_b"].ToString();
            txtCalfC.Text = dt.Tables[6].Rows[0]["califica_c"].ToString();
            txtCalfD.Text = dt.Tables[6].Rows[0]["califica_d"].ToString();
            txtCalfE.Text = dt.Tables[6].Rows[0]["califica_e"].ToString();
            grdHistCabecera.DataSource = dt.Tables[15];
            grdHistCabecera.DataBind();

            lblMensajeGrabarInfTec.Text = "";
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.Message, "Atención");
            return;
        }

    }

    protected void txtCodDesGeografico_TextChanged(object sender, EventArgs e)
    {
        try
        {
            int i = txtCodDesGeografico.Text.IndexOf('^');
            if (i >= 0)
            {
                txtDesGeografico.Text = (Server.HtmlDecode(txtCodDesGeografico.Text.Remove(0, i + 1)).Replace("&#209;", "Ñ")).Trim();
                txtCodDesGeografico.Text = (txtCodDesGeografico.Text.Remove(i, txtCodDesGeografico.Text.Length - i)).Trim();
            }
            else
            {//BUSCAR LUGAR POR CODIGO
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet ds = ((new clsInformacion(objGen)).CargarDatosSql("select descripcion from SOCIOS_LUGARES WHERE codigo =" + txtCodDesGeografico.Text, out sError));
                if (ds.Tables[0].Rows.Count == 0)
                    txtDesGeografico.Text = "No encontrado";
                else
                    txtDesGeografico.Text = ds.Tables[0].Rows[0][0].ToString().Trim();
            }
        }
        catch
        {
            txtDesGeografico.Text = "No encontrado";
        }
    }

    protected void cmbCODIGO_PRODUCTO_CAPTA_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList dd = (DropDownList)sender;
        GridViewRow objFila = (GridViewRow)dd.Parent.Parent;
        string ss = dd.SelectedValue.ToString();
        DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_CUENTAS_SOCIO(ss, txtNroSocio.Text, txtMoneda.Text, txtTipoPersona.Text,
                                                                                            ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
        dt.Tables[0].Rows.Add("Seleccionar");
        DropDownList sNumCue = (DropDownList)objFila.FindControl("cmbCUEN_NUMERO_CUENTA");
        sNumCue.DataTextField = "CUEN_NUMERO_CUENTA";
        sNumCue.DataValueField = "CUEN_NUMERO_CUENTA";
        sNumCue.DataSource = dt;
        sNumCue.SelectedValue = "Seleccionar";
        sNumCue.Visible = true;
        sNumCue.DataBind();
    }


    protected void cmbOficialCredito_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoOficialCredito.Text = cmbOficialCredito.SelectedValue.ToString();
    }

    protected void grdHistCabecera_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            for (int i = 0; i < grdHistCabecera.Rows.Count; i++)
                grdHistCabecera.Rows[i].BackColor = System.Drawing.Color.White;

            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigo = ((Label)grdHistCabecera.Rows[rowNum].FindControl("lblNumCredito")).Text;
            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_VERCUOTAS(((objUsario)Session["usuarios"]).SCodigoEmp, sCodigo, out sError);
            grdHistDetalle.DataSource = dt.Tables[0];
            grdHistDetalle.DataBind();
            lblTotalCreditos.Text = dt.Tables[0].Compute("sum(total)", "").ToString();

            grdHistCabecera.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
        }
    }

    protected void cmdProcesar_Click(object sender, EventArgs e)
    {
        string sCodigoError;
        lblMensajeCola.Text = "";
        DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_BUSCA_CREDITOS_X_CEDULA(((objUsario)Session["usuarios"]).SCodigoEmp, txtNumCedula.Text, out sCodigoError, out sError);
        if (sCodigoError.Trim().Length > 0)
        {
            lblMensajeCola.Text = sCodigoError;
            if (ViewState["grillacola"] != null)
            {
                DataTable dtt = (DataTable)ViewState["grillacola"];
                dtt.Rows.Clear();
                grdColateral.DataSource = dtt;
                grdColateral.DataBind();
            }
            return;
        }
        grdColateral.DataSource = dt.Tables[0];
        grdColateral.DataBind();
        if (ViewState["grillacola"] == null)
            ViewState.Add("grillacola", dt.Tables[0]);
        else
            ViewState["grillacola"] = dt.Tables[0];
    }

    protected void brnListCredLiquidados_Click(object sender, EventArgs e)
    {

    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        Iframe5.Attributes.Add("src", "../Credito/listadogarantias.aspx?codigoCredito=" + txtNumCreditos.Text + "&codigoSocio=" + txtNroSocio.Text + "&producto=" + txtProducto.Text +
                                                   "&moneda=" + txtMoneda.Text + "&tipopersona=" + txtTipoPersona.Text + "&EstadoCredito=" + cmbEstado.SelectedValue + "&sNombreSocio=" + txtNombreSocio.Text);
        ModalPopupExtender6.Show();
    }

    protected void btnDocumentos_Click(object sender, EventArgs e)
    {
        if (txtNroSocio.Text.Length != 0 || txtNombreSocio.Text.Length != 0)
        {
            if (txtNumCreditos.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede cargar la documentación porque no existe el código del Crédito.");
                return;
            }

            IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + txtNroSocio.Text + "&NUMERO_OPERACION=" + txtNumCreditos.Text;
            ModalPopupExtender_DOCUFIN.Show();
        }
        else
        {
            OKMessageBox1.ShowMessage("No se puede cargar la documentación porque no existe el código del socio.");
        }
    }
}