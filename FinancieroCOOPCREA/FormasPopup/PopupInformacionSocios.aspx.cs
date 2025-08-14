using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosCredito;
using CapaDeDatosDocumentologia;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class FormasPopup_PopupIngresoSocios : System.Web.UI.Page
{
    string sError;
    string sTipoPersona;
    string sTipoIdentificacion;
    string sEstadoCivil;
    string sGenero;
    string sLugarnacimiento;
    string sProfesion;
    string sCodigoOpcion = "B11_F_PAR11_CLI";
    string sSubCodigo = "INFORMACION_SOCIO";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            sConsultaDocumentologia(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            if (((objUsario)Session["usuarios"]).SCodigoUser == "118")
            {
                ddlCauVin.Enabled = true;
                txtCauVin.Enabled = true;
                txtFechaCauVin.Enabled = true;
                dpFecDesvin.Enabled = true;

                txtCodCausalVinPJ.Enabled = true;
                ddlCausalVinPJ.Enabled = true;
                dtpFechaVinPJ.Enabled = true;
                dpFechaDesvinPerJuri.Enabled = true;
            }
            else
            {
                ddlCauVin.Enabled = false;
                txtCauVin.Enabled = false;
                txtFechaCauVin.Enabled = false;
                dpFecDesvin.Enabled = false;

                txtCodCausalVinPJ.Enabled = false;
                ddlCausalVinPJ.Enabled = false;
                dtpFechaVinPJ.Enabled = false;
                dpFechaDesvinPerJuri.Enabled = false;
            }

            txtCodigoSucursal.Style.Add("display", "none");
            txtCodigoAgencia.Style.Add("display", "none");
            txtCodigoEstado.Style.Add("display", "none");

            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_PROFESIONES(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            cmbProfesion.DataTextField = "DESCRIPCION";
            cmbProfesion.DataValueField = "CODIGO_PROFESION";
            cmbProfesion.DataSource = dt.Tables[0];
            cmbProfesion.DataBind();
            cmbProfesion_SelectedIndexChanged(null, null);

            cmbProfesionConyuge.DataTextField = "DESCRIPCION";
            cmbProfesionConyuge.DataValueField = "CODIGO_PROFESION";
            cmbProfesionConyuge.DataSource = dt.Tables[0];
            cmbProfesionConyuge.DataBind();
            cmbProfesionConyuge_SelectedIndexChanged(null, null);

            dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_INSTRUCCIONES(out sError);
            cmbInstruccion.DataTextField = "DESCRIPCION";
            cmbInstruccion.DataValueField = "CODIGO_INSTRUCCION";
            cmbInstruccion.DataSource = dt.Tables[0];
            cmbInstruccion.DataBind();
            cmbInstruccion_SelectedIndexChanged(null, null);

            cmbInstrccionConyuge.DataTextField = "DESCRIPCION";
            cmbInstrccionConyuge.DataValueField = "CODIGO_INSTRUCCION";
            cmbInstrccionConyuge.DataSource = dt.Tables[0];
            cmbInstrccionConyuge.DataBind();
            cmbInstrccionConyuge_SelectedIndexChanged(null, null);


            dt = (new clsInformacion((objGeneral)Session["servidor"])).CargaP_OFICIAL_CUENTA(out sError);
            cmbAsesor.DataValueField = "CODIGO_USUARIO";
            cmbAsesor.DataTextField = "NOMBRES";
            cmbAsesor.DataSource = dt.Tables[0];
            cmbAsesor.DataBind();
            cmbAsesor_SelectedIndexChanged(null, null);

            dt = (new clsInformacion((objGeneral)Session["servidor"])).CargaP_TIPOS_IDENTIFICA(out sError);
            cmbTipoId.DataValueField = "codigo";
            cmbTipoId.DataTextField = "descripcion";
            cmbTipoId.DataSource = dt.Tables[0];
            cmbTipoId.DataBind();
            cmbTipoId_SelectedIndexChanged(null, null);

            dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_TIPO_PERSONA(out sError);
            cmbTipoPersona.DataValueField = "sing_tipopersona";
            cmbTipoPersona.DataTextField = "descripcion";
            cmbTipoPersona.DataSource = dt.Tables[0];
            cmbTipoPersona.DataBind();
            cmbTipoPersona_SelectedIndexChanged(null, null);

            dt = (new clsInformacion((objGeneral)Session["servidor"])).CargaP_TIPOS_IDENTIFICA(out sError);
            cmbTipoIDConyugue.DataValueField = "codigo";
            cmbTipoIDConyugue.DataTextField = "descripcion";
            cmbTipoIDConyugue.DataSource = dt.Tables[0];
            cmbTipoIDConyugue.DataBind();


            dt = (new clsInformacion((objGeneral)Session["servidor"])).CargaP_OFICIAL_CUENTA(out sError);
            ddlAsesorSocioJuri.DataValueField = "CODIGO_USUARIO";
            ddlAsesorSocioJuri.DataTextField = "NOMBRES";
            ddlAsesorSocioJuri.DataSource = dt.Tables[0];
            ddlAsesorSocioJuri.DataBind();
            ddlAsesorSocioJuri_SelectedIndexChanged(null, null);


            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dtOE = (new clsInformacion(objGen)).devuelveOriEco(out sError);

            ddlOriIngreEcoPJ.DataSource = dtOE.Tables[0];
            ddlOriIngreEcoPJ.DataTextField = "DESCRIPCION";
            ddlOriIngreEcoPJ.DataValueField = "CODIGO";
            ddlOriIngreEcoPJ.DataBind();
            ddlOriIngreEcoPJ_SelectedIndexChanged(null, null);


            DataSet dtCV = (new clsInformacion(objGen)).devuelveCauVin(out sError);

            ddlCausalVinPJ.DataSource = dtCV.Tables[0];
            ddlCausalVinPJ.DataTextField = "DESCRIPCION";
            ddlCausalVinPJ.DataValueField = "CODIGO_VINCULACION";
            ddlCausalVinPJ.DataBind();
            ddlCausalVinPJ_SelectedIndexChanged(null, null);

            DataSet dt1 = (new clsInformacion(objGen)).devuelveOriEco(out sError);

            ddlOriIngEco.DataSource = dt1.Tables[0];
            ddlOriIngEco.DataTextField = "DESCRIPCION";
            ddlOriIngEco.DataValueField = "CODIGO";
            ddlOriIngEco.DataBind();
            ddlOriIngEco_TextChanged(null, null);

            DataSet dt2 = (new clsInformacion(objGen)).devuelveCauVin(out sError);

            ddlCauVin.DataSource = dt2.Tables[0];
            ddlCauVin.DataTextField = "DESCRIPCION";
            ddlCauVin.DataValueField = "CODIGO_VINCULACION";
            ddlCauVin.DataBind();
            ddlCauVin_TextChanged(null, null);


            DataSet dtV = (new clsInformacion(objGen)).CargarTipoVinculacion(out sError);
            if (sError.Length == 0)
            {
                ddlTipRelaCoop.DataSource = dtV.Tables[0];
                ddlTipRelaCoop.DataTextField = "DESCRIPCION";
                ddlTipRelaCoop.DataValueField = "TIPO_RELA";
                ddlTipRelaCoop.DataBind();

                ddlTipRelaCoop_SelectedIndexChanged(null, null);
            }
            else
            {
                OKMessageBox1.ShowMessage("ERROR : CARGAR TIPO DE VINCULACIÓN " + sError);
            }
            /**********************************************************************************************************/

            /***************FLUJO DE CAJA********************/
            chkTieneNegocio_CheckedChanged(null, null);
            /************************************************/
            cmdExpPolitica_SelectedIndexChanged(null, null);

            TabContainer2.ActiveTabIndex = 0;

            txtCodigoSocio.Text = Request.QueryString["sCodSocio"];
            txtCodigoSocio_TextChanged(null, null);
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
    private void recuperaSector3()
    {

        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        //DataSet dsec = ((new clsInformacion(objGen)).CargarDatosSql("select codigo, descripcion "
        //                                                              + "from CONF_ACTIV_ECO_SOCIO "
        //                                                              + "where trim(codigo) = '" + txtCodigoSectorConyu.Text + "'", out sError));
        DataSet dsec = ((new clsInformacion(objGen)).CargarDatosSql("select codigo, descripcion "
                                                                  + "from VIMACOOP.sifv_actividades_economicas "
                                                                  + "where trim(codigo) = '" + txtCodigoSectorConyu.Text + "'", out sError));
        if (dsec.Tables[0].Rows.Count > 0)
        {
            txtProfesionConyuge.Text = dsec.Tables[0].Rows[0]["descripcion"].ToString();
        }

        DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_SUBSECTOR(txtCodigoSectorConyu.Text, out sError);
        cmbSubSectorConyu.DataValueField = "codigo";
        cmbSubSectorConyu.DataTextField = "descripcion";
        cmbSubSectorConyu.DataSource = dt.Tables[0];
        cmbSubSectorConyu.DataBind();
        cmbSubSectorConyu_SelectedIndexChanged(null, null);
    }

    private void SetInitialRow()
    {
        DataTable dt = new DataTable();
        DataRow dr = null;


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


        dr = dt.NewRow();
        dr["RowNumber"] = 1;
        dt.Rows.Add(dr);

        ViewState["CurrentTable"] = dt;
        grdNegocio.DataSource = dt;
        grdNegocio.DataBind();

        DropDownList ddl1 = (DropDownList)grdNegocio.Rows[0].Cells[0].FindControl("cmbActividad");
        DropDownList ddl3 = (DropDownList)grdNegocio.Rows[0].Cells[0].FindControl("cmbTipo");
        FillDropDownListFC(ddl1, "A");
        FillDropDownListFC(ddl3, "T");

    }

    private void FillDropDownListFC(DropDownList ddl, string sTipo)
    {
        ArrayList arr = GetDummyDataFC(sTipo);
        foreach (System.Web.UI.WebControls.ListItem item in arr)
        {
            ddl.Items.Add(item);
        }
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
                        ddl1.Items.FindByText(dt.Rows[i]["PE"].ToString()).Selected = true;
                        ddl1.SelectedValue = dt.Rows[i]["Actividad"].ToString();
                        ddl2.ClearSelection();
                        ddl2.Items.FindByText(dt.Rows[i]["Bancos"].ToString()).Selected = true;
                        ddl2.SelectedValue = dt.Rows[i]["Tamano"].ToString();
                        ddl3.ClearSelection();
                        ddl3.Items.FindByText(dt.Rows[i]["PE"].ToString()).Selected = true;
                        ddl3.SelectedValue = dt.Rows[i]["Tipo"].ToString();
                        ddl4.ClearSelection();
                        ddl4.Items.FindByText(dt.Rows[i]["Bancos"].ToString()).Selected = true;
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

        dt.Columns.Add(new DataColumn("codigo", typeof(string)));
        dt.Columns.Add(new DataColumn("descripcion", typeof(string)));
        dt.Columns.Add(new DataColumn("valor", typeof(string)));
        dt.Columns.Add(new DataColumn("observacion", typeof(string)));
        return dt;
    }

    protected void Buttoni_Click(object sender, EventArgs e)
    {
        try
        {
            string Mensaje;
            if (txtCodigoSocio.Text.Length != 0)
            {
                string sActivos, sPasivos, sPatrimonio, sIngresos, Egresos;
                r2d2 rd = new r2d2();
                List<string> L = rd.sith(txtCodigoSocio.Text);
                txtCodigoSocio.Text = L[0].ToString();
                DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_RECUPERA_SOCIOS(txtCodigoSocio.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out Mensaje, out sError);

                DataSet dtFluFin = (new clsInformacion((objGeneral)Session["servidor"])).p_FlujoInfoFin(((objUsario)Session["usuarios"]).SCodigoEmp, txtCodigoSocio.Text, out sActivos, out sPasivos,
                                                                                                          out sPatrimonio, out sIngresos, out Egresos, out sError);


                if (sError.Length == 0)
                {
                    if (dt.Tables[0].Rows.Count > 0)
                    {
                        txtNumSoli.Text = dt.Tables[0].Rows[0]["sing_numsoli"].ToString();
                        txtCodigoSucursal.Text = dt.Tables[0].Rows[0]["codigo_agencia"].ToString();
                        txtCodigoAgencia.Text = dt.Tables[0].Rows[0]["codigo_sucursal"].ToString();
                        txtSucursal.Text = dt.Tables[0].Rows[0]["NOMBRE_SUCURSAL"].ToString();
                        txtAgencia.Text = dt.Tables[0].Rows[0]["nombre_agencia"].ToString();
                        txtCodigoEstado.Text = dt.Tables[0].Rows[0]["codigo_estado_soli"].ToString();
                        txtClasePersona.Text = dt.Tables[0].Rows[0]["codigo_clase_persona"].ToString();

                        txtTipoPersona.Text = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString();
                        cmbTipoPersona.SelectedValue = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString();
                        pnlNatural.Visible = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("1") ? true : false;
                        pnlJuridico.Visible = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("1") ? false : true;
                        cmbTipoPersona.SelectedValue = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString();
                        txtEstado.Text = dt.Tables[0].Rows[0]["Nombre_estado_soli"].ToString();

                        lblNormalEliminato.Text = dt.Tables[0].Rows[0]["mcli_flag"].ToString().Equals("1") ? "NORMAL" : "ELIMINADO";
                        txtTipoId.Text = dt.Tables[0].Rows[0]["codigo_identificacion"].ToString();
                        cmbTipoId.SelectedValue = dt.Tables[0].Rows[0]["codigo_identificacion"].ToString();
                        txtNumeroId.Text = dt.Tables[0].Rows[0]["mcli_numero_id"].ToString();

                        lblActaIngreso.Text = dt.Tables[0].Rows[0]["NUMERO_ACTA_APROB"].ToString();
                        lblFechaIngreso.Text = dt.Tables[0].Rows[0]["FECHA_APROB_CONSEJO"].ToString();
                        /*lblActaSalida.Text = dt.Tables[0].Rows[0][""].ToString();
                        lblFechaSalida.Text = Convert.ToDateTime(dt.Tables[0].Rows[0][""].ToString()).ToString("dd/MM/yyyy");*/

                        try
                        {
                            if (txtTipoPersona.Text == "1")
                            {

                                cmdExpPolitica.SelectedValue = dt.Tables[0].Rows[0]["EXPO_POLITICA"].ToString();
                                cmdExpPolitica_SelectedIndexChanged(null, null);
                                txtCargoPolitico.Text = dt.Tables[0].Rows[0]["CARGO_POLITICO"].ToString();
                                txtVinculoPolitico.Text = dt.Tables[0].Rows[0]["VINCULO_POLITICO"].ToString();
                                txtNombPersonaPol.Text = dt.Tables[0].Rows[0]["NOMB_PERSONAPOL"].ToString();
                                txtVinculoPersona.Text = dt.Tables[0].Rows[0]["VINCULO_PERSONAPOL"].ToString();
                            }
                            else
                            {
                                cmdExpPoliticaJur.SelectedValue = dt.Tables[0].Rows[0]["EXPO_POLITICA"].ToString();
                            }
                        }
                        catch { }

                        if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("1"))
                        {


                            pnlJuridicoD.Visible = false;
                            pnlNaturalD.Visible = true;
                            pnlNaturalD1.Visible = true;
                            pnlNaturalD2.Visible = true;

                            TabContainer2.Tabs[2].Visible = true;
                            TabContainer2.Tabs[7].Visible = true;
                            TabContainer2.Tabs[8].Visible = true;

                            txtNombres.Text = dt.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString();
                            txtApellidoPat.Text = dt.Tables[0].Rows[0]["mcli_apellido_pat"].ToString();
                            txtApellidoMat.Text = dt.Tables[0].Rows[0]["mcli_apellido_mat"].ToString();

                            txtProRelaComer.Text = dt.Tables[0].Rows[0]["proposito"].ToString();
                            txtBenefMuerte.Text = dt.Tables[0].Rows[0]["BENEF_MUERTE"].ToString();


                            try
                            {
                                cmbInstruccion.SelectedValue = dt.Tables[0].Rows[0]["CODIGO_INSTRUCCION"].ToString();
                                cmbInstruccion_SelectedIndexChanged(null, null);
                            }

                            catch
                            { }

                            try
                            {
                                ddlTipRelaCoop.SelectedValue = dt.Tables[0].Rows[0]["TIPO_RELA_COOP"].ToString();
                                txtCodTipRelaCoop.Text = ddlTipRelaCoop.SelectedValue;
                            }

                            catch
                            {
                                ddlTipRelaCoop.SelectedValue = "0";
                            }

                            try
                            {
                                ddlOriIngEco.SelectedValue = dt.Tables[0].Rows[0]["ORIGEN_INGRESO_ECON"].ToString();
                                txtOriIngEcono.Text = ddlOriIngEco.SelectedValue;

                            }
                            catch
                            {
                            }

                            try
                            {
                                ddlCauVin.SelectedValue = dt.Tables[0].Rows[0]["CAUSAL_VINCULACION"].ToString();

                                txtCauVin.Text = ddlCauVin.SelectedValue;

                            }
                            catch
                            {
                                ddlCauVin.SelectedValue = "NV";
                                ddlCauVin_TextChanged(null, null);
                            }
                            try
                            {
                                txtFechaCauVin.CalendarDate = Convert.ToDateTime(dt.Tables[0].Rows[0]["fecha_vinculacion"].ToString());
                            }
                            catch (Exception) { }

                            try
                            {
                                dpFecDesvin.CalendarDate = Convert.ToDateTime(dt.Tables[0].Rows[0]["FECHA_DESVINCULACION"].ToString());
                            }
                            catch (Exception ex) { }

                            chkTieSegu.Checked = dt.Tables[0].Rows[0]["mcli_tiene_seguro"].ToString().Equals("S") ? true : false;
                            chkTieSegu_CheckedChanged(null, null);

                            if (dt.Tables[16].Rows.Count > 0)
                            {
                                txtRecibire.Text = dt.Tables[16].Rows[0]["recibira"].ToString();
                                txtEnviare.Text = dt.Tables[16].Rows[0]["enviara"].ToString();

                                chkRelaExt.Checked = dt.Tables[16].Rows[0]["tiene_rela"].ToString().Equals("S") ? true : false;
                                chkRelaExt_CheckedChanged(null, null);

                            }

                            txtObservaciones.Text = dt.Tables[0].Rows[0]["mcli_observac"].ToString();
                            ddlEsCivilSocio.SelectedValue = dt.Tables[0].Rows[0]["codigo_estado_civil"].ToString();
                            optSexo.SelectedValue = dt.Tables[0].Rows[0]["mcli_sexo"].ToString();
                            chkDiscapacidad.Checked = dt.Tables[0].Rows[0]["habilidades_especiales"].ToString().Equals("1") ? true : false;
                            chkApoderado.Checked = dt.Tables[0].Rows[0]["apoderado"].ToString().Equals("1") ? true : false;
                            pnlRepre.Visible = dt.Tables[0].Rows[0]["apoderado"].ToString().Equals("1") ? true : false;
                            txtIdApoderado.Text = dt.Tables[0].Rows[0]["aponumid"].ToString();
                            txtNomApoderado.Text = dt.Tables[0].Rows[0]["aponom"].ToString();
                            txtCodigoProfecion.Text = dt.Tables[0].Rows[0]["codigo_profesion"].ToString();
                            try
                            {
                                cmbProfesion.SelectedValue = dt.Tables[0].Rows[0]["codigo_profesion"].ToString();
                            }
                            catch { }
                            txtObservacionProf.Text = dt.Tables[0].Rows[0]["observacion_profesion"].ToString();
                            txtCodigoLugarNac.Text = dt.Tables[0].Rows[0]["mcli_lugnaci"].ToString();
                            txtNombreLugar.Text = dt.Tables[0].Rows[0]["NOMBRE_LUGNACI"].ToString();
                            txtEmail.Text = dt.Tables[0].Rows[0]["email"].ToString();


                            try
                            {
                                txtFecha.CalendarDate = Convert.ToDateTime(dt.Tables[0].Rows[0]["mcli_fecnaci"].ToString());
                            }
                            catch { }
                            txtNumDocServBasicos.Text = dt.Tables[0].Rows[0]["num_servicio_basico"].ToString();
                            try
                            {
                                txtDescripcionSerBasicos.SelectedValue = dt.Tables[0].Rows[0]["desc_servicio_basico"].ToString();
                            }
                            catch { txtDescripcionSerBasicos.SelectedIndex = 0; }
                            txtCodigoAsesor.Text = dt.Tables[0].Rows[0]["codigo_oficial_credito"].ToString();
                            try
                            {
                                cmbAsesor.SelectedValue = dt.Tables[0].Rows[0]["codigo_oficial_credito"].ToString();
                            }
                            catch { }
                            lblMenAsesor.Text = "";
                            lblMenTipoPersona.Text = "";
                            txtNucleoFamiliar.Text = dt.Tables[0].Rows[0]["mcli_nucleo_familiar"].ToString();
                            txtCargasFamiliares.Text = dt.Tables[0].Rows[0]["mcli_cargas_fami"].ToString();
                            txtSueldoFamiliar.Text = dt.Tables[0].Rows[0]["sueldo_promedio_mensual"].ToString();
                            chkTieneBono.Checked = dt.Tables[0].Rows[0]["bono_gobierno"].ToString().Equals("1") ? true : false;


                            dtInfoSocio dtinfo = new dtInfoSocio();
                            if (dt.Tables[1].Rows.Count != 0)
                            {
                                dtinfo.certificados.Merge(dt.Tables[1]);
                            }
                            if (dt.Tables[3].Rows.Count != 0)
                            {
                                dtinfo.celulares.Merge(dt.Tables[3]);
                            }
                            if (dt.Tables[4].Rows.Count != 0)
                            {
                                dtinfo.cargasfamiliares.Merge(dt.Tables[4]);
                            }

                            if (dt.Tables[5].Rows.Count != 0)
                            {
                                dtinfo.direccionsocio.Merge(dt.Tables[5]);
                            }
                            if (dt.Tables[6].Rows.Count != 0)
                            {
                                dtinfo.trabajoprin.Merge(dt.Tables[6]);
                            }

                            if (dt.Tables[7].Rows.Count != 0)
                            {
                                dtinfo.trabajosec.Merge(dt.Tables[7]);
                            }
                            if (dt.Tables[8].Rows.Count != 0)
                            {
                                dtinfo.refredrelacion.Merge(dt.Tables[8]);
                            }
                            if (dt.Tables[9].Rows.Count != 0)
                            {
                                dtinfo.refbancarias.Merge(dt.Tables[9]);
                            }
                            if (dt.Tables[10].Rows.Count != 0)
                            {
                                dtinfo.refpersonales.Merge(dt.Tables[10]);
                            }
                            if (dt.Tables[11].Rows.Count != 0)
                            {
                                dtinfo.refcomerciales.Merge(dt.Tables[11]);
                            }
                            if (dt.Tables[13].Rows.Count != 0)
                            {
                                dtinfo.direccionconyu.Merge(dt.Tables[13]);
                            }
                            if (dt.Tables[14].Rows.Count != 0)
                            {
                                dtinfo.vinculados.Merge(dt.Tables[14]);
                            }

                            if (dt.Tables[15].Rows.Count != 0)
                            {
                                dtinfo.beneficiarios.Merge(dt.Tables[15]);
                            }


                            grdCertificadosVotacion.DataSource = dtinfo.certificados;
                            grdCertificadosVotacion.DataBind();

                            grdCelulares.DataSource = dtinfo.celulares;
                            grdCelulares.DataBind();

                            grdCargasFamiliares.DataSource = dtinfo.cargasfamiliares;
                            grdCargasFamiliares.DataBind();

                            grdBeneficiarios.DataSource = dtinfo.beneficiarios;
                            grdBeneficiarios.DataBind();

                            grdDireccion.DataSource = dtinfo.direccionsocio;
                            grdDireccion.DataBind();

                            grdTrabajoPrin.DataSource = dtinfo.trabajoprin;
                            grdTrabajoPrin.DataBind();

                            grdTrabajoSec.DataSource = dtinfo.trabajosec;
                            grdTrabajoSec.DataBind();

                            grdRefBancarias.DataSource = dtinfo.refbancarias;
                            grdRefBancarias.DataBind();

                            grdRefPersonales.DataSource = dtinfo.refpersonales;
                            grdRefPersonales.DataBind();

                            grdRefComerciales.DataSource = dtinfo.refcomerciales;
                            grdRefComerciales.DataBind();

                            grdRefRedRelacion.DataSource = dtinfo.refredrelacion;
                            grdRefRedRelacion.DataBind();

                            grdDireccionConyu.DataSource = dtinfo.direccionconyu;
                            grdDireccionConyu.DataBind();

                            grdVinculados.DataSource = dtinfo.vinculados;
                            grdVinculados.DataBind();


                            ViewState.Add("infosocio", dtinfo);

                            if (dt.Tables[12].Rows.Count > 0)
                            {
                                cmbTipoIDConyugue.SelectedValue = dt.Tables[12].Rows[0]["codigo_identificacion"].ToString();
                                txtNumeroIdConyuge.Text = dt.Tables[12].Rows[0]["codigo_numero_id"].ToString();
                                txtNombresConyuge.Text = dt.Tables[12].Rows[0]["mcli_nombres"].ToString();
                                txtApellidosConyuge.Text = dt.Tables[12].Rows[0]["mcli_apellidos"].ToString();
                                optSexoConyuge.SelectedValue = dt.Tables[12].Rows[0]["mcli_sexo"].ToString();
                                txtFechaNacimientoConyu.Text = dt.Tables[12].Rows[0]["mcli_fecnaci"].ToString();
                                txtCodigoLugarNaciConyu.Text = dt.Tables[12].Rows[0]["mcli_lugnaci"].ToString();
                                txtNombreLugarConyu.Text = dt.Tables[12].Rows[0]["NOMBRE_LUGNACI"].ToString();

                                try
                                {
                                    cmbProfesionConyuge.SelectedValue = dt.Tables[12].Rows[0]["codigo_profesion"].ToString();
                                    cmbProfesionConyuge_SelectedIndexChanged(null, null);
                                }
                                catch
                                { }

                                try
                                {
                                    txtCodigoSectorConyu.Text = dt.Tables[12].Rows[0]["codigo_sector_activ_eco"].ToString();
                                    recuperaSector3();


                                }
                                catch { }
                                try
                                {
                                    cmbSubSectorConyu.SelectedValue = dt.Tables[12].Rows[0]["codigo_det_activ_eco"].ToString();
                                    cmbSubSectorConyu_SelectedIndexChanged(null, null);

                                }
                                catch { }
                                try
                                {
                                    cmbIndustriaConyuge.SelectedValue = dt.Tables[12].Rows[0]["codigo_ocupacion"].ToString();
                                    cmbIndustriaConyuge_SelectedIndexChanged(null, null);
                                }
                                catch { }
                                try
                                {
                                    cmbInstrccionConyuge.SelectedValue = dt.Tables[12].Rows[0]["codigo_instruccion"].ToString();
                                    cmbInstrccionConyuge_SelectedIndexChanged(null, null);
                                }
                                catch { }
                                txtIngresosConyuge.Text = dt.Tables[12].Rows[0]["ingresos_conyuge"].ToString();
                                txtLugarTrabajoConyuge.Text = dt.Tables[12].Rows[0]["lugtracon"].ToString();
                            }

                            DataSet dt2 = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_NEGOCIO(out sError);
                            ViewState["P_NEGOCIO"] = dt2;
                            SetInitialRow();
                            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
                            DataRow drCurrentRow = null;

                            for (int i = 0; i < dtFluFin.Tables[4].Rows.Count; i++)
                            {
                                drCurrentRow = dtCurrentTable.NewRow();
                                drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                                dtCurrentTable.Rows[i]["Actividad"] = dtFluFin.Tables[4].Rows[i]["codigo_negocio"].ToString();
                                dtCurrentTable.Rows[i]["Tamano"] = dtFluFin.Tables[4].Rows[i]["tamano_negocio"].ToString();
                                dtCurrentTable.Rows[i]["Tipo"] = dtFluFin.Tables[4].Rows[i]["tipo_negocio"].ToString();
                                dtCurrentTable.Rows[i]["Ventas"] = dtFluFin.Tables[4].Rows[i]["ingresos_ventas_contado"].ToString();
                                dtCurrentTable.Rows[i]["CtasXCobrar"] = dtFluFin.Tables[4].Rows[i]["recuperacion_ctas_cobrar"].ToString();
                                dtCurrentTable.Rows[i]["CompraCost"] = dtFluFin.Tables[4].Rows[i]["compras_costos_ventas"].ToString();
                                dtCurrentTable.Rows[i]["ManoObra"] = dtFluFin.Tables[4].Rows[i]["mano_obra_directa"].ToString();
                                dtCurrentTable.Rows[i]["GastosEmpresa"] = dtFluFin.Tables[4].Rows[i]["gastos_empresa"].ToString();
                                dtCurrentTable.Rows[i]["DeudaEmpresa"] = dtFluFin.Tables[4].Rows[i]["deuda_financieras_negocio"].ToString();
                                dtCurrentTable.Rows[i]["Actividad1"] = dtFluFin.Tables[4].Rows[i]["tipo_nivel"].ToString();
                                dtCurrentTable.Rows.Add(drCurrentRow);
                                txtTotalEndeudamiento.Text = dtFluFin.Tables[4].Rows[i]["monto_total_endeudamiento"].ToString();
                                txtCuotaMensual.Text = dtFluFin.Tables[4].Rows[i]["cuota_mensual"].ToString();
                                chkTieneNegocio.Checked = dtFluFin.Tables[4].Rows[i]["tiene_negocio"].ToString() == "S" ? true : false;
                                txtNombNego.Text = dtFluFin.Tables[4].Rows[i]["nombre_negocio"].ToString();
                                txtIngresosNego.Text = dtFluFin.Tables[4].Rows[i]["ingresos_negocio"].ToString();
                                txtCargoNego.Text = dtFluFin.Tables[4].Rows[i]["cargo_negocio"].ToString();
                                txtActNego.Text = dtFluFin.Tables[4].Rows[i]["actividad_negocio"].ToString();
                                txtFechaIng.Text = dtFluFin.Tables[4].Rows[i]["fecha_ingreso_negocio"].ToString();
                                txtDirNego.Text = dtFluFin.Tables[4].Rows[i]["direccion_negocio"].ToString();
                                txtTelfNego.Text = dtFluFin.Tables[4].Rows[i]["telefono_negocio"].ToString();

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

                            for (int i = 0; i < dtFluFin.Tables[2].Rows.Count; i++)
                            {
                                dtIngresos.Rows.Add(dtFluFin.Tables[2].Rows[i]["codigo"].ToString(), dtFluFin.Tables[2].Rows[i]["descripcion"].ToString(), dtFluFin.Tables[2].Rows[i]["valor_ingreso"].ToString(), dtFluFin.Tables[2].Rows[i]["observacion"].ToString());
                            }
                            for (int i = 0; i < dtFluFin.Tables[3].Rows.Count; i++)
                            {

                                dtEgresos.Rows.Add(dtFluFin.Tables[3].Rows[i]["codigo"].ToString(), dtFluFin.Tables[3].Rows[i]["descripcion"].ToString(), dtFluFin.Tables[3].Rows[i]["valor_egreso"].ToString(), dtFluFin.Tables[3].Rows[i]["observacion"].ToString());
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

                            for (int i = 0; i < dtFluFin.Tables[0].Rows.Count; i++)
                            {
                                dtActivos.Rows.Add(dtFluFin.Tables[0].Rows[i]["cue_codigo"].ToString(), dtFluFin.Tables[0].Rows[i]["descripcion"].ToString(), dtFluFin.Tables[0].Rows[i]["valor"].ToString(), dtFluFin.Tables[0].Rows[i]["observacion"].ToString());
                            }
                            for (int i = 0; i < dtFluFin.Tables[1].Rows.Count; i++)
                            {
                                dtPasivos.Rows.Add(dtFluFin.Tables[1].Rows[i]["cue_codigo"].ToString(), dtFluFin.Tables[1].Rows[i]["descripcion"].ToString(), dtFluFin.Tables[1].Rows[i]["valor"].ToString(), dtFluFin.Tables[1].Rows[i]["observacion"].ToString());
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

                        if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("2"))
                        {
                            txtTipoPersona.Text = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString();
                            cmbTipoPersona.SelectedValue = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString();

                            pnlJuridico.Visible = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("2") ? true : false;
                            pnlNatural.Visible = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("2") ? false : true;

                            pnlJuridicoD.Visible = true;
                            pnlNaturalD.Visible = false;
                            pnlNaturalD1.Visible = false;
                            pnlNaturalD2.Visible = false;

                            TabContainer2.Tabs[2].Visible = false;
                            TabContainer2.Tabs[7].Visible = false;
                            TabContainer2.Tabs[8].Visible = false;

                            txtRazonSocial.Text = dt.Tables[0].Rows[0]["mcli_razon_social"].ToString();

                            txtRepreEmail.Text = dt.Tables[0].Rows[0]["email"].ToString();

                            try
                            {
                                ddlAsesorSocioJuri.SelectedValue = dt.Tables[0].Rows[0]["codigo_oficial_credito"].ToString();
                                ddlAsesorSocioJuri_SelectedIndexChanged(null, null);
                            }
                            catch { }


                            txtSueldoProMenPJ.Text = dt.Tables[0].Rows[0]["sueldo_promedio_mensual"].ToString();


                            try
                            {
                                ddlOriIngreEcoPJ.SelectedValue = dt.Tables[0].Rows[0]["ORIGEN_INGRESO_ECON"].ToString();
                                txtCodOriIngreEcoPJ.Text = ddlOriIngreEcoPJ.SelectedValue;
                            }
                            catch
                            {

                            }

                            try
                            {
                                ddlCausalVinPJ.SelectedValue = dt.Tables[0].Rows[0]["CAUSAL_VINCULACION"].ToString();

                                txtCodCausalVinPJ.Text = ddlCausalVinPJ.SelectedValue;

                            }
                            catch
                            {
                                ddlCausalVinPJ.SelectedValue = "NV";
                            }

                            try
                            {
                                dtpFechaVinPJ.CalendarDate = Convert.ToDateTime(dt.Tables[0].Rows[0]["fecha_vinculacion"].ToString());
                            }
                            catch (Exception) { }

                            try
                            {
                                txtFechaConst.CalendarDate = Convert.ToDateTime(dt.Tables[0].Rows[0]["fecha_constitucion"].ToString());
                            }
                            catch
                            { }

                            try
                            {
                                dpFechaDesvinPerJuri.CalendarDate = Convert.ToDateTime(dt.Tables[0].Rows[0]["FECHA_DESVINCULACION"].ToString());
                            }
                            catch (Exception ex)
                            { }
                            cmbTipoPersona.SelectedValue = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString();
                            txtRepreNom1.Text = dt.Tables[0].Rows[0]["mcli_nombre_repres1"].ToString();
                            txtRepreApe1.Text = dt.Tables[0].Rows[0]["mcli_apellido_repres1"].ToString();
                            txtRepreNom2.Text = dt.Tables[0].Rows[0]["mcli_nombre_repres2"].ToString();
                            txtRepreApe2.Text = dt.Tables[0].Rows[0]["mcli_apellido_repres2"].ToString();
                            ddlInsFinancieraPerJuri.SelectedValue = dt.Tables[0].Rows[0]["es_financiera"].ToString();

                            ddlGeneroRepres1.SelectedValue = dt.Tables[0].Rows[0]["GENERO_REPRES1"].ToString();
                            ddlGeneroRepres2.SelectedValue = dt.Tables[0].Rows[0]["GENERO_REPRES2"].ToString();

                            try
                            {
                                ddlTipoIDRepre1.SelectedValue = dt.Tables[0].Rows[0]["SING_IDENF_REP1"].ToString();
                                ddlTipoIDRepre1_SelectedIndexChanged(null, null);
                            }
                            catch (Exception ex)
                            {
                                OKMessageBox1.ShowMessage("Actualizar la Identificación del Representante 1");
                            }

                            try
                            {
                                ddlTipoIDRepre2.SelectedValue = dt.Tables[0].Rows[0]["SING_IDENF_REP2"].ToString();
                                ddlTipoIDRepre2_SelectedIndexChanged(null, null);
                            }
                            catch (Exception ex)
                            {
                                OKMessageBox1.ShowMessage("Actualizar la Identificación del Representante 2");
                            }

                            txtCedulaRepEmp1.Text = dt.Tables[0].Rows[0]["SING_CEDULA_REP1"].ToString();
                            txtCedulaRepEmp2.Text = dt.Tables[0].Rows[0]["SING_CEDULA_REP2"].ToString();

                            dtInfoSocio dtinfo = new dtInfoSocio();

                            if (dt.Tables[3].Rows.Count != 0)
                            {
                                dtinfo.celulares.Merge(dt.Tables[3]);
                            }

                            if (dt.Tables[5].Rows.Count != 0)
                            {
                                dtinfo.direccionsocio.Merge(dt.Tables[5]);
                            }

                            if (dt.Tables[8].Rows.Count != 0)
                            {
                                dtinfo.refredrelacion.Merge(dt.Tables[8]);
                            }
                            if (dt.Tables[9].Rows.Count != 0)
                            {
                                dtinfo.refbancarias.Merge(dt.Tables[9]);
                            }
                            if (dt.Tables[10].Rows.Count != 0)
                            {
                                dtinfo.refpersonales.Merge(dt.Tables[10]);
                            }
                            if (dt.Tables[11].Rows.Count != 0)
                            {
                                dtinfo.refcomerciales.Merge(dt.Tables[11]);
                            }
                            if (dt.Tables[14].Rows.Count != 0)
                            {
                                dtinfo.vinculados.Merge(dt.Tables[14]);
                            }


                            grdCelulares.DataSource = dtinfo.celulares;
                            grdCelulares.DataBind();

                            grdDireccion.DataSource = dtinfo.direccionsocio;
                            grdDireccion.DataBind();

                            grdRefBancarias.DataSource = dtinfo.refbancarias;
                            grdRefBancarias.DataBind();

                            grdRefPersonales.DataSource = dtinfo.refpersonales;
                            grdRefPersonales.DataBind();

                            grdRefComerciales.DataSource = dtinfo.refcomerciales;
                            grdRefComerciales.DataBind();

                            grdRefRedRelacion.DataSource = dtinfo.refredrelacion;
                            grdRefRedRelacion.DataBind();

                            grdDireccionConyu.DataSource = dtinfo.direccionconyu;
                            grdDireccionConyu.DataBind();

                            grdVinculados.DataSource = dtinfo.vinculados;
                            grdVinculados.DataBind();


                            ViewState.Add("infosocio", dtinfo);

                            DataSet dt2 = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_NEGOCIO(out sError);
                            ViewState["P_NEGOCIO"] = dt2;
                            SetInitialRow();
                            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
                            DataRow drCurrentRow = null;

                            for (int i = 0; i < dtFluFin.Tables[4].Rows.Count; i++)
                            {
                                drCurrentRow = dtCurrentTable.NewRow();
                                drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                                dtCurrentTable.Rows[i]["Actividad"] = dtFluFin.Tables[4].Rows[i]["codigo_negocio"].ToString();
                                dtCurrentTable.Rows[i]["Tamano"] = dtFluFin.Tables[4].Rows[i]["tamano_negocio"].ToString();
                                dtCurrentTable.Rows[i]["Tipo"] = dtFluFin.Tables[4].Rows[i]["tipo_negocio"].ToString();
                                dtCurrentTable.Rows[i]["Ventas"] = dtFluFin.Tables[4].Rows[i]["ingresos_ventas_contado"].ToString();
                                dtCurrentTable.Rows[i]["CtasXCobrar"] = dtFluFin.Tables[4].Rows[i]["recuperacion_ctas_cobrar"].ToString();
                                dtCurrentTable.Rows[i]["CompraCost"] = dtFluFin.Tables[4].Rows[i]["compras_costos_ventas"].ToString();
                                dtCurrentTable.Rows[i]["ManoObra"] = dtFluFin.Tables[4].Rows[i]["mano_obra_directa"].ToString();
                                dtCurrentTable.Rows[i]["GastosEmpresa"] = dtFluFin.Tables[4].Rows[i]["gastos_empresa"].ToString();
                                dtCurrentTable.Rows[i]["DeudaEmpresa"] = dtFluFin.Tables[4].Rows[i]["deuda_financieras_negocio"].ToString();
                                dtCurrentTable.Rows[i]["Actividad1"] = dtFluFin.Tables[4].Rows[i]["tipo_nivel"].ToString();
                                dtCurrentTable.Rows.Add(drCurrentRow);
                                txtTotalEndeudamiento.Text = dtFluFin.Tables[4].Rows[i]["monto_total_endeudamiento"].ToString();
                                txtCuotaMensual.Text = dtFluFin.Tables[4].Rows[i]["cuota_mensual"].ToString();
                                chkTieneNegocio.Checked = dtFluFin.Tables[4].Rows[i]["tiene_negocio"].ToString() == "S" ? true : false;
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

                            for (int i = 0; i < dtFluFin.Tables[2].Rows.Count; i++)
                            {
                                dtIngresos.Rows.Add(dtFluFin.Tables[2].Rows[i]["codigo"].ToString(), dtFluFin.Tables[2].Rows[i]["descripcion"].ToString(), dtFluFin.Tables[2].Rows[i]["valor_ingreso"].ToString(), dtFluFin.Tables[2].Rows[i]["observacion"].ToString());
                            }
                            for (int i = 0; i < dtFluFin.Tables[3].Rows.Count; i++)
                            {

                                dtEgresos.Rows.Add(dtFluFin.Tables[3].Rows[i]["codigo"].ToString(), dtFluFin.Tables[3].Rows[i]["descripcion"].ToString(), dtFluFin.Tables[3].Rows[i]["valor_egreso"].ToString(), dtFluFin.Tables[3].Rows[i]["observacion"].ToString());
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

                            for (int i = 0; i < dtFluFin.Tables[0].Rows.Count; i++)
                            {
                                dtActivos.Rows.Add(dtFluFin.Tables[0].Rows[i]["cue_codigo"].ToString(), dtFluFin.Tables[0].Rows[i]["descripcion"].ToString(), dtFluFin.Tables[0].Rows[i]["valor"].ToString(), dtFluFin.Tables[0].Rows[i]["observacion"].ToString());
                            }
                            for (int i = 0; i < dtFluFin.Tables[1].Rows.Count; i++)
                            {
                                dtPasivos.Rows.Add(dtFluFin.Tables[1].Rows[i]["cue_codigo"].ToString(), dtFluFin.Tables[1].Rows[i]["descripcion"].ToString(), dtFluFin.Tables[1].Rows[i]["valor"].ToString(), dtFluFin.Tables[1].Rows[i]["observacion"].ToString());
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

                    }
                    else
                    {

                    }

                    if (Mensaje.Length != 0)
                        OKMessageBox1.ShowMessage(Mensaje, "MENSAJERIA");
                }
                else
                {
                    OKMessageBox1.ShowMessage("ERROR : CARGAR DATOS : " + sError);
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar el Codigo de Socio...");
            }

            DataSet dt1 = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_NEGOCIO(out sError);
            if (sError.Length == 0)
            {
                ViewState["P_NEGOCIO"] = dt1;
                SetInitialRow();
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR NEGOCIO");
            }

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Exception : CARGAR DATOS SOCIO " + ex);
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
            if (dtCtas.Tables["dtActivos"].Rows[i]["valor"].ToString().Length != 0)
                dSuma += Convert.ToDecimal(dtCtas.Tables["dtActivos"].Rows[i]["valor"].ToString());

        lblTotalActivos.Text = dSuma.ToString();
        dSuma = 0;
        for (int i = 0; i < dtCtas.Tables["dtPasivos"].Rows.Count; i++)
            if (dtCtas.Tables["dtPasivos"].Rows[i]["valor"].ToString().Length != 0)
                dSuma += Convert.ToDecimal(dtCtas.Tables["dtPasivos"].Rows[i]["valor"].ToString());

        lblTotalPasivos.Text = dSuma.ToString();

        lblTotalPatrimonio.Text = (Convert.ToDecimal(lblTotalActivos.Text) - Convert.ToDecimal(lblTotalPasivos.Text)).ToString();
    }

    protected void cmbSubSectorConyu_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoSubSectorConyu.Text = cmbSubSectorConyu.SelectedValue;
        DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_INDUSTRIA(txtCodigoSectorConyu.Text, txtCodigoSubSectorConyu.Text, out sError);//cmbTrabPrinSector.SelectedValue.ToString(), cmbTrabPrinSubSector.SelectedValue.ToString()
        cmbIndustriaConyuge.DataValueField = "codigo";
        cmbIndustriaConyuge.DataTextField = "descripcion";
        cmbIndustriaConyuge.DataSource = dt.Tables[0];
        cmbIndustriaConyuge.DataBind();
        cmbIndustriaConyuge_SelectedIndexChanged(null, null);
    }

    protected void cmbIndustriaConyuge_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoIndustriaConyuge.Text = cmbIndustriaConyuge.SelectedValue.ToString();
    }

    protected void cmbProfesion_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoProfecion.Text = cmbProfesion.SelectedValue;
    }

    protected void cmbProfesionConyuge_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoProfecionConyuge.Text = cmbProfesionConyuge.SelectedValue;
    }

    protected void cmbInstruccion_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoInstrucion.Text = cmbInstruccion.SelectedValue;
    }

    protected void cmbInstrccionConyuge_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoNivelInstrucionConyuge.Text = cmbInstrccionConyuge.SelectedValue;
    }

    protected void cmbAsesor_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoAsesor.Text = cmbAsesor.SelectedValue.ToString();
    }

    protected void cmbTipoId_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoId.Text = cmbTipoId.SelectedValue.ToString();
    }

    protected void cmbTipoPersona_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoPersona.Text = cmbTipoPersona.SelectedValue.ToString();
        pnlNatural.Visible = cmbTipoPersona.SelectedValue.ToString().Equals("1") ? true : false;
        pnlJuridico.Visible = cmbTipoPersona.SelectedValue.ToString().Equals("1") ? false : true;
        pnlNaturalD.Visible = cmbTipoPersona.SelectedValue.ToString().Equals("1") ? true : false;
        pnlNaturalD1.Visible = cmbTipoPersona.SelectedValue.ToString().Equals("1") ? true : false;
        pnlNaturalD2.Visible = cmbTipoPersona.SelectedValue.ToString().Equals("1") ? true : false;
        pnlJuridicoD.Visible = cmbTipoPersona.SelectedValue.ToString().Equals("1") ? false : true;
        TabContainer2.Tabs[2].Visible = cmbTipoPersona.SelectedValue.ToString().Equals("2") ? false : true;
        TabContainer2.Tabs[3].Visible = cmbTipoPersona.SelectedValue.ToString().Equals("2") ? false : true;
        TabContainer2.Tabs[4].Visible = cmbTipoPersona.SelectedValue.ToString().Equals("2") ? false : true;
        TabContainer2.Tabs[5].Visible = cmbTipoPersona.SelectedValue.ToString().Equals("2") ? false : true;
        TabContainer2.Tabs[6].Visible = cmbTipoPersona.SelectedValue.ToString().Equals("2") ? false : true;
        TabContainer2.Tabs[7].Visible = cmbTipoPersona.SelectedValue.ToString().Equals("2") ? false : true;
        TabContainer2.Tabs[8].Visible = cmbTipoPersona.SelectedValue.ToString().Equals("2") ? false : true;
        TabContainer2.Tabs[9].Visible = cmbTipoPersona.SelectedValue.ToString().Equals("2") ? false : true;
    }

    protected void ddlAsesorSocioJuri_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodAsesorSJ.Text = ddlAsesorSocioJuri.SelectedValue;
    }

    protected void ddlOriIngreEcoPJ_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodOriIngreEcoPJ.Text = ddlOriIngreEcoPJ.SelectedValue;
    }

    protected void ddlCausalVinPJ_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodCausalVinPJ.Text = ddlCausalVinPJ.SelectedValue;
    }

    protected void ddlOriIngEco_TextChanged(object sender, EventArgs e)
    {
        txtOriIngEcono.Text = ddlOriIngEco.SelectedValue;
    }

    protected void ddlCauVin_TextChanged(object sender, EventArgs e)
    {
        txtCauVin.Text = ddlCauVin.SelectedValue;
    }

    protected void ddlTipRelaCoop_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodTipRelaCoop.Text = ddlTipRelaCoop.SelectedValue;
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

    protected void cmdExpPolitica_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cmdExpPolitica.SelectedValue.Equals("0"))
        {
            txtCargoPolitico.Visible = false;
            txtVinculoPolitico.Visible = false;
            txtNombPersonaPol.Visible = false;
            txtVinculoPersona.Visible = false;
        }
        else
        {
            if (cmdExpPolitica.SelectedValue.Equals("S"))
            {
                txtCargoPolitico.Visible = true;
                txtVinculoPolitico.Visible = true;
                txtNombPersonaPol.Visible = true;
                txtVinculoPersona.Visible = true;
            }
            else
            {
                txtCargoPolitico.Visible = false;
                txtVinculoPolitico.Visible = false;
                txtNombPersonaPol.Visible = false;
                txtVinculoPersona.Visible = false;
            }
        }
    }

    protected void txtCodigoSocio_TextChanged(object sender, EventArgs e)
    {
        if (txtCodigoSocio.Text.Length != 0)
        {
            Session["dtCtas"] = null;
            Session["dtCtasEI"] = null;
            Buttoni_Click(null, null);
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar el Codigo de Socio...", "ATENCIÓN");
        }
    }

    protected void chkTieSegu_CheckedChanged(object sender, EventArgs e)
    {
        if (chkTieSegu.Checked == true)
        {
            PanelBeneficiarios.Visible = true;
        }
        else
        {
            PanelBeneficiarios.Visible = false;
        }
    }

    protected void chkRelaExt_CheckedChanged(object sender, EventArgs e)
    {
        if (chkRelaExt.Checked == true)
        {
            panelRelaExt.Visible = true;
        }
        else
        {
            txtRecibire.Text = "";
            txtEnviare.Text = "";

            panelRelaExt.Visible = false;
        }

    }

    protected void ddlTipoIDRepre1_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoIDRep1.Text = ddlTipoIDRepre1.SelectedValue;
    }

    protected void ddlTipoIDRepre2_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoIDRepre2.Text = ddlTipoIDRepre2.SelectedValue;
    }

    protected void TabContainer2_ActiveTabChanged(object sender, EventArgs e)
    {

    }

    protected void btnDocumentos_Click(object sender, EventArgs e)
    {
        if (txtCodigoSocio.Text.Length != 0)
        {
            IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + txtCodigoSocio.Text + "&NUMERO_OPERACION=" + txtCodigoSocio.Text;
            ModalPopupExtender_DOCUFIN.Show();
        }
        else
        {
            OKMessageBox1.ShowMessage("No se puede cargar la documentación porque no existe el código del socio.");
        }
    }
}