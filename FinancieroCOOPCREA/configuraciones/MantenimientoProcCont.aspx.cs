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

public partial class ActivosFijos_MantenimientoCargos : System.Web.UI.Page
{
    string sError, sPVError;
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        if (!IsPostBack)
        {
            //txtConcepto.Enabled = false;            
            txtCodMoneda.Enabled = false;
            txtEstado.Enabled = false;
            txtEstadoConcepto.Enabled = false;
            cargarEstadoCartera();
            cargarEstadoComprobante();
            cargarCodCampo();
            cargarCredDeb();        
            ListaMonedas();
            ListarTiposCuentaDet();           
            ListaProcesosContables(txtCodMoneda.Text);

            dtConfiguraciones.detallesProcesosDataTable dtDetalle = new dtConfiguraciones.detallesProcesosDataTable();
            ViewState.Add("detalle", dtDetalle);
            grdDetProCont.DataSource = dtDetalle;
            grdDetProCont.DataBind();

            lblCodigoOpcion.Text = "H12_MANT_PROCESOS_CONTA";
            lblDescripcionOpcion.Text = "Mantenimiento de Procesos Contables";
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

    void ListarTiposCuentaDet()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt = (new clsConfTransacciones(objGen)).ListarTiposCuenta(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlTipoCuenta.DataTextField = "TIP_CUE_DESCRIPCION";
                ddlTipoCuenta.DataValueField = "TIP_CUE_CODIGO";
                ddlTipoCuenta.DataSource = dt.Tables[0];
                ddlTipoCuenta.DataBind();

                ddlTipoCuenta_SelectedIndexChanged(null, null);

                txtTipoCuenta.Text = ddlTipoCuenta.SelectedValue;
            }
            else
            {
                OKMessageBox1.ShowMessage("ERROR : LISTAR TIPOS CUENTAS " + sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Exception : LISTAR TIPOS CUENTAS " + ex);
        }
    }
    void mostrarDetalle()
    {
        Panel3.Visible = true;
        cargarCredDeb();
        cargarCodCampo();
    }
    void nuevoDetalle()
    {       
        Panel3.Visible = true;
        //txtReingreso.Text = "";
        chkReingreso.Checked = false;
        txtTipoCuenta.Text = "3";
        ddlTipoCuenta.SelectedValue = txtTipoCuenta.Text;
        txtCodCuenta.Text = "";
        txtConceptoDet.Text = txtConcepto.Text;
        txtNumLinea.Text = "";
        txtDiasIni.Text = "0";
        txtDiasFin.Text = "0";
        lblMenCuenta.Text = "";
        lblNomCuenta.Text = "";
    }
    void cargarCredDeb()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        try
        {
            DataSet dt = (new clsConfTransacciones(objGen)).CARGAR_CREDITO_DEBITO(out sError);
            if (sError.Length == 0)
            {                
                ddlCredDeb.DataSource = dt.Tables[0];
                ddlCredDeb.DataTextField = "DESCRIPCION";
                ddlCredDeb.DataValueField = "CODIGO";
                ddlCredDeb.DataBind();
                ddlCredDeb_SelectedIndexChanged(null, null);
                txtCredDeb.Text = ddlCredDeb.SelectedValue;
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR COMPROBANTE CREDITO DEBITO");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR COMPROBANTE CREDITO DEBITO");
        }
    }
    void cargarCodCampo()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        try
        {
            DataSet dt = (new clsConfTransacciones(objGen)).CARGAR_CODIGO_CAMPO(out sError);
            if (sError.Length == 0)
            {
                ddlCodCampo.DataSource = dt.Tables[0];
                ddlCodCampo.DataTextField = "DESCRIPCION";
                ddlCodCampo.DataValueField = "CODIGO";
                ddlCodCampo.DataBind();
                ddlCodCampo_SelectedIndexChanged(null, null);
                txtCodCampo.Text = ddlCodCampo.SelectedValue;
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR CODIGO CAMPO");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR CODIGO CAMPO");
        }
    }
    void cargarEstadoCartera()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        try
        {
            DataSet dt = (new clsConfTransacciones(objGen)).CargarEstadoCartera(out sError);
            if (sError.Length == 0)
            {
                ddlEstadoCartera.DataSource = dt.Tables[0];
                ddlEstadoCartera.DataTextField = "DESCRIPCION";
                ddlEstadoCartera.DataValueField = "CODIGO";
                ddlEstadoCartera.DataBind();
                ddlEstadoCartera_SelectedIndexChanged(null, null);
                txtEstado.Text = ddlEstadoCartera.SelectedValue;
            }
            else
            {
                //OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR ESTADO CARTERA");
                OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR ESTADO CARTERA");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR ESTADO CARTERA");
        }
    }

    void CargarNomCuenta()
    {
        try
        {
            lblMenCuenta.Text = null;
            lblNomCuenta.Text = null;
            DataSet dt = (new clsConfTransacciones((objGeneral)Session["servidor"])).CargarCuentasNombre(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                               ((objUsario)Session["usuarios"]).SCodSuc, ddlMoneda.SelectedValue, txtTipoCuenta.Text,
                                                                                               txtCodCuenta.Text, "", "C", out sError);
            if (dt.Tables[0].Rows.Count != 0)
            {
                if (dt.Tables[0].Rows[0]["cue_descripcion"].ToString().Length != 0)
                {
                    lblNomCuenta.ForeColor = System.Drawing.Color.Green;
                    lblNomCuenta.Text = dt.Tables[0].Rows[0]["cue_descripcion"].ToString();
                }
                else
                {
                    lblMenCuenta.ForeColor = System.Drawing.Color.Red;
                    lblMenCuenta.Text = "No Existe Cuenta...";
                }
            }
            else
            {
                lblMenCuenta.ForeColor = System.Drawing.Color.Red;
                lblMenCuenta.Text = "No Existe Cuenta...";
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : CARGAR NOMBRE CUENTA");
        }
    }
    void cargarEstadoComprobante()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        try
        {
            DataSet dt = (new clsConfTransacciones(objGen)).CARGAR_ESTADO_COMPROBANTE(out sError);
            if (sError.Length == 0)
            {
                ddlEstadoConcepto.DataSource = dt.Tables[0];
                ddlEstadoConcepto.DataTextField = "DESCRIPCION";
                ddlEstadoConcepto.DataValueField = "CODIGO";
                ddlEstadoConcepto.DataBind();
                ddlEstadoConcepto_SelectedIndexChanged(null, null);
                txtEstadoConcepto.Text = ddlEstadoConcepto.SelectedValue;
            }
            else
            {
                //OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR ESTADO CARTERA");
                OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR ESTADO COMPROBANTE");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR ESTADO COMPROBANTE");
        }
    }
    void ListaMonedas()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        try
        {
                DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosMoneda(objUse.SCodigoEmp, out sError);
                if (sError.Length == 0)
                {
                    ddlMoneda.DataSource = dt.Tables[0];
                    ddlMoneda.DataTextField = "descripcion_moneda";
                    ddlMoneda.DataValueField = "codigo_moneda";                    
                    ddlMoneda.DataBind();
                    ddlMoneda_SelectedIndexChanged(null, null);
                    txtCodMoneda.Text = ddlMoneda.SelectedValue;
            }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR MONEDA");
                }            
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR MONEDA");
        }
    }

    void limpiarCamposCabecera()
    {
        txtConcepto.Text = null;
        txtCodProcesoContable.Text = null;
        txtCodGrupo.Text = null;
        txtCodConta.Text = null;
        txtCodTipoDoc.Text = null;
    }
    void ListaProcesosContables(string moneda)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        try
        {
            if (txtCodMoneda.Text == "1")
            {
                DataSet dt = (new clsConfTransacciones(objGen)).ListarProcesosContables(objUse.SCodigoEmp, txtCodMoneda.Text, out sError);
                if (sError.Length == 0)
                {
                    grdCabProCont.DataSource = dt.Tables[0];
                    grdCabProCont.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR PROCESOS CONTABLES");
                }
            }
            else
            {
                DataSet dt = (new clsConfTransacciones(objGen)).ListarProcesosContables(objUse.SCodigoEmp, "2", out sError);
                if (sError.Length == 0)
                {
                    grdCabProCont.DataSource = dt.Tables[0];
                    grdCabProCont.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR PROCESOS CONTABLES");
                }
            }
            
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR PROCESOS CONTABLES");
        }
    }

    void ListarDetalleProcCont()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        try
        {
            DataSet dt;
            if(txtCodProcesoContable.Text != "")
            {
                dt = (new clsConfTransacciones(objGen)).ListarDetalleProcesosContables(objUse.SCodigoEmp, txtCodMoneda.Text, txtCodProcesoContable.Text, out sError);
            }
            else
            {
                dt = (new clsConfTransacciones(objGen)).ListarDetalleProcesosContables(objUse.SCodigoEmp, txtCodMoneda.Text, lblCodProceso.Text, out sError);
            }
            
            if (sError.Length == 0)
            {
                //if (sPVError.Length == 0)
                //{
                dtConfiguraciones.detallesProcesosDataTable dtDetalle = new dtConfiguraciones.detallesProcesosDataTable();
                dtDetalle.Merge(dt.Tables[0], true, MissingSchemaAction.Ignore);
                ViewState.Add("detalle", dtDetalle);
                grdDetProCont.DataSource = dtDetalle;
                grdDetProCont.DataBind();

                
                    
                //}
                //else
                //{
                //    OKMessageBox1.ShowMessage(sPVError);
                //}
            }
            else
            {
                OKMessageBox1.ShowMessage("ERROR : LISTAR DETALLE PROCESOS CONTABLES..." + sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Exception : LISTAR DETALLE PROCESOS CONTABLES " + ex);
        }
    }

    void GrabarEliminarCABECERA()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        string sPVError="";
        try
        {
            DataSet Ds = new DataSet();
            DataTable Dt = new DataTable("CABECERA_DETALLES");
            Dt.Columns.Add("Pn_com_reingreso");
            Dt.Columns.Add("Pn_tip_cue_codigo");
            Dt.Columns.Add("Pv_cue_codigo");
            Dt.Columns.Add("Pv_com_concepto");
            Dt.Columns.Add("Pv_com_cre_deb");
            Dt.Columns.Add("Pn_com_compromiso");
            Dt.Columns.Add("Pn_com_deven_ga");
            Dt.Columns.Add("Pn_com_deven_in");
            Dt.Columns.Add("Pn_numero_linea");
            Dt.Columns.Add("Pn_rango_dias_ini");
            Dt.Columns.Add("Pn_rango_dias_fin");
            Dt.Columns.Add("Pn_codigo_campo");

            for(int i = 0; i<grdDetProCont.Rows.Count; i++)
            {
                DataRow Dr = Dt.NewRow();

                Dr["Pn_com_reingreso"] = ((Label)grdDetProCont.Rows[i].FindControl("lblReingreso")).Text;
                Dr["Pn_tip_cue_codigo"] = ((Label)grdDetProCont.Rows[i].FindControl("lblCodTipoCuenta")).Text;
                Dr["Pv_cue_codigo"] = ((Label)grdDetProCont.Rows[i].FindControl("lblCodCuenta")).Text;
                Dr["Pv_com_concepto"] = ((Label)grdDetProCont.Rows[i].FindControl("lblConceptoDet")).Text;
                Dr["Pv_com_cre_deb"] = ((Label)grdDetProCont.Rows[i].FindControl("lblCredDeb")).Text;
                Dr["Pn_com_compromiso"] = 0;
                Dr["Pn_com_deven_ga"] = 0;
                Dr["Pn_com_deven_in"] = 0;
                Dr["Pn_numero_linea"] = ((Label)grdDetProCont.Rows[i].FindControl("lblNumLinea")).Text;
                Dr["Pn_rango_dias_ini"] = ((Label)grdDetProCont.Rows[i].FindControl("lblDiasIni")).Text;
                Dr["Pn_rango_dias_fin"] = ((Label)grdDetProCont.Rows[i].FindControl("lblDiasFin")).Text;
                Dr["Pn_codigo_campo"] = ((Label)grdDetProCont.Rows[i].FindControl("lblCodCampo")).Text;

                Dt.Rows.Add(Dr);
            }

            Ds.Tables.Add(Dt);

            bool r = (new clsConfTransacciones(objGen)).GrabarCabeceraProcesosConta(objUse.SCodigoEmp, txtCodTipoDoc.Text, txtConcepto.Text, txtEstadoConcepto.Text, txtCodProcesoContable.Text, txtCodMoneda.Text, objUse.SCodigoUser, txtCodConta.Text,
                txtEstado.Text, txtCodGrupo.Text, lblSolicitud.Text, Ds, out sPVError, out sError);

            if (r)
            {
                if (sPVError.Length == 0)
                {
                    if (sError.Length == 0)
                    {
                        if (lblSolicitud.Text == "GRABAR")
                        {
                            Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "GRABAR_MANT_PROC_CONTA");
                            OKMessageBox1.ShowMessage("Se Grabo Exitosamente...");                            
                            ListarDetalleProcCont();
                        }
                        else
                        {
                            Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR_MANT_PROC_CONTA");
                            OKMessageBox1.ShowMessage("Se Elimino Exitosamente...");
                            ListarDetalleProcCont();
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sError);
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPVError);
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex + "ERROR : <br>" + sError + "<br> MENSAJE BD : <br>" + sPVError, "Exception : GUARDAR/ELIMINAR PROCESOS CONTABLES");
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        lblSolicitud.Text = "ELIMINAR";
        GrabarEliminarCABECERA();
        Response.Redirect("MantenimientoProcCont.aspx");
    }

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        ibNuevo_Click(null, null);
    }

    protected void ibNuevo_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("MantenimientoProcCont.aspx");
    }
    
    protected void ibGuarda_Click(object sender, ImageClickEventArgs e)
    {
        lblSolicitud.Text = "GRABAR";
        GrabarEliminarCABECERA();
        //limpiarCamposCabecera();
        ListaProcesosContables(txtCodMoneda.Text);
    }
    protected void grdUsuarios_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if(e.CommandName == "seleccionar2")
        {
            try
            {
                ///////////////////////////////////////////////////////////////
                for (int i = 0; i < grdDetProCont.Rows.Count; i++)
                    grdDetProCont.Rows[i].BackColor = System.Drawing.Color.White;
                ///////////////////////////////////////////////////////////////
                int rowNum = int.Parse(e.CommandArgument.ToString());
                grdDetProCont.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
                /////////////////////////////////////////////////////////////////

                lblDetalle.Text = rowNum.ToString();
                mostrarDetalle();  

                string reingreso = ((Label)grdDetProCont.Rows[rowNum].FindControl("lblReingreso")).Text;
                if (reingreso == "1")
                {
                    chkReingreso.Checked = true;
                }
                else if (reingreso == "0")
                    chkReingreso.Checked = false;
                
                txtTipoCuenta.Text = ((Label)grdDetProCont.Rows[rowNum].FindControl("lblCodTipoCuenta")).Text;
                ddlTipoCuenta.SelectedValue = txtTipoCuenta.Text;
                txtCodCuenta.Text = ((Label)grdDetProCont.Rows[rowNum].FindControl("lblCodCuenta")).Text;
                txtConceptoDet.Text = ((Label)grdDetProCont.Rows[rowNum].FindControl("lblConceptoDet")).Text;
                txtCredDeb.Text = ((Label)grdDetProCont.Rows[rowNum].FindControl("lblCredDeb")).Text;
                ddlCredDeb.SelectedValue = txtCredDeb.Text;
                txtNumLinea.Text = ((Label)grdDetProCont.Rows[rowNum].FindControl("lblNumLinea")).Text;
                txtDiasIni.Text = ((Label)grdDetProCont.Rows[rowNum].FindControl("lblDiasIni")).Text;
                txtDiasFin.Text = ((Label)grdDetProCont.Rows[rowNum].FindControl("lblDiasFin")).Text;
                txtCodCampo.Text = ((Label)grdDetProCont.Rows[rowNum].FindControl("lblCodCampo")).Text;
                ddlCodCampo.SelectedValue = txtCodCampo.Text;
            }
            catch(Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception  : Seleccionar DETALLE");
            }
        }

        //if (e.CommandName == "eliminar")
        //{
        //    try
        //    {
        //        for (int i = 0; i < grdDetProCont.Rows.Count; i++)
        //            grdDetProCont.Rows[i].BackColor = System.Drawing.Color.White;

        //        int rowNum = int.Parse(e.CommandArgument.ToString());

        //        grdDetProCont.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

        //        mostrarDetalle();

        //        string reingreso = ((Label)grdDetProCont.Rows[rowNum].FindControl("lblReingreso")).Text;
        //        if (reingreso == "1")
        //        {
        //            chkReingreso.Checked = true;
        //        }
        //        else if (reingreso == "0")
        //            chkReingreso.Checked = false;

        //        txtTipoCuenta.Text = ((Label)grdDetProCont.Rows[rowNum].FindControl("lblCodTipoCuenta")).Text;
        //        ddlTipoCuenta.SelectedValue = txtTipoCuenta.Text;
        //        txtCodCuenta.Text = ((Label)grdDetProCont.Rows[rowNum].FindControl("lblCodCuenta")).Text;
        //        txtConceptoDet.Text = ((Label)grdDetProCont.Rows[rowNum].FindControl("lblConceptoDet")).Text;
        //        txtCredDeb.Text = ((Label)grdDetProCont.Rows[rowNum].FindControl("lblCredDeb")).Text;
        //        ddlCredDeb.SelectedValue = txtCredDeb.Text;
        //        txtNumLinea.Text = ((Label)grdDetProCont.Rows[rowNum].FindControl("lblNumLinea")).Text;
        //        txtDiasIni.Text = ((Label)grdDetProCont.Rows[rowNum].FindControl("lblDiasIni")).Text;
        //        txtDiasFin.Text = ((Label)grdDetProCont.Rows[rowNum].FindControl("lblDiasFin")).Text;
        //        txtCodCampo.Text = ((Label)grdDetProCont.Rows[rowNum].FindControl("lblCodCampo")).Text;
        //        ddlCodCampo.SelectedValue = txtCodCampo.Text;

        //        SINOMessageBox1.ShowMessage("¿Esta seguro de **ELIMINAR** el DETALLE? <br> <br>" +
        //                "<table border=" + "1px" + ">" +
        //                "<tr>" +
        //                    "<th>" +
        //                        "Reingreso" +
        //                    "</th>" +
        //                    "<th>" +
        //                        "Tipo Cuenta" +
        //                    "</th>" +
        //                    "<th>" +
        //                        "Cuenta" +
        //                    "</th>" +
        //                    "<th>" +
        //                        "Concepto" +
        //                    "</th>" +
        //                    "<th>" +
        //                        "Comp. Credito o Debito" +
        //                    "</th>" +
        //                    "<th>" +
        //                        "Num. Linea" +
        //                    "</th>" +
        //                    "<th>" +
        //                        "Rango Dias Iniciales" + 
        //                    "</th>" +
        //                    "<th>" +
        //                        "Rango Dias Finales" +
        //                    "</th>" +
        //                    "<th>" +
        //                        "Cod. Campo" +
        //                    "</th>" +
        //                "</tr>" +

        //                "<tr>" +
        //                    "<td>" +
        //                        reingreso +
        //                    "</td>" +
        //                    "<td>" +
        //                        txtTipoCuenta.Text +
        //                    "</td>" +
        //                    "<td>" +
        //                        txtCodCuenta.Text +
        //                    "</td>" +
        //                    "<td>" +
        //                        txtConceptoDet.Text +
        //                    "</td>" +
        //                    "<td>" +
        //                        txtCredDeb.Text +
        //                    "</td>" +
        //                    "<td>" +
        //                        txtNumLinea.Text +
        //                    "</td>" +
        //                    "<td>" +
        //                        txtDiasIni.Text +
        //                    "</td>" +
        //                    "<td>" +
        //                        txtDiasFin.Text +
        //                    "</td>" +
        //                    "<td>" +
        //                        txtCodCampo.Text +
        //                    "</td>" +
        //                "</tr>" +
        //                "</table>");
        //    }
        //    catch (Exception ex)
        //    {
        //        OKMessageBox1.ShowMessage("" + ex, "Exception  : ELIMINAR DETALLE");
        //    }
        //}
    }

    protected void grdBodegueros_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdCabProCont.Rows.Count; i++)
                    grdCabProCont.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdCabProCont.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                txtCodProcesoContable.Enabled = false;

                txtCodProcesoContable.Text = ((Label)grdCabProCont.Rows[rowNum].FindControl("lblCodProcContGRD")).Text;
                lblCodProceso.Text = ((Label)grdCabProCont.Rows[rowNum].FindControl("lblCodProcContGRD")).Text;
                txtConcepto.Text = ((Label)grdCabProCont.Rows[rowNum].FindControl("lblDescGRD")).Text;                
                txtCodGrupo.Text = ((Label)grdCabProCont.Rows[rowNum].FindControl("lblCodGrupoGRD")).Text;
                txtEstado.Text = ((Label)grdCabProCont.Rows[rowNum].FindControl("lblEstadoCarteraGRD")).Text;
                ddlEstadoCartera.SelectedValue = txtEstado.Text;
                txtEstadoConcepto.Text = ((Label)grdCabProCont.Rows[rowNum].FindControl("lblComEstadoGRD")).Text;
                ddlEstadoConcepto.SelectedValue = txtEstadoConcepto.Text;
                txtCodConta.Text = ((Label)grdCabProCont.Rows[rowNum].FindControl("lblCodContaGRD")).Text;
                txtCodTipoDoc.Text = ((Label)grdCabProCont.Rows[rowNum].FindControl("lblTipoDocCodGRD")).Text;

                ListarDetalleProcCont();
                Panel4.Visible = true;
                ImageButton1.Visible = true;

            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR CABECERA");
            }
        } else if (e.CommandName == "EliminarCab")
        {
            try
            {
                for (int i = 0; i < grdCabProCont.Rows.Count; i++)
                    grdCabProCont.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdCabProCont.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                //mostrarDetalle();
                txtCodProcesoContable.Text = ((Label)grdCabProCont.Rows[rowNum].FindControl("lblCodProcContGRD")).Text;
                txtConcepto.Text = ((Label)grdCabProCont.Rows[rowNum].FindControl("lblDescGRD")).Text;
                txtCodGrupo.Text = ((Label)grdCabProCont.Rows[rowNum].FindControl("lblCodGrupoGRD")).Text;
                txtEstado.Text = ((Label)grdCabProCont.Rows[rowNum].FindControl("lblEstadoCarteraGRD")).Text;
                ddlEstadoCartera.SelectedValue = txtEstado.Text;
                txtEstadoConcepto.Text = ((Label)grdCabProCont.Rows[rowNum].FindControl("lblComEstadoGRD")).Text;
                ddlEstadoConcepto.SelectedValue = txtEstadoConcepto.Text;
                txtCodConta.Text = ((Label)grdCabProCont.Rows[rowNum].FindControl("lblCodContaGRD")).Text;
                txtCodTipoDoc.Text = ((Label)grdCabProCont.Rows[rowNum].FindControl("lblTipoDocCodGRD")).Text;

                ListarDetalleProcCont();
                Panel4.Visible = true;

                SINOMessageBox1.ShowMessage("Esta Seguro de Eliminar este registro?");                
                
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : ELIMINAR CABECERA");
            }                           
        }
        else if (e.CommandName == "Copiar")
        {
            try
            {
                for (int i = 0; i < grdCabProCont.Rows.Count; i++)
                    grdCabProCont.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdCabProCont.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                //txtCodProcesoContable.Enabled = false;

                lblCodProceso.Text = ((Label)grdCabProCont.Rows[rowNum].FindControl("lblCodProcContGRD")).Text;
                txtConcepto.Text = ((Label)grdCabProCont.Rows[rowNum].FindControl("lblDescGRD")).Text;
                txtCodGrupo.Text = ((Label)grdCabProCont.Rows[rowNum].FindControl("lblCodGrupoGRD")).Text;
                txtEstado.Text = ((Label)grdCabProCont.Rows[rowNum].FindControl("lblEstadoCarteraGRD")).Text;
                ddlEstadoCartera.SelectedValue = txtEstado.Text;
                txtEstadoConcepto.Text = ((Label)grdCabProCont.Rows[rowNum].FindControl("lblComEstadoGRD")).Text;
                ddlEstadoConcepto.SelectedValue = txtEstadoConcepto.Text;
                txtCodConta.Text = ((Label)grdCabProCont.Rows[rowNum].FindControl("lblCodContaGRD")).Text;
                txtCodTipoDoc.Text = ((Label)grdCabProCont.Rows[rowNum].FindControl("lblTipoDocCodGRD")).Text;

                ListarDetalleProcCont();
                Panel4.Visible = true;
                ImageButton1.Visible = true;

            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : COPIAR CABECERA");
            }
        }  
    }

    protected void ddlMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodMoneda.Text = ddlMoneda.SelectedValue;
        ListaProcesosContables(txtCodMoneda.Text);
    }

    protected void ddlEstadoConcepto_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtEstadoConcepto.Text = ddlEstadoConcepto.SelectedValue;
    }

    protected void ddlEstadoCartera_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtEstado.Text = ddlEstadoCartera.SelectedValue;
    }

    protected void ddlCredDeb_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCredDeb.Text = ddlCredDeb.SelectedValue;
    }

    protected void ddlCodCampo_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodCampo.Text = ddlCodCampo.SelectedValue;
    }

    protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
    {
        nuevoDetalle();
        lblDetalle.Text = "NEW";
    }

    protected void ddlTipoCuenta_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoCuenta.Text = ddlTipoCuenta.SelectedValue;
    }

    protected void btnCargaCuentas_Click(object sender, EventArgs e)
    {

    }

    protected void cmdCargarCuenta_Click(object sender, EventArgs e)
    {
        CargarNomCuenta();
    }

    protected void txtCodCuenta_TextChanged(object sender, EventArgs e)
    {
        cmdCargarCuenta_Click(null, null);
    }

    protected void LinkButton2_Click(object sender, EventArgs e)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        if (lblDetalle.Text == "NEW")
        {
            try
            {
                DataTable dtDetalle = (DataTable)ViewState["detalle"];

                dtDetalle.Rows.Add(chkReingreso.Checked ? "1" : "0", txtTipoCuenta.Text, txtCodCuenta.Text, txtConceptoDet.Text,
                txtCredDeb.Text, 0, 0, 0, txtNumLinea.Text, objUse.SCodigoEmp, txtCodProcesoContable.Text, txtCodMoneda.Text,
                objUse.SCodigoPer, txtDiasIni.Text, txtDiasFin.Text, txtCodCampo.Text);
                ViewState["detalle"] = dtDetalle;
                grdDetProCont.DataSource = dtDetalle;
                grdDetProCont.DataBind();

                nuevoDetalle();
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : NUEVO REGISTRO ");
            }
        }
        else
        {
            try
            {
                int rowNum = Convert.ToInt32(lblDetalle.Text);
                DataTable dtdetalle = (DataTable)ViewState["detalle"];

                dtdetalle.Rows[rowNum]["COM_REINGRESO"] = chkReingreso.Checked ? "1" : "0";
                dtdetalle.Rows[rowNum]["TIP_CUE_CODIGO"] = txtTipoCuenta.Text;
                dtdetalle.Rows[rowNum]["CUE_CODIGO"] = txtCodCuenta.Text;
                dtdetalle.Rows[rowNum]["COM_CONCEPTO"] = txtConceptoDet.Text;
                dtdetalle.Rows[rowNum]["COM_CRE_DEB"] = txtCredDeb.Text;
                dtdetalle.Rows[rowNum]["NUMERO_LINEA"] = txtNumLinea.Text;
                dtdetalle.Rows[rowNum]["RANGO_DIAS_INI"] = txtDiasIni.Text;
                dtdetalle.Rows[rowNum]["RANGO_DIAS_FIN"] = txtDiasFin.Text;
                dtdetalle.Rows[rowNum]["CODIGO_CAMPO"] = txtCodCampo.Text;

                ViewState["detalle"] = dtdetalle;
                grdDetProCont.DataSource = dtdetalle;
                grdDetProCont.DataBind();

                lblDetalle.Text = "NEW";
                nuevoDetalle();
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : MODIFICA DATOS");
            }
        }
    }
}