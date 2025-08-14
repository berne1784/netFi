using AjaxControlToolkit;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosCaja;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Remoting;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.Net;
using ClosedXML.Excel;

public partial class Caja_CajaImpresionLicitudes : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "C10_F_LICITUD";
    string sSubCodigo = "LICITUD_FONDOS";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            rblTipoBusqueda_SelectedIndexChanged(null, null);
            CargarSucursales();
            _permisoBusquedaRol();
            TabContainer2.ActiveTabIndex = 0;
            TxtFechaInicial.Text = "01/01/2022";
            if (rblTipoBusqueda.SelectedValue == "SO") // opcion marcada de fechas
            {
                txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
                TxtFechaInicial.Enabled = false;

                DateTime fecha2 = Convert.ToDateTime(txtFechaFinal.Text);
                string fecha = fecha2.AddDays(-30).ToString("dd/MM/yyyy");
                TxtFechaInicial.Text = "01/01/2022";
                imgPopup1.Enabled = false;
            }
            else
            {
                txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
                TxtFechaInicial.Enabled = true;

                DateTime fecha2 = Convert.ToDateTime(txtFechaFinal.Text);
                string fecha = fecha2.AddDays(-30).ToString("dd/MM/yyyy");
                TxtFechaInicial.Text = fecha;
                imgPopup1.Enabled = true;

                if (((objUsario)Session["usuarios"]).SCodigoRol == "CAJ_FIN")
                {
                    rblTipoLicitud.SelectedValue = "I";
                    rblTipoLicitud.Enabled = false;
                    rblTipoBusquedaRol.SelectedValue = "TS";
                    rblTipoBusquedaRol.Enabled = false;
                    TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
                    TxtFechaInicial.Enabled = false;
                    
                    rblTipoBusqueda.SelectedValue = "USU";
                    rblTipoBusqueda.Enabled = false;
                }
                else
                {
                    rblTipoLicitud.Enabled = true;
                    rblTipoBusquedaRol.Enabled = true;
                    rblTipoBusqueda.Enabled = true;
                }
                
            }

            TxtFechaInicialImp.Text = "01/01/2022";
            txtFechaFinalImp.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        }

        if (Page.Request.QueryString["modulo"] != null && !Page.IsPostBack)
        {
            if (Page.Request.QueryString["modulo"].ToString() == "TRANSA")
            {
                rblTipoLicitud.SelectedValue = "N";
                rblTipoBusquedaRol.SelectedValue = "TS";
                rblTipoBusqueda.SelectedValue = "SO";
                txtCodigoSocio.Text = Page.Request.QueryString["codSocio"].ToString();
                Buttoni_Click(null, null);
                TxtFechaInicial.Text = Page.Request.QueryString["fechaLicitud"].ToString();

                btnBuscar_Click(null, null);
            }
        }

    }

    public void _permisoBusquedaRol()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet dt_rol = (new ClsLicitudFondos((objGeneral)Session["servidor"]))._PermisosLicitudesUsuarios(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                         ((objUsario)Session["usuarios"]).SCodigoRol, out sPV_Error, out sError);        
        if (sError.Length != 0)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS ROLES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS ROLES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        if (dt_rol.Tables[0].Rows.Count == 0)
        {
            //rblTipoBusquedaRol.Enabled = false;
            //rblTipoBusquedaRol.SelectedValue = "PS";
            //rblTipoBusqueda.Enabled = false;
            //rblTipoBusqueda.SelectedValue = "FE";
            //TxtFechaInicial.Enabled = false;
            //txtFechaFinal.Enabled = false;
            //TabPanelReporte.Visible = false;
            rblTipoBusquedaRol.Enabled = true;
            rblTipoBusquedaRol.SelectedValue = "TS";
            rblTipoBusqueda.Enabled = true;
            //TxtFechaInicial.Enabled = true;
            //txtFechaFinal.Enabled = true;
            lblRolUsuario.Text = "";
            TabPanelReporte.Visible = false;
        }
        else
        {
            lblRolUsuario.Text = dt_rol.Tables[0].Rows[0]["ROL_LICITUD"].ToString();
            rblTipoBusquedaRol.Enabled = true;
            rblTipoBusquedaRol.SelectedValue = "TS";
            rblTipoBusqueda.Enabled = true;
            //TxtFechaInicial.Enabled = true;
            //txtFechaFinal.Enabled = true;
            if (lblRolUsuario.Text  == "CUMPLIMIENTO") // CUMPLIMIENTO PARA VER LOS PERMISOS
            {
                TabPanelReporte.Visible = true;
            }
            if (lblRolUsuario.Text == "SUPERVISOR") // CUMPLIMIENTO TODO LOS PERMISOS
            {
                //rblTipoBusquedaRol.Enabled = false;
                //rblTipoBusquedaRol.SelectedValue = "PS";
                //rblTipoBusqueda.Enabled = false;
                //rblTipoBusqueda.SelectedValue = "FE";
                //TxtFechaInicial.Enabled = false;
                //txtFechaFinal.Enabled = false;
                TabPanelReporte.Visible = false;
            }
            if (lblRolUsuario.Text == "GENERAL") // CUMPLIMIENTO TODO LOS PERMISOS
            {
                //rblTipoBusquedaRol.Enabled = false;
                //rblTipoBusquedaRol.SelectedValue = "PS";
                //rblTipoBusqueda.Enabled = false;
                //rblTipoBusqueda.SelectedValue = "FE";
                //TxtFechaInicial.Enabled = false;
                //txtFechaFinal.Enabled = false;
                TabPanelReporte.Visible = false;
            }
        }
    }

    private void _recuperaLicitudes(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new ClsLicitudFondos((objGeneral)Session["servidor"]))._buscaLicitudes(rblTipoBusqueda.SelectedValue, txtFiltro.Text, TxtFechaInicial.Text,
                                                                                        txtFechaFinal.Text, rblTipoLicitud.SelectedValue, ((objUsario)Session["usuarios"]).SCodSuc, rblTipoBusquedaRol.SelectedValue, ((objUsario)Session["usuarios"]).SCodigoUser, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdLicitud.DataSource = ds.Tables[0];
                    grdLicitud.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA LICITUD";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA LICITUD";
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

            sEtiqueta = "Exception : LISTA LICITUD";
            sMensajeError = "Ha ocurrido un error al momento de recuperar la Información" + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtFiltro.Text = "";
        //TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        divSocio.Visible = false;
        pnlFechas.Visible = false;

        if (rblTipoBusqueda.SelectedValue == "SO")
        {
            divSocio.Visible = true;
            pnlFechas.Visible = true;
            txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            TxtFechaInicial.Enabled = false;
           
            TxtFechaInicial.Text = "01/01/2022";
            imgPopup1.Enabled = false;
        }
        else

        {
            pnlFechas.Visible = true;
            txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            TxtFechaInicial.Enabled = true;

            DateTime fecha2 = Convert.ToDateTime(txtFechaFinal.Text);
            string fecha = fecha2.AddDays(-30).ToString("dd/MM/yyyy");
            TxtFechaInicial.Text = fecha;
            imgPopup1.Enabled = true;
        }
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {

        if (Convert.ToDateTime(TxtFechaInicial.Text) > Convert.ToDateTime(txtFechaFinal.Text))
        {
            OKMessageBox1.ShowMessage("La fecha inicial no puede ser mayor a la fecha final en la busqueda de licitudes", "Atención");
            return;
        }

        string sMensajeError, sEtiqueta;

        _recuperaLicitudes(out sMensajeError, out sEtiqueta);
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



    protected void grdLicitud_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "licitud")
        {
            string sImprime = "";
            try
            {
                for (int i = 0; i < grdLicitud.Rows.Count; i++)
                    grdLicitud.Rows[i].BackColor = System.Drawing.Color.White;

                int sROWNUM = int.Parse(e.CommandArgument.ToString());

                grdLicitud.Rows[sROWNUM].BackColor = System.Drawing.Color.Yellow;

                string sCuenta = ((Label)grdLicitud.Rows[sROWNUM].FindControl("lblCuentaGRDLICITUD")).Text;
                string sProducto = ((Label)grdLicitud.Rows[sROWNUM].FindControl("lblCodigoProductoGRDLICITUD")).Text;
                string sCodigoSocio = ((Label)grdLicitud.Rows[sROWNUM].FindControl("lblCodigoSocioGRDLICITUD")).Text;
                string sSaldo = ((Label)grdLicitud.Rows[sROWNUM].FindControl("lblSaldoGRDLICITUD")).Text;
                string sConcepto = ((Label)grdLicitud.Rows[sROWNUM].FindControl("lblConceptoGRDLICITUD")).Text;
                string sSecuencia = ((Label)grdLicitud.Rows[sROWNUM].FindControl("lblSecuenciaGRDLICITUD")).Text;

                if (sCuenta.Length == 0 || sProducto.Length == 0 || sCodigoSocio.Length == 0 || sSaldo.Length == 0 || sConcepto.Length == 0 || sSecuencia.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La información no esta completa, por favor informe a sistemas");
                    return;
                }

                if (rblTipoLicitud.SelectedValue == "N")//--N Solicitudes pendiestes
                    sImprime = "N";
                else
                    sImprime = "S";

                string sEfectivo = "S", sCheque = "N";
                string sMoneda = "1";
                string url = "../Impresiones/rptImprConcep.aspx?sNumC=" + sCuenta + "&sProd=" + sProducto + "&sMod=" + sMoneda + "&sCodSocio=" + sCodigoSocio + "&sSaldoTransa=" + sSaldo + "&sConcepto=" + sConcepto + "&sCodTransa=D" + "&sEfectivo=" + sEfectivo + "&sCheque=" + sCheque + "&sSecuenciaLicitud=" + sSecuencia + "&sImprime=" + sImprime;
                Iframe1.Attributes["src"] = url;
                ModalPopupExtender4.Show();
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


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR LICITUD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR LICITUD");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        // digitalizar documentos
        if (e.CommandName == "DIGITALIZAR")
        {
            string sImprime = "", sElimina = "";
            try
            {
                for (int i = 0; i < grdLicitud.Rows.Count; i++)
                    grdLicitud.Rows[i].BackColor = System.Drawing.Color.White;

                int sROWNUM = int.Parse(e.CommandArgument.ToString());

                grdLicitud.Rows[sROWNUM].BackColor = System.Drawing.Color.Yellow;

                string sCuenta = ((Label)grdLicitud.Rows[sROWNUM].FindControl("lblCuentaGRDLICITUD")).Text;
                string sProducto = ((Label)grdLicitud.Rows[sROWNUM].FindControl("lblCodigoProductoGRDLICITUD")).Text;
                string sCodigoSocio = ((Label)grdLicitud.Rows[sROWNUM].FindControl("lblCodigoSocioGRDLICITUD")).Text;
                string sSaldo = ((Label)grdLicitud.Rows[sROWNUM].FindControl("lblSaldoGRDLICITUD")).Text;
                string sConcepto = ((Label)grdLicitud.Rows[sROWNUM].FindControl("lblConceptoGRDLICITUD")).Text;
                string sSecuencia = ((Label)grdLicitud.Rows[sROWNUM].FindControl("lblSecuenciaGRDLICITUD")).Text;

                if (sCuenta.Length == 0 || sProducto.Length == 0 || sCodigoSocio.Length == 0 || sSaldo.Length == 0 || sConcepto.Length == 0 || sSecuencia.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La información no esta completa, por favor informe a sistemas");
                    return;
                }

                if (rblTipoLicitud.SelectedValue == "N")//--N Solicitudes pendiestes
                    sImprime = "N";
                else
                    sImprime = "S";

                if (sImprime == "S")
                {
                    string sActiva = "";
                    sActiva = "A";
                    sElimina = "S";
                    IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + CODIGO_OPCION + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + sCodigoSocio + "&NUMERO_OPERACION=" + sSecuencia + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + "0" + "&ELIMINA=" + sElimina;
                    ModalPopupExtender_DOCUFIN.Show();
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


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DIGITALIZAR LICITUD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DIGITALIZAR LICITUD");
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

    protected void rblTipoBusquedaRol_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rblTipoBusquedaRol.SelectedValue == "TS")
        {
            divSucursal.Visible = false;
        }
        if (rblTipoBusquedaRol.SelectedValue == "PS")
        {
            divSucursal.Visible = Visible;
        }
    }

    protected void ddlSucursal_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodSucursal.Text = ddlSucursal.SelectedValue;
    }

    void CargarSucursales()
    {
        try
        {
            DataSet dt = (new clsAccesos((objGeneral)Session["servidor"])).CargarDatosSucursal(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlSucursal.DataTextField = "descripcion";
                ddlSucursal.DataValueField = "codigo_sucursal";
                ddlSucursal.DataSource = dt.Tables[0];
                ddlSucursal.DataBind();
                ddlSucursal_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR SUCURSALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR SUCURSALES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR SUCURSALES ", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR SUCURSALES ");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        string sMensaje, spverr;

        DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).Cargar_Cuenta_Socio_Certificados(((objUsario)Session["usuarios"]).SCodigoEmp, "", txtCodigoSocio.Text, ((objUsario)Session["usuarios"]).SCodigoUser, out sPV_Error, out sError);
        if (sError.Length == 0)
        {
            if (sPV_Error.Length == 0)
            {
                if (dt.Tables[0].Rows.Count == 0)
                {

                    OKMessageBox1.ShowMessage("El socio no tiene ninguna cuenta asignada...");
                    return;
                }

                txtFiltro.Text = dt.Tables[0].Rows[0]["NOMBRES"].ToString();
            }
        }

    }

    protected void txtCodigoSocio_TextChanged(object sender, EventArgs e)
    {
        if (txtCodigoSocio.Text.Length != 0)
        {

            Buttoni_Click(null, null);
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar el Codigo de Socio...", "ATENCIÓN");

        }
    }

    protected void Buttoni_Click(object sender, EventArgs e)
    {
        try
        {
            int i = txtCodigoSocio.Text.IndexOf('^');
            if (i >= 0)
            {
                txtCodigoSocio.Text = (txtCodigoSocio.Text.Remove(i, txtCodigoSocio.Text.Length - i)).Trim();
            }
            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarP_Certificados_Socios(((objUsario)Session["usuarios"]).SCodigoEmp, "", "", txtCodigoSocio.Text, out sError);
            if (sError.Length != 0)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: RECUPERAR INFORMACIÓN DEL SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: RECUPERAR INFORMACIÓN DEL SOCIO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            txtFiltro.Text= dt.Tables[0].Rows[0]["nombres"].ToString().Trim();

        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    



    protected void btnBuscarSocio_Click(object sender, EventArgs e)
    {
        Iframe2.Attributes.Add("src", "ListadoSocioPopupIngre.aspx?tipo=1");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }
    public class PDFFooter : PdfPageEventHelper
    {
        // This is the contentbyte object of the writer
        PdfContentByte cb, img;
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
                HeaderTable.WriteSelectedRows(0, -1, pageSize.GetLeft(40), pageSize.GetTop(50), cb);
            }
        }

        // write on end of each page
        int cont, suma;
        public override void OnEndPage(PdfWriter writer, Document Doc)
        {
            //******************NUMERACION  DE PAGINAS*************************
            r2d2 rRuta = new r2d2();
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

            //********************FIN NUMERACION DE PAGINA************************************

            //********************DATOS CABECERA**********************************************

            ///   PARA IMAGEN EN CABECERA
            Rectangle page = Doc.PageSize;
            // Step 2 - create two column table;
            PdfPTable head = new PdfPTable(1);
            //---Cuando se coloca toda la cabecera
            head.TotalWidth = page.Width;
            //--cuando se quiere colocar la imagen a la izquierda centro o derecha
            //head.TotalWidth = page.Width / 8;

            //*****PRODUCCION
            PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(rRuta.pathTemp + @"\imagenes\CreaLogo.png"), true);
            imghead.HorizontalAlignment = Element.ALIGN_RIGHT;

            imghead.Border = Rectangle.NO_BORDER;
            head.AddCell(imghead);

            // write (write) table to PDF document;
            // WriteSelectedRows() requires you to specify absolute position!
            //----toda la cabecera--
            head.WriteSelectedRows(0, -1, 0, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);
            //--Centro
            //head.WriteSelectedRows(0, -1, page.Width - 330, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);
            //---Derecha
            //head.WriteSelectedRows(0, -1,page.Width / 2 + 200, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);

            //*************************FIN DATOS CABECERA*********************************************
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
    r2d2 r = new r2d2();
  

 

    protected void txtImpCodSocio_TextChanged(object sender, EventArgs e)
    {
        if (txtImpCodSocio.Text.Length != 0)
        {

            ButtoniImprimir_Click(null, null);
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar el Codigo de Socio...", "ATENCIÓN");

        }
    }

    protected void btnImpBuscarSocio_Click(object sender, EventArgs e)
    {

        //Iframe2.Attributes.Add("src", "ListadoSocioPopupIngre.aspx?tipo=1");
        //ModalPopupExtender2.OnOkScript = "NewExpanseOkayiImp()";
        //ModalPopupExtender2.OnCancelScript = "CancelariImp()";
        //ModalPopupExtender2.Show();

        Iframe2.Attributes.Add("src", "ListadoSocioPopupIngre.aspx?tipo=1");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayiImp()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

    protected void ButtoniImprimir_Click(object sender, EventArgs e)
    {
        try
        {
            int i = txtImpCodSocio.Text.IndexOf('^');
            if (i >= 0)
            {
                txtImpCodSocio.Text = (txtImpCodSocio.Text.Remove(i, txtImpCodSocio.Text.Length - i)).Trim();
            }
            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarP_Certificados_Socios(((objUsario)Session["usuarios"]).SCodigoEmp, "", "",txtImpCodSocio.Text, out sError);
            if (sError.Length != 0)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: RECUPERAR INFORMACIÓN DEL SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: RECUPERAR INFORMACIÓN DEL SOCIO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            txtFiltroImp.Text= dt.Tables[0].Rows[0]["nombres"].ToString().Trim();

        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnImprimir_Click(object sender, EventArgs e)
    {
        try
        {
            string sEtiqueta = "";
            string sMensajeError = "";
            DateTime date;

            if (DateTime.TryParseExact(TxtFechaInicialImp.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
               System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinalImp.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
               System.Globalization.DateTimeStyles.None, out date))
            {
                if (Convert.ToDateTime(TxtFechaInicialImp.Text) > Convert.ToDateTime(txtFechaFinalImp.Text))
                {
                    OKMessageBox1.ShowMessage("La fecha final no puede ser menor a la fecha Final");
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Una de las Fechas no Tiene el Formato Correcto...(Dia/Mes/Año)");
            }



            // busqueda solo de licitudes impresas
            DataSet ds = (new ClsLicitudFondos((objGeneral)Session["servidor"]))._ImpresionLicitudes("SO", txtImpCodSocio.Text, TxtFechaInicialImp.Text,
                                                                                            txtFechaFinalImp.Text, "I", ((objUsario)Session["usuarios"]).SCodSuc, "TS", out sPV_Error, out sError);
            if (sError.Length > 0 || sPV_Error.Length > 0)
            {
                OKMessageBox1.ShowMessage("Error:" + sError + "ErrorBD:" + sPV_Error);
                return;
            }
            if (ds.Tables[0].Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No existe información para imprimir");
                return;
            }
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\RepLicitud_" + "" + +DateTime.Now.Ticks + ".pdf";

            Document Doc = new Document(iTextSharp.text.PageSize.A4.Rotate());
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(10.0f, 10.0f, 60f, 30f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            writer.PageEvent = new PDFFooter();

            Doc.Open();

            #region PDF CABECERA
            try
            {
                Font LetTitulosPrin = FontFactory.GetFont(FontFactory.TIMES, 14, Font.BOLD);
                Font LetTitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font LetDetalle = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                //**************DATOS CABECERA************************
                PdfPTable DatCab = new PdfPTable(4);
                DatCab.WidthPercentage = 100;
                DatCab.TotalWidth = page.Width - 90;
                DatCab.LockedWidth = true;
                DatCab.HorizontalAlignment = 0;
                float[] widthstDatCred = new float[] { .1f, .5f, .1f, .2f };
                DatCab.SetWidths(widthstDatCred);
                DatCab.SpacingBefore = 10f;

                //---------------
                PdfPCell celd00 = new PdfPCell(new Phrase("REPORTE POR LICITUDES DE FONDOS IMPRESAS POR SOCIO ", LetTitulosPrin));
                celd00.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd00.HorizontalAlignment = Element.ALIGN_CENTER;
                celd00.Padding = 20f;
                celd00.Colspan = 10;
                DatCab.AddCell(celd00);

                PdfPCell celd01 = new PdfPCell(new Phrase("NRO.SOCIO : ", LetTitulos));
                celd01.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd01.HorizontalAlignment = Element.ALIGN_LEFT;
                celd01.Padding = 0.07f;
                DatCab.AddCell(celd01);

                PdfPCell celd02 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["codigo_socio"].ToString(), LetDetalle));
                celd02.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd02.HorizontalAlignment = Element.ALIGN_LEFT;
                celd02.Padding = 0.07f;
                DatCab.AddCell(celd02);

                PdfPCell celd03 = new PdfPCell(new Phrase("FECHA INICIAL : ", LetTitulos));
                celd03.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd03.HorizontalAlignment = Element.ALIGN_LEFT;
                celd03.Padding = 0.07f;
                DatCab.AddCell(celd03);

                PdfPCell celd04 = new PdfPCell(new Phrase(TxtFechaInicialImp.Text, LetDetalle));
                celd04.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd04.HorizontalAlignment = Element.ALIGN_LEFT;
                celd04.Padding = 0.07f;
                DatCab.AddCell(celd04);


                PdfPCell celd05 = new PdfPCell(new Phrase("NOMBRE : ", LetTitulos));
                celd05.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd05.HorizontalAlignment = Element.ALIGN_LEFT;
                celd05.Padding = 0.07f;
                DatCab.AddCell(celd05);

                PdfPCell celd06 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["nombre_socio"].ToString(), LetDetalle));
                celd06.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd06.HorizontalAlignment = Element.ALIGN_LEFT;
                celd06.Padding = 0.07f;
                DatCab.AddCell(celd06);

                PdfPCell celd07 = new PdfPCell(new Phrase("FECHA FINAL : ", LetTitulos));
                celd07.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd07.HorizontalAlignment = Element.ALIGN_LEFT;
                celd07.Padding = 0.07f;
                DatCab.AddCell(celd07);

                PdfPCell celd08 = new PdfPCell(new Phrase(txtFechaFinalImp.Text, LetDetalle));
                celd08.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd08.HorizontalAlignment = Element.ALIGN_LEFT;
                celd08.Padding = 0.07f;
                DatCab.AddCell(celd08);

                PdfPCell celd09 = new PdfPCell(new Phrase("ACTIVIDAD : ", LetTitulos));
                celd09.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd09.HorizontalAlignment = Element.ALIGN_LEFT;
                celd09.Padding = 0.07f;
                DatCab.AddCell(celd09);

                PdfPCell celd10 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["actividad_economica"].ToString(), LetDetalle));
                celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                celd10.Padding = 0.07f;
                celd10.Colspan = 3;
                DatCab.AddCell(celd10);

                Doc.Add(DatCab);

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

                OKMessageBox1.ShowMessage("Exception : LISTA LICITUD",
                "Ha ocurrido un error al momento de recuperar la Información" + "<br>" +
                                "Mensaje de Error: " + ex.Message + "<br>" +
                                "Número Línea: " + linea);
            }

            #endregion
            //detalle

            try
            {
                Font LetTitulos = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font LetDetalle = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                //**************DATOS CABECERA************************

                PdfPTable DatDetEn0 = new PdfPTable(10);
                DatDetEn0.WidthPercentage = 100;
                DatDetEn0.TotalWidth = page.Width - 90;
                //DatDetEn0.LockedWidth = true;
                DatDetEn0.HorizontalAlignment = 0;
                float[] widthstDatCred0 = new float[] { .05f, .1f, .1f, .1f, .15f, .1f, .1f, .1f, .1f, .1f };
                DatDetEn0.SetWidths(widthstDatCred0);
                DatDetEn0.SpacingBefore = 10f;

                PdfPTable DatDetEn = new PdfPTable(10);
                DatDetEn.WidthPercentage = 100;
                DatDetEn.TotalWidth = page.Width - 90;
                //DatDetEn.LockedWidth = true;
                DatDetEn.HorizontalAlignment = 0;
                float[] widthstDatCred = new float[] { .05f, .1f, .1f, .1f, .15f, .1f, .1f, .1f, .1f, .1f };
                DatDetEn.SetWidths(widthstDatCred);
                //DatDetEn.SpacingBefore = 10f;

                //---------------
                PdfPCell celd01 = new PdfPCell(new Phrase("\n\n\n\n\nNo\n\n\n\n", LetTitulos));
                celd01.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd01.HorizontalAlignment = Element.ALIGN_CENTER;
                celd01.Rowspan = 2;
                DatDetEn0.AddCell(celd01);

                PdfPCell celd02 = new PdfPCell(new Phrase("\n\n\n\n\nFECHA\n\n\n\n", LetTitulos));
                celd02.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd02.HorizontalAlignment = Element.ALIGN_CENTER;
                celd02.Rowspan = 2;
                DatDetEn0.AddCell(celd02);

                PdfPCell celd03 = new PdfPCell(new Phrase("\n\n\n\n\nAGENCIA\n\n\n\n", LetTitulos));
                celd03.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd03.HorizontalAlignment = Element.ALIGN_CENTER;
                celd03.Rowspan = 2;
                DatDetEn0.AddCell(celd03);

                PdfPCell celd04 = new PdfPCell(new Phrase("\n\n\n\n\nUSUARIO\n\n\n\n", LetTitulos));
                celd04.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd04.HorizontalAlignment = Element.ALIGN_CENTER;
                celd04.Rowspan = 2;
                DatDetEn0.AddCell(celd04);

                PdfPCell celd05 = new PdfPCell(new Phrase("\n\n\n\n\nDESRIPCIÓN TRANSACCIÓN\n\n\n\n", LetTitulos));
                celd05.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd05.HorizontalAlignment = Element.ALIGN_CENTER;
                celd05.Rowspan = 2;
                DatDetEn0.AddCell(celd05);

                PdfPCell celd06 = new PdfPCell(new Phrase("\n\n\n\n\nMONTO TRANSACCIÓN\n\n\n\n", LetTitulos));
                celd06.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd06.HorizontalAlignment = Element.ALIGN_CENTER;
                celd06.Rowspan = 2;
                DatDetEn0.AddCell(celd06);

                PdfPCell celd06a = new PdfPCell(new Phrase("\n\n\n\n\nMONTO ACUM. LICITUD\n\n\n\n", LetTitulos));
                celd06a.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd06a.HorizontalAlignment = Element.ALIGN_CENTER;
                celd06a.Rowspan = 2;
                DatDetEn0.AddCell(celd06a);

                PdfPCell celd07 = new PdfPCell(new Phrase("\n\n\n\n\nORIGEN FONDOS\n\n\n\n", LetTitulos));
                celd07.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd07.HorizontalAlignment = Element.ALIGN_CENTER;
                celd07.Rowspan = 2;
                DatDetEn0.AddCell(celd07);

                PdfPCell celd08 = new PdfPCell(new Phrase("\n\n\n\n\nDESTINO FONDOS\n\n\n\n", LetTitulos));
                celd08.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd08.HorizontalAlignment = Element.ALIGN_CENTER;
                celd08.Rowspan = 2;
                DatDetEn0.AddCell(celd08);

                PdfPCell celd09 = new PdfPCell(new Phrase("\n\n\n\n\nREGULARIZACIÓN ORIGEN FONDOS\n\n\n\n", LetTitulos));
                celd09.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd09.HorizontalAlignment = Element.ALIGN_CENTER;
                celd09.Rowspan  = 2;
                DatDetEn0.AddCell(celd09);


                Doc.Add(DatDetEn0);

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    //---------------
                    PdfPCell celd013 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["orden"].ToString(), LetDetalle));
                    celd013.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd013.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd013);

                    PdfPCell celd014 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["movi_fecha_impresion"].ToString(), LetDetalle));
                    celd014.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd014.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd014);

                    PdfPCell celd015 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["nombre_sucursal_imprime"].ToString(), LetDetalle));
                    celd015.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd015.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd015);

                    PdfPCell celd016 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["nombre_usuario_imprime"].ToString(), LetDetalle));
                    celd016.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd016.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd016);

                    PdfPCell celd017 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["descripcion_transaccion"].ToString(), LetDetalle));
                    celd017.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd017.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd017);

                    PdfPCell celd020 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[0].Rows[i]["valor_transaccion"].ToString()).ToString("#####0.00"), LetDetalle));
                    celd020.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd020.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd020);

                    PdfPCell celd021 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[0].Rows[i]["saldo_transa"].ToString()).ToString("#####0.00"), LetDetalle));
                    celd021.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd021.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd021);

                    PdfPCell celd022 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["origen_fondos"].ToString(), LetDetalle));
                    celd022.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd022.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd022);

                    PdfPCell celd023 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["destino_fondos"].ToString(), LetDetalle));
                    celd023.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd023.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd023);

                    PdfPCell celd024 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["regulacion"].ToString(), LetDetalle));
                    celd024.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd024.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd024);
                }

                Doc.Add(DatDetEn);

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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir encabezado detalle." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : IMPRIMIR ENCABEZADO DETALLE");
                return;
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

            OKMessageBox1.ShowMessage("Exception : REPORTE DE LICITUD DE FONDOS",
            "Ha ocurrido un error al momento de recuperar la Información" + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea);
        }

    }

    protected void btnImprimireExcel_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataTable dt = null;
        DateTime date;

        if (DateTime.TryParseExact(TxtFechaInicialImp.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
           System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinalImp.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
           System.Globalization.DateTimeStyles.None, out date))
        {
            if (Convert.ToDateTime(TxtFechaInicialImp.Text) > Convert.ToDateTime(txtFechaFinalImp.Text))
            {
                OKMessageBox1.ShowMessage("La fecha final no puede ser menor a la fecha Final");
                return;
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Una de las Fechas no Tiene el Formato Correcto...(Dia/Mes/Año)");
        }

        // busqueda solo de licitudes impresas
        DataSet ds = (new ClsLicitudFondos((objGeneral)Session["servidor"]))._ImpresionLicitudes("SO", txtImpCodSocio.Text, TxtFechaInicialImp.Text,
                                                                                        txtFechaFinalImp.Text, "I", ((objUsario)Session["usuarios"]).SCodSuc, "TS", out sPV_Error, out sError);
        if (sError.Length > 0 || sPV_Error.Length > 0)
        {
            OKMessageBox1.ShowMessage("Error:" + sError + "ErrorBD:" + sPV_Error);
            return;
        }
        if (ds.Tables[0].Rows.Count == 0)
        {
            OKMessageBox1.ShowMessage("No existe información para imprimir");
            return;
        }

        if (ds.Tables[0].Rows.Count == 0)
        {
            OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo Excel...", "REPORTE TRANSACCIONES");
            return;
        }

        ////para retirar los campos que no se necesitan
        ///

        DataSet dtA = new DataSet();
        DataTable dtExcel = new DataTable("InfoCredForSaras");
        dtA.Tables.Add(dtExcel);

        dtExcel.Columns.Add("FECHA");
        dtExcel.Columns.Add("AGENCIA");
        dtExcel.Columns.Add("USUARIO");
        dtExcel.Columns.Add("DESCRIPCION_TRANSACCION");
        dtExcel.Columns.Add("MONTO_TRANSACCION");
        dtExcel.Columns.Add("MONTO_ACU_TRANSACCION");
        dtExcel.Columns.Add("ORIGEN_FONDOS");
        dtExcel.Columns.Add("DESTINO_FONDOS");
        dtExcel.Columns.Add("REGULARIZACION_ORIGEN_FONDOS");

        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
        {
            DataRow dwA = dtExcel.NewRow();
            dwA["FECHA"] = ds.Tables[0].Rows[i]["MOVI_FECHA_IMPRESION"].ToString();
            dwA["AGENCIA"] = ds.Tables[0].Rows[i]["NOMBRE_SUCURSAL_IMPRIME"].ToString(); 
            dwA["USUARIO"] = ds.Tables[0].Rows[i]["NOMBRE_USUARIO_IMPRIME"].ToString();
            dwA["DESCRIPCION_TRANSACCION"] = ds.Tables[0].Rows[i]["DESCRIPCION_TRANSACCION"].ToString();
            dwA["MONTO_TRANSACCION"] = ds.Tables[0].Rows[i]["VALOR_TRANSACCION"].ToString();
            dwA["MONTO_ACU_TRANSACCION"] = ds.Tables[0].Rows[i]["SALDO_TRANSA"].ToString();
            dwA["ORIGEN_FONDOS"] = ds.Tables[0].Rows[i]["ORIGEN_FONDOS"].ToString();
            dwA["DESTINO_FONDOS"] = ds.Tables[0].Rows[i]["DESTINO_FONDOS"].ToString();
            dwA["REGULARIZACION_ORIGEN_FONDOS"] = ds.Tables[0].Rows[i]["regulacion"].ToString();

            dtExcel.Rows.Add(dwA);
        }

        
        
        dt = dtA.Tables[0];

      

        GenerarExcel(TxtFechaInicialImp.Text, txtFechaFinalImp.Text, "REPORTE DE LICITUD DE FONDOS", "LICITUD_FONDOS", "REPORTE_LICITUD_FONDOS",txtImpCodSocio.Text,txtFiltroImp.Text,"", dt, out sMensajeError, out sEtiqueta);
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
    private void GenerarExcel(string sFechaIncial, string sFechaFinal, string sTitulo, string sNombreHoja, string sNombreArchivoExcel,string sCodSocio, string sNombreSocio, string sActividad, DataTable dt, out string sMensajeErrorExcel, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeErrorExcel = "";

        try
        {
            string ruta = @"C:\REPORTES_LICITUDES_FONDOS";
            string sFile = "";

            Directory.CreateDirectory(ruta);

            var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add(sNombreHoja);

            int aux1 = 1;

            if (sTitulo.Length != 0)
            {
                worksheet.Cell("D" + aux1).SetValue(sTitulo).Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
                worksheet.Range("D" + aux1, "Q" + aux1).Merge();
                aux1++;
            }

            if (sCodSocio.Length != 0  && sFechaIncial.Length != 0)
            {
                worksheet.Cell("A" + aux1).SetValue("SOCIO NRO : " + sCodSocio).Style.Font.SetFontSize(12).Font.SetBold(true).Font.FontName = "Arial";
                worksheet.Range("A" + aux1, "C" + aux1).Merge();

                worksheet.Cell("E" + aux1).SetValue("Fecha inicial : " + sFechaIncial).Style.Font.SetFontSize(12).Font.SetBold(true).Font.FontName = "Arial";
                worksheet.Range("E" + aux1, "Q" + aux1).Merge();
                aux1++;
            }

            if (sNombreSocio.Length != 0)
            {
                worksheet.Cell("A" + aux1).SetValue("NOMBRE : " + sNombreSocio).Style.Font.SetFontSize(12).Font.SetBold(true).Font.FontName = "Arial";
                worksheet.Range("A" + aux1, "C" + aux1).Merge();

                worksheet.Cell("E" + aux1).SetValue("Fecha final : " + sFechaFinal).Style.Font.SetFontSize(12).Font.SetBold(true).Font.FontName = "Arial";
                worksheet.Range("E" + aux1, "Q" + aux1).Merge();
                aux1++;
            }

            if (sActividad.Length != 0)
            {
                worksheet.Cell("A" + aux1).SetValue("ACTIVIDAD : " + sActividad).Style.Font.SetFontSize(12).Font.SetBold(true).Font.FontName = "Arial";
                worksheet.Range("A" + aux1, "C" + aux1).Merge();
                aux1++;
            }
                     

           

            //*******************INSERTA EL ENCABEZADO***********************************
            string ColumnWidth;
            int CW = 0;
            int cab = 0;
            int Columnas1 = dt.Columns.Count;
            for (int k = 0; k < dt.Columns.Count; k++)
            {
                CW = k + 1;
                ColumnWidth = RetornaColumnName(CW);
                var Columnas = worksheet.Column(ColumnWidth).Width = dt.Columns[k].ToString().Length + 5;

                worksheet.Cell(aux1, 1 + k).SetValue(dt.Columns[k]).Style.Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                Border.SetOutsideBorder(XLBorderStyleValues.Thin).Fill.SetBackgroundColor(XLColor.Yellow).Font.FontName = "Cambria"; //FromHtml("#FFFF99")
                cab++;
            }

            worksheet.Cell("A" + (aux1 + 1)).Value = dt.AsEnumerable();

            workbook.SaveAs(@"" + ruta + "\\" + sNombreArchivoExcel + ".xlsx");
            sFile = @"" + ruta + "\\" + sNombreArchivoExcel + ".xlsx";

            Response.Redirect("~/printxls.aspx?archivo=" + ruta + "\\" + sNombreArchivoExcel + ".xlsx", false);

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

            sEtiqueta = "Exception : GENERAR ARCHIVO EXCEL";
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

    private string RetornaColumnName(int columnNumber)
    {
        int dividend = columnNumber;
        string columnName = String.Empty;
        int modulo;
        while (dividend > 0)
        {
            modulo = (dividend - 1) % 26;
            columnName = Convert.ToChar(65 + modulo).ToString() + columnName;
            dividend = (int)((dividend - modulo) / 26);
        }
        return columnName;

    }

}

