using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sError = "", sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "C11_F_CAJ09_PCH";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            DataSet dt1 = (new clsInformacion((objGeneral)Session["servidor"])).CargarMoneda(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);

            cmbMoneda.DataTextField = "descripcion_moneda";
            cmbMoneda.DataValueField = "codigo_moneda";
            cmbMoneda.DataSource = dt1.Tables[0];
            cmbMoneda.DataBind();
            cmbMoneda_SelectedIndexChanged(null, null);

            dt1 = (new clsProtestosCheques((objGeneral)Session["servidor"])).CargarDatosBancos(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            cmbBanco.DataTextField = "NOMBRE";
            cmbBanco.DataValueField = "CODIGO_BANCO";
            cmbBanco.DataSource = dt1.Tables[0];
            cmbBanco.DataBind();
            cmbBanco_SelectedIndexChanged(null, null);

            cmdGrabar.Style.Add("display", "none");
            Panel1.Style.Add("display", "none");
            Panel2.Style.Add("display", "none");
            txtBanco.Focus();

            txtNumCuentaCheque.Attributes.Add("style", "TEXT-ALIGN: right");
            txtNumCheque.Attributes.Add("style", "TEXT-ALIGN: right");
            txtValorCheque.Attributes.Add("style", "TEXT-ALIGN: right");
            txtNumCuenta.Attributes.Add("style", "TEXT-ALIGN: right");
            txtSaldoDisponible.Attributes.Add("style", "TEXT-ALIGN: right");
            txtSaldoBloqueado.Attributes.Add("style", "TEXT-ALIGN: right");


        }
    }
    protected void txtMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbMoneda.SelectedValue = txtMoneda.Text;
            lblMenMoneda.Text = "";
        }
        catch
        {
            lblMenMoneda.Text = "No Existe La Moneda";
            txtMoneda.Focus();
        }
    }
    protected void cmbMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtMoneda.Text = cmbMoneda.SelectedValue.ToString();
    }
    protected void txtBanco_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbBanco.SelectedValue = txtBanco.Text;
            lblMenBanco.Text = "";
            txtNumCuentaCheque.Focus();
        }
        catch
        {
            lblMenBanco.Text = "No Existe El Banco";
            cmdGrabar.Style.Add("display", "none");
            Panel1.Style.Add("display", "none");
            Panel2.Style.Add("display", "none");
            txtBanco.Focus();
        }
    }
    protected void cmbBanco_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtBanco.Text = cmbBanco.SelectedValue.ToString();
        txtNumCuentaCheque.Focus();
    }
    protected void cmdCargaCheque_Click(object sender, EventArgs e)
    {
        if (txtBanco.Text.Trim().Length == 0)
        {
            OKMessageBox1.ShowMessage("Ingrese el Banco", "Alerta");
            cmdGrabar.Style.Add("display", "none");
            Panel1.Style.Add("display", "none");
            Panel2.Style.Add("display", "none");
        }
        else
            if (txtNumCuentaCheque.Text.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("Ingrese el Numero de Cuenta del Cheque", "Alerta");
                cmdGrabar.Style.Add("display", "none");
                Panel1.Style.Add("display", "none");
                Panel2.Style.Add("display", "none");
            }
            else
                if (txtNumCheque.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Ingrese el Numero del Cheque", "Alerta");
                    cmdGrabar.Style.Add("display", "none");
                    Panel1.Style.Add("display", "none");
                    Panel2.Style.Add("display", "none");
                }
                else
                    if (txtValorCheque.Text.Trim().Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Ingrese el Valor del Cheque", "Alerta");
                        cmdGrabar.Style.Add("display", "none");
                        Panel1.Style.Add("display", "none");
                        Panel2.Style.Add("display", "none");
                    }
                    else
                        if (txtObservaciones.Text.Trim().Length == 0)
                        {
                            OKMessageBox1.ShowMessage("Ingrese las Observaciones del Cheque", "Alerta");
                            cmdGrabar.Style.Add("display", "none");
                            Panel1.Style.Add("display", "none");
                            Panel2.Style.Add("display", "none");
                        }
                        else
                        {
                            DataSet dt = (new clsProtestosCheques((objGeneral)Session["servidor"])).CargarDatosChequeProtestado(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        txtMoneda.Text, txtBanco.Text, txtNumCuentaCheque.Text, txtNumCheque.Text,
                                                                                        txtValorCheque.Text, out sError);
                            if (dt.Tables[0].Rows.Count > 0)
                            {
                                txtCodigoSocio.Text = dt.Tables[0].Rows[0]["codigo_socio"].ToString();
                                txtNumIdentificacion.Text = dt.Tables[0].Rows[0]["mcli_numero_id"].ToString();
                                txtNombreSocio.Text = dt.Tables[0].Rows[0]["nombres_socio"].ToString();
                                txtNumCuenta.Text = dt.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString();
                                txtSaldoDisponible.Text = dt.Tables[0].Rows[0]["cuen_saldo_disp"].ToString();
                                txtSaldoBloqueado.Text = dt.Tables[0].Rows[0]["valor_bloqueo_ch"].ToString();
                                
                                grdCheques.DataSource = dt.Tables[0];
                                grdCheques.DataBind();

                                cmdGrabar.Style.Add("display", "");
                                Panel1.Style.Add("display", "");
                                Panel2.Style.Add("display", "");
                            }
                            else
                            {
                                OKMessageBox1.ShowMessage("No Existe El Cheque", "Alerta");
                                cmdGrabar.Style.Add("display", "none");
                                Panel1.Style.Add("display", "none");
                                Panel2.Style.Add("display", "none");
                            }
                        }
    }
    protected void cmdGrabar_Click(object sender, EventArgs e)
    {
        Decimal dPagoTotal = 0; // Convert.ToDecimal(txtValorCheque.Text) + Convert.ToDecimal(txtValorProtestoBanco.Text) + Convert.ToDecimal(txtValorProtestoCooperativa.Text);
        for (int i = 0; i < grdCheques.Rows.Count; i++)
        {
            if (((CheckBox)grdCheques.Rows[i].FindControl("chkSelecciona")).Checked)
            {
                dPagoTotal = Convert.ToDecimal(((TextBox)grdCheques.Rows[i].FindControl("txtProtValorBanco")).Text) +
                            Convert.ToDecimal(((TextBox)grdCheques.Rows[i].FindControl("txtValorProtCoop")).Text);
                break;
            }
        }

        if (dPagoTotal <= Convert.ToDecimal(txtSaldoDisponible.Text))
        {
            //pago total
            for (int i = 0; i < grdCheques.Rows.Count; i++)
            {
                if (((CheckBox)grdCheques.Rows[i].FindControl("chkSelecciona")).Checked)
                {
                    string sPVError;
                    if ((new clsProtestosCheques((objGeneral)Session["servidor"])).GrabarTransaccionDebitoTotal(((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text,
                                                                                        ((Label)grdCheques.Rows[i].FindControl("lblActividadFinanciera")).Text, ((Label)grdCheques.Rows[i].FindControl("lblCodigoProducto")).Text,
                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                        Convert.ToDateTime(((Label)grdCheques.Rows[i].FindControl("lblFechaDepBanco")).Text).ToString(clsVariables.SFormatoFecha),
                                                                                        txtValorCheque.Text, ((TextBox)grdCheques.Rows[i].FindControl("txtProtValorBanco")).Text, ((TextBox)grdCheques.Rows[i].FindControl("txtValorProtCoop")).Text,
                                                                                        txtCodigoSocio.Text, ((Label)grdCheques.Rows[i].FindControl("lblNumCuentaSocio")).Text, txtBanco.Text, ((Label)grdCheques.Rows[i].FindControl("lblNumCuentaCte")).Text,
                                                                                        ((Label)grdCheques.Rows[i].FindControl("lblNumCheque")).Text, ((Label)grdCheques.Rows[i].FindControl("lblDias")).Text, ((Label)grdCheques.Rows[i].FindControl("lblCodigoTransaccion")).Text,
                                                                                        ((Label)grdCheques.Rows[i].FindControl("lblCodigoConcepto")).Text, ((DropDownList)grdCheques.Rows[i].FindControl("cmbDibitarProtesto")).SelectedValue,
                                                                                        ((DropDownList)grdCheques.Rows[i].FindControl("cmbContabiliza")).SelectedValue, ((Label)grdCheques.Rows[i].FindControl("lblCodigoBanco")).Text,
                                                                                        txtObservaciones.Text, ((objUsario)Session["usuarios"]).SNombreMaquina, out sPVError, out sError))
                    {
                        if (sPVError.Trim().Length != 0)
                            lblMensaje.Text = sPVError;
                        else
                            lblMensaje.Text = "Exitosamente";
                        break;
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABAR TRANSACCION DEBITO", "" + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " ERROR : GRABAR TRANSACCION DEBITO";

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
        }
        else
        {
            if (dPagoTotal <= Convert.ToDecimal(txtSaldoBloqueado.Text))
            {
                //pago total
                for (int i = 0; i < grdCheques.Rows.Count; i++)
                {
                    if (((CheckBox)grdCheques.Rows[i].FindControl("chkSelecciona")).Checked)
                    {
                        string sPVError;
                        if ((new clsProtestosCheques((objGeneral)Session["servidor"])).GrabarTransaccionDebitoTotal(((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text,
                                                                                            ((Label)grdCheques.Rows[i].FindControl("lblActividadFinanciera")).Text, ((Label)grdCheques.Rows[i].FindControl("lblCodigoProducto")).Text,
                                                                                            ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                            Convert.ToDateTime(((Label)grdCheques.Rows[i].FindControl("lblFechaDepBanco")).Text).ToString(clsVariables.SFormatoFecha),
                                                                                            txtValorCheque.Text, ((TextBox)grdCheques.Rows[i].FindControl("txtProtValorBanco")).Text, ((TextBox)grdCheques.Rows[i].FindControl("txtValorProtCoop")).Text,
                                                                                            txtCodigoSocio.Text, ((Label)grdCheques.Rows[i].FindControl("lblNumCuentaSocio")).Text, txtBanco.Text, ((Label)grdCheques.Rows[i].FindControl("lblNumCuentaCte")).Text,
                                                                                            ((Label)grdCheques.Rows[i].FindControl("lblNumCheque")).Text, ((Label)grdCheques.Rows[i].FindControl("lblDias")).Text, ((Label)grdCheques.Rows[i].FindControl("lblCodigoTransaccion")).Text,
                                                                                            ((Label)grdCheques.Rows[i].FindControl("lblCodigoConcepto")).Text, ((DropDownList)grdCheques.Rows[i].FindControl("cmbDibitarProtesto")).SelectedValue,
                                                                                            ((DropDownList)grdCheques.Rows[i].FindControl("cmbContabiliza")).SelectedValue, ((Label)grdCheques.Rows[i].FindControl("lblCodigoBanco")).Text,
                                                                                            txtObservaciones.Text, ((objUsario)Session["usuarios"]).SNombreMaquina, out sPVError, out sError))
                        {
                            if (sPVError.Trim().Length != 0)
                                lblMensaje.Text = sPVError;
                            else
                                lblMensaje.Text = "Exitosamente";
                            break;
                        }
                        else
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABAR TRANSACCION DEBITO", "" + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " ERROR : GRABAR TRANSACCION DEBITO";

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
            }
            else
            {
                //pago parcial
                for (int i = 0; i < grdCheques.Rows.Count; i++)
                {
                    if (((CheckBox)grdCheques.Rows[i].FindControl("chkSelecciona")).Checked)
                    {
                        string sPVError;
                        if ((new clsProtestosCheques((objGeneral)Session["servidor"])).GrabarTransaccionDebitoParcial(((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text,
                                                                                            ((Label)grdCheques.Rows[i].FindControl("lblActividadFinanciera")).Text, ((Label)grdCheques.Rows[i].FindControl("lblCodigoProducto")).Text,
                                                                                            ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                            txtValorCheque.Text, ((TextBox)grdCheques.Rows[i].FindControl("txtProtValorBanco")).Text, ((TextBox)grdCheques.Rows[i].FindControl("txtValorProtCoop")).Text,
                                                                                            txtCodigoSocio.Text, ((Label)grdCheques.Rows[i].FindControl("lblNumCuentaSocio")).Text, txtBanco.Text, ((Label)grdCheques.Rows[i].FindControl("lblNumCuentaCte")).Text,
                                                                                            ((Label)grdCheques.Rows[i].FindControl("lblNumCheque")).Text, ((Label)grdCheques.Rows[i].FindControl("lblDias")).Text, ((Label)grdCheques.Rows[i].FindControl("lblCodigoTransaccion")).Text,
                                                                                            ((Label)grdCheques.Rows[i].FindControl("lblCodigoConcepto")).Text, ((Label)grdCheques.Rows[i].FindControl("lblNumTransaccion")).Text,
                                                                                            ((DropDownList)grdCheques.Rows[i].FindControl("cmbDibitarProtesto")).SelectedValue, ((DropDownList)grdCheques.Rows[i].FindControl("cmbContabiliza")).SelectedValue,
                                                                                            ((Label)grdCheques.Rows[i].FindControl("lblCodigoBanco")).Text, txtObservaciones.Text, ((objUsario)Session["usuarios"]).SNombreMaquina, out sPVError, out sError))
                        {
                            if (sPVError.Trim().Length != 0)
                            {
                                lblMensaje.Text = sPVError;
                            }
                            else
                                lblMensaje.Text = "Exitosamente";
                            break;
                        }
                        else
                        {
                            // lblMensaje.Text = sError;

                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABAR TRANSACCION DEBITO", "" + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " ERROR : GRABAR TRANSACCION DEBITO";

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
            }
        }

        
        //txtBanco.Text = "";
        //txtNumCuentaCheque.Text = "";
        //txtNumCheque.Text = "";
        //txtValorCheque.Text = "";

        //txtCodigoSocio.Text = "";
        //txtNumIdentificacion.Text = "";
        //txtNombreSocio.Text = "";
        //txtNumCuenta.Text = "";
        //txtSaldoDisponible.Text = "";
        //txtSaldoBloqueado.Text = "";
        
        //cmbBanco.SelectedIndex = 0;
        //cmbBanco_SelectedIndexChanged(null, null);
        //txtBanco.Focus();

    }
}