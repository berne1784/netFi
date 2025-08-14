using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using System.Collections.Specialized;
using CapaDeValidacion;
//using Microsoft.Reporting.WebForms;

public partial class Default3 : System.Web.UI.Page
{
    /// <summary>
    /// //Autor: JCHACHO.
    /// </summary>  
    /// 


    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "reimpresionLibretaPopUP";

    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);
        
        OKCartolaCabecera.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(ombCartolaCabecera_OkButtonPressed);
        OKCartolaCara1.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(ombCartolaCara1_OkButtonPressed);
        OKCartolaCara2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(ombCartolaCara2_OkButtonPressed);


         if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
         if (!IsPostBack)
         {
             recargaCuenta();

             objUsario objUse = (objUsario)Session["usuarios"];
             objGeneral objGen = (objGeneral)Session["servidor"];
             DataSet dti = (new clsInformacion(objGen)).CargarMonedaTipo(objUse.SCodigoEmp, out sError);
             cmbMoneda.DataSource = dti.Tables[0];
             cmbMoneda.DataTextField = "descripcion_moneda";
             cmbMoneda.DataValueField = "CODIGO_MONEDA";
             cmbMoneda.DataBind();
             cmbMoneda_TextChanged(null, null);

             DataSet dtj = (new clsInformacion(objGen)).CargarProducto(objUse.SCodigoUser, txtMoneda0.Text, "1", objUse.SCodigoEmp, out sError);
             cmbProducto.DataSource = dtj.Tables[0];
             cmbProducto.DataTextField = "DESCRIPCION";
             cmbProducto.DataValueField = "CODIGO_PRODUCTO";
             cmbProducto.DataBind();
             cmbProducto_TextChanged(null, null);

             txtCuenta2.Attributes.Add("readonly", "readonly");
             txtOriCuenta1.Attributes.Add("readonly", "readonly");
             txtOriCuenta2.Attributes.Add("readonly", "readonly");
             txtOriCuenta3.Attributes.Add("readonly", "readonly");
             txtOriCuenta4.Attributes.Add("readonly", "readonly");
             txtNumLibreta.Attributes.Add("readonly", "readonly");
             txtNumeroCliente.Attributes.Add("readonly", "readonly");
             txtCliente.Attributes.Add("readonly", "readonly");
             txtId.Attributes.Add("readonly", "readonly");
             txtSinomCuen.Attributes.Add("readonly", "readonly");
             txtBenefCuenta.Attributes.Add("readonly", "readonly");
             txtCedulaBenef.Attributes.Add("readonly", "readonly");
             txtEstadoCu.Attributes.Add("readonly", "readonly");
             txtEstadoCu2.Attributes.Add("readonly", "readonly");

             cmdImprimir.Enabled = false;

             txtCuenta1.Focus();
         }
    }

    #region carga Combos y más

    protected void txtMoneda0_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbMoneda.SelectedValue = txtMoneda0.Text;
            cargaCuenta();
        }
        catch
        {           
            txtMoneda0.Focus();
        }
    }

    protected void cmbMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            txtMoneda0.Text = cmbMoneda.SelectedValue.ToString();
            cargaCuenta();
            
        }
        catch
        {            
            txtMoneda0.Focus();
        }
    }

    protected void cmbProducto_TextChanged(object sender, EventArgs e)
    {
        try
        {
            txtProducto.Text = cmbProducto.SelectedValue.ToString();
            cargaCuenta();
        }
        catch
        {
            txtProducto.Focus();
        }
    }

    protected void txtProducto_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbProducto.SelectedValue = txtProducto.Text;
            cargaCuenta();
        }
        catch
        {
            txtProducto.Focus();
        }
    }


    #endregion

      

    protected void Button1_Click(object sender, EventArgs e)
    {
        //string sPVError;
        //objUsario objUse = (objUsario)Session["usuarios"];
        //objGeneral objGen = (objGeneral)Session["servidor"];

        //ttabla1.Visible = true;
        //ttabla2.Visible = true;
        //Panel2.Visible = true;

        //DataSet dt1 = (new clsInformacion(objGen)).cargarSocioAhorro(objUse.SCodigoEmp, txtMoneda0.Text, "1", txtCliente.Text, out sError);

        //txtNumeroCuenta.Text = dt1.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString();
        ////txtCliente.Text = dt1.Tables[0].Rows[0]["NOMBRES"].ToString();
        //txtId.Text = dt1.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();

        //DataSet dt = (new clsInformacion(objGen)).CargarConceptosTRX(objUse.SCodigoUser, txtProducto.Text, txtMoneda0.Text, "1", cmbCodigoTRX.SelectedValue.ToString(), objUse.SCodigoEmp, out sError);
        //cmbConceptoTRX.DataTextField = "descripcion";
        //cmbConceptoTRX.DataValueField = "codigo_concepto";
        //cmbConceptoTRX.DataSource = dt.Tables[0];
        //cmbConceptoTRX.DataBind();
        //cmbConceptoTRX_SelectedIndexChanged(null, null);

        ////carga cuentas
        //dt1 = (new clsInformacion(objGen)).cargarCuentasSocioAhorro(objUse.SCodigoEmp, txtMoneda0.Text, txtNumeroCuenta.Text, out sError, out sPVError);
        //grdCuentasSocio.DataSource = dt1.Tables[0];
        //grdCuentasSocio.DataBind();

        //for (int i = 0; i < grdCuentasSocio.Rows.Count; i++)
        //{
        //    if (grdCuentasSocio.Rows[i].Cells[2].Text.Equals("AHORRO PROGRAMADO"))
        //    {
        //        DropDownList box2 = (DropDownList)grdCuentasSocio.Rows[i].Cells[6].FindControl("ddlCuentaDC");
        //        box2.SelectedIndex = 2;
        //        break;
        //    }
        //}
        ////carga datos contrato
        //dt1 = (new clsInformacion(objGen)).cargarActividadProducto(objUse.SCodigoEmp, txtMoneda0.Text, out sError);
        //ddlPeriodo.DataSource = dt1.Tables[1];
        //ddlPeriodo.DataTextField = "DESCRIPCION";
        //ddlPeriodo.DataValueField = "CODIGO";
        //ddlPeriodo.DataBind();

        //dpFInicial.CalendarDate = System.DateTime.Now;
        //calcular1();

        ////carga Ahorros anteriores si los tiene el socio

        //dt1 = null;
        //dt1 = (new clsInformacion(objGen)).seleccionaAhorroProgramado(objUse.SCodigoEmp, txtNumeroCuenta.Text, out sError);
        //grdListaAhorros.DataSource = dt1.Tables[0];
        //grdListaAhorros.DataBind();
        //cmdBuscaTrans.Attributes.Remove("style");
        //cmdEliminaAhorroP.Attributes.Remove("style");

        //cmdVerAmortiza.Attributes.Remove("style");
        //cmdGrabaTrans.Attributes.Remove("style");

        //blanco();
    }

   

    private void cargaCuenta()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt1 = (new clsInformacion(objGen)).devuelveCabeceraReimp(objUse.SCodigoEmp, txtMoneda0.Text, "1", txtProducto.Text, txtCuenta1.Text, out sError);
            DataTable dt = dt1.Tables[0];

            txtCuenta2.Text = dt.Rows[0][0].ToString();
            txtOriCuenta1.Text = dt.Rows[0][1].ToString();
            txtOriCuenta2.Text = dt.Rows[0][2].ToString();
            txtOriCuenta3.Text = dt.Rows[0][3].ToString();
            txtOriCuenta4.Text = dt.Rows[0][4].ToString();

            txtNumLibreta.Text = dt.Rows[0][10].ToString();
            txtNumeroCliente.Text = dt.Rows[0][5].ToString();
            txtCliente.Text = dt.Rows[0][6].ToString();
            txtId.Text = dt.Rows[0][7].ToString();
            txtSinomCuen.Text = txtCuenta1.Text;
            txtBenefCuenta.Text = dt.Rows[0][8].ToString();
            txtCedulaBenef.Text = dt.Rows[0][9].ToString();
            txtEstadoCu.Text = dt.Rows[0][11].ToString();
            txtEstadoCu2.Text = dt.Rows[0][12].ToString();

            cmdImprimir.Enabled = true;

            DataSet dt2 = (new clsInformacion(objGen)).devuelveMovimientosReimp(objUse.SCodigoEmp, txtMoneda0.Text, txtProducto.Text, txtCuenta1.Text, txtNumLibreta.Text, out sError);
            grdTransaCheq.DataSource = dt2.Tables[0];
            grdTransaCheq.DataBind();
            grdTransaCheq.Focus();

        }
        catch (Exception ex)
        {
            txtCuenta2.Text = "No encontrado";
            
            txtOriCuenta1.Text = "";
            txtOriCuenta2.Text = "";
            txtOriCuenta3.Text = "";
            txtOriCuenta4.Text = "";

            txtNumLibreta.Text = "";
            txtNumeroCliente.Text = "";
            txtCliente.Text = "";
            txtId.Text = "";
            txtSinomCuen.Text = "";
            txtBenefCuenta.Text = "";
            txtCedulaBenef.Text = "";
            txtEstadoCu.Text = "";
            txtEstadoCu2.Text = "";

            grdTransaCheq.DataSource = null;
            grdTransaCheq.DataBind();
        }
    }

    protected void txtCuenta1_TextChanged(object sender, EventArgs e)
    {
        cargaCuenta();
    }

    protected void cmdImprimir_Click(object sender, EventArgs e)
    {//valida q va a imprimir

        int ii = 0;
        int ff = 0;
        int ast = 0;
        int uu = 0;

        for (int i = 0; i < grdTransaCheq.Rows.Count; i++)
        {
            TextBox box2 = (TextBox)grdTransaCheq.Rows[i].FindControl("txtImpLinea");
            string sx = box2.Text.ToUpper();

            if (sx.Trim().Equals("I"))
                ii++;
            else if (sx.Trim().Equals("F"))
                ff++;
            else if (sx.Trim().Equals("*"))
                ast++;
            else if (sx.Trim().Equals("U"))
                uu++;
        }

        if ((ii == 0) && (ff == 0) && (ast == 0) && (uu == 0))
            OKMessageBox1.ShowMessage("Debe elegir una opción de impresión...", "Atención");
        else
        {
            if ((uu > 1) || (ii > 1) || (ff > 1) || (ast > 1))
                OKMessageBox1.ShowMessage("No se puede imprimir, hay un Indicador repetido", "Atención");
            else
            {
                SINOMessageBox1.ShowMessage("¿Desea Re-imprimir con estos parámetros?");       
                //imprimir();
            }
        }
        
    }

    private void imprimir()
    {





        //string sMensaje = "";
        //objUsario objUse = (objUsario)Session["usuarios"];
        //objGeneral objGen = (objGeneral)Session["servidor"];

        //sError = "";

        //for (int i = 0; i < grdTransaCheq.Rows.Count; i++)
        //{
        //    if (grdTransaCheq.Rows[0].Cells[9].Text.Trim().Length != 0)
        //    {
        //        DataSet dt1 = (new clsTransaccion(objGen)).DevuelveReimpresion(objUse.SCodigoEmp, txtMoneda0.Text, txtNumeroCliente.Text, txtProducto.Text, txtCuenta1.Text, objUse.SCodigoUser, txtNumLibreta.Text,
        //            grdTransaCheq.Rows[i].Cells[8].Text, grdTransaCheq.Rows[0].Cells[9].Text.ToUpper(), i.ToString(), out sMensaje, out sError);
        //        DataTable dt = dt1.Tables[0];                       
                
        //        if (sError.Trim().Length != 0)
        //        {
        //            OKMessageBox1.ShowMessage(sError, "Atención");
        //            break;
        //        }

        //        //txtCedulaFir.Text = dt.Rows[i][7].ToString();
        //        //txtNombresFir.Text = dt.Rows[i][8].ToString();
        //    }           
        //}
        //if (sError.Trim().Length == 0)
        //{
        //    SINOMessageBox1.ShowMessage("Transacción Correcta, ¿Desea imprimir?");            
        //    cmdImprimir.Enabled = false;
        //}
        //else
        //{
        //    OKMessageBox1.ShowMessage(sError);
        //}

    }


    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sPV_Error;
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        string sComodinIn = "";
        string sNumLineaIn = "";
        string sComodinFi = "";
        string sNumLineaFi = "";
        string sMensaje = "";
        bool comenzo = false;

        for (int i = 0; i < grdTransaCheq.Rows.Count; i++)
        {
            TextBox box2 = (TextBox)grdTransaCheq.Rows[i].FindControl("txtImpLinea");
            string sx = box2.Text.ToUpper();

            if (sx.Trim().Equals("I"))
            {
                sComodinIn = "I";
                sNumLineaIn = i.ToString();
                comenzo = true;
            }
            else if (sx.Trim().Equals("F"))
            {
                if (comenzo)
                {
                    sComodinFi = "F";
                    sNumLineaFi = i.ToString();
                    comenzo = false;
                }
                else
                    break;
            }
            else if (sx.Trim().Equals("*"))
            {
                sComodinIn = "*";
                sNumLineaIn = i.ToString();
                sComodinFi = "";
                sNumLineaFi = "0";
                break;
            }
            else if (sx.Trim().Equals("U"))
            {
                sComodinIn = "U";
                sNumLineaIn = i.ToString();
                sComodinFi = "";
                sNumLineaFi = "0";
                break;
            }
        }

        if (!comenzo)
        {
            DataSet dt = (new clsTransaccion(objGen)).DevuelveReimpresion(objUse.SCodigoEmp, txtMoneda0.Text, txtNumeroCliente.Text, txtProducto.Text, txtCuenta1.Text, objUse.SCodigoUser, txtNumLibreta.Text,
                 txtNumLibreta.Text, sComodinIn, sNumLineaIn, sComodinFi, sNumLineaFi, out sMensaje, out sPV_Error,out sError);

            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    lblMensaje.Text = sMensaje;
                    ViewState["cartola"] = dt;
                    if (dt.Tables[0].Rows.Count > 0)
                        OKCartolaCabecera.ShowMessage("Imprimir la Cabecera de la Cartola Preparar", "Cartola");
                    else
                    {
                        if (dt.Tables[1].Rows.Count > 0)
                            OKCartolaCara1.ShowMessage("Imprimir la Cara uno de la Cartola Preparar", "Cartola");
                        else
                            if (dt.Tables[2].Rows.Count > 0)
                            OKCartolaCara2.ShowMessage("Imprimir la Cara dos de la Cartola Preparar", "Cartola");
                        else
                        {
                            if (sMensaje.Trim().Length > 0)
                            {
                                OKMessageBox1.ShowMessage(lblMensaje.Text, "Cartola");
                            }
                        }
                    }
                }
                else
                {
                    

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DEVUELVE REIMPRESION", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DEVUELVE REIMPRESION");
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
            
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DEVUELVE REIMPRESION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DEVUELVE REIMPRESION");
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
            OKMessageBox1.ShowMessage("Los parámetros de impresión están mal colocados", "Atención");
    }

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {//Otra transacción

    }

    void ombCartolaCabecera_OkButtonPressed(object sender, EventArgs args)
    {   
        DataSet dt = (DataSet)ViewState["cartola"];
        objUsario obj = (objUsario)Session["usuarios"];

        string sParametros = "{tipo=CABE^impresora=" + obj.SImpresora + "^empresa=" + obj.SCodigoEmp + "^moneda=" + txtMoneda0.Text + "^tipocliente=" + txtProducto.Text +
                       "^producto=" + txtProducto.Text + "^numcuenta=" + txtCuenta1.Text + "^numlibreta=" + txtNumLibreta.Text + "^usuario=" + obj.SCodigoUser + "}";

        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:ImpReporte('http://192.168.1.5:8084/WebReport/ReimpLibreta?parametros=" + sParametros + "');</script>", false);

        if (dt.Tables[2].Rows.Count > 0)
            OKCartolaCara2.ShowMessage("Imprimir la Cara dos de la Cartola Preparar", "Cartola");        
    }

    void ombCartolaCara2_OkButtonPressed(object sender, EventArgs args)
    {
        DataSet dt = (DataSet)ViewState["cartola"];
        objUsario obj = (objUsario)Session["usuarios"];
        string sParametros = "{tipo=DOS^impresora=" + obj.SImpresora + "^empresa=" + obj.SCodigoEmp + "^moneda=" + txtMoneda0.Text + "^tipocliente=" + txtProducto.Text +
                        "^producto=" + txtProducto.Text + "^numcuenta=" + txtCuenta1.Text + "^numlibreta=" + txtNumLibreta.Text + "^usuario=" + obj.SCodigoUser + "}";

        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:ImpReporte('http://192.168.1.5:8080/WebReport/ReimpLibreta?parametros=" + sParametros + "');</script>", false);
        if (lblMensaje.Text.Trim().Length != 0)
            OKMessageBox1.ShowMessage(lblMensaje.Text, "Cartola");
        
    }

    void ombCartolaCara1_OkButtonPressed(object sender, EventArgs args)
    {        
        DataSet dt = (DataSet)ViewState["cartola"];
        objUsario obj = (objUsario)Session["usuarios"];
        string sParametros = "{tipo=UNO^impresora=" + obj.SImpresora + "^empresa=" + obj.SCodigoEmp + "^moneda=" + txtMoneda0.Text + "^tipocliente=" + txtProducto.Text +
                        "^producto=" + txtProducto.Text + "^numcuenta=" + txtCuenta1.Text + "^numlibreta=" + txtNumLibreta.Text + "^usuario=" + obj.SCodigoUser + "}";
        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:ImpReporte('http://192.168.1.5:8080/WebReport/ReimpLibreta?parametros=" + sParametros + "');</script>", false);

        if (dt.Tables[2].Rows.Count > 0)
            OKCartolaCara2.ShowMessage("Impremir la Cara dos de la Cartola Preparar", "Cartola");
       
    }


    private void recargaCuenta()
    {
        string sProd, sMoneda, sTipoPersona, sCuenta;
        try
        {
            sProd = Request["producto"].ToString();
            sMoneda = Request["moneda"].ToString();
            sTipoPersona = Request["tipopersona"].ToString();
            sCuenta = Request["cuenta"].ToString();
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            txtProducto.Text = sProd;
            txtCuenta1.Text = sCuenta;
            Button1_Click(null, null);
        }
        catch { }

    }
    

    
}