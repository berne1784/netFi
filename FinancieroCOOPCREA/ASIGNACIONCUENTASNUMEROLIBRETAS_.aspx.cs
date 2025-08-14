using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosCaja;
using System.Diagnostics;
using CapaDeValidacion;
using CapaWebServicesREGCIVIL;
using System.Net;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.IO;

public partial class Default3 : System.Web.UI.Page
{
    string sError = "";

    clsRegistroCivil ClaseRegistroCIVIL = new clsRegistroCivil();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        SINOMessageBox3.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI3ButtonPressed);
        SINOMessageBox3.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO3ButtonPressed);


        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            divFirmantesCuenta.Visible = false;
            divCuentasAPPWEB.Visible = false;

            DataSet dt1 = (new clsInformacion((objGeneral)Session["servidor"])).CargarMoneda(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);

            cmbMoneda.DataTextField = "descripcion_moneda";
            cmbMoneda.DataValueField = "codigo_moneda";
            cmbMoneda.DataSource = dt1.Tables[0];
            cmbMoneda.DataBind();
            cmbMoneda_SelectedIndexChanged(null, null);
            txtMoneda.Text = "1";
            txtMoneda_TextChanged(null, null);

            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarProducto_estcue(((objUsario)Session["usuarios"]).SCodigoUser, txtMoneda.Text, "1",
                                                                ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            cmbProducto.DataTextField = "descripcion";
            cmbProducto.DataValueField = "codigo_producto";
            cmbProducto.DataSource = dt.Tables[0];
            cmbProducto.DataBind();

            dt = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).CargarDatosFirmantes(out sError);
            cmbFirmantes.DataTextField = "tipo_firm_descripcion";
            cmbFirmantes.DataValueField = "tipo_firm_codigo";
            cmbFirmantes.DataSource = dt.Tables[0];
            cmbFirmantes.DataBind();

            cmdNuevo.Style.Add("display", "none");
            btnImprimirContarato.Style.Add("display", "none");
            cmdNuevoFirm.Style.Add("display", "none");
            txtMoneda.Focus();
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        string sNombre, sID, sPVError;
        if (txtSocio.Text.Trim().Length == 0)
        {
            txtCedula.Text = "";
            cmdNuevo.Style.Add("display", "none");
            btnImprimirContarato.Style.Add("display", "none");
            txtCliente.Text = "";
        }
        try
        {

            DataSet dTipoEdad = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT * FROM SOCIOS_SOLISOC_PERS_NATURAL WHERE CODIGO_SOCIO = " + txtSocio.Text, out sError));

            if (dTipoEdad.Tables[0].Rows.Count != 0)
            {
                if (dTipoEdad.Tables[0].Rows[0]["SING_TIPO_EDAD_SOCIO"].ToString() == "2")
                {
                    OKMessageBox1.ShowMessage(txtSocio.Text + " Es menor de Edad, tiene que asignar cuentas con su Representante Legal..");
                    txtSocio.Text = "";
                    return;
                }
            }

            imgFoto.ImageUrl = null;
            imgFirma.ImageUrl = null;

            DataSet dt = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).CargarDatosCuentas(((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text,
                                                                                                txtSocio.Text, out sNombre, out sID, out sPVError, out sError);

            txtCedula.Text = sID;
            txtCliente.Text = sNombre;
            cmdNuevo.Style.Add("display", "");
            btnImprimirContarato.Style.Add("display", "");

            if (dt.Tables[0].Rows.Count != 0)
            {
                if (dt.Tables[0].Rows[0]["imagen_socio"].ToString().Length != 0)
                {
                    Byte[] bytes = ((byte[])(dt.Tables[0].Rows[0]["imagen_socio"]));
                    string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                    imgFoto.ImageUrl = "data:image/png;base64," + base64String;
                }
                else
                    imgFoto.ImageUrl = null;


                if (dt.Tables[0].Rows[0]["imagen_firma"].ToString().Length != 0)
                {
                    Byte[] bytes1 = ((byte[])(dt.Tables[0].Rows[0]["imagen_firma"]));
                    string base64String1 = Convert.ToBase64String(bytes1, 0, bytes1.Length);
                    imgFirma.ImageUrl = "data:image/png;base64," + base64String1;
                }
                else
                    imgFirma.ImageUrl = null;


                for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToDecimal(dt.Tables[0].Rows[i]["codigo_producto"]) == 1 /*&&  dt.Tables[0].Rows[i]["tipo_cuenta"].Equals("PR")*/)
                    {
                        lblCuentaAhorro.Text = dt.Tables[0].Rows[i]["cuen_numero_cuenta"].ToString();
                        lblFechaApertura.Text = dt.Tables[0].Rows[i]["cuen_fecha_apertura"].ToString();
                    }
                }

            }


            grdCuentas.DataSource = dt.Tables[0];
            grdCuentas.DataBind();
            cmdNuevoFirm.Style.Add("display", "none");
        }
        catch (Exception ee)
        {
            txtCedula.Text = "";
            cmdNuevo.Style.Add("display", "none");
            btnImprimirContarato.Style.Add("display", "none");
            txtCliente.Text = ee.Message;
        }
    }
    protected void txtMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbMoneda.SelectedValue = txtMoneda.Text;
            lblMenMoneda.Text = "";
            txtSocio.Focus();
        }
        catch
        {
            lblMenMoneda.Text = "No Existe la Moneda";
            txtMoneda.Focus();
        }
    }
    protected void cmbMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtMoneda.Text = cmbMoneda.SelectedValue.ToString();
    }
    protected void grdCuentas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        divFirmantesCuenta.Visible = false;
        divCuentasAPPWEB.Visible = false;
        lblMensaje.Text = "";

        if (e.CommandName == "cuentasAPPWEB")
        {
            try
            {
                divCuentasAPPWEB.Visible = true;

                int rowNum = int.Parse(e.CommandArgument.ToString());
                string sCodigoProd = ((TextBox)grdCuentas.Rows[rowNum].FindControl("txtCodProducto")).Text;
                string sNumCuenta = ((TextBox)grdCuentas.Rows[rowNum].FindControl("txtNumCuenta")).Text;
                txtCodigoProductoCuentasAPP.Text = sCodigoProd;
                txtNumCuentasAPP.Text = sNumCuenta;
                DataSet dt = (new clsCaja((objGeneral)Session["servidor"])).ListaCuentasAPPWEB(sNumCuenta, sCodigoProd, txtMoneda.Text, "1",
                                                                                                    ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
                if (sError.Length == 0)
                {
                    grdCuentasAPPWEB.DataSource = dt.Tables[0];
                    grdCuentasAPPWEB.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : LISTA CUENTAS APP WEB");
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de listar las cuentas..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Numero Linea: " + linea + "<br>" +
                                          "Nombre del Archivo: " + fileName, "LISTA CUENTAS APP WEB");
            }
        }

        if (e.CommandName == "verfirmantes")
        {
            divFirmantesCuenta.Visible = true;

            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigoProd = ((TextBox)grdCuentas.Rows[rowNum].FindControl("txtCodProducto")).Text;
            string sNumCuenta = ((TextBox)grdCuentas.Rows[rowNum].FindControl("txtNumCuenta")).Text;
            txtCodProdEditInfFirm.Text = sCodigoProd;
            txtNumCuentEditInfoFirm.Text = sNumCuenta;
            DataSet dt = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).CargarDatosCuentasFirmantes(sNumCuenta, sCodigoProd, txtMoneda.Text, "1",
                                                                                                ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            grdFirmantes.DataSource = dt.Tables[0];
            grdFirmantes.DataBind();
            cmdNuevoFirm.Style.Add("display", "");
        }
        if (e.CommandName == "asignumcuentas")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigoProd = ((TextBox)grdCuentas.Rows[rowNum].FindControl("txtCodProducto")).Text;
            string sNumCuenta = ((TextBox)grdCuentas.Rows[rowNum].FindControl("txtNumCuenta")).Text;
            txtCodProdAsigLib.Text = sCodigoProd;
            txtNumCuentaAsigLib.Text = sNumCuenta;
            ModalPopupExtender2.Show();

            txtNumLibreta.Text = "";
            lblMensaje2.Text = "";


        }
        if (e.CommandName == "editar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigoProd = ((TextBox)grdCuentas.Rows[rowNum].FindControl("txtCodProducto")).Text;
            string sNumCuenta = ((TextBox)grdCuentas.Rows[rowNum].FindControl("txtNumCuenta")).Text;
            CargarDatosNEWEDITARInfo(sCodigoProd, sNumCuenta);
            ModalPopupExtender3.Show();
        }
    }
    protected void grdFirmantes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "editar")
        {
            divNuevoCta.Visible = false;
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigoProd = ((TextBox)grdFirmantes.Rows[rowNum].FindControl("txtCodProducto")).Text;
            string sNumCuenta = ((TextBox)grdFirmantes.Rows[rowNum].FindControl("txtNumCuenta")).Text;
            string sCedulaFirmante = ((TextBox)grdFirmantes.Rows[rowNum].FindControl("txtCedFirmante")).Text;
            CargarDatosNEWEDITARInfoFirmantes(sCodigoProd, sNumCuenta, sCedulaFirmante);
            ModalPopupExtender4.Show();
        }
    }
    protected void cmdNuevo_Click(object sender, EventArgs e)
    {
        lblMensaje.Text = "";
        CargarDatosNEWEDITARInfo("NEW", "NEW");
        cmbProducto.SelectedIndex = 0;
        cmbProducto_SelectedIndexChanged(null, null);
        ModalPopupExtender3.Show();
    }
    protected void cmdNuevoFirm_Click(object sender, EventArgs e)
    {

        CargarDatosNEWEDITARInfoFirmantes("NEW", "NEW", "NEW");
        ModalPopupExtender4.Show();
    }

    void CargarDatosNEWEDITARInfo(string sCodigoProd, string sNumCuenta)
    {
        try
        {
            txtCodProdEditInf.Text = sCodigoProd;
            txtNumCuentEditInfo.Text = sNumCuenta;
            if (sCodigoProd.Equals("NEW"))
            {
                lblInfo.Text = "Creando";
                cmbProducto.SelectedIndex = 0;
                cmbProducto_SelectedIndexChanged(null, null);
                txtSinonimoCuenta.Text = "";
                txtCedulaBeneficiario.Text = "";
                txtNombreBeneficiario.Text = "";
                cmbFirmantes.SelectedIndex = 0;
            }
            else
            {
                lblInfo.Text = "Editando";
                DataSet dt = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).CargarDatosP_CUENTA_SELECCION(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                txtMoneda.Text, txtSocio.Text, sNumCuenta, sCodigoProd, out sError);
                cmbProducto.SelectedValue = dt.Tables[0].Rows[0]["codigo_producto"].ToString();
                cmbProducto_SelectedIndexChanged(null, null);
                if (dt.Tables[0].Rows[0]["tipo_cuenta"].ToString().Length > 0)
                {
                    ddlTipoCuenta.SelectedValue = dt.Tables[0].Rows[0]["tipo_cuenta"].ToString();
                    ddlTipoCuenta_TextChanged(null, null);
                }

                txtSinonimoCuenta.Text = dt.Tables[0].Rows[0]["cuen_nombre"].ToString();
                txtCedulaBeneficiario.Text = dt.Tables[0].Rows[0]["cuen_cedula_bene"].ToString();
                txtNombreBeneficiario.Text = dt.Tables[0].Rows[0]["cuen_nombre_bene"].ToString();
                cmbFirmantes.SelectedValue = dt.Tables[0].Rows[0]["tipo_firm_codigo"].ToString();
                lblCodMenorEdad.Text = dt.Tables[0].Rows[0]["cod_menor_edad"].ToString();

            }
        }
        catch
        {

        }
    }
    void CargarDatosNEWEDITARInfoFirmantes(string sCodigoProd, string sNumCuenta, string sCedulafirmante)
    {
        lblMensaje0.Text = "";
        txtCedulaAntFirm.Text = sCedulafirmante;
        lblMensaje.Text = "";
        if (sCodigoProd.Equals("NEW"))
        {
            rblEsSocioCuentas.SelectedValue = "S";
            txtcodigoSocioCta.Text = "";
            txtEmailCta.Text = "";
            lblInfoFirm.Text = "Creando";
            cmbTipoCedula.SelectedIndex = 0;
            txtCedulaFirm.Text = "";
            txtApellidoPF.Text = "";
            txtApellidoMF.Text = "";
            txtNombres.Text = "";
            txtDireccion.Text = "";
            txtNombreDireccionCta.Text = "";
            txtCallePrincipal.Text = "";
            txtNumeroCasa.Text = "";
            txtCalleSegundaria.Text = "";
            txtSector.Text = "";
            txtTelefonos.Text = "";
            optSexo.SelectedValue = "M";
            optTipoFirmante.SelectedValue = "0";
        }
        else
        {
            lblInfoFirm.Text = "Editando";
            DataSet dt = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).CargarDatosP_FIRMANTES_SELECCION(sNumCuenta, sCodigoProd, sCedulafirmante, txtMoneda.Text, "1",
                                                                                                            ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            rblEsSocioCuentas.SelectedValue = dt.Tables[0].Rows[0]["es_socio"].ToString();
            txtcodigoSocioCta.Text = dt.Tables[0].Rows[0]["codigo_socio"].ToString();
            cmbTipoCedula.SelectedValue = dt.Tables[0].Rows[0]["iden_codigo"].ToString();
            txtCedulaFirm.Text = dt.Tables[0].Rows[0]["firm_numero_id"].ToString();
            txtApellidoPF.Text = dt.Tables[0].Rows[0]["firm_apellido_pat"].ToString();
            txtApellidoMF.Text = dt.Tables[0].Rows[0]["firm_apellido_mat"].ToString();
            txtNombres.Text = dt.Tables[0].Rows[0]["firm_nombres"].ToString();
            txtDireccion.Text = dt.Tables[0].Rows[0]["firm_lugar_dir"].ToString();
            txtNombreDireccionCta.Text = dt.Tables[0].Rows[0]["NOMBRE_LUGAR_DIR"].ToString();
            txtCallePrincipal.Text = dt.Tables[0].Rows[0]["firm_calle_prin"].ToString();
            txtNumeroCasa.Text = dt.Tables[0].Rows[0]["firm_numerocasa"].ToString();
            txtCalleSegundaria.Text = dt.Tables[0].Rows[0]["firm_calle_secu"].ToString();
            txtSector.Text = dt.Tables[0].Rows[0]["firm_sector"].ToString();
            txtTelefonos.Text = dt.Tables[0].Rows[0]["firm_telefonos"].ToString();
            txtEmailCta.Text = dt.Tables[0].Rows[0]["e_mail"].ToString();
            optSexo.SelectedValue = dt.Tables[0].Rows[0]["firm_sexo"].ToString();
            optTipoFirmante.SelectedValue = dt.Tables[0].Rows[0]["firm_principal"].ToString();

        }
    }
    protected void bntOk11_Click(object sender, EventArgs e)
    {
        string sPVError;
        if ((new clsAsignacionCuentas((objGeneral)Session["servidor"])).GrabarAsignarNumeroLibreta(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                        txtMoneda.Text, "1", "1", txtCodProdAsigLib.Text, txtSocio.Text, txtNumCuentaAsigLib.Text,
                                                        txtNumLibreta.Text, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                        ((objUsario)Session["usuarios"]).SNombreMaquina, out sPVError, out sError))
        {
            if (sPVError.Trim().Length == 0)
            {
                ModalPopupExtender2.Hide();
                Button1_Click(null, null);
            }
            else
            {
                lblMensaje2.Text = "Base Datos: " + sPVError;
                ModalPopupExtender2.Show();
            }
        }
        else
        {
            lblMensaje2.Text = "Error: " + sError;
            ModalPopupExtender2.Show();
        }
    }
    protected void btnOk22_Click(object sender, EventArgs e)
    {
        string sEjecutar = "", sPVError;
        lblMensaje0.Text = "";
        if (ddlTipoCuenta.SelectedValue == "OT" || ddlTipoCuenta.SelectedValue == "PR")
        {
            lblCodMenorEdad.Text = "0";
        }

        if (txtCodProdEditInf.Text.Trim().Equals("NEW"))
        {
            sEjecutar = "NEW";
            txtNumCuentEditInfo.Text = "0";
        }
        else
            sEjecutar = "GRABAR";


        if (lblCodMenorEdad.Text.Length == 0)
        {
            lblMensaje.Text = "No se ha seleccionado a ningun menor de edad...";
            ModalPopupExtender3.Show();
            return;
        }


        if ((new clsAsignacionCuentas((objGeneral)Session["servidor"])).GrabarAsignarCuentas(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                txtMoneda.Text, "1", "1", txtProducto.Text, txtSocio.Text, txtNumCuentEditInfo.Text,
                                                                txtSinonimoCuenta.Text, txtCedulaBeneficiario.Text, txtNombreBeneficiario.Text,
                                                                cmbFirmantes.SelectedValue.ToString(), ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                ((objUsario)Session["usuarios"]).SNombreMaquina, sEjecutar, ddlTipoCuenta.SelectedValue, lblCodMenorEdad.Text, out sPVError, out sError))
        {
            if (sPVError.Trim().Length == 0)
            {
                ModalPopupExtender3.Hide();
                Button1_Click(null, null);
            }
            else
            {
                lblMensaje.Text = "Base Datos: " + sPVError;
                ModalPopupExtender3.Show();
            }
        }
        else
        {
            lblMensaje.Text = "Error: " + sError;
            ModalPopupExtender3.Show();
        }
    }
    protected void btnOkay33_Click(object sender, EventArgs e)
    {
        string sEjecutar = "", sPVError, sMensajeError;

        if (txtCedulaAntFirm.Text.Trim().Equals("NEW"))
            sEjecutar = "NEW";
        else
            sEjecutar = "GRABAR";

        lblMensaje0.ForeColor = System.Drawing.Color.DarkRed;
        if (cmbTipoCedula.SelectedValue.ToString() != "P")
        {

            string sValidaCedula = (new clsValidacion()).ValidaCedulaRUC(txtCedulaFirm.Text, (objGeneral)Session["servidor"], out sMensajeError);
            if (sMensajeError.Length != 0)
            {
                ModalPopupExtender4.Show();
                lblMensaje0.Text = sMensajeError;
                return;
            }
        }

        string sValidaEmail = (new clsValidacion()).sValidaEmail(txtEmailCta.Text, out sMensajeError);
        if (sMensajeError.Length != 0)
        {
            ModalPopupExtender4.Show();
            lblMensaje0.Text = sMensajeError;
            return;
        }

        if (rblEsSocioCuentas.SelectedValue == "N")
            txtcodigoSocioCta.Text = "0";


        if (rblEsSocioCuentas.SelectedValue == "S")
        {
            if (txtcodigoSocioCta.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el código del socio...");
                return;
            }
        }

        if ((new clsAsignacionCuentas((objGeneral)Session["servidor"])).GrabarAsignarFirmantes(((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text,
                                                                                "1", "1", txtCodProdEditInfFirm.Text, txtNumCuentEditInfoFirm.Text,
                                                                                cmbTipoCedula.SelectedValue.ToString(), txtCedulaFirm.Text, txtCedulaAntFirm.Text,
                                                                                txtApellidoMF.Text, txtApellidoPF.Text, txtNombres.Text, txtDireccion.Text,
                                                                                txtCallePrincipal.Text, txtCalleSegundaria.Text, txtSector.Text, txtNumeroCasa.Text,
                                                                                txtTelefonos.Text, optTipoFirmante.SelectedValue.ToString(),
                                                                                optSexo.SelectedValue.ToString(), ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                ((objUsario)Session["usuarios"]).SNombreMaquina, rblEsSocioCuentas.SelectedValue,
                                                                                txtcodigoSocioCta.Text, txtEmailCta.Text, sEjecutar, out sPVError, out sError))
        {
            if (sPVError.Trim().Length == 0)
            {
                lblMensaje0.ForeColor = System.Drawing.Color.DarkGreen;
                lblMensaje0.Text = "La Información se guardo exitosamente...";
                ModalPopupExtender4.Show();

                DataSet dt = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).CargarDatosCuentasFirmantes(txtNumCuentEditInfoFirm.Text, txtCodProdEditInfFirm.Text,
                                                                                                        txtMoneda.Text, "1", ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
                grdFirmantes.DataSource = dt.Tables[0];
                grdFirmantes.DataBind();
                cmdNuevoFirm.Style.Add("display", "");
            }
            else
            {
                lblMensaje0.Text = "Base Datos: " + sPVError;
                ModalPopupExtender4.Show();
            }
        }
        else
        {
            lblMensaje0.Text = "Error: " + sError;
            ModalPopupExtender4.Show();
        }
    }

    protected void cmbProducto_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtProducto.Text = cmbProducto.SelectedValue;
        ModalPopupExtender3.Show();
    }
    protected void txtProducto_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbProducto.SelectedValue = txtProducto.Text;
        }
        catch
        {
            cmbProducto.SelectedIndex = 0;
            txtProducto_TextChanged(null, null);
        }
        ModalPopupExtender3.Show();
    }

    private void NuevaCuentasAPP()
    {
        ddlTipoCedula.SelectedIndex = 0;
        txtNumeroCedulaCtaAPP.Text = null;
        txtApellidoMatCtaAPP.Text = null;
        txtApellidoPatCtaAPP.Text = null;
        txtNombresCtaAPP.Text = null;
        txtLugarDireccionCtaAPP.Text = null;
        txtNombreLugarCtaAPP.Text = null;
        txtCallePrincipalCtaAPP.Text = null;
        txtCalleSecundariaCtaAPP.Text = null;
        txtSectorCtaAPP.Text = null;
        txtNumeroCasaCtaAPP.Text = null;
        txtTelefonoCtaAPP.Text = null;
        rblSexoCtaAPP.SelectedValue = "M";
        lblMensajeErrorCtaAPP.Text = null;
        txtCodSocioAPPWEB.Text = null;
        rblEsSocioAPPWEB.SelectedValue = "S";
        rblEsSocioAPPWEB_SelectedIndexChanged(null, null);
        txtEmailAPPWEB.Text = null;
        txtUsuarioWeb.Text = null;
        txtClaveWeb.Text = null;
        ddlTipoUsuario.SelectedValue = "N";
        ddlTipoUsuario_SelectedIndexChanged(null, null);
        btnGuardarCtaAPPWEB.Enabled = true;
    }

    protected void btnNewCuentasAPPWEB_Click(object sender, EventArgs e)
    {
        divbtnNuevaCuenta.Visible = true;
        NuevaCuentasAPP();
        txtCedualAntCuentaAPP.Text = "-1";
        lblCrearEditarCuentasAPP.Text = "Creando";
        ImgFotoSocio.ImageUrl = null;
        ImgFotoFirma.ImageUrl = null;
        ddlTipoUsuario_SelectedIndexChanged(null, null);
        lnkBtnGenerarClave.Text = "Generar";
        lblAuxTipoUsuario.Text = null;
        ModalPopupExtender5.Show();
    }

    protected void btnGuardarCtaAPPWEB_Click(object sender, EventArgs e)
    {
        string sEjecutar = "", sPVError = "", sMensajeError = "";

        try
        {
            if (lblCrearEditarCuentasAPP.Text == "Creando")
                sEjecutar = "NEW";
            else
                sEjecutar = "EDIT";

            lblMensajeErrorCtaAPP.ForeColor = System.Drawing.Color.Red;

            if (cmbTipoCedula.SelectedValue.ToString() != "P")
            {
                string sValidaCedula = (new clsValidacion()).ValidaCedulaRUC(txtNumeroCedulaCtaAPP.Text, (objGeneral)Session["servidor"], out sMensajeError);
                if (sMensajeError.Length != 0)
                {
                    ModalPopupExtender5.Show();
                    lblMensajeErrorCtaAPP.Text = sMensajeError;
                    return;
                }
            }

            if (txtTelefonoCtaAPP.Text.Length < 10)
            {
                ModalPopupExtender5.Show();
                lblMensajeErrorCtaAPP.Text = "El número de celular ingresado es incorrecto...";
                return;
            }

            if (rblEsSocioAPPWEB.SelectedValue == "S")
            {
                if (txtCodSocioAPPWEB.Text.Length == 0)
                {
                    ModalPopupExtender5.Show();
                    lblMensajeErrorCtaAPP.Text = "Tiene que ingresar el codigo del socio...";
                    return;
                }
            }
            else
            {
                txtCodSocioAPPWEB.Text = "0";
            }

            string sValidaEmail = (new clsValidacion()).sValidaEmail(txtEmailAPPWEB.Text, out sMensajeError);
            if (sMensajeError.Length != 0)
            {
                ModalPopupExtender5.Show();
                lblMensajeErrorCtaAPP.Text = sMensajeError;
                return;
            }

            if (ddlTipoUsuario.SelectedValue != "N")
            {
                if (txtClaveWeb.Text.Length == 0 || txtUsuarioWeb.Text.Length == 0)
                {
                    ModalPopupExtender5.Show();
                    lblMensajeErrorCtaAPP.Text = "Tiene que generar las credenciales del usuario.";
                    return;
                }
            }

            if ((new clsCaja((objGeneral)Session["servidor"])).GrabarCuentasAPPWEB(((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text,
                                                                            "1", "1", txtCodigoProductoCuentasAPP.Text, txtNumCuentasAPP.Text, ddlTipoCedula.SelectedValue,
                                                                            txtNumeroCedulaCtaAPP.Text, txtCedualAntCuentaAPP.Text, txtApellidoMatCtaAPP.Text, txtApellidoPatCtaAPP.Text,
                                                                            txtNombresCtaAPP.Text, txtLugarDireccionCtaAPP.Text, txtCallePrincipalCtaAPP.Text,
                                                                            txtCalleSecundariaCtaAPP.Text, txtSectorCtaAPP.Text, txtNumeroCasaCtaAPP.Text,
                                                                            txtTelefonoCtaAPP.Text, "1", rblSexoCtaAPP.SelectedValue, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                            ((objUsario)Session["usuarios"]).SNombreMaquina, rblEsSocioAPPWEB.SelectedValue, txtCodSocioAPPWEB.Text,
                                                                            txtEmailAPPWEB.Text, txtSocio.Text, sEjecutar, ddlTipoUsuario.SelectedValue, txtUsuarioWeb.Text, txtClaveWeb.Text, 
                                                                            ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, ddlEstadoUsuWeb.SelectedValue,
                                                                            out sPVError, out sError))
            {
                if (sPVError.Trim().Length == 0)
                {
                    DataSet dt = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).ListaCuentasAPPWEB(txtNumCuentasAPP.Text, txtCodigoProductoCuentasAPP.Text,
                                                                                                            txtMoneda.Text, "1", ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
                    if (sError.Length == 0)
                    {
                        grdCuentasAPPWEB.DataSource = dt.Tables[0];
                        grdCuentasAPPWEB.DataBind();

                        lblMensajeErrorCtaAPP.ForeColor = System.Drawing.Color.DarkGreen;
                        lblMensajeErrorCtaAPP.Text = "La Información se ha guardado exitosamente...";
                        btnGuardarCtaAPPWEB.Enabled = false;
                    }
                    else
                    {
                        lblMensajeErrorCtaAPP.Text = "ERROR : LISTAR CUENTAS APP WEB" + "<br>" + sError;
                    }
                    ModalPopupExtender5.Show();
                }
                else
                {
                    lblMensajeErrorCtaAPP.Text = "MENSAJE BD : GUARDAR CUENTAS APP WEB <br>" + sPVError;
                    ModalPopupExtender5.Show();
                }
            }
            else
            {
                lblMensajeErrorCtaAPP.Text = "ERROR : GUARDAR CUENTAS APP WEB <br>" + sError;
                ModalPopupExtender5.Show();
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de guardar la cuenta APP..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Numero Linea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName, "Exception : GUARDAR CUENTA APP WEB");
        }
    }

    protected void btnNuevCtaAPPWEB_Click(object sender, EventArgs e)
    {
        ModalPopupExtender5.Show();
        NuevaCuentasAPP();
    }

    protected void grdCuentasAPPWEB_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sPVError;

        if (e.CommandName == "editar")
        {
            divbtnNuevaCuenta.Visible = false;
            lblMensajeErrorCtaAPP.Text = null;
            lblCrearEditarCuentasAPP.Text = "Editando";
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                rblEsSocioAPPWEB.SelectedValue = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblEsSocioGRDCUENAPPWEB")).Text;
                rblEsSocioAPPWEB_SelectedIndexChanged(null, null);
                lblAuxTipoUsuario.Text = null;
                txtCodSocioAPPWEB.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblCodigoSocioGRDCUENAPPWEB")).Text;
                txtEmailAPPWEB.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblEmailGRDCUENAPPWEB")).Text;
                txtCodigoProductoCuentasAPP.Text = ((TextBox)grdCuentasAPPWEB.Rows[rowNum].FindControl("txtCodProductoGRDCUENAPPWEB")).Text;
                txtNumCuentasAPP.Text = ((TextBox)grdCuentasAPPWEB.Rows[rowNum].FindControl("txtNumCuentaGRDCUENAPPWEB")).Text;
                txtCedualAntCuentaAPP.Text = ((TextBox)grdCuentasAPPWEB.Rows[rowNum].FindControl("txtCedFirmanteGRDCUENAPPWEB")).Text;

                ddlTipoCedula.SelectedValue = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblCodigoIdenGRDCUENAPPWEB")).Text;
                txtNumeroCedulaCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblNumeroIdenGRDCUENAPPWEB")).Text;
                txtApellidoPatCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblApellidoPaternoGRDCUENAPPWEB")).Text;
                txtApellidoMatCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblApellidoMaternoGRDCUENAPPWEB")).Text;
                txtNombresCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblNombresGRDCUENAPPWEB")).Text;
                txtLugarDireccionCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblLugarDireccionGRDCUENAPPWEB")).Text;
                txtNombreLugarCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblNombreLugarGRDCUENAPPWEB")).Text;
                txtCallePrincipalCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblCallePrincipalGRDCUENAPPWEB")).Text;
                txtNumeroCasaCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblNumeroCasaGRDCUENAPPWEB")).Text;
                txtCalleSecundariaCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblCalleSecundariaGRDCUENAPPWEB")).Text;
                txtSectorCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblSectorGRDCUENAPPWEB")).Text;
                txtTelefonoCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblTelefonoGRDCUENAPPWEB")).Text;
                rblSexoCtaAPP.SelectedValue = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblSexoGRDCUENAPPWEB")).Text;

                lblAuxTipoUsuario.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblTIpoUsauarioGRDCUENAPPWEB")).Text;
                ddlTipoUsuario.SelectedValue = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblTIpoUsauarioGRDCUENAPPWEB")).Text;
                ddlTipoUsuario_SelectedIndexChanged(null, null);
                txtUsuarioWeb.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblUsuarioGRDCUENAPPWEB")).Text;
                txtClaveWeb.Text = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblClaveGRDCUENAPPWEB")).Text;

                ddlEstadoUsuWeb.SelectedValue = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblEstadoGRDCUENAPPWEB")).Text;
                lnkBtnGenerarClave.Text = "Resetear";

                btnGuardarCtaAPPWEB.Enabled = true;

                string sPV_Error;
                DataSet ds = (new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).CargarDatosRegistroCivil(txtNumeroCedulaCtaAPP.Text, out sPV_Error, out sError);
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        if (ds.Tables[0].Rows.Count != 0)
                        {
                            Byte[] bytes = ((byte[])(ds.Tables[0].Rows[0]["FIRMA"]));
                            string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                            ImgFotoFirma.ImageUrl = "data:image/png;base64," + base64String;

                            Byte[] bytes1 = ((byte[])(ds.Tables[0].Rows[0]["FOTOGRAFIA"]));
                            string base64String1 = Convert.ToBase64String(bytes1, 0, bytes1.Length);
                            ImgFotoSocio.ImageUrl = "data:image/png;base64," + base64String1;
                        }
                        else
                        {
                            lblMensajeRegCivil.Text = "No existe informacion.";
                        }
                    }
                    else
                    {
                        lblMensajeRegCivil.Text = "MENSAJE BD : DATOS REGISTRO CIVIL " + sPV_Error;
                    }
                }
                else
                {
                    lblMensajeRegCivil.Text = "ERROR : DATOS REGISTRO CIVIL " + sError;
                }

                ModalPopupExtender5.Show();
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

                lblMensajeRegCivil.Text = ("Ha ocurrido un error al momento de seleccionar la cuenta APP..." + "<br>" +
                                            "Mensaje de Error: " + ex.Message + "<br>" +
                                            "Numero Linea: " + linea + "<br>" +
                                            "Nombre del Archivo: " + fileName);



            }
        }

        if (e.CommandName == "eliminar")
        {
            string sEjecutar = "", sCodigoSocio, sCodigoSocioTitular;

            sEjecutar = "DELETE";

            int rowNum = int.Parse(e.CommandArgument.ToString());
            txtNumCuentasAPP.Text = ((TextBox)grdCuentasAPPWEB.Rows[rowNum].FindControl("txtNumCuentaGRDCUENAPPWEB")).Text;
            txtCodigoProductoCuentasAPP.Text = ((TextBox)grdCuentasAPPWEB.Rows[rowNum].FindControl("txtCodProductoGRDCUENAPPWEB")).Text;
            txtCedualAntCuentaAPP.Text = ((TextBox)grdCuentasAPPWEB.Rows[rowNum].FindControl("txtCedFirmanteGRDCUENAPPWEB")).Text;
            sCodigoSocio = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblCodigoSocioGRDCUENAPPWEB")).Text;
            sCodigoSocioTitular = ((Label)grdCuentasAPPWEB.Rows[rowNum].FindControl("lblCodigoSocioTitularGRDCUENAPPWEB")).Text;
            try
            {
                if ((new clsCaja((objGeneral)Session["servidor"])).GrabarCuentasAPPWEB(((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text,
                                                                            "1", "1", txtCodigoProductoCuentasAPP.Text, txtNumCuentasAPP.Text, "",
                                                                            "", txtCedualAntCuentaAPP.Text, "", "", "", "", "", "", "", "", "", "1", "",
                                                                            ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                            "S", sCodigoSocio, "", sCodigoSocioTitular, sEjecutar, ddlTipoUsuario.SelectedValue, 
                                                                            txtUsuarioWeb.Text, txtClaveWeb.Text, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,ddlEstadoUsuWeb.SelectedValue,
                                                                            out sPVError, out sError))
                {
                    if (sPVError.Trim().Length == 0)
                    {
                        DataSet dt = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).ListaCuentasAPPWEB(txtNumCuentasAPP.Text, txtCodigoProductoCuentasAPP.Text,
                                                                                                                txtMoneda.Text, "1", ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
                        if (sError.Length == 0)
                        {
                            grdCuentasAPPWEB.DataSource = dt.Tables[0];
                            grdCuentasAPPWEB.DataBind();

                            OKMessageBox1.ShowMessage("La Cuenta se ha eliminado exitosamente...");
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR CUENTAS APP WEB");
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : ELIMINAR CUENTAS APP WEB");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : ELIMINAR CUENTAS APP WEB");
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de Eliminar la cuenta APP..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Numero Linea: " + linea + "<br>" +
                                          "Nombre del Archivo: " + fileName, "Exception : ELIMINAR CUENTA APP WEB");
            }
        }
    }

    protected void btnBuscaLugarNaci_Click(object sender, EventArgs e)
    {
        txtAux.Text = null;
        Iframe1.Attributes.Add("src", "ListadoLugaresPopup.aspx?codigo=hidCodL&nombre=hidNomL");
        ModalPopupExtender6.OnCancelScript = "CancelarLG()";
        ModalPopupExtender6.OnOkScript = "NewExpanseOkayLG('CTA')";
        ModalPopupExtender6.Show();

        ModalPopupExtender5.Show();
    }

    protected void rblEsSocioAPPWEB_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlTipoCedula.SelectedIndex = 0;
        txtNumeroCedulaCtaAPP.Text = null;
        txtApellidoMatCtaAPP.Text = null;
        txtApellidoPatCtaAPP.Text = null;
        txtNombresCtaAPP.Text = null;
        txtLugarDireccionCtaAPP.Text = null;
        txtNombreLugarCtaAPP.Text = null;
        txtCallePrincipalCtaAPP.Text = null;
        txtCalleSecundariaCtaAPP.Text = null;
        txtSectorCtaAPP.Text = null;
        txtNumeroCasaCtaAPP.Text = null;
        txtTelefonoCtaAPP.Text = null;
        rblSexoCtaAPP.SelectedValue = "M";
        lblMensajeErrorCtaAPP.Text = null;
        txtCodSocioAPPWEB.Text = null;
        txtEmailAPPWEB.Text = null;

        if (rblEsSocioAPPWEB.SelectedValue == "S")
            divCodigoSocio.Visible = true;
        else
            divCodigoSocio.Visible = false;

        ModalPopupExtender5.Show();
    }

    protected void btnBuscaDatosSocioAPPWEB_Click(object sender, EventArgs e)
    {
        try
        {
            lblMensajeErrorCtaAPP.ForeColor = System.Drawing.Color.Red;
            lblMensajeErrorCtaAPP.Text = null;
            r2d2 rd = new r2d2();
            List<string> L = rd.sith(txtCodSocioAPPWEB.Text);
            txtCodSocioAPPWEB.Text = L[0].ToString();


            DataSet ds = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).DatosSocioCuentas(txtCodSocioAPPWEB.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    ddlTipoCedula.SelectedValue = ds.Tables[0].Rows[0]["codigo_identificacion"].ToString();
                    txtNumeroCedulaCtaAPP.Text = ds.Tables[0].Rows[0]["mcli_numero_id"].ToString();
                    txtApellidoPatCtaAPP.Text = ds.Tables[0].Rows[0]["mcli_apellido_pat"].ToString();
                    txtApellidoMatCtaAPP.Text = ds.Tables[0].Rows[0]["mcli_apellido_mat"].ToString();
                    txtNombresCtaAPP.Text = ds.Tables[0].Rows[0]["mcli_nombres"].ToString();
                    txtLugarDireccionCtaAPP.Text = ds.Tables[0].Rows[0]["mcli_lugar_dir"].ToString();
                    txtNombreLugarCtaAPP.Text = ds.Tables[0].Rows[0]["NOMBRE_LUGAR_DIR"].ToString();
                    txtCallePrincipalCtaAPP.Text = ds.Tables[0].Rows[0]["mcli_calle_prin"].ToString();
                    txtNumeroCasaCtaAPP.Text = ds.Tables[0].Rows[0]["mcli_numerocasa"].ToString();
                    txtCalleSecundariaCtaAPP.Text = ds.Tables[0].Rows[0]["mcli_calle_secu"].ToString();
                    txtSectorCtaAPP.Text = ds.Tables[0].Rows[0]["mcli_sector"].ToString();
                    txtTelefonoCtaAPP.Text = ds.Tables[0].Rows[0]["numero_celular"].ToString();
                    txtEmailAPPWEB.Text = ds.Tables[0].Rows[0]["email"].ToString();
                    rblSexoCtaAPP.SelectedValue = ds.Tables[0].Rows[0]["mcli_sexo"].ToString();
                }
                else
                {
                    ddlTipoCedula.SelectedIndex = 0;
                    txtNumeroCedulaCtaAPP.Text = null;
                    txtApellidoMatCtaAPP.Text = null;
                    txtApellidoPatCtaAPP.Text = null;
                    txtNombresCtaAPP.Text = null;
                    txtLugarDireccionCtaAPP.Text = null;
                    txtNombreLugarCtaAPP.Text = null;
                    txtCallePrincipalCtaAPP.Text = null;
                    txtCalleSecundariaCtaAPP.Text = null;
                    txtSectorCtaAPP.Text = null;
                    txtNumeroCasaCtaAPP.Text = null;
                    txtTelefonoCtaAPP.Text = null;
                    rblSexoCtaAPP.SelectedValue = "M";
                    lblMensajeErrorCtaAPP.Text = null;
                    txtEmailAPPWEB.Text = null;

                    lblMensajeErrorCtaAPP.Text = "No se ha encontrado la información del socio.<br>" +
                                                 "Puede ser que el código este incorrecto o <br> que la información del socio no este actualizada.";
                }

                ModalPopupExtender5.Show();
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "DATOS SOCIO APP WEB");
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de recupera los datos del socio..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Numero Linea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName, "Exception : DATOS SOCIO APP WEB");
        }
    }

    protected void btnBuscaDatosSocioCta_Click(object sender, EventArgs e)
    {
        try
        {
            lblMensaje0.ForeColor = System.Drawing.Color.Red;
            lblMensaje0.Text = null;
            r2d2 rd = new r2d2();
            List<string> L = rd.sith(txtcodigoSocioCta.Text);
            txtcodigoSocioCta.Text = L[0].ToString();


            DataSet ds = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).DatosSocioCuentas(txtcodigoSocioCta.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    cmbTipoCedula.SelectedValue = ds.Tables[0].Rows[0]["codigo_identificacion"].ToString();
                    txtCedulaFirm.Text = ds.Tables[0].Rows[0]["mcli_numero_id"].ToString();
                    txtApellidoPF.Text = ds.Tables[0].Rows[0]["mcli_apellido_pat"].ToString();
                    txtApellidoMF.Text = ds.Tables[0].Rows[0]["mcli_apellido_mat"].ToString();
                    txtNombres.Text = ds.Tables[0].Rows[0]["mcli_nombres"].ToString();
                    txtDireccion.Text = ds.Tables[0].Rows[0]["mcli_lugar_dir"].ToString();
                    txtNombreDireccionCta.Text = ds.Tables[0].Rows[0]["NOMBRE_LUGAR_DIR"].ToString();
                    txtCallePrincipal.Text = ds.Tables[0].Rows[0]["mcli_calle_prin"].ToString();
                    txtNumeroCasa.Text = ds.Tables[0].Rows[0]["mcli_numerocasa"].ToString();
                    txtCalleSegundaria.Text = ds.Tables[0].Rows[0]["mcli_calle_secu"].ToString();
                    txtSector.Text = ds.Tables[0].Rows[0]["mcli_sector"].ToString();
                    txtTelefonos.Text = ds.Tables[0].Rows[0]["numero_celular"].ToString();
                    txtEmailCta.Text = ds.Tables[0].Rows[0]["email"].ToString();
                    optSexo.SelectedValue = ds.Tables[0].Rows[0]["mcli_sexo"].ToString();
                }
                else
                {
                    txtEmailCta.Text = "";
                    cmbTipoCedula.SelectedIndex = 0;
                    txtCedulaFirm.Text = "";
                    txtApellidoPF.Text = "";
                    txtApellidoMF.Text = "";
                    txtNombres.Text = "";
                    txtDireccion.Text = "";
                    txtNombreDireccionCta.Text = "";
                    txtCallePrincipal.Text = "";
                    txtNumeroCasa.Text = "";
                    txtCalleSegundaria.Text = "";
                    txtSector.Text = "";
                    txtTelefonos.Text = "";
                    optSexo.SelectedValue = "M";
                    optTipoFirmante.SelectedValue = "0";


                    lblMensaje0.Text = "No se ha encontrado la información del socio.<br>" +
                                                 "Puede ser que el código este incorrecto o <br> que la información del socio no este actualizada.";
                }

                ModalPopupExtender4.Show();
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "DATOS SOCIO CUENTAS");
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de recupera los datos del socio..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Numero Linea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName, "Exception : DATOS SOCIO CUENTAS");
        }
    }

    protected void btnBuscaSocioCta_Click(object sender, EventArgs e)
    {
        txtAux.Text = "1";
        ModalPopupExtender4.Show();
        ModalPopupExtender7.Show();
    }

    protected void btnBuscaLugarSocioCta_Click(object sender, EventArgs e)
    {
        txtAux.Text = null;
        Iframe1.Attributes.Add("src", "ListadoLugaresPopup.aspx?codigo=hidCodLCta&nombre=hidNomLCta");
        ModalPopupExtender6.OnCancelScript = "CancelarLG()";
        ModalPopupExtender6.OnOkScript = "NewExpanseOkayLG('CUENTA')";
        ModalPopupExtender6.Show();

        ModalPopupExtender4.Show();
    }

    protected void rblEsSocioCuentas_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtcodigoSocioCta.Text = "";
        txtEmailCta.Text = "";
        cmbTipoCedula.SelectedIndex = 0;
        txtCedulaFirm.Text = "";
        txtApellidoPF.Text = "";
        txtApellidoMF.Text = "";
        txtNombres.Text = "";
        txtDireccion.Text = "";
        txtNombreDireccionCta.Text = "";
        txtCallePrincipal.Text = "";
        txtNumeroCasa.Text = "";
        txtCalleSegundaria.Text = "";
        txtSector.Text = "";
        txtTelefonos.Text = "";
        optSexo.SelectedValue = "M";
        optTipoFirmante.SelectedValue = "0";

        if (rblEsSocioCuentas.SelectedValue == "S")
            divCodigoSocioCuentas.Visible = true;
        else
            divCodigoSocioCuentas.Visible = false;

        ModalPopupExtender4.Show();
    }

    protected void btnNuevoCta_Click(object sender, EventArgs e)
    {
        divNuevoCta.Visible = true;
        rblEsSocioCuentas_SelectedIndexChanged(null, null);

        ModalPopupExtender4.Show();
    }

    protected void btnBuscarSocio_Click(object sender, EventArgs e)
    {
        txtAux.Text = "2";
        ModalPopupExtender5.Show();
        ModalPopupExtender7.Show();
    }

    protected void btnRegistroCivil_Click(object sender, EventArgs e)
    {
        lblMensajeRC.Text = "";
        txtCedualRucRC.Text = "";
        txtCodigoDactilarRC.Text = "";
        chkCodigoDactilar.Checked = true;
        chkCodigoDactilar_CheckedChanged(null, null);

        //ModalPopupExtender8.Show();
    }

    protected void chkCodigoDactilar_CheckedChanged(object sender, EventArgs e)
    {

        txtCodigoDactilarRC.Text = "";
        if (chkCodigoDactilar.Checked == true)
            txtCodigoDactilarRC.Enabled = true;
        else
            txtCodigoDactilarRC.Enabled = false;

        //ModalPopupExtender8.Show();
    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        string sPV_Error, sExiste, sMensajeConsulta;

        try
        {
            lblMensajeRC.Text = "";

            DataSet dsConsulta = (new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).ConsultaDatos(txtCedualRucRC.Text, out sExiste, out sMensajeConsulta, out sPV_Error, out sError);
            {
                if (sExiste == "S")
                {
                    SINOMessageBox3.ShowMessage(sMensajeConsulta + "<br>" + "¿Desea realizar la consulta nuevamente?");
                }
                else
                {
                    ConsultaRegistroCivil();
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de Verificar la Información" + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName, "Exception : VERIFICA DATOS");
        }

    }

    private void ConsultaRegistroCivil()
    {
        try
        {
            string sPV_Error, sMensajeError, sEtiqueta;

            string sCalle, sCodigoError, sCondicionCedulado, sConyuge, sDomicilio, sError, sEstadoCivil, sFechaCedulacion, sFechaFallecimiento,
                   sFechaMatrimonio, sFechaNacimiento, sInstruccion, sLugarNacimiento, sNUI_Out, sNacionalidad, sNombre, sNombreMadre,
                   sNombrePadre, sNumeroCasa, sProfesion, sSexo, sErrorCapa;

            byte[] sFirma, sFotografia;

            DataSet ds = (new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).DatosAccesoWebservices(out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (txtCedualRucRC.Text.Length == 0)
                    {
                        ModalPopupExtender1.Show();
                        lblMensajeRC.Text = "Tiene que ingresar el Número de Cédula o RUC.";
                        return;
                    }


                    if (ds.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString().Length == 0 || ds.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString().Length == 0 ||
                       ds.Tables[0].Rows[0]["USUARIO"].ToString().Length == 0 || ds.Tables[0].Rows[0]["CONTRASENA"].ToString().Length == 0)
                    {
                        lblMensajeRC.Text = "Tiene que configurar los parámetros en la tabla --SIFV_PARAM_REGISTRO_CIVIL--";
                        return;
                    }

                    if (chkCodigoDactilar.Checked == true)//---RECUPERA LA INFORMACION POR EL NUMERO DE CEDULA Y CODIGO DACTILAR
                    {
                        if (txtCodigoDactilarRC.Text.Length == 0)
                        {
                            ModalPopupExtender1.Show();
                            lblMensajeRC.Text = "Tiene que Ingresar el Codigo Dactilar.";
                            return;
                        }

                        ClaseRegistroCIVIL.BusquedaPorNUIIndividual(ds.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString(),
                                                                    ds.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString(),
                                                                    ds.Tables[0].Rows[0]["USUARIO"].ToString(),
                                                                    ds.Tables[0].Rows[0]["CONTRASENA"].ToString(), txtCedualRucRC.Text, txtCodigoDactilarRC.Text,

                                                                    out sCalle, out sCodigoError, out sCondicionCedulado, out sConyuge,
                                                                    out sDomicilio, out sError, out sEstadoCivil, out sFechaCedulacion,
                                                                    out sFechaFallecimiento, out sFechaMatrimonio, out sFechaNacimiento,
                                                                    out sFirma, out sFotografia, out sInstruccion, out sLugarNacimiento,
                                                                    out sNUI_Out, out sNacionalidad, out sNombre, out sNombreMadre,
                                                                    out sNombrePadre, out sNumeroCasa, out sProfesion, out sSexo, out sErrorCapa);
                        if (sErrorCapa.Length == 0)
                        {
                            if (sCodigoError == "000")
                            {
                                if ((new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).GuardarDatosRegistroCivil(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                                          txtCedualRucRC.Text, txtCodigoDactilarRC.Text, sNombre, sLugarNacimiento, sFechaNacimiento, sFechaCedulacion,
                                                                                                          sFechaFallecimiento, sFechaMatrimonio, sInstruccion, sProfesion, sSexo, sEstadoCivil, sNacionalidad, sDomicilio,
                                                                                                          sCalle, sNumeroCasa, sCondicionCedulado, sConyuge, sNombreMadre, sNombrePadre, sFirma, sFotografia,
                                                                                                          out sPV_Error, out sError))
                                {
                                    if (sPV_Error.Length == 0)
                                    {
                                        //*****CARGA LOS DATOS DEL REGISTRO CIVIL
                                        DatosRegistroCivil(txtCedualRucRC.Text, out sMensajeError, out sEtiqueta);
                                        if (sMensajeError.Length != 0)
                                        {
                                            ModalPopupExtender1.Show();
                                            lblMensajeRC.Text = sEtiqueta + "<br>" + sMensajeError;
                                            return;
                                        }

                                        ModalPopupExtender1.Show();
                                        lblMensajeRC.Text = "Consulta realizada con Exito...";
                                    }
                                    else
                                    {
                                        ModalPopupExtender1.Show();
                                        lblMensajeRC.Text = "MENSAJE BD : GUARDAR DATOS REGISTRO CIVIL<br>" + sPV_Error;
                                    }
                                }
                                else
                                {
                                    ModalPopupExtender1.Show();
                                    lblMensajeRC.Text = "ERROR : GUARDAR DATOS REGISTRO CIVIL<br>" + sError;
                                }
                            }
                            else
                            {
                                ModalPopupExtender1.Show();
                                lblMensajeRC.Text = "MENSAJE ERROR: REGISTRO CIVIL<br>" + sError;
                            }
                        }
                        else
                        {
                            ModalPopupExtender1.Show();
                            lblMensajeRC.Text = "Exception : CAPA clsRegistroCivil<br>" + sErrorCapa;
                        }

                    }
                    else//----RECUPERA LA INFORAMCION POR EL NUMERO DE CEDULA
                    {
                        ClaseRegistroCIVIL.BusquedaPorCedula(ds.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString(),
                                                                    ds.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString(),
                                                                    ds.Tables[0].Rows[0]["USUARIO"].ToString(),
                                                                    ds.Tables[0].Rows[0]["CONTRASENA"].ToString(), txtCedualRucRC.Text,

                                                                    out sCalle, out sCodigoError, out sCondicionCedulado, out sConyuge,
                                                                    out sDomicilio, out sError, out sEstadoCivil, out sFechaCedulacion,
                                                                    out sFechaFallecimiento, out sFechaMatrimonio, out sFechaNacimiento,
                                                                    out sFirma, out sFotografia, out sInstruccion, out sLugarNacimiento,
                                                                    out sNUI_Out, out sNacionalidad, out sNombre, out sNombreMadre,
                                                                    out sNombrePadre, out sNumeroCasa, out sProfesion, out sSexo, out sErrorCapa);
                        if (sErrorCapa.Length == 0)
                        {
                            if (sCodigoError == "000")
                            {
                                if ((new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).GuardarDatosRegistroCivil(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                                          txtCedualRucRC.Text, txtCodigoDactilarRC.Text, sNombre, sLugarNacimiento, sFechaNacimiento, sFechaCedulacion,
                                                                                                          sFechaFallecimiento, sFechaMatrimonio, sInstruccion, sProfesion, sSexo, sEstadoCivil, sNacionalidad, sDomicilio,
                                                                                                          sCalle, sNumeroCasa, sCondicionCedulado, sConyuge, sNombreMadre, sNombrePadre, sFirma, sFotografia,
                                                                                                          out sPV_Error, out sError))
                                {
                                    if (sPV_Error.Length == 0)
                                    {
                                        //*****CARGA LOS DATOS DEL REGISTRO CIVIL
                                        DatosRegistroCivil(txtCedualRucRC.Text, out sMensajeError, out sEtiqueta);
                                        if (sMensajeError.Length != 0)
                                        {
                                            ModalPopupExtender1.Show();
                                            lblMensajeRC.Text = sEtiqueta + "<br>" + sMensajeError;
                                            return;
                                        }

                                        ModalPopupExtender1.Show();
                                        lblMensajeRC.Text = "Consulta realizada con Exito...";
                                    }
                                    else
                                    {
                                        ModalPopupExtender1.Show();
                                        lblMensajeRC.Text = "MENSAJE BD : GUARDAR DATOS REGISTRO CIVIL<br>" + sPV_Error;
                                    }
                                }
                                else
                                {
                                    ModalPopupExtender1.Show();
                                    lblMensajeRC.Text = "ERROR : GUARDAR DATOS REGISTRO CIVIL<br>" + sError;
                                }
                            }
                            else
                            {
                                ModalPopupExtender1.Show();
                                lblMensajeRC.Text = "MENSAJE ERROR: REGISTRO CIVIL<br>" + sError;
                            }
                        }
                        else
                        {
                            ModalPopupExtender1.Show();
                            lblMensajeRC.Text = "Exception : CAPA clsRegistroCivil<br>" + sErrorCapa;
                        }
                    }
                }
                else
                {
                    ModalPopupExtender1.Show();
                    lblMensajeRC.Text = "MENSAJE BD : OBTENER DATOS ACCESO<br>" + sPV_Error;
                }
            }
            else
            {
                ModalPopupExtender1.Show();
                lblMensajeRC.Text = "ERROR : OBTENER DATOS ACCESO<br>" + sError;
            }
        }
        catch (Exception ex)
        {
            ModalPopupExtender1.Show();

            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            lblMensajeRC.Text = "Exception : CONSULTA REGISTRO CIVIL<br>" + "Ha ocurrido un error al momento de Verificar la Información" + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName;
        }
    }


    private void DatosRegistroCivil(string sNumeroCedula, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sPV_Error;

        try
        {
            DataSet ds = (new clsRegistroCivilProcedimientos((objGeneral)Session["servidor"])).CargarDatosRegistroCivil(sNumeroCedula, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {

                    ImgFotoFirma.ImageUrl = "";
                    ImgFotoSocio.ImageUrl = "";
                    if (chkCodigoDactilar.Checked == true)
                    {
                        Byte[] bytes = ((byte[])(ds.Tables[0].Rows[0]["FIRMA"]));
                        string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                        ImgFotoFirma.ImageUrl = "data:image/png;base64," + base64String;

                        Byte[] bytes1 = ((byte[])(ds.Tables[0].Rows[0]["FOTOGRAFIA"]));
                        string base64String1 = Convert.ToBase64String(bytes1, 0, bytes1.Length);
                        ImgFotoSocio.ImageUrl = "data:image/png;base64," + base64String1;
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE BD : CARGAR DATOS REGISTRO CIVIL";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : CARGAR DATOS REGISTRO CIVIL";
                sMensajeError = sError;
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

            sEtiqueta = "Exception :CARGAR DATOS REGISTRO CIVIL";
            sMensajeError = "Ha ocurrido un error al momento de cargar los datos del Registro Civil..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    void omb_SI3ButtonPressed(object sender, EventArgs args)
    {
        ConsultaRegistroCivil();
    }

    void omb_NO3ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;

        //*****CARGA LOS DATOS DEL REGISTRO CIVIL
        DatosRegistroCivil(txtCedualRucRC.Text, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
        }
    }


    protected void chkSelec_CheckedChanged(object sender, EventArgs e)
    {

        for (int i = 0; i < grdCuentasAPPWEB.Rows.Count; i++)
        {
            //string sValor = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblValor")).Text;

            if (((CheckBox)grdCuentasAPPWEB.Rows[i].FindControl("chkSelec")).Checked)
            {

                txtCodSocioAPPWEB.Text = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblCodigoSocioGRDCUENAPPWEB")).Text;
                txtEmailAPPWEB.Text = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblEmailGRDCUENAPPWEB")).Text;
                txtCodigoProductoCuentasAPP.Text = ((TextBox)grdCuentasAPPWEB.Rows[i].FindControl("txtCodProductoGRDCUENAPPWEB")).Text;
                txtNumCuentasAPP.Text = ((TextBox)grdCuentasAPPWEB.Rows[i].FindControl("txtNumCuentaGRDCUENAPPWEB")).Text;
                txtCedualAntCuentaAPP.Text = ((TextBox)grdCuentasAPPWEB.Rows[i].FindControl("txtCedFirmanteGRDCUENAPPWEB")).Text;

                ddlTipoCedula.SelectedValue = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblCodigoIdenGRDCUENAPPWEB")).Text;
                txtNumeroCedulaCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblNumeroIdenGRDCUENAPPWEB")).Text;
                txtApellidoPatCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblApellidoPaternoGRDCUENAPPWEB")).Text;
                txtApellidoMatCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblApellidoMaternoGRDCUENAPPWEB")).Text;
                txtNombresCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblNombresGRDCUENAPPWEB")).Text;
                txtLugarDireccionCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblLugarDireccionGRDCUENAPPWEB")).Text;
                txtNombreLugarCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblNombreLugarGRDCUENAPPWEB")).Text;
                txtCallePrincipalCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblCallePrincipalGRDCUENAPPWEB")).Text;
                txtNumeroCasaCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblNumeroCasaGRDCUENAPPWEB")).Text;
                txtCalleSecundariaCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblCalleSecundariaGRDCUENAPPWEB")).Text;
                txtSectorCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblSectorGRDCUENAPPWEB")).Text;
                txtTelefonoCtaAPP.Text = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblTelefonoGRDCUENAPPWEB")).Text;
                rblSexoCtaAPP.SelectedValue = ((Label)grdCuentasAPPWEB.Rows[i].FindControl("lblSexoGRDCUENAPPWEB")).Text;

            }
        }
    }

    protected void btnImprimirContarato_Click(object sender, EventArgs e)
    {
        try
        {
            int iNroChecks = 0;
            for (int i = 0; i < grdCuentas.Rows.Count; i++)
            {
                if (((CheckBox)grdCuentas.Rows[i].FindControl("chkSelecImp")).Checked)
                {
                    iNroChecks = iNroChecks + 1;
                }
            }

            if (iNroChecks > 1)
            {
                iNroChecks = 0;
                OKMessageBox1.ShowMessage("Solo se puede seleccionar una cuenta a la vez para Imprimir");
                return;
            }

            int iValor = 0;

            for (int i = 0; i < grdCuentas.Rows.Count; i++)
            {
                if (((CheckBox)grdCuentas.Rows[i].FindControl("chkSelecImp")).Checked)
                {
                    iValor = iValor + 1;
                    lblCodProdAhorro.Text = ((TextBox)grdCuentas.Rows[i].FindControl("txtCodProducto")).Text;
                    lblCuentaAhorro.Text = ((TextBox)grdCuentas.Rows[i].FindControl("txtNumCuenta")).Text;
                    lblTipoCuenta.Text = ((TextBox)grdCuentas.Rows[i].FindControl("txtTipoCuenta")).Text;
                    lblCuenNombre.Text = ((TextBox)grdCuentas.Rows[i].FindControl("txtCuenNombre")).Text;
                    lblCuenCedulaBene.Text = ((TextBox)grdCuentas.Rows[i].FindControl("txtCuenCedulaBene")).Text;
                    lblCuenNombreBene.Text = ((TextBox)grdCuentas.Rows[i].FindControl("txtCuenNombreBene")).Text;
                    lblFechaApertura.Text = Convert.ToDateTime(((TextBox)grdCuentas.Rows[i].FindControl("txtFechaApertura")).Text).ToShortDateString();

                    if (lblCodProdAhorro.Text.Equals("1") && ((TextBox)grdCuentas.Rows[i].FindControl("txtTipoCuenta")).Text == "PR")
                    {
                        if (txtCedula.Text.Length == 10)
                        {
                            ImprimirContratoIngresoNat(((TextBox)grdCuentas.Rows[i].FindControl("txtTipoCuenta")).Text);
                        }

                        if (txtCedula.Text.Length == 13)
                        {
                            ImprimirContratoIngresoJur();
                        }
                    }

                    if (lblCodProdAhorro.Text.Equals("1") && ((TextBox)grdCuentas.Rows[i].FindControl("txtTipoCuenta")).Text.Length == 0)
                    {
                        if (txtCedula.Text.Length == 10)
                        {
                            ImprimirContratoIngresoNat("0");
                        }

                        if (txtCedula.Text.Length == 13)
                        {
                            ImprimirContratoIngresoJur();
                        }
                    }

                    if (lblCodProdAhorro.Text.Equals("1") && ((TextBox)grdCuentas.Rows[i].FindControl("txtTipoCuenta")).Text == "ME")
                    {
                        ImprimirContratoIngresoNat(((TextBox)grdCuentas.Rows[i].FindControl("txtTipoCuenta")).Text);
                    }

                }
            }



            if (iValor == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar una cuenta para poder imprimir..");
                return;
            }


        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Error en impresion de Contrato.. " + ex);
            return;
        }

    }

    private void ImprimirContratoIngresoNat(string stipocuenta)
    {
        try
        {
            r2d2 r = new r2d2();
            char cValor = '0';
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\ContrAperturaCtaNat_" + sIP + ".pdf";

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt;

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            iTextSharp.text.Document Doc = new iTextSharp.text.Document();

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();


            //iTextSharp.text.FontFactory.GetFont("Consolas", 9, iTextSharp.text.Font.NORMAL)
            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 13, Font.BOLD);
            Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.BOLD);
            Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letraTitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraAzul = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.NORMAL);

            Font letraBold = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 9, Font.BOLD);
            Font letraNormal = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 9, Font.NORMAL);


            PdfPTable tsolIng = new PdfPTable(2);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tsolIng.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tsolIng.TotalWidth = page.Width - 90;                 //Le damos el tamaño de la tabla
            // tsolIng.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tsolIng.HorizontalAlignment = 0;
            float[] widthstsolIng = new float[] { .003f, .10f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tsolIng.SetWidths(widthstsolIng);                            //Agregamos los anchos a nuestra tabla


            PdfPTable tfinf8 = new PdfPTable(2);
            tfinf8.WidthPercentage = 100;
            tfinf8.TotalWidth = page.Width - 100;
            tfinf8.HorizontalAlignment = 0;
            float[] widths8 = new float[] { .7f, .4f };
            tfinf8.SetWidths(widths8);
            tfinf8.SpacingAfter = 20f;

            PdfPTable tfirm = new PdfPTable(2);
            tfirm.WidthPercentage = 100;
            tfirm.TotalWidth = page.Width - 100;
            tfirm.HorizontalAlignment = 1;
            //tfirm.LockedWidth = true;     //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            float[] widthtfirm = new float[] { .7f, .7f };
            tfirm.SetWidths(widthtfirm);
            tfirm.SpacingAfter = 20f;

            string sDia = Convert.ToDateTime(lblFechaApertura.Text).Day.ToString();
            string sMes = Convert.ToDateTime(lblFechaApertura.Text).ToString("MMMM");
            string sAnio = Convert.ToDateTime(lblFechaApertura.Text).Year.ToString();

            ////----------------------------------------------------------------////

            sError = "";

            dt = (new clsInformacion(objGen)).p_obtiene_socios_gen(txtSocio.Text, objUse.SCodigoEmp, out sError);

            string scodigo_sucursal_cuenta = "";

            DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad from sifv_sucursales WHERE codigo_sucursal =" + objUse.SCodSuc, out sError));
            string sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString();

            if (stipocuenta == "ME") // MENOR
            {
                DataSet SucCuenta = ((new clsInformacion(objGen)).CargarDatosSql("select codigo_sucursal from socios where codigo_socio in ( " +
                                                                                 "select cod_menor_Edad from capta_cuentas_socios where codigo_producto = " + lblCodProdAhorro.Text + " and cuen_numero_cuenta = " + lblCuentaAhorro.Text +")", out sError));
                if (sError.Length == 0)
                {
                    if (SucCuenta.Tables[0].Rows.Count == 0)
                    {
                        OKMessageBox1.ShowMessage("No existe informacion del codigo del Menor de Edad.<br>" +
                                                  "Sucursal: " + SucCuenta.Tables[0].Rows[0]["codigo_sucursal"].ToString());
                        return;
                    }
                    else
                    {
                        scodigo_sucursal_cuenta = SucCuenta.Tables[0].Rows[0]["codigo_sucursal"].ToString();
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR :  CUENTA" + lblCuentaAhorro.Text +  " PRODUCTO ; " + lblCodProdAhorro.Text);
                    return;
                }

            }
            else
            {
                scodigo_sucursal_cuenta = dt.Tables[0].Rows[0]["codigo_sucursal"].ToString();
            }


            DataSet dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, (select Descripcion from act_cargos where codigo_cargo=sifv_usuarios_sistema.codigo_cargo) cargo "
                                                                            + "from sifv_usuarios_sistema where codigo_sucursal = " + dt.Tables[0].Rows[0]["codigo_sucursal"].ToString()
                                                                            + "and trim(codigo_cargo) in (91,8) and estado = 'A'", out sError));
            if (sError.Length == 0)
            {
                if (dtJefeAge.Tables[0].Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("No existe los datos del Jefe de Agencia.<br>" +
                                              "Sucursal: " + dt.Tables[0].Rows[0]["codigo_sucursal"].ToString());
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : DATOS JEFE DE AGENCIA");
                return;
            }



            PdfPCell celd = new PdfPCell(new Phrase("CONTRATO DE APERTURA DE CUENTA DE AHORROS\n", letravalorPat));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 2;
            tsolIng.AddCell(celd);

            if (lblTipoCuenta.Text.Equals("PR") || lblTipoCuenta.Text.Trim().Length == 0)
            {
                PdfPCell celd1 = new PdfPCell(new Phrase("En la ciudad de Cuenca, a los " + sDia + " del mes de " + sMes + " del año " + sAnio
                + ", comparecen a la celebración del presente contrato de apertura de cuenta de ahorros, por una parte, la Cooperativa de Ahorro y Crédito CREA., "
                + "en adelante “La Cooperativa o CREA” , debidamente representado por el funcionario autorizado que comparece a suscribir este documento; y, por otra parte comparece " + txtCliente.Text
                + " con cédula de ciudadanía número " + txtCedula.Text + ". quien en adelante se denominará como “El Socio”  o “Titular”. Los comparecientes  de forma conjunta "
                + "podrán ser denominadas como “Las partes” quienes libre y voluntariamente suscriben el presente contrato al tenor de las siguientes cláusulas:\n", letraNormal));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd1.Colspan = 2;
                tsolIng.AddCell(celd1);
            }
            else
            {
                PdfPCell celd1 = new PdfPCell(new Phrase("En la ciudad de Cuenca, a los " + sDia + " del mes de " + sMes + " del año " + sAnio
                + ", comparecen a la celebración del presente contrato de apertura de cuenta de ahorros, por una parte, la Cooperativa de Ahorro y Crédito CREA., "
                + "en adelante “La Cooperativa o CREA” , debidamente representado por el funcionario autorizado que comparece a suscribir este documento; y, por otra parte comparece " + txtCliente.Text
                + " con cédula de ciudadanía número " + txtCedula.Text + " en calidad de representante legal del menor de edad " + lblCuenNombreBene.Text + " conforme se justifica con la documentación que se adjunta, "
                + "quien en adelante se denominará como “El Socio”  o “Titular”. Los comparecientes  de forma conjunta podrán ser denominadas como “Las partes” "
                + "quienes libre y voluntariamente suscriben el presente contrato al tenor de las siguientes cláusulas:\n\n", letraNormal));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd1.Colspan = 2;
                tsolIng.AddCell(celd1);
            }


            var phrase0 = new Phrase();
            phrase0.Add(new Chunk("PRIMERA: APERTURA DE LA CUENTA DE AHORROS: ", letraBold));
            phrase0.Add(new Chunk("El SOCIO después de cumplir con todos los requisitos legales exigidos por la normativa vigente,  solicita a CREA la apertura de una cuenta de ahorros por lo que, "
            + "la Cooperativa después de verificar que los requisitos sean cumplidos procede aperturar la cuenta de ahorros No. " + dt.Tables[0].Rows[0]["codigo_sucursal"].ToString().PadLeft(3, cValor) + "-" + lblCodProdAhorro.Text.PadLeft(3, cValor) + "-" + lblCuentaAhorro.Text + ", en dólares americanos a nombre del “SOCIO”.\n\n", letraNormal));
            PdfPCell celd1a = new PdfPCell(new Phrase(phrase0));
            celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd1a.Colspan = 2;
            tsolIng.AddCell(celd1a);

            var phrase1 = new Phrase();
            phrase1.Add(new Chunk("SEGUNDA: OBLIGACIONES DEL TITULAR: ", letraBold));
            phrase1.Add(new Chunk("Es obligación del Socio, titular de la cuenta de ahorros cumplir con todos los términos del presente "
            + "contrato de apertura de cuenta, así como las condiciones y uso de la misma.\n\n", letraNormal));
            PdfPCell celd2 = new PdfPCell(new Phrase(phrase1));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2.Colspan = 2;
            tsolIng.AddCell(celd2);


            var phrase2 = new Phrase();
            phrase2.Add(new Chunk("TERCERA: OBLIGACIONES DE LA COOPERATIVA: ", letraBold));
            phrase2.Add(new Chunk("Son obligaciones de la Cooperativa las siguientes: ", letraNormal));
            PdfPCell celd3 = new PdfPCell(new Phrase(phrase2));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd3.Colspan = 2;
            tsolIng.AddCell(celd3);

            PdfPCell celd4 = new PdfPCell(new Phrase("a)", letraBold));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd4);

            PdfPCell celd5 = new PdfPCell(new Phrase("Disponibilidad inmediata de los valores depositados en la cuenta del SOCIO. En caso de existencia de billetes falsificados, el SOCIO debe obligatoriamente "
            + "llenar el respectivo formulario de especies falsificadas emitido por el Banco Central del Ecuador, y de sólo darles disponibilidad únicamente aquellos que sean "
            + "ratificados como legítimos.", letraNormal));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd5);

            PdfPCell celd6 = new PdfPCell(new Phrase("b)", letraBold));
            celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd6);

            PdfPCell celd7 = new PdfPCell(new Phrase("Dar atención al SOCIO por medio de sus agencias de acuerdo con los horarios que Cooperativa CREA mantiene; o por medio de sus canales electrónicos.", letraNormal));
            celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd7.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd7);

            PdfPCell celd8 = new PdfPCell(new Phrase("c)", letraBold));
            celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd8);

            PdfPCell celd9 = new PdfPCell(new Phrase("La Cooperativa se reserva el derecho de establecer montos máximos para retiros en los horarios diferidos o extendidos. De igual forma, todas las "
            + "transacciones, tanto de depósitos como de retiros, se contabilizarán y registrarán para todos los efectos con la fecha que se dispone en las Resoluciones "
            + "emitidas por la  Junta de Regulación y Política Monetaria y Financiera; y además por la Superintendencia de Economía Popular y Solidaria.", letraNormal));
            celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd9.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd9);

            PdfPCell celd10 = new PdfPCell(new Phrase("d)", letraBold));
            celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd10.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd10);

            PdfPCell celd11 = new PdfPCell(new Phrase("La tasa de interés para los depósitos de ahorro será fijada por la Administración de la Cooperativa, de acuerdo con las disposiciones de Ley y regulaciones "
            + "de la Superintendencia de Economía Popular y Solidaria. Las tasas de interés vigentes que la Cooperativa pagará a sus socios serán difundidas por medios de "
            + "sus canales electrónicos oficiales o por medio del personal que se encuentra en las agencias.\n", letraNormal));
            celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd11.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd11);

            PdfPCell celd12 = new PdfPCell(new Phrase("CUARTA: COSTOS DE SERVICIOS:", letraBold));
            celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd12.HorizontalAlignment = Element.ALIGN_LEFT;
            celd12.Colspan = 2;
            tsolIng.AddCell(celd12);

            PdfPCell celd13 = new PdfPCell(new Phrase("a)", letraBold));
            celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd13.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd13);

            PdfPCell celd14 = new PdfPCell(new Phrase("La Cooperativa determinará en función de las leyes vigentes, resoluciones de la Superintendencia de Economía Popular y Solidaria y políticas "
            + "establecidas, según el caso, el valor de los servicios, que se derivan de este contrato, los mismos que serán cancelados por EL SOCIO; por lo que el "
            + "SOCIO conoce y autoriza que la Cooperativa proceda a debitar automáticamente de su cuenta los costos que sean legales y determinados  por la ley ecuatoriana.", letraNormal));
            celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd14.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd14);

            PdfPCell celd15 = new PdfPCell(new Phrase("a)", letraBold));
            celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd15.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd15);

            PdfPCell celd16 = new PdfPCell(new Phrase("La Cooperativa determinará en función de las leyes vigentes, resoluciones de la Superintendencia de Economía Popular y Solidaria y políticas "
            + "establecidas, según el caso, el valor de los servicios, que se derivan de este contrato, los mismos que serán cancelados por EL SOCIO; por lo que el "
            + "SOCIO conoce y autoriza que la Cooperativa proceda a debitar automáticamente de su cuenta los costos que sean legales y determinados  por la ley ecuatoriana.", letraNormal));
            celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd16.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd16);

            PdfPCell celd17 = new PdfPCell(new Phrase("b)", letraBold));
            celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd17.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd17);

            PdfPCell celd18 = new PdfPCell(new Phrase("En aquellos casos en que así lo establezca la normativa vigente, el Titular podrá informarse de las modificaciones y establecimientos de nuevas tasas "
            + "de interés, de las nuevas tarifas por servicios, y en general de cualquier otro costo asociado al servicio de la cuenta de ahorros, a través de la publicación "
            + "de la Cooperativa por medio de su página web www.crea.fin.ec; medios digitales o directamente en sus agencias.", letraNormal));
            celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd18.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd18);

            PdfPCell celd19 = new PdfPCell(new Phrase("c)", letraBold));
            celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd19.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd19);

            PdfPCell celd20 = new PdfPCell(new Phrase("Las tarifas divulgadas por la Cooperativa serán de inmediata aplicación en las operaciones derivadas de peticiones concretas e individualizadas del Titular."
            , letraNormal));
            celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd20.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd20);

            PdfPCell celd21 = new PdfPCell(new Phrase("d)", letraBold));
            celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd21.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd21);

            PdfPCell celd22 = new PdfPCell(new Phrase("Todas las notificaciones y comunicaciones que la Cooperativa entregue al SOCIO en virtud y ejecución del presente contrato podrán efectuarse por "
            + "cualquier medio que sea considerado válido, incluido entre otros la información pública que consta en la página web www.crea.fin.ec, o mediante el "
            + "envío de mensajes de correo electrónico, por telefonía celular, por correo electrónico, entre otros. A estos efectos, se considerará como domicilio o "
            + "dirección de correo electrónico del SOCIO, aquellos que este haya registrado, comunicado o declarado a la Cooperativa, en tanto la Cooperativa no haya "
            + "recibido instrucciones escritas del Titular indicando nuevo domicilio o dirección de correo electrónico.\n", letraNormal));
            celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd22.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd22);

            PdfPCell celd23 = new PdfPCell(new Phrase("QUINTA: AUTORIZACIONES EXPRESAS QUE RIGEN ESTE CONTRATO:", letraBold));
            celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd23.HorizontalAlignment = Element.ALIGN_LEFT;
            celd23.Colspan = 2;
            tsolIng.AddCell(celd23);

            PdfPCell celd24 = new PdfPCell(new Phrase("a)", letraBold));
            celd24.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd24.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd24);

            PdfPCell celd25 = new PdfPCell(new Phrase("EL SOCIO autoriza a la Cooperativa CREA a debitar  de forma automática de su cuenta de ahorros la cantidad que, por concepto de cualquier tipo "
            + "de obligaciones crediticias directas o indirectas, vencidas o declaradas de plazo vencido, tenga o  llegare  a  contraer  con  la Cooperativa, intereses, "
            + "inclusive gastos, comisiones e impuestos respectivos; debiendo la Cooperativa presentar los documentos de respaldo de las cantidades debitadas y adeudadas.", letraNormal));
            celd25.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd25.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd25);

            PdfPCell celd26 = new PdfPCell(new Phrase("b)", letraBold));
            celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd26.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd26);

            PdfPCell celd27 = new PdfPCell(new Phrase("El SOCIO autoriza a la Cooperativa CREA a realizar llamadas o visitas para fines comerciales, financieros, publicitarios, cobros y todo cuanto "
            + "requiera, por lo que el SOCIO registra sus datos personales  y consiente para que la Cooperativa pueda usar los mismos.", letraNormal));
            celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd27.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd27);

            PdfPCell celd28 = new PdfPCell(new Phrase("c)", letraBold));
            celd28.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd28.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd28);

            PdfPCell celd29 = new PdfPCell(new Phrase("El SOCIO autoriza y conoce que todas las notificaciones y comunicaciones relacionadas con los servicios electrónicos, así como movimientos y "
            + "transacciones que realice utilizando dichas plataformas lo hará de forma electrónica.", letraNormal));
            celd29.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd29.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd29);

            PdfPCell celd30 = new PdfPCell(new Phrase("d)", letraBold));
            celd30.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd30.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd30);

            PdfPCell celd31 = new PdfPCell(new Phrase("Las demás que se establecen en este contrato.\n", letraNormal));
            celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd31.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd31);

            PdfPCell celd32 = new PdfPCell(new Phrase("SEXTA: USO DE APLICATIVO MOVIL Y WEB :", letraBold));
            celd32.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd32.HorizontalAlignment = Element.ALIGN_LEFT;
            celd32.Colspan = 2;
            tsolIng.AddCell(celd32);

            PdfPCell celd33 = new PdfPCell(new Phrase("a)", letraBold));
            celd33.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd33.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd33);

            PdfPCell celd34 = new PdfPCell(new Phrase("El SOCIO al momento de iniciar sus actividades financieras con la Cooperativa CREA adquiere todos los beneficios que esta presta, uno de ellos es "
            + "el beneficio del uso de la aplicación móvil  y web transaccional,  por lo que, el SOCIO conoce y acepta que es única y exclusiva responsabilidad del "
            + "titular de la cuenta mantener las seguridades adecuadas para el uso y manipulación de la misma.", letraNormal));
            celd34.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd34.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd34);

            PdfPCell celd35 = new PdfPCell(new Phrase("b)", letraBold));
            celd35.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd35.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd35);

            PdfPCell celd36 = new PdfPCell(new Phrase("El SOCIO declara que todos los actos realizados desde la Web transaccional o App móvil será de su absoluta responsabilidad "
            + "debiendo custodiar sus contraseñas y accesos.", letraNormal));
            celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd36.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd36);

            PdfPCell celd37 = new PdfPCell(new Phrase("c)", letraBold));
            celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd37.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd37);

            PdfPCell celd38 = new PdfPCell(new Phrase("El SOCIO declara que tanto el número de celular, así como el correo electrónico registrado son los que utiliza y por lo tanto, toda orden que sea "
            + "aceptada por estos medios se entenderá que los realizó el SOCIO directamente.", letraNormal));
            celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd38.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd38);

            PdfPCell celd39 = new PdfPCell(new Phrase("d)", letraBold));
            celd39.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd39.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd39);

            PdfPCell celd40 = new PdfPCell(new Phrase("En caso de que el SOCIO mantenga una cuenta conjunta y descargue los aplicativos móviles o web, conoce y declara que toda transacción o acción "
            + "realizada será  responsabilidad de la persona quien descargue el aplicativo; por lo tanto,  EL SOCIO será el único responsable de administrar o bloquear "
            + "los ingresos electrónicos; en virtud de eso  libera a la Cooperativa CREA de cualquier responsabilidad legal.", letraNormal));
            celd40.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd40.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd40);

            PdfPCell celd41 = new PdfPCell(new Phrase("e)", letraBold));
            celd41.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd41.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd41);

            PdfPCell celd42 = new PdfPCell(new Phrase("Al utilizar  los servicios electrónicos, el SOCIO  conoce que las interacciones por internet nunca serán totalmente privadas ni seguras, y que el nivel de "
            + "seguridad de su dispositivo es de su responsabilidad. Aunque la Cooperativa CREA interponga todas las medidas de seguridad necesarias para proteger "
            + "el contenido de las transacciones o comunicaciones, CREA no se hace responsable por cualquier virus o daño informático o tecnológico que se pudiera "
            + "presentar en el transcurso de la manipulación de los servicios electrónicos.", letraNormal));
            celd42.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd42.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd42);

            PdfPCell celd43 = new PdfPCell(new Phrase("f)", letraBold));
            celd43.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd43.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd43);

            PdfPCell celd44 = new PdfPCell(new Phrase("CREA no se responsabiliza por la compatibilidad del equipo que use el SOCIO para ingresar a los servicios electrónicos, ni por los gastos asociados "
            + "con la instalación, el uso y el mantenimiento del equipo o las líneas telefónicas, así como tampoco se responsabiliza sobre el proveedor de internet ni la "
            + "disponibilidad del mismo.", letraNormal));
            celd44.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd44.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd44);

            PdfPCell celd45 = new PdfPCell(new Phrase("g)", letraBold));
            celd45.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd45.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd45);

            PdfPCell celd46 = new PdfPCell(new Phrase("CREA no será responsable directa ni indirectamente por la información, las instrucciones, configuraciones y registros incorrectos que el SOCIO "
            + "entregue.", letraNormal));
            celd46.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd46.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd46);

            PdfPCell celd47 = new PdfPCell(new Phrase("h)", letraBold));
            celd47.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd47.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd47);

            PdfPCell celd48 = new PdfPCell(new Phrase("El SOCIO acepta y comprende que la Cooperativa  CREA depende de la información que el SOCIO de a conocer, por lo que autoriza a tomar acción a "
            + "partir de toda instrucción que provenga del usuario y contraseña registrado.", letraNormal));
            celd48.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd48.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd48);

            PdfPCell celd49 = new PdfPCell(new Phrase("i)", letraBold));
            celd49.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd49.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd49);

            PdfPCell celd50 = new PdfPCell(new Phrase("Es obligación del SOCIO tener el equipo tecnológico necesario para poder acceder por medio del internet a los servicios electrónicos que brinda CREA.", letraNormal));
            celd50.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd50.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd50);

            PdfPCell celd51 = new PdfPCell(new Phrase("j)", letraBold));
            celd51.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd51.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd51);

            PdfPCell celd52 = new PdfPCell(new Phrase("El SOCIO debe cumplir las instrucciones y recomendaciones en cuanto a la forma de manipular los servicios electrónicos y las seguridades del mismo.", letraNormal));
            celd52.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd52.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd52);

            PdfPCell celd53 = new PdfPCell(new Phrase("k)", letraBold));
            celd53.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd53.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd53);

            PdfPCell celd54 = new PdfPCell(new Phrase("El SOCIO debe custodiar y mantener en absoluta reserva el usuario, contraseña, clave y /o código de seguridad o Token, que permitan el acceso y uso "
            + "de los servicios electrónicos; siendo de exclusiva responsabilidad del SOCIO los efectos que puedan ocasionar el acceso a su usuario, contraseña, clave "
            + "y o código de seguridad por parte de terceros.", letraNormal));
            celd54.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd54.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd54);

            PdfPCell celd55 = new PdfPCell(new Phrase("l)", letraBold));
            celd55.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd55.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd55);

            PdfPCell celd56 = new PdfPCell(new Phrase("El SOCIO debe  informar a CREA tan pronto tenga conocimiento que los medios de seguridad proporcionados fueron o pudieran estar comprometidos, "
            + "extraviados, sustraídos o vulnerados. De la misma manera, en caso de pérdida o hurto de la contraseña EL SOCIO tiene la obligación de informar a la "
            + "brevedad posible a CREA de forma escrita o por medio de un mensaje por los canales electrónicos  que su ID y o contraseña ha sido usada indebidamente, "
            + "hurtada o vulnerada. En el momento en que CREA confirme el recibo de dicha comunicación suspenderá, sin responsabilidad de ningún tipo, cualquier "
            + "instrucción o transacción que haya recibido con el usuario del ID y contraseñas reportados.", letraNormal));
            celd56.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd56.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd56);

            PdfPCell celd57 = new PdfPCell(new Phrase("m)", letraBold));
            celd57.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd57.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd57);

            PdfPCell celd58 = new PdfPCell(new Phrase("En caso de que el SOCIO necesite asesoría relacionada con los servicios electrónicos deberá comunicarse al call center, 072881707 para que le "
            + "transfieran con un técnico inmediatamente; caso contrario podrá acercarse a cualquiera de las agencias que mantiene CREA para superar cualquier "
            + "consulta o inconveniente.", letraNormal));
            celd58.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd58.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd58);

            PdfPCell celd59 = new PdfPCell(new Phrase("n)", letraBold));
            celd59.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd59.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd59);

            PdfPCell celd60 = new PdfPCell(new Phrase("Para información adicional sobre CREA el SOCIO puede acercarse a cualquiera de sus agencias o interactuar por medio "
            + "de la página web: www.crea.fin.ec.\n", letraNormal));
            celd60.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd60.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd60);

            PdfPCell celd61 = new PdfPCell(new Phrase("SÉPTIMA: ACEPTACIÓN Y CONDICIONES:", letraBold));
            celd61.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd61.HorizontalAlignment = Element.ALIGN_LEFT;
            celd61.Colspan = 2;
            tsolIng.AddCell(celd61);

            PdfPCell celd62 = new PdfPCell(new Phrase("•", letraBold));
            celd62.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd62.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd62);

            PdfPCell celd63 = new PdfPCell(new Phrase("En caso de cambios de correo electrónico, número de teléfono celular o algún otro dato de contacto, el SOCIO acepta que tiene la obligación de "
            + "notificar a CREA inmediatamente. En caso de que no actualice sus datos o registre cambios,  el SOCIO entiende y acepta que las comunicaciones y "
            + "notificaciones enviadas por CREA serán consideradas como enviadas directamente al SOCIO.", letraNormal));
            celd63.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd63.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd63);

            PdfPCell celd64 = new PdfPCell(new Phrase("•", letraBold));
            celd64.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd64.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd64);

            PdfPCell celd65 = new PdfPCell(new Phrase("El SOCIO declara que la información proporcionada en la solicitud de apertura de cuenta de ahorros es correcta y verdadera; y, autoriza al Cooperativa "
            + "para que la compruebe y verifique en cualquier momento.", letraNormal));
            celd65.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd65.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd65);

            PdfPCell celd66 = new PdfPCell(new Phrase("•", letraBold));
            celd66.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd66.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd66);

            PdfPCell celd67 = new PdfPCell(new Phrase("EL SOCIO autoriza a la Cooperativa a proceder con el cierre de la(s) cuenta (s) en caso de que su información sea falsa, por lo que,  conoce que la "
            + "Cooperativa podrá iniciar las acciones legales pertinentes y esta última no tendrá  responsabilidad que se derive de la información proporcionada.", letraNormal));
            celd67.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd67.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd67);

            PdfPCell celd68 = new PdfPCell(new Phrase("•", letraBold));
            celd68.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd68.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd68);

            PdfPCell celd69 = new PdfPCell(new Phrase("EL SOCIO autoriza a la Cooperativa para que efectúe  todas las indagaciones que  deba  realizar para comprobar el origen de  los fondos que  mantenga "
            + "el SOCIO en  depósito o  como inversión, así; como también el destino dado a los financiamientos obtenidos de la Cooperativa; además autoriza a las "
            + "autoridades de la Cooperativa a realizar el análisis y verificación que consideren pertinentes e informar de manera inmediata y documentada al UAFE, "
            + "Superintendencia de Economía Popular y Solidaria o a cualquier autoridad competente en casos de investigación o cuando se detectare sobre las "
            + "transacciones financieras, depósitos, captaciones, etc., que efectúe, movimientos inusuales o sospechosos; el SOCIO renuncia a ejecutar acción o "
            + "pretensión tanto en el ámbito civil, penal o de cualquier índole por estos hechos.", letraNormal));
            celd69.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd69.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd69);

            PdfPCell celd70 = new PdfPCell(new Phrase("•", letraBold));
            celd70.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd70.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd70);

            PdfPCell celd71 = new PdfPCell(new Phrase("EL SOCIO autoriza a CREA o al funcionario (s) que la Cooperativa designe para que se proceda a comprobar la información proporcionada y para "
            + "que consulte las veces que sean necesarias en los Buros de Créditos y/o Central de Riesgo, a fin de conocer acerca de su desempeño como deudor y/o "
            + "autoridades de la Cooperativa a realizar el análisis y verificación que consideren pertinentes e informar de manera inmediata y documentada al UAFE, "
            + "garante, la capacidad de pago o para valorar el riesgo futuro.", letraNormal));
            celd71.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd71.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd71);

            PdfPCell celd72 = new PdfPCell(new Phrase("•", letraBold));
            celd72.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd72.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd72);

            PdfPCell celd73 = new PdfPCell(new Phrase("El SOCIO conoce que la Cooperativa mantiene un valor de cupo para realizar transacciones en las plataformas digitales, sin embargo, en caso de "
            + "necesitar ampliar el cupo transaccional EL SOCIO se compromete a  realizar  una solicitud en cualquiera de las agencias de CREA.\n", letraNormal));
            celd73.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd73.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd73);

            PdfPCell celd74 = new PdfPCell(new Phrase("OCTAVA: RESPONSABILIDADES DEL SOCIO:", letraBold));
            celd74.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd74.HorizontalAlignment = Element.ALIGN_LEFT;
            celd74.Colspan = 2;
            tsolIng.AddCell(celd74);

            PdfPCell celd75 = new PdfPCell(new Phrase("1.", letraBold));
            celd75.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd75.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd75);

            PdfPCell celd76 = new PdfPCell(new Phrase("Usar los servicios electrónicos para lo que están diseñados siguiendo los parámetros e instrucciones establecidos.", letraNormal));
            celd76.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd76.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd76);

            PdfPCell celd77 = new PdfPCell(new Phrase("2.", letraBold));
            celd77.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd77.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd77);

            PdfPCell celd78 = new PdfPCell(new Phrase("Poner en conocimiento de CREA la dirección de correo electrónico y el número de teléfono celular, que declara y acepta serán los únicos medios "
            + "autorizados  para recibir notificaciones, cambios de contraseña, códigos token y todas las demás alertas que se desprendan de la utilización de los "
            + "servicios electrónicos.  En caso de cambiar el correo electrónico o el número de teléfono celular que ha sido proporcionado a CREA, el SOCIO es "
            + "responsable de acercarse a las agencias de CREA para notificar los cambios.", letraNormal));
            celd78.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd78.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd78);

            PdfPCell celd79 = new PdfPCell(new Phrase("3.", letraBold));
            celd79.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd79.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd79);

            PdfPCell celd80 = new PdfPCell(new Phrase("CREA no se responsabiliza de las acciones ejecutadas en los servicios electrónicos o físicos por los menores de edad sin la autorización de los padres, "
            + "representantes, tutores legales o quien ejerza la patria potestad o custodia del menor , pues el SOCIO acepta que es su responsabilidad velar por los "
            + "intereses de los menores de edad.", letraNormal));
            celd80.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd80.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd80);

            PdfPCell celd81 = new PdfPCell(new Phrase("4.", letraBold));
            celd81.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd81.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd81);

            PdfPCell celd82 = new PdfPCell(new Phrase("El SOCIO es el único responsable de entregar la información correcta a CREA entendiendo de que en caso de ser falsa la información, CREA esta en "
            + "su pleno derecho de anular la cuenta.", letraNormal));
            celd82.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd82.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd82);

            PdfPCell celd83 = new PdfPCell(new Phrase("5.", letraBold));
            celd83.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd83.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd83);

            PdfPCell celd84 = new PdfPCell(new Phrase("El SOCIO es el único responsable del manejo de la cuenta de Ahorro aperturada sin embargo, autoriza a CREA para que ejecute todas las acciones de "
            + "diligencia debida que sean necesarias para validar la misma.\n", letraNormal));
            celd84.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd84.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd84);

            PdfPCell celd85 = new PdfPCell(new Phrase("NOVENA: DERECHOS DE CREA", letraBold));
            celd85.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd85.HorizontalAlignment = Element.ALIGN_LEFT;
            celd85.Colspan = 2;
            tsolIng.AddCell(celd85);

            PdfPCell celd86 = new PdfPCell(new Phrase("1.", letraBold));
            celd86.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd86.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd86);

            PdfPCell celd87 = new PdfPCell(new Phrase("Determinar a su criterio qué transacciones no deben ser autorizadas.", letraNormal));
            celd87.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd87.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd87);

            PdfPCell celd88 = new PdfPCell(new Phrase("2.", letraBold));
            celd88.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd88.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd88);

            PdfPCell celd89 = new PdfPCell(new Phrase("Limitar los montos o número de transacciones que el SOCIO pueda realizar por día.\n", letraNormal));
            celd89.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd89.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd89);

            PdfPCell celd90 = new PdfPCell(new Phrase("DÉCIMA: OBLIGACIONES DE CREA", letraBold));
            celd90.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd90.HorizontalAlignment = Element.ALIGN_LEFT;
            celd90.Colspan = 2;
            tsolIng.AddCell(celd90);

            PdfPCell celd91 = new PdfPCell(new Phrase("1.", letraBold));
            celd91.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd91.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd91);

            PdfPCell celd92 = new PdfPCell(new Phrase("Dentro del término pactado, tiene la obligación de ejecutar y confirmar la ejecución de aquellas instrucciones que el SOCIO efectúe con el cumplimiento "
            + "de los requerimientos establecidos en el sistema, salvo que por razones de seguridad y causas ajenas de CREA no puedan realizarse.", letraNormal));
            celd92.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd92.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd92);

            PdfPCell celd93 = new PdfPCell(new Phrase("2.", letraBold));
            celd93.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd93.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd93);

            PdfPCell celd94 = new PdfPCell(new Phrase("CREA mantendrá en estricta confidencialidad la información relacionada con el SOCIO, las operaciones que éste realice y el listado de las direcciones "
            + "de correo electrónico y números de celular que han registrado, tomando todas las medidas necesarias para evitar que terceras personas accedan a "
            + "cualquier información del socio. Sin embargo, por este medio, el SOCIO autoriza a CREA para que solicite y obtenga cualquier información que sea "
            + "necesaria para la Entidad Financiera.", letraNormal));
            celd94.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd94.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd94);

            PdfPCell celd95 = new PdfPCell(new Phrase("3.", letraBold));
            celd95.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd95.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd95);

            PdfPCell celd96 = new PdfPCell(new Phrase("CREA expondrá la información confidencial del SOCIO cuando sea por: a)petición de la autoridad judicial competente, b)para completar las "
            + "transferencias,  c)si el SOCIO autoriza a  un tercero o d) cuando la Cooperativa requiera a fin de iniciar trámites judiciales y para gestiones de cobranza.", letraNormal));
            celd96.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd96.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd96);

            PdfPCell celd97 = new PdfPCell(new Phrase("4.", letraBold));
            celd97.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd97.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd97);

            PdfPCell celd98 = new PdfPCell(new Phrase("Mantendrá todas las medidas de seguridad que sean necesarias para reducir los riesgos de la "
            + "manipulación de los servicios electrónicos.\n", letraNormal));
            celd98.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd98.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd98);

            PdfPCell celd99 = new PdfPCell(new Phrase("DÉCIMA PRIMERA: DE LAS TRANSFERENCIAS.-", letraBold));
            celd99.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd99.HorizontalAlignment = Element.ALIGN_LEFT;
            celd99.Colspan = 2;
            tsolIng.AddCell(celd99);

            PdfPCell celd100 = new PdfPCell(new Phrase("1.", letraBold));
            celd100.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd100.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd100);

            PdfPCell celd101 = new PdfPCell(new Phrase("Se entiende como fondos disponibles aquellos que no están sujetos a retención. ", letraNormal));
            celd101.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd101.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd101);

            PdfPCell celd102 = new PdfPCell(new Phrase("2.", letraBold));
            celd102.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd102.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd102);

            PdfPCell celd103 = new PdfPCell(new Phrase("EL SOCIO es responsable de cualquier pérdida, error o daño de información transacciones y otras pérdidas causados por fallos en su computadora, "
            + "dispositivo móvil o su respectivo proveedor de internet, a su vez, afirma que  CREA no es responsable por daños ocasionados a su equipo, su información "
            + "o sus programas, causados por virus, troyanos, malware, hackers u otros daños que puedan introducirse en su equipo en el transcurso de la interacción "
            + "por internet.", letraNormal));
            celd103.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd103.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd103);

            PdfPCell celd104 = new PdfPCell(new Phrase("3.", letraBold));
            celd104.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd104.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd104);

            PdfPCell celd105 = new PdfPCell(new Phrase("Las transferencias realizadas con el ID. y contraseña registrados por el SOCIO serán consideradas válidas y realizadas por él /ella. En caso de que hayan "
            + "sido vulneradas y dichas acciones no hayan sido realizadas por el SOCIO deberá cambiar la contraseña inmediatamente  y en caso de requerir ayuda "
            + "con el bloqueo de los servicios electrónicos deberá comunicarse con CREA por medio de sus canales de comunicación.\n", letraNormal));
            celd105.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd105.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd105);

            PdfPCell celd105a = new PdfPCell(new Phrase("DÉCIMA SEGUNDA: CREA NO SERA RESPONSABLE.-", letraBold));
            celd105a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd105a.HorizontalAlignment = Element.ALIGN_LEFT;
            celd105a.Colspan = 2;
            tsolIng.AddCell(celd105a);

            PdfPCell celd106 = new PdfPCell(new Phrase("1.", letraBold));
            celd106.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd106.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd106);

            PdfPCell celd107 = new PdfPCell(new Phrase("Por daños o perjuicios que sufra el SOCIO, si éstos son el resultado de interrupciones de los servicios financieros, de electricidad, mala manipulación, "
            + "uso indebido y las demás que se establezcan en este acuerdo.", letraNormal));
            celd107.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd107.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd107);

            PdfPCell celd108 = new PdfPCell(new Phrase("2.", letraBold));
            celd108.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd108.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd108);

            PdfPCell celd109 = new PdfPCell(new Phrase("Por razón de caso fortuito o fuerza mayor.", letraNormal));
            celd109.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd109.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd109);

            PdfPCell celd110 = new PdfPCell(new Phrase("3.", letraBold));
            celd110.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd110.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd110);

            PdfPCell celd111 = new PdfPCell(new Phrase("Por la información que solicite las autoridades competentes; ", letraNormal));
            celd111.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd111.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd111);

            PdfPCell celd112 = new PdfPCell(new Phrase("4.", letraBold));
            celd112.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd112.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd112);

            PdfPCell celd113 = new PdfPCell(new Phrase("Por ejecución de las órdenes o instrucciones del SOCIO que hayan sido procesadas basadas en datos incorrectos incompletos, errados o que de alguna "
            + "forma resulten equívocos.", letraNormal));
            celd113.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd113.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd113);

            PdfPCell celd114 = new PdfPCell(new Phrase("5.", letraBold));
            celd114.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd114.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd114);

            PdfPCell celd115 = new PdfPCell(new Phrase("Por uso indebido de la ID y/o contraseñas de personas no autorizadas.", letraNormal));
            celd115.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd115.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd115);

            PdfPCell celd116 = new PdfPCell(new Phrase("6.", letraBold));
            celd116.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd116.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd116);

            PdfPCell celd117 = new PdfPCell(new Phrase("Por pérdida o daño por mala manipulación de los servicios electrónicos.", letraNormal));
            celd117.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd117.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd117);

            PdfPCell celd118 = new PdfPCell(new Phrase("7.", letraBold));
            celd118.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd118.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd118);

            PdfPCell celd119 = new PdfPCell(new Phrase("Por daños en los sistemas de otras entidades o instituciones financieras para la realización de transferencias.", letraNormal));
            celd119.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd119.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd119);

            PdfPCell celd120 = new PdfPCell(new Phrase("8.", letraBold));
            celd120.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd120.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd120);

            PdfPCell celd121 = new PdfPCell(new Phrase("Por las demás causas estipuladas en este contrato.\n", letraNormal));
            celd121.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd121.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd121);

            PdfPCell celd121a = new PdfPCell(new Phrase("DECIMA TERCERA: ACUERDO DE LAS PARTES.-", letraBold));
            celd121a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd121a.HorizontalAlignment = Element.ALIGN_LEFT;
            celd121a.Colspan = 2;
            tsolIng.AddCell(celd121a);

            PdfPCell celd122 = new PdfPCell(new Phrase("1.", letraBold));
            celd122.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd122.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd122);

            PdfPCell celd123 = new PdfPCell(new Phrase("El SOCIO se compromete a hacer uso correcto del sistema de  web transaccional y App, para así disminuir los riesgos de interacciones ilegítima, ilegales "
            + "o fraudulentas.", letraNormal));
            celd123.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd123.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd123);

            PdfPCell celd124 = new PdfPCell(new Phrase("2.", letraBold));
            celd124.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd124.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd124);

            PdfPCell celd125 = new PdfPCell(new Phrase("El SOCIO  reconoce que CREA no tiene la obligación de investigar sobre la manipulación de contraseñas o usuarios realizados con la id o contraseña "
            + "del el /ella, tampoco sobre transacciones u operaciones realizadas.", letraNormal));
            celd125.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd125.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd125);

            PdfPCell celd126 = new PdfPCell(new Phrase("3.", letraBold));
            celd126.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd126.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd126);

            PdfPCell celd127 = new PdfPCell(new Phrase("CREA se reserva el derecho de cancelar el servicio electrónico en  caso que el SOCIO incumpla el presente acuerdo o manipule fraudulentamente los "
            + "canales electrónicos.", letraNormal));
            celd127.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd127.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd127);

            PdfPCell celd128 = new PdfPCell(new Phrase("4.", letraBold));
            celd128.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd128.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd128);

            PdfPCell celd129 = new PdfPCell(new Phrase("El SOCIO asume la responsabilidad por las transacciones autorizadas previamente a la cancelación del uso de los servicios electrónicos."
            , letraNormal));
            celd129.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd129.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd129);

            PdfPCell celd130 = new PdfPCell(new Phrase("5.", letraBold));
            celd130.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd130.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd130);

            PdfPCell celd131 = new PdfPCell(new Phrase("CREA se reserva el derecho a asistirse de los recursos legales pertinentes en caso de que el SOCIO incumpla el presente contrato o vulnere los derechos "
            + "de CREA.\n\n", letraNormal));
            celd131.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd131.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd131);

            var phrase3 = new Phrase();
            phrase3.Add(new Chunk("DECIMA CUARTA.- DEL REGISTRO DE LAS TRANSACCIONES DEL SERVICIO DE CONSULTAS Y TRANSFERENCIAS CREA.- ", letraBold));
            phrase3.Add(new Chunk("Los registros  de las transacciones y consultas serán determinados por CREA, en la medida que operen sus procesos.\n\n", letraNormal));
            PdfPCell celd2a = new PdfPCell(new Phrase(phrase3));
            celd2a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2a.Colspan = 2;
            tsolIng.AddCell(celd2a);

            var phrase4 = new Phrase();
            phrase4.Add(new Chunk("DÉCIMA QUINTA.- LAVADO DE ACTIVOS.- ", letraBold));
            phrase4.Add(new Chunk("El SOCIO declara que todas las operaciones y trasferencias enviadas y recibidas proviene de origen lícito y "
            + "de ninguna manera serán utilizadas en el cultivo, producción, fabricación, almacenamiento, transporte o tráfico ilícito de sustancias estupefacientes "
            + "psicotrópicas o delitos tipificados en la ley para reprimir el Lavado de Activos o delitos que estuvieran tipificados en el Código Orgánico Integral Penal. El "
            + "SOCIO declara que tiene pleno y claro conocimiento de la normativa vigente que regula el sigilo y las responsabilidades civiles y penales que se deriven del "
            + "Lavado de Activos.\n\n", letraNormal));
            PdfPCell celd2b = new PdfPCell(new Phrase(phrase4));
            celd2b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2b.Colspan = 2;
            tsolIng.AddCell(celd2b);

            var phrase5 = new Phrase();
            phrase5.Add(new Chunk("DECIMA SEXTA:  JURISDICCIÓN  Y COMPETENCIA: ", letraBold));
            phrase5.Add(new Chunk("En el caso de controversias sobre cualquier punto de este contrato, las partes renuncian fuero y "
            + "domicilio y se someterán expresamente a los jueces y tribunales competentes de la ciudad de Cuenca, y al trámite establecido en la ley.\n\n", letraNormal));
            PdfPCell celd2c = new PdfPCell(new Phrase(phrase5));
            celd2c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2c.Colspan = 2;
            tsolIng.AddCell(celd2c);

            var phrase6 = new Phrase();
            phrase6.Add(new Chunk("DECIMA SÉPTIMA: ACEPTACIÓN Y RATIFICACIÓN: ", letraBold));
            phrase6.Add(new Chunk("Las partes aceptan y se ratifican en el contenido del presente contrato por así convenir a sus legítimos intereses y suscriben en unidad de acto.\n\n\n\n", letraNormal));
            PdfPCell celd2d = new PdfPCell(new Phrase(phrase5));
            celd2d.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2d.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2d.Colspan = 2;
            tsolIng.AddCell(celd2d);

            Doc.Add(tsolIng);

            DataSet dtCargoOf = ((new clsInformacion(objGen)).CargarDatosSql("select us.usu_nombres|| ' ' || us.usu_apellidos as nombre, us.usu_cargo cargo, us.codigo_cargo, ac.descripcion "
                                + "from sifv_usuarios_sistema us, act_cargos ac "
                                + "where us.codigo_usuario=" + dt.Tables[0].Rows[0]["codigo_usuario"].ToString() + " and ac.codigo_cargo=us.codigo_cargo", out sError));
            string sCargoOf = "";
            string sNombreUsr = "";

            if (dtCargoOf.Tables[0].Rows.Count != 0)
            {
                sCargoOf = dtCargoOf.Tables[0].Rows[0]["descripcion"].ToString();
                sNombreUsr = dtCargoOf.Tables[0].Rows[0]["nombre"].ToString();
            }

            PdfPCell celd32a = new PdfPCell(new Phrase("\n\n\n\n____________________________________________\n\n"
            + "Nombre   :  " + dtJefeAge.Tables[0].Rows[0]["Nombre"].ToString().ToUpper() + "\n"
            + "Cargo      :  " + dtJefeAge.Tables[0].Rows[0]["cargo"].ToString() + "\n\n", letraNormal));
            celd32a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd32a.HorizontalAlignment = Element.ALIGN_LEFT;
            tfirm.AddCell(celd32a);

            PdfPCell celd33a = new PdfPCell(new Phrase("\n\n\n\n____________________________________________\n\n"
            + "  EL SOCIO\n"
            +"  C.C. " + dt.Tables[0].Rows[0]["SING_NUMERO_ID"].ToString(), letraNormal));
            celd33a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd33a.HorizontalAlignment = Element.ALIGN_LEFT;
            tfirm.AddCell(celd33a);

            //PdfPCell celd34a = new PdfPCell(new Phrase("\n\n\n_________________________________\n", letraFirmas));
            //celd34a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //celd34a.HorizontalAlignment = Element.ALIGN_LEFT;
            //tfinf8.AddCell(celd34a);

            //PdfPCell celd35a = new PdfPCell(new Phrase("\n\n\n_________________________________\n", letraFirmas));
            //celd35a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            //celd35a.HorizontalAlignment = Element.ALIGN_LEFT;
            //tfinf8.AddCell(celd35a);

            PdfPCell celd36a = new PdfPCell(new Phrase("En caso de que EL SOCIO  presente cédula con huella digital se certificará que la huella digital fue registrada en este documento en presencia del "
            + "funcionario de la Cooperativa que aperturó la cuenta.", letraNormal));
            celd36a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd36a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd36a.Colspan = 2;
            tfirm.AddCell(celd36a);

            string sFechaActual = System.DateTime.Now.ToString();

            Doc.Add(tfirm);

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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            OKMessageBox1.ShowMessage("Error: Revise los datos ingresados: Contrato de Apertura de Cuentas...." + "<br>" +
                                                  "Mensaje de Error: " + ex.Message + "<br>" +
                                                  "Número Línea: " + linea + "<br>" +
                                                  "Nombre del Archivo: " + fileName, "Exception : VERIFICA DATOS");
            return;
        }

    }

    private void ImprimirContratoIngresoJur()
    {
        try
        {
            r2d2 r = new r2d2();
            char cValor = '0';
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\ContrAperturaCtaJur_" + sIP + ".pdf";

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt, dtj;

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            iTextSharp.text.Document Doc = new iTextSharp.text.Document();

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();


            //iTextSharp.text.FontFactory.GetFont("Consolas", 9, iTextSharp.text.Font.NORMAL)
            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 13, Font.BOLD);
            Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.BOLD);
            Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letraTitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraAzul = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.NORMAL);

            Font letraBold = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 9, Font.BOLD);
            Font letraNormal = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 9, Font.NORMAL);


            PdfPTable tsolIng = new PdfPTable(2);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tsolIng.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tsolIng.TotalWidth = page.Width - 90;                 //Le damos el tamaño de la tabla
            // tsolIng.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tsolIng.HorizontalAlignment = 0;
            float[] widthstsolIng = new float[] { .003f, .10f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tsolIng.SetWidths(widthstsolIng);                            //Agregamos los anchos a nuestra tabla


            PdfPTable tfinf8 = new PdfPTable(2);
            tfinf8.WidthPercentage = 100;
            tfinf8.TotalWidth = page.Width - 100;
            tfinf8.HorizontalAlignment = 0;
            float[] widths8 = new float[] { .7f, .4f };
            tfinf8.SetWidths(widths8);
            tfinf8.SpacingAfter = 20f;

            string sDia = Convert.ToDateTime(lblFechaApertura.Text).Day.ToString();
            string sMes = Convert.ToDateTime(lblFechaApertura.Text).ToString("MMMM");
            string sAnio = Convert.ToDateTime(lblFechaApertura.Text).Year.ToString();

            ////----------------------------------------------------------------////

            sError = "";

            dt = (new clsInformacion(objGen)).p_obtiene_socios_gen(txtSocio.Text, objUse.SCodigoEmp, out sError);
            dtj = (new clsInformacion(objGen)).p_bsolingre_juridica(objUse.SCodigoEmp, txtSocio.Text, out sError);

            if (dtj.Tables[0].Rows.Count != 0)
            {
                lblPersJuridica.Text = dtj.Tables[0].Rows[0]["sing_apellido_repres1"].ToString() + " " + dtj.Tables[0].Rows[0]["sing_nombre_repres1"].ToString();
                lblCuenCedulaBene.Text = dtj.Tables[0].Rows[0]["sing_cedula_rep1"].ToString();
            }
            else
            {
                OKMessageBox1.ShowMessage("No existe los datos de Representante Persona Juridica.<br>");
            }


            DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad from sifv_sucursales WHERE codigo_sucursal =" + objUse.SCodSuc, out sError));
            string sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString();


            //DataSet dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, usu_cargo cargo "
            //                                                    + "from sifv_usuarios_sistema where codigo_sucursal = " + objUse.SCodSuc
            //                                                    + "and trim(usu_cargo)like '%Jefe de Agencia%' and estado = 'A'", out sError));

            DataSet dtJefeAge = ((new clsInformacion(objGen)).CargarDatosSql("select usu_nombres|| ' ' || usu_apellidos as nombre, (select Descripcion from act_cargos where codigo_cargo=sifv_usuarios_sistema.codigo_cargo) cargo "
                                                                + "from sifv_usuarios_sistema where codigo_sucursal = " + dt.Tables[0].Rows[0]["codigo_sucursal"].ToString()
                                                                + "and trim(codigo_cargo) in (91,8) and estado = 'A'", out sError));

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
                OKMessageBox1.ShowMessage(sError, "ERROR : DATOS JEFE DE AGENCIA");
                return;
            }


            PdfPCell celd = new PdfPCell(new Phrase("CONTRATO DE APERTURA DE CUENTA DE AHORROS\n", letravalorPat));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 2;
            tsolIng.AddCell(celd);

            if (dtj.Tables[0].Rows.Count != 0)
            {
                PdfPCell celd1 = new PdfPCell(new Phrase("En la ciudad de Cuenca, a los " + sDia + " del mes de " + sMes + " del año " + sAnio
                + ", comparecen a la celebración del presente contrato de apertura de cuenta de ahorros, por una parte, la Cooperativa de Ahorro y Crédito CREA., "
                + "en adelante “La Cooperativa o CREA” , debidamente representado por el funcionario autorizado que comparece a suscribir este documento; y, por otra parte comparece "
                + lblPersJuridica.Text + " con cédula de ciudadanía número " + lblCuenCedulaBene.Text + " en calidad de representante legal de " + txtCliente.Text
                + " con RUC número " + txtCedula.Text + " conforme se justifica con la documentación que se adjunta, quien en adelante se denominará como “El Socio” o “Titular”. Los comparecientes de forma conjunta "
                + "podrán ser denominadas como “Las partes” quienes libre y voluntariamente suscriben el presente contrato al tenor de las siguientes cláusulas:\n\n", letraNormal));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd1.Colspan = 2;
                tsolIng.AddCell(celd1);

            }
            else
            {
                PdfPCell celd1 = new PdfPCell(new Phrase("En la ciudad de Cuenca, a los " + sDia + " del mes de " + sMes + " del año " + sAnio
                + ", comparecen a la celebración del presente contrato de apertura de cuenta de ahorros, por una parte, la Cooperativa de Ahorro y Crédito CREA., "
                + "en adelante “La Cooperativa o CREA” , debidamente representado por el funcionario autorizado que comparece a suscribir este documento; y, por otra parte comparece "
                + " con cédula de ciudadanía número " + " en calidad de representante legal de " + txtCliente.Text
                + " con RUC número " + txtCedula.Text + " conforme se justifica con la documentación que se adjunta, quien en adelante se denominará como “El Socio” o “Titular”. Los comparecientes de forma conjunta "
                + "podrán ser denominadas como “Las partes” quienes libre y voluntariamente suscriben el presente contrato al tenor de las siguientes cláusulas:\n\n", letraNormal));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd1.Colspan = 2;
                tsolIng.AddCell(celd1);
            }

            var phrase0 = new Phrase();
            phrase0.Add(new Chunk("PRIMERA: APERTURA DE LA CUENTA DE AHORROS: ", letraBold));
            phrase0.Add(new Chunk("El SOCIO después de cumplir con todos los requisitos legales exigidos por la normativa vigente,  solicita a CREA la apertura de una cuenta de ahorros por lo que, "
            + "la Cooperativa después de verificar que los requisitos sean cumplidos procede aperturar la cuenta de ahorros No. " + dt.Tables[0].Rows[0]["codigo_sucursal"].ToString().PadLeft(3, cValor) + "-" + lblCodProdAhorro.Text.PadLeft(3, cValor) + "-" + lblCuentaAhorro.Text + ", en dólares americanos a nombre del “SOCIO”.\n\n", letraNormal));
            PdfPCell celd1a = new PdfPCell(new Phrase(phrase0));
            celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd1a.Colspan = 2;
            tsolIng.AddCell(celd1a);

            var phrase1 = new Phrase();
            phrase1.Add(new Chunk("SEGUNDA: OBLIGACIONES DEL TITULAR: ", letraBold));
            phrase1.Add(new Chunk("Es obligación del Socio, titular de la cuenta de ahorros cumplir con todos los términos del presente "
            + "contrato de apertura de cuenta, así como las condiciones y uso de la misma.\n\n", letraNormal));
            PdfPCell celd2 = new PdfPCell(new Phrase(phrase1));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2.Colspan = 2;
            tsolIng.AddCell(celd2);


            var phrase2 = new Phrase();
            phrase2.Add(new Chunk("TERCERA: OBLIGACIONES DE LA COOPERATIVA: ", letraBold));
            phrase2.Add(new Chunk("Son obligaciones de la Cooperativa las siguientes: ", letraNormal));
            PdfPCell celd3 = new PdfPCell(new Phrase(phrase2));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd3.Colspan = 2;
            tsolIng.AddCell(celd3);

            PdfPCell celd4 = new PdfPCell(new Phrase("a)", letraBold));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd4);

            PdfPCell celd5 = new PdfPCell(new Phrase("Disponibilidad inmediata de los valores depositados en la cuenta del SOCIO. En caso de existencia de billetes falsificados, el SOCIO debe obligatoriamente "
            + "llenar el respectivo formulario de especies falsificadas emitido por el Banco Central del Ecuador, y de sólo darles disponibilidad únicamente aquellos que sean "
            + "ratificados como legítimos.", letraNormal));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd5);

            PdfPCell celd6 = new PdfPCell(new Phrase("b)", letraBold));
            celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd6);

            PdfPCell celd7 = new PdfPCell(new Phrase("Dar atención al SOCIO por medio de sus agencias de acuerdo con los horarios que Cooperativa CREA mantiene; o por medio de sus canales electrónicos.", letraNormal));
            celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd7.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd7);

            PdfPCell celd8 = new PdfPCell(new Phrase("c)", letraBold));
            celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd8);

            PdfPCell celd9 = new PdfPCell(new Phrase("La Cooperativa se reserva el derecho de establecer montos máximos para retiros en los horarios diferidos o extendidos. De igual forma, todas las "
            + "transacciones, tanto de depósitos como de retiros, se contabilizarán y registrarán para todos los efectos con la fecha que se dispone en las Resoluciones "
            + "emitidas por la  Junta de Regulación y Política Monetaria y Financiera; y además por la Superintendencia de Economía Popular y Solidaria.", letraNormal));
            celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd9.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd9);

            PdfPCell celd10 = new PdfPCell(new Phrase("d)", letraBold));
            celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd10.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd10);

            PdfPCell celd11 = new PdfPCell(new Phrase("La tasa de interés para los depósitos de ahorro será fijada por la Administración de la Cooperativa, de acuerdo con las disposiciones de Ley y regulaciones "
            + "de la Superintendencia de Economía Popular y Solidaria. Las tasas de interés vigentes que la Cooperativa pagará a sus socios serán difundidas por medios de "
            + "sus canales electrónicos oficiales o por medio del personal que se encuentra en las agencias.\n", letraNormal));
            celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd11.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd11);

            PdfPCell celd12 = new PdfPCell(new Phrase("CUARTA: COSTOS DE SERVICIOS:", letraBold));
            celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd12.HorizontalAlignment = Element.ALIGN_LEFT;
            celd12.Colspan = 2;
            tsolIng.AddCell(celd12);

            PdfPCell celd13 = new PdfPCell(new Phrase("a)", letraBold));
            celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd13.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd13);

            PdfPCell celd14 = new PdfPCell(new Phrase("La Cooperativa determinará en función de las leyes vigentes, resoluciones de la Superintendencia de Economía Popular y Solidaria y políticas "
            + "establecidas, según el caso, el valor de los servicios, que se derivan de este contrato, los mismos que serán cancelados por EL SOCIO; por lo que el "
            + "SOCIO conoce y autoriza que la Cooperativa proceda a debitar automáticamente de su cuenta los costos que sean legales y determinados  por la ley ecuatoriana.", letraNormal));
            celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd14.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd14);

            PdfPCell celd15 = new PdfPCell(new Phrase("a)", letraBold));
            celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd15.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd15);

            PdfPCell celd16 = new PdfPCell(new Phrase("La Cooperativa determinará en función de las leyes vigentes, resoluciones de la Superintendencia de Economía Popular y Solidaria y políticas "
            + "establecidas, según el caso, el valor de los servicios, que se derivan de este contrato, los mismos que serán cancelados por EL SOCIO; por lo que el "
            + "SOCIO conoce y autoriza que la Cooperativa proceda a debitar automáticamente de su cuenta los costos que sean legales y determinados  por la ley ecuatoriana.", letraNormal));
            celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd16.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd16);

            PdfPCell celd17 = new PdfPCell(new Phrase("b)", letraBold));
            celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd17.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd17);

            PdfPCell celd18 = new PdfPCell(new Phrase("En aquellos casos en que así lo establezca la normativa vigente, el Titular podrá informarse de las modificaciones y establecimientos de nuevas tasas "
            + "de interés, de las nuevas tarifas por servicios, y en general de cualquier otro costo asociado al servicio de la cuenta de ahorros, a través de la publicación "
            + "de la Cooperativa por medio de su página web www.crea.fin.ec; medios digitales o directamente en sus agencias.", letraNormal));
            celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd18.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd18);

            PdfPCell celd19 = new PdfPCell(new Phrase("c)", letraBold));
            celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd19.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd19);

            PdfPCell celd20 = new PdfPCell(new Phrase("Las tarifas divulgadas por la Cooperativa serán de inmediata aplicación en las operaciones derivadas de peticiones concretas e individualizadas del Titular."
            , letraNormal));
            celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd20.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd20);

            PdfPCell celd21 = new PdfPCell(new Phrase("d)", letraBold));
            celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd21.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd21);

            PdfPCell celd22 = new PdfPCell(new Phrase("Todas las notificaciones y comunicaciones que la Cooperativa entregue al SOCIO en virtud y ejecución del presente contrato podrán efectuarse por "
            + "cualquier medio que sea considerado válido, incluido entre otros la información pública que consta en la página web www.crea.fin.ec, o mediante el "
            + "envío de mensajes de correo electrónico, por telefonía celular, por correo electrónico, entre otros. A estos efectos, se considerará como domicilio o "
            + "dirección de correo electrónico del SOCIO, aquellos que este haya registrado, comunicado o declarado a la Cooperativa, en tanto la Cooperativa no haya "
            + "recibido instrucciones escritas del Titular indicando nuevo domicilio o dirección de correo electrónico.\n", letraNormal));
            celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd22.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd22);

            PdfPCell celd23 = new PdfPCell(new Phrase("QUINTA: AUTORIZACIONES EXPRESAS QUE RIGEN ESTE CONTRATO:", letraBold));
            celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd23.HorizontalAlignment = Element.ALIGN_LEFT;
            celd23.Colspan = 2;
            tsolIng.AddCell(celd23);

            PdfPCell celd24 = new PdfPCell(new Phrase("a)", letraBold));
            celd24.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd24.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd24);

            PdfPCell celd25 = new PdfPCell(new Phrase("EL SOCIO autoriza a la Cooperativa CREA a debitar  de forma automática de su cuenta de ahorros la cantidad que, por concepto de cualquier tipo "
            + "de obligaciones crediticias directas o indirectas, vencidas o declaradas de plazo vencido, tenga o  llegare  a  contraer  con  la Cooperativa, intereses, "
            + "inclusive gastos, comisiones e impuestos respectivos; debiendo la Cooperativa presentar los documentos de respaldo de las cantidades debitadas y adeudadas.", letraNormal));
            celd25.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd25.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd25);

            PdfPCell celd26 = new PdfPCell(new Phrase("b)", letraBold));
            celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd26.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd26);

            PdfPCell celd27 = new PdfPCell(new Phrase("El SOCIO autoriza a la Cooperativa CREA a realizar llamadas o visitas para fines comerciales, financieros, publicitarios, cobros y todo cuanto "
            + "requiera, por lo que el SOCIO registra sus datos personales  y consiente para que la Cooperativa pueda usar los mismos.", letraNormal));
            celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd27.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd27);

            PdfPCell celd28 = new PdfPCell(new Phrase("c)", letraBold));
            celd28.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd28.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd28);

            PdfPCell celd29 = new PdfPCell(new Phrase("El SOCIO autoriza y conoce que todas las notificaciones y comunicaciones relacionadas con los servicios electrónicos, así como movimientos y "
            + "transacciones que realice utilizando dichas plataformas lo hará de forma electrónica.", letraNormal));
            celd29.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd29.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd29);

            PdfPCell celd30 = new PdfPCell(new Phrase("d)", letraBold));
            celd30.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd30.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd30);

            PdfPCell celd31 = new PdfPCell(new Phrase("Las demás que se establecen en este contrato.\n", letraNormal));
            celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd31.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd31);

            PdfPCell celd32 = new PdfPCell(new Phrase("SEXTA: USO DE APLICATIVO MOVIL Y WEB :", letraBold));
            celd32.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd32.HorizontalAlignment = Element.ALIGN_LEFT;
            celd32.Colspan = 2;
            tsolIng.AddCell(celd32);

            PdfPCell celd33 = new PdfPCell(new Phrase("a)", letraBold));
            celd33.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd33.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd33);

            PdfPCell celd34 = new PdfPCell(new Phrase("El SOCIO al momento de iniciar sus actividades financieras con la Cooperativa CREA adquiere todos los beneficios que esta presta, uno de ellos es "
            + "el beneficio del uso de la aplicación móvil  y web transaccional,  por lo que, el SOCIO conoce y acepta que es única y exclusiva responsabilidad del "
            + "titular de la cuenta mantener las seguridades adecuadas para el uso y manipulación de la misma.", letraNormal));
            celd34.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd34.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd34);

            PdfPCell celd35 = new PdfPCell(new Phrase("b)", letraBold));
            celd35.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd35.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd35);

            PdfPCell celd36 = new PdfPCell(new Phrase("El SOCIO declara que todos los actos realizados desde la Web transaccional o App móvil será de su absoluta responsabilidad "
            + "debiendo custodiar sus contraseñas y accesos.", letraNormal));
            celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd36.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd36);

            PdfPCell celd37 = new PdfPCell(new Phrase("c)", letraBold));
            celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd37.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd37);

            PdfPCell celd38 = new PdfPCell(new Phrase("El SOCIO declara que tanto el número de celular, así como el correo electrónico registrado son los que utiliza y por lo tanto, toda orden que sea "
            + "aceptada por estos medios se entenderá que los realizó el SOCIO directamente.", letraNormal));
            celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd38.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd38);

            PdfPCell celd39 = new PdfPCell(new Phrase("d)", letraBold));
            celd39.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd39.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd39);

            PdfPCell celd40 = new PdfPCell(new Phrase("En caso de que el SOCIO mantenga una cuenta conjunta y descargue los aplicativos móviles o web, conoce y declara que toda transacción o acción "
            + "realizada será  responsabilidad de la persona quien descargue el aplicativo; por lo tanto,  EL SOCIO será el único responsable de administrar o bloquear "
            + "los ingresos electrónicos; en virtud de eso  libera a la Cooperativa CREA de cualquier responsabilidad legal.", letraNormal));
            celd40.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd40.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd40);

            PdfPCell celd41 = new PdfPCell(new Phrase("e)", letraBold));
            celd41.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd41.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd41);

            PdfPCell celd42 = new PdfPCell(new Phrase("Al utilizar  los servicios electrónicos, el SOCIO  conoce que las interacciones por internet nunca serán totalmente privadas ni seguras, y que el nivel de "
            + "seguridad de su dispositivo es de su responsabilidad. Aunque la Cooperativa CREA interponga todas las medidas de seguridad necesarias para proteger "
            + "el contenido de las transacciones o comunicaciones, CREA no se hace responsable por cualquier virus o daño informático o tecnológico que se pudiera "
            + "presentar en el transcurso de la manipulación de los servicios electrónicos.", letraNormal));
            celd42.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd42.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd42);

            PdfPCell celd43 = new PdfPCell(new Phrase("f)", letraBold));
            celd43.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd43.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd43);

            PdfPCell celd44 = new PdfPCell(new Phrase("CREA no se responsabiliza por la compatibilidad del equipo que use el SOCIO para ingresar a los servicios electrónicos, ni por los gastos asociados "
            + "con la instalación, el uso y el mantenimiento del equipo o las líneas telefónicas, así como tampoco se responsabiliza sobre el proveedor de internet ni la "
            + "disponibilidad del mismo.", letraNormal));
            celd44.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd44.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd44);

            PdfPCell celd45 = new PdfPCell(new Phrase("g)", letraBold));
            celd45.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd45.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd45);

            PdfPCell celd46 = new PdfPCell(new Phrase("CREA no será responsable directa ni indirectamente por la información, las instrucciones, configuraciones y registros incorrectos que el SOCIO "
            + "entregue.", letraNormal));
            celd46.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd46.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd46);

            PdfPCell celd47 = new PdfPCell(new Phrase("h)", letraBold));
            celd47.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd47.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd47);

            PdfPCell celd48 = new PdfPCell(new Phrase("El SOCIO acepta y comprende que la Cooperativa  CREA depende de la información que el SOCIO de a conocer, por lo que autoriza a tomar acción a "
            + "partir de toda instrucción que provenga del usuario y contraseña registrado.", letraNormal));
            celd48.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd48.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd48);

            PdfPCell celd49 = new PdfPCell(new Phrase("i)", letraBold));
            celd49.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd49.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd49);

            PdfPCell celd50 = new PdfPCell(new Phrase("Es obligación del SOCIO tener el equipo tecnológico necesario para poder acceder por medio del internet a los servicios electrónicos que brinda CREA.", letraNormal));
            celd50.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd50.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd50);

            PdfPCell celd51 = new PdfPCell(new Phrase("j)", letraBold));
            celd51.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd51.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd51);

            PdfPCell celd52 = new PdfPCell(new Phrase("El SOCIO debe cumplir las instrucciones y recomendaciones en cuanto a la forma de manipular los servicios electrónicos y las seguridades del mismo.", letraNormal));
            celd52.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd52.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd52);

            PdfPCell celd53 = new PdfPCell(new Phrase("k)", letraBold));
            celd53.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd53.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd53);

            PdfPCell celd54 = new PdfPCell(new Phrase("El SOCIO debe custodiar y mantener en absoluta reserva el usuario, contraseña, clave y /o código de seguridad o Token, que permitan el acceso y uso "
            + "de los servicios electrónicos; siendo de exclusiva responsabilidad del SOCIO los efectos que puedan ocasionar el acceso a su usuario, contraseña, clave "
            + "y o código de seguridad por parte de terceros.", letraNormal));
            celd54.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd54.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd54);

            PdfPCell celd55 = new PdfPCell(new Phrase("l)", letraBold));
            celd55.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd55.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd55);

            PdfPCell celd56 = new PdfPCell(new Phrase("El SOCIO debe  informar a CREA tan pronto tenga conocimiento que los medios de seguridad proporcionados fueron o pudieran estar comprometidos, "
            + "extraviados, sustraídos o vulnerados. De la misma manera, en caso de pérdida o hurto de la contraseña EL SOCIO tiene la obligación de informar a la "
            + "brevedad posible a CREA de forma escrita o por medio de un mensaje por los canales electrónicos  que su ID y o contraseña ha sido usada indebidamente, "
            + "hurtada o vulnerada. En el momento en que CREA confirme el recibo de dicha comunicación suspenderá, sin responsabilidad de ningún tipo, cualquier "
            + "instrucción o transacción que haya recibido con el usuario del ID y contraseñas reportados.", letraNormal));
            celd56.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd56.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd56);

            PdfPCell celd57 = new PdfPCell(new Phrase("m)", letraBold));
            celd57.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd57.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd57);

            PdfPCell celd58 = new PdfPCell(new Phrase("En caso de que el SOCIO necesite asesoría relacionada con los servicios electrónicos deberá comunicarse al call center, 072881707 para que le "
            + "transfieran con un técnico inmediatamente; caso contrario podrá acercarse a cualquiera de las agencias que mantiene CREA para superar cualquier "
            + "consulta o inconveniente.", letraNormal));
            celd58.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd58.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd58);

            PdfPCell celd59 = new PdfPCell(new Phrase("n)", letraBold));
            celd59.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd59.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd59);

            PdfPCell celd60 = new PdfPCell(new Phrase("Para información adicional sobre CREA el SOCIO puede acercarse a cualquiera de sus agencias o interactuar por medio "
            + "de la página web: www.crea.fin.ec.\n", letraNormal));
            celd60.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd60.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd60);

            PdfPCell celd61 = new PdfPCell(new Phrase("SÉPTIMA: ACEPTACIÓN Y CONDICIONES:", letraBold));
            celd61.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd61.HorizontalAlignment = Element.ALIGN_LEFT;
            celd61.Colspan = 2;
            tsolIng.AddCell(celd61);

            PdfPCell celd62 = new PdfPCell(new Phrase("•", letraBold));
            celd62.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd62.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd62);

            PdfPCell celd63 = new PdfPCell(new Phrase("En caso de cambios de correo electrónico, número de teléfono celular o algún otro dato de contacto, el SOCIO acepta que tiene la obligación de "
            + "notificar a CREA inmediatamente. En caso de que no actualice sus datos o registre cambios,  el SOCIO entiende y acepta que las comunicaciones y "
            + "notificaciones enviadas por CREA serán consideradas como enviadas directamente al SOCIO.", letraNormal));
            celd63.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd63.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd63);

            PdfPCell celd64 = new PdfPCell(new Phrase("•", letraBold));
            celd64.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd64.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd64);

            PdfPCell celd65 = new PdfPCell(new Phrase("El SOCIO declara que la información proporcionada en la solicitud de apertura de cuenta de ahorros es correcta y verdadera; y, autoriza al Cooperativa "
            + "para que la compruebe y verifique en cualquier momento.", letraNormal));
            celd65.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd65.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd65);

            PdfPCell celd66 = new PdfPCell(new Phrase("•", letraBold));
            celd66.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd66.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd66);

            PdfPCell celd67 = new PdfPCell(new Phrase("EL SOCIO autoriza a la Cooperativa a proceder con el cierre de la(s) cuenta (s) en caso de que su información sea falsa, por lo que,  conoce que la "
            + "Cooperativa podrá iniciar las acciones legales pertinentes y esta última no tendrá  responsabilidad que se derive de la información proporcionada.", letraNormal));
            celd67.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd67.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd67);

            PdfPCell celd68 = new PdfPCell(new Phrase("•", letraBold));
            celd68.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd68.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd68);

            PdfPCell celd69 = new PdfPCell(new Phrase("EL SOCIO autoriza a la Cooperativa para que efectúe  todas las indagaciones que  deba  realizar para comprobar el origen de  los fondos que  mantenga "
            + "el SOCIO en  depósito o  como inversión, así; como también el destino dado a los financiamientos obtenidos de la Cooperativa; además autoriza a las "
            + "autoridades de la Cooperativa a realizar el análisis y verificación que consideren pertinentes e informar de manera inmediata y documentada al UAFE, "
            + "Superintendencia de Economía Popular y Solidaria o a cualquier autoridad competente en casos de investigación o cuando se detectare sobre las "
            + "transacciones financieras, depósitos, captaciones, etc., que efectúe, movimientos inusuales o sospechosos; el SOCIO renuncia a ejecutar acción o "
            + "pretensión tanto en el ámbito civil, penal o de cualquier índole por estos hechos.", letraNormal));
            celd69.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd69.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd69);

            PdfPCell celd70 = new PdfPCell(new Phrase("•", letraBold));
            celd70.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd70.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd70);

            PdfPCell celd71 = new PdfPCell(new Phrase("EL SOCIO autoriza a CREA o al funcionario (s) que la Cooperativa designe para que se proceda a comprobar la información proporcionada y para "
            + "que consulte las veces que sean necesarias en los Buros de Créditos y/o Central de Riesgo, a fin de conocer acerca de su desempeño como deudor y/o "
            + "autoridades de la Cooperativa a realizar el análisis y verificación que consideren pertinentes e informar de manera inmediata y documentada al UAFE, "
            + "garante, la capacidad de pago o para valorar el riesgo futuro.", letraNormal));
            celd71.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd71.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd71);

            PdfPCell celd72 = new PdfPCell(new Phrase("•", letraBold));
            celd72.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd72.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd72);

            PdfPCell celd73 = new PdfPCell(new Phrase("El SOCIO conoce que la Cooperativa mantiene un valor de cupo para realizar transacciones en las plataformas digitales, sin embargo, en caso de "
            + "necesitar ampliar el cupo transaccional EL SOCIO se compromete a  realizar  una solicitud en cualquiera de las agencias de CREA.\n", letraNormal));
            celd73.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd73.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd73);

            PdfPCell celd74 = new PdfPCell(new Phrase("OCTAVA: RESPONSABILIDADES DEL SOCIO:", letraBold));
            celd74.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd74.HorizontalAlignment = Element.ALIGN_LEFT;
            celd74.Colspan = 2;
            tsolIng.AddCell(celd74);

            PdfPCell celd75 = new PdfPCell(new Phrase("1.", letraBold));
            celd75.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd75.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd75);

            PdfPCell celd76 = new PdfPCell(new Phrase("Usar los servicios electrónicos para lo que están diseñados siguiendo los parámetros e instrucciones establecidos.", letraNormal));
            celd76.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd76.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd76);

            PdfPCell celd77 = new PdfPCell(new Phrase("2.", letraBold));
            celd77.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd77.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd77);

            PdfPCell celd78 = new PdfPCell(new Phrase("Poner en conocimiento de CREA la dirección de correo electrónico y el número de teléfono celular, que declara y acepta serán los únicos medios "
            + "autorizados  para recibir notificaciones, cambios de contraseña, códigos token y todas las demás alertas que se desprendan de la utilización de los "
            + "servicios electrónicos.  En caso de cambiar el correo electrónico o el número de teléfono celular que ha sido proporcionado a CREA, el SOCIO es "
            + "responsable de acercarse a las agencias de CREA para notificar los cambios.", letraNormal));
            celd78.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd78.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd78);

            PdfPCell celd79 = new PdfPCell(new Phrase("3.", letraBold));
            celd79.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd79.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd79);

            PdfPCell celd80 = new PdfPCell(new Phrase("CREA no se responsabiliza de las acciones ejecutadas en los servicios electrónicos o físicos por los menores de edad sin la autorización de los padres, "
            + "representantes, tutores legales o quien ejerza la patria potestad o custodia del menor , pues el SOCIO acepta que es su responsabilidad velar por los "
            + "intereses de los menores de edad.", letraNormal));
            celd80.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd80.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd80);

            PdfPCell celd81 = new PdfPCell(new Phrase("4.", letraBold));
            celd81.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd81.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd81);

            PdfPCell celd82 = new PdfPCell(new Phrase("El SOCIO es el único responsable de entregar la información correcta a CREA entendiendo de que en caso de ser falsa la información, CREA esta en "
            + "su pleno derecho de anular la cuenta.", letraNormal));
            celd82.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd82.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd82);

            PdfPCell celd83 = new PdfPCell(new Phrase("5.", letraBold));
            celd83.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd83.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd83);

            PdfPCell celd84 = new PdfPCell(new Phrase("El SOCIO es el único responsable del manejo de la cuenta de Ahorro aperturada sin embargo, autoriza a CREA para que ejecute todas las acciones de "
            + "diligencia debida que sean necesarias para validar la misma.\n", letraNormal));
            celd84.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd84.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd84);

            PdfPCell celd85 = new PdfPCell(new Phrase("NOVENA: DERECHOS DE CREA", letraBold));
            celd85.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd85.HorizontalAlignment = Element.ALIGN_LEFT;
            celd85.Colspan = 2;
            tsolIng.AddCell(celd85);

            PdfPCell celd86 = new PdfPCell(new Phrase("1.", letraBold));
            celd86.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd86.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd86);

            PdfPCell celd87 = new PdfPCell(new Phrase("Determinar a su criterio qué transacciones no deben ser autorizadas.", letraNormal));
            celd87.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd87.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd87);

            PdfPCell celd88 = new PdfPCell(new Phrase("2.", letraBold));
            celd88.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd88.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd88);

            PdfPCell celd89 = new PdfPCell(new Phrase("Limitar los montos o número de transacciones que el SOCIO pueda realizar por día.\n", letraNormal));
            celd89.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd89.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd89);

            PdfPCell celd90 = new PdfPCell(new Phrase("DÉCIMA: OBLIGACIONES DE CREA", letraBold));
            celd90.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd90.HorizontalAlignment = Element.ALIGN_LEFT;
            celd90.Colspan = 2;
            tsolIng.AddCell(celd90);

            PdfPCell celd91 = new PdfPCell(new Phrase("1.", letraBold));
            celd91.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd91.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd91);

            PdfPCell celd92 = new PdfPCell(new Phrase("Dentro del término pactado, tiene la obligación de ejecutar y confirmar la ejecución de aquellas instrucciones que el SOCIO efectúe con el cumplimiento "
            + "de los requerimientos establecidos en el sistema, salvo que por razones de seguridad y causas ajenas de CREA no puedan realizarse.", letraNormal));
            celd92.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd92.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd92);

            PdfPCell celd93 = new PdfPCell(new Phrase("2.", letraBold));
            celd93.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd93.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd93);

            PdfPCell celd94 = new PdfPCell(new Phrase("CREA mantendrá en estricta confidencialidad la información relacionada con el SOCIO, las operaciones que éste realice y el listado de las direcciones "
            + "de correo electrónico y números de celular que han registrado, tomando todas las medidas necesarias para evitar que terceras personas accedan a "
            + "cualquier información del socio. Sin embargo, por este medio, el SOCIO autoriza a CREA para que solicite y obtenga cualquier información que sea "
            + "necesaria para la Entidad Financiera.", letraNormal));
            celd94.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd94.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd94);

            PdfPCell celd95 = new PdfPCell(new Phrase("3.", letraBold));
            celd95.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd95.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd95);

            PdfPCell celd96 = new PdfPCell(new Phrase("CREA expondrá la información confidencial del SOCIO cuando sea por: a)petición de la autoridad judicial competente, b)para completar las "
            + "transferencias,  c)si el SOCIO autoriza a  un tercero o d) cuando la Cooperativa requiera a fin de iniciar trámites judiciales y para gestiones de cobranza.", letraNormal));
            celd96.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd96.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd96);

            PdfPCell celd97 = new PdfPCell(new Phrase("4.", letraBold));
            celd97.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd97.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd97);

            PdfPCell celd98 = new PdfPCell(new Phrase("Mantendrá todas las medidas de seguridad que sean necesarias para reducir los riesgos de la "
            + "manipulación de los servicios electrónicos.\n", letraNormal));
            celd98.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd98.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd98);

            PdfPCell celd99 = new PdfPCell(new Phrase("DÉCIMA PRIMERA: DE LAS TRANSFERENCIAS.-", letraBold));
            celd99.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd99.HorizontalAlignment = Element.ALIGN_LEFT;
            celd99.Colspan = 2;
            tsolIng.AddCell(celd99);

            PdfPCell celd100 = new PdfPCell(new Phrase("1.", letraBold));
            celd100.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd100.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd100);

            PdfPCell celd101 = new PdfPCell(new Phrase("Se entiende como fondos disponibles aquellos que no están sujetos a retención. ", letraNormal));
            celd101.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd101.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd101);

            PdfPCell celd102 = new PdfPCell(new Phrase("2.", letraBold));
            celd102.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd102.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd102);

            PdfPCell celd103 = new PdfPCell(new Phrase("EL SOCIO es responsable de cualquier pérdida, error o daño de información transacciones y otras pérdidas causados por fallos en su computadora, "
            + "dispositivo móvil o su respectivo proveedor de internet, a su vez, afirma que  CREA no es responsable por daños ocasionados a su equipo, su información "
            + "o sus programas, causados por virus, troyanos, malware, hackers u otros daños que puedan introducirse en su equipo en el transcurso de la interacción "
            + "por internet.", letraNormal));
            celd103.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd103.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd103);

            PdfPCell celd104 = new PdfPCell(new Phrase("3.", letraBold));
            celd104.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd104.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd104);

            PdfPCell celd105 = new PdfPCell(new Phrase("Las transferencias realizadas con el ID. y contraseña registrados por el SOCIO serán consideradas válidas y realizadas por él /ella. En caso de que hayan "
            + "sido vulneradas y dichas acciones no hayan sido realizadas por el SOCIO deberá cambiar la contraseña inmediatamente  y en caso de requerir ayuda "
            + "con el bloqueo de los servicios electrónicos deberá comunicarse con CREA por medio de sus canales de comunicación.\n", letraNormal));
            celd105.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd105.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd105);

            PdfPCell celd105a = new PdfPCell(new Phrase("DÉCIMA SEGUNDA: CREA NO SERA RESPONSABLE.-", letraBold));
            celd105a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd105a.HorizontalAlignment = Element.ALIGN_LEFT;
            celd105a.Colspan = 2;
            tsolIng.AddCell(celd105a);

            PdfPCell celd106 = new PdfPCell(new Phrase("1.", letraBold));
            celd106.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd106.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd106);

            PdfPCell celd107 = new PdfPCell(new Phrase("Por daños o perjuicios que sufra el SOCIO, si éstos son el resultado de interrupciones de los servicios financieros, de electricidad, mala manipulación, "
            + "uso indebido y las demás que se establezcan en este acuerdo.", letraNormal));
            celd107.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd107.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd107);

            PdfPCell celd108 = new PdfPCell(new Phrase("2.", letraBold));
            celd108.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd108.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd108);

            PdfPCell celd109 = new PdfPCell(new Phrase("Por razón de caso fortuito o fuerza mayor.", letraNormal));
            celd109.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd109.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd109);

            PdfPCell celd110 = new PdfPCell(new Phrase("3.", letraBold));
            celd110.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd110.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd110);

            PdfPCell celd111 = new PdfPCell(new Phrase("Por la información que solicite las autoridades competentes; ", letraNormal));
            celd111.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd111.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd111);

            PdfPCell celd112 = new PdfPCell(new Phrase("4.", letraBold));
            celd112.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd112.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd112);

            PdfPCell celd113 = new PdfPCell(new Phrase("Por ejecución de las órdenes o instrucciones del SOCIO que hayan sido procesadas basadas en datos incorrectos incompletos, errados o que de alguna "
            + "forma resulten equívocos.", letraNormal));
            celd113.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd113.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd113);

            PdfPCell celd114 = new PdfPCell(new Phrase("5.", letraBold));
            celd114.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd114.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd114);

            PdfPCell celd115 = new PdfPCell(new Phrase("Por uso indebido de la ID y/o contraseñas de personas no autorizadas.", letraNormal));
            celd115.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd115.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd115);

            PdfPCell celd116 = new PdfPCell(new Phrase("6.", letraBold));
            celd116.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd116.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd116);

            PdfPCell celd117 = new PdfPCell(new Phrase("Por pérdida o daño por mala manipulación de los servicios electrónicos.", letraNormal));
            celd117.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd117.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd117);

            PdfPCell celd118 = new PdfPCell(new Phrase("7.", letraBold));
            celd118.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd118.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd118);

            PdfPCell celd119 = new PdfPCell(new Phrase("Por daños en los sistemas de otras entidades o instituciones financieras para la realización de transferencias.", letraNormal));
            celd119.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd119.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd119);

            PdfPCell celd120 = new PdfPCell(new Phrase("8.", letraBold));
            celd120.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd120.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd120);

            PdfPCell celd121 = new PdfPCell(new Phrase("Por las demás causas estipuladas en este contrato.\n", letraNormal));
            celd121.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd121.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd121);

            PdfPCell celd121a = new PdfPCell(new Phrase("DECIMA TERCERA: ACUERDO DE LAS PARTES.-", letraBold));
            celd121a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd121a.HorizontalAlignment = Element.ALIGN_LEFT;
            celd121a.Colspan = 2;
            tsolIng.AddCell(celd121a);

            PdfPCell celd122 = new PdfPCell(new Phrase("1.", letraBold));
            celd122.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd122.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd122);

            PdfPCell celd123 = new PdfPCell(new Phrase("El SOCIO se compromete a hacer uso correcto del sistema de  web transaccional y App, para así disminuir los riesgos de interacciones ilegítima, ilegales "
            + "o fraudulentas.", letraNormal));
            celd123.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd123.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd123);

            PdfPCell celd124 = new PdfPCell(new Phrase("2.", letraBold));
            celd124.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd124.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd124);

            PdfPCell celd125 = new PdfPCell(new Phrase("El SOCIO  reconoce que CREA no tiene la obligación de investigar sobre la manipulación de contraseñas o usuarios realizados con la id o contraseña "
            + "del el /ella, tampoco sobre transacciones u operaciones realizadas.", letraNormal));
            celd125.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd125.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd125);

            PdfPCell celd126 = new PdfPCell(new Phrase("3.", letraBold));
            celd126.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd126.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd126);

            PdfPCell celd127 = new PdfPCell(new Phrase("CREA se reserva el derecho de cancelar el servicio electrónico en  caso que el SOCIO incumpla el presente acuerdo o manipule fraudulentamente los "
            + "canales electrónicos.", letraNormal));
            celd127.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd127.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd127);

            PdfPCell celd128 = new PdfPCell(new Phrase("4.", letraBold));
            celd128.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd128.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd128);

            PdfPCell celd129 = new PdfPCell(new Phrase("El SOCIO asume la responsabilidad por las transacciones autorizadas previamente a la cancelación del uso de los servicios electrónicos."
            , letraNormal));
            celd129.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd129.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd129);

            PdfPCell celd130 = new PdfPCell(new Phrase("5.", letraBold));
            celd130.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd130.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd130);

            PdfPCell celd131 = new PdfPCell(new Phrase("CREA se reserva el derecho a asistirse de los recursos legales pertinentes en caso de que el SOCIO incumpla el presente contrato o vulnere los derechos "
            + "de CREA.\n\n", letraNormal));
            celd131.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd131.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tsolIng.AddCell(celd131);

            var phrase3 = new Phrase();
            phrase3.Add(new Chunk("DECIMA CUARTA.- DEL REGISTRO DE LAS TRANSACCIONES DEL SERVICIO DE CONSULTAS Y TRANSFERENCIAS CREA.- ", letraBold));
            phrase3.Add(new Chunk("Los registros  de las transacciones y consultas serán determinados por CREA, en la medida que operen sus procesos.\n\n", letraNormal));
            PdfPCell celd2a = new PdfPCell(new Phrase(phrase3));
            celd2a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2a.Colspan = 2;
            tsolIng.AddCell(celd2a);

            var phrase4 = new Phrase();
            phrase4.Add(new Chunk("DÉCIMA QUINTA.- LAVADO DE ACTIVOS.- ", letraBold));
            phrase4.Add(new Chunk("El SOCIO declara que todas las operaciones y trasferencias enviadas y recibidas proviene de origen lícito y "
            + "de ninguna manera serán utilizadas en el cultivo, producción, fabricación, almacenamiento, transporte o tráfico ilícito de sustancias estupefacientes "
            + "psicotrópicas o delitos tipificados en la ley para reprimir el Lavado de Activos o delitos que estuvieran tipificados en el Código Orgánico Integral Penal. El "
            + "SOCIO declara que tiene pleno y claro conocimiento de la normativa vigente que regula el sigilo y las responsabilidades civiles y penales que se deriven del "
            + "Lavado de Activos.\n\n", letraNormal));
            PdfPCell celd2b = new PdfPCell(new Phrase(phrase4));
            celd2b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2b.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2b.Colspan = 2;
            tsolIng.AddCell(celd2b);

            var phrase5 = new Phrase();
            phrase5.Add(new Chunk("DECIMA SEXTA:  JURISDICCIÓN  Y COMPETENCIA: ", letraBold));
            phrase5.Add(new Chunk("En el caso de controversias sobre cualquier punto de este contrato, las partes renuncian fuero y "
            + "domicilio y se someterán expresamente a los jueces y tribunales competentes de la ciudad de Cuenca, y al trámite establecido en la ley.\n\n", letraNormal));
            PdfPCell celd2c = new PdfPCell(new Phrase(phrase5));
            celd2c.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2c.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2c.Colspan = 2;
            tsolIng.AddCell(celd2c);

            var phrase6 = new Phrase();
            phrase6.Add(new Chunk("DECIMA SÉPTIMA: ACEPTACIÓN Y RATIFICACIÓN: ", letraBold));
            phrase6.Add(new Chunk("Las partes aceptan y se ratifican en el contenido del presente contrato por así convenir a sus legítimos intereses y suscriben en unidad de acto.\n\n\n\n", letraNormal));
            PdfPCell celd2d = new PdfPCell(new Phrase(phrase5));
            celd2d.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2d.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd2d.Colspan = 2;
            tsolIng.AddCell(celd2d);

            Doc.Add(tsolIng);

            PdfPCell celd32a = new PdfPCell(new Phrase("COOPERATIVA DE AHORRO Y CREDITO CREA\n"
            + dtJefeAge.Tables[0].Rows[0]["Nombre"].ToString().ToUpper() + "\n"
            + "JEFE(A) DE AGENCIA " + objUse.SNomAge.ToUpper(), letravalor));
            celd32a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd32a.HorizontalAlignment = Element.ALIGN_LEFT;
            tfinf8.AddCell(celd32a);

            PdfPCell celd33a = new PdfPCell(new Phrase("EL SOCIO\n"
            + "C.C. " + lblCuenCedulaBene.Text, letravalor));
            celd33a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd33a.HorizontalAlignment = Element.ALIGN_LEFT;
            tfinf8.AddCell(celd33a);

            PdfPCell celd34a = new PdfPCell(new Phrase("\n\n\n_________________________________\n", letraFirmas));
            celd34a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd34a.HorizontalAlignment = Element.ALIGN_LEFT;
            tfinf8.AddCell(celd34a);

            PdfPCell celd35a = new PdfPCell(new Phrase("\n\n\n_________________________________\n", letraFirmas));
            celd35a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd35a.HorizontalAlignment = Element.ALIGN_LEFT;
            tfinf8.AddCell(celd35a);

            PdfPCell celd36a = new PdfPCell(new Phrase("\n\nEn caso de que EL SOCIO  presente cédula con huella digital se certificará que la huella digital fue registrada en este documento en presencia del "
            + "funcionario de la Cooperativa que aperturó la cuenta.", letraNormal));
            celd36a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd36a.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celd36a.Colspan = 2;
            tfinf8.AddCell(celd36a);

            string sFechaActual = System.DateTime.Now.ToString();

            Doc.Add(tfinf8);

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
            OKMessageBox1.ShowMessage("Error: Revise los datos ingresados. " + ex.Message, "Atención");
        }

    }
    protected void ddlTipoCuenta_TextChanged(object sender, EventArgs e)
    {
        if (ddlTipoCuenta.SelectedValue == "ME")
        {
            btnCargaMenoresEdad.Visible = true;
            ModalPopupExtender3.Show();

        }
        else
            btnCargaMenoresEdad.Visible = false;
        ModalPopupExtender3.Show();
    }

    protected void btnCargaMenoresEdad_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet dt = (new clsAsignacionCuentas((objGeneral)Session["servidor"])).DatosSocioMenoresEdad(txtSocio.Text, "1", out sError);
            if (sError.Length == 0)
            {
                if (dt.Tables[0].Rows.Count != 0)
                {
                    grdMenorEdad.DataSource = dt.Tables[0];
                    grdMenorEdad.DataBind();
                    ModalPopupExtender8.Show();
                }
                else
                {
                    lblMensaje.Text = "No existen menores de edad ingresados para este socio...";
                    ModalPopupExtender3.Show();
                }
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

    protected void txtCedulaMenor_TextChanged(object sender, EventArgs e)
    {

    }

    protected void grdMenorEdad_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                string sCedMenorEdad = ((Label)grdMenorEdad.Rows[rowNum].FindControl("lblCiMenor")).Text;
                txtSinonimoCuenta.Text = ((Label)grdMenorEdad.Rows[rowNum].FindControl("lblNombreMenor")).Text;
                txtCedulaBeneficiario.Text = ((Label)grdMenorEdad.Rows[rowNum].FindControl("lblCiMenor")).Text;
                txtNombreBeneficiario.Text = ((Label)grdMenorEdad.Rows[rowNum].FindControl("lblNombreMenor")).Text;
                lblCodMenorEdad.Text = ((Label)grdMenorEdad.Rows[rowNum].FindControl("lblCodMenorEdad")).Text;
                ModalPopupExtender3.Show();
            }
            catch (Exception ex)
            { }
        }
    }


    protected void chkSelecImp_CheckedChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < grdCuentas.Rows.Count; i++)
        {

            if (((CheckBox)grdCuentas.Rows[i].FindControl("chkSelecImp")).Checked)
            {
                lblCodProdAhorro.Text = ((TextBox)grdCuentas.Rows[i].FindControl("txtCodProducto")).Text;
                lblCuentaAhorro.Text = ((TextBox)grdCuentas.Rows[i].FindControl("txtNumCuenta")).Text;
            }
        }
    }

    protected void ddlTipoUsuario_SelectedIndexChanged(object sender, EventArgs e)
    {
        divUsuarioClave.Visible = false;
        divEstado.Visible = false;

        if (lnkBtnGenerarClave.Text == "Generar")
        {
            txtUsuarioWeb.Text = "";
            txtClaveWeb.Text = "";
        }

        if (ddlTipoUsuario.SelectedValue != "N")
        {
            divUsuarioClave.Visible = true;
            divEstado.Visible = true;
        }

        ModalPopupExtender5.Show();
    }

    #region USUARIOS WEB
    protected void lnkBtnGenerarClave_Click(object sender, EventArgs e)
    {
        string sUsuarioWeb, sClaveWeb;

        try
        {
           
            DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).sGeneraClaveUsuario(txtSocio.Text, out sUsuarioWeb, out sClaveWeb, out sError);
            if (sError.Length == 0)
            {
                if (lnkBtnGenerarClave.Text == "Generar")
                    txtUsuarioWeb.Text = txtApellidoPatCtaAPP.Text.Substring(0, 1) + txtApellidoMatCtaAPP.Text + sUsuarioWeb;

                if (lblAuxTipoUsuario.Text == "N")
                    txtUsuarioWeb.Text = txtApellidoPatCtaAPP.Text.Substring(0, 1) + txtApellidoMatCtaAPP.Text + sUsuarioWeb;

                txtClaveWeb.Text = sClaveWeb;

            }
            else
            {
                lblMensajeErrorCtaAPP.Text = "ERROR : GENERAR CLAVE " + sError;
            }

            ModalPopupExtender5.Show();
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

            lblMensajeErrorCtaAPP.Text = "Ha ocurrido un error al momento de generar los datos del usuario." + "<br>" +
                                        "Mensaje de Error: " + ex.Message + "<br>" +
                                        "Número Línea: " + linea;
        }
    }
    #endregion
}