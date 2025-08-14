using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using Neodynamic.SDK.Web;
using System.Text;
using System.IO;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "E1_REPORTES";

    protected void Page_Load(object sender, EventArgs e)
    {
        preparaImpresionNeo();

        //SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        //SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {

            txtFecDe.Text = System.DateTime.Now.ToShortDateString();
            txtFecHasta.Text = System.DateTime.Now.ToShortDateString();

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];



            DataSet dt = (new clsAccesos((objGeneral)Session["servidor"])).CargarDatosSucursal(objUse.SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                cmbSucursal.DataTextField = "descripcion";
                cmbSucursal.DataValueField = "codigo_sucursal";
                cmbSucursal.DataSource = dt.Tables[0];
                cmbSucursal.DataBind();
                cmbSucursal_SelectedIndexChanged(null, null);

                cmbSucursal1.DataTextField = "descripcion";
                cmbSucursal1.DataValueField = "codigo_sucursal";
                cmbSucursal1.DataSource = dt.Tables[0];
                cmbSucursal1.DataBind();
                cmbSucursal1_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SUCURSALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SUCURSALES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //DataSet d = ((new clsInformacion(objGen)).CargarDatosSql("select * from sifv_agencias", out sError));

            //cmbAgencia.DataTextField = "DESCRIPCION";
            //cmbAgencia.DataValueField = "CODIGO_AGENCIA";
            //cmbAgencia.DataSource = d.Tables[0];
            //cmbAgencia.DataBind();
            //cmbAgencia_SelectedIndexChanged(null, null);

            //cmbAgencia1.DataTextField = "DESCRIPCION";
            //cmbAgencia1.DataValueField = "CODIGO_AGENCIA";
            //cmbAgencia1.DataSource = d.Tables[0];
            //cmbAgencia1.DataBind();
            //cmbAgencia1_SelectedIndexChanged(null, null);

            DataSet d = ((new clsInformacion(objGen)).CargarDatosSql("select CODIGO_USUARIO, (USU_NOMBRES||' '||USU_APELLIDOS) nombres  from CA_USUARIOS_SISTEMA", out sError));
            if (sError.Length == 0)
            {
                cmbUsuarios.DataTextField = "nombres";
                cmbUsuarios.DataValueField = "CODIGO_USUARIO";
                cmbUsuarios.DataSource = d.Tables[0];
                cmbUsuarios.DataBind();
                cmbUsuarios_SelectedIndexChanged(null, null);

                cmbUsuarios1.DataTextField = "nombres";
                cmbUsuarios1.DataValueField = "CODIGO_USUARIO";
                cmbUsuarios1.DataSource = d.Tables[0];
                cmbUsuarios1.DataBind();
                cmbUsuarios1_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : USUARIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : USUARIOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            d = ((new clsInformacion(objGen)).CargarDatosSql("select * from conf_monedas", out sError));
            if (sError.Length == 0)
            {
                cmbMoneda.DataTextField = "DESCRIPCION_MONEDA";
                cmbMoneda.DataValueField = "CODIGO_MONEDA";
                cmbMoneda.DataSource = d.Tables[0];
                cmbMoneda.DataBind();
                cmbMoneda_SelectedIndexChanged(null, null);

                cmbMoneda1.DataTextField = "DESCRIPCION_MONEDA";
                cmbMoneda1.DataValueField = "CODIGO_MONEDA";
                cmbMoneda1.DataSource = d.Tables[0];
                cmbMoneda1.DataBind();

                cmbMoneda1_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : MONEDA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : MONEDA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            //d = ((new clsInformacion(objGen)).CargarDatosSql("select * from CONF_PRODUCTOS", out sError));



            //d = ((new clsInformacion(objGen)).CargarDatosSql("select * from SOCIOS_TIPOS_SOCIOS", out sError));
            d = ((new clsInformacion(objGen)).CargarDatosSql("select codigo_relacion as codigo_tipo_cli, descripcion from VIMACOOP.sifv_tipos_relacion_institucion", out sError));
            if (sError.Length == 0)
            {
                cmbTipoCli.DataTextField = "DESCRIPCION";
                cmbTipoCli.DataValueField = "CODIGO_TIPO_CLI";
                cmbTipoCli.DataSource = d.Tables[0];
                cmbTipoCli.DataBind();
                cmbTipoCli_SelectedIndexChanged(null, null);

                cmbTipoCli1.DataTextField = "DESCRIPCION";
                cmbTipoCli1.DataValueField = "CODIGO_TIPO_CLI";
                cmbTipoCli1.DataSource = d.Tables[0];
                cmbTipoCli1.DataBind();
                cmbTipoCli1_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : TIPO CLIENTE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : TIPO CLIENTE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            //d = ((new clsInformacion(objGen)).CargarDatosSql("select * from CONF_TRANSACCIONES_TN", out sError));

            ////cmbTransa.DataTextField = "DESCRIPCION";
            ////cmbTransa.DataValueField = "CODIGO_TRANSACCION";
            ////cmbTransa.DataSource = d.Tables[0];
            ////cmbTransa.DataBind();
            ////cmbTransa_SelectedIndexChanged(null, null);

            //cmbTransa1.DataTextField = "DESCRIPCION";
            //cmbTransa1.DataValueField = "CODIGO_TRANSACCION";
            //cmbTransa1.DataSource = d.Tables[0];
            //cmbTransa1.DataBind();
            //cmbTransa1_SelectedIndexChanged(null, null);

            otraTransa();

            //d = ((new clsInformacion(objGen)).CargarDatosSql("select * from CONF_CODIGO_CONCEPTOS_TRAN_TN", out sError));

            //cmbConcepto.DataTextField = "DESCRIPCION";
            //cmbConcepto.DataValueField = "CODIGO_TRANSACCION";
            //cmbConcepto.DataSource = d.Tables[0];
            //cmbConcepto.DataBind();
            //cmbConcepto_SelectedIndexChanged(null, null);

            //cmbConcepto1.DataTextField = "DESCRIPCION";
            //cmbConcepto1.DataValueField = "CODIGO_TRANSACCION";
            //cmbConcepto1.DataSource = d.Tables[0];
            //cmbConcepto1.DataBind();
            //cmbConcepto1_SelectedIndexChanged(null, null);

            //d = ((new clsInformacion(objGen)).CargarDatosSql("select * from SOCIOS_TIPO_CLIENTE", out sError));
            d = ((new clsInformacion(objGen)).CargarDatosSql("select codigo_relacion as CODIGO_CLASE_PERSONA, descripcion from VIMACOOP.sifv_tipos_relacion_institucion", out sError));
            if (sError.Length == 0)
            {
                cmbClaseP.DataTextField = "DESCRIPCION";
                cmbClaseP.DataValueField = "CODIGO_CLASE_PERSONA";
                cmbClaseP.DataSource = d.Tables[0];
                cmbClaseP.DataBind();
                cmbClaseP_SelectedIndexChanged(null, null);

                cmbClaseP1.DataTextField = "DESCRIPCION";
                cmbClaseP1.DataValueField = "CODIGO_CLASE_PERSONA";
                cmbClaseP1.DataSource = d.Tables[0];
                cmbClaseP1.DataBind();
                cmbClaseP1_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CLASE CLIENTE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CLASE CLIENTE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            d = (new clsReportes((objGeneral)Session["servidor"])).p_datos_iniciales(objUse.SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                txtSocD1.Text = d.Tables[0].Rows[0][0].ToString();
                txtSocD1_TextChanged(null, null);
                txtSocH1.Text = d.Tables[0].Rows[0][1].ToString();
                txtSocH1_TextChanged(null, null);

                txtClaseP.Text = d.Tables[0].Rows[0][2].ToString();
                txtClaseP_TextChanged(null, null);
                txtClaseP1.Text = d.Tables[0].Rows[0][3].ToString();
                txtClaseP1_TextChanged(null, null);

                txtSucursal.Text = d.Tables[0].Rows[0][4].ToString();
                txtSucursal_TextChanged(null, null);
                txtSucursal1.Text = d.Tables[0].Rows[0][5].ToString();
                txtSucursal1_TextChanged(null, null);

                txtUsuarios.Text = d.Tables[0].Rows[0][6].ToString();
                txtUsuarios_TextChanged(null, null);
                txtUsuarios1.Text = d.Tables[0].Rows[0][7].ToString();
                txtUsuarios1_TextChanged(null, null);

                txtMoneda.Text = d.Tables[0].Rows[0][8].ToString();
                txtMoneda_TextChanged(null, null);
                txtMoneda1.Text = d.Tables[0].Rows[0][9].ToString();
                txtMoneda1_TextChanged(null, null);

                txtTipoCli.Text = d.Tables[0].Rows[0][10].ToString();
                txtTipoCli_TextChanged(null, null);
                txtTipoCli1.Text = d.Tables[0].Rows[0][11].ToString();
                txtTipoCli1_TextChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS INICIALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS INICIALES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            //txtMoneda.Text = "1";
            //txtMoneda_TextChanged(null, null);
            //txtMoneda1.Text = "1";
            //txtMoneda1_TextChanged(null, null);

            //txtClaseP.Text = "1";
            //txtClaseP_TextChanged(null, null);
            //txtClaseP1.Text = "1";
            //txtClaseP1_TextChanged(null, null);


            //d = ((new clsInformacion(objGen)).CargarDatosSql("select min(codigo_socio) from socios", out sError));
            //txtSocD1.Text = d.Tables[0].Rows[0][0].ToString();
            //txtSocD1_TextChanged(null, null);

            //d = ((new clsInformacion(objGen)).CargarDatosSql("select max(codigo_socio) from socios", out sError));
            //txtSocH1.Text = d.Tables[0].Rows[0][0].ToString();
            //txtSocH1_TextChanged(null, null);

            //d = ((new clsInformacion(objGen)).CargarDatosSql("select min(codigo_socio) from socios", out sError));
            //txtSocD1.Text = d.Tables[0].Rows[0][0].ToString();
            //txtSocD1_TextChanged(null, null);

            //d = ((new clsInformacion(objGen)).CargarDatosSql("select max(codigo_socio) from socios", out sError));
            //txtSocH1.Text = d.Tables[0].Rows[0][0].ToString();
            //txtSocH1_TextChanged(null, null);




            //txtSocD1.Text = "102994";
            //txtSocH1.Text = "111144";
        }
    }

    string sError;


    private string recuperaSocio(string cod)
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            //DataSet d = ((new clsInformacion(objGen)).CargarDatosSql("select CODIGO_SOCIO, MCLI_APELLIDO_MAT, MCLI_APELLIDO_PAT, MCLI_NOMBRES from socios WHERE CODIGO_SOCIO=" + cod, out sError));
            DataSet d = ((new clsInformacion(objGen)).CargarDatosSql("SELECT p.codigo_persona as codigo_socio, " +
                                                                     "pn.apellido_materno as mcli_apellido_mat, " +
                                                                     "pn.apellido_paterno as mcli_apellido_pat, " +
                                                                     "pn.nombres          as mcli_nombres " +
                                                                     "FROM VIMACOOP.pers_personas p " +
                                                                     "     inner join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona " +
                                                                     "WHERE p.codigo_persona = " + cod, out sError));


            return d.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString().Trim() + " " + d.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString().Trim() + " " + d.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString().Trim();
        }
        catch
        {
            return "No encontrado.";
        }
    }

    private void selProduc()
    {
        if (txtProducto.Text.Trim().Equals(txtProducto1.Text.Trim()))
        {
            txtTransa.Enabled = true;
            txtTransa1.Enabled = true;

            cmbTransa.Enabled = true;
            cmbTransa1.Enabled = true;
            //
            txtConcepto.Enabled = true;
            txtConcepto1.Enabled = true;

            cmbConcepto.Enabled = true;
            cmbConcepto1.Enabled = true;

        }
        else
        {
            txtTransa.Enabled = false;
            txtTransa1.Enabled = false;

            cmbTransa.Enabled = false;
            cmbTransa1.Enabled = false;
            //
            txtConcepto.Enabled = false;
            txtConcepto1.Enabled = false;

            cmbConcepto.Enabled = false;
            cmbConcepto1.Enabled = false;
        }

    }

    private void selTransa()
    {
        if (txtTransa.Text.Trim().Equals(txtTransa1.Text.Trim()))
        {
            if (txtTransa.Enabled)
            {
                txtConcepto.Enabled = true;
                txtConcepto1.Enabled = true;

                cmbConcepto.Enabled = true;
                cmbConcepto1.Enabled = true;
            }
        }
        else
        {
            txtConcepto.Enabled = false;
            txtConcepto1.Enabled = false;

            cmbConcepto.Enabled = false;
            cmbConcepto1.Enabled = false;
        }

    }

    private void selMoneda()
    {
        if (rdTranNorm.Checked)
        {
            if (txtMoneda.Text.Trim().Equals(txtMoneda1.Text.Trim()))
            {
                txtProducto.Enabled = true;
                txtProducto1.Enabled = true;

                cmbProducto.Enabled = true;
                cmbProducto1.Enabled = true;
            }
            else
            {
                txtProducto.Enabled = false;
                txtProducto1.Enabled = false;

                cmbProducto.Enabled = false;
                cmbProducto1.Enabled = false;
            }
        }
    }

    protected void rdTranNorm_CheckedChanged(object sender, EventArgs e)
    {
        muestraNo();
    }
    protected void rdOtrTran_CheckedChanged(object sender, EventArgs e)
    {
        muestraNo();
    }

    public void muestraNo()
    {
        if (rdTranNorm.Checked)
        {
            txtSocD1.Enabled = true;
            txtSocH1.Enabled = true;

            txtSocD2.Enabled = true;
            txtSocH2.Enabled = true;

            txtClaseP.Enabled = true;
            txtClaseP1.Enabled = true;

            txtTipoCli.Enabled = true;
            txtTipoCli1.Enabled = true;

            txtProducto.Enabled = true;
            txtProducto1.Enabled = true;

            txtConcepto.Enabled = true;
            txtConcepto1.Enabled = true;

            cmbClaseP.Enabled = true;
            cmbClaseP1.Enabled = true;
            cmbTipoCli.Enabled = true;
            cmbTipoCli1.Enabled = true;
            cmbProducto.Enabled = true;
            cmbProducto1.Enabled = true;
            cmbConcepto.Enabled = true;
            cmbConcepto1.Enabled = true;

            //
            otraTransa();
            otroConcep();
            otraTransa1();
            otroConcep1();
        }
        else
        {
            txtSocD1.Enabled = false;
            txtSocH1.Enabled = false;

            txtSocD2.Enabled = false;
            txtSocH2.Enabled = false;

            txtClaseP.Enabled = false;
            txtClaseP1.Enabled = false;

            txtTipoCli.Enabled = false;
            txtTipoCli1.Enabled = false;

            txtProducto.Enabled = false;
            txtProducto1.Enabled = false;

            txtConcepto.Enabled = false;
            txtConcepto1.Enabled = false;

            cmbClaseP.Enabled = false;
            cmbClaseP1.Enabled = false;
            cmbTipoCli.Enabled = false;
            cmbTipoCli1.Enabled = false;
            cmbProducto.Enabled = false;
            cmbProducto1.Enabled = false;
            cmbConcepto.Enabled = false;
            cmbConcepto1.Enabled = false;

            //
            ot_otraTransa();
            ot_otroConcep();
            ot_otraTransa1();
            ot_otroConcep1();


        }
    }

    protected void lnkSocio0_Click(object sender, EventArgs e)
    {
        lnkSocio0_ModalPopupExtender.Show();
    }

    protected void lnkSocio2_Click(object sender, EventArgs e)
    {
        lnkSocio2_ModalPopupExtender.Show();
    }


    #region Combos Encadenados

    private void otroProducto()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            DataSet d = (new clsReportes((objGeneral)Session["servidor"])).p_productos(txtTipoCli.Text.Trim(), txtMoneda.Text.Trim(), objUse.SCodigoEmp, out sError);

            cmbProducto.DataTextField = "DESCRIPCION";
            cmbProducto.DataValueField = "CODIGO_PRODUCTO";
            cmbProducto.DataSource = d.Tables[0];
            cmbProducto.DataBind();
            cmbProducto_SelectedIndexChanged(null, null);
        }
        catch { }
    }

    private void otroProducto1()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            DataSet d = (new clsReportes((objGeneral)Session["servidor"])).p_productos(txtTipoCli1.Text.Trim(), txtMoneda1.Text.Trim(), objUse.SCodigoEmp, out sError);

            cmbProducto1.DataTextField = "DESCRIPCION";
            cmbProducto1.DataValueField = "CODIGO_PRODUCTO";
            cmbProducto1.DataSource = d.Tables[0];
            cmbProducto1.DataBind();
            cmbProducto1_SelectedIndexChanged(null, null);
        }
        catch { }
    }

    private void otraTransa()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            DataSet d = (new clsReportes((objGeneral)Session["servidor"])).p_trnsacciones_tn(txtProducto.Text, txtMoneda.Text, txtTipoCli.Text, objUse.SCodigoEmp, out sError);

            cmbTransa.DataTextField = "DESCRIPCION";
            cmbTransa.DataValueField = "CODIGO_TRANSACCION";
            cmbTransa.DataSource = d.Tables[0];
            cmbTransa.DataBind();
            cmbTransa_SelectedIndexChanged(null, null);
        }
        catch { }
    }

    private void otraTransa1()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            DataSet d = (new clsReportes((objGeneral)Session["servidor"])).p_trnsacciones_tn(txtProducto1.Text, txtMoneda1.Text, txtTipoCli1.Text, objUse.SCodigoEmp, out sError);

            cmbTransa1.DataTextField = "DESCRIPCION";
            cmbTransa1.DataValueField = "CODIGO_TRANSACCION";
            cmbTransa1.DataSource = d.Tables[0];
            cmbTransa1.DataBind();
            cmbTransa1_SelectedIndexChanged(null, null);
        }
        catch { }
    }

    private void otroConcep()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            DataSet d = (new clsReportes((objGeneral)Session["servidor"])).p_conceptos_tran_tn(txtProducto.Text, txtTransa.Text, txtMoneda.Text, txtTipoCli.Text, objUse.SCodigoEmp, out sError);

            cmbConcepto.DataTextField = "DESCRIPCION";
            cmbConcepto.DataValueField = "CODIGO_CONCEPTO";
            cmbConcepto.DataSource = d.Tables[0];
            cmbConcepto.DataBind();
            cmbConcepto_SelectedIndexChanged(null, null);
        }
        catch { }
    }

    private void otroConcep1()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            DataSet d = (new clsReportes((objGeneral)Session["servidor"])).p_conceptos_tran_tn(txtProducto1.Text, txtTransa1.Text, txtMoneda1.Text, txtTipoCli1.Text, objUse.SCodigoEmp, out sError);

            cmbConcepto1.DataTextField = "DESCRIPCION";
            cmbConcepto1.DataValueField = "CODIGO_CONCEPTO";
            cmbConcepto1.DataSource = d.Tables[0];
            cmbConcepto1.DataBind();
            cmbConcepto1_SelectedIndexChanged(null, null);
        }
        catch { }
    }

    //
    private void ot_otraTransa()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            DataSet d = (new clsReportes((objGeneral)Session["servidor"])).p_trnsacciones_ot(txtMoneda.Text, objUse.SCodigoEmp, out sError);

            cmbTransa.DataTextField = "DESCRIPCION";
            cmbTransa.DataValueField = "CODIGO_OT_TRANSACCION";
            cmbTransa.DataSource = d.Tables[0];
            cmbTransa.DataBind();
            cmbTransa_SelectedIndexChanged(null, null);
        }
        catch { }
    }

    private void ot_otraTransa1()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            DataSet d = (new clsReportes((objGeneral)Session["servidor"])).p_trnsacciones_ot(txtMoneda1.Text, objUse.SCodigoEmp, out sError);

            cmbTransa1.DataTextField = "DESCRIPCION";
            cmbTransa1.DataValueField = "CODIGO_OT_TRANSACCION";
            cmbTransa1.DataSource = d.Tables[0];
            cmbTransa1.DataBind();
            cmbTransa1_SelectedIndexChanged(null, null);
        }
        catch { }
    }

    //

    private void ot_otroConcep()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            DataSet d = (new clsReportes((objGeneral)Session["servidor"])).p_conceptos_tran_ot(txtTransa.Text, txtMoneda.Text, objUse.SCodigoEmp, out sError);

            cmbConcepto.DataTextField = "DESCRIPCION";
            cmbConcepto.DataValueField = "CODIGO_CONCEPTO_OT";
            cmbConcepto.DataSource = d.Tables[0];
            cmbConcepto.DataBind();
            cmbConcepto_SelectedIndexChanged(null, null);
        }
        catch { }
    }

    private void ot_otroConcep1()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            DataSet d = (new clsReportes((objGeneral)Session["servidor"])).p_conceptos_tran_ot(txtTransa1.Text, txtMoneda1.Text, objUse.SCodigoEmp, out sError);

            cmbConcepto1.DataTextField = "DESCRIPCION";
            cmbConcepto1.DataValueField = "CODIGO_CONCEPTO_OT";
            cmbConcepto1.DataSource = d.Tables[0];
            cmbConcepto1.DataBind();
            cmbConcepto1_SelectedIndexChanged(null, null);
        }
        catch { }
    }

    #endregion


    #region Eventos seleccion

    string aux = "";

    protected void txtSocD1_TextChanged(object sender, EventArgs e)
    {
        txtSocD2.Text = recuperaSocio(txtSocD1.Text);
    }
    protected void txtSocH1_TextChanged(object sender, EventArgs e)
    {
        txtSocH2.Text = recuperaSocio(txtSocH1.Text);
    }


    protected void cmbSucursal_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtSucursal.Text = cmbSucursal.SelectedValue.ToString();
    }

    protected void txtSucursal_TextChanged(object sender, EventArgs e)
    {
        aux = cmbSucursal.SelectedValue;
        try
        {
            cmbSucursal.SelectedValue = txtSucursal.Text;
        }
        catch
        {
            txtSucursal.Text = aux;
        }
    }
    protected void cmbSucursal1_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtSucursal1.Text = cmbSucursal1.SelectedValue.ToString();
    }
    protected void txtSucursal1_TextChanged(object sender, EventArgs e)
    {
        aux = cmbSucursal1.SelectedValue;
        try
        {
            cmbSucursal1.SelectedValue = txtSucursal1.Text;
        }
        catch
        {
            txtSucursal1.Text = aux;
        }
    }

    //protected void cmbAgencia_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    txtAgencia.Text = cmbAgencia.SelectedValue.ToString();
    //}
    //protected void txtAgencia_TextChanged(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        cmbAgencia.SelectedValue = txtAgencia.Text;
    //    }
    //    catch { }
    //}


    //protected void cmbAgencia1_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    txtAgencia1.Text = cmbAgencia1.SelectedValue.ToString();
    //}
    //protected void txtAgencia1_TextChanged(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        cmbAgencia1.SelectedValue = txtAgencia1.Text;
    //    }
    //    catch { }
    //}



    protected void cmbUsuarios_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtUsuarios.Text = cmbUsuarios.SelectedValue.ToString();
    }

    protected void txtUsuarios_TextChanged(object sender, EventArgs e)
    {
        aux = cmbUsuarios.SelectedValue;
        try
        {
            cmbUsuarios.SelectedValue = txtUsuarios.Text;
        }
        catch
        {
            txtUsuarios.Text = aux;
        }
    }
    protected void cmbUsuarios1_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtUsuarios1.Text = cmbUsuarios1.SelectedValue.ToString();
    }
    protected void txtUsuarios1_TextChanged(object sender, EventArgs e)
    {
        aux = cmbUsuarios1.SelectedValue;
        try
        {
            cmbUsuarios1.SelectedValue = txtUsuarios1.Text;
        }
        catch
        {
            txtUsuarios1.Text = aux;
        }
    }

    protected void txtMoneda_TextChanged(object sender, EventArgs e)
    {
        aux = cmbMoneda.SelectedValue;
        try
        {
            cmbMoneda.SelectedValue = txtMoneda.Text;
            otroProducto();
            selMoneda();
            if (rdOtrTran.Checked)
            {
                ot_otraTransa();
                ot_otroConcep();
            }
            else
            {
                otraTransa();
                otroConcep();
            }

        }
        catch
        {
            txtMoneda.Text = aux;
        }
    }
    protected void cmbMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtMoneda.Text = cmbMoneda.SelectedValue.ToString();
        otroProducto();
        selMoneda();
        if (rdOtrTran.Checked)
        {
            ot_otraTransa();
            ot_otroConcep();
        }
        else
        {
            otraTransa();
            otroConcep();
        }
    }

    protected void txtMoneda1_TextChanged(object sender, EventArgs e)
    {
        aux = cmbMoneda1.SelectedValue;
        try
        {
            cmbMoneda1.SelectedValue = txtMoneda1.Text;
            otroProducto1();
            selMoneda();
            if (rdOtrTran.Checked)
            {
                ot_otraTransa1();
                ot_otroConcep1();
            }
            else
            {
                otraTransa1();
                otroConcep1();
            }
        }
        catch
        {
            txtMoneda1.Text = aux;
        }
    }
    protected void cmbMoneda1_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtMoneda1.Text = cmbMoneda1.SelectedValue.ToString();
        otroProducto1();
        selMoneda();
        if (rdOtrTran.Checked)
        {
            ot_otraTransa1();
            ot_otroConcep1();
        }
        else
        {
            otraTransa1();
            otroConcep1();
        }
    }

    protected void txtProducto_TextChanged(object sender, EventArgs e)
    {
        aux = cmbProducto.SelectedValue;
        try
        {
            cmbProducto.SelectedValue = txtProducto.Text;
            selProduc();
            otraTransa();
            otroConcep();
        }
        catch
        {
            txtProducto.Text = aux;
        }
    }
    protected void cmbProducto_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtProducto.Text = cmbProducto.SelectedValue.ToString();
        selProduc();
        otraTransa();
        otroConcep();
    }


    protected void txtProducto1_TextChanged(object sender, EventArgs e)
    {
        aux = cmbProducto1.SelectedValue;
        try
        {
            cmbProducto1.SelectedValue = txtProducto1.Text;
            selProduc();
            otraTransa1();
            otroConcep1();
        }
        catch
        {
            txtProducto1.Text = aux;
        }
    }
    protected void cmbProducto1_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtProducto1.Text = cmbProducto1.SelectedValue.ToString();
        selProduc();
        otraTransa1();
        otroConcep1();
    }

    protected void txtTipoCli_TextChanged(object sender, EventArgs e)
    {
        aux = cmbTipoCli.SelectedValue;
        try
        {
            cmbTipoCli.SelectedValue = txtTipoCli.Text;
            otroProducto();
            otraTransa();
            otroConcep();
        }
        catch
        {
            txtTipoCli.Text = aux;
        }
    }
    protected void cmbTipoCli_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoCli.Text = cmbTipoCli.SelectedValue.ToString();
        otroProducto();
        otraTransa();
        otroConcep();
    }
    protected void txtTipoCli1_TextChanged(object sender, EventArgs e)
    {
        aux = cmbTipoCli1.SelectedValue;
        try
        {
            cmbTipoCli1.SelectedValue = txtTipoCli1.Text;
            otroProducto1();
            otraTransa1();
            otroConcep1();
        }
        catch
        {
            txtTipoCli1.Text = aux;
        }
    }
    protected void cmbTipoCli1_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoCli1.Text = cmbTipoCli1.SelectedValue.ToString();
        otroProducto1();
        otraTransa1();
        otroConcep1();
    }


    protected void txtTransa_TextChanged(object sender, EventArgs e)
    {
        aux = cmbTransa.SelectedValue;
        try
        {
            cmbTransa.SelectedValue = txtTransa.Text;
            selTransa();
            if (rdOtrTran.Checked)
            {
                ot_otroConcep();
            }
            else
            {
                otroConcep();
            }
        }
        catch
        {
            txtTransa.Text = aux;
        }
    }
    protected void cmbTransa_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTransa.Text = cmbTransa.SelectedValue.ToString();
        selTransa();
        if (rdOtrTran.Checked)
        {
            ot_otroConcep();
        }
        else
        {
            otroConcep();
        }
    }
    protected void txtTransa1_TextChanged(object sender, EventArgs e)
    {
        aux = cmbTransa1.SelectedValue;
        try
        {
            cmbTransa1.SelectedValue = txtTransa1.Text;
            selTransa();
            if (rdOtrTran.Checked)
            {
                ot_otroConcep1();
            }
            else
            {
                otroConcep1();
            }
        }
        catch
        {
            txtTransa1.Text = aux;
        }
    }
    protected void cmbTransa1_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTransa1.Text = cmbTransa1.SelectedValue.ToString();
        selTransa();
        if (rdOtrTran.Checked)
        {
            ot_otroConcep1();
        }
        else
        {
            otroConcep1();
        }
    }


    protected void txtConcepto_TextChanged(object sender, EventArgs e)
    {
        aux = cmbConcepto.SelectedValue;
        try
        {
            cmbConcepto.SelectedValue = txtConcepto.Text;

        }
        catch
        {
            txtConcepto.Text = aux;
        }
    }
    protected void cmbConcepto_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtConcepto.Text = cmbConcepto.SelectedValue.ToString();
    }


    protected void txtConcepto1_TextChanged(object sender, EventArgs e)
    {
        aux = cmbConcepto1.SelectedValue;
        try
        {
            cmbConcepto1.SelectedValue = txtConcepto1.Text;
        }
        catch
        {
            txtConcepto1.Text = aux;
        }
    }
    protected void cmbConcepto1_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtConcepto1.Text = cmbConcepto1.SelectedValue.ToString();
    }

    protected void txtClaseP_TextChanged(object sender, EventArgs e)
    {
        aux = cmbClaseP.SelectedValue;
        try
        {
            cmbClaseP.SelectedValue = txtClaseP.Text;
        }
        catch
        {
            txtClaseP.Text = aux;
        }
    }
    protected void cmbClaseP_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtClaseP.Text = cmbClaseP.SelectedValue.ToString();
    }
    protected void txtClaseP1_TextChanged(object sender, EventArgs e)
    {
        aux = cmbClaseP1.SelectedValue;
        try
        {
            cmbClaseP1.SelectedValue = txtClaseP1.Text;
        }
        catch
        {
            txtClaseP1.Text = aux;
        }
    }
    protected void cmbClaseP1_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtClaseP1.Text = cmbClaseP1.SelectedValue.ToString();
    }

    #endregion


    #region Impresion

    ///IMPRESIÓN
    ///

    private void preparaImpresionNeo()
    {

        if (WebClientPrint.ProcessPrintJob(Request))
        {
            r2d2 r = new r2d2();
            //agregarTexto();

            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);

            //full path of the txt file to be printed



            string sIP = Request.UserHostAddress;
            //string txtFilePath = @"c:\tmpo\rtrn_" + sIP + ".txt";
            string txtFilePath = r.pathTemp + @"temp\rtrn_" + sIP + ".txt";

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
        r2d2 r = new r2d2();

        string sIP = Request.UserHostAddress;
        string fic = r.pathTemp + @"temp\rtrn_" + sIP + ".txt";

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
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);
        }
        else
        {
            try
            {
                Response.ContentType = "text/plain";
                //fic = "temp/" + "rtrn_" + sIP + ".txt";
                //Response.Redirect(fic);
                FileInfo file = new FileInfo(fic); // full file path on disk
                Response.ClearContent(); // neded to clear previous (if any) written content
                Response.AddHeader("Content-Disposition",
                    "attachment; filename=" + file.Name);
                Response.AddHeader("Content-Length", file.Length.ToString());

                Response.TransmitFile(file.FullName);
                Response.End();

            }
            catch { }
        }
    }

    private string chr(int n)
    {
        char character = (char)n;
        string text = character.ToString();
        return text;
    }



    protected void Button11_Click(object sender, EventArgs e)
    {//reporte..
        imprimelo();
    }

    private void imprimelo()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            int pagn = 1;

            if (!chkTotales.Checked)
            {
                if (rdTranNorm.Checked)
                {
                    DataSet dt = (new clsReportes(objGen)).p_reporte_transacciones(txtSocD1.Text, txtSocH1.Text, txtClaseP.Text, txtClaseP1.Text,
                     txtUsuarios.Text, txtUsuarios1.Text, txtMoneda.Text, txtMoneda1.Text, txtSucursal.Text, txtSucursal1.Text,
                    "1", "1", txtTipoCli.Text, txtTipoCli1.Text, txtProducto.Text, txtProducto1.Text,
                     txtTransa.Text, txtTransa1.Text, txtConcepto.Text, txtConcepto1.Text, txtFecDe.Text, txtFecHasta.Text,
                    out sError);

                    if (dt.Tables[0].Rows.Count == 0)
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + "No se han encontrado datos." + "');", true);
                    }
                    else
                    {
                        //ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + "Registro(s) Encontrado(s): " + dt.Tables[0].Rows.Count + "');", true);

                        string s;
                        List<string> L = new List<string>();

                        clsTexto t = new clsTexto();

                        for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                        {
                            if (i == 0 || i % 55 == 0)//55
                            {
                                if (i != 0)
                                {
                                    s = "";
                                    L.Add(s);

                                    s = @"" + chr(27) + @"" + chr(64);
                                    L.Add(s);
                                    s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
                                    L.Add(s);
                                }

                                s = @"" + chr(27) + @"" + "c0" + @"" + chr(4);
                                L.Add(s);
                                s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);
                                L.Add(s);

                                s = ("           " + objUse.SNomEmp);
                                L.Add(s);

                                s = ("           LISTADO DE TRANSACCIONES");
                                L.Add(s);

                                s = ("         Socios: " + txtSocD1.Text + " / " + txtSocH1.Text);
                                L.Add(s);

                                s = "     Codigo Transacc. : " + txtTransa.Text + " / " + txtTransa1.Text + "   Cod.Agenc.: " + "1" + " / " + "1" + "   Cod.Moned.: " + txtMoneda.Text + " / " + txtMoneda1.Text;
                                L.Add(s);

                                s = "     Cod.Usu. : " + txtUsuarios.Text + " / " + txtUsuarios1.Text + "  Rango de Fechas : " + txtFecDe.Text + " - " + txtFecHasta.Text;
                                L.Add(s);

                                s = "Fecha de Impresion : " + System.DateTime.Now.ToLongDateString() + "  Pag : " + pagn.ToString();
                                L.Add(s);
                                pagn++;

                                s = "========================================================================================================================================================";
                                L.Add(s);

                                s = t.igualaDer("C.Mvto.", 8) + t.igualaDer("#Cta.", 10) +
                                    t.igualaDer("Socio(a)", 31) + t.igualaDer("#Cbte.", 8) +
                                    t.igualaDer("C.Trx.", 7) + t.igualaDer("Conc.", 7) +
                                    t.igualaDer("Fecha  -  Hora", 20) + t.igualaDer("Tp.Tran", 10) +
                                    t.igualaDer("ID", 7) + t.igualaDer("Efectivo", 10) +
                                    t.igualaDer("Cheques", 10) + t.igualaDer("Total", 10) +
                                    t.igualaDer("Oficina", 10) + t.igualaDer("Usuar.", 6);
                                //s = " C.Mvto.   # Cta. Socio(a)                       #Cbte. C.Trx. Conc. Fecha   -  Hora   Tp Tran  ID   Efectivo     Cheques       Total Oficina  Usuar. ";
                                L.Add(s);

                                s = "========================================================================================================================================================";
                                L.Add(s);
                            }

                            s = t.igualaDer(dt.Tables[0].Rows[i][0].ToString(), 8) + t.igualaDer(dt.Tables[0].Rows[i][1].ToString(), 10) +
                                t.igualaDer(dt.Tables[0].Rows[i][2].ToString(), 31) + t.igualaDer(dt.Tables[0].Rows[i][3].ToString(), 8) +
                                t.igualaDer(dt.Tables[0].Rows[i][4].ToString(), 7) + t.igualaDer(dt.Tables[0].Rows[i][5].ToString(), 7) +
                                t.igualaDer(dt.Tables[0].Rows[i][6].ToString(), 20) + t.igualaDer(dt.Tables[0].Rows[i][7].ToString(), 10) +
                                t.igualaDer(dt.Tables[0].Rows[i][8].ToString(), 7) + t.igualaDer(dt.Tables[0].Rows[i]["MOVI_TOTAL_EFEC"].ToString(), 10) +
                                t.igualaDer(dt.Tables[0].Rows[i]["MOVI_TOTAL_CHEQ"].ToString(), 10) + t.igualaDer(dt.Tables[0].Rows[i]["MOVI_TOTAL_TRANSA"].ToString(), 10) +
                                t.igualaDer(dt.Tables[0].Rows[i][9].ToString(), 10) + t.igualaDer(dt.Tables[0].Rows[i][13].ToString(), 6);

                            L.Add(s);
                        }

                        s = "";
                        L.Add(s);

                        s = @"" + chr(27) + @"" + chr(64);
                        L.Add(s);
                        s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
                        L.Add(s);

                        //agregarTexto(L, chkImpD.Checked);
                        agregarTexto(L, true);
                    }//fin
                }
                else
                {
                    DataSet dt = (new clsReportes(objGen)).p_reporte_ot_transacciones(txtUsuarios.Text, txtUsuarios1.Text, txtMoneda.Text, txtMoneda1.Text, txtSucursal.Text,
                     txtSucursal1.Text, "1", "1", txtTransa.Text, txtTransa1.Text, txtConcepto.Text,
                     txtConcepto1.Text, txtFecDe.Text, txtFecHasta.Text, out sError);

                    if (dt.Tables[0].Rows.Count == 0)
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + "No se han encontrado datos. " + sError + "');", true);
                    }
                    else
                    {

                        //ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + "Registro(s) Encontrado(s): " + dt.Tables[0].Rows.Count + "');", true);

                        string s;
                        List<string> L = new List<string>();

                        clsTexto t = new clsTexto();


                        for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                        {
                            if (i == 0 || i % 55 == 0)
                            {
                                if (i != 0)
                                {
                                    s = "";
                                    L.Add(s);

                                    s = @"" + chr(27) + @"" + chr(64);
                                    L.Add(s);
                                    s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
                                    L.Add(s);
                                }

                                s = @"" + chr(27) + @"" + "c0" + @"" + chr(4);
                                L.Add(s);
                                s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);
                                L.Add(s);

                                s = ("           " + objUse.SNomEmp);
                                L.Add(s);

                                s = ("           LISTADO DE TRANSACCIONES ADICIONALES");
                                L.Add(s);

                                s = "     Codigo Transacc. : " + txtTransa.Text + " / " + txtTransa1.Text + "   Cod.Agenc.: " + "1" + " / " + "1" + "   Cod.Moned.: " + txtMoneda.Text + " / " + txtMoneda1.Text;
                                L.Add(s);

                                s = "     Cod.Usu. : " + txtUsuarios.Text + " / " + txtUsuarios1.Text + "  Rango de Fechas : " + txtFecDe.Text + " - " + txtFecHasta.Text;
                                L.Add(s);

                                s = "Fecha de Impresion : " + System.DateTime.Now.ToLongDateString() + "  Pag : " + pagn;
                                L.Add(s);

                                s = "=======================================================================================================================================================";
                                L.Add(s);

                                s = t.igualaDer("#Comprob.", 10) + t.igualaDer("Trx.Conce.", 30) +
                                    t.igualaDer("Fecha - Hora", 20) + t.igualaDer("Tip.Tran.ID", 15) +
                                    t.igualaDer("Efectivo", 10) + t.igualaDer("Cheques", 10) +
                                    t.igualaDer("Tot.Usuar.", 12) + t.igualaDer("Observacion", 13);
                                //s = "  #Comprob.  Trx.Conce    Fecha - Hora     Tipo Tran. ID    Efectivo     Cheques       Total Usuar.        Observacion";
                                L.Add(s);

                                s = "=======================================================================================================================================================";
                                L.Add(s);
                            }


                            s = t.igualaDer(dt.Tables[0].Rows[i][1].ToString(), 10) + t.igualaDer(dt.Tables[0].Rows[i][4].ToString(), 30) +
                                t.igualaDer(dt.Tables[0].Rows[i][3].ToString(), 20) + t.igualaDer(dt.Tables[0].Rows[i][5].ToString(), 15) +
                                t.igualaDer(dt.Tables[0].Rows[i][7].ToString(), 10) + t.igualaDer(dt.Tables[0].Rows[i][6].ToString(), 10) +
                                t.igualaDer(dt.Tables[0].Rows[i][2].ToString(), 12) + t.igualaDer(dt.Tables[0].Rows[i][0].ToString(), 13);

                            L.Add(s);
                        }
                        s = "";
                        L.Add(s);

                        s = @"" + chr(27) + @"" + chr(64);
                        L.Add(s);
                        s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
                        L.Add(s);

                        //agregarTexto(L, chkImpD.Checked);
                        agregarTexto(L, true);
                    }
                }
            }
            else
            {//IMPRIMIR TOTALES

                if (rdTranNorm.Checked)
                {

                    DataSet dt = (new clsReportes(objGen)).p_reporte_transa_totales(txtSocD1.Text, txtSocH1.Text,
                       txtUsuarios.Text, txtUsuarios1.Text, txtMoneda.Text, txtMoneda1.Text, txtSucursal.Text, txtSucursal1.Text,
                       txtTipoCli.Text, txtTipoCli1.Text, txtProducto.Text, txtProducto1.Text,
                       txtTransa.Text, txtTransa1.Text, txtConcepto.Text, txtConcepto1.Text, txtFecDe.Text, txtFecHasta.Text,
                       out sError);

                    if (dt.Tables[0].Rows.Count == 0)
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + "No se han encontrado datos de totales." + "');", true);
                    }
                    else
                    {
                        //ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + "Registro(s) Encontrado(s): " + dt.Tables[0].Rows.Count + "');", true);

                        string s;
                        List<string> L = new List<string>();

                        clsTexto t = new clsTexto();

                        for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                        {
                            if (i == 0 || (i % 55 == 0))
                            {
                                if (i != 0)
                                {
                                    s = "";
                                    L.Add(s);

                                    s = @"" + chr(27) + @"" + chr(64);
                                    L.Add(s);
                                    s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
                                    L.Add(s);
                                }

                                s = @"" + chr(27) + @"" + "c0" + @"" + chr(4);
                                L.Add(s);
                                s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);
                                L.Add(s);

                                s = ("           " + objUse.SNomEmp);
                                L.Add(s);

                                s = ("           LISTADO DE TOTALES DE TRANSACCIONES");
                                L.Add(s);

                                s = ("         Socios: " + txtSocD1.Text + " / " + txtSocH1.Text);
                                L.Add(s);

                                s = "     Codigo Transacc. : " + txtTransa.Text + " / " + txtTransa1.Text + "   Cod.Agenc.: " + "1" + " / " + "1" + "   Cod.Moned.: " + txtMoneda.Text + " / " + txtMoneda1.Text;
                                L.Add(s);

                                s = "     Cod.Usu. : " + txtUsuarios.Text + " / " + txtUsuarios1.Text + "  Rango de Fechas : " + txtFecDe.Text + " - " + txtFecHasta.Text;
                                L.Add(s);

                                s = "Fecha de Impresion : " + System.DateTime.Now.ToLongDateString() + "  Pag : " + pagn.ToString();
                                L.Add(s);
                                pagn++;

                                s = "========================================================================================================================================================";
                                L.Add(s);

                                s = t.igualaDer("Producto", 20) + t.igualaDer("#Trx.", 6) + t.igualaDer("Trans.", 20) + t.igualaDer("#Concp.", 8) + t.igualaDer("Concepto.", 31) +
                                    t.igualaDer("N.Trx.", 7) + t.igualaDer("T.Efec.", 8) + t.igualaDer("T.Cheq.", 8) + "Total";
                                //s = " C.Mvto.   # Cta. Socio(a)                       #Cbte. C.Trx. Conc. Fecha   -  Hora   Tp Tran  ID   Efectivo     Cheques       Total Oficina  Usuar. ";
                                L.Add(s);

                                s = "========================================================================================================================================================";
                                L.Add(s);
                            }

                            s = t.igualaDer(dt.Tables[0].Rows[i][0].ToString(), 20) + t.igualaDer(dt.Tables[0].Rows[i][1].ToString(), 6) +
                                t.igualaDer(dt.Tables[0].Rows[i][2].ToString(), 20) + t.igualaDer(dt.Tables[0].Rows[i][3].ToString(), 8) +
                                t.igualaDer(dt.Tables[0].Rows[i][4].ToString(), 31) + t.igualaDer(dt.Tables[0].Rows[i][5].ToString(), 7) +
                                t.igualaDer(dt.Tables[0].Rows[i][6].ToString(), 8) + t.igualaDer(dt.Tables[0].Rows[i][7].ToString(), 8) +
                                dt.Tables[0].Rows[i][8].ToString();

                            L.Add(s);
                        }

                        s = "";
                        L.Add(s);

                        s = @"" + chr(27) + @"" + chr(64);
                        L.Add(s);
                        s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
                        L.Add(s);

                        //agregarTexto(L, chkImpD.Checked);
                        agregarTexto(L, true);

                    }//fin
                }
                else
                {//OTRAS TRANSACCIONES
                    //DataSet dt = (new clsReportes(objGen)).p_reporte_transa_totales(txtSocD1.Text, txtSocH1.Text,
                    //                    txtUsuarios.Text, txtUsuarios1.Text, txtMoneda.Text, txtMoneda1.Text, txtSucursal.Text, txtSucursal1.Text,
                    //                    txtTipoCli.Text, txtTipoCli1.Text, txtProducto.Text, txtProducto1.Text,
                    //                    txtTransa.Text, txtTransa1.Text, txtConcepto.Text, txtConcepto1.Text, txtFecDe.Text, txtFecHasta.Text,
                    //                    out sError);

                    DataSet dt = (new clsReportes(objGen)).p_reporte_ot_transa_totales(txtUsuarios.Text, txtUsuarios1.Text, txtMoneda.Text, txtMoneda1.Text,
                        txtSucursal.Text, txtSucursal1.Text, txtTransa.Text, txtTransa1.Text, txtConcepto.Text,
                        txtConcepto1.Text, txtFecDe.Text, txtFecHasta.Text, out sError);

                    if (dt.Tables[0].Rows.Count == 0)
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + "No se han encontrado datos de totales." + "');", true);
                    }
                    else
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + "Registro(s) Encontrado(s): " + dt.Tables[0].Rows.Count + "');", true);

                        string s;
                        List<string> L = new List<string>();

                        clsTexto t = new clsTexto();

                        for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                        {
                            if (i == 0 || (i % 55 == 0))
                            {
                                if (i != 0)
                                {
                                    s = "";
                                    L.Add(s);

                                    s = @"" + chr(27) + @"" + chr(64);
                                    L.Add(s);
                                    s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
                                    L.Add(s);
                                }

                                s = @"" + chr(27) + @"" + "c0" + @"" + chr(4);
                                L.Add(s);
                                s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);
                                L.Add(s);

                                s = ("           " + objUse.SNomEmp);
                                L.Add(s);

                                s = ("      LISTADO DE TOTALES DE TRANSACCIONES ADICIONALES");
                                L.Add(s);

                                s = "     Codigo Transacc. : " + txtTransa.Text + " / " + txtTransa1.Text + "   Cod.Agenc.: " + "1" + " / " + "1" + "   Cod.Moned.: " + txtMoneda.Text + " / " + txtMoneda1.Text;
                                L.Add(s);

                                s = "     Cod.Usu. : " + txtUsuarios.Text + " / " + txtUsuarios1.Text + "  Rango de Fechas : " + txtFecDe.Text + " - " + txtFecHasta.Text;
                                L.Add(s);

                                s = "Fecha de Impresion : " + System.DateTime.Now.ToLongDateString() + "  Pag : " + pagn.ToString();
                                L.Add(s);
                                pagn++;

                                s = "======================================================================";
                                L.Add(s);

                                s = t.igualaDer("Transaccion", 40) + t.igualaDer("Nro", 6) + "Total";
                                L.Add(s);

                                s = "======================================================================";
                                L.Add(s);
                            }

                            s = t.igualaDer(dt.Tables[0].Rows[i]["TRANSACCION"].ToString(), 40) + t.igualaDer(dt.Tables[0].Rows[i]["NRO"].ToString(), 6) +
                                 dt.Tables[0].Rows[i]["TOTAL"].ToString();

                            L.Add(s);
                        }

                        s = "";
                        L.Add(s);

                        s = @"" + chr(27) + @"" + chr(64);
                        L.Add(s);
                        s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
                        L.Add(s);

                        //agregarTexto(L, chkImpD.Checked);
                        agregarTexto(L, true);
                    }//fin2
                }


            }

            if (sError.Trim().Length != 0)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + sError + "');", true);
            }
        }
        catch (Exception ex)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "myalert", "alert('" + ex.Message + "');", true);
        }
    }

    #endregion


}