using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeValidacion;
//using Microsoft.Reporting.WebForms;

/// <summary>
/// ///////AUTOR: J.CHACHO
/// </summary>

public partial class Default3 : System.Web.UI.Page
{
    string sError = "", sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "cargaRetiroCheques";

    DataTable dtt;

    protected void Page_Load(object sender, EventArgs e)
    {//Entrega certificados de deposito
        lblMensaje.Text = Request.UserHostAddress;

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        
        if (!IsPostBack)
        {
            try
            {              

                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];

                DataSet dti = (new clsInformacion(objGen)).CargarMonedaTipo(objUse.SCodigoEmp, out sError);
                cmbMoneda.DataSource = dti.Tables[0];
                cmbMoneda.DataTextField = "descripcion_moneda";
                cmbMoneda.DataValueField = "CODIGO_MONEDA";
                cmbMoneda.DataBind();
                cmbMoneda_TextChanged(null, null);

                validaApertura();
                
            }
            catch
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR MONEDA TIPO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " ERROR : CARGAR MONEDA TIPO";

                    return;
                }
                else
                {

                    lblMensaje.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                    return;
                }
            }
        }
    }

    protected void txtMoneda0_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbMoneda.SelectedValue = txtMoneda0.Text;
            
        }
        catch
        {
            
            txtMoneda0.Focus();
        }
    }


    private void validaApertura()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            string ss = new clsInformacion(objGen).validaAperturaCajaAP(objUse.SCodigoUser, objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, txtMoneda0.Text, out sError);
            if (ss.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("Debe aperturar caja con los debidos parámetros para realizar esta operación.", "Atención");
                cmdGenera.Attributes.Add("style", "Display:none;");
                cmdBuscara.Attributes.Add("style", "Display:none;");
                cmdLimpia.Attributes.Add("style", "Display:none;");
                cmdGuardar.Attributes.Add("style", "Display:none;");
            }
            else
            {
                lblOfiOrigen.Text = objUse.SNomSuc;
                lblSucOrigen.Text = objUse.SNomAge;

                DataSet dt = (new clsAccesos(objGen)).CargarDatosSucursal(objUse.SCodigoEmp, out sError);
                ddlOfiDestino.DataTextField = "descripcion";
                ddlOfiDestino.DataValueField = "codigo_sucursal";
                ddlOfiDestino.DataSource = dt.Tables[0];
                ddlOfiDestino.DataBind();
                ddlOfiDestino_SelectedIndexChanged(null, null);

                txtOfiDestinoCod.Text = dt.Tables[0].Rows[0][0].ToString();

                dt = (new clsInformacion(objGen)).retCheqPagosSucursal(objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, out sError);
                ddlNomBanco.DataTextField = "BAN_SRS";
                ddlNomBanco.DataValueField = "BAN_CODIGO";
                ddlNomBanco.DataSource = dt.Tables[0];
                ddlNomBanco.DataBind();
                ddlNomBanco_SelectedIndexChanged(null, null);

                txtCuentaDelBanco.Text = dt.Tables[0].Rows[0][2].ToString();
                txtCodBanco.Text = dt.Tables[0].Rows[0][0].ToString();

                dt = (new clsInformacion(objGen)).entregaBancoLista(objUse.SCodigoEmp, out sError);
                ddlBancoLista.DataTextField = "BAN_SRS";
                ddlBancoLista.DataValueField = "BAN_CODIGO";
                ddlBancoLista.DataSource = dt.Tables[0];
                ddlBancoLista.DataBind();
                ddlBancoLista_SelectedIndexChanged(null, null);

                txtCodBancoLista.Text = dt.Tables[0].Rows[0][0].ToString();


                dtt = new DataTable();
                dtt.Columns.Add("BANCO");
                dtt.Columns.Add("CUENTA BANCO");
                dtt.Columns.Add("# CHEQUE");
                dtt.Columns.Add("SUCURSAL DESTINO");
                dtt.Columns.Add("OFICINA DESTINO");
                dtt.Columns.Add("FECHA INGRESO");
                ViewState["dtt"] = dtt;
            }

            cmdImprimir.Attributes.Add("style", "Display:none;");
            cmdGuardar.Attributes.Add("style", "Display:none;");
        }
        catch { }
 
    }

    protected void cmbMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            txtMoneda0.Text = cmbMoneda.SelectedValue.ToString();
            
        }
        catch
        {            
            txtMoneda0.Focus();
        }
    }

    protected void ddlOfiDestino_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt = (new clsAccesos(objGen)).CargarDatosSucursal("1", out sError);
            string sCodigo = ddlOfiDestino.SelectedValue.ToString();
            txtOfiDestinoCod.Text = dt.Tables[0].Rows[ddlOfiDestino.SelectedIndex][0].ToString();

            dt = (new clsAccesos(objGen)).CargarDatosAgencia(objUse.SCodigoEmp, objUse.SCodSuc, "F",out sError);
            
            ddlSucDestino.DataTextField = "descripcion";
            ddlSucDestino.DataValueField = "codigo_agencia";
            ddlSucDestino.DataSource = dt.Tables[0];
            ddlSucDestino.DataBind();
            ddlSucDestino_SelectedIndexChanged(null, null);

            txtSucDestinoCod.Text = dt.Tables[0].Rows[0][0].ToString();
            generaCHEQUES();

        }
        catch
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS SUCURSAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " ERROR : CARGAR DATOS SUCURSAL";

                return;
            }
            else
            {

                lblMensaje.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }

    
    protected void ddlSucDestino_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt = (new clsAccesos(objGen)).CargarDatosAgencia(objUse.SCodigoEmp, objUse.SCodSuc,"F", out sError);
            txtSucDestinoCod.Text = dt.Tables[0].Rows[ddlSucDestino.SelectedIndex][0].ToString();
            generaCHEQUES();
        }
        catch
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS AGENCIA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " ERROR : CARGAR DATOS AGENCIA";

                return;
            }
            else
            {

                lblMensaje.Text = "sMensajeErrorAUDI: " + sMensajeErrorAUDI + " sEtiquetaAUDI: " + sEtiquetaAUDI;
                return;
            }
        }
    }

    

    private void generaCHEQUES()
    {
        int i = Convert.ToInt16(txtRInicial.Text);
        int f = Convert.ToInt16(txtRFinal.Text);

        if (i <= f)
        {
            //objUsario objUse = (objUsario)Session["usuarios"];
            //objGeneral objGen = (objGeneral)Session["servidor"];

            //DataSet dt = (new clsAccesos(objGen)).CargarDatosSucursal(objUse.SCodigoEmp, out sError);
            //string s1 = dt.Tables[0].Rows[ddlOfiDestino.SelectedIndex][0].ToString();
            //string s2 = dt.Tables[0].Rows[ddlOfiDestino.SelectedIndex][1].ToString();
            //dt = (new clsAccesos(objGen)).CargarDatosAgencia(objUse.SCodigoEmp, objUse.SCodSuc, out sError);
            //string s3 = dt.Tables[0].Rows[ddlSucDestino.SelectedIndex][0].ToString();
            //string s4 = dt.Tables[0].Rows[ddlSucDestino.SelectedIndex][1].ToString();

            dtt = (DataTable)ViewState["dtt"];
            dtt.Rows.Clear();
            for (int j = i; j < f + 1; j++)
            {
                DataRow fila = dtt.NewRow();
                fila["BANCO"] = ddlNomBanco.SelectedItem.Text;
                fila["CUENTA BANCO"] = txtCodBanco.Text;
                fila["# CHEQUE"] = j.ToString();
                fila["SUCURSAL DESTINO"] = ddlSucDestino.SelectedItem.Text;
                fila["OFICINA DESTINO"] = ddlOfiDestino.SelectedItem.Text;
                fila["FECHA INGRESO"] = System.DateTime.Now.ToString();
                dtt.Rows.Add(fila);
            }
            dtt.AcceptChanges();
            grdCheques.DataSource = dtt;
            grdCheques.DataBind();
        }
        else
        {
            OKMessageBox1.ShowMessage("Error al seleccionar Rangos");
            txtRInicial.Text = "1";
            txtRFinal.Text = "2";
            grdCheques.DataSource = null;
            grdCheques.DataBind();
        }
        cmdImprimir.Attributes.Remove("style");
        cmdGuardar.Attributes.Remove("style");
    }

    protected void cmdGuardar_Click(object sender, EventArgs e)
    {//
        string sPVError = "";
        string sError = "";
        string sSecuencia;
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            dtt = (DataTable)ViewState["dtt"];
            if ((new clsTransaccion(objGen)).entregaChequesCabDet(objUse.SCodigoEmp, txtRInicial.Text, txtRFinal.Text, txtCodBanco.Text, txtCuentaDelBanco.Text, objUse.SCodSuc, objUse.SCodAge,
            txtSucDestinoCod.Text, txtOfiDestinoCod.Text, objUse.SCodigoUser, System.DateTime.Now.ToString(), dtt, out sSecuencia, out sPVError, out sError))
            {
                if (sPVError.Length == 0 && sError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Se han guardado correctamente los Cheques con el número de secuencia: " + sSecuencia);
                    txtRInicial.Text = "1";
                    txtRFinal.Text = "2";
                    grdCheques.DataSource = null;
                    grdCheques.DataBind();
                }
                else
                 
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ENTREGA CHEQUES CABECERA DETALLE", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ENTREGA CHEQUES CABECERA DETALLE");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ENTREGA CHEQUES CABECERA DETALLE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ENTREGA CHEQUES CABECERA DETALLE");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ENTREGA CHEQUES CABECERA DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ENTREGA CHEQUES CABECERA DETALLE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
   
    protected void cmdImprimir_Click(object sender, EventArgs e)
    {

    }
    
    protected void cmdBuscar_Click(object sender, EventArgs e)
    {//genera certificados -- prototipo
        //generaCertificados();

        ////ReportParameterCollection reportpa = new ReportParameterCollection();
        ////reportpa.Add(new ReportParameter("rpoforigen", lblOfiOrigen.Text));
        ////reportpa.Add(new ReportParameter("rpsucorigen", lblSucOrigen.Text));
        ////reportpa.Add(new ReportParameter("rpofdestino", ddlOfiDestino.SelectedItem.Text));
        ////reportpa.Add(new ReportParameter("rpsucdestino", ddlSucDestino.SelectedItem.Text));
        ////reportpa.Add(new ReportParameter("rprinical", txtRInicial.Text));
        ////reportpa.Add(new ReportParameter("rprfinal", txtRFinal.Text));

        ////ReportViewer1.LocalReport.SetParameters(reportpa);
        //dsCertficados ds = new dsCertficados();

        ///////////////7
        //DataTable dt = ds.Tables[0];


        //dt.Rows.Clear();
        //for (int i = 0; i < grdCertificados.Rows.Count; i++)
        //{
        //    DataRow fila = dt.NewRow();
        //    fila["num_Certificado"] = grdCertificados.Rows[i].Cells[0].Text;
        //    fila["Sucursal_Destino"] = grdCertificados.Rows[i].Cells[1].Text;
        //    fila["Oficina_Destino"] = grdCertificados.Rows[i].Cells[2].Text;
        //    fila["Fecha_Ingreso"] = System.DateTime.Now.ToString();

        //    dt.Rows.Add(fila);
        //}

        ////ReportDataSource rp = new ReportDataSource("DataSet1", dt);
        ////ReportViewer1.LocalReport.DataSources.Clear();
        ////ReportViewer1.LocalReport.DataSources.Add(rp);

        ///////////////////
        ////ReportViewer1.LocalReport.Refresh();

        

    }
    protected void btcancela_Click(object sender, EventArgs e)
    {

    }
    protected void ddlNomBanco_SelectedIndexChanged(object sender, EventArgs e)
    {//Im Dr Rockzo
        txtCodBanco.Text = ddlNomBanco.SelectedValue;
    }
    protected void cmdGenera_Click(object sender, EventArgs e)
    {
        generaCHEQUES();
    }
    protected void txtCuentaDelBanco_TextChanged(object sender, EventArgs e)
    {
        generaCHEQUES();
    }
    protected void txtSucDestinoCod_TextChanged(object sender, EventArgs e)
    {
        try
        {
            ddlSucDestino.SelectedValue = txtSucDestinoCod.Text;
        }
        catch { }
    }
    protected void txtOfiDestinoCod_TextChanged(object sender, EventArgs e)
    {
        try
        {
            ddlOfiDestino.SelectedValue = txtOfiDestinoCod.Text;
        }
        catch { }
    }
    protected void txtCodBanco_TextChanged(object sender, EventArgs e)
    {
        try
        {
            ddlNomBanco.SelectedValue = txtCodBanco.Text;
        }
        catch { }
    }

    protected void ddlBancoLista_SelectedIndexChanged(object sender, EventArgs e)
    {//I do cocaine!!
        txtCodBancoLista.Text = ddlBancoLista.SelectedValue;
        cargaSecuencias();

        if (IsPostBack)
            cmdBuscara_ModalPopupExtender.Show();
    }

    protected void txtCodBancoLista_TextChanged(object sender, EventArgs e)
    {
        try
        {
            ddlBancoLista.SelectedValue = txtCodBancoLista.Text;
            cargaSecuencias();
            cmdBuscara_ModalPopupExtender.Show();
        }
        catch { }
    }

    private void cargaSecuencias()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dt = (new clsInformacion(objGen)).entregaListaSecuencias(objUse.SCodigoEmp, ddlBancoLista.SelectedValue, out sError);
            grdSecuencias.DataSource = dt.Tables[0];
            grdSecuencias.DataBind();          
        }
        catch { } 
    }

    protected void grdSecuencias_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            try
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];
                DataSet ds = (new clsInformacion(objGen)).buscaChequesXSecuencia(objUse.SCodigoEmp, ddlBancoLista.SelectedValue, 
                    grdSecuencias.Rows[rowNum].Cells[0].Text, out sError);

                DataTable dt = ds.Tables[0];//cabecera

                lblOfiOrigen.Text = dt.Rows[0]["CODIGO_AGENCIA"].ToString();
                lblSucOrigen.Text = dt.Rows[0]["CODIGO_SUCURSAL"].ToString();
                ddlOfiDestino.SelectedValue = dt.Rows[0]["CODIGO_SUCURSAL_DEST"].ToString();
                txtOfiDestinoCod.Text = dt.Rows[0]["CODIGO_SUCURSAL_DEST"].ToString();
                ddlNomBanco.SelectedValue = dt.Rows[0]["CODIGO_BANCO"].ToString();
                txtCuentaDelBanco.Text = dt.Rows[0]["CUENTA_BANCO"].ToString();
                txtCodBanco.Text = dt.Rows[0]["CODIGO_BANCO"].ToString();
                txtRInicial.Text = dt.Rows[0]["RANGO_DESDE_CH"].ToString();
                txtRFinal.Text = dt.Rows[0]["RANGO_HASTA_CH"].ToString();

                //detalle

                grdCheques.DataSource = null;
                grdCheques.DataBind();

                grdCheques.DataSource = ds.Tables[1];
                grdCheques.DataBind();
            }
            catch { }
           
        }
    }


    protected void cmdLimpia_Click(object sender, EventArgs e)
    {
        grdCheques.DataSource = null;
        grdCheques.DataBind();
        txtRInicial.Text = "1";
        txtRFinal.Text = "1";
    }
}