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
using Neodynamic.SDK.Web;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Net;
using CapaDeDatosCaja;
using System.Diagnostics;
using CapaDeDatosLiquidacionCuentas;
using CapaDeValidacion;

public partial class SolicitudLiquidacionCta : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "B36_F_SOLI_LIQUID_CTA";

    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            try
            {
                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet dti = (new clsInformacion(objGen)).CargarMonedaTipo(objUse.SCodigoEmp, out sError);
                if (sError.Length == 0)
                {
                    cmbMoneda.DataSource = dti.Tables[0];
                    cmbMoneda.DataTextField = "descripcion_moneda";
                    cmbMoneda.DataValueField = "CODIGO_MONEDA";
                    cmbMoneda.DataBind();
                    cmbMoneda_TextChanged(null, null);

                    cmbMoneda.DataBind();
                    txtMoneda0.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : TIPO MONEDA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : TIPO MONEDA");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TIPO MONEDA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TIPO MONEDA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            tabla1.Visible = false;
            tabla2.Visible = false;
            tab3.Visible = false;
            tab4.Visible = false;


        }

        /*///////////////////////////////////////////////////////////////////////////
         //////////////////////////CODIGO AGREGADO/////////////////////////////////////////
         /////////////////////////////////////////////////////////////////////////*/
        lblCU.Text = Request.QueryString["valor1"];
        if (Page.Request.QueryString["valor1"] != null && !Page.IsPostBack)
        {
            try
            {
                txtCodigoSocio.Text = Request.QueryString["valor2"];
                CargarDatos();
            }
            catch (Exception)
            {
            }


        }
        /*//////////////////////////////////////////////////////////////////////////////////
         ///////////////////////////////////////////////////////////////////////////////////
         ///////////////////////////////////////////////////////////////////////////////////*/

        if (ddlMotivos.SelectedValue.Equals("1"))
        {
            //lblOtroMot.Visible = true;
            //txtMotivosalida.Visible = true;
            lblNombreSolicitante.Visible = true;
            txtNombreSoli.Visible = true;
            lblCedulaSolicitante.Visible = true;
            txtCedulaSoli.Visible = true;
            txtNombreSoli.Enabled = true;
            txtCedulaSoli.Enabled = true;
        }

    }

    /*///////////////////////////////////////////////////////////////////////////
         //////////////////////////CODIGO AGREGADO/////////////////////////////////////////
         //////////////////////////PERMITE CARGAR LOS DATOS////////////////////////////////*/
    private void CargarDatos()
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        /*
                try
                {
                    DataSet dt = (new clsEstadoCuenta((objGeneral)Session["servidor"])).CargarDatosSocios(((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda0.Text, "1", "1", txtNumeroCuenta.Text, out sError);
                    if (sError.Length == 0)
                    {
                        txtNombreCuenta.Text = dt.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString();
                        lblCodigoSocio.Text = dt.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString();
                        txtNumeroCuenta.Text = dt.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString();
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

                */
        try
        {
            cmdImpSolicitudPDF.Visible = false;

            r2d2 rd = new r2d2();
            List<string> L = rd.sith(txtCodigoSocio.Text);
            txtCodigoSocio.Text = L[0].ToString();

            string sCodSucPer, sNomSucPer, sCodAgenPer, sNomAgenPer, sNumID, sCamSucur, sMenCamSucur, NombreSocio, sMensajeria;
            DataSet dt2 = (new clsInformacion(objGen)).devuelveEstadoEconomicoSocio(objUse.SCodigoEmp, txtCodigoSocio.Text, out sCodSucPer, out sNomSucPer, out sCodAgenPer, out sNomAgenPer, out sNumID, out sCamSucur, out sMenCamSucur, out NombreSocio, out sMensajeria, out sError);

            DataSet dsAhP = ((new clsInformacion(objGen)).CargarDatosSql("select count(codigo_socio) as ahorrP "
                                                                        + "from Capta_Cab_Ahorro_Programado "
                                                                        + "where estado = 'N' and codigo_socio=" + txtCodigoSocio.Text, out sError));

            //string AhorroProgramado = dsAhP.Tables[0].Rows[0]["ahorrP"].ToString();

            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : AHORRO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : AHORRO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            if (dt2.Tables[1].Rows.Count != 0 || dt2.Tables[2].Rows.Count != 0 || dt2.Tables[3].Rows.Count != 0)
            {

                //txtMotivosalida.Enabled = false;
                txtNombreSoli.Enabled = false;
                txtCedulaSoli.Enabled = false;
                cmdGrabaSoliLiq.Visible = false;
                cmdImpSolicitudPDF.Visible = false;
                OKMessageBox1.ShowMessage(" No se puede solicitar un Cierre de Cta. El socio(a) posee obligaciones con la Cooperativa. ");

                //return;
            }
            else
            {
                if (dsAhP.Tables[0].Rows[0]["ahorrP"].ToString() != "0")
                {
                    lblMensajeria.Text = " No se puede solicitar un Cierre de Cta. El socio(a) posee obligaciones con la Cooperativa.";
                }
            }

            if (lblMensajeria.Text.Trim().Length != 0)
            {
                //txtMotivosalida.Enabled = false;
                txtNombreSoli.Enabled = false;
                txtCedulaSoli.Enabled = false;
                cmdGrabaSoliLiq.Visible = false;
                cmdImpSolicitudPDF.Visible = false;
                OKMessageBox1.ShowMessage(lblMensajeria.Text);
            }
            decimal dvalor = 0;
            for (int i = 0; i < dt2.Tables[0].Rows.Count; i++)
            {
                if (dt2.Tables[0].Rows[i]["DESCRIPCION"].ToString().Trim().Equals("AHORROS A LA VISTA") && dt2.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString().Trim().Equals("1"))
                {
                    lblNroCuentaAhorroVista.Text = dt2.Tables[0].Rows[i]["cuen_numero_cuenta"].ToString().Trim();
                }

                if (dt2.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString().Trim().Equals("2"))
                {
                    lblNroCuentaCertificados.Text = dt2.Tables[0].Rows[i]["cuen_numero_cuenta"].ToString().Trim();
                }

                if (dt2.Tables[0].Rows[i]["DESCRIPCION"].ToString().Trim().Equals("CERTIFICADOS") && dt2.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString().Trim().Equals("2"))
                {
                    //lblValorCuentaCertficado.Text = Convert.ToDecimal(dt2.Tables[0].Rows[i]["cuen_saldo_total"].ToString().Trim()).ToString("###,##0.00");
                    dvalor = Convert.ToDecimal(dt2.Tables[0].Rows[i]["cuen_saldo_total"].ToString()) + Convert.ToDecimal(dvalor);
                }
            }
            lblValorCuentaCertficado.Text = dvalor.ToString("###,##0.00");
            //if (sMensajeria.Trim().Length > 0 && sMensajeria.Trim() != "null")

            //    OKMessageBox1.ShowMessage(sMensajeria);

            try
            {
                gbPrueba.DataSource = dt2.Tables[0];
                gbPrueba.DataBind();

                txtCodSucursal.Text = sCodSucPer;
                txtNomSucursal.Text = sNomSucPer;
                txtCodAgencia.Text = sCodAgenPer;
                txtNomAgencia.Text = sNomAgenPer;
                txtCedula.Text = sNumID;
                txtNombreCuenta.Text = NombreSocio;

                if (dt2.Tables[0].Rows.Count != 0)
                {
                    tabla1.Visible = true;
                }
                else { tabla1.Visible = false; }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex);
            }
            try
            {
                gvCreConSocio.DataSource = dt2.Tables[1];
                gvCreConSocio.DataBind();
                if (dt2.Tables[1].Rows.Count != 0)
                {
                    tabla2.Visible = true;
                }
                else { tabla2.Visible = false; }
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS 1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS 1");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            try
            {
                grdInversiones.DataSource = dt2.Tables[2];
                grdInversiones.DataBind();
                if (dt2.Tables[2].Rows.Count != 0)
                {
                    tab3.Visible = true;
                }
                else { tab3.Visible = false; }
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS 2", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS 2");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            try
            {
                grdGarantias.DataSource = dt2.Tables[3];
                grdGarantias.DataBind();
                if (dt2.Tables[3].Rows.Count != 0)
                {
                    tab4.Visible = true;
                }
                else { tab4.Visible = false; }
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS 3", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS 3");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS 4", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS 4");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    /*//////////////////////////////////////////////////////////////////////////////////
         ///////////////////////////////////////////////////////////////////////////////////
         ///////////////////////////////////////////////////////////////////////////////////*/
    protected void cmbMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            txtMoneda0.Text = cmbMoneda.SelectedValue.ToString();
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : MONEDA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : MONEDA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
            //txtMoneda0.Text = "No existe";
            //txtMoneda0.Focus();
        }
    }

    protected void txtMoneda0_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbMoneda.SelectedValue = txtMoneda0.Text;
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : MONEDA 1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : MONEDA 1");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
            //txtMoneda0.Text = "No existe";
            //txtMoneda0.Focus();
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {//carga todo luego de busqueda
        CargarDatos();
    }



    /*/////////////////////////////////////////////////////////////////////////////////////
     /////////////////////////////CARGAR DATOS EN LAS GRILLAS/////////////////////////////
     ///////////////////////////SELECCIONAR DATOS Y CONSULTAR///////////////////////////////*/
    protected void gbPrueba_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblCU.Text = "" + 1;

            lblCuentaSo.Text = gbPrueba.SelectedRow.Cells[2].Text;
            lblProductoCod.Text = gbPrueba.SelectedRow.Cells[6].Text;
            Response.Redirect("ESTADOCUENTA.aspx?valor1=" + lblProductoCod.Text + "&valor2=" + lblCuentaSo.Text + "&valor3=" + lblCU.Text + "&valor4" + lblCodigoSocio.Text);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }
    //protected void gvCreConSocio_SelectedIndexChanged(object sender, EventArgs e)
    //   {

    ////PagCred.
    ////    SoliCred.

    //           //lblCU.Text = "" + 1;
    //           //lblNumCre.Text = gvCreConSocio.SelectedRow.Cells[2].Text;
    //           //Response.Redirect("PAGOSCREDITO.aspx?valor1=" + lblCodigoSocio.Text + "&valor2=" + lblCU.Text + "&valor3=" + lblNumCre.Text);



    //   }
    protected void grdInversiones_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblCU.Text = "" + 1;
            lblCodcer.Text = grdInversiones.SelectedRow.Cells[0].Text;
            Response.Redirect("CERTIFICADOSPLAZOFIJO.aspx?valor1=" + lblCU.Text + "&valor2=" + lblCodigoSocio.Text + "&valor3=" + lblCodcer.Text);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR INVERSIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR INVERSIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    /*/////////////////////////////////////////////////////////////////////////////////////
     ////////////////////////////////////////////////////////////////////////////////////*/
    protected void gvCreConSocio_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "PC")
        {
            lblCU.Text = "" + 1;
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string NC = ((Label)gvCreConSocio.Rows[rowNum].FindControl("lblNumCre1")).Text;
            lblNumCre.Text = NC;
            Response.Redirect("PAGOSCREDITO.aspx?valor1=" + lblCodigoSocio.Text + "&valor2=" + lblCU.Text + "&valor3=" + lblNumCre.Text);

        }
        if (e.CommandName == "SC")
        {
            lblCU.Text = "" + 1;
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string NC = ((Label)gvCreConSocio.Rows[rowNum].FindControl("lblNumCre1")).Text;
            string CP = ((Label)gvCreConSocio.Rows[rowNum].FindControl("lblCodPro")).Text;
            lblNumCre.Text = NC;
            lblCP.Text = CP;
            Response.Redirect("Credito/SolicitudCredito.aspx?valor1=" + lblCU.Text + "&valor2=" + lblCodigoSocio.Text + "&valor3=" + lblCP.Text + "&valor4=" + lblNumCre.Text);


        }
    }

    protected void cmdGrabaSoliLiq_Click(object sender, EventArgs e)
    {
        try
        {
            r2d2 r = new r2d2();

            string sMensajeError = "";
            bool resp = ((new clsLiquidarCuentas((objGeneral)Session["servidor"]))).verificarTarjeta(txtCedula.Text, out sMensajeError);
            if (!resp)
            {
                string sDevCodigoLiquidacion, sPVError;
                objUsario objUse = (objUsario)Session["usuarios"];

                string motivo = "";
                if (ddlMotivos.SelectedValue.Equals("1"))
                    motivo = "Solicitante: " + txtNombreSoli.Text + " Cedula: " + txtCedulaSoli.Text;
                else
                    motivo = txtMotivosalida.Text;


                if ((new clsLiquidarCuentas((objGeneral)Session["servidor"])).p_GrabarSolicitudLiqCtas(objUse.SCodigoEmp, objUse.SCodigoUser, objUse.SCodSuc, objUse.SCodAge,
                                                        "1", txtCedula.Text.Trim().Length == 0 ? "0" : txtCedula.Text, txtCodigoSocio.Text, "P", ddlMotivos.SelectedItem.Text, motivo, out sError))
                {
                    if (sError.Trim().Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Operación ejecutada exitosamente ");
                        cmdImpSolicitudPDF.Visible = true;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sError, "Mensaje");
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABA SOLICITUD", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABA SOLICITUD");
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
                OKMessageBox1.ShowMessage(sError, "No se puede guardar solicitud, " + sMensajeError);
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRABA SOLICITUD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GRABA SOLICITUD");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }


    //protected void cmdGrabaSoliLiq_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        string sMensajeError = "";
    //        bool resp = ((new clsLiquidarCuentas((objGeneral)Session["servidor"]))).verificarTarjeta("0105383681", out sMensajeError);

    //        if (sMensajeError.Length == 0)
    //        {

    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        StackTrace st = new StackTrace(ex, true);
    //        StackFrame frame = st.GetFrame(st.FrameCount - 1);

    //        string fileName = frame.GetFileName();
    //        string nombreMetodo = frame.GetMethod().DeclaringType.Name;
    //        int linea = frame.GetFileLineNumber();
    //        int columna = frame.GetFileColumnNumber();
    //        int codigo = frame.GetHashCode();

    //        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRABA SOLICITUD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
    //        if (sMensajeErrorAUDI.Length == 0)
    //        {
    //            OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GRABA SOLICITUD");
    //            return;
    //        }
    //        else
    //        {
    //            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
    //            return;
    //        }
    //    }
    //}

    r2d2 r = new r2d2();
    protected void cmdImpSolicitudPDF_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet ds = null;
            string FechaActual = System.DateTime.Now.ToString("dd/MM/yyyy"); ;
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\SolCierreCta_" + sIP + ".pdf";
            //string fic = r.pathTemp + @"temp\SolCierreCta.pdf";

            string sOutMeses, sOutDias;
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            ds = ((new clsInformacion(objGen)).CargarDatosSql(@"SELECT CIUDAD FROM SIFV_SUCURSALES S WHERE S.CODIGO_SUCURSAL IN (
                                                                SELECT CODIGO_AGENCIA FROM TABLE(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO(" + txtCodigoSocio.Text + ")))", out sError));

            string sCiudad = "";

            if (ds.Tables[0].Rows.Count != 0)
            {
                sCiudad = ds.Tables[0].Rows[0]["ciudad"].ToString().Trim();
            }

            clsTexto t = new clsTexto();

            //--------------INICIO PDF----------------

            //Document Doc = new Document(iTextSharp.text.PageSize.A4);
            //Doc.AddAuthor("Juancar Barrera");
            //Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            //Doc.SetMargins( 15.0f, 05.0f, 10.0f, 50);

            //Doc.SetMargins(25, 30, 05, 05);

            //  PdfWriter.GetInstance(Doc, new FileStream(fics, FileMode.Create));

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            //iTextSharp.text.Document Doc = new iTextSharp.text.Document();
            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Cooperativa CREA");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(45, 40, 45, 18);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();
            //iTextSharp.text.FontFactory.GetFont("Consolas", 9, iTextSharp.text.Font.NORMAL)
            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD);
            Font letraTitulo = FontFactory.GetFont(FontFactory.HELVETICA, 12, Font.BOLD);
            Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
            Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL);
            Font letracursiva = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.ITALIC);

            PdfPTable tfinf = new PdfPTable(8);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tfinf.WidthPercentage = 85;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tfinf.TotalWidth = page.Width - 90;                 //Le damos el tamaño de la tabla
            tfinf.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tfinf.HorizontalAlignment = 0;
            float[] widths = new float[] { .15f, .2f, .15f, .1f, .1f, .1f, .1f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tfinf.SetWidths(widths);                            //Agregamos los anchos a nuestra tabla

            PdfPTable tcab = new PdfPTable(3);
            tcab.WidthPercentage = 85;
            tcab.TotalWidth = page.Width - 90;
            tcab.LockedWidth = true;
            tcab.HorizontalAlignment = 0;
            float[] widthsCab = new float[] { .3f, .5f, .3f };
            tcab.SetWidths(widthsCab);
            tcab.SpacingBefore = 10f;

            PdfPTable tpag1 = new PdfPTable(4);
            tpag1.WidthPercentage = 100;
            tpag1.HorizontalAlignment = 0;
            float[] widthstpag1 = new float[] { .1f, .3f, .1f, .1f };
            tpag1.SetWidths(widthstpag1);

            PdfPTable tpag2 = new PdfPTable(3);
            tpag2.WidthPercentage = 100;
            tpag2.HorizontalAlignment = 0;
            float[] widthstpag2 = new float[] { .1f, .2f, .1f };
            tpag2.SetWidths(widthstpag2);

            PdfPTable tpag3 = new PdfPTable(3);
            tpag3.WidthPercentage = 100;
            tpag3.HorizontalAlignment = 0;
            float[] widthstpag3 = new float[] { .3f, .3f, .3f };
            tpag3.SetWidths(widthstpag3);

            PdfPTable tTitCert = new PdfPTable(6);
            tTitCert.WidthPercentage = 100;
            tTitCert.TotalWidth = page.Width - 90;
            tTitCert.HorizontalAlignment = 0;
            float[] widthstTitCert = new float[] { 0.25f, .1f, .1f, 0.18f, .1f, .1f };
            tTitCert.SetWidths(widthstTitCert);

            PdfPTable tDetCert = new PdfPTable(6);
            tDetCert.WidthPercentage = 100;
            tDetCert.TotalWidth = page.Width - 90;
            tDetCert.HorizontalAlignment = 0;
            float[] widthstDetCert = new float[] { 0.25f, .1f, .1f, 0.18f, .1f, .1f };
            tDetCert.SetWidths(widthstDetCert);
            //tDetComp.SpacingAfter = 01f;

            PdfPTable tTitCertDep = new PdfPTable(5);
            tTitCertDep.WidthPercentage = 100;
            tTitCertDep.TotalWidth = page.Width - 90;
            tTitCertDep.HorizontalAlignment = 0;
            float[] widthstTitCertDep = new float[] { 0.25f, .1f, 0.18f, .1f, .1f };
            tTitCertDep.SetWidths(widthstTitCertDep);

            PdfPTable tDetCertDep = new PdfPTable(5);
            tDetCertDep.WidthPercentage = 100;
            tDetCertDep.TotalWidth = page.Width - 90;
            tDetCertDep.HorizontalAlignment = 0;
            float[] widthstDetCertDep = new float[] { 0.25f, .1f, 0.18f, .1f, .1f };
            tDetCertDep.SetWidths(widthstDetCertDep);

            PdfPTable tRecuadro = new PdfPTable(5);
            tRecuadro.WidthPercentage = 100;
            tRecuadro.TotalWidth = page.Width - 90;
            float[] widthstRecuadro = new float[] { .3f, .1f, .1f, .1f, .1f };
            tRecuadro.SpacingAfter = 30f;
            // tRecuadro.SpacingBefore = 30f;


            PdfPTable tRecuadro1 = new PdfPTable(5);
            tRecuadro1.WidthPercentage = 100;
            tRecuadro1.TotalWidth = page.Width - 90;
            float[] widthstRecuadro1 = new float[] { .3f, .1f, .1f, .1f, .1f };


            PdfPCell celd1 = new PdfPCell(new Phrase("\n\n Solicitud de Cierre de Cuenta Certificados de Aportación \n\n", letraTitulo));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_CENTER;
            celd1.Colspan = 3;
            tcab.AddCell(celd1);

            PdfPCell celd2 = new PdfPCell(new Phrase("\n\n\nSeñor/a \n"
            + "Presidente del Consejo de Administración", letravalor));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
            celd2.Colspan = 3;
            tcab.AddCell(celd2);

            PdfPCell celd9 = new PdfPCell(new Phrase("Cooperativa de Ahorro y Credito CREA Limitada \n\n\n\n", letraTabla));
            celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd9.HorizontalAlignment = Element.ALIGN_LEFT;
            celd9.Colspan = 3;
            tcab.AddCell(celd9);

            PdfPCell celd3 = new PdfPCell(new Phrase("De mi Consideración:\n\n", letravalor));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd3.Colspan = 3;
            tcab.AddCell(celd3);

            if (ddlMotivos.SelectedValue.Equals("1"))
            {
                //PdfPCell celd4 = new PdfPCell(new Phrase("Yo,: " + txtMotivosalida.Text
                PdfPCell celd4 = new PdfPCell(new Phrase("Yo, " + txtNombreSoli.Text + " con número de documento de identidad " + txtCedulaSoli.Text
                + ", en calidad de heredero según posesión efectiva solicito a usted de la manera más comedida, se proceda al Cierre de la cuenta de Certificados de Aportación "
                + lblNroCuentaCertificados.Text + ", cuentas de ahorros y productos solicitados, que mantenga en esta Cooperativa el socio fallecido  " + txtNombreCuenta.Text
                + " con número de documento de identidad " + txtCedula.Text + ". \n\n\n"
                + "Solicito el pronunciamiento de la Cooperativa en el plazo máximo de 8 días laborables, ya que, de no tener respuesta, esta solicitud se entenderá aceptada. \n\n\n\n", letravalor));
                celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd4.Colspan = 3;
                tcab.AddCell(celd4);
            }
            else
            {
                PdfPCell celd4 = new PdfPCell(new Phrase("Yo, " + txtNombreCuenta.Text + ", con número de documento de identidad " + txtCedula.Text + ", "
                + "solicito a usted de la manera más comedida, se proceda al Cierre de la cuenta de Certificados de Aportación "
                + lblNroCuentaCertificados.Text + ", cuentas de ahorros y productos solicitados, que mantengo en esta Cooperativa. \n\n\n"
                + "De forma expresa, debo manifestar que conozco que, de acuerdo con la normativa legal vigente, si los valores que, por concepto de liquidación de haberes de exsocios, excediesen el 5% del capital social de la Institución financiera, esta solicitud no procederá.\n\n\n"
                + "Solicito el pronunciamiento de la Cooperativa en el plazo máximo de 90 días, ya que, de no tener respuesta, esta solicitud se entenderá aceptada. \n\n\n"
                + "Si desde la aprobación de esta solicitud han transcurrido más de 60 días y no me presentare en las oficinas de la Institución financiera para terminar el trámite, esta solicitud se entenderá caducada. \n\n\n\n", letravalor));
                celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd4.Colspan = 3;
                tcab.AddCell(celd4);
            }


            PdfPCell celd5 = new PdfPCell(new Phrase("Anticipo mis agradecimientos por la favorable acogida a la presente. \n\n\n\n\n", letravalor));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_LEFT;
            celd5.Colspan = 3;
            tcab.AddCell(celd5);

            /**
              PdfPCell celd1 = new PdfPCell(new Phrase("\n\n\n" + sCiudad + ", " + Convert.ToDateTime(FechaActual).ToString("dd") + " de " + Convert.ToDateTime(FechaActual).ToString("MMMM") + " de " + Convert.ToDateTime(FechaActual).ToString("yyyy"), letravalor));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_RIGHT;
            celd1.Colspan = 3;
            tcab.AddCell(celd1);
             
             */

            PdfPCell celd6 = new PdfPCell(new Phrase("\n\n\n" + sCiudad + ", " + Convert.ToDateTime(FechaActual).ToString("dd") + " de " + Convert.ToDateTime(FechaActual).ToString("MMMM") + " de " + Convert.ToDateTime(FechaActual).ToString("yyyy") + "\n\n\n", letravalor));
            celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd6.HorizontalAlignment = Element.ALIGN_RIGHT;
            celd6.Colspan = 3;
            tcab.AddCell(celd6);

            if (ddlMotivos.SelectedValue.Equals("1"))
            {

                PdfPCell celd7 = new PdfPCell(new Phrase(" Atentamente, \n\n\n\n\n\n\n\n\n"
                + txtNombreSoli.Text + "\n\n"
                + "ID: " + txtCedulaSoli.Text + "\n\n\n", letravalor));
                celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7.HorizontalAlignment = Element.ALIGN_CENTER;
                celd7.Colspan = 3;
                tcab.AddCell(celd7);
            }
            else
            {
                PdfPCell celd7 = new PdfPCell(new Phrase(" Atentamente, \n\n\n\n\n\n\n\n\n"
                 + txtNombreCuenta.Text + "\n\n"
                + "ID: " + txtCedula.Text + "\n\n\n", letravalor));
                celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7.HorizontalAlignment = Element.ALIGN_CENTER;
                celd7.Colspan = 3;
                tcab.AddCell(celd7);

            }


            PdfPCell celd8 = new PdfPCell(new Phrase("Nota: Norma Vigente Reglamento de la Ley Orgánica 453 y LOEPS  Art. 26 . \n\n\n\n\n", letracursiva));
            celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd8.HorizontalAlignment = Element.ALIGN_LEFT;
            celd8.Colspan = 3;
            tcab.AddCell(celd8);

            Doc.Add(tcab);

            System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new StringReader(html));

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
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRESION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRESION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlMotivos_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlMotivos.SelectedValue.Equals("1"))
        {
            lblOtroMot.Visible = false;
            txtMotivosalida.Visible = false;
            lblNombreSolicitante.Visible = true;
            txtNombreSoli.Visible = true;
            lblCedulaSolicitante.Visible = true;
            txtCedulaSoli.Visible = true;

        }
        else if (ddlMotivos.SelectedValue.Equals("5"))
        {
            lblOtroMot.Visible = true;
            txtMotivosalida.Visible = true;
            lblNombreSolicitante.Visible = false;
            txtNombreSoli.Visible = false;
            lblCedulaSolicitante.Visible = false;
            txtCedulaSoli.Visible = false;
        }
        else
        {
            lblNombreSolicitante.Visible = false;
            txtNombreSoli.Visible = false;
            lblCedulaSolicitante.Visible = false;
            txtCedulaSoli.Visible = false;
            lblOtroMot.Visible = false;
            txtMotivosalida.Visible = false;
        }

    }
}