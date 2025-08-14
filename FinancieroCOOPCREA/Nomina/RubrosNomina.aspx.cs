using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using CapaDeDatosNomina;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatos;
using System.Data;
using CapaDatosObjetos;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sPVError, sMensaje;
    //string Sysdate = System.DateTime.Now.ToString("dd/MM/yyyy");
    protected void Page_Load(object sender, EventArgs e)
    {
        ScriptResourceDefinition myScriptResDef = new ScriptResourceDefinition();
        myScriptResDef.Path = "~/jquery/jquery-1.8.2.js";
        myScriptResDef.DebugPath = "~/jquery/jquery-1.8.2.js";
        myScriptResDef.CdnPath = "http://ajax.microsoft.com/ajax/jQuery/jquery-1.8.2.min.js";
        myScriptResDef.CdnDebugPath = "http://ajax.microsoft.com/ajax/jQuery/jquery-1.8.2.js";
        ScriptManager.ScriptResourceMapping.AddDefinition("jquery", null, myScriptResDef);

        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);

        if (Session["usuarios"] == null) { Response.Redirect("~/Default.aspx"); }

        if (!IsPostBack)
        {
            txtCodRubro.Focus();
            grdBusqueda.DataSource = null;
            grdBusqueda.DataBind();
            grdFormulas.DataSource = null;
            grdFormulas.DataBind();
            grdCondiciones.DataSource = null;
            grdCondiciones.DataBind();

            SEC_RUBRO();
            LST_RUBROS("");
            dsNominas.dtNominaFormulasDataTable dtFormulas = new dsNominas.dtNominaFormulasDataTable();

            ViewState.Add("formulas", dtFormulas);
            grdFormulas.DataSource = dtFormulas;
            grdFormulas.DataBind();

            lblNewMod.Text = "NEW";

            dsNominas.dtNominaCondicionesDataTable dtCondiciones = new dsNominas.dtNominaCondicionesDataTable();

            ViewState.Add("condiciones", dtCondiciones);
            grdCondiciones.DataSource = dtCondiciones;
            grdCondiciones.DataBind();

            lblNewCond.Text = "NEW";
        }

        //ClientScript.RegisterStartupScript(this.GetType(), "myScript", "mostrarInputFileModificado(1);", true);
    }

    void SEC_RUBRO()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        string rubro = "";
        try
        {
            DataSet ds = (new clsNomina(objGen)).SCL_RUBRO(objUse.SCodigoEmp, out rubro, out sPVError, out sError);
            if (sError.Trim().Length == 0) { txtCodRubro.Text = rubro; }                
            else { OKMessageBox1.ShowMessage("Error AutoGen Codigo Rubro: " + sError); }                
        }
        catch (Exception e) { OKMessageBox1.ShowMessage(e + " Error: SEC_RUBRO()!"); }
    }

    void LST_RUBROS(string Accion)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet ds = (new clsNomina(objGen)).P_LST_RUBROS("1", objUse.SCodigoEmp, Accion, out sError);
            grdBusqueda.DataSource = ds.Tables[0];
            grdBusqueda.DataBind();
        }
        catch (Exception ex) { OKMessageBox1.ShowMessage(ex + " Error: LST_RUBROS()!"); }
    }

    void eliminarRubro()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            bool b = (new clsNomina(objGen)).mant_rubros("ELIMINAR", txtCodRubro.Text, txtDescripcion.Text, txtAbreviado.Text, ddlTipo.SelectedValue, chkConsideraIESS.Checked ? "1" : "0",
                chkIngresaValor.Checked ? "1" : "0", chkFormula.Checked ? "1" : "0", txtCtaCtbl.Text, rdCredito.Checked ? "C" : "D", txtPresupuesto.Text,
                chkImpRenta.Checked ? "1" : "0", objUse.SCodigoEmp, out sMensaje, out sPVError, out sError);

            if (b && sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensaje);
                    ibGuardar.Enabled = false;
                    ibEliminar.Enabled = false;
                }
                else { OKMessageBox1.ShowMessage("ERROR: ELIMINAR RUBRO! " + sPVError); }
            }
            else { OKMessageBox1.ShowMessage("ERROR: ELIMINAR RUBRO! " + sError); }
        }
        catch (Exception ex) { OKMessageBox1.ShowMessage(ex + " ERROR: eliminarRubro()"); }
    }

    void eliminarFormulasCondiciones()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            bool b = (new clsNomina(objGen)).mant_formulas_rubros("1", txtCodRubro.Text, "1", "", "", "", "", "", objUse.SCodigoEmp, out sMensaje, out sPVError, out sError);

            if (b && sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    try
                    {

                        bool b1 = (new clsNomina(objGen)).mant_condiciones_rubros("1", txtCodRubro.Text, "1", "", "", "", "", "", "", "", "", objUse.SCodigoEmp, out sMensaje, out sPVError, out sError);

                        if (b && sError.Trim().Length == 0)
                        {
                            if (sPVError.Trim().Length == 0) { eliminarRubro(); }
                            else { OKMessageBox1.ShowMessage("ERROR: ELIMINAR CONDICIONES RUBRO! " + sPVError); }
                        }
                        else { OKMessageBox1.ShowMessage("ERROR: ELIMINAR CONDICIONES RUBRO! " + sError); }
                    }
                    catch (Exception e) { OKMessageBox1.ShowMessage(e + " ERROR: ELIMINAR CONDICIONES RUBRO"); }
                }
                else { OKMessageBox1.ShowMessage("ERROR: ELIMINAR FORMULAS RUBRO! " + sPVError); }
            }
            else { OKMessageBox1.ShowMessage("ERROR: ELIMINAR FORMULAS RUBRO! " + sError); }
        }
        catch (Exception ex) { OKMessageBox1.ShowMessage(ex + " ERROR: eliminarFormulasCondiciones()!"); }
    }

    void CrearModificarRubro()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            if (!chkFormula.Checked)
            {
                bool formula = (new clsNomina(objGen)).mant_formulas_rubros("1", txtCodRubro.Text, "1", "", "", "", "", "", objUse.SCodigoEmp,
                    out sMensaje, out sPVError, out sError);
                if (!formula || sError.Trim().Length != 0) { OKMessageBox1.ShowMessage("Error: " + sError); }                
                else
                {
                    if (sPVError.Trim().Length != 0) { OKMessageBox1.ShowMessage("Error: " + sPVError); }
                }

                bool condicion = (new clsNomina(objGen)).mant_condiciones_rubros("1", txtCodRubro.Text, "1", "", "", "", "", "", "", "", "", objUse.SCodigoEmp,
                    out sMensaje, out sPVError, out sError);

                if (!condicion || sError.Trim().Length != 0) { OKMessageBox1.ShowMessage("Error: " + sError); }
                else
                {
                    if (sPVError.Trim().Length != 0) { OKMessageBox1.ShowMessage("Error: " + sPVError); }
                }
            }
            bool b = (new clsNomina(objGen)).mant_rubros("GRABAR", txtCodRubro.Text, txtDescripcion.Text, txtAbreviado.Text, ddlTipo.SelectedValue, chkConsideraIESS.Checked ? "1" : "0",
                chkIngresaValor.Checked ? "1" : "0", chkFormula.Checked ? "1" : "0", txtCtaCtbl.Text, rdCredito.Checked ? "C" : "D", txtPresupuesto.Text,
                chkImpRenta.Checked ? "1" : "0", objUse.SCodigoEmp, out sMensaje, out sPVError, out sError);

            if (b && sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensaje);
                    ibGuardar.Enabled = false;
                    ibEliminar.Enabled = false;
                }
                else { OKMessageBox1.ShowMessage("ERROR: CREAR/MODIFICAR RUBRO! " + sPVError); }
            }
            else { OKMessageBox1.ShowMessage("ERROR: CREAR/MODIFICAR RUBRO! " + sError); }
        }
        catch (Exception ex) { OKMessageBox1.ShowMessage(ex + " ERROR: CrearModificarRubro()!"); }
    }

    void AgregarFormulasCondiciones()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            bool b;
            bool r = (new clsNomina(objGen)).mant_formulas_rubros("1", txtCodRubro.Text, "1", "", "", "", "", "", objUse.SCodigoEmp,
                out sMensaje, out sPVError, out sError);
            if (r && sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    DataTable dtFormulas = (DataTable)ViewState["formulas"];

                    for (int i = 0; i < dtFormulas.Rows.Count; i++)
                    {
                        b = (new clsNomina(objGen)).mant_formulas_rubros("2", txtCodRubro.Text, dtFormulas.Rows[i]["FORM_ORDEN"].ToString(), dtFormulas.Rows[i]["FORM_OPERADOR1"].ToString(),
                            dtFormulas.Rows[i]["FORM_TIPO_DATO"].ToString(), dtFormulas.Rows[i]["FORM_NOMBRE_DATO"].ToString(), dtFormulas.Rows[i]["FORM_NOMBRE_CAMPO"].ToString(), dtFormulas.Rows[i]["FORM_OPERADOR2"].ToString(),
                            objUse.SCodigoEmp, out sMensaje, out sPVError, out sError);
                        if ((!b && sError.Trim().Length != 0) || sPVError.Trim().Length != 0)
                        {
                            i = dtFormulas.Rows.Count;
                            OKMessageBox1.ShowMessage("ERROR: AGREGAR FORMULAS " + sPVError);
                        }
                    }

                    try
                    {
                        bool bo;
                        bool s = (new clsNomina(objGen)).mant_condiciones_rubros("1", txtCodRubro.Text, "1", "", "", "", "", "", "", "",
                            "", objUse.SCodigoEmp, out sMensaje, out sPVError, out sError);
                        if (s && sError.Trim().Length == 0)
                        {
                            if (sPVError.Trim().Length == 0)
                            {
                                DataTable dtCondiciones = (DataTable)ViewState["condiciones"];
                                for (int i = 0; i < dtCondiciones.Rows.Count; i++)
                                {
                                    bo = (new clsNomina(objGen)).mant_condiciones_rubros("2", txtCodRubro.Text, dtCondiciones.Rows[i]["COND_ORDEN"].ToString(),
                                        dtCondiciones.Rows[i]["COND_OPERADOR1"].ToString(), dtCondiciones.Rows[i]["COND_TIPO_DATO1"].ToString(), dtCondiciones.Rows[i]["COND_NOMBRE_DATO1"].ToString(),
                                        dtCondiciones.Rows[i]["COND_NOMBRE_CAMPO1"].ToString(), dtCondiciones.Rows[i]["COND_OPERADOR2"].ToString(),
                                        dtCondiciones.Rows[i]["COND_TIPO_DATO2"].ToString(), dtCondiciones.Rows[i]["COND_NOMBRE_DATO2"].ToString(), dtCondiciones.Rows[i]["COND_NOMBRE_CAMPO2"].ToString(),
                                        objUse.SCodigoEmp, out sMensaje, out sPVError, out sError);

                                    if ((!bo && sError.Trim().Length != 0) || sPVError.Trim().Length != 0)
                                    {
                                        i = dtCondiciones.Rows.Count;
                                        OKMessageBox1.ShowMessage("ERROR: AGREGAR CONDICIONES " + sPVError);
                                    }
                                }
                            }
                            else { OKMessageBox1.ShowMessage("ERROR: ELIMINAR/AGREGAR CONDICIONES " + sPVError); }
                        }
                        else { OKMessageBox1.ShowMessage("ERROR: ELIMINAR/AGREGAR CONDICIONES " + sError); }
                    }
                    catch (Exception ex) { OKMessageBox1.ShowMessage(ex + " ERROR: AGREGAR CONDICIONES RUBRO"); }

                    CrearModificarRubro();
                }
                else { OKMessageBox1.ShowMessage("ERROR: ELIMINAR/AGREGAR FORMULAS " + sPVError); }
            }
            else { OKMessageBox1.ShowMessage("ERROR: ELIMINAR/AGREGAR FORMULAS " + sError); }
        }
        catch (Exception ex) { OKMessageBox1.ShowMessage(ex + " ERROR: AgregarFormulasCondiciones()!"); }
    }

    void limpiarCabeceraCondicion()
    {
        lblNewCond.Text = "NEW";

        txtOrdenCondicion.Text = "";
        txtOperadorInicialCondicion.Text = "";
        txtOperadorFinalCondicion.Text = "";
        ddlTipoDato1Condiciones.SelectedValue = "V";
        ddlTipoDato2Condiciones.SelectedValue = "V";
        txtNombreDato1Condiciones.Text = "";
        txtNombreDato2Condiciones.Text = "";
        txtNombreCampo1Condiciones.Text = "";
        txtNombreCampo2Condiciones.Text = "";

        DataTable dtCondiciones = (DataTable)ViewState["condiciones"];
        grdCondiciones.DataSource = dtCondiciones;
        grdCondiciones.DataBind();
    }

    void limpiarCabeceraFormula()
    {
        lblNewMod.Text = "NEW";
        //cargarFormulas(txtCodRubro.Text);                
        txtOrdenFormula.Text = "";
        ddlTipoDato.SelectedValue = "V";
        txtNombreDato.Text = "";
        txtNombreCampo.Text = "";
        txtOperadorInicialFormula.Text = "";
        txtOperadorFinalFormula.Text = "";

        DataTable dtFormulas = (DataTable)ViewState["formulas"];
        grdFormulas.DataSource = dtFormulas;
        grdFormulas.DataBind();
    }

    void cargarFormulas(string codigo)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet ds = (new clsNomina(objGen)).P_LST_FORMULAS_RUBROS(codigo, objUse.SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                dsNominas.dtNominaFormulasDataTable dtFormulas = new dsNominas.dtNominaFormulasDataTable();

                dtFormulas.Merge(ds.Tables[0], true, MissingSchemaAction.Ignore);
                ViewState.Add("formulas", dtFormulas);

                grdFormulas.DataSource = dtFormulas;
                grdFormulas.DataBind();
            }
            else { OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR FORMULAS"); }
        }
        catch (Exception ex) { OKMessageBox1.ShowMessage(ex + " ERROR: cargarFormulas()!"); }
    }

    void cargarCondiciones(string codigo)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet ds = (new clsNomina(objGen)).P_LST_CONDICIONES_RUBROS(codigo, objUse.SCodigoEmp, out sError);

            if (sError.Length == 0)
            {
                dsNominas.dtNominaCondicionesDataTable dtCondiciones = new dsNominas.dtNominaCondicionesDataTable();

                dtCondiciones.Merge(ds.Tables[0], true, MissingSchemaAction.Ignore);
                ViewState.Add("condiciones", dtCondiciones);

                grdCondiciones.DataSource = dtCondiciones;
                grdCondiciones.DataBind();
            }
            else { OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR CONDICIONES"); }
        }
        catch (Exception ex) { OKMessageBox1.ShowMessage(ex + " ERROR: cargarCondiciones()!"); }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs e)
    {
        //AgregarFormulasCondiciones();
        LST_RUBROS("");
    }
    void omb_NO1ButtonPressed(object sender, EventArgs e) { Response.Redirect("RubrosNomina.aspx", true); }

    void omb_SI2ButtonPressed(object sender, EventArgs e)
    {
        eliminarFormulasCondiciones();
        LST_RUBROS("");
    }

    void omb_NO2ButtonPressed(object sender, EventArgs e) { Response.Redirect("RubrosNomina.aspx", true); }
    protected void ibNuevo_Click1(object sender, ImageClickEventArgs e) { Response.Redirect("RubrosNomina.aspx", true); }

    protected void ddlPeriodo_SelectedIndexChanged(object sender, EventArgs e) { }

    protected void ibGuardar_Click(object sender, ImageClickEventArgs e) { SINOMessageBox1.ShowMessage("Desea Guardar Los Cambios?"); }

    protected void ibEliminar_Click(object sender, ImageClickEventArgs e) { SINOMessageBox2.ShowMessage("Esta Seguro De Eliminar El Registro?"); }

    protected void chkFormula_CheckedChanged(object sender, EventArgs e)
    {
        if (chkFormula.Checked == true) { TabContainer1.Visible = true; }
        else { TabContainer1.Visible = false; }
    }

    protected void txtFiltro_TextChanged(object sender, EventArgs e) { }

    protected void grdBusqueda_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "seleccionar")
            {
                //limpiarCabeceraCondicion();
                //limpiarCabeceraFormula();

                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdBusqueda.Rows[index];

                for (int i = 0; i < grdBusqueda.Rows.Count; i++)
                    grdBusqueda.Rows[i].BackColor = System.Drawing.Color.White;

                row.BackColor = System.Drawing.Color.Aqua;

                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                string codigo = row.Cells[0].Text;

                DataSet ds = (new clsNomina(objGen)).P_LST_RUBROS(codigo, objUse.SCodigoEmp, "cod", out sError);
                txtCodRubro.Enabled = false;
                txtCodRubro.Text = ds.Tables[0].Rows[0]["RUB_CODIGO"].ToString();
                txtDescripcion.Text = ds.Tables[0].Rows[0]["RUB_DESCRIPCION"].ToString();
                txtAbreviado.Text = ds.Tables[0].Rows[0]["RUB_ABREVIADO"].ToString();
                ddlTipo.SelectedValue = ds.Tables[0].Rows[0]["RUB_TIPO"].ToString();

                if (ds.Tables[0].Rows[0]["RUB_IESS"].ToString() == "1") { chkConsideraIESS.Checked = true; }
                else { chkConsideraIESS.Checked = false; }

                if (ds.Tables[0].Rows[0]["RUB_IMPUESTO_RENTA"].ToString() == "1") { chkImpRenta.Checked = true; }
                else { chkImpRenta.Checked = false; }

                if (ds.Tables[0].Rows[0]["RUB_INGRESA_VALOR"].ToString() == "1") { chkIngresaValor.Checked = true; }
                else { chkIngresaValor.Checked = false; }

                if (ds.Tables[0].Rows[0]["RUB_TIENE_FORMULA"].ToString() == "1")
                {
                    chkFormula.Checked = true;
                    TabContainer1.Visible = true;
                    cargarFormulas(txtCodRubro.Text);
                    cargarCondiciones(txtCodRubro.Text);
                }
                else
                {
                    chkFormula.Checked = false;
                    TabContainer1.Visible = false;
                    cargarFormulas(txtCodRubro.Text);
                    cargarCondiciones(txtCodRubro.Text);
                }

                txtCtaCtbl.Text = ds.Tables[0].Rows[0]["RUB_CUENTA_CONTABLE"].ToString();
                if (ds.Tables[0].Rows[0]["RUB_DEBITO_CREDITO"].ToString() == "D")
                {
                    rdDebito.Checked = true;
                    rdCredito.Checked = false;
                }
                else
                {
                    rdDebito.Checked = false;
                    rdCredito.Checked = true;
                }

                txtPresupuesto.Text = ds.Tables[0].Rows[0]["RUB_CUENTA_PRESUPUESTO"].ToString();
            }
        }
        catch (Exception ex) { OKMessageBox1.ShowMessage("ERROR: " + ex); }
    }

    protected void grdFormulas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "seleccionar")
            {

                for (int i = 0; i < grdFormulas.Rows.Count; i++) { grdFormulas.Rows[i].BackColor = System.Drawing.Color.White; }

                lblNewMod.Text = "MODIFICA";

                int rowNum = int.Parse(e.CommandArgument.ToString());

                lblNumGrid.Text = rowNum.ToString();

                grdFormulas.Rows[rowNum].BackColor = System.Drawing.Color.Aqua;


                txtOrdenFormula.Text = ((Label)grdFormulas.Rows[rowNum].FindControl("lblOrdenGRD")).Text;
                ddlTipoDato.SelectedValue = ((Label)grdFormulas.Rows[rowNum].FindControl("lblTipodatoGRD")).Text;
                txtNombreDato.Text = ((Label)grdFormulas.Rows[rowNum].FindControl("lblRubValGRD")).Text;
                txtNombreCampo.Text = ((Label)grdFormulas.Rows[rowNum].FindControl("lblCampoCodGRD")).Text;
                txtOperadorInicialFormula.Text = ((Label)grdFormulas.Rows[rowNum].FindControl("lblOperadorIniGRD")).Text;
                txtOperadorFinalFormula.Text = ((Label)grdFormulas.Rows[rowNum].FindControl("lblOperadorFinalGRD")).Text;

            }

            if (e.CommandName == "eliminar")
            {
                try
                {
                    int rowNum = int.Parse(e.CommandArgument.ToString());

                    DataTable dtFormulas = (DataTable)ViewState["formulas"];
                    dtFormulas.Rows.RemoveAt(rowNum);
                    ViewState["formulas"] = dtFormulas;
                    grdFormulas.DataSource = dtFormulas;
                    grdFormulas.DataBind();

                    limpiarCabeceraFormula();
                }
                catch (Exception ex)
                {
                    OKMessageBox1.ShowMessage("" + ex, "Exception : ELIMINAR DATOS FORMULAS");
                    return;
                }

            }
        }
        catch (Exception ex) { OKMessageBox1.ShowMessage("Error: " + ex); }
    }

    protected void grdCondiciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "seleccionar")
            {
                for (int i = 0; i < grdCondiciones.Rows.Count; i++)
                    grdCondiciones.Rows[i].BackColor = System.Drawing.Color.White;

                lblNewCond.Text = "MODIFICA";

                int rowNum = int.Parse(e.CommandArgument.ToString());

                lblRowGrid.Text = rowNum.ToString();

                grdCondiciones.Rows[rowNum].BackColor = System.Drawing.Color.Aqua;

                txtOrdenCondicion.Text = ((Label)grdCondiciones.Rows[rowNum].FindControl("lblCondOrdenGRD")).Text;
                txtOperadorInicialCondicion.Text = ((Label)grdCondiciones.Rows[rowNum].FindControl("lblCondOperador1GRD")).Text;
                txtOperadorFinalCondicion.Text = ((Label)grdCondiciones.Rows[rowNum].FindControl("lblCondOperador2GRD")).Text;
                ddlTipoDato1Condiciones.SelectedValue = ((Label)grdCondiciones.Rows[rowNum].FindControl("lblCondTipoDato1GRD")).Text;
                ddlTipoDato2Condiciones.SelectedValue = ((Label)grdCondiciones.Rows[rowNum].FindControl("lblCondTipoDato2GRD")).Text;
                txtNombreDato1Condiciones.Text = ((Label)grdCondiciones.Rows[rowNum].FindControl("lblCondNombreDato1GRD")).Text;
                txtNombreDato2Condiciones.Text = ((Label)grdCondiciones.Rows[rowNum].FindControl("lblCondNombreDato2GRD")).Text;
                txtNombreCampo1Condiciones.Text = ((Label)grdCondiciones.Rows[rowNum].FindControl("lblCondNombreCampo1GRD")).Text;
                txtNombreCampo2Condiciones.Text = ((Label)grdCondiciones.Rows[rowNum].FindControl("lblCondNombreCampo2GRD")).Text;
            }

            if (e.CommandName == "eliminar")
            {
                try
                {
                    int rowNum = int.Parse(e.CommandArgument.ToString());

                    DataTable dtCondiciones = (DataTable)ViewState["condiciones"];
                    dtCondiciones.Rows.RemoveAt(rowNum);
                    ViewState["condiciones"] = dtCondiciones;
                    grdCondiciones.DataSource = dtCondiciones;
                    grdCondiciones.DataBind();

                    limpiarCabeceraFormula();
                }
                catch (Exception ex)
                {
                    OKMessageBox1.ShowMessage("" + ex, "Exception : ELIMINAR DATOS CONDICIONES");
                    return;
                }
            }
        }
        catch (Exception ex) { OKMessageBox1.ShowMessage("Error: " + ex); }
    }

    protected void ibAgregarFormula_Click(object sender, ImageClickEventArgs e)
    {
        if (txtOrdenFormula.Text != "" && txtNombreDato.Text != "" && txtNombreCampo.Text != ""
            && txtOperadorInicialFormula.Text != "" && txtOperadorFinalFormula.Text != "")
        {
            if (lblNewMod.Text == "NEW")
            {
                try
                {
                    bool existe = false;
                    DataTable dtFormulas = (DataTable)ViewState["formulas"];

                    for (int i = 0; i < dtFormulas.Rows.Count; i++)
                    {
                        if (txtOrdenFormula.Text.Equals(dtFormulas.Rows[i]["FORM_ORDEN"].ToString()))
                        {
                            existe = true;
                            OKMessageBox1.ShowMessage("La orden de formula : " + '"' + txtOrdenFormula.Text + '"' + " ya existe, por favor ingrese una nueva!");
                            i = dtFormulas.Rows.Count - 1;
                        }
                        else { existe = false; }
                    }

                    if (!existe)
                    {
                        dtFormulas.Rows.Add(txtCodRubro.Text,
                                        txtOrdenFormula.Text,
                                        txtOperadorInicialFormula.Text,
                                        ddlTipoDato.SelectedValue,
                                        txtNombreDato.Text,
                                        txtNombreCampo.Text,
                                        txtOperadorFinalFormula.Text);
                        ViewState["formulas"] = dtFormulas;
                        grdFormulas.DataSource = dtFormulas;
                        grdFormulas.DataBind();
                    }
                    else { limpiarCabeceraFormula(); }
                }
                catch (Exception ex) { OKMessageBox1.ShowMessage("" + ex, "Exception : NUEVO REGISTRO FORMULAS "); }
            }
            else
            {
                try
                {
                    int rowNum = Convert.ToInt32(lblNumGrid.Text);
                    DataTable dtFormulas = (DataTable)ViewState["formulas"];

                    dtFormulas.Rows[rowNum]["RUB_CODIGO"] = txtCodRubro.Text;
                    dtFormulas.Rows[rowNum]["FORM_ORDEN"] = txtOrdenFormula.Text;
                    dtFormulas.Rows[rowNum]["FORM_OPERADOR1"] = txtOperadorInicialFormula.Text;
                    dtFormulas.Rows[rowNum]["FORM_TIPO_DATO"] = ddlTipoDato.SelectedValue;
                    dtFormulas.Rows[rowNum]["FORM_NOMBRE_DATO"] = txtNombreDato.Text;
                    dtFormulas.Rows[rowNum]["FORM_NOMBRE_CAMPO"] = txtNombreCampo.Text;
                    dtFormulas.Rows[rowNum]["FORM_OPERADOR2"] = txtOperadorFinalFormula.Text;

                    ViewState["formulas"] = dtFormulas;
                    grdFormulas.DataSource = dtFormulas;
                    grdFormulas.DataBind();

                    limpiarCabeceraFormula();

                    //lblNewMod.Text = "NEW";
                }
                catch (Exception ex) { OKMessageBox1.ShowMessage("" + ex, "Exception : MODIFICA DATOS FORMULAS"); }
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Todos los campos son requeridos!");
            //limpiarCabeceraFormula();
        }
    }

    protected void ibNuevaFormula_Click(object sender, ImageClickEventArgs e) { limpiarCabeceraFormula(); }

    protected void ibAgregarCondicion_Click(object sender, ImageClickEventArgs e)
    {
        if (txtOrdenCondicion.Text != "" && txtOperadorInicialCondicion.Text != "" && txtOperadorFinalCondicion.Text != ""
            && txtNombreDato1Condiciones.Text != "" && txtNombreDato2Condiciones.Text != "" && txtNombreCampo1Condiciones.Text != ""
            && txtNombreCampo2Condiciones.Text != "")
        {
            if (lblNewCond.Text == "NEW")
            {
                try
                {
                    bool existe = false;
                    DataTable dtCondiciones = (DataTable)ViewState["condiciones"];

                    for (int i = 0; i < dtCondiciones.Rows.Count; i++)
                    {
                        if (txtOrdenCondicion.Text.Equals(dtCondiciones.Rows[i]["COND_ORDEN"].ToString()))
                        {
                            existe = true;
                            OKMessageBox1.ShowMessage("La orden de condicion : " + '"' + txtOrdenCondicion.Text + '"' + " ya existe, por favor ingrese una nueva!");
                            i = dtCondiciones.Rows.Count - 1;
                        }
                        else { existe = false; }
                    }

                    if (!existe)
                    {
                        dtCondiciones.Rows.Add(txtCodRubro.Text,
                                        txtOrdenCondicion.Text,
                                        txtOperadorInicialCondicion.Text,
                                        ddlTipoDato1Condiciones.SelectedValue,
                                        txtNombreDato1Condiciones.Text,
                                        txtNombreCampo1Condiciones.Text,
                                        txtOperadorFinalCondicion.Text,
                                        ddlTipoDato2Condiciones.SelectedValue,
                                        txtNombreDato2Condiciones.Text,
                                        txtNombreCampo2Condiciones.Text);
                        ViewState["condiciones"] = dtCondiciones;
                        grdCondiciones.DataSource = dtCondiciones;
                        grdCondiciones.DataBind();
                    }
                    else { limpiarCabeceraCondicion(); }
                }
                catch (Exception ex) { OKMessageBox1.ShowMessage("" + ex, "Exception : NUEVO REGISTRO CONDICIONES "); }
            }
            else
            {
                try
                {
                    int rowNum = Convert.ToInt32(lblRowGrid.Text);
                    DataTable dtCondiciones = (DataTable)ViewState["condiciones"];

                    dtCondiciones.Rows[rowNum]["RUB_CODIGO"] = txtCodRubro.Text;
                    dtCondiciones.Rows[rowNum]["COND_ORDEN"] = txtOrdenCondicion.Text;
                    dtCondiciones.Rows[rowNum]["COND_OPERADOR1"] = txtOperadorInicialCondicion.Text;
                    dtCondiciones.Rows[rowNum]["COND_TIPO_DATO1"] = ddlTipoDato1Condiciones.SelectedValue;
                    dtCondiciones.Rows[rowNum]["COND_NOMBRE_DATO1"] = txtNombreDato1Condiciones.Text;
                    dtCondiciones.Rows[rowNum]["COND_NOMBRE_CAMPO1"] = txtNombreCampo1Condiciones.Text;
                    dtCondiciones.Rows[rowNum]["COND_OPERADOR2"] = txtOperadorFinalCondicion.Text;
                    dtCondiciones.Rows[rowNum]["COND_TIPO_DATO2"] = ddlTipoDato2Condiciones.SelectedValue;
                    dtCondiciones.Rows[rowNum]["COND_NOMBRE_DATO2"] = txtNombreDato2Condiciones.Text;
                    dtCondiciones.Rows[rowNum]["COND_NOMBRE_CAMPO2"] = txtNombreCampo2Condiciones.Text;

                    ViewState["condiciones"] = dtCondiciones;
                    grdCondiciones.DataSource = dtCondiciones;
                    grdCondiciones.DataBind();

                    limpiarCabeceraCondicion();

                }
                catch (Exception ex) { OKMessageBox1.ShowMessage("" + ex, "Exception : MODIFICA DATOS CONDICIONES"); }
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Todos los campos son requeridos!");
            //limpiarCabeceraCondicion();
        }
    }

    protected void ibNuevaCondicion_Click(object sender, ImageClickEventArgs e) { limpiarCabeceraCondicion(); }
}