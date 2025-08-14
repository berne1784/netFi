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
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sPVError, sMensaje, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "NOM_RUBROS";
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

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            TabContainer1.ActiveTabIndex = 0;
            //GridViews
            #region
            grdBusqueda.DataSource = null;
            grdBusqueda.DataBind();
            grdFormulas.DataSource = null;
            grdFormulas.DataBind();
            grdCondiciones.DataSource = null;
            grdCondiciones.DataBind();
            #endregion
            //Fin GridViews

            //DataTables
            #region      
            Rubros.dtFormulasDataTable dtFormulas = new Rubros.dtFormulasDataTable();
            ViewState.Add("formulas", dtFormulas);
            grdFormulas.DataSource = dtFormulas;
            grdFormulas.DataBind();
            lblFormula.Text = "NEW";

            Rubros.dtCondicionesDataTable dtCondiciones = new Rubros.dtCondicionesDataTable();
            ViewState.Add("condiciones", dtCondiciones);
            grdCondiciones.DataSource = dtCondiciones;
            grdCondiciones.DataBind();
            lblCondicion.Text = "NEW";
            #endregion
            //Fin DataTables

            //Funciones
            #region
            SEC_RUBRO();
            LST_RUBROS("");
            #endregion
            //Fin funciones            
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
        catch (Exception ex) {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SECUENCIA RUBROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: SECUENCIA RUBROS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

            }
        }
    }

    void LST_RUBROS(string opcion)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet ds;
            if (opcion == "cod")
            {
                DataSet dt = (new clsNomina(objGen)).P_LST_RUBROS(txtCodRubro.Text, objUse.SCodigoEmp, opcion, out sError);
                txtCodRubro.Text = dt.Tables[0].Rows[0]["rub_codigo"].ToString();
                txtDescripcion.Text = dt.Tables[0].Rows[0]["rub_descripcion"].ToString();
                txtAbreviado.Text = dt.Tables[0].Rows[0]["rub_abreviado"].ToString();
                ddlTipo.SelectedValue = dt.Tables[0].Rows[0]["rub_tipo"].ToString();
                if (dt.Tables[0].Rows[0]["rub_iess"].ToString() == "1") { chkConsideraIESS.Checked = true; } else { chkConsideraIESS.Checked = false; }
                if (dt.Tables[0].Rows[0]["rub_ingresa_valor"].ToString() == "1") { chkIngresaValor.Checked = true; } else { chkIngresaValor.Checked = false; }
                if (dt.Tables[0].Rows[0]["rub_tiene_formula"].ToString() == "1")
                {
                    chkFormula.Checked = true;
                    TabContainer1.Visible = true;

                    DataSet data = (new clsNomina(objGen)).P_LST_FORMULAS_RUBROS(txtCodRubro.Text, objUse.SCodigoEmp, out sError);
                    Rubros.dtFormulasDataTable dtFormulas = new Rubros.dtFormulasDataTable();
                    dtFormulas.Merge(data.Tables[0], true, MissingSchemaAction.Ignore);
                    ViewState.Add("formulas", dtFormulas);
                    grdFormulas.DataSource = dtFormulas;
                    grdFormulas.DataBind();

                    DataSet data2 = (new clsNomina(objGen)).P_LST_CONDICIONES_RUBROS(txtCodRubro.Text, objUse.SCodigoEmp, out sError);
                    Rubros.dtCondicionesDataTable dtCondiciones = new Rubros.dtCondicionesDataTable();
                    dtCondiciones.Merge(data2.Tables[0], true, MissingSchemaAction.Ignore);
                    ViewState.Add("condiciones", dtCondiciones);
                    grdCondiciones.DataSource = dtCondiciones;
                    grdCondiciones.DataBind();
                }
                else
                {
                    chkFormula.Checked = false;
                    TabContainer1.Visible = false;
                }
                txtCtaCtbl.Text = dt.Tables[0].Rows[0]["rub_cuenta_contable"].ToString();
                if (dt.Tables[0].Rows[0]["RUB_DEBITO_CREDITO"].ToString() == "D")
                {
                    rdDebito.Checked = true;
                    rdCredito.Checked = false;
                }
                else
                {
                    rdDebito.Checked = false;
                    rdCredito.Checked = true;
                }
                if (dt.Tables[0].Rows[0]["rub_impuesto_renta"].ToString() == "1") { chkImpRenta.Checked = true; } else { chkImpRenta.Checked = false; }
                txtPresupuesto.Text = dt.Tables[0].Rows[0]["rub_cuenta_presupuesto"].ToString();
                try
                {
                    ddlRubSumatoria.SelectedValue = dt.Tables[0].Rows[0]["rub_sumatoria"].ToString();
                }
                catch (Exception ex)
                {
                    ddlRubSumatoria.SelectedIndex = 0;
                }
            }
            else
            {
                ds = (new clsNomina(objGen)).P_LST_RUBROS("1", objUse.SCodigoEmp, opcion, out sError);
                grdBusqueda.DataSource = ds.Tables[0];
                grdBusqueda.DataBind();
            }


        }
        catch (Exception ex) { 

           (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA RUBROS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: LISTA RUBROS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

            }
            }
    }

    void limpiarCabeceraCondicion()
    {
        lblCondicion.Text = "NEW";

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
        lblFormula.Text = "NEW";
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


    void omb_SI1ButtonPressed(object sender, EventArgs e)
    {
        try
        {
            DataTable dtFormulas = (DataTable)ViewState["formulas"];
            DataTable dtCondiciones = (DataTable)ViewState["condiciones"];

            bool r = (new clsNomina((objGeneral)Session["servidor"])).mant_rubros("GRABAR", ((objUsario)Session["usuarios"]).SCodigoUser, txtCodRubro.Text, txtDescripcion.Text, txtAbreviado.Text,
                ddlTipo.SelectedValue, chkConsideraIESS.Checked ? "1" : "0", chkIngresaValor.Checked ? "1" : "0", chkFormula.Checked ? "1" : "0",
                txtCtaCtbl.Text, rdDebito.Checked ? "D" : "C", txtPresupuesto.Text, chkImpRenta.Checked ? "1" : "0", ((objUsario)Session["usuarios"]).SCodigoEmp,
                out sMensaje, out sPVError, out sError, dtFormulas, "1", dtCondiciones,ddlRubSumatoria.SelectedValue);

            if (r && sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    LST_RUBROS("");

                    OKMessageBox1.ShowMessage("Datos Guardados exitosamente!");
                    /*ibGuardar.Enabled = false;
                    ibEliminar.Enabled = false;*/
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR RUBROS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR RUBROS");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                    }
                }
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: GUARDAR RUBROS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: GUARDAR RUBROS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                }
            }
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: GUARDAR RUBROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: GUARDAR RUBROS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

            }
        }
    }

    void omb_NO1ButtonPressed(object sender, EventArgs e) { Response.Redirect("Rubros.aspx", false); }

    void omb_SI2ButtonPressed(object sender, EventArgs e)
    {
        try
        {
            DataTable dtFormulas = (DataTable)ViewState["formulas"];
            DataTable dtCondiciones = (DataTable)ViewState["condiciones"];
            bool r = (new clsNomina((objGeneral)Session["servidor"])).mant_rubros("ELIMINAR", ((objUsario)Session["usuarios"]).SCodigoUser, txtCodRubro.Text, txtDescripcion.Text, txtAbreviado.Text,
                ddlTipo.SelectedValue, chkConsideraIESS.Checked ? "1" : "0", chkIngresaValor.Checked ? "1" : "0", chkFormula.Checked ? "1" : "0",
                txtCtaCtbl.Text, rdDebito.Checked ? "D" : "C", txtPresupuesto.Text, chkImpRenta.Checked ? "1" : "0", ((objUsario)Session["usuarios"]).SCodigoEmp,
                out sMensaje, out sPVError, out sError, dtFormulas, "1", dtCondiciones, ddlRubSumatoria.SelectedValue);

            if (r && sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    LST_RUBROS("");

                    OKMessageBox1.ShowMessage("Datos Eliminados exitosamente!");
                    /*ibEliminar.Enabled = false;
                    ibGuardar.Enabled = false;*/

                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: ELIMINAR RUBRO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: ELIMINAR RUBRO");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                    }
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: ELIMINAR RUBRO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: ELIMINAR RUBRO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

                }
            }
        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: ELIMINAR RUBRO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: ELIMINAR RUBRO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

            }
        }
    }
    void omb_NO2ButtonPressed(object sender, EventArgs e) { Response.Redirect("Rubros.aspx", false); }

    protected void grdFormulas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        try
        {
            if (e.CommandName.ToString().Equals("seleccionar"))
            {
                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdFormulas.Rows[index];
                ////////////////////////////////////////////
                for (int i = 0; i < grdFormulas.Rows.Count; i++) { grdFormulas.Rows[i].BackColor = System.Drawing.Color.White; }
                grdFormulas.Rows[index].BackColor = System.Drawing.Color.Aqua;
                ////////////////////////////////////////////

                lblFormula.Text = "MOD";
                lblNumGridFormula.Text = index.ToString();

                txtOrdenFormula.Text = ((Label)grdFormulas.Rows[index].FindControl("lblOrdenGRD")).Text;
                ddlTipoDato.SelectedValue = ((Label)grdFormulas.Rows[index].FindControl("lblTipodatoGRD")).Text;
                txtNombreDato.Text = ((Label)grdFormulas.Rows[index].FindControl("lblRubValGRD")).Text;
                txtNombreCampo.Text = ((Label)grdFormulas.Rows[index].FindControl("lblCampoCodGRD")).Text;
                txtOperadorInicialFormula.Text = ((Label)grdFormulas.Rows[index].FindControl("lblOperadorIniGRD")).Text;
                txtOperadorFinalFormula.Text = ((Label)grdFormulas.Rows[index].FindControl("lblOperadorFinalGRD")).Text;
            }

            if (e.CommandName.ToString().Equals("eliminar"))
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                DataTable dtFormulas = (DataTable)ViewState["formulas"];
                dtFormulas.Rows.RemoveAt(rowNum);
                ViewState["formulas"] = dtFormulas;
                grdFormulas.DataSource = dtFormulas;
                grdFormulas.DataBind();
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Error al seleccionar/eliminar formula... " + ex);
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: SELECCIONAR/ELIMINAR FORMULA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: SELECCIONAR/ELIMINAR FORMULA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

            }
        }
    }

    protected void chkFormula_CheckedChanged(object sender, EventArgs e)
    {
        if (chkFormula.Checked)
        {
            TabContainer1.Visible = true;
        }
        else
        {
            TabContainer1.Visible = false;
        }
    }

    protected void grdBusqueda_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        try
        {
            if (e.CommandName.ToString() == "seleccionar")
            {
                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdBusqueda.Rows[index];
                ////////////////////////////////////////////
                for (int i = 0; i < grdBusqueda.Rows.Count; i++) { grdBusqueda.Rows[i].BackColor = System.Drawing.Color.White; }
                grdBusqueda.Rows[index].BackColor = System.Drawing.Color.Aqua;
                ////////////////////////////////////////////

                txtCodRubro.Text = row.Cells[0].Text;

                LST_RUBROS("cod");

                btnGuardar.Enabled = true;
                btnEliminar.Enabled = true;              
            }
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR REGISTRO GRDBUSQUEDA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR REGISTRO GRDBUSQUEDA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdCondiciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        try
        {
            if (e.CommandName.ToString().Equals("seleccionar"))
            {
                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdCondiciones.Rows[index];
                ////////////////////////////////////////////
                for (int i = 0; i < grdCondiciones.Rows.Count; i++) { grdCondiciones.Rows[i].BackColor = System.Drawing.Color.White; }
                grdCondiciones.Rows[index].BackColor = System.Drawing.Color.Aqua;
                ////////////////////////////////////////////

                lblCondicion.Text = "MOD";
                lblNumGridCondicion.Text = index.ToString();

                txtOrdenCondicion.Text = ((Label)grdCondiciones.Rows[index].FindControl("lblCondOrdenGRD")).Text;
                txtOperadorInicialCondicion.Text = ((Label)grdCondiciones.Rows[index].FindControl("lblCondOperador1GRD")).Text;
                txtOperadorFinalCondicion.Text = ((Label)grdCondiciones.Rows[index].FindControl("lblCondOperador2GRD")).Text;
                ddlTipoDato1Condiciones.SelectedValue = ((Label)grdCondiciones.Rows[index].FindControl("lblCondTipoDato1GRD")).Text;
                ddlTipoDato2Condiciones.SelectedValue = ((Label)grdCondiciones.Rows[index].FindControl("lblCondTipoDato2GRD")).Text;
                txtNombreDato1Condiciones.Text = ((Label)grdCondiciones.Rows[index].FindControl("lblCondNombreDato1GRD")).Text;
                txtNombreDato2Condiciones.Text = ((Label)grdCondiciones.Rows[index].FindControl("lblCondNombreDato2GRD")).Text;
                txtNombreCampo1Condiciones.Text = ((Label)grdCondiciones.Rows[index].FindControl("lblCondNombreCampo1GRD")).Text;
                txtNombreCampo2Condiciones.Text = ((Label)grdCondiciones.Rows[index].FindControl("lblCondNombreCampo2GRD")).Text;
            }

            if (e.CommandName.ToString().Equals("eliminar"))
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                DataTable dtCondiciones = (DataTable)ViewState["condiciones"];
                dtCondiciones.Rows.RemoveAt(rowNum);
                ViewState["condiciones"] = dtCondiciones;
                grdCondiciones.DataSource = dtCondiciones;
                grdCondiciones.DataBind();
            }
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: SELECCIONAR/ELIMINAR CONDICION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: SELECCIONAR/ELIMINAR CONDICION");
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
        Response.Redirect("Rubros.aspx", false);
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("Desea Guardar esta informacion? ");
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox2.ShowMessage("Desea Eliminar esta informacion? ");
    }

    protected void btnNuevoFormula_Click(object sender, EventArgs e)
    {
        txtOrdenFormula.Text = "";
        txtOperadorInicialFormula.Text = "";
        ddlTipoDato.SelectedValue = "";
        txtNombreDato.Text = "";
        txtNombreCampo.Text = "";
        txtOperadorFinalFormula.Text = "";

        lblFormula.Text = "NEW";

        DataTable dtFormulas = (DataTable)ViewState["formulas"];
        grdFormulas.DataSource = dtFormulas;
        grdFormulas.DataBind();
    }

    protected void btnAgregarFormula_Click(object sender, EventArgs e)
    {
        //if (txtOrdenFormula.Text != "" && txtNombreDato.Text != "" && txtNombreCampo.Text != "" && txtOperadorInicialFormula.Text != ""
        //    && txtOperadorFinalFormula.Text != "")
        //{
        if (lblFormula.Text == "NEW")
        {
            try
            {
                bool existe = false;
                DataTable dtFormulas = (DataTable)ViewState["formulas"];

                for (int i = 0; i < dtFormulas.Rows.Count; i++)
                {
                    if (txtOrdenFormula.Text.Equals(dtFormulas.Rows[i]["form_orden"].ToString()))
                    {
                        existe = true;
                        OKMessageBox1.ShowMessage("La formula de orden " + txtOrdenFormula.Text + " ya existe, ingrese una nueva formula...");
                        i = dtFormulas.Rows.Count + 1;
                    }
                    else
                    {
                        existe = false;
                    }
                }

                if (!existe)
                {
                    dtFormulas.Rows.Add(txtCodRubro.Text,
                                        txtOrdenFormula.Text,
                                        txtOperadorInicialFormula.Text,
                                        ddlTipoDato.SelectedValue,
                                        txtNombreDato.Text,
                                        txtNombreCampo.Text,
                                        txtOperadorFinalFormula.Text,
                                        ((objUsario)Session["usuarios"]).SCodigoEmp);
                    ViewState["formulas"] = dtFormulas;
                    grdFormulas.DataSource = dtFormulas;
                    grdFormulas.DataBind();
                }
                else
                {
                    txtOrdenFormula.Text = "";
                    txtOperadorInicialFormula.Text = "";
                    ddlTipoDato.SelectedValue = "";
                    txtNombreDato.Text = "";
                    txtNombreCampo.Text = "";
                    txtOperadorFinalFormula.Text = "";

                    lblFormula.Text = "NEW";
                }
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR FORMULA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR FORMULA");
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
            try
            {
                int rowNum = int.Parse(lblNumGridFormula.Text);

                DataTable dtFormulas = (DataTable)ViewState["formulas"];

                dtFormulas.Rows[rowNum]["rub_codigo"] = txtCodRubro.Text;
                dtFormulas.Rows[rowNum]["form_orden"] = txtOrdenFormula.Text;
                dtFormulas.Rows[rowNum]["form_operador1"] = txtOperadorInicialFormula.Text;
                dtFormulas.Rows[rowNum]["form_tipo_dato"] = ddlTipoDato.SelectedValue;
                dtFormulas.Rows[rowNum]["form_nombre_dato"] = txtNombreDato.Text;
                dtFormulas.Rows[rowNum]["form_nombre_campo"] = txtNombreCampo.Text;
                dtFormulas.Rows[rowNum]["form_operador2"] = txtOperadorFinalFormula.Text;
                dtFormulas.Rows[rowNum]["codigo_empresa"] = ((objUsario)Session["usuarios"]).SCodigoEmp;

                grdFormulas.DataSource = dtFormulas;
                grdFormulas.DataBind();

                txtOrdenFormula.Text = "";
                txtOperadorInicialFormula.Text = "";
                ddlTipoDato.SelectedValue = "";
                txtNombreDato.Text = "";
                txtNombreCampo.Text = "";
                txtOperadorFinalFormula.Text = "";

                lblFormula.Text = "NEW";
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : MODIFICAR FORMULA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : MODIFICAR FORMULA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        //}
        //else
        //{
        //    OKMessageBox1.ShowMessage("Todos los campos son requeridos!");
        //}
    }

    protected void btnAgregarCondicion_Click(object sender, EventArgs e)
    {
        //if (txtOrdenCondicion.Text != "" && txtOperadorInicialCondicion.Text != "" && txtOperadorFinalCondicion.Text != ""
        //    && txtNombreDato1Condiciones.Text != "" && txtNombreDato2Condiciones.Text != "" && txtNombreCampo1Condiciones.Text != ""
        //    && txtNombreCampo2Condiciones.Text != "")
        //{
        if (lblCondicion.Text == "NEW")
        {
            try
            {
                bool existe = false;
                DataTable dtCondiciones = (DataTable)ViewState["condiciones"];

                for (int i = 0; i < dtCondiciones.Rows.Count; i++)
                {
                    if (txtOrdenCondicion.Text.Equals(dtCondiciones.Rows[i]["cond_orden"].ToString()))
                    {
                        existe = true;
                        OKMessageBox1.ShowMessage("La condicion de orden " + txtOrdenCondicion.Text + " ya existe, ingrese una nueva condicion...");
                        i = dtCondiciones.Rows.Count + 1;
                    }
                    else
                    {
                        existe = false;
                    }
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
                                        txtNombreCampo2Condiciones.Text,
                                        ((objUsario)Session["usuarios"]).SCodigoEmp);
                    ViewState["condiciones"] = dtCondiciones;
                    grdCondiciones.DataSource = dtCondiciones;
                    grdCondiciones.DataBind();
                }
                else
                {
                    txtOrdenCondicion.Text = "";
                    txtOperadorInicialCondicion.Text = "";
                    ddlTipoDato1Condiciones.SelectedValue = "";
                    txtNombreDato1Condiciones.Text = "";
                    txtNombreCampo1Condiciones.Text = "";
                    txtOperadorFinalCondicion.Text = "";
                    ddlTipoDato2Condiciones.SelectedValue = "";
                    txtNombreDato2Condiciones.Text = "";
                    txtNombreCampo2Condiciones.Text = "";

                    lblCondicion.Text = "NEW";
                }
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR CONDICION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR CONDICION");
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
            try
            {
                int rowNum = int.Parse(lblNumGridCondicion.Text);

                DataTable dtCondiciones = (DataTable)ViewState["condiciones"];

                dtCondiciones.Rows[rowNum]["rub_codigo"] = txtCodRubro.Text;
                dtCondiciones.Rows[rowNum]["cond_orden"] = txtOrdenCondicion.Text;
                dtCondiciones.Rows[rowNum]["cond_operador1"] = txtOperadorInicialCondicion.Text;
                dtCondiciones.Rows[rowNum]["cond_tipo_dato1"] = ddlTipoDato1Condiciones.SelectedValue;
                dtCondiciones.Rows[rowNum]["cond_nombre_dato1"] = txtNombreDato1Condiciones.Text;
                dtCondiciones.Rows[rowNum]["cond_nombre_campo1"] = txtNombreCampo1Condiciones.Text;
                dtCondiciones.Rows[rowNum]["cond_operador2"] = txtOperadorFinalCondicion.Text;
                dtCondiciones.Rows[rowNum]["cond_tipo_dato2"] = ddlTipoDato2Condiciones.SelectedValue;
                dtCondiciones.Rows[rowNum]["cond_nombre_dato2"] = txtNombreDato2Condiciones.Text;
                dtCondiciones.Rows[rowNum]["cond_nombre_campo2"] = txtNombreCampo2Condiciones.Text;
                dtCondiciones.Rows[rowNum]["codigo_empresa"] = ((objUsario)Session["usuarios"]).SCodigoEmp;

                grdCondiciones.DataSource = dtCondiciones;
                grdCondiciones.DataBind();

                txtOrdenCondicion.Text = "";
                txtOperadorInicialCondicion.Text = "";
                ddlTipoDato1Condiciones.SelectedValue = "";
                txtNombreDato1Condiciones.Text = "";
                txtNombreCampo1Condiciones.Text = "";
                txtOperadorFinalCondicion.Text = "";
                ddlTipoDato2Condiciones.SelectedValue = "";
                txtNombreDato2Condiciones.Text = "";
                txtNombreCampo2Condiciones.Text = "";

                lblCondicion.Text = "NEW";
            }
            catch (Exception ex)
            {
                //OKMessageBox1.ShowMessage("Error al modificar condicion... " + ex);
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : MODIFICAR CONDICION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : MODIFICAR CONDICION");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        //}
        //else
        //{
        //    OKMessageBox1.ShowMessage("Todos los campos son requeridos!");
        //}

    }

    protected void btnNuevoCondicion_Click(object sender, EventArgs e)
    {
        limpiarCabeceraCondicion();
    }
}