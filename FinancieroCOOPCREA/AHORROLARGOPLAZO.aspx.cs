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
using Neodynamic.SDK.Web;  ////////////////////////
using System.Web.UI.WebControls.WebParts;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html;
using iTextSharp.text.xml;
using iTextSharp.text.html.simpleparser;
using System.IO;
using System.Diagnostics;
using System.ComponentModel;
using System.Text;
using System.Configuration;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Xml;
using System.Net;
using System.Data.SqlClient;
using CapaDeDatosCaja;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    /// <summary>
    /// ////AUTOR: J.CHACHO
    /// </summary>
    string sError, sLicitud, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "C7_F_CAJ05_ALP";
    protected void Page_Load(object sender, EventArgs e)
    {
        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb2_OkButtonPressed);
        OKMessageBox3.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb3_OkButtonPressed);

        preparaImpresionNeo();

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dti = (new clsInformacion(objGen)).CargarMonedaTipo(objUse.SCodigoEmp, out sError);
            cmbMoneda.DataSource = dti.Tables[0];
            cmbMoneda.DataTextField = "descripcion_moneda";
            cmbMoneda.DataValueField = "CODIGO_MONEDA";
            cmbMoneda.DataBind();
            cmbMoneda_TextChanged(null, null);

            txtMoneda0.Text = "1";
            txtMoneda0_TextChanged(null, null);

            dpFecha.CalendarDate = System.DateTime.Now;

            try
            {
                dti = (new clsInformacion(objGen)).cargarActividadProducto(objUse.SCodigoEmp, txtMoneda0.Text, out sError);
                cmbProducto.DataTextField = "PRODUCTO";
                cmbProducto.DataValueField = "CODIGO_PRODUCTO";
                txtProducto.Text = dti.Tables[0].Rows[0]["CODIGO_PRODUCTO"].ToString();
                cmbProducto.DataSource = dti.Tables[0];
                cmbProducto.DataBind();
                cmbMoneda_SelectedIndexChanged(null, null);
                
                cmbProducto_SelectedIndexChanged(null, null);
            }
            catch
            {

            }

            SetInitialRow();

            btnVerTabla.Enabled = false;
            ActivarBotones(false);

            txtCliente.Attributes.Add("readonly", "readonly");
            ddlAhorro1.Focus();

            ttabla1.Visible = false;
            ttabla2.Visible = false;
            Panel2.Visible = false;
            timprime.Visible = false;

            txtCuotas.Attributes.Add("style", "TEXT-ALIGN: right");
            txtAporteMin.Attributes.Add("style", "TEXT-ALIGN: right");
            txtInteres.Attributes.Add("style", "TEXT-ALIGN: right");
            txtDias1Pago.Attributes.Add("style", "TEXT-ALIGN: right");
            txtDiasAtraso.Attributes.Add("style", "TEXT-ALIGN: right");
            Lbetiquetaestado.Visible = false;
            Lbestado.Visible = false;
            lblValorDebita.Text = "";
            lblCuentaAhorroVista.Text = "";
        }
    }

    private void omb3_OkButtonPressed(object sender, EventArgs args)
    {
        Iframe2.Attributes.Add("src", "Impresiones/rptImprConcep.aspx?sNumC=" + lblCuentaAhorroVista.Text + "&sProd=" + lblCodProdAhoVista.Text + "&sMod=1"  + "&sCodSocio=" + txtNumeroCuenta.Text + "&sSaldoTransa=" + txtAporteMin.Text + "&sConcepto=" + "AHO" + "&sCodTransa=AHO.PROGRAMADO");
        ModalPopupExtenderLICIFONDOS.Show();

    }

    private void omb2_OkButtonPressed(object sender, EventArgs args)
    {
        try
        {
            string sNumCut, sCodProd, sProdAhorrVista, sDeb;
            //for (int i = 0; i < grdCuentasSocio.Rows.Count; i++)
            //{
            //    DropDownList dl = (DropDownList)grdCuentasSocio.Rows[i].Cells[5].FindControl("ddlCuentaDC");

            //    if (grdCuentasSocio.Rows[i].Cells[1].Text.Trim().Equals("AHORROS A LA VISTA") && dl.Text.Equals("Debitar"))
            //    {
            //        //sCodProd = ((TextBox)grdCuentasSocio.Rows[i].FindControl("txtCodProd")).Text;
            //        lblCuentaAhorroVista.Text = grdCuentasSocio.Rows[i].Cells[0].Text;
            //        //sProdAhorrVista = ((TextBox)grdCuentasSocio.Rows[i].FindControl("txtCodProd")).Text;
            //    }
            //}

            for (int i = 0; i < grdCuentasSocio.Rows.Count; i++)
            {
                sDeb = ((DropDownList)grdCuentasSocio.Rows[i].FindControl("ddlCuentaDC")).Text;
                sCodProd = grdCuentasSocio.Rows[i].Cells[1].Text;
                if (sDeb == "Debitar" && sCodProd == "1")
                {
                    lblCuentaAhorroVista.Text = grdCuentasSocio.Rows[i].Cells[0].Text;
                    lblCodProdAhoVista.Text = grdCuentasSocio.Rows[i].Cells[1].Text;
                }
            }



            string sPV_Error;

            DataSet d = ((new clsCaja((objGeneral)Session["servidor"])).LicitudFondos(txtNumeroCuenta.Text, lblCodProdAhoVista.Text, txtMoneda0.Text, lblCuentaAhorroVista.Text,
                                                                                         ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                         ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                         System.DateTime.Now.ToString("MM"), ((objUsario)Session["usuarios"]).SCodigoPer, "AHO.PROGRAMADO",
                                                                                         out sLicitud, out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (sLicitud == "S")
                    {
                        OKMessageBox3.ShowMessage("Tiene Licitud de Fondos...", "ATENCIÓN");
                    }
                }
                else
                {
                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LICITUD DE FONDOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LICITUD DE FONDOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LICITUD DE FONDOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LICITUD DE FONDOS");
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LICITUD DE FONDOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LICITUD DE FONDOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ActivarBotones(bool TrueFalse)
    {
        cmdImprime.Enabled = TrueFalse;
        cmdBuscaTrans.Enabled = TrueFalse;
        cmdEliminaAhorroP.Enabled = TrueFalse;
        cmdVerAmortiza.Enabled = TrueFalse;
        cmdGrabaTrans.Enabled = TrueFalse;
        cmdpdf.Enabled = TrueFalse;
    }


    protected void txtProducto_SelectedIndexChanged(object sender, EventArgs e)
    {
        cmbProducto.SelectedValue = txtProducto.Text;
    }

    protected void txtProducto_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbProducto.SelectedValue = txtProducto.Text;
            cmbProducto_SelectedIndexChanged(null, null);
            txtProducto.Focus();
        }
        catch
        {
            txtProducto.Focus();
        }
    }
    protected void txtNumeroCuenta_TextChanged(object sender, EventArgs e)
    {//busca por numero de cuenta
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt1 = (new clsInformacion(objGen)).devuelveSocioAhorroCodigo(objUse.SCodigoEmp, txtMoneda0.Text, "1",txtNumeroCuenta.Text, out sError);
            DataTable td = dt1.Tables[0];
            txtCliente.Text = td.Rows[0][0].ToString();
            Button1_Click(null, null);
            btnBuscaSocio.Focus();
        }
        catch
        {
            txtCliente.Text = "No existe cliente";
        }
    }

    protected void cmbProducto_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            txtProducto.Text = cmbProducto.SelectedValue;
            if (txtProducto.Text.Trim().Length == 0)
                Response.Redirect("~/Default2.aspx");
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt = (new clsInformacion(objGen)).CargarCodigoTRX(objUse.SCodigoUser, txtProducto.Text, txtMoneda0.Text, "1", objUse.SCodigoEmp, out sError);
            cmbCodigoTRX.DataTextField = "descripcion";
            cmbCodigoTRX.DataValueField = "codigo_transaccion";
            cmbCodigoTRX.DataSource = dt.Tables[0];
            cmbCodigoTRX.DataBind();
            cmbCodigoTRX_SelectedIndexChanged(null, null);
            btnBuscaSocio.Visible = true;

            dt = (new clsInformacion(objGen)).cargarActividadProducto(objUse.SCodigoEmp, txtMoneda0.Text, out sError);

            cmbMoneda.DataTextField = "descripcion_moneda";
            cmbMoneda.DataValueField = "CODIGO_MONEDA";
            cmbMoneda.DataBind();
            cmbMoneda_TextChanged(null, null);

            ddlAhorro1.Text = dt.Tables[0].Rows[0]["CODIGO_AHORRO_PROG"].ToString();
            ddlAhorro2.DataSource = dt.Tables[0];
            ddlAhorro2.DataTextField = "NOMBRE_PRODUCTO";
            ddlAhorro2.DataValueField = "CODIGO_AHORRO_PROG";

            ddlAhorro1.DataBind();
            ddlAhorro2.DataBind();
        }
        catch (Exception ex)
        {
            /*(new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR ASCTIVIDAD PRODUCTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR ACTIVIDAD PRODUCTO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }*/
        }
    }

    protected void cmbCodigoTRX_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoTRX.Text = cmbCodigoTRX.SelectedValue.ToString();
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet dt = (new clsInformacion(objGen)).CargarConceptosTRX(objUse.SCodigoUser, txtProducto.Text, txtMoneda0.Text, "1", cmbCodigoTRX.SelectedValue.ToString(), objUse.SCodigoEmp, out sError);
        cmbConceptoTRX.DataTextField = "descripcion";
        cmbConceptoTRX.DataValueField = "codigo_concepto";
        cmbConceptoTRX.DataSource = dt.Tables[0];
        cmbConceptoTRX.DataBind();
        cmbConceptoTRX_SelectedIndexChanged(null, null);
    }

    protected void cmbConceptoTRX_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtConceptoTRX.Text = cmbConceptoTRX.SelectedValue.ToString();
        //txtConceptoTRX_TextChanged(null, null);
    }

    protected void txtConceptoTRX_TextChanged(object sender, EventArgs e)
    {
        cmbConceptoTRX.SelectedValue = txtConceptoTRX.Text;
    }    

    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            string sPVError;
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            //DataSet dt1 = (new clsInformacion(objGen)).cargarSocioAhorro(objUse.SCodigoEmp, txtMoneda0.Text, "1", txtCliente.Text, out sError);
            DataSet dt1 = (new clsInformacion(objGen)).devuelveSocioAhorroCodigo(objUse.SCodigoEmp, txtMoneda0.Text, "1", txtNumeroCuenta.Text, out sError);

            txtNumeroCuenta.Text = dt1.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString();
            txtCliente.Text = dt1.Tables[0].Rows[0]["NOMBRES"].ToString();
            txtId.Text = dt1.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();

            DataSet dt = (new clsInformacion(objGen)).CargarConceptosTRX(objUse.SCodigoUser, txtProducto.Text, txtMoneda0.Text, "1", cmbCodigoTRX.SelectedValue.ToString(), objUse.SCodigoEmp, out sError);
            cmbConceptoTRX.DataTextField = "descripcion";
            cmbConceptoTRX.DataValueField = "codigo_concepto";
            cmbConceptoTRX.DataSource = dt.Tables[0];
            cmbConceptoTRX.DataBind();
            cmbConceptoTRX_SelectedIndexChanged(null, null);

            //carga cuentas
            dt1 = (new clsInformacion(objGen)).cargarCuentasSocioAhorro(objUse.SCodigoEmp, txtMoneda0.Text, txtNumeroCuenta.Text, out sError, out sPVError);

            grdCuentasSocio.DataSource = dt1.Tables[0];
            grdCuentasSocio.DataBind();

            for (int i = 0; i < dt1.Tables[0].Rows.Count; i++)
            {
                if (dt1.Tables[0].Rows[i]["NOMBRE_PRODUCTO"].ToString().Trim().Equals("AHORROS A LA VISTA") )
                {
                    lblCuentaAhorroVista.Text = dt1.Tables[0].Rows[i]["cuen_numero_cuenta"].ToString().Trim();
                }
            }

            for (int i = 0; i < grdCuentasSocio.Rows.Count; i++)
            {
                if (grdCuentasSocio.Rows[i].Cells[2].Text.Equals("AHORRO PROGRAMADO"))
                {
                    DropDownList box2 = (DropDownList)grdCuentasSocio.Rows[i].Cells[6].FindControl("ddlCuentaDC");
                    box2.SelectedIndex = 2;
                    break;
                }
            }
            //carga datos contrato
            dt1 = (new clsInformacion(objGen)).cargarActividadProducto(objUse.SCodigoEmp, txtMoneda0.Text, out sError);
            ddlPeriodo.DataSource = dt1.Tables[1];
            ddlPeriodo.DataTextField = "DESCRIPCION";
            ddlPeriodo.DataValueField = "CODIGO";
            ddlPeriodo.DataBind();

            dpFInicial.CalendarDate = System.DateTime.Now;
            calcular1();

            //carga Ahorros anteriores si los tiene el socio

            dt1 = null;
            dt1 = (new clsInformacion(objGen)).seleccionaAhorroProgramado(objUse.SCodigoEmp, txtNumeroCuenta.Text, out sError);
            grdListaAhorros.DataSource = dt1.Tables[0];
            grdListaAhorros.DataBind();

            ActivarBotones(true);
            
            blanco();

            ttabla1.Visible = true;
            ttabla2.Visible = true;
            Panel2.Visible = true;
            timprime.Visible = true;

            if (sPVError.Length != 0)
            {
        
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : SELECCIONA AHORRO PROGRAMADO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : SELECCIONA AHORRO PROGRAMADO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch
        {
            OKMessageBox1.ShowMessage("No se han Hallado datos que mostrar para este socio.");
        }
    }

    private void calcular1()
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        string sTas, sAtras;

        Boolean b = (new clsInformacion(objGen)).cargarTasaInteres(objUse.SCodigoEmp, txtMoneda0.Text, cmbProducto.SelectedItem.Value, ddlAhorro1.Text,
            ddlPeriodo.Text, txtCuotas.Text, txtAporteMin.Text, out sTas, out sAtras, out sError);
        if (b && sError.Trim().Length == 0)
        {
            if (sTas.Trim().Length == 0)
                sTas = "0";
            txtInteres.Text = sTas;
            if (sAtras.Trim().Length == 0)
                sAtras = "0";
            txtDiasAtraso.Text = sAtras;
        }
        else
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR TABLA DE AMORTIZACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR TABLA DE AMORTIZACIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    [System.Web.Services.WebMethodAttribute(), System.Web.Script.Services.ScriptMethodAttribute()]
    public static string GetDynamicContent(string contextKey)
    {
        return default(string);
    }

    protected void ddlPeriodo_SelectedIndexChanged(object sender, EventArgs e)
    {
        calcular1();
    }
    protected void txtCuotas_TextChanged(object sender, EventArgs e)
    {
        calcular1();
    }
    protected void txtAporteMin_TextChanged(object sender, EventArgs e)
    {
        calcular1();
    }
    protected void txtDias1Pago_TextChanged(object sender, EventArgs e)
    {
        calcular1();
    }
    protected void dpFInicial_DateChanged(object sender, DatePickerControl.DateChangedEventArgs e)
    {
        calcular1();
    }
   
    protected void cmdVerAmortiza_Click(object sender, EventArgs e)
    {//EN REALIDAD GENERA
        if (cmdVerAmortiza.Enabled)
        {
            try
            {
                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet dt1 = (new clsInformacion(objGen)).generaAmortizacion(objUse.SCodigoEmp, txtMoneda0.Text, objUse.SCodigoUser, txtProducto.Text, ddlAhorro1.Text, ddlPeriodo.Text,
                       txtCuotas.Text, txtAporteMin.Text, txtDias1Pago.Text, txtInteres.Text, out sError);
                if (sError.Length == 0)
                {
                    grdAmortiza.DataSource = dt1.Tables[0];
                    grdAmortiza.DataBind();

                    btnVerTabla.Enabled = true;

                    OKMessageBox1.ShowMessage("La tabla se generó exitosamente...");
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR TABLA DE AMORTIZACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR TABLA DE AMORTIZACIÓN");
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
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

             
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR TABLA DE AMORTIZACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR TABLA DE AMORTIZACIÓN");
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
    private DataTable revierte(GridView GridView1, int especial)
    {//$#%#"&%
        DataTable dt = new DataTable();

        // add the columns to the datatable            
        if (GridView1.HeaderRow != null)
        {
            for (int i = 0; i < GridView1.HeaderRow.Cells.Count; i++)
            {
                dt.Columns.Add(GridView1.HeaderRow.Cells[i].Text);
            }
        }

        int j = 0;
        //  add each of the data rows to the table
        foreach (GridViewRow row in GridView1.Rows)
        {
            DataRow dr;
            dr = dt.NewRow();

            if (especial == 0)
            {

                for (int i = 0; i < row.Cells.Count; i++)
                {
                    dr[i] = row.Cells[i].Text.Replace("&nbsp;", "");
                }
            }
            else if (especial == 1)//beneficiarios
            {
                TextBox box2 = (TextBox)GridView1.Rows[j].Cells[1].FindControl("txtCedulaBene");
                TextBox box3 = (TextBox)GridView1.Rows[j].Cells[2].FindControl("txtApellidoBene");
                TextBox box4 = (TextBox)GridView1.Rows[j].Cells[3].FindControl("txtNombreBene");
                TextBox box5 = (TextBox)GridView1.Rows[j].Cells[4].FindControl("txtParentesco");
                if (box2.Text.Length != 0 && box3.Text.Length != 0 && box4.Text.Length != 0 && box5.Text.Length != 0)
                {//controla columna en clsinfo
                    dr[0] = j.ToString();
                    dr[1] = box2.Text;
                    dr[2] = box3.Text;
                    dr[3] = box4.Text;
                    dr[4] = box5.Text;
                }
                else
                {
                    dt.Rows.Add(dr);
                    return dt;
                }
                j++;
            }
            else if (especial == 2)
            {//SOCIOS
                for (int i = 0; i < row.Cells.Count - 1; i++)
                {
                    dr[i] = row.Cells[i].Text.Replace("&nbsp;", "");
                }
                DropDownList box2 = (DropDownList)GridView1.Rows[j].Cells[6].FindControl("ddlCuentaDC");
                dr[6] = box2.Text;
                j++;
            }

            dt.Rows.Add(dr);
        }

        //  add the footer row to the table
        if (GridView1.FooterRow != null)
        {
            DataRow dr;
            dr = dt.NewRow();

            for (int i = 0; i < GridView1.FooterRow.Cells.Count; i++)
            {
                dr[i] = GridView1.FooterRow.Cells[i].Text.Replace("&nbsp;", "");
            }
            dt.Rows.Add(dr);
        }

        return dt;
    }
    protected void cmdGrabaTrans_Click(object sender, EventArgs e)
    {
        try
        {
            //if (!lblValorDebita.Text.Equals("--"))
            //{
            //    OKMessageBox1.ShowMessage("No se puede guardar el ahorro programado debido a que ha seleccionado la Cta a Debitar.");
            //    return;
            //}

            if (txtMoneda0.Text.Length == 0 || txtProducto.Text.Length == 0 || 
                txtCodigoTRX.Text.Length == 0 || txtConceptoTRX.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede guardar el ahorro programado debido a que la información no esta completa. Revisar los Datos Generales...");
                return;
            }

            if (txtNumeroCuenta.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Para guardar el ahorro programado tiene que ingresar el código del socio...");
                return;
            }

            //if (ddlCuentaDC. Length == 0)
            //{
            //    OKMessageBox1.ShowMessage("Para guardar el ahorro programado tiene que ingresar el código del socio...");
            //    return;
            //}
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            string ndeb = "1", sDeb, sCodProd;
            string sSecuencia, sEstado, sVError, sError;
            DataTable tAmorta, tBene, tCuen;

            tBene = revierte(grdBeneficiario, 1);
            tCuen = revierte(grdCuentasSocio, 2);

            if (chkDebito.Checked)
                ndeb = "1";
            else
                ndeb = "0";

            for (int i = 0; i < grdCuentasSocio.Rows.Count; i++)
            {
                sDeb = ((DropDownList)grdCuentasSocio.Rows[i].FindControl("ddlCuentaDC")).Text;
                sCodProd = grdCuentasSocio.Rows[i].Cells[1].Text;
                if (sDeb == "Acreditar" && sCodProd == "1")
                {
                    OKMessageBox1.ShowMessage("No se puede Acreditar a la Cuenta de Ahorros a la Vista. Verificar la Información....");
                    return;
                }
            }

            DataSet dt1 = (new clsInformacion(objGen)).generaAmortizacion(objUse.SCodigoEmp, txtMoneda0.Text, objUse.SCodigoUser, txtProducto.Text, ddlAhorro1.Text, ddlPeriodo.Text,
                   txtCuotas.Text, txtAporteMin.Text, txtDias1Pago.Text, txtInteres.Text, out sError);
            tAmorta = dt1.Tables[0];

            bool b = (new clsTransaccion(objGen)).grabarAhorroProgramado(objUse.SCodigoEmp, "1", "1", txtMoneda0.Text, txtProducto.Text, txtCodigoTRX.Text, txtConceptoTRX.Text,
                txtNumeroCuenta.Text, txtInteres.Text, txtCuotas.Text, ddlPeriodo.Text, txtAporteMin.Text, txtDias1Pago.Text, txtDiasAtraso.Text, ndeb, objUse.SCodigoUser,
                ddlAhorro1.Text, out sSecuencia, out sEstado, out sVError, out sError, tBene, tCuen, tAmorta);

            if (b && sVError.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("Transacción exitosa con el num. de secuencia: " + sSecuencia);
                //OKMessageBox2.ShowMessage("Transacción exitosa con el num. de secuencia: " + sSecuencia);

                txtSecuencia.Text = sSecuencia;
                cmdGrabaTrans.Enabled = false;
                grdBeneficiario.Enabled = false;

                dt1 = (new clsInformacion(objGen)).seleccionaAhorroProgramado(objUse.SCodigoEmp, txtNumeroCuenta.Text, out sError);
                grdListaAhorros.DataSource = dt1.Tables[0];
                grdListaAhorros.DataBind();
                blanco();
                cmdVerAmortiza.Enabled = false;
            }
            else
            {
                if (sVError.Trim().Length == 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR AHORRO PROGRAMADO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR AHORRO PROGRAMADO");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR AHORRO PROGRAMADO", sVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR AHORRO PROGRAMADO");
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

    
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR AHORRO PROGRAMADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR AHORRO PROGRAMADO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    #region grilla dinámica

    private void SetInitialRow()
    {
        DataTable dt = new DataTable();
        DataRow dr = null;

        //Define the Columns
        dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
        dt.Columns.Add(new DataColumn("Cédula", typeof(string)));
        dt.Columns.Add(new DataColumn("Apellidos", typeof(string)));
        dt.Columns.Add(new DataColumn("Nombres", typeof(string)));
        dt.Columns.Add(new DataColumn("parentesco", typeof(string)));

        //Add a Dummy Data on Initial Load
        dr = dt.NewRow();
        dr["RowNumber"] = 1;
        dt.Rows.Add(dr);

        //Store the DataTable in ViewState
        ViewState["CurrentTable"] = dt;
        //Bind the DataTable to the Grid
        grdBeneficiario.DataSource = dt;
        grdBeneficiario.DataBind();

    }

    private void AddNewRowToGrid()
    {

        if (ViewState["CurrentTable"] != null)
        {
            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
            DataRow drCurrentRow = null;

            if (dtCurrentTable.Rows.Count > 0)
            {
                drCurrentRow = dtCurrentTable.NewRow();
                drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                //add new row to DataTable
                dtCurrentTable.Rows.Add(drCurrentRow);
                //Store the current data to ViewState
                ViewState["CurrentTable"] = dtCurrentTable;

                for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
                {
                    //extract the DropDownList Selected Items
                    TextBox box2 = (TextBox)grdBeneficiario.Rows[i].Cells[1].FindControl("txtCedulaBene");
                    TextBox box3 = (TextBox)grdBeneficiario.Rows[i].Cells[2].FindControl("txtApellidoBene");
                    TextBox box4 = (TextBox)grdBeneficiario.Rows[i].Cells[3].FindControl("txtNombreBene");
                    TextBox box5 = (TextBox)grdBeneficiario.Rows[i].Cells[4].FindControl("txtParentesco");

                    // Update the DataRow with the DDL Selected Items
                    dtCurrentTable.Rows[i]["Cédula"] = box2.Text;
                    dtCurrentTable.Rows[i]["Apellidos"] = box3.Text;
                    dtCurrentTable.Rows[i]["Nombres"] = box4.Text;
                    dtCurrentTable.Rows[i]["parentesco"] = box5.Text;
                }

                //Rebind the Grid with the current data
                grdBeneficiario.DataSource = dtCurrentTable;
                grdBeneficiario.DataBind();
            }
        }
        else
        {
            Response.Write("vacio..");
        }

        //Set Previous Data on Postbacks
        SetPreviousData();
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
                    TextBox box2 = (TextBox)grdBeneficiario.Rows[i].Cells[1].FindControl("txtCedulaBene");
                    TextBox box3 = (TextBox)grdBeneficiario.Rows[i].Cells[2].FindControl("txtApellidoBene");
                    TextBox box4 = (TextBox)grdBeneficiario.Rows[i].Cells[3].FindControl("txtNombreBene");
                    TextBox box5 = (TextBox)grdBeneficiario.Rows[i].Cells[4].FindControl("txtParentesco");

                    if (i < dt.Rows.Count - 1)
                    {
                        box2.Text = dt.Rows[i]["Cédula"].ToString();
                        box3.Text = dt.Rows[i]["Apellidos"].ToString();
                        box4.Text = dt.Rows[i]["Nombres"].ToString();
                        box5.Text = dt.Rows[i]["parentesco"].ToString();
                    }

                    rowIndex++;
                }
            }
        }
    }

    protected void cmdNuevoRegistro_Click(object sender, EventArgs e)
    {
        string sCed = ((TextBox)grdBeneficiario.Rows[grdBeneficiario.Rows.Count - 1].FindControl("txtCedulaBene")).Text;
        string sBeneA = ((TextBox)grdBeneficiario.Rows[grdBeneficiario.Rows.Count - 1].FindControl("txtApellidoBene")).Text;
        string sBeneN = ((TextBox)grdBeneficiario.Rows[grdBeneficiario.Rows.Count - 1].FindControl("txtNombreBene")).Text;
        string sParen = ((TextBox)grdBeneficiario.Rows[grdBeneficiario.Rows.Count - 1].FindControl("txtParentesco")).Text;
        if (sBeneA.Trim().Length == 0 || sCed.Trim().Length == 0 || sParen.Trim().Length == 0 || sBeneN.Trim().Length == 0)
            return;
        AddNewRowToGrid();
    }

    #endregion
    protected void ddlCuentaDC_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ViewState["CurrentTable"] != null)
        {
            
            for (int i = 0; i < grdCuentasSocio.Rows.Count; i++)
            {
                DropDownList dl = (DropDownList)grdCuentasSocio.Rows[i].Cells[5].FindControl("ddlCuentaDC");
                if (dl.Text.Equals("Debitar"))
                {
                    lblCodCuentaAho.Text = grdCuentasSocio.Rows[i].Cells[0].Text;
                }

                if (!dl.Text.Equals("--"))
                {
                    if (grdCuentasSocio.Rows[i].Cells[1].Text.Trim().Equals("AHORRO PROGRAMADO") && dl.Text.Equals("Debitar"))
                    {
                        dl.Text = "--";
                        break;
                    }
                    for (int j = 0; j < grdCuentasSocio.Rows.Count; j++)
                    {
                        DropDownList dl0 = (DropDownList)grdCuentasSocio.Rows[j].Cells[5].FindControl("ddlCuentaDC");
                        if (!dl0.Text.Equals("--") && i != j)
                        {
                            if (dl.Text.Equals(dl0.Text))
                            {
                                dl.Text = "--";
                                break;
                            }
                        }
                    }
                }

                if (dl.Text.Equals("--"))
                {
                    lblValorDebita.Text = "--";
                }

                }
        }
    }
    protected void cmbMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            txtMoneda0.Text = cmbMoneda.SelectedValue.ToString();
            lblMenMoneda.Text = "";
        }
        catch
        {
            lblMenMoneda.Text = "No Existe la Moneda";
            txtMoneda0.Focus();
        }
    }
    protected void txtMoneda0_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbMoneda.SelectedValue = txtMoneda0.Text;
            lblMenMoneda.Text = "";
        }
        catch
        {
            lblMenMoneda.Text = "No Existe la Moneda";
            txtMoneda0.Focus();
        }
    }
    protected void ddlAhorro1_TextChanged(object sender, EventArgs e)
    {
        try
        {
            ddlAhorro2.SelectedValue = ddlAhorro1.Text;
        }
        catch { }
    }
    protected void ddlAhorro2_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlAhorro1.Text = ddlAhorro2.SelectedValue;
        txtNumeroCuenta.Focus();
    }
    protected void cmbMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            txtMoneda0.Text = cmbMoneda.SelectedValue.ToString();
            lblMenMoneda.Text = "";
        }
        catch
        {
            lblMenMoneda.Text = "No Existe la Moneda";
            txtMoneda0.Focus();
        }
    }

    protected void cmdEliminaAhorroP_Click(object sender, EventArgs e)
    {//de busqueda?
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        string sVError;

        bool b = (new clsTransaccion(objGen)).eliminaAhorroProgramado(objUse.SCodigoEmp, txtSecuencia.Text, out sVError, out sError);

        if (b)
        {
            OKMessageBox1.ShowMessage("Se ha eliminado el Ahorro Programado correctamente");
            grdBeneficiario.Enabled = true;
            Response.Redirect("AHORROLARGOPLAZO.aspx");
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : PROCESAR ORDEN " + sError, sVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD :  PROCESAR ORDEN " + sError);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void amarillo()
    {
        txtSecuencia.BackColor = System.Drawing.Color.Yellow;
        txtMoneda0.BackColor = System.Drawing.Color.Yellow;
        ddlAhorro1.BackColor = System.Drawing.Color.Yellow;
        txtNumeroCuenta.BackColor = System.Drawing.Color.Yellow;
        txtCliente.BackColor = System.Drawing.Color.Yellow;
        txtId.BackColor = System.Drawing.Color.Yellow;
        txtCuotas.BackColor = System.Drawing.Color.Yellow;
        ddlPeriodo.BackColor = System.Drawing.Color.Yellow;
        txtAporteMin.BackColor = System.Drawing.Color.Yellow;
        txtInteres.BackColor = System.Drawing.Color.Yellow;
        txtDias1Pago.BackColor = System.Drawing.Color.Yellow;
        txtDiasAtraso.BackColor = System.Drawing.Color.Yellow;
        dpFInicial.BackColor = System.Drawing.Color.Yellow;
    }

    private void blanco()
    {
        txtSecuencia.BackColor = System.Drawing.Color.White;
        txtMoneda0.BackColor = System.Drawing.Color.White;
        ddlAhorro1.BackColor = System.Drawing.Color.White;
        txtNumeroCuenta.BackColor = System.Drawing.Color.White;
        txtCliente.BackColor = System.Drawing.Color.White;
        txtId.BackColor = System.Drawing.Color.White;
        txtCuotas.BackColor = System.Drawing.Color.White;
        ddlPeriodo.BackColor = System.Drawing.Color.White;
        txtAporteMin.BackColor = System.Drawing.Color.White;
        txtInteres.BackColor = System.Drawing.Color.White;
        txtDias1Pago.BackColor = System.Drawing.Color.White;
        txtDiasAtraso.BackColor = System.Drawing.Color.White;
        dpFInicial.BackColor = System.Drawing.Color.White;

    }

    protected void grdListaAhorros_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "cierra")
        {
            lbesp.Text = "Espere por favor...";
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string secuencia = grdListaAhorros.Rows[rowNum].Cells[0].Text;
            lbesp.Text = secuencia;
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "mioscript", "<script>javascript:mostrarMensaje();</script>", false);
        }
    }

    protected void Button4_Click(object sender, EventArgs e)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet dt1 = (new clsInformacion(objGen)).devuelveDetallesAhorro(objUse.SCodigoEmp, lbesp.Text, out sError);
        if (sError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sError);
            return;
        }
        bool hayError = false;

        ttabla1.Visible = true;
        ttabla2.Visible = true;
        Panel2.Visible = true;
        timprime.Visible = true;

        try
        {
            DataTable t0 = dt1.Tables[0];
            txtSecuencia.Text = t0.Rows[0][0].ToString();
            txtMoneda0.Text = t0.Rows[0][1].ToString();
            dpFecha.CalendarDate = Convert.ToDateTime(t0.Rows[0][2].ToString());
            ddlAhorro1.Text = t0.Rows[0][5].ToString();
            ddlAhorro1.Text = t0.Rows[0][6].ToString();
            txtNumeroCuenta.Text = t0.Rows[0][11].ToString();
            txtCliente.Text = t0.Rows[0][12].ToString();
            txtId.Text = t0.Rows[0][13].ToString();
            txtCuotas.Text = t0.Rows[0][14].ToString();
            for (int i = 0; i < ddlPeriodo.Items.Count; i++)
            {
                if (ddlPeriodo.Items[i].Text.Trim().Equals(t0.Rows[0][16].ToString().Trim()))
                {
                    ddlPeriodo.SelectedIndex = i;
                    break;
                }
            }
            txtAporteMin.Text = t0.Rows[0][17].ToString().Replace(",",".");
            txtInteres.Text = t0.Rows[0][18].ToString();
            txtDias1Pago.Text = t0.Rows[0][19].ToString();
            txtDiasAtraso.Text = t0.Rows[0][20].ToString();
            if (t0.Rows[0][21].ToString().Equals("1"))
                chkDebito.Checked = true;
            else
                chkDebito.Checked = false;
            dpFInicial.CalendarDate = Convert.ToDateTime(t0.Rows[0][22].ToString());

            amarillo();
            lbesp.Text = "";
            Lbetiquetaestado.Visible = true;
            Lbestado.Visible = true;
            Lbestado.Text = t0.Rows[0][23].ToString();
            cmdVerAmortiza.Enabled = false;
            cmdGrabaTrans.Enabled = false;
        }
        catch
        {
            hayError = true;
        }

        try
        {
            DataTable t1 = dt1.Tables[1];
            grdCuentasSocio.DataSource = t1;
            grdCuentasSocio.DataBind();
            //debería recuperar debito/credito?????
			 for (int i = 0; i < dt1.Tables[1].Rows.Count; i++)
            {
                if (dt1.Tables[1].Rows[i]["TIPO_TRANSACCION"].ToString().Trim() == "D")
                {
                    ((DropDownList)grdCuentasSocio.Rows[i].FindControl("ddlCuentaDC")).SelectedValue = "Debitar";
                }
                else
                {
                    ((DropDownList)grdCuentasSocio.Rows[i].FindControl("ddlCuentaDC")).SelectedValue = "Acreditar";
                }
            }
        }
        catch
        {
            hayError = true;
        }

        try
        {
            DataTable t2 = dt1.Tables[2];
            grdAmortiza.DataSource = t2;
            grdAmortiza.DataBind();
            btnVerTabla.Enabled = true;
        }
        catch
        {
            hayError = true;
        }

        try
        {
            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
            DataRow drCurrentRow = null;
            for (int i = 0; i < dt1.Tables[3].Rows.Count; i++)
            {
                drCurrentRow = dtCurrentTable.NewRow();
                drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                dtCurrentTable.Rows[i]["Apellidos"] = dt1.Tables[3].Rows[i]["apellidos_beneficiario"].ToString();
                dtCurrentTable.Rows[i]["Nombres"] = dt1.Tables[3].Rows[i]["nombres_beneficiario"].ToString();
                dtCurrentTable.Rows[i]["Cédula"] = dt1.Tables[3].Rows[i]["cedula_beneficiario"].ToString();
                dtCurrentTable.Rows[i]["parentesco"] = dt1.Tables[3].Rows[i]["parentesco"].ToString();
                dtCurrentTable.Rows.Add(drCurrentRow);
            }
            grdBeneficiario.DataSource = dtCurrentTable;
            grdBeneficiario.DataBind();
            SetPreviousData();
        }
        catch
        {
            hayError = true;
        }

        cmdBuscaTrans_ModalPopupExtender.Hide();

        if (hayError)
            OKMessageBox1.ShowMessage("Atención: La transacción seleccionada está incompleta...", "sError");
    }
    protected void txtNumeroCuenta_TextChanged1(object sender, EventArgs e)
    {

    }
    //**************************************************IMPRESIONES*********************************************************
    //**********************************************************************************************************************
    //***************************************************JCH. 2013**********************************************************

    r2d2 r = new r2d2();
    private void preparaImpresionNeo()
    {
        if (WebClientPrint.ProcessPrintJob(Request))
        {

            //agregarTexto();

            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);

            //full path of the txt file to be printed



            string sIP = Request["id"]; //  Request.UserHostAddress;
            string txtFilePath = @"c:\tmpo\EstCta_" + sIP + ".txt";

            //create a temp file name for our txt file...
            string fileName = Guid.NewGuid().ToString("N") + System.IO.Path.GetExtension(txtFilePath);



            //Create a PrintFile object with the txt file
            PrintFile file = new PrintFile(txtFilePath, fileName);
            //Create a ClientPrintJob and send it back to the client!  


            ClientPrintJob cpj = new ClientPrintJob();
            //set file to print...

            cpj.BinaryPrinterCommands = System.IO.File.ReadAllBytes(txtFilePath);

            //cpj.PrintFile = file;

            //set client printer...
            if (useDefaultPrinter || printerName == "null")
                cpj.ClientPrinter = new DefaultPrinter();
            else
                cpj.ClientPrinter = new InstalledPrinter(printerName);
            //send it...
            cpj.SendToClient(Response);

        }
    }
    private void agregarTexto(List<string> L, bool q)
    {
        string sIP = Guid.NewGuid().ToString();// Request.UserHostAddress;
        string fic = @"c:\tmpo\EstCta_" + sIP + ".txt";

        try
        {
            System.IO.File.Delete(fic);
        }
        catch { }

        string texto = "";

        System.IO.StreamWriter sw = new System.IO.StreamWriter(fic, true);
        for (int i = 0; i < L.Count; i++)
        {
            texto = L[i];
            sw.WriteLine(texto);
        }

        sw.Close();

        if (q)
        {
            //ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val() + '&id=" + sIP + "');</script>", false);
        }
        else
        {
            try
            {
                Response.ContentType = "Application/doc";
                fic = "temp/" + "ahrrlp_" + sIP + ".doc";
                Response.Redirect(fic);
            }
            catch { }
        }
    }
    protected void cmdImprime_Click(object sender, EventArgs e)
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt1 = (new clsInformacion(objGen)).devuelveDetallesAhorro(objUse.SCodigoEmp, txtSecuencia.Text, out sError);
            if (sError.Length == 0)
            {
                if (dt1.Tables[0].Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("No Existe el Detalle de Ahorro Programado..");
                    return;
                }
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DETALLE AHORRO PROGRAMADO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DETALLE AHORRO PROGRAMADO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            clsTexto t = new clsTexto();

            t.fTahoma("");
            t.centro("");
            t.grande("");
            t.negrita(objUse.SNomEmp);
            t.salto();

            t.negrita("CONTRATO DE AHORRO PROGRAMADO                     Número de contrato: " + txtSecuencia.Text);
            t.salto();

            DataSet ds = ((new clsInformacion(objGen)).CargarDatosSql("select GERENTE from sifv_empresas", out sError));
            string gerente = Convert.ToString(ds.Tables[0].Rows[0][0]);

            t.bloque("En " + objUse.SNomSuc + ", el " + System.DateTime.Now.ToLongDateString() + " comparecen, por una " + txtCliente.Text +
                ", con cédula de identidad #:" + txtId.Text + " como ahorrista y socio de la " + objUse.SNomEmp + "  y por otra el " + gerente +
                " como su representante de la " + objUse.SNomEmp + " para celebrar el presente contrato bajo las siguientes cláusulas:");
            t.salto();

            t.negrita("PRIMERA.-  Antecedentes: ");
            t.salto();
            t.bloque("La " + objUse.SNomEmp + " tiene entre sus objetivos la prestación de servicios de ahorro y crédito a sus socios, en condiciones favorables a ellos. En tal sentido ha creado el Ahorro Programado, para estimular el ahorro a largo plazo, pagando una atractiva tasa de interés al ahorrista, y disponer de recursos estables para el crédito.");
            t.salto();

            t.negrita("SEGUNDA.- Objeto:");
            t.salto();
            t.bloque("El objeto del presente contrato es el de especificar las condiciones en las que el socio se incorpora al \"Ahorro Programado\".");
            t.salto();

            t.negrita("TERCERA.- Compromisos:");
            t.salto();
            t.bloque("El socio ahorrista se compromete a constituir un ahorro a largo plazo, mediante pagos en moneda de uso legal y obligatorio, en las siguientes condiciones:");
            t.salto();
            t.bloque("Monto mínimo de cada aporte " + txtAporteMin.Text + " USD, número de aportes: " + txtCuotas.Text + " , periodicidad de aportes: " + ddlPeriodo.SelectedItem.Text);
            t.salto();

            t.negrita("CUARTA.- Operación:");
            t.salto();
            t.bloque("Para la operación del presente contrato, el socio acepta las condiciones constantes en el reglamento de la Cooperativa para el \"Ahorro Programado\", " +
                "documento que se incorpora como parte del presente contrato y que el socio ahorrista declara conocer y estar de acuerdo con el mismo. Los valores a ser " +
                "ahorrados deberán ser depositados con la periodicidad establecida en el presente documento con un margen de error en cuanto a la fecha de depósito de " + txtDias1Pago.Text +
                " días, en todo caso de no darse esta condición, autorizo con la firma del presente contrato a que se realice automáticamente cada 1 de forma Al " +
                "vencimiento el débito de mi cuenta de ahorros #" + lblCuentaAhorroVista.Text + "  AHORROS  SOCIOS DOLARES");
            t.salto();

            t.negrita("QUINTA.- ");
            t.salto();
            t.bloque("En caso de muerte o incapacidad mental, el total de los ahorros acumulados más los intereses correspondientes deseo sean entregados a: ");
            t.salto();
            if (dt1.Tables[3].Rows.Count != 0)
            {
                t.bloque("C.I.: " + dt1.Tables[3].Rows[0]["cedula_beneficiario"].ToString() + "          Nombres: " + dt1.Tables[3].Rows[0]["apellidos_beneficiario"].ToString() +
                 " " + dt1.Tables[3].Rows[0]["nombres_beneficiario"].ToString() + "      Parentesco: " + dt1.Tables[3].Rows[0]["parentesco"].ToString());

            }
            else
            {

            }

            t.salto();

            t.negrita("SEXTA.- Adicional:");
            t.salto();
            t.bloque("Los valores ahorrados según el presente contrato servirán de garantía en caso de que el ahorrista reciba crédito de la Cooperativa o avalice créditos de otras personas.");
            t.salto();

            t.negrita("SEPTIMA.- En caso de Controversia:");
            t.salto();
            t.bloque("En caso de controversia, las partes buscarán resolver mediante el diálogo, si este no diera resultado, se someterán a los jueces competentes de la ciudad de " +
                objUse.SNomSuc + ".");
            t.salto();

            t.bloque("Para constancia, firmamos en unidad de acto en dos ejemplares iguales.");
            t.salto();

            t.salto();
            t.negrita("         ______________________________      ___________________________");
            t.salto();
            t.normal("         " + t.igualaDer(txtCliente.Text, 30) + "      " + gerente);
            t.normal("                     SOCIO                           GERENTE");
            t.salto();
            t.salto();

            t.grande("");
            t.negrita(objUse.SNomEmp);
            t.salto();

            t.negrita("CONTRATO DE AHORRO PROGRAMADO                  Número de contrato: ");
            t.salto();

            t.negrita("TABLA DE AMORTIZACIÓN");
            t.salto();

            t.fCourier("");
            t.grilla("");
            t.normal("----------------------------------------------------------------------------------------------------------------------");
            t.salto();
            t.normal(t.igualaDer("Orden", 7) + t.igualaDer("Fecha Vence", 12) + t.igualaDer("Val.Cuota", 10) + t.igualaDer("Val.Acum.", 10) + t.igualaDer("Interés", 10) + "Total");
            t.salto();
            t.normal("----------------------------------------------------------------------------------------------------------------------");
            t.salto();



            for (int i = 0; i < grdAmortiza.Rows.Count; i++)
            {
                t.normal(t.igualaDer((i + 1).ToString(), 7) + t.igualaDer(grdAmortiza.Rows[i].Cells[1].Text, 12) + t.igualaDer(grdAmortiza.Rows[i].Cells[2].Text, 10) +
                    t.igualaDer(grdAmortiza.Rows[i].Cells[3].Text, 10) + t.igualaDer(grdAmortiza.Rows[i].Cells[4].Text, 10) + grdAmortiza.Rows[i].Cells[6].Text);
                t.salto();
            }

            t.cierra();
            agregarTexto(t.L, !chkWord.Checked);

            chkWord.Checked = true;
        }
        catch (Exception ex)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + "Error: " + ex.Message + "');", true);
        }

    }

    public class PDFFooter : PdfPageEventHelper
    {
        // This is the contentbyte object of the writer
        PdfContentByte cb;
        // we will put the final number of pages in a template
        PdfTemplate template;
        // this is the BaseFont we are going to use for the header / footer
        BaseFont bf = null;
        // This keeps track of the creation time
        DateTime PrintTime = DateTime.Now;
        #region Properties
        private string _Title;
        public string Title
        {
            get { return _Title; }
            set { _Title = value; }
        }

        private string _HeaderLeft;
        public string HeaderLeft
        {
            get { return _HeaderLeft; }
            set { _HeaderLeft = value; }
        }
        private string _HeaderRight;
        public string HeaderRight
        {
            get { return _HeaderRight; }
            set { _HeaderRight = value; }
        }
        private Font _HeaderFont;
        public Font HeaderFont
        {
            get { return _HeaderFont; }
            set { _HeaderFont = value; }
        }
        private Font _FooterFont;
        public Font FooterFont
        {
            get { return _FooterFont; }
            set { _FooterFont = value; }
        }

        #endregion

        // write on top of document
        public override void OnOpenDocument(PdfWriter writer, Document document)
        {
            try
            {
                PrintTime = DateTime.Now;
                bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                cb = writer.DirectContent;
                template = cb.CreateTemplate(50, 50);
            }
            catch (DocumentException de)
            {
            }
            catch (System.IO.IOException ioe)
            {
            }

        }

        // write on start of each page
        public override void OnStartPage(PdfWriter writer, Document Doc)
        {

            base.OnStartPage(writer, Doc);
            Rectangle pageSize = Doc.PageSize;

            if (HeaderLeft + HeaderRight != string.Empty)
            {
                PdfPTable HeaderTable = new PdfPTable(2);
                HeaderTable.DefaultCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                HeaderTable.TotalWidth = pageSize.Width - 80;
                HeaderTable.SetWidthPercentage(new float[] { 45, 45 }, pageSize);

                PdfPCell HeaderLeftCell = new PdfPCell(new Phrase(8, HeaderLeft, HeaderFont));
                HeaderLeftCell.Padding = 5;
                HeaderLeftCell.PaddingBottom = 8;
                HeaderLeftCell.BorderWidthRight = 0;
                HeaderTable.AddCell(HeaderLeftCell);
                PdfPCell HeaderRightCell = new PdfPCell(new Phrase(8, HeaderRight, HeaderFont));
                HeaderRightCell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                HeaderRightCell.Padding = 5;
                HeaderRightCell.PaddingBottom = 8;
                HeaderRightCell.BorderWidthLeft = 0;
                HeaderTable.AddCell(HeaderRightCell);
                cb.SetRGBColorFill(0, 0, 0);
                HeaderTable.WriteSelectedRows(0, -1, pageSize.GetLeft(20), pageSize.GetTop(30), cb);
            }
        }

        // write on end of each page
        int cont, suma;

        public override void OnEndPage(PdfWriter writer, Document Doc)
        {

            base.OnEndPage(writer, Doc);
            int pageN = writer.PageNumber;
            String text = "Pagina " + pageN + " de ";
            float len = bf.GetWidthPoint(text, 8);
            Rectangle pageSize = Doc.PageSize;
            cb.SetRGBColorFill(100, 100, 100);
            cb.BeginText();
            cb.SetFontAndSize(bf, 8);
            cb.SetTextMatrix(pageSize.GetRight(100), pageSize.GetBottom(30));
            cb.ShowText(text);
            cb.EndText();
            cb.AddTemplate(template, pageSize.GetRight(100) + len, pageSize.GetBottom(30));

            ///   PARA IMAGEN EN CABECERA
            Rectangle page = Doc.PageSize;
            // Step 2 - create two column table;
            PdfPTable head = new PdfPTable(1);
            head.TotalWidth = page.Width / 8;

            // add header image; PdfPCell() overload sizes image to fit cell
          //  PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(@"C:\vimasistem\COOP_CREA_VERSION2\financiero\imagenes\LogoCrea.jpg"), true);
            //PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(@"C:\server\financieroAlterno\imagenes\LogoCrea.jpg"), true);
            //imghead.HorizontalAlignment = Element.ALIGN_RIGHT;
            //imghead.Border = Rectangle.NO_BORDER;
            //head.AddCell(imghead);

            head.WriteSelectedRows(0, -1, page.Width / 8, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);
        }

        //write on close of document
        public override void OnCloseDocument(PdfWriter writer, Document document)
        {
            //base.OnCloseDocument(writer, document);
            base.OnCloseDocument(writer, document);
            template.BeginText();
            template.SetFontAndSize(bf, 8);
            template.SetTextMatrix(0, 0);
            template.ShowText("" + (writer.PageNumber - 1));
            template.EndText();

        }
    }
    private void ShowPdf(string strS)
    {
        Response.ClearContent();
        Response.ClearHeaders();
        Response.ContentType = "application/pdf";
        Response.AddHeader
        ("Content-Disposition", "attachment; filename=" + strS);
        Response.TransmitFile(strS);
        Response.End();
        Response.WriteFile(strS);
        Response.Flush();
        Response.Clear();

    }
    protected void cmdNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/AHORROLARGOPLAZO.aspx");
    }

    protected void cmdpdf_Click1(object sender, EventArgs e)
    {
        string sIP = Request.UserHostAddress;
        string fic = r.pathTemp + @"temp\ahrrlp_" + sIP + ".pdf";

        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        //DataSet dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, usu_cargo cargo "
        //                                                       + "from sifv_usuarios_sistema where codigo_sucursal = (case when " + objUse.SCodSuc + " = 18 then 9 when " + objUse.SCodSuc + " = 19 then 8 else " + objUse.SCodSuc + " end) "
        //                                                       + "and trim(usu_cargo)like '%Jefe de Agencia%' and estado = 'A'", out sError));
        /*DataSet dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, usu_cargo cargo "
                                                               + "from sifv_usuarios_sistema where codigo_sucursal = (case when " + objUse.SCodSuc + " = 18 then 9 when " + objUse.SCodSuc + " = 19 then 8 when " + objUse.SCodSuc + " = 20 then 1  else " + objUse.SCodSuc + " end) "
                                                               + "and trim(usu_cargo)like '%Jefe de Agencia%' and estado = 'A'", out sError));*/
        DataSet dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, usu_cargo cargo " +
                                                                                "from sifv_usuarios_sistema where  (codigo_sucursal  in (select v.codigo_sucursal from sifv_ventanillas_sucursales v " +
                                                                                "where v.codigo_ventanilla = " + objUse.SCodSuc + " union " +
                                                                                "select  " + objUse.SCodSuc + " codigo_ventanilla from dual ))   and trim(upper(usu_cargo))like  case when(select count(v.codigo_sucursal) " +
                                                                                "from sifv_ventanillas_sucursales v where v.codigo_ventanilla = " + objUse.SCodSuc + " ) > 0 then  '%SUPERVISOR DE VENTANILLA%'  else '%JEFE DE AGENCIA%'" +
                                                                                "end and estado = 'A'", out sError));

        if (sError.Length == 0)
        {
            if (dtJefeAge.Tables[0].Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No existe los datos del Jefe de Agencia.<br>" +
                                          "Sucursal: " + objUse.SCodSuc);
                return;
            }
        }
        else
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS JEFE DE AGENCIA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  DATOS JEFE DE AGENCIA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
        DataSet dt1, ds, dtdireccion;

        string sCiudad, sPeriodicidad;

        try
        {
            dt1 = (new clsInformacion(objGen)).devuelveDetallesAhorro(objUse.SCodigoEmp, txtSecuencia.Text, out sError);

            ds = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad FROM SIFV_SUCURSALES where codigo_sucursal=" + objUse.SCodSuc, out sError));
            sCiudad = ds.Tables[0].Rows[0]["ciudad"].ToString();

            //dtdireccion = ((new clsInformacion(objGen)).CargarDatosSql("select (max(mcli_calle_prin||' '||mcli_numerocasa||' '||mcli_calle_secu))direccion, max( mcli_telefonos ||' '||mcli_telefono_Celular ) telefono  from socios_direcciones where  codigo_socio=" + dt1.Tables[0].Rows[0]["codigo_socio"].ToString(), out sError));
            dtdireccion = ((new clsInformacion(objGen)).CargarDatosSql("select (max(mcli_calle_prin||' '||mcli_numerocasa||' '||mcli_calle_secu)) direccion, \r\n" +
                                                                       "max( mcli_telef_dir ||' '||numero_celular_socio ) telefono \r\n" +
                                                                       "from v_datos_socios where codigo_socio = " + dt1.Tables[0].Rows[0]["codigo_socio"].ToString(), out sError));

            if (dt1.Tables[0].Rows[0]["CODIGO_AHORRO_LP"].ToString() == "0")
            {
                OKMessageBox1.ShowMessage(" GUARDE O RECUPERE UN AHORRO PROGRAMADO ");
                return;
            }
        }
        catch (Exception ex)
        {
         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
        StringWriter sw = new StringWriter();
        string html = sw.ToString();

        Document Doc = new Document(iTextSharp.text.PageSize.A4);
        Doc.AddAuthor("Juancar Barrera");
        Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
        // Doc.SetMargins(15.2f, 10.2f, 15.2f, 10f);
        //Doc.SetMargins(30f, 10f, 35f, 35f);
        Doc.SetMargins(40f, 30f, 55f, 45f); //derecha
        iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

        PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
        writer.PageEvent = new PDFFooter();

        Doc.Open();

        Font letraTitulos = FontFactory.GetFont(FontFactory.HELVETICA, 12, Font.BOLD);
        Font letraSubtitulo = FontFactory.GetFont(FontFactory.HELVETICA, 12, Font.BOLD);
        Font letraNegrita = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
        Font letraTexto = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);
        Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

        PdfPTable tTitulos = new PdfPTable(1);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
        tTitulos.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
        //tcab.TotalWidth = page.Width - 120;                 //Le damos el tamaño de la tabla
        // tcab.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
        tTitulos.HorizontalAlignment = 0;
        float[] widthstTitulos = new float[] { .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
        tTitulos.SetWidths(widthstTitulos);                            //Agregamos los anchos a nuestra tabla
        tTitulos.SpacingBefore = 5f;
        tTitulos.SpacingAfter = 5f;

        PdfPTable tParrafo = new PdfPTable(4);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
        tParrafo.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
        //tcab.TotalWidth = page.Width - 120;                 //Le damos el tamaño de la tabla
        // tcab.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
        tParrafo.HorizontalAlignment = 0;
        float[] widthstParrafo = new float[] { .03f, .04f, .3f, .3f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
        tParrafo.SetWidths(widthstParrafo);                            //Agregamos los anchos a nuestra tabla
        tParrafo.SpacingBefore = 5f;
        tParrafo.SpacingAfter = 5f;


        string num_cuen_aho = "";

        for (int i = 0; i < dt1.Tables[1].Rows.Count; i++)
        {
            if (dt1.Tables[1].Rows[i]["codigo_producto"].ToString() == "1")
            {
                num_cuen_aho = dt1.Tables[1].Rows[i]["cuen_numero_cuenta"].ToString();
            }

        }

        //CAMBIO SOLICITADO EL 12/09/2017
        PdfPCell celdT1 = new PdfPCell(new Phrase("\nCONTRATO DE AHORRO PROGRAMADO\n\n", letraTitulos));
        celdT1.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdT1.HorizontalAlignment = Element.ALIGN_CENTER;
        celdT1.Colspan = 4;

        PdfPCell celdT1a = new PdfPCell(new Phrase("\n\nNúmero de contrato: " + dt1.Tables[0].Rows[0]["codigo_ahorro_lp"].ToString(), letraTitulos));
        celdT1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdT1a.HorizontalAlignment = Element.ALIGN_RIGHT;
        celdT1a.Colspan = 4;

        tTitulos.AddCell(celdT1a);
        tTitulos.AddCell(celdT1);


        Doc.Add(tTitulos);

        PdfPCell celdP1 = new PdfPCell(new Phrase("Comparecen a la suscripción del presente contrato por una parte la Cooperativa de Ahorro y Crédito CREA en "
        + "adelante CREA y el señor (a) " + dt1.Tables[0].Rows[0]["nombres"].ToString() + "en adelante SOCIO, mismos que de forma libre y voluntaria se sujetan a las siguientes cláusulas:\n\n", letraTexto));
        celdP1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        celdP1.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP1.Colspan = 4;
        tParrafo.AddCell(celdP1);

        PdfPCell celdP2 = new PdfPCell(new Phrase("PRIMERA: ", letraNegrita));
        celdP2.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        celdP2.Colspan = 2;
        tParrafo.AddCell(celdP2);

        PdfPCell celdP4 = new PdfPCell(new Phrase("Antencedentes.- CREA tiene como finalidad prestar servicios de intermediación financiera al servicio " +
        "de la sociedad en condiciones favorables a sus socios.\n\n", letraTexto));
        celdP4.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        celdP4.Colspan = 2;
        tParrafo.AddCell(celdP4);

        PdfPCell celdP3 = new PdfPCell(new Phrase("SEGUNDA: ", letraNegrita));
        celdP3.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        celdP3.Colspan = 2;
        tParrafo.AddCell(celdP3);

        PdfPCell celdP4a = new PdfPCell(new Phrase("Objeto.- El presente instrumento tiene por objeto especificar las condiciones y compromisos a cumplir "
        + "por las partes quienes suscriben este documento.\n\n", letraTexto));
        celdP4a.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP4a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        celdP4a.Colspan = 2;
        tParrafo.AddCell(celdP4a);

        PdfPCell celdP6 = new PdfPCell(new Phrase("TERCERA: ", letraNegrita));
        celdP6.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        celdP6.Colspan = 2;
        tParrafo.AddCell(celdP6);

        PdfPCell celdP6a = new PdfPCell(new Phrase("Compromisos y condiciones del ahorro programado.\n\n", letraTexto));
        celdP6a.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        celdP6a.Colspan = 2;
        tParrafo.AddCell(celdP6a);

        PdfPCell celdP7a = new PdfPCell(new Phrase("1. ", letraNegrita));
        celdP7a.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP7a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        tParrafo.AddCell(celdP7a);


        PdfPCell celdP7 = new PdfPCell(new Phrase("El socio conoce y acepta que es obligatorio cumplir con el número de aportaciones mensuales del ahorro programado."
        //+ "para lo cual se compromete a ahorrar por el tiempo de " + dt1.Tables[0].Rows[0]["numero_cuotas"].ToString() + "  (" + dt1.Tables[0].Rows[0]["periodicidad"].ToString() + ")"
        //+ " la cantidad de " + dt1.Tables[0].Rows[0]["aporte_periodico"].ToString() + " dólares de los Estados Unidos de América, "
        //+ "valor que permanecerá en la cuenta y no podrá ser retirado durante el periodo pactado entre las partes."
        , letraTexto));
        celdP7.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP7.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        celdP7.Colspan = 3;
        tParrafo.AddCell(celdP7);

        PdfPCell celdP7b = new PdfPCell(new Phrase("2. ", letraNegrita));
        celdP7b.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP7b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        tParrafo.AddCell(celdP7b);

        PdfPCell celdP7c = new PdfPCell(new Phrase("En caso de que el socio realice depósitos adicionales en su cuenta de ahorro programado, estos valores "
        + "permanecerán en la cuenta por el mismo tiempo en que dura el ahorro y no podrán ser retirados anticipadamente.", letraTexto));
        celdP7c.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP7c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        celdP7c.Colspan = 3;
        tParrafo.AddCell(celdP7c);

        PdfPCell celdP7d = new PdfPCell(new Phrase("3. ", letraNegrita));
        celdP7d.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP7d.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        tParrafo.AddCell(celdP7d);

        PdfPCell celdP7e = new PdfPCell(new Phrase("El socio expresa su voluntad de cumplir las fechas en las cuales decidió realizar el ahorro programado de "
        + "manera mensual; en caso de que no realice el depósito mensual establecido, CREA le extenderá los meses " 
        + "siguientes para compensar el ahorro programado."
        //+ "El ahorrista autoriza que se realice el débito mensual de la cuenta de ahorro número  " + lblCuentaAhorroVista.Text
        //+ " el valor de " + dt1.Tables[0].Rows[0]["aporte_periodico"].ToString() + " DÓLARES DE LOS ESTADOS UNIDOS DE NORTEAMÉRICA.\n\n"
        , letraTexto));
        celdP7e.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP7e.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        celdP7e.Colspan = 3;
        tParrafo.AddCell(celdP7e);

        PdfPCell celdP7f = new PdfPCell(new Phrase("4. ", letraNegrita));
        celdP7f.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP7f.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        tParrafo.AddCell(celdP7f);

        PdfPCell celdP7g = new PdfPCell(new Phrase("El socio consiente y autoriza de forma voluntaria a CREA para que realice los débitos mensuales de su "
        + "cuenta de ahorros número " + num_cuen_aho+ " por el valor de $ "+ Convert.ToDecimal(dt1.Tables[0].Rows[0]["aporte_periodico"].ToString()).ToString("###,##0.00") + " que representa "
        + dt1.Tables[0].Rows[0]["numero_cuotas"].ToString() + " cuotas durante " + dt1.Tables[0].Rows[0]["numero_cuotas"].ToString()+  " " + dt1.Tables[0].Rows[0]["periodicidad"].ToString()
        + " dicho valor será acreditado en la cuenta de ahorro programado.", letraTexto));
        celdP7g.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP7g.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        celdP7g.Colspan = 3;
        tParrafo.AddCell(celdP7g);

        PdfPCell celdP7h = new PdfPCell(new Phrase("5. ", letraNegrita));
        celdP7h.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP7h.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        tParrafo.AddCell(celdP7h);

        PdfPCell celdP7i = new PdfPCell(new Phrase("El socio acepta la tabla de ahorro programado que se desprende de este contrato y acepta la tasa de interés "
        + "del " + dt1.Tables[0].Rows[0]["tasa_interes"].ToString() + " %.", letraTexto));
        celdP7i.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP7i.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        celdP7i.Colspan = 3;
        tParrafo.AddCell(celdP7i);


        PdfPCell celdP7j = new PdfPCell(new Phrase("6. ", letraNegrita));
        celdP7j.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP7j.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        tParrafo.AddCell(celdP7j);

        PdfPCell celdP7k = new PdfPCell(new Phrase("El socio conoce y acepta que la cuenta que no reciba depósitos por mas de 180 días consecutivos será "
        + "declarada cuenta inactiva por lo que, se compromete a cumplir en su totalidad con el presente contrato o solicitar la pre-cancelación de este.", letraTexto));
        celdP7k.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP7k.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        celdP7k.Colspan = 3;
        tParrafo.AddCell(celdP7k);

        PdfPCell celdP7l = new PdfPCell(new Phrase("7. ", letraNegrita));
        celdP7l.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP7l.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        tParrafo.AddCell(celdP7l);

        PdfPCell celdP7ll = new PdfPCell(new Phrase("En caso de pre cancelar el presente contrato, el socio deberá solicitar a CREA por medio de sus canales oficiales.", letraTexto));
        celdP7ll.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP7ll.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        celdP7ll.Colspan = 3;
        tParrafo.AddCell(celdP7ll);

        PdfPCell celdP7m = new PdfPCell(new Phrase("8. ", letraNegrita));
        celdP7m.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP7m.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        tParrafo.AddCell(celdP7m);

        PdfPCell celdP7mm = new PdfPCell(new Phrase("El socio conoce y acepta que al término del contrato de ahorro programado el valor total será trasferido "
        + "automáticamente a su cuenta de ahorros vista.", letraTexto));
        celdP7mm.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP7mm.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        celdP7mm.Colspan = 3;
        tParrafo.AddCell(celdP7mm);

        PdfPCell celdP7o = new PdfPCell(new Phrase("9. ", letraNegrita));
        celdP7o.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP7o.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        tParrafo.AddCell(celdP7o);

        PdfPCell celdP7p = new PdfPCell(new Phrase("CREA se compromete a mantener su información bajo las normas de reserva y sigilo y cumplir con las "
        + "condiciones de pago de interés establecidas en este contrato.", letraTexto));
        celdP7p.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP7p.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        celdP7p.Colspan = 3;
        tParrafo.AddCell(celdP7p);

        PdfPCell celdP8 = new PdfPCell(new Phrase("CUARTA: ", letraNegrita));
        celdP8.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        celdP8.Colspan = 2;
        tParrafo.AddCell(celdP8);

        PdfPCell celdP9 = new PdfPCell(new Phrase("Duración.- El presente contrato durará desde la suscripción de las partes hasta el cumplimiento de todas las cuotas del ahorro programado.\n\n", letraTexto));
        celdP9.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP9.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        celdP9.Colspan = 2;
        tParrafo.AddCell(celdP9);

        PdfPCell celdAP1= new PdfPCell(new Phrase("QUINTA: ", letraNegrita));
        celdAP1.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdAP1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        celdAP1.Colspan = 2;
        tParrafo.AddCell(celdAP1);

        PdfPCell celdAP2 = new PdfPCell(new Phrase("Declaraciones.- El socio declara bajo juramento que:\n", letraTexto));
        celdAP2.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdAP2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        celdAP2.Colspan = 2;
        tParrafo.AddCell(celdAP2);

        PdfPCell celdP9a = new PdfPCell(new Phrase("1. ", letraNegrita));
        celdP9a.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP9a.HorizontalAlignment = Element.ALIGN_CENTER;
        celdP9a.Colspan = 2;
        tParrafo.AddCell(celdP9a);

        PdfPCell celdP9b = new PdfPCell(new Phrase("Todos los valores que entrega en ahorro tienen un origen lícito y no provienen de ninguna actividad "
        + "relacionada con el lavado de activos y financiamiento del terrorismo tipificados en la ley de prevención "
        + "de lavado de activos y financiamiento de delitos, así como de delitos tipificados en el Código Orgánico "
        + "Integral Penal, igualmente se compromete a no admitir que terceros efectúen depósitos o trasferencias "
        + "a su cuenta con fondos provenientes de actividades ilícitas, ni efectuará transacciones destinadas a tales "
        + "actividades o en favor de personas relacionadas con las mismas.", letraTexto));
        celdP9b.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP9b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        celdP9b.Colspan = 2;
        tParrafo.AddCell(celdP9b);

        PdfPCell celdP9c = new PdfPCell(new Phrase("2. ", letraNegrita));
        celdP9c.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP9c.HorizontalAlignment = Element.ALIGN_CENTER;
        celdP9c.Colspan = 2;
        tParrafo.AddCell(celdP9c);

        PdfPCell celdP9d = new PdfPCell(new Phrase("El socio autoriza a CREA para que, dentro de las normas de sigilo, efectúe todas las indagaciones y "
        + "diligencias que deba realizar para comprobar el origen de los fondos que mantenga en depósito, así "
        + "como también el destino dado a las mismas.", letraTexto));
        celdP9d.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP9d.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        celdP9d.Colspan = 2;
        tParrafo.AddCell(celdP9d);

        PdfPCell celdP9e = new PdfPCell(new Phrase("3. ", letraNegrita));
        celdP9e.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP9e.HorizontalAlignment = Element.ALIGN_CENTER;
        celdP9e.Colspan = 2;
        tParrafo.AddCell(celdP9e);

        PdfPCell celdP9f = new PdfPCell(new Phrase("Las declaraciones mencionadas se extienden también a las personas que actúen en representación de otras.\n\n", letraTexto));
        celdP9f.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP9f.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        celdP9f.Colspan = 2;
        tParrafo.AddCell(celdP9f);

       
        PdfPCell celdP11 = new PdfPCell(new Phrase("Las partes se ratifican y aceptan el contenido de este documento por así convenir a sus intereses y suscriben en fecha "
        + sCiudad + " a los " + DateTime.Now.ToString("dd") + " días del mes de " + DateTime.Now.ToString("MMMM") + " de " + DateTime.Now.ToString("yyyy") + "\n\n", letraTexto));
        celdP11.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdP11.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        celdP11.Colspan = 4;
        tParrafo.AddCell(celdP11);

        PdfPCell celdPN11 = new PdfPCell(new Phrase("El socio declara que ha sido informado y conoce claramente las condiciones del producto solicitado, las mismas que de manera  " +
                                                    "libre y voluntaria acepta y autoriza en su totalidad. " + "\n\n\n", letraTexto));
        celdPN11.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdPN11.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
        celdPN11.Colspan = 4;
        tParrafo.AddCell(celdPN11);

        Doc.Add(tParrafo);

        PdfPTable tFirmas = new PdfPTable(2);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
        tFirmas.WidthPercentage = 90;

        tFirmas.HorizontalAlignment = 0;
        float[] widthstFirmas = new float[] { .1f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
        tFirmas.SetWidths(widthstFirmas);                            //Agregamos los anchos a nuestra tabla
        tFirmas.SpacingBefore = 5f;
        tFirmas.SpacingAfter = 5f;



        PdfPCell celdF1 = new PdfPCell(new Phrase(" _______________________________   ", letraNegrita));
        celdF1.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdF1.HorizontalAlignment = Element.ALIGN_CENTER;
        //celdF1.Colspan = 2;
        tFirmas.AddCell(celdF1);


        PdfPCell celdF2 = new PdfPCell(new Phrase(" _______________________________   ", letraNegrita));
        //"      COOPERATIVA DE AHORRO Y CRÉDITO                        EL AHORRISTA      ", letraNegrita));
        celdF2.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdF2.HorizontalAlignment = Element.ALIGN_CENTER;
        //celdF2.Colspan = 2;
        tFirmas.AddCell(celdF2);

        PdfPCell celdF3 = new PdfPCell(new Phrase(txtCliente.Text
        + "\nC.C. " + txtId.Text 
        + "\nSOCIO " , letraTexto));
        celdF3.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdF3.HorizontalAlignment = Element.ALIGN_CENTER;
        ///celdF3.Colspan = 2;
        tFirmas.AddCell(celdF3);

        PdfPCell celdF4 = new PdfPCell(new Phrase(dtJefeAge.Tables[0].Rows[0]["nombre"].ToString().ToUpper() + "\n" 
        + dtJefeAge.Tables[0].Rows[0]["cargo"].ToString().ToUpper(), letraTexto));
        celdF4.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celdF4.HorizontalAlignment = Element.ALIGN_CENTER;
        //celdF4.Colspan = 2;
        tFirmas.AddCell(celdF4);


        Doc.Add(tFirmas);
        Doc.NewPage();

        PdfPTable tCabecera = new PdfPTable(3);
        tCabecera.WidthPercentage = 100;
        tCabecera.HorizontalAlignment = 0;
        float[] widthstCabecera = new float[] { .1f, .1f, .1f };
        tCabecera.SetWidths(widthstCabecera);

        PdfPTable tCabCal = new PdfPTable(6);
        tCabCal.WidthPercentage = 100;
        tCabCal.TotalWidth = page.Width - 90;
        tCabCal.LockedWidth = true;
        tCabCal.HorizontalAlignment = 0;
        float[] widthstCabCal = new float[] { .1f, .1f, .1f, .1f, .1f, .1f };
        tCabCal.SetWidths(widthstCabCal);

        PdfPTable tDetCal = new PdfPTable(6);
        tDetCal.WidthPercentage = 100;
        tDetCal.TotalWidth = page.Width - 90;
        tDetCal.LockedWidth = true;
        tDetCal.HorizontalAlignment = 0;
        float[] widthstDetCal = new float[] { .1f, .1f, .1f, .1f, .1f, .1f };
        tDetCal.SetWidths(widthstDetCal);
        //tDetCal.SpacingBefore = 1f;

        PdfPCell celd5 = new PdfPCell(new Phrase("\n\n\nTABLA DE AHORRO PROGRAMADO\n\n", letravalor));
        celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
        celd5.Colspan = 3;
        celd5.HorizontalAlignment = Element.ALIGN_CENTER;
        tCabecera.AddCell(celd5);
        Doc.Add(tCabecera);

        //********************INICIO DETALLE*****************************

        PdfPCell celd6 = new PdfPCell(new Phrase("ORDEN CUOTA ", letravalor));
        celd6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd6.HorizontalAlignment = Element.ALIGN_CENTER;
        tCabCal.AddCell(celd6);

        PdfPCell celd7 = new PdfPCell(new Phrase("FECHA DEBITO", letravalor));
        celd7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd7.HorizontalAlignment = Element.ALIGN_CENTER;
        tCabCal.AddCell(celd7);

        PdfPCell celd8 = new PdfPCell(new Phrase("VALOR CUOTA", letravalor));
        celd8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd8.HorizontalAlignment = Element.ALIGN_CENTER;
        tCabCal.AddCell(celd8);

        PdfPCell celd9 = new PdfPCell(new Phrase("VALOR ACUMULADO", letravalor));
        celd9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd9.HorizontalAlignment = Element.ALIGN_CENTER;
        tCabCal.AddCell(celd9);

        PdfPCell celd10 = new PdfPCell(new Phrase("INTERES " + dt1.Tables[0].Rows[0]["tasa_interes"].ToString() + " %", letravalor));
        celd10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd10.HorizontalAlignment = Element.ALIGN_CENTER;
        tCabCal.AddCell(celd10);
        PdfPCell celd11 = new PdfPCell(new Phrase("TOTAL", letravalor));
        celd11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
        celd11.HorizontalAlignment = Element.ALIGN_CENTER;
        tCabCal.AddCell(celd11);

        Doc.Add(tCabCal);

        for (int i = 0; i < dt1.Tables[2].Rows.Count; i++)
        {

            PdfPCell celd16 = new PdfPCell(new Phrase(dt1.Tables[2].Rows[i]["orden_cuota"].ToString(), letravalor));
            celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd16.HorizontalAlignment = Element.ALIGN_CENTER;
            tDetCal.AddCell(celd16);

            PdfPCell celd17 = new PdfPCell(new Phrase(Convert.ToDateTime(dt1.Tables[2].Rows[i]["fecha_vence"].ToString()).ToShortDateString(), letravalor));
            celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd17.HorizontalAlignment = Element.ALIGN_CENTER;
            tDetCal.AddCell(celd17);

            PdfPCell celd18 = new PdfPCell(new Phrase(Convert.ToDecimal(dt1.Tables[2].Rows[i]["valor_cuota"].ToString()).ToString("###,##0.00").PadLeft(6, ' '), letravalor));
            celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd18.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDetCal.AddCell(celd18);

            PdfPCell celd19 = new PdfPCell(new Phrase(Convert.ToDecimal(dt1.Tables[2].Rows[i]["valor_acumulado"].ToString()).ToString("###,##0.00").PadLeft(9, ' '), letravalor));
            celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd19.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDetCal.AddCell(celd19);

            PdfPCell celd21 = new PdfPCell(new Phrase(Convert.ToDecimal(dt1.Tables[2].Rows[i]["interes"].ToString()).ToString("###,##0.00"), letravalor));
            celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd21.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDetCal.AddCell(celd21);

            PdfPCell celd22 = new PdfPCell(new Phrase(Convert.ToDecimal(dt1.Tables[2].Rows[i]["total"].ToString()).ToString("###,##0.00"), letravalor));
            celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd22.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDetCal.AddCell(celd22);
        }

        Doc.Add(tDetCal);

        Doc.Close();
        string path = fic;
        WebClient client = new WebClient();
        Byte[] buffer = client.DownloadData(path);

        if (buffer != null)
        {
            Response.ContentType = "application/pdf";

            Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

            Response.TransmitFile(path);
        }
    }


}
