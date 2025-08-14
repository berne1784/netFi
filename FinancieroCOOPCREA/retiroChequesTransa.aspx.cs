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
using CapaDeDatosCaja;

public partial class Default3 : System.Web.UI.Page
{
    /// <summary>
    /// ///////AUTOR: J.CHACHO
    /// </summary>

    string sError = "", sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "C21_F_CAJ_RETCHE_TRANSAC";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            try
            {
                txtFechaFix.Text = System.DateTime.Now.ToString();

                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];

                lblOfiOrigen.Text = objUse.SNomSuc;
                lblSucOrigen.Text = objUse.SNomAge;

                DataSet dt = (new clsAccesos(objGen)).CargarDatosSucursal(objUse.SCodigoEmp, out sError);
                ddlSucDestino.DataTextField = "descripcion";
                ddlSucDestino.DataValueField = "codigo_sucursal";
                ddlSucDestino.DataSource = dt.Tables[0];
                ddlSucDestino.DataBind();
                ddlSucDestino.Enabled = false;
                ddlSucDestino.SelectedValue = objUse.SCodSuc;
                ddlSucDestino_SelectedIndexChanged(null, null);


                dt = (new clsInformacion(objGen)).retCheqPagosSucursal(objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, out sError);
                ddlNomBanco.DataTextField = "BAN_SRS";
                ddlNomBanco.DataValueField = "BAN_CODIGO";
                ddlNomBanco.DataSource = dt.Tables[0];
                ddlNomBanco.DataBind();
                ddlNomBanco_SelectedIndexChanged(null, null);

                DataSet dti = (new clsInformacion(objGen)).CargarMonedaTipo(objUse.SCodigoEmp, out sError);
                cmbMoneda.DataSource = dti.Tables[0];
                cmbMoneda.DataTextField = "descripcion_moneda";
                cmbMoneda.DataValueField = "CODIGO_MONEDA";
                cmbMoneda.DataBind();
                cmbMoneda_TextChanged(null, null);

                string ss = new clsInformacion(objGen).validaAperturaCajaAP(objUse.SCodigoUser, objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, txtMoneda0.Text, out sError);

                if (ss.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Debe aperturar Caja", "Atención");
                    cmdTrae.Enabled = false;
                }
                else
                {
                    if (ss.Trim().Length >= 40)
                    {
                        OKMessageBox1.ShowMessage(ss, "Atención");
                        cmdTrae.Enabled = false;
                    }
                    else
                    {
                        listache.Visible = false;
                        tcumple.Visible = false;
                    }
                }


                listache.Visible = false;
                tcumple.Visible = false;

                txtDet0.Attributes.Add("readonly", "readonly");
                txtDet0_1.Attributes.Add("readonly", "readonly");
                txtDet1.Attributes.Add("readonly", "readonly");
                txtDet2.Attributes.Add("readonly", "readonly");
                txtDet3.Attributes.Add("readonly", "readonly");
                txtDet4.Attributes.Add("readonly", "readonly");
                txtDet5.Attributes.Add("readonly", "readonly");
                txtSaldoDispo.Attributes.Add("readonly", "readonly");
                txtId.Attributes.Add("readonly", "readonly");

                txtSaldoDispo.Attributes.Add("style", "TEXT-ALIGN: right");
                txtValor.Attributes.Add("style", "TEXT-ALIGN: right");
                txtComprobanteN.Attributes.Add("style", "TEXT-ALIGN: right");
                txtDet1.Attributes.Add("style", "TEXT-ALIGN: right");
                txtDet2.Attributes.Add("style", "TEXT-ALIGN: right");
                txtDet3.Attributes.Add("style", "TEXT-ALIGN: right");
                txtDet4.Attributes.Add("style", "TEXT-ALIGN: right");
                txtMoneda0.Attributes.Add("style", "TEXT-ALIGN: right");
                txtCuenta1.Attributes.Add("style", "TEXT-ALIGN: right");
                txtId.Attributes.Add("style", "TEXT-ALIGN: right");
                txtCuenA.Attributes.Add("style", "TEXT-ALIGN: right");


            }
            catch
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA APERTURA CAJA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    lblMensaje.Text = "sMensajeAUDI: " + sMensajeAUDI + " Tipo: " + " ERROR : VALIDA APERTURA CAJA";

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

    protected void ddlOfiDestino_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt = (new clsAccesos(objGen)).CargarDatosAgencia(objUse.SCodigoEmp, txtSucDestinoCod.Text, "F", out sError);
            txtSucDestinoCod.Text = dt.Tables[0].Rows[ddlSucDestino.SelectedIndex][0].ToString();
            traeCheques();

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

    protected void ddlSucDestino_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt = (new clsAccesos(objGen)).CargarDatosSucursal("1", out sError);
            string sCodigo = ddlSucDestino.SelectedValue.ToString();
            txtSucDestinoCod.Text = dt.Tables[0].Rows[ddlSucDestino.SelectedIndex][0].ToString();

            dt = (new clsAccesos(objGen)).CargarDatosAgencia(objUse.SCodigoEmp, sCodigo, "F", out sError);

            ddlOfiDestino.DataTextField = "descripcion";
            ddlOfiDestino.DataValueField = "codigo_agencia";
            ddlOfiDestino.DataSource = dt.Tables[0];
            ddlOfiDestino.DataBind();
            ddlOfiDestino_SelectedIndexChanged(null, null);
            txtOfiDestinoCod.Text = dt.Tables[0].Rows[0][0].ToString();
            ddlOfiDestino.Enabled = false;

            traeCheques();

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

    protected void ddlNomBanco_SelectedIndexChanged(object sender, EventArgs e)
    {//Im Dr Rockzo
        txtCodBanco.Text = ddlNomBanco.SelectedValue;
    }

    private void traeCheques()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt = (new clsInformacion(objGen)).devuelveChequesPendientes(objUse.SCodigoEmp, txtSucDestinoCod.Text, txtOfiDestinoCod.Text, txtCodBanco.Text, out sError);
            grdCheques.DataSource = dt.Tables[0];
            grdCheques.DataBind();
            if (grdCheques.Rows.Count > 0)
                listache.Visible = true;
            lblMensaje.Text = grdCheques.Rows.Count.ToString() + " encontrado(s)";
        }
        catch
        {
            lblMensaje.Text = "0 encontrado(s)";
        }

        //temporal
        //objGeneral objGen = (objGeneral)Session["servidor"];
        //DataSet ds = ((new clsInformacion(objGen)).CargarDatosSql("select NUMERO_CHEQUE,SECUENCIA_ID from CAPTA_DET_CONTROLDOC_CHEQUES", out sError));
        //grdCheques.DataSource = ds.Tables[0];
        //grdCheques.DataBind();
        //if (grdCheques.Rows.Count > 0)
        //    vegrill.Visible = true;
        //lblMensaje.Text = grdCheques.Rows.Count.ToString() + " encontrado(s)";

    }
    protected void cmdTrae_Click(object sender, EventArgs e)
    {
        traeCheques();
    }

    protected void grdCheques_RowCommand(object sender, GridViewCommandEventArgs e)
    {//ventana principal
        if (e.CommandName == "selecc")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());


            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            try
            {
                DataSet ds = (new clsInformacion(objGen)).devuelveChequesXSecuencia(objUse.SCodigoEmp, txtCodBanco.Text, grdCheques.Rows[rowNum].Cells[1].Text, out sError);
                DataTable dt = ds.Tables[0];

                txtDet0.Text = dt.Rows[0][5].ToString();
                txtDet0_1.Text = dt.Rows[0][4].ToString();
                txtDet1.Text = dt.Rows[0][6].ToString();
                txtDet3.Text = dt.Rows[0][0].ToString();
                txtDet4.Text = dt.Rows[0][1].ToString();

                dt = ds.Tables[1];

                txtDet5.Text = dt.Rows[0][5].ToString();
                txtDet2.Text = grdCheques.Rows[rowNum].Cells[0].Text;

                tcumple.Visible = true;
            }
            catch
            {
                OKMessageBox1.ShowMessage("No hay datos adecuados en esta cuenta.", "Atención");
            }
        }
    }

    protected void txtSucDestinoCod_TextChanged(object sender, EventArgs e)
    {
        try { ddlSucDestino.SelectedValue = txtSucDestinoCod.Text; }
        catch { }
        refres();
    }

    protected void ddlSucDestino_TextChanged(object sender, EventArgs e)
    {
        txtSucDestinoCod.Text = ddlSucDestino.SelectedValue;
        refres();
    }

    protected void ddlOfiDestino_TextChanged(object sender, EventArgs e)
    {
        txtOfiDestinoCod.Text = ddlOfiDestino.SelectedValue;
        refres();
    }


    protected void ddlNomBanco_TextChanged(object sender, EventArgs e)
    {
        txtCodBanco.Text = ddlNomBanco.SelectedValue;
        refres();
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

    protected void txtOfiDestinoCod_TextChanged(object sender, EventArgs e)
    {
        try { ddlOfiDestino.SelectedValue = txtOfiDestinoCod.Text; }
        catch { }
        refres();
    }
    protected void txtCodBanco_TextChanged(object sender, EventArgs e)
    {
        try { ddlNomBanco.SelectedValue = txtCodBanco.Text; }
        catch { }
        refres();
    }

    private void refres()
    {
        listache.Visible = false;
        tcumple.Visible = false;
        lblMensaje.Text = "0 encontrado(s)";
        limpia();
    }

    protected void lnkSocio0_Click(object sender, EventArgs e)
    {
        lnkSocio0_ModalPopupExtender.Show();
    }

    protected void Button1_Click(object sender, EventArgs e)
    {//lógica de recuperación
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt1 = ((new clsInformacion(objGen)).CargarDatosSql(@"select p.numero_identificacion as identificacion,        
                                                                        case when p.codigo_tipo_persona= 1 then 
                                                                        pn.nombres||' '||pn.apellido_paterno||' '||pn.apellido_materno
                                                                        else 
                                                                        pnn.razon_social 
                                                                        end  as nombres 
                                                                        from VIMACOOP.pers_personas p
                                                                        left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona 
                                                                        left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona 
                                                                        where p.codigo_persona =" + txtCuenta1.Text, out sError));
            txtCuenta2.Text = dt1.Tables[0].Rows[0]["nombres"].ToString().Trim();
            txtId.Text = dt1.Tables[0].Rows[0]["identificacion"].ToString();

            //dt1 = ((new clsInformacion(objGen)).CargarDatosSql("select * from capta_cuentas_socios where codigo_socio =" + txtCuenta1.Text + " and codigo_producto=1", out sError));
            //txtCuenA.Text = dt1.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString();

            //DataSet dt1 = (new clsInformacion(objGen)).Cargar_Cuenta_Socio("1", txtMoneda0.Text, "1", objUse.SCodigoEmp, txtCuenta1.Text, out sError);
            //txtCuenta2.Text = dt1.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString();
            //txtId.Text = dt1.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
            //txtCuenA.Text = dt1.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString();
            ////txtCuenB.Text = dt1.Tables[0].Rows[0]["CUEN_NOMBRE"].ToString();


            dt1 = (new clsInformacion(objGen)).recuperaCuentasXSocio(objUse.SCodigoEmp, txtMoneda0.Text, txtCuenta1.Text, out sError);
            ddlCuenB.DataTextField = "CUEN_NOMBRE";
            ddlCuenB.DataValueField = "CUEN_NUMERO_CUENTA";
            ddlCuenB.DataSource = dt1.Tables[0];
            ddlCuenB.DataBind();
            ddlCuenB_SelectedIndexChanged(null, null);
            txtSaldoDispo.Text = dt1.Tables[0].Rows[0]["CUEN_SALDO_DISP"].ToString();
            srfrodo.Text = dt1.Tables[0].Rows[0]["CODIGO_PRODUCTO"].ToString();

        }
        catch
        {
            //txtCuenB.Text = "No encontrado"; 

            /*(new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RECUPERAR CUENTAS SOCIO ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RECUPERAR CUENTAS SOCIO ");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }*/
        }
    }

    protected void txtCuenta1_TextChanged(object sender, EventArgs e)
    {
        Button1_Click(null, null);
    }


    protected void cmdRPagoTotal_Click(object sender, EventArgs e)
    {//registra pago
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        string sPVError = "";
        try
        {
            //txtValor.Text = txtValor.Text.Replace(".", ",");
            string caracteres = "!\"·$%&/()=¿¡?'_:;,|@#€*+.123456789";
            string palabra = txtobservaciones.Text;

            bool hayCoincidencias = (caracteres.Intersect(palabra).Count() > 0);
            if (hayCoincidencias)
            {
                OKMessageBox1.ShowMessage("Error: Registre el destino del dinero en el campo OBSERVACIONES. <br> Revisar la informacion ingresada, no puede colocar caracteres especiales en la Observación. ");
                return;
            }


            txtobservaciones.Text = txtobservaciones.Text.Replace("  ", " ");
            string sCadena = txtobservaciones.Text;
            string sCaracter1 = "";
            string sCaracter2 = "";
            int contRep = 0;

            for (int i = 0; i < txtobservaciones.Text.Length; i++)
            {
                if (i == 0)
                {
                    sCaracter1 = txtobservaciones.Text.Substring(i, 1);
                }
                else
                {
                    sCaracter2 = txtobservaciones.Text.Substring(i, 1);
                }
                if (sCaracter2 == sCaracter1)
                {
                    contRep++;
                }
                sCaracter1 = sCaracter2;
                if (contRep >= 3)
                {
                    OKMessageBox1.ShowMessage(" Error: Registre el destino del dinero en el campo OBSERVACIONES <br> Revisar la observación ingresada, caracter " + sCaracter2 + " se repite simultaneamente. ");
                    return;
                }
            }

            bool b = (new clsCaja(objGen)).registroPagoTotalChequesTransa("P", txtDet2.Text, txtDet1.Text, txtDet0_1.Text, objUse.SCodigoEmp, txtSucDestinoCod.Text,
             txtOfiDestinoCod.Text, txtCuenta1.Text, txtCuenA.Text, txtValor.Text, txtCuenta2.Text, txtBenef.Text, txtId.Text, objUse.SCodigoUser, "1",
             txtMoneda0.Text, txtComprobanteN.Text,txtobservaciones.Text, out sPVError, out sError);

            if (b && sError.Trim().Length == 0 && sPVError.Trim().Length == 0)//
            {
                OKMessageBox1.ShowMessage("Grabado Exitoso");
                refres();
            }
            else

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : REGISTRO PAGO CHEQUES ", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : REGISTRO PAGO CHEQUES ");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
        catch
        {
            /*(new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : REGISTRO PAGO CHEQUES ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : REGISTRO PAGO CHEQUES ");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }*/

        }
    }

    private void limpia()
    {
        txtDet0.Text = "";
        txtDet0_1.Text = "";
        txtDet1.Text = "";
        txtDet2.Text = "";
        txtDet3.Text = "";
        txtDet4.Text = "";
        txtDet5.Text = "";
        txtSaldoDispo.Text = "";
        txtCuenta1.Text = "";
        txtCuenta2.Text = "";
        txtId.Text = "";
        txtCuenA.Text = "";
        ddlCuenB.Text = "";
        txtComprobanteN.Text = "";
        txtValor.Text = "";
        txtBenef.Text = "";
    }

    protected void ddlCuenB_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            txtCuenA.Text = ddlCuenB.SelectedValue;

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt1 = (new clsInformacion(objGen)).recuperaCuentasXSocio(objUse.SCodigoEmp, txtMoneda0.Text, txtCuenta1.Text, out sError);
            for (int i = 0; i < dt1.Tables[0].Rows.Count; i++)
            {
                if (txtCuenA.Text == dt1.Tables[0].Rows[i]["CUEN_NUMERO_CUENTA"].ToString())
                {
                    txtSaldoDispo.Text = dt1.Tables[0].Rows[i]["CUEN_SALDO_DISP"].ToString();
                    srfrodo.Text = dt1.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString();
                }
            }
        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR CUENTA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR CUENTA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void txtCuenA_TextChanged(object sender, EventArgs e)
    {
        ddlCuenB.SelectedValue = txtCuenA.Text;
    }
}