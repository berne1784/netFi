using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using System.IO;
using CapaDeDatosCompras;
using CapaSPI;
using System.Text;
using System.Configuration;
using System.Diagnostics;
using System.Xml;
using System.Security.Cryptography;
using System.Threading;
using CapaDeValidacion;
using CapaDeDatosContabilidad;

public partial class Default3 : System.Web.UI.Page
{

    FileInfo[] fileInfo;
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;

    string sCodigoOpcion = "M1_MAN_PROV";
    string sSubCodigo = "INFORMACION";
    const string CODIGO_OPCION = "M1_MAN_PROV";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            modot("n");
            //tb.Visible = false;
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dti = (new clsCompras(objGen)).cargarTipoContribuyente(out sError);
            ddlTipoCont.DataSource = dti.Tables[0];
            ddlTipoCont.DataTextField = "DESCRIPCION";
            ddlTipoCont.DataValueField = "CODIGO";
            ddlTipoCont.DataBind();
            ddlTipoCont_TextChanged(null, null);
            elmensaje.ForeColor = System.Drawing.Color.OrangeRed;

            DataSet dtip_id = (new clsCompras(objGen)).cargarTipoIdentifica(out sError);
            ddlTipoIdent.DataSource = dtip_id.Tables[0];
            ddlTipoIdent.DataTextField = "DESCRIPCION";
            ddlTipoIdent.DataValueField = "CODIGO_IDENTIFICA";
            ddlTipoIdent.DataBind();
            ddlTipoIdent_TextChanged(null, null);

            elmensaje.ForeColor = System.Drawing.Color.OrangeRed;

            CuentaCooperativa(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            ListaTipoIns(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            CargarInstituciones(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            CargarTipoCuentas(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            TipoFormaPago(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            tipoRetencion(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            tipoIVA(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            TabContainer1.ActiveTabIndex = 0;

            if (Page.Request.QueryString["sActiva"] != null && !IsPostBack)
            {
                txtRazSoc.Text = Request.QueryString["sRazonSocio"];
                txtRep.Text = Request.QueryString["sRazonSocio"];
                txtcallprin.Text = Request.QueryString["sCallePrincipal"];
                txtTel.Text = Request.QueryString["sTelefono"];
                txtnumID.Text = Request.QueryString["sNumeroID"];
                txtEmail.Text = Request.QueryString["Email"];
                txtAuSRI.Text = Request.QueryString["sNumeroAutorizacion"];
                txtnumID.Enabled = false;

                txtLugarSoli2_TextChanged(null, null);
            }
        }

    }

    private void CuentaCooperativa(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select num_cta_coop from sifv_empresas", out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows[0]["num_cta_coop"].ToString().Length != 0)
                {
                    txtCuentaProveedor.Text = ds.Tables[0].Rows[0]["num_cta_coop"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE : CUENTA COOPERATIVA";
                    sMensajeError = "Tiene que configurar la cuenta de la Cooperativa.";
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA TIPO PAGO";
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

            sEtiqueta = "Exception :  LISTA TIPO PAGO";

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void TipoFormaPago(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsCompras((objGeneral)Session["servidor"])).CargarP_FORMA_PAGOS(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlTipoFormaPago.DataValueField = "TIPO_DOC_CODIGO";
                ddlTipoFormaPago.DataTextField = "DESCRIPCION";
                ddlTipoFormaPago.DataSource = ds.Tables[0];
                ddlTipoFormaPago.DataBind();

                ddlTipoFormaPago_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTA TIPO PAGO";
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

            sEtiqueta = "Exception :  LISTA TIPO PAGO";

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void ListaTipoIns(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sPVError;
        try
        {
            DataSet ds = (new clsSPI((objGeneral)Session["servidor"])).ListarTiposInstitucionesSPI1(out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlTipoInsFinan.DataValueField = "CODIGO";
                    ddlTipoInsFinan.DataTextField = "DESCRIPCION";
                    ddlTipoInsFinan.DataSource = ds.Tables[0];
                    ddlTipoInsFinan.DataBind();

                    ddlTipoInsFinan.SelectedValue = "1";

                    ddlTipoInsFinan_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA TIPO INSTITUCIONES FINANCIERA";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA INSTITUCIONES FINANCIERA";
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

            sEtiqueta = "Exception :  INSTITUCIONES FINANCIERA";

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void CargarInstituciones(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sPVError;
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsSPI(objGen)).ListarInstitucionesSPI1(txtCodigoTipoInsFinan.Text, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlInstitucion.DataValueField = "CTA_CORRIENTE";
                    ddlInstitucion.DataTextField = "NOMBRE_FINANCIERA";
                    ddlInstitucion.DataSource = dt.Tables[0];
                    ddlInstitucion.DataBind();

                    ddlInstitucion_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA INSTITUCIONES FINANCIERAS";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA INSTITUCIONES FINANCIERAS";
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

            sEtiqueta = "Exception :  LISTA INSTITUCIONES FINANCIERAS";

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void CargarTipoCuentas(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sPVError;
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsSPI(objGen)).ListarTipCuentasFianSPI1(out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {

                    ddlTipCuentas.DataValueField = "CODIGO";
                    ddlTipCuentas.DataTextField = "DESCRIPCION";
                    ddlTipCuentas.DataSource = dt.Tables[0];
                    ddlTipCuentas.DataBind();

                    ddlTipCuentas_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA TIPO CUENTAS";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA TIPO CUENTAS";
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

            sEtiqueta = "Exception :  LISTA TIPO CUENTAS";

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void CargarCuentasSocio(string sNumeroIdProveedor, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sPVError;
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsCompras(objGen)).CuentasProveedor(sNumeroIdProveedor, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {

                    ddlCuentasProveedor.DataValueField = "CUEN_NUMERO_CUENTA";
                    ddlCuentasProveedor.DataTextField = "CUEN_NOMBRE";
                    ddlCuentasProveedor.DataSource = dt.Tables[0];
                    ddlCuentasProveedor.DataBind();

                    ddlCuentasProveedor_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : CUENTAS PROVEEDOR";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : CUENTAS PROVEEDOR";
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

            sEtiqueta = "Exception :  CUENTAS PROVEEDOR";

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void modot(string m)
    {
        modo.Text = m;
        if (m.Equals("n"))
        {
            btnNuevo.Enabled = true;
            btnGuardar.Enabled = true;
            btnEliminar.Enabled = false;
            ibDeshace.Enabled = false;
            ibImprime.Enabled = false;


        }
        else
            if (m.Equals("e"))
        {
            btnNuevo.Enabled = true;
            btnGuardar.Enabled = true;
            btnEliminar.Enabled = true;
            ibDeshace.Enabled = true;
            ibImprime.Enabled = true;

        }
    }

    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string mensajeError, etiqueta;

        try
        {
            if (e.CommandName == "salir")
            {
                string sMensajeError, sEtiqueta;
                int rowNum = int.Parse(e.CommandArgument.ToString());
                //string sCodigo = ((TextBox)GridView1.Rows[rowNum].FindControl("txtNumCuenta")).Text;
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet dti = (new clsCompras(objGen)).cargarProveedor(GridView1.Rows[rowNum].Cells[0].Text, "", "", out sError);

                txtCodSoc.Text = dti.Tables[0].Rows[0]["PROV_CODIGO"].ToString();
                txtRazSoc.Text = dti.Tables[0].Rows[0]["PROV_NOMBRES_RAZON_SOC"].ToString();
                txtRep.Text = dti.Tables[0].Rows[0]["PROV_REPRESENTANTE"].ToString();
                txtIDRepLegal.Text = dti.Tables[0].Rows[0]["PROV_REPRESENTANTE_IDEN"].ToString();
                txtLugarSoli2.Text = dti.Tables[0].Rows[0]["PROV_CODIGO_DIRECCION"].ToString();
                txtcallprin.Text = dti.Tables[0].Rows[0]["PROV_CALLE_PRINCIPAL"].ToString();
                txtnumCasa.Text = dti.Tables[0].Rows[0]["PROV_NUMERO_CASA"].ToString();
                txtCallSec.Text = dti.Tables[0].Rows[0]["PROV_CALLE_SECUNDARIA"].ToString();
                txtTel.Text = dti.Tables[0].Rows[0]["PROV_TELEFONOS"].ToString();
                txtTipoIdent.Text = dti.Tables[0].Rows[0]["CODIGO_IDENTIFICA"].ToString();
                ddlTipoIdent.SelectedValue = dti.Tables[0].Rows[0]["CODIGO_IDENTIFICA"].ToString();
                ddlTipoIdent_TextChanged(null, null);
                txtnumID.Text = dti.Tables[0].Rows[0]["PROV_NUMERO_IDENTIFICA"].ToString();
                txtEmail.Text = dti.Tables[0].Rows[0]["PROV_MAIL"].ToString();
                txtWeb.Text = dti.Tables[0].Rows[0]["PROV_DIRWEB"].ToString();

                ddlTipoCont.SelectedValue = dti.Tables[0].Rows[0]["PROV_CONT_ESP"].ToString();
                ddlTipoCont_TextChanged(null, null);
                /*txtTipoCont.Text = dti.Tables[0].Rows[0]["PROV_CONT_ESP"].ToString();
                txtTipoCont_TextChanged(null, null);*/

                ddlRetIva.SelectedValue = dti.Tables[0].Rows[0]["PROV_RETIENE_IVA"].ToString();
                ddltieneRice.SelectedValue = dti.Tables[0].Rows[0]["PROV_TIENE_RISE"].ToString();
                txtAuSRI.Text = dti.Tables[0].Rows[0]["NUM_AUTORIZA_FAC"].ToString();

                try
                {
                    ddlTipoFormaPago.SelectedValue = dti.Tables[0].Rows[0]["tipo_doc_codigo"].ToString();
                    ddlTipoFormaPago_SelectedIndexChanged(null, null);

                    ddlTipoInsFinan.SelectedValue = dti.Tables[0].Rows[0]["tipo_ins_finan"].ToString().Equals("0") ? "1" : dti.Tables[0].Rows[0]["tipo_ins_finan"].ToString();

                    ddlTipoInsFinan_SelectedIndexChanged(null, null);


                    ddlInstitucion.SelectedValue = dti.Tables[0].Rows[0]["codigo_ins_finan"].ToString();
                    ddlInstitucion_SelectedIndexChanged(null, null);

                    /*CargarCuentasSocio(txtnumID.Text, out sMensajeError, out sEtiqueta);
                    {
                        if (sMensajeError.Length != 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                            return;
                        }
                    }*/

                    ddlTipCuentas.SelectedValue = dti.Tables[0].Rows[0]["tipo_cuenta"].ToString();
                    ddlTipCuentas_SelectedIndexChanged(null, null);

                    txtNumeroCuenta.Text = dti.Tables[0].Rows[0]["numero_cuenta"].ToString();

                    txtNombreDuenoCtaInsFinan.Text = dti.Tables[0].Rows[0]["nom_duenio_cuenta"].ToString();

                    txtNroCedulaDueno.Text = dti.Tables[0].Rows[0]["num_id_duenio"].ToString();

                    txtCuentaProveedor.Text = dti.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString();
                    /*ddlCuentasProveedor.SelectedValue = dti.Tables[0].Rows[0]["cuen_numero_cuenta"].ToString();
                    ddlCuentasProveedor_SelectedIndexChanged(null, null);*/
                }
                catch (Exception ex)
                {
                    OKMessageBox1.ShowMessage("Actualizar la Información de Pago del Proveedor...");
                }

                modot("e");
                elmensaje.Text = "";

                txtLugarSoli2_TextChanged(null, null);

                listaRetenProv(out mensajeError, out etiqueta);
                if (mensajeError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, etiqueta);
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


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  DATOS DEL PROVEEDOR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  DATOS DEL PROVEEDOR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void ddlTipoCont_TextChanged(object sender, EventArgs e)
    {
        txtTipoCont.Text = ddlTipoCont.SelectedValue;
    }
    protected void txtTipoCont_TextChanged(object sender, EventArgs e)
    {
        ddlTipoCont.SelectedValue = txtTipoCont.Text;
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {//LOGICA guardado
        string sPVError = "", sMensajeValida;
        elmensaje.ForeColor = System.Drawing.Color.OrangeRed;
        try
        {
            if (txtCodTipoFormaPago.Text == "04" || txtCodTipoFormaPago.Text == "06")
            {
                if (txtCodTipoFormaPago.Text.Length == 0 || txtCodigoTipoInsFinan.Text.Length == 0 || txtCodInstitucion.Text.Length == 0 ||
                    txtCodTipCuenta.Text.Length == 0 || txtNumeroCuenta.Text.Length == 0 || txtNombreDuenoCtaInsFinan.Text.Length == 0 ||
                    txtNroCedulaDueno.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que Completar la Información de Pago del Proveedor...");
                    return;
                }

                string sValidaCedula = new clsValidacion().ValidaCedulaRUC(txtNroCedulaDueno.Text, (objGeneral)Session["servidor"], out sMensajeValida);
                if (sMensajeValida.Length != 0)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA CEDULA", sMensajeValida, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA CEDULA");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }

            if (ddlTipoIdent.SelectedValue == "01" || ddlTipoIdent.SelectedValue == "02")
            {
                if (ddlTipoIdent.SelectedValue == "01")
                {
                    if (txtnumID.Text.Length != 13)
                    {
                        OKMessageBox1.ShowMessage("El RUC ingresado es incorrecto.");
                        return;
                    }
                }

                if (ddlTipoIdent.SelectedValue == "02")
                {
                    if (txtnumID.Text.Length != 10)
                    {
                        OKMessageBox1.ShowMessage("La cédula ingresada es incorrecta.");
                        return;
                    }
                }

                string sValidaRUCPROV = new clsValidacion().ValidaCedulaRUC(txtnumID.Text, (objGeneral)Session["servidor"], out sMensajeValida);
                if (sMensajeValida.Length != 0)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA RUC", sMensajeValida, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA RUC");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }


            try
            {
                if (txtIDRepLegal.Text.Length == 10 || txtIDRepLegal.Text.Length == 13)
                {
                    Convert.ToDecimal(txtIDRepLegal.Text);
                    string sValidaCedualRep = new clsValidacion().ValidaCedulaRUC(txtIDRepLegal.Text, (objGeneral)Session["servidor"], out sMensajeValida);
                    if (sMensajeValida.Length != 0)
                    {

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA RUC REP. LEGAL", sMensajeValida, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA RUC REP. LEGAL");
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
            { }

            if (modo.Text.Trim().Equals("n"))//es nuevo
            {
                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];
                bool b = (new clsCompras(objGen)).p_ingreso_proveedor(objUse.SCodigoEmp, objUse.SCodAge, objUse.SCodSuc, objUse.SCodigoUser, txtRazSoc.Text,
                    txtRep.Text, txtLugarSoli2.Text, txtcallprin.Text, txtTel.Text, txtTipoIdent.Text, txtnumID.Text, txtEmail.Text, txtWeb.Text, System.DateTime.Now.ToShortDateString(),
                    txtTipoCont.Text, txtnumCasa.Text, txtCallSec.Text, ddlRetIva.SelectedValue, ddltieneRice.SelectedValue, txtAuSRI.Text,
                    txtCodTipoFormaPago.Text, txtCodigoTipoInsFinan.Text, txtCodInstitucion.Text, txtCodTipCuenta.Text, txtNumeroCuenta.Text, txtNombreDuenoCtaInsFinan.Text, txtNroCedulaDueno.Text,
                    txtCuentaProveedor.Text, txtIDRepLegal.Text, out sPVError, out sError);
                if (b)
                {
                    //OKMessageBox1.ShowMessage("Proveedor nuevo almacenado correctamente");
                    if (sPVError.Trim().Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Proveedor nuevo almacenado correctamente");
                        elmensaje.Text = "Proveedor nuevo almacenado correctamente";
                        modot("e");
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : GUARDAR PROVEEDOR");
                        elmensaje.Text = sPVError;

                    }

                    //eliminaXMl();
                }
                else
                {

                    elmensaje.Text = "Error:" + sPVError + "." + sError;
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR PROVEEDOR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR PROVEEDOR");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }

                }
            }
            else if (modo.Text.Trim().Equals("e"))//es edición
            {
                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];
                bool b = (new clsCompras(objGen)).p_modifica_proveedor(txtCodSoc.Text, objUse.SCodigoEmp, objUse.SCodAge, objUse.SCodSuc, objUse.SCodigoUser, txtRazSoc.Text,
                    txtRep.Text, txtLugarSoli2.Text, txtcallprin.Text, txtTel.Text, txtTipoIdent.Text, txtnumID.Text, txtEmail.Text, txtWeb.Text,
                    txtTipoCont.Text, txtnumCasa.Text, txtCallSec.Text, ddlRetIva.SelectedValue, ddltieneRice.SelectedValue, txtAuSRI.Text,
                    txtCodTipoFormaPago.Text, txtCodigoTipoInsFinan.Text, txtCodInstitucion.Text, txtCodTipCuenta.Text, txtNumeroCuenta.Text, txtNombreDuenoCtaInsFinan.Text, txtNroCedulaDueno.Text,
                    txtCuentaProveedor.Text, txtIDRepLegal.Text, out sPVError, out sError);

                if (b)
                {
                    if (sPVError.Trim().Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Proveedor Modificado");
                        elmensaje.Text = "Proveedor Modificado";
                        modot("e");
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : ACTUALIZAR PROVEEDOR");
                        elmensaje.Text = sPVError;
                    }

                    //eliminaXMl();
                }
                else
                {

                    elmensaje.Text = "Error:" + sPVError + "." + sError;
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ACTUALIZAR PROVEEDOR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ACTUALIZAR PROVEEDOR");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR PROVEEDOR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR PROVEEDOR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void eliminaXMl()
    {

        //Verificamos y eliminamos sin no hay un archivo generado ya
        if (File.Exists(@"C:\autorizados\" + txtAuSRI.Text.Trim() + ".xml"))
        {
            fileInfo = null;
            //File.Delete(HttpContext.Current.Server.MapPath(@"~/autorizados/" + txtAuSRI.Text.Trim() + ".xml"));
            File.Delete(@"C:\\autorizados\\" + txtAuSRI.Text.Trim() + ".xml");
            chkFiltroXML_CheckedChanged(null, null);
        }
    }


    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        //DESEA EFECTUAR OTRA OPERACIÓN?
    }

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {//LOGICA eliminado
        string sPVError = "";
        elmensaje.ForeColor = System.Drawing.Color.OrangeRed;
        try
        {
            if (modo.Text.Trim().Equals("e"))
            {
                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];
                bool b = (new clsCompras(objGen)).p_elimina_proveedor(txtCodSoc.Text, ((objUsario)Session["usuarios"]).SCodigoUser, out sPVError, out sError);

                if (b)
                {
                    if (sPVError.Length == 0)
                    {
                        elmensaje.Text = "Proveedor Eliminado";
                        btnNuevo_Click(null, null);
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : Atencion", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : Atencion");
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

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Atencion", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Atencion");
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
        catch
        {
            OKMessageBox1.ShowMessage("Error:" + sPVError + "." + sError, "Atención");

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : Atencion", "Error:" + sPVError + "." + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : Atencion");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    void omb_NO2ButtonPressed(object sender, EventArgs args)
    {
        //DESEA EFECTUAR OTRA OPERACIÓN?
    }
    protected void txtLugarSoli2_TextChanged(object sender, EventArgs e)
    {
        try
        {
            int i = txtLugarSoli2.Text.IndexOf('^');
            if (i >= 0)
            {
                txtLugarSoli1.Text = Server.HtmlDecode(txtLugarSoli2.Text.Remove(0, i + 1)).Replace("&#209;", "Ñ");
                txtLugarSoli2.Text = txtLugarSoli2.Text.Remove(i, txtLugarSoli2.Text.Length - i);
            }
            else
            {//BUSCAR LUGAR POR CODIGO
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet ds = ((new clsInformacion(objGen)).CargarDatosSql("select descripcion from SOCIOS_LUGARES WHERE codigo =" + txtLugarSoli2.Text, out sError));
                if (ds.Tables[0].Rows.Count == 0)
                    txtLugarSoli1.Text = "No encontrado";
                else
                    txtLugarSoli1.Text = ds.Tables[0].Rows[0][0].ToString();
            }
        }
        catch
        {
            txtLugarSoli1.Text = "No encontrado";
        }
    }

    protected void txtLugarNaciSocDes_TextChanged(object sender, EventArgs e)
    {
        //dpNacSocio.Focus();
    }

    protected void ddlTipoIdent_TextChanged(object sender, EventArgs e)
    {
        txtTipoIdent.Text = ddlTipoIdent.SelectedValue;
    }
    protected void txtTipoIdent_TextChanged(object sender, EventArgs e)
    {
        ddlTipoIdent.SelectedValue = txtTipoIdent.Text;
    }
    protected void chkFiltroXML_CheckedChanged(object sender, EventArgs e)
    {
        if (chkFiltroXML.Checked)
        {
            pBusca.Visible = false;
            pBuscaXML.Visible = true;
            DataSet ds = new DataSet();

            //if (!IsPostBack)
            //{

            //HttpPostedFile mifichero;
            //mifichero = upCargaXML.PostedFile;
            //string myXMLfile = upCargaXML.FileName;
            //string path = mifichero.FileName;

            DirectoryInfo dirInfo = new DirectoryInfo(@"C:\autorizados");
            fileInfo = dirInfo.GetFiles("*.*", SearchOption.AllDirectories);

            for (int i = 0; i < fileInfo.Length; i++)
            {
                string xmlNombre = dirInfo + "/" + fileInfo[i].ToString();
                //mail.To.Add(words[i]);
                XmlDocument docA = new XmlDocument();
                docA.Load(xmlNombre);

                XmlNodeReader nodereader = new XmlNodeReader(docA);
                DateTime fechaAutoD = new DateTime();
                string rutaXMLcopia, SampleName, SampleDescription;

                //rutaXMLcopia = @"C:\autorizados\XmlCreada.XML";

                // Crear un FileStream con el que leer el esquema.
                System.IO.FileStream fsReadXml = new System.IO.FileStream
                (xmlNombre, System.IO.FileMode.Open);

                try
                {
                    ds.ReadXml(fsReadXml);
                }
                catch (Exception ex)
                {

                }
            }
            ds.Tables[2].Columns.Add("email");
            ds.Tables[2].Columns.Add("telefono");
            int aux = 0;
            int aux1 = 0;
            for (int i = 0; i < ds.Tables[12].Rows.Count; i++)
            {
                if (ds.Tables[12].Rows[i]["nombre"].ToString() == "Email")
                {
                    ds.Tables[2].Rows[aux]["email"] = ds.Tables[12].Rows[i]["campoAdicional_Text"].ToString();
                    aux1++;
                }
                if (ds.Tables[12].Rows[i]["nombre"].ToString() == "Teléfono")
                {
                    ds.Tables[2].Rows[aux]["telefono"] = ds.Tables[12].Rows[i]["campoAdicional_Text"].ToString();
                    aux1++;
                }

                if (aux1 == 2)
                {
                    aux++;
                    aux1 = 0;
                }
            }

            ds.Tables[2].Columns.Add("NombreXML");
            int aux2 = 0;
            int aux3 = 0;
            for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
            {
                //if (ds.Tables[1].Rows[i]["claveAcceso"].ToString() == "claveAcceso")
                //{
                ds.Tables[2].Rows[aux2]["NombreXML"] = ds.Tables[1].Rows[i]["ClaveAcceso"].ToString();
                aux2++;
                //}

            }


            GridView2.DataSource = ds.Tables[2];
            GridView2.DataBind();

            ds = null;
            fileInfo = null;
            //}
        }
        else
        {
            pBusca.Visible = true;
            pBuscaXML.Visible = false;
        }
    }


    protected void GridView2_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        try
        {
            if (e.CommandName == "salir")
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                // txtCodSoc.Text = dti.Tables[0].Rows[0]["PROV_CODIGO"].ToString();
                txtRazSoc.Text = GridView2.Rows[rowNum].Cells[1].Text; //dti.Tables[0].Rows[0]["PROV_NOMBRES_RAZON_SOC"].ToString();
                txtRep.Text = GridView2.Rows[rowNum].Cells[1].Text; //dti.Tables[0].Rows[0]["PROV_REPRESENTANTE"].ToString();
                //txtLugarSoli2.Text = dti.Tables[0].Rows[0]["PROV_CODIGO_DIRECCION"].ToString();
                txtcallprin.Text = GridView2.Rows[rowNum].Cells[3].Text; //dti.Tables[0].Rows[0]["PROV_CALLE_PRINCIPAL"].ToString();
                //txtnumCasa.Text = dti.Tables[0].Rows[0]["PROV_NUMERO_CASA"].ToString();
                //txtCallSec.Text = dti.Tables[0].Rows[0]["PROV_CALLE_SECUNDARIA"].ToString();
                //ddlTipoIdent.SelectedValue = GridView2.Rows[rowNum].Cells[0].Text;
                //ddlTipoIdent_TextChanged(null,null);
                txtTel.Text = GridView2.Rows[rowNum].Cells[5].Text;
                txtnumID.Text = GridView2.Rows[rowNum].Cells[2].Text;
                txtEmail.Text = GridView2.Rows[rowNum].Cells[4].Text;

                //ddlRetIva.SelectedValue = dti.Tables[0].Rows[0]["PROV_RETIENE_IVA"].ToString();
                //ddltieneRice.SelectedValue = dti.Tables[0].Rows[0]["PROV_TIENE_RISE"].ToString();
                txtAuSRI.Text = GridView2.Rows[rowNum].Cells[6].Text;
                txtnumID.Enabled = false;

                //pBusca.Visible = false;

                //tb.Visible = false;
                modot("n");
                elmensaje.Text = "";

                txtLugarSoli2_TextChanged(null, null);
            }
        }
        catch { }


    }

    protected void ddlTipoFormaPago_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodTipoFormaPago.Text = ddlTipoFormaPago.SelectedValue;

        ddlTipoInsFinan.SelectedIndex = 1;
        ddlTipoInsFinan.Enabled = false;
        ddlTipoInsFinan_SelectedIndexChanged(null, null);

        if (ddlInstitucion.Items.Count != 0)
        {
            ddlInstitucion.SelectedIndex = 0;
            ddlInstitucion.Enabled = false;
        }

        ddlInstitucion_SelectedIndexChanged(null, null);
        ddlTipCuentas.SelectedIndex = 0;
        ddlTipCuentas.Enabled = false;
        ddlTipCuentas_SelectedIndexChanged(null, null);
        txtNumeroCuenta.Text = null;
        txtNumeroCuenta.Enabled = false;
        btnBuscarBeneficiario.Visible = false;
        btnBuscaIns.Visible = false;
        txtNombreDuenoCtaInsFinan.Text = null;
        txtNombreDuenoCtaInsFinan.Enabled = false;
        txtNroCedulaDueno.Text = null;
        txtNroCedulaDueno.Enabled = false;

        if (ddlTipoFormaPago.SelectedValue == "04" || ddlTipoFormaPago.SelectedValue == "08")//----04 N/C AHORROS 08 Directivos
        {
            btnBuscarBeneficiario.Visible = true;
            txtNumeroCuenta.Enabled = true;
            txtNombreDuenoCtaInsFinan.Enabled = true;
            txtNroCedulaDueno.Enabled = true;
        }

        if (ddlTipoFormaPago.SelectedValue == "06")//---TRANSFERENCIA SPI
        {
            ddlTipoInsFinan.Enabled = true;
            ddlTipCuentas.Enabled = true;
            btnBuscaIns.Visible = true;

            txtNumeroCuenta.Enabled = true;
            txtNombreDuenoCtaInsFinan.Enabled = true;
            txtNroCedulaDueno.Enabled = true;
        }
    }

    protected void ddlTipoInsFinan_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        txtCodigoTipoInsFinan.Text = ddlTipoInsFinan.SelectedValue;

        CargarInstituciones(out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlInstitucion_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodInstitucion.Text = ddlInstitucion.SelectedValue;
    }

    protected void btnBuscaIns_Click(object sender, EventArgs e)
    {
        ModalPopupExtender2.Show();
    }

    protected void ddlTipCuentas_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodTipCuenta.Text = ddlTipCuentas.SelectedValue;
    }

    protected void grdBusquedaInsituciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                ddlInstitucion.SelectedValue = ((Label)grdBusquedaInsituciones.Rows[rowNum].FindControl("lblCtaCorrienteGRDINS")).Text;
                ddlInstitucion_SelectedIndexChanged(null, null);
            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR INSTITUCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR INSTITUCIONES");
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

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sPVError;
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsSPI(objGen)).BuscaInstitucionesSPI1(txtCodigoTipoInsFinan.Text, txtNomBusInsFinanciera.Text, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdBusquedaInsituciones.DataSource = dt.Tables[0];
                    grdBusquedaInsituciones.DataBind();

                    ModalPopupExtender2.Show();
                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSCA INSTITUCIONES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSCA INSTITUCIONES");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCA INSTITUCIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCA INSTITUCIONES");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR INSTITUCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR INSTITUCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void txtNumeroCuenta_TextChanged(object sender, EventArgs e)
    {
        if (ddlTipoFormaPago.SelectedValue == "06")
            return;

        try
        {
            DataSet dti = (new clsCompras((objGeneral)Session["servidor"])).CargarP_CUENTAS_SOCIOS_PROVEEEDOR(((objUsario)Session["usuarios"]).SCodigoEmp, txtNumeroCuenta.Text, "", out sError);
            txtNombreDuenoCtaInsFinan.Text = dti.Tables[0].Rows[0]["NOMBRES"].ToString();
        }
        catch
        {
            OKMessageBox1.ShowMessage("No Existe el Proveedor");
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        txtCodSoc.Text = "";
        txtRazSoc.Text = "";
        txtRep.Text = "";
        txtIDRepLegal.Text = "";
        txtLugarSoli2.Text = "";
        txtLugarSoli1.Text = "";
        txtcallprin.Text = "";
        txtnumCasa.Text = "";
        txtCallSec.Text = "";
        txtTel.Text = "";
        txtTipoIdent.Text = "";
        txtnumID.Text = "";
        txtEmail.Text = "";
        txtWeb.Text = "";
        txtTipoCont.Text = "";
        txtAuSRI.Text = "";
        ddlTipoFormaPago.SelectedIndex = 0;
        ddlTipoFormaPago_SelectedIndexChanged(null, null);
        modot("n");
        lblmensa.Text = "";
        txtFiltro.Text = "";
        elmensaje.ForeColor = System.Drawing.Color.Black;
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Desea Guardar esta información?");
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox2.ShowMessage("¿Desea Eliminar esta información?");
    }

    protected void btnBuscarProv_Click(object sender, EventArgs e)
    {
        try
        {

            //objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dti;

            if (rnom.Checked)
            {
                //if (txtFiltro.Text.Trim().Length > 2)
                {
                    dti = (new clsCompras(objGen)).cargarProveedor("0", txtFiltro.Text, "", out sError);
                    GridView1.DataSource = dti.Tables[0];
                    GridView1.DataBind();
                    lblmensa.Text = dti.Tables[0].Rows.Count.ToString() + " registro(s) encontrado(s)";
                    //tb.Visible = true;
                }
            }
            else
                if (rcod.Checked)
            {
                //if (txtFiltro.Text.Trim().Length > 0)
                {
                    dti = (new clsCompras(objGen)).cargarProveedor(txtFiltro.Text, "", "", out sError);
                    GridView1.DataSource = dti.Tables[0];
                    GridView1.DataBind();
                    lblmensa.Text = dti.Tables[0].Rows.Count.ToString() + " registro(s) encontrado(s)";
                    //tb.Visible = true;
                }
            }
            else
                    if (rced.Checked)
            {
                //if (txtFiltro.Text.Trim().Length > 2)
                {
                    dti = (new clsCompras(objGen)).cargarProveedor("0", "", txtFiltro.Text, out sError);
                    GridView1.DataSource = dti.Tables[0];
                    GridView1.DataBind();
                    lblmensa.Text = dti.Tables[0].Rows.Count.ToString() + " registro(s) encontrado(s)";
                    //tb.Visible = true;
                }
            }
        }
        catch { }
    }

    protected void btnBuscaLugares_Click(object sender, EventArgs e)
    {
        lnkLugar_ModalPopupExtender.Show();
    }

    protected void ddlCuentasProveedor_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCuentaProveedor.Text = ddlCuentasProveedor.SelectedValue;
    }

    protected void btnDocumentologia_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtCodSoc.Text.Length != 0)
            {
                string sActiva = "A";

                IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + "0" + "&NUMERO_OPERACION=" + txtCodSoc.Text + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + "0";
                ModalPopupExtender_DOCUFIN.Show();
            }
            else
            {
                OKMessageBox1.ShowMessage("No existe el código del Proveedor...");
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


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  DOCUMENTOLOGIA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  DOCUMENTOLOGIA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    #region RETENCIONES
    private void tipoIVA(out string mensajeError, out string etiqueta)
    {
        string sPV_Error;

        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = (new clsCompras((objGeneral)Session["servidor"])).listaTipoIVA(out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    ddlTIpoIVA.DataValueField = "codigo_tipo_iva";
                    ddlTIpoIVA.DataTextField = "descripcion";
                    ddlTIpoIVA.DataSource = ds.Tables[0];
                    ddlTIpoIVA.DataBind();
                }
                else
                {
                    etiqueta = "MENSAJE_BD :  TIPO RETENCIÓN";
                    mensajeError = sPV_Error;
                }
            }
            else
            {
                etiqueta = "ERROR :  TIPO RETENCIÓN";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception :  TIPO RETENCIÓN";
            mensajeError = "" + ex;
        }
    }

    private void tipoRetencion(out string mensajeError, out string etiqueta)
    {
        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet dt1 = (new clsComprobantes((objGeneral)Session["servidor"])).CargarDatosTiposRetencion(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                       ((objUsario)Session["usuarios"]).SCodSuc, "TIPO", "", out sError);
            if (sError.Length == 0)
            {

                cmbTipos.DataValueField = "ret_tipo";
                cmbTipos.DataTextField = "ret_tipo";
                cmbTipos.DataSource = dt1.Tables[0];
                cmbTipos.DataBind();

                cmbTipos_SelectedIndexChanged(null, null);
            }
            else
            {
                etiqueta = "ERROR :  TIPO RETENCIÓN";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception :  TIPO RETENCIÓN";
            mensajeError = "" + ex;
        }
    }

    private void listaRetenProv(out string mensajeError, out string etiqueta)
    {
        string sPV_Error;
        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet dt1 = (new clsCompras((objGeneral)Session["servidor"])).listaTipoRetenProveedor(txtCodSoc.Text, ((objUsario)Session["usuarios"]).SCodigoPer,"0",out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdRetenProv.DataSource = dt1.Tables[0];    
                    grdRetenProv.DataBind();
                }
                else
                {
                    etiqueta = "MENSAJE_BD :  LISTA RETENCIONES";
                    mensajeError = sPV_Error;
                }
            }
            else
            {
                etiqueta = "ERROR :  LISTA RETENCIONES";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception :  LISTA RETENCIONES";
            mensajeError = "" + ex;
        }
    }

    protected void cmbTipos_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DataSet dt1 = (new clsCompras((objGeneral)Session["servidor"])).tipoRetencionProv(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                           ((objUsario)Session["usuarios"]).SCodSuc, cmbTipos.SelectedValue.ToString(), out sError);
            if (sError.Length == 0)
            {
                cmbClase.DataValueField = "ret_clase";
                cmbClase.DataTextField = "descripcion";
                cmbClase.DataSource = dt1.Tables[0];
                cmbClase.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  CLASE RETENCIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  CLASE RETENCIONES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  CLASE RETENCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CLASE RETENCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnGuardarTipoRet_Click(object sender, EventArgs e)
    {
        string PV_Error, mensajeError, etiqueta;

        try
        {
            if (txtCodSoc.Text.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del proveedor.");
                return;
            }

            if ((new clsCompras((objGeneral)Session["servidor"])).guardaRetencionesProveedores("GRABAR", txtCodSoc.Text, ddlTIpoIVA.SelectedValue, cmbTipos.SelectedValue, 
                                                                    cmbClase.SelectedValue, ((objUsario)Session["usuarios"]).SCodigoEmp, 
                                                                    ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, 
                                                                    ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina, 
                                                                    out PV_Error, out sError))
            {
                if(PV_Error.Length==0)
                {
                    OKMessageBox1.ShowMessage("La información se guardo exitosamente.");

                    listaRetenProv(out mensajeError, out etiqueta);
                    if (mensajeError.Length != 0)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, etiqueta);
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

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD :  GUARDAR RETENCIONES", PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD :  GUARDAR RETENCIONES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  GUARDAR RETENCIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  GUARDAR RETENCIONES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  GUARDAR RETENCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  GUARDAR RETENCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdRetenProv_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            string PV_Error, mensajeError, etiqueta;

            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                if ((new clsCompras((objGeneral)Session["servidor"])).guardaRetencionesProveedores("ELIMINAR", txtCodSoc.Text, ((Label)grdRetenProv.Rows[rowNum].FindControl("lblCodigoTipoIVAGRDRET")).Text, ((Label)grdRetenProv.Rows[rowNum].FindControl("lblRetTipoGRDRET")).Text,
                                                                    ((Label)grdRetenProv.Rows[rowNum].FindControl("lblRetClaseGRDRET")).Text, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                    ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                    ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                    out PV_Error, out sError))
                {
                    if (PV_Error.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("La información se elimino exitosamente.");

                        listaRetenProv(out mensajeError, out etiqueta);
                        if (mensajeError.Length != 0)
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0",etiqueta , mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, etiqueta);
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

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD :  ELIMINAR RETENCIONES", PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD :  ELIMINAR RETENCIONES");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  ELIMINAR RETENCIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  ELIMINAR RETENCIONES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  ELIMINAR RETENCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  ELIMINAR RETENCIONES");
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
    #endregion
}