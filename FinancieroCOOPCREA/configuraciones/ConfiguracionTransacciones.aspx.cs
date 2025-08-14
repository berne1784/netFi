using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosDAL;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosSeguridades;

public partial class Configuracion_ConfiguracionTransacciones : System.Web.UI.Page
{
    string sError, sMensaje, sPVError;
   
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox3.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI3ButtonPressed);
        SINOMessageBox4.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI4ButtonPressed);
        SINOMessageBox5.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI5ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            CargarMoneda();
            CargarProductosMantenimiento();
            CargarTransacciones();
            CargarProductoTransa();

            TabContainer1.ActiveTabIndex = 0;
            TabContainer2.ActiveTabIndex = 0;
            TabContainer3.ActiveTabIndex = 0;

            TabContainer2.Tabs[0].Visible = false;
            TabContainer2.Tabs[1].Visible = false;
            TabContainer2.Tabs[2].Visible = false;

            TabContainer3.Tabs[0].Visible = false;
            TabContainer3.Tabs[1].Visible = false;
            //CAPITALIZACION
            TabContainer3.Tabs[2].Visible = false;

            TabContainer3.Tabs[3].Visible = false;

            TabContainer4.ActiveTabIndex = 0;

            btnCopiar.Visible = false;

            DataTable dP = new DataTable("opciones");
            dP.Columns.Add("codigo");
            dP.Columns.Add("nombre");
            dP.Rows.Add("S", "SI");
            dP.Rows.Add("N", "NO");

            DataTable dP1 = new DataTable("opciones");
            dP1.Columns.Add("codigo");
            dP1.Columns.Add("nombre");
            dP1.Rows.Add("S", "SI");
            dP1.Rows.Add("N", "NO");

            DataTable dP2 = new DataTable("opciones");
            dP2.Columns.Add("codigo");
            dP2.Columns.Add("nombre");
            dP2.Rows.Add("S", "SI");
            dP2.Rows.Add("N", "NO");

            ddlVisualiza.DataTextField = "nombre";
            ddlVisualiza.DataValueField = "codigo";
            ddlVisualiza.DataSource = dP;
            ddlVisualiza.DataBind();

            ddlAfectaCaja.DataTextField = "nombre";
            ddlAfectaCaja.DataValueField = "codigo";
            ddlAfectaCaja.DataSource = dP1;
            ddlAfectaCaja.DataBind();

            ddlContabiliza.DataTextField = "nombre";
            ddlContabiliza.DataValueField = "codigo";
            ddlContabiliza.DataSource = dP2;
            ddlContabiliza.DataBind();



            /***************************CAPITALIZACION***********************************/

            DataTable dtT = new DataTable("tipo");
            dtT.Columns.Add("codigo");
            dtT.Columns.Add("nombre");
            dtT.Rows.Add("BATCH", "BATCH");
            dtT.Rows.Add("LINEA", "LINEA");
            ddlTipoManCapita.DataValueField = "codigo";
            ddlTipoManCapita.DataTextField = "nombre";
            ddlTipoManCapita.DataSource = dtT;
            ddlTipoManCapita.DataBind();

            DataTable dtP = new DataTable("Per");
            dtP.Columns.Add("codigo");
            dtP.Columns.Add("nombre");
            dtP.Rows.Add("A", "Anual");
            dtP.Rows.Add("S", "Semestral");
            dtP.Rows.Add("T", "Trimestral");
            dtP.Rows.Add("M", "Mensual");
            dtP.Rows.Add("D", "Diario");
            ddlPeriManCapita.DataValueField = "codigo";
            ddlPeriManCapita.DataTextField = "nombre";
            ddlPeriManCapita.DataSource = dtP;
            ddlPeriManCapita.DataBind();

            btnNuevoManCapita_Click(null, null);

            /***************************TASAS DE INTERES***********************************/
            DataTable dtInt = new DataTable("Interes");
            dtInt.Columns.Add("codigo");
            dtInt.Columns.Add("nombre");

            dtInt.Rows.Add("A", "Anual");
            dtInt.Rows.Add("S", "Semestral");
            dtInt.Rows.Add("T", "Trimestral");
            dtInt.Rows.Add("M", "Mensual");
            dtInt.Rows.Add("D", "Diario");

            ddlManIntPeriodicidad.DataValueField = "codigo";
            ddlManIntPeriodicidad.DataTextField = "nombre";

            ddlManIntPeriodicidad.DataSource = dtInt;
            ddlManIntPeriodicidad.DataBind();

            btnNuevoManInteres_Click(null, null);

            lblCodigoOpcion.Text = "G1_B34";
            lblDescripcionOpcion.Text = "Definición de Productos y Transacciones";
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

    void CargarProductoTransa()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt1 = (new clsConfTransacciones(objGen)).CargarP_SELECCIONA_PRODUCTOS_TIPOCLI(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue.ToString(), out sError);
            if (sError.Length == 0)
            {
                grdProductoTransa.DataSource = dt1.Tables[0];
                grdProductoTransa.DataBind();
                //DataGridViewCellEventArgs grd = new DataGridViewCellEventArgs(0, 0);
                //this.grdProducto.CurrentCell = this.grdProducto[0, 0];
                //grdProducto_CellClick(null, grd);
            }
            else
            {
                OKMessageBox1.ShowMessage(sError);
            }
           
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }
    }

    void CargarTransacciones()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dtT = (new clsConfTransacciones(objGen)).CargarDatosTransa(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlIdTransa.DataTextField = "descripcion";
                ddlIdTransa.DataValueField = "id_transa";
                ddlIdTransa.DataSource = dtT.Tables[0];
                ddlIdTransa.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage(sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }
    }

    void CargarProductosMantenimiento()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
           
            DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosP_SELECCIONA_PRODUCTOS(((objUsario)Session["usuarios"]).SCodigoEmp,
                                    ddlMoneda.SelectedValue.ToString(), "", out sError);
            if (sError.Length == 0)
            {
                grdDatos.DataSource = dt.Tables[0];
                grdDatos.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage("ERROR..." + sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }
    }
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

                ddlMoneda_SelectedIndexChanged(null, null);
            }
            else
            {
                OKMessageBox1.ShowMessage(sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }
    }

    void Productos()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsConfTransacciones(objGen)).CargarP_SELECCIONA_PRODUCTOS_TIPOCLI(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue.ToString(), out sError);
            if (sError.Length == 0)
            {
                grdProducto.DataSource = dt.Tables[0];
                grdProducto.DataBind();

                //DataGridViewCellEventArgs grd = new DataGridViewCellEventArgs(0, 0);
                //this.grdProducto.CurrentCell = this.grdProducto[0, 0];
                //grdProducto_CellClick(null, grd);
            }
            else
            {
                OKMessageBox1.ShowMessage(sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }
    }

    void CargarProductosAsignados()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosP_SELECCIONA_PRODUCTOS(((objUsario)Session["usuarios"]).SCodigoEmp,
                                    ddlMoneda.SelectedValue.ToString(), "", out sError);
            if (sError.Length == 0)
            {
                grdDatos.DataSource = dt.Tables[0];
                grdDatos.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage("ERROR..." + sError);
                return;
            }

            string sCodigoProducto = txtCodigo.Text;
            dt = (new clsConfTransacciones(objGen)).CargarDatosP_SELECCIONA_PRODUCTOS(((objUsario)Session["usuarios"]).SCodigoEmp,
                                    ddlMoneda.SelectedValue.ToString(), sCodigoProducto, out sError);
            if (sError.Length == 0)
            {
                txtCodigo.Text = dt.Tables[0].Rows[0]["CODIGO_PRODUCTO"].ToString();
                txtDescripcion.Text = dt.Tables[0].Rows[0]["DESCRIPCION"].ToString();
                ddlEstadoProductos.SelectedValue= dt.Tables[0].Rows[0]["ESTADO"].ToString();

                /*if (dt.Tables[0].Rows[0]["ASIGNADO"].ToString().Equals("S"))
                    btnAsignar.Visible = false;
                else
                    btnAsignar.Visible = true;
                if (dt.Tables[0].Rows[0]["ASIGNADO1"].ToString().Equals("S"))
                    btnAsigna1.Visible = false;
                else
                    btnAsigna1.Visible = true;
                */
                //OKMessageBox1.ShowMessage("Se Grabo Exitosamente...");
            }
            else
            {
                OKMessageBox1.ShowMessage(sError);
                return;
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Exception : " + ex);
            return;
        }
    }
    void GuardarProductos()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            string sPVError;
            if ((new clsConfTransacciones(objGen)).GrabarDatosP_INSERT_PRODUCTOS(lblAccionProducto.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue.ToString(),
                                                                                 txtCodigo.Text, txtDescripcion.Text,ddlEstadoProductos.SelectedValue,"1","300",out sMensaje, out sPVError, out sError))
            {
                if (sError.Length == 0)
                {
                    if (sPVError.Trim().Length == 0)
                    {
                        CargarProductosAsignados();
                        Productos();
                        OKMessageBox1.ShowMessage(sMensaje);

                        if (lblAccionProducto.Text == "GRABAR")
                        {
                            Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "GRABAR_MANT_PRODUCTOS");
                        }
                        else
                        {
                            Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR_MANT_PRODUCTOS");
                        }
                    }
                    else
                        OKMessageBox1.ShowMessage(sPVError);
                }
                else
                {
                    OKMessageBox1.ShowMessage("ERROR1 :  GUARDAR PRODUCTO " + sError);
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("ERROR2 : GUARDAR PRODUCTOS " + sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Exception : GUARDAR PRODUCTO " + ex);
        }
    }

    void Limpiar()
    {
        foreach (Control c in Panel15.Controls)
        {
            if (c is TextBox)
            {
                ((TextBox)c).Text = "";
                
            }
        }
    }

    void GuardarInteres()
    {
        try
        {          
            if ((new clsConfTransacciones((objGeneral)Session["servidor"])).GrabarInteres(lblAccionTI.Text,((objUsario)Session["usuarios"]).SCodigoUser,txtManIntCodRango.Text, txtManIntRanIni.Text, txtManIntRanFin.Text, txtManIntTipo.Text,ddlManIntPeriodicidad.SelectedValue.ToString(),
                                                                                           txtManIntFecVigIni.Text, txtManIntBasCal1.Text, txtManIntBasCal2.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, lblCodProducto.Text, lblCodCapta.Text,
                                                                                           lblCodTipInt.Text, txtManIntTasa.Text, ddlMoneda.SelectedValue.ToString(), txtManIntFecVigFin.Text, txtManIntRanIniTiem.Text, txtManIntRanFinTiem.Text,drCanal.SelectedValue,
                                                                                           out sMensaje,out sPVError, out sError))
            {
                if (sError.Length == 0)
                {
                    if (sPVError.Length == 0)
                    {
                        if (lblAccionTI.Text == "GRABAR")
                        {
                            Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "GRABAR_INTERES");
                        }
                        else
                        {
                            Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR_INTERES");
                        }
                        OKMessageBox1.ShowMessage(sMensaje);

                        grdTipoInteres_SelectedIndexChanged(null, null);
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sPVError);
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("ERROR 1: GRABAR ELIMINAR INTERES..." + sError);
                }                
            }
            else
            {
                OKMessageBox1.ShowMessage("ERROR 2: GRABAR ELIMINAR INTERES..." + sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Exception : GRABAR ELIMINAR INTERES" + ex);
        }
    }

    void GuardarEliminarCapitalizacion()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            string sCodDev, sMensaje;
            if ((new clsConfTransacciones(objGen)).GrabarDatosP_INGRESO_CONF_CAPITA_CAPTA(lblAccionCapitalizacion.Text, ((objUsario)Session["usuarios"]).SCodigoUser,txtCodigoManCapita.Text, lblCodProducto.Text, lblCodCapta.Text, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                ddlMoneda.SelectedValue.ToString(), ddlTipoManCapita.SelectedValue.ToString(), txtValorManCapita.Text, ddlPeriManCapita.SelectedValue.ToString(),
                                                                                txtFormaProcesoManCapita.Text, out sCodDev, out sMensaje, out sPVError, out sError))
            {
                if (sError.Length == 0)
                {
                    if (sPVError.Length == 0)
                    {
                        txtCodigoManCapita.Text = sCodDev;
                        DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosP_SELECCIONA_CONF_CAPITALIZA(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue.ToString(), lblCodProducto.Text, lblCodCapta.Text, "", out sError);
                        if (sError.Length != 0)
                        {
                            OKMessageBox1.ShowMessage("ERROR : CARGAR DATOS CAPITALIZACIÓN " + sError);
                            return;
                        }
                        grdSeleCapta.DataSource = dt.Tables[0];
                        grdSeleCapta.DataBind();

                        if (lblAccionCapitalizacion.Text == "GRABAR")
                        {
                            Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "GRABAR_MANT_CAPITALIZACION");
                        }
                        else
                        {
                            Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR_MANT_CAPITALIZACION");
                        }

                        OKMessageBox1.ShowMessage(sMensaje);

                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sPVError);
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("ERROR1 : GRABAR ELIMINAR CAPITALIZACIÓN" + sError);
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("ERROR2 : GRABAR ELIMINAR CAPITALIZACIÓN" + sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Exception : GRABAR ELIMINAR CAPITALIZACIÓN " + ex);
        }
    }

    void GuardarEliminarTransacciones()
    {
        if (txtValTransaccion.Text == "" || txtValTransaccion.Text == null) { txtValTransaccion.Text = "0"; }
        try
        {
            if (txtCodigoTran.Text.Length != 0 && txtDescripcionTran.Text.Length != 0 && txtAbreviado.Text.Length != 0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                string sPVError;
                if ((new clsConfTransacciones(objGen)).GrabarDatosP_INSERT_CONCEPTOSTRANSAC(lblAccionTransa.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp,
                    ddlMoneda.SelectedValue.ToString(), lblCodProducto.Text, lblCodTran.Text,
                    txtCodigoTran.Text, txtDescripcionTran.Text, ddlVisualiza.SelectedValue.ToString(),
                    txtAbreviado.Text, ddlAfectaCaja.SelectedValue.ToString(), ddlContabiliza.SelectedValue.ToString(),
                    ddlIdTransa.SelectedValue.ToString(), txtValTransaccion.Text, out sMensaje, out sPVError, out sError))
                    if (sError.Length == 0)
                    {
                        if (sPVError.Trim().Length == 0)
                        {
                            DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosP_SELECCIONA_CONCEPTOSTRANSAC(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue.ToString(), lblCodProducto.Text, lblCodTran.Text, "", "0", out sError);
                            if (sError.Length == 0)
                            {
                                grdConcepto.DataSource = dt.Tables[0];
                                grdConcepto.DataBind();

                                if (lblAccionTransa.Text != "ELIMINAR")
                                {
                                    string sCodigoConcepto = txtCodigoTran.Text;
                                    dt = (new clsConfTransacciones(objGen)).CargarDatosP_SELECCIONA_CONCEPTOSTRANSAC(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue.ToString(), lblCodProducto.Text, lblCodTran.Text, sCodigoConcepto, "0", out sError);
                                    if (sError.Length == 0)
                                    {
                                        txtCodigoTran.Text = dt.Tables[0].Rows[0]["codigo_concepto"].ToString();
                                        txtDescripcionTran.Text = dt.Tables[0].Rows[0]["descripcion"].ToString();
                                        txtAbreviado.Text = dt.Tables[0].Rows[0]["abreviado"].ToString();
                                        ddlVisualiza.SelectedValue = dt.Tables[0].Rows[0]["visualiza"].ToString();
                                        ddlContabiliza.SelectedValue = dt.Tables[0].Rows[0]["contabiliza"].ToString();
                                        ddlAfectaCaja.SelectedValue = dt.Tables[0].Rows[0]["afecta_caja"].ToString();
                                        ddlIdTransa.SelectedValue = dt.Tables[0].Rows[0]["ID_TRANSA"].ToString();
                                        txtValTransaccion.Text = dt.Tables[0].Rows[0]["VALOR_TRANSA"].ToString();

                                        if (lblAccionTransa.Text == "GRABAR")
                                        {
                                            Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "GRABAR_MANT_TRANSACCIONES");
                                        }
                                        else
                                        {
                                            Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR_MANT_TRANSACCIONES");
                                        }

                                        OKMessageBox1.ShowMessage(sMensaje);
                                    }
                                    else
                                    {
                                        OKMessageBox1.ShowMessage(sError);
                                    }
                                }
                                else
                                {
                                    OKMessageBox1.ShowMessage(sMensaje);
                                }
                            }
                            else
                            {
                                OKMessageBox1.ShowMessage(sError);
                            }
                        }
                        else
                            OKMessageBox1.ShowMessage(sPVError);
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("ERROR1 : GUARDAR ELIMINAR TRANSACCIONES " + sError);
                    }

                else
                {
                    OKMessageBox1.ShowMessage("ERROR1 : GUARDAR ELIMINAR TRANSACCIONES " + sError);
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Los Datos no Estan Completos...");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Exception : GUARDAR ELIMINAR TRANSACCIONES" + ex);
        }
    }

    void CopiarDatos()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            for (int i = 0; i < grdConceptoTransa.Rows.Count; i++)
            {

                if (((CheckBox)grdConceptoTransa.Rows[i].FindControl("chkSelecciona")).Checked)
                {
                    string sPVError;
                    if ((new clsConfTransacciones(objGen)).GrabarDatosP_INSERT_CONCEPTOSTRANSAC(lblAccionCopiar.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue.ToString(), lblCodProducto.Text, lblCodTran.Text,
                                                                                                        ((Label)grdConceptoTransa.Rows[i].FindControl("lblCodConcepGRDTRAN")).Text, ((Label)grdConceptoTransa.Rows[i].FindControl("lblDesConcepGRDTRAN")).Text,
                                                                                                        ((Label)grdConceptoTransa.Rows[i].FindControl("lblVisuaConcepGRDTRAN")).Text, ((Label)grdConceptoTransa.Rows[i].FindControl("lblAbreConcepGRDTRAN")).Text,
                                                                                                        ((Label)grdConceptoTransa.Rows[i].FindControl("lblAfecCajaConcepGRDTRAN")).Text, ((Label)grdConceptoTransa.Rows[i].FindControl("lblContaConcepGRDTRAN")).Text,
                                                                                                        ((Label)grdConceptoTransa.Rows[i].FindControl("lblIDTranConcepGRDTRAN")).Text, ((Label)grdConceptoTransa.Rows[i].FindControl("lblVALORTranConcepGRDTRAN")).Text,
                                                                                                        out sMensaje, out sPVError, out sError))
                    {

                        if (sError.Length == 0)
                        {
                            if (sPVError.Length == 0)
                            {
                                Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "COPIAR_DATOS");
                                OKMessageBox1.ShowMessage(sMensaje);
                            }
                            else
                            {
                                OKMessageBox1.ShowMessage(sPVError);
                                return;
                            }
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage("ERROR1 : COPIAR DATOS : " + sError);
                            return;
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("ERROR2 : COPIAR DATOS : " + sError);
                        return;
                    }

                }
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Exception : COPIAR DATOS " + ex);
            return;
        }

        try
        {
            DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosP_SELECCIONA_CONCEPTOSTRANSAC(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ddlMoneda.SelectedValue, lblCodProducto.Text, lblCodTran.Text, "", "0", out sError);
            if (sError.Length == 0)
            {
                grdConcepto.DataSource = dt.Tables[0];
                grdConcepto.DataBind();
                //OKMessageBox1.ShowMessage("Los Registros se Copiaron Exitosamente...");
            }
            else
            {
                OKMessageBox1.ShowMessage(sError);
                return;
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
            return;
        }
    }
    
    protected void ddlMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        Productos();
    }
    protected void grdProducto_SelectedIndexChanged(object sender, EventArgs e)
    {
            objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            
            lblCodProducto.Text = ((Label)grdProducto.SelectedRow.FindControl("lblCodigoProGRD")).Text;//grdProducto.Rows[e.RowIndex].Cells["CODIGO_PRODUCTO"].Value.ToString();

            DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosP_SELECCIONA_TRANSACCIONES(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue.ToString(), lblCodProducto.Text, out sError);
            if (sError.Length == 0)
            {
                grdTransacciones.DataSource = dt.Tables[0];
                grdTransacciones.DataBind();

                TabContainer4.ActiveTabIndex = 1;                
            }
            else
            {
                OKMessageBox1.ShowMessage(sError);
            }

            //DataGridViewCellEventArgs grd = new DataGridViewCellEventArgs(0, 0);
            //grdTransacciones_CellClick(null, grd);
        }
        catch(Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }

        try
        {
            DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosP_SELECCIONA_PARAM_CAPTA(((objUsario)Session["usuarios"]).SCodigoEmp, lblCodProducto.Text, ddlMoneda.SelectedValue.ToString(), out sError);
            if (sError.Length == 0)
            {
                grdCaptaciones.DataSource = dt.Tables[0];
                grdCaptaciones.DataBind();
                pnlConcepto.Visible = false;

                TabContainer2.Tabs[0].Visible = false;
                TabContainer2.Tabs[1].Visible = false;
                TabContainer2.Tabs[2].Visible = false;
                
                TabContainer3.Tabs[0].Visible = false;
                TabContainer3.Tabs[1].Visible = false;
                TabContainer3.Tabs[2].Visible = false;
                TabContainer3.Tabs[3].Visible = false;


            }
            else
            {
                OKMessageBox1.ShowMessage(sError);
            }
            //grdCaptaciones_CellClick(null, grd);
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }
    }
    protected void grdTransacciones_SelectedIndexChanged(object sender, EventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            //string sCodigoProd = grdProducto.Rows[grdProducto.CurrentCell.RowIndex].Cells["CODIGO_PRODUCTO"].Value.ToString();
            //string sCodigoTrans = grdTransacciones.Rows[e.RowIndex].Cells["codigo_transaccion"].Value.ToString();
            lblCodTran.Text = ((Label)grdTransacciones.SelectedRow.FindControl("lblCodigoTranGRD")).Text;
            DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosP_SELECCIONA_CONCEPTOSTRANSAC(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue.ToString(), lblCodProducto.Text, lblCodTran.Text, "", "0", out sError);
            if (sError.Length == 0)
            {
                grdConcepto.DataSource = dt.Tables[0];
                grdConcepto.DataBind();
                pnlConcepto.Visible = true;
                TabContainer2.Tabs[0].Visible = true;
                TabContainer3.Tabs[0].Visible = true;
                //TabContainer3.Tabs[1].Visible = true;

                TabContainer2.Tabs[1].Visible = false;
                TabContainer2.Tabs[2].Visible = false;

                TabContainer3.Tabs[1].Visible = true;
                TabContainer3.Tabs[2].Visible = false;
                TabContainer3.Tabs[3].Visible = false;

                TabContainer2.ActiveTabIndex = 0;
                TabContainer3.ActiveTabIndex = 0;               
            }
            else
            {
                OKMessageBox1.ShowMessage(sError);
            }
        }
        catch(Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }
    }
    protected void grdCaptaciones_SelectedIndexChanged(object sender, EventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            //string sCodigoProd = grdProducto.Rows[grdProducto.CurrentCell.RowIndex].Cells["CODIGO_PRODUCTO"].Value.ToString();
            //string sCodigoCapta = grdCaptaciones.Rows[e.RowIndex].Cells["codigo_capta_vista"].Value.ToString();
            lblCodCapta.Text = ((Label)grdCaptaciones.SelectedRow.FindControl("lblCodCapVisGRD")).Text;
            if (lblCodCapta.Text.Equals("1"))
            {
                DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosP_SELECCIONA_TIPOS_INTERES(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue.ToString(), lblCodProducto.Text, lblCodCapta.Text, out sError);
                if (sError.Length == 0)
                {
                    grdTipoInteres.DataSource = dt.Tables[0];
                    grdTipoInteres.DataBind();
                    
                    TabContainer2.Tabs[0].Visible = false;
                    TabContainer2.Tabs[2].Visible = false;

                    TabContainer3.Tabs[0].Visible = false;
                    TabContainer3.Tabs[1].Visible = false;
                    TabContainer3.Tabs[2].Visible = false;

                    TabContainer2.Tabs[1].Visible = true;
                    TabContainer2.ActiveTabIndex = 1;

                    TabContainer3.Tabs[3].Visible = true;
                    TabContainer3.ActiveTabIndex = 3;                    
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError);
                }
               
            }
            if (lblCodCapta.Text.Equals("2"))
            {
                DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosP_SELECCIONA_CONF_CAPITALIZA(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue.ToString(), lblCodProducto.Text, lblCodCapta.Text, "", out sError);
                if (sError.Length == 0)
                {
                    grdSeleCapta.DataSource = dt.Tables[0];
                    grdSeleCapta.DataBind();

                    TabContainer2.Tabs[0].Visible = false;
                    TabContainer2.Tabs[1].Visible = false;

                    TabContainer2.Tabs[2].Visible = true;
                    TabContainer2.ActiveTabIndex = 2;

                    TabContainer3.Tabs[0].Visible = false;
                    TabContainer3.Tabs[1].Visible = false;
                    TabContainer3.Tabs[3].Visible = false;

                    TabContainer3.Tabs[2].Visible = true;                    
                    TabContainer3.ActiveTabIndex = 2;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError);
                }
            }
            if (lblCodCapta.Text.Equals("3"))
            {
                //tabPage2.Parent = null;
                //tabPage3.Parent = null;               

                /*TabContainer2.Tabs[1].Visible = false;
                TabContainer2.Tabs[2].Visible = false;

                TabContainer3.Tabs[2].Visible = false;
                TabContainer3.Tabs[3].Visible = false;
                TabContainer3.ActiveTabIndex = 0;*/

                TabContainer2.Tabs[0].Visible = false;
                TabContainer2.Tabs[1].Visible = false;
                TabContainer2.Tabs[2].Visible = false;               

                TabContainer3.Tabs[0].Visible = false;
                TabContainer3.Tabs[1].Visible = false;
                TabContainer3.Tabs[2].Visible = false;
                TabContainer3.Tabs[3].Visible = false;

            }
            if (lblCodCapta.Text.Equals("4"))
            {
                //tabPage2.Parent = null;
                //tabPage3.Parent = null;

                /*TabContainer2.Tabs[1].Visible = false;
                TabContainer2.Tabs[2].Visible = false;

                TabContainer3.Tabs[2].Visible = false;
                TabContainer3.Tabs[3].Visible = false;
                TabContainer3.ActiveTabIndex = 0;*/

                TabContainer2.Tabs[0].Visible = false;
                TabContainer2.Tabs[1].Visible = false;
                TabContainer2.Tabs[2].Visible = false;

                TabContainer3.Tabs[0].Visible = false;
                TabContainer3.Tabs[1].Visible = false;
                TabContainer3.Tabs[2].Visible = false;
                TabContainer3.Tabs[3].Visible = false;
            }
            //tabControl1.Refresh();
        }
        catch(Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }
    }
    
    protected void rbSelecciona_CheckedChanged(object sender, EventArgs e)
    {
        lblCodTipInt.Text = null;
        for (int i = 0; i < grdTipoInteres.Rows.Count; i++)
        {
            
            if (((RadioButton)grdTipoInteres.Rows[i].FindControl("rbSelecciona")).Checked)
            {
                lblCodTipInt.Text = ((Label)grdTipoInteres.Rows[i].FindControl("lblCodTipInteGRD")).Text;
                SINOMessageBox1.ShowMessage("Esta Seguro de Cambiar de Estado se Eliminar lo Anterior");        
            }
            else
            {                                       
            }
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        DataSet dt = null; 
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            if ((new clsConfTransacciones(objGen)).GrabarDatosP_ACTUALIZA_TIPOS_INTERES(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue.ToString(),
                                                                                        lblCodProducto.Text, lblCodCapta.Text, lblCodTipInt.Text, out sError))
            {
                dt = (new clsConfTransacciones(objGen)).CargarDatosP_SELECCIONA_TIPOS_INTERES(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue.ToString(), lblCodProducto.Text, lblCodCapta.Text, out sError);
                grdTipoInteres.DataSource = dt.Tables[0];
                grdTipoInteres.DataBind();
                
                OKMessageBox1.ShowMessage("Se Realizo el Cambio Exitosamente...");
            }
            else
            {
                OKMessageBox1.ShowMessage("ERROR..." + sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }        
    }

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        ModalPopupExtender5.Show();         
    }

    void omb_SI3ButtonPressed(object sender, EventArgs args)
    {
        if (txtCodigoTran.Text.Length != 0 && txtDescripcionTran.Text.Length != 0 && txtAbreviado.Text.Length != 0)
        {
            lblAccionTransa.Text = null;
            lblAccionTransa.Text = "ELIMINAR";
            GuardarEliminarTransacciones();

            btnNuevaTran_Click(null, null);
        }
        else
        {
            OKMessageBox1.ShowMessage("No se ha Seleccionado Ningun Registro para la Eliminación...");
        }
    }

    void omb_SI4ButtonPressed(object sender, EventArgs args)
    {
        if (txtCodigoManCapita.Text.Length != 0 && txtValorManCapita.Text.Length != 0 && txtFormaProcesoManCapita.Text.Length != 0)
        {
            lblAccionCapitalizacion.Text = null;
            lblAccionCapitalizacion.Text = "ELIMINAR";
            GuardarEliminarCapitalizacion();

            btnNuevoManCapita_Click(null, null);
        }
        else
        {
            OKMessageBox1.ShowMessage("No se ha Seleccionado Ningun Registro para la Eliminación...");
        }
    }

    void omb_SI5ButtonPressed(object sender, EventArgs args)
    {
        if (txtManIntCodRango.Text.Length != 0 && txtManIntRanIni.Text.Length != 0 && txtManIntRanFin.Text.Length != 0
            && txtManIntTipo.Text.Length != 0 && txtManIntFecVigIni.Text.Length != 0 && txtManIntFecVigFin.Text.Length != 0
            && txtManIntBasCal1.Text.Length != 0 && txtManIntBasCal2.Text.Length != 0 && txtManIntTasa.Text.Length != 0
            && txtManIntRanIniTiem.Text.Length != 0 && txtManIntRanFinTiem.Text.Length != 0)
        {
            lblAccionTI.Text = null;
            lblAccionTI.Text = "ELIMINAR";
            GuardarInteres();

            btnNuevoManInteres_Click(null, null);
        }
        else
        {
            OKMessageBox1.ShowMessage("No se ha Seleccionado Ningun Registro para la Eliminación...");
        }
    }

    protected void grdTipoInteres_SelectedIndexChanged(object sender, EventArgs e)
    {
        //string sCodigoProd = grdProducto.Rows[grdProducto.CurrentCell.RowIndex].Cells["CODIGO_PRODUCTO"].Value.ToString();
        //string sCodigoCapta = grdCaptaciones.Rows[grdCaptaciones.CurrentCell.RowIndex].Cells["codigo_capta_vista"].Value.ToString();
        //string sCodigo = grdTipoInteres.Rows[e.RowIndex].Cells["codigo_tip_int_capta_vista"].Value.ToString();
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            lblCodTipInt.Text = ((Label)grdTipoInteres.SelectedRow.FindControl("lblCodTipInteGRD")).Text;

            DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosP_SELECCIONA_CONF_INTERES(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue.ToString(), lblCodProducto.Text, lblCodCapta.Text, lblCodTipInt.Text, "", out sError);
            if (sError.Length == 0)
            {
                grdConfInt.DataSource = dt.Tables[0];
                grdConfInt.DataBind();


                TabContainer2.Tabs[0].Visible = false;
                TabContainer2.Tabs[2].Visible = false;

                TabContainer3.Tabs[0].Visible = false;
                TabContainer3.Tabs[1].Visible = false;
                TabContainer3.Tabs[2].Visible = false;

                TabContainer2.Tabs[1].Visible = true;
                TabContainer2.ActiveTabIndex = 1;

                TabContainer3.Tabs[3].Visible = true;
                TabContainer3.ActiveTabIndex = 3;



            }
            else
            {
                OKMessageBox1.ShowMessage(sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }
       
    }
    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        txtCodigo.Text = null;
        txtDescripcion.Text = null;

        btnEliminarProductos.Enabled = false;

        lblAccionProducto.Text = null;
    }
    protected void btnGrabar_Click(object sender, EventArgs e)
    {
        if (txtCodigo.Text.Length != 0 && txtDescripcion.Text.Length != 0)
        {
            lblAccionProducto.Text = null;
            lblAccionProducto.Text = "GRABAR";
            GuardarProductos();

            btnEliminarProductos.Enabled = false;
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar el CODIGO y DESCRIPCIÓN...");
        }
    }
    protected void grdDatos_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            //string sCodigoProducto = grdDatos.Rows[grdDatos.CurrentCell.RowIndex].Cells["CODIGO_PRODUCTO"].Value.ToString();
            objGeneral objGen = (objGeneral)Session["servidor"];
            lblCodProMan.Text = ((Label)grdDatos.SelectedRow.FindControl("lblCodigoProdGRD")).Text;
            DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosP_SELECCIONA_PRODUCTOS(((objUsario)Session["usuarios"]).SCodigoEmp,ddlMoneda.SelectedValue.ToString(), lblCodProMan.Text, out sError);
            if (sError.Length == 0)
            {
                TabContainer1.ActiveTabIndex = 1;
                txtCodigo.Text = dt.Tables[0].Rows[0]["CODIGO_PRODUCTO"].ToString();
                txtDescripcion.Text = dt.Tables[0].Rows[0]["DESCRIPCION"].ToString();
                ddlEstadoProductos.SelectedValue= dt.Tables[0].Rows[0]["ESTADO"].ToString();
                /*if (dt.Tables[0].Rows[0]["ASIGNADO"].ToString().Equals("S"))
                    btnAsignar.Visible = false;
                else
                    btnAsignar.Visible = true;
                if (dt.Tables[0].Rows[0]["ASIGNADO1"].ToString().Equals("S"))
                    btnAsigna1.Visible = false;
                else
                    btnAsigna1.Visible = true;*/
                btnEliminarProductos.Enabled = true;
            }
            else
            {
                OKMessageBox1.ShowMessage("ERROR..." + sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }
    }
    
    protected void btnNuevaTran_Click(object sender, EventArgs e)
    {
        txtCodigoTran.Text = "";
        txtDescripcionTran.Text = "";
        txtAbreviado.Text = "";
        ddlAfectaCaja.SelectedIndex = 0;
        ddlContabiliza.SelectedIndex = 0;
        ddlVisualiza.SelectedIndex = 0;
        ddlIdTransa.SelectedIndex = 0;
        txtValTransaccion.Text = "0";

        lblAccionTransa.Text = null;

        btnEliManTran.Enabled = false;
    }
    protected void btnGuardarTran_Click(object sender, EventArgs e)
    {
        if (txtCodigoTran.Text.Length != 0 && txtDescripcionTran.Text.Length != 0 && txtAbreviado.Text.Length != 0)
        {
            lblAccionTransa.Text = null;
            lblAccionTransa.Text = "GRABAR";
            GuardarEliminarTransacciones();
            btnEliManTran.Enabled = false;
        }
        else
        {
            OKMessageBox1.ShowMessage("Los Datos no estan Completos...");
        }
    }
    protected void grdConcepto_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            lblCodConcepto.Text = ((Label)grdConcepto.SelectedRow.FindControl("lblCodConTranGRD")).Text;
            DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosP_SELECCIONA_CONCEPTOSTRANSAC(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue.ToString(), lblCodProducto.Text, lblCodTran.Text, lblCodConcepto.Text, "0",out sError);
            if (sError.Length == 0)
            {
                txtCodigoTran.Text = dt.Tables[0].Rows[0]["codigo_concepto"].ToString();
                txtDescripcionTran.Text = dt.Tables[0].Rows[0]["descripcion"].ToString();
                txtAbreviado.Text = dt.Tables[0].Rows[0]["abreviado"].ToString();
                ddlVisualiza.SelectedValue = dt.Tables[0].Rows[0]["visualiza"].ToString();
                ddlContabiliza.SelectedValue = dt.Tables[0].Rows[0]["contabiliza"].ToString();
                ddlAfectaCaja.SelectedValue = dt.Tables[0].Rows[0]["afecta_caja"].ToString();
                ddlIdTransa.SelectedValue = dt.Tables[0].Rows[0]["ID_TRANSA"].ToString();
                txtValTransaccion.Text = dt.Tables[0].Rows[0]["VALOR_TRANSA"].ToString();

                TabContainer3.ActiveTabIndex = 0;

                btnEliManTran.Enabled = true;
            }
            else
            {
                OKMessageBox1.ShowMessage(sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }
    }
    protected void grdProductoTransa_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            lblCodProTransa.Text = ((Label)grdProductoTransa.SelectedRow.FindControl("lblCodGRDTRAN")).Text;
            DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosP_SELECCIONA_TRANSACCIONES(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue.ToString(), lblCodProTransa.Text, out sError);
            if (sError.Length == 0)
            {
                grdTransaccionesTransa.DataSource = dt.Tables[0];
                grdTransaccionesTransa.DataBind();

                TabContainer2.ActiveTabIndex = 0;
                //DataGridViewCellEventArgs grd = new DataGridViewCellEventArgs(0, 0);
                //grdTransacciones_CellClick(null, grd);
            }
            else
            {
                OKMessageBox1.ShowMessage(sError);
            }
        }
        catch(Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }
    }
    protected void grdTransaccionesTransa_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            //string sCodigoProd = grdProducto.Rows[grdProducto.CurrentCell.RowIndex].Cells["CODIGO_PRODUCTO"].Value.ToString();
            //string sCodigoTrans = grdTransacciones.Rows[e.RowIndex].Cells["codigo_transaccion"].Value.ToString();
            objGeneral objGen = (objGeneral)Session["servidor"];
            lblCodTransaccionTransa.Text = ((Label)grdTransaccionesTransa.SelectedRow.FindControl("lblCodTranGRDTRAN")).Text;
            DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosP_SELECCIONA_CONCEPTOSTRANSAC(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue.ToString(), lblCodProTransa.Text, lblCodTransaccionTransa.Text, "", "0", out sError);
            if (sError.Length == 0)
            {
                grdConceptoTransa.DataSource = dt.Tables[0];
                grdConceptoTransa.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage(sError);
            }

        }
        catch(Exception ex) 
        {
            OKMessageBox1.ShowMessage("" + ex);
        }
    }

    protected void chkSelecciona_CheckedChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < grdConceptoTransa.Rows.Count; i++)
        {
            if (((CheckBox)grdConceptoTransa.Rows[i].FindControl("chkSelecciona")).Checked)
            {
                btnCopiar.Visible = true;
                return;
            }
            else
            {
                btnCopiar.Visible = false;
            }
        }
    }

    protected void btnCopiar_Click(object sender, EventArgs e)
    {
        lblAccionCopiar.Text = null;
        lblAccionCopiar.Text = "GRABAR";
        CopiarDatos();
    }
    protected void btnNuevoManCapita_Click(object sender, EventArgs e)
    {
        txtCodigoManCapita.Text = "NEW";
        ddlTipoManCapita.SelectedIndex = 0;
        txtValorManCapita.Text = "";
        ddlPeriManCapita.SelectedIndex = 0;
        txtFormaProcesoManCapita.Text = "";

        lblAccionCapitalizacion.Text = null;
        btnEliManCapita.Enabled = false;
    }
    protected void btnGuardarManCapita_Click(object sender, EventArgs e)
    {
        if (txtCodigoManCapita.Text.Length != 0 && txtValorManCapita.Text.Length != 0 && txtFormaProcesoManCapita.Text.Length != 0)
        {
            lblAccionCapitalizacion.Text = null;
            lblAccionCapitalizacion.Text = "GRABAR";
            GuardarEliminarCapitalizacion();

            btnEliManCapita.Enabled = false;
        }
        else
        {
            OKMessageBox1.ShowMessage("Los Datos no estan Completos...");
        }
    }
    protected void grdSeleCapta_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            //string sCodigo = grdSeleCapta.Rows[e.RowIndex].Cells["codigo_para_capitaliza"].Value.ToString();
            objGeneral objGen = (objGeneral)Session["servidor"];
            lblCodManCapita.Text = ((Label)grdSeleCapta.SelectedRow.FindControl("lblCodCapiGRD")).Text;
            DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosP_SELECCIONA_CONF_CAPITALIZA(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue.ToString(), lblCodProducto.Text, lblCodCapta.Text, lblCodManCapita.Text, out sError);
            if (sError.Length == 0)
            {
                txtCodigoManCapita.Text = dt.Tables[0].Rows[0]["codigo_para_capitaliza"].ToString();
                ddlTipoManCapita.SelectedValue = dt.Tables[0].Rows[0]["tipo_proceso"].ToString();
                txtValorManCapita.Text = dt.Tables[0].Rows[0]["valor"].ToString();
                ddlPeriManCapita.SelectedValue = dt.Tables[0].Rows[0]["periodicidad"].ToString();
                txtFormaProcesoManCapita.Text = dt.Tables[0].Rows[0]["forma_proceso"].ToString();

                btnEliManCapita.Enabled = true;
            }
            else
            {
                OKMessageBox1.ShowMessage(sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }
    }
    protected void grdConfInt_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            txtManIntRanIni.Text = ((Label)grdConfInt.SelectedRow.FindControl("lblRanInicialGRD")).Text;
            txtManIntRanFin.Text = ((Label)grdConfInt.SelectedRow.FindControl("lblRanFinalGRD")).Text;
            txtManIntTipo.Text = ((Label)grdConfInt.SelectedRow.FindControl("lblTipoGRD")).Text;
            ddlManIntPeriodicidad.SelectedValue = ((Label)grdConfInt.SelectedRow.FindControl("lblPerioGRD")).Text;
            txtManIntFecVigIni.Text = ((Label)grdConfInt.SelectedRow.FindControl("lblFecVigIniGRD")).Text;
            txtManIntFecVigFin.Text = ((Label)grdConfInt.SelectedRow.FindControl("lblFecVigFinGRD")).Text;
            txtManIntBasCal1.Text = ((Label)grdConfInt.SelectedRow.FindControl("lblBaseCal1GRD")).Text;
            txtManIntBasCal2.Text = ((Label)grdConfInt.SelectedRow.FindControl("lblBaseCal2GRD")).Text;
            txtManIntTasa.Text = ((Label)grdConfInt.SelectedRow.FindControl("lblTasaGRD")).Text;
            txtManIntRanIniTiem.Text = ((Label)grdConfInt.SelectedRow.FindControl("lblRanIniTiemGRD")).Text;
            txtManIntRanFinTiem.Text = ((Label)grdConfInt.SelectedRow.FindControl("lblRanFinTiemGRD")).Text;
            txtManIntCodRango.Text = ((Label)grdConfInt.SelectedRow.FindControl("lblCodRanGRD")).Text;

            btnEliManTasaInte.Enabled = true;
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }

    }
    protected void btnNuevoManInteres_Click(object sender, EventArgs e)
    {
        Limpiar();
        txtManIntCodRango.Text = "NEW";
        txtManIntTipo.Text = "P";
        ddlManIntPeriodicidad.SelectedIndex = 0;

        lblAccionTI.Text = null;
        btnEliManTasaInte.Enabled = false;
    }

    protected void btnGuardarManInteres_Click(object sender, EventArgs e)
    {
        if (txtManIntCodRango.Text.Length != 0 && txtManIntRanIni.Text.Length != 0 && txtManIntRanFin.Text.Length != 0
            && txtManIntTipo.Text.Length != 0 && txtManIntFecVigIni.Text.Length != 0 && txtManIntFecVigFin.Text.Length != 0
            && txtManIntBasCal1.Text.Length != 0 && txtManIntBasCal2.Text.Length != 0 && txtManIntTasa.Text.Length != 0
            && txtManIntRanIniTiem.Text.Length != 0 && txtManIntRanFinTiem.Text.Length != 0)
        {
            lblAccionTI.Text = null;
            lblAccionTI.Text = "GRABAR";
            GuardarInteres();

            btnNuevoManInteres_Click(null, null);
            btnEliManTasaInte.Enabled = false;

        }
        else
        {
            OKMessageBox1.ShowMessage("Los Datos no estan Completos...");
        }
    }
    
    protected void btnEliManTran_Click(object sender, EventArgs e)
    {
        SINOMessageBox3.ShowMessage("Esta Seguro de Eliminar el Registro","CONCEPTO TRANSACCIÓN");        
    }
    protected void btnEliManCapita_Click(object sender, EventArgs e)
    {
        SINOMessageBox4.ShowMessage("Esta Seguro de Eliminar el Registro","CONF. CAPITALIZACIÓN");        
    }
    protected void btnEliManTasaInte_Click(object sender, EventArgs e)
    {
        SINOMessageBox5.ShowMessage("Esta Seguro de Eliminar el Registro","TIPO INTERES");        
    }
    protected void btnEliminarProductos_Click(object sender, EventArgs e)
    {
        SINOMessageBox2.ShowMessage("Esta Seguro de Eliminar el Producto", "PRODUCTOS");        
    }

    protected void btnSalirIngreClave_Click(object sender, EventArgs e)
    {
        lblMensajeError.Text = null;
        txtClaveElimina.Text = null;
    }
    protected void btnEliminarClaProductos_Click(object sender, EventArgs e)
    {
        if (txtClaveElimina.Text != "VIMASISTEM")
        {
            lblMensajeError.ForeColor = System.Drawing.Color.Red;
            lblMensajeError.Text = "La Clave No es Correcta...";
            ModalPopupExtender5.Show();            
        }
        else
        {
            if (txtCodigo.Text.Length != 0 && txtDescripcion.Text.Length != 0)
            {
                lblAccionProducto.Text = null;
                lblAccionProducto.Text = "ELIMINAR";
                GuardarProductos();
            }
            else
            {
                OKMessageBox1.ShowMessage("No se ha Seleccionado Ningun Producto para la Eliminación...");
            }
        }
    }
}