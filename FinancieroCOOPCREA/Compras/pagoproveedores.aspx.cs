using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosCompras;
using System.Data;
using System.Collections.Specialized;
using Neodynamic.SDK.Web;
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
using System.Net;
using CapaDeDatosContabilidad;
using CapaSPI;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sNumComprobante, sValorCancFac1, sObservacion1, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "M2_PAG_PROV";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(btnSIAnula_Click);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(btnSIDesmayoriza_Click);

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            pnlForma1.Style.Add("display", "none");
            pnlForma2.Style.Add("display", "none");
            pnlForma3.Style.Add("display", "none");
            pnlForma4.Style.Add("display", "none");
            txtBeneficiario.Style.Add("display", "none");

            FormasPago(out sMensajeError, out sEtiqueta);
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

            BancodPagoProveedor(out sMensajeError, out sEtiqueta);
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

            Sucursales(out sMensajeError, out sEtiqueta);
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

            ListaTipoIns(out sMensajeError, out sEtiqueta);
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

            CargarTipoCuentas(out sMensajeError, out sEtiqueta);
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

            grdPagoProveedores.Visible = true;
            grdListaPagos.Visible = false;
            btnBuscarProveedor.Enabled = true;
            btnAnular.Enabled = false;

            ImpComProv.Enabled = false;

            txtFechaContable.Text = System.DateTime.Now.ToString("dd/MM/yyy");

        }
    }

    r2d2 r = new r2d2();

    private void FormasPago(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsCompras((objGeneral)Session["servidor"])).CargarP_FORMA_PAGOS(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                if (dt.Tables[0].Rows.Count != 0)
                {
                    for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                    {
                        if (dt.Tables[0].Rows[i]["TIPO_DOC_CODIGO"].ToString() == "06")
                        {
                            dt.Tables[0].Rows.RemoveAt(i);
                        }
                    }

                    cmbFormaCancelar.DataTextField = "DESCRIPCION";
                    cmbFormaCancelar.DataValueField = "TIPO_DOC_CODIGO";
                    cmbFormaCancelar.DataSource = dt.Tables[0];
                    cmbFormaCancelar.DataBind();
                    cmbFormaCancelar_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiqueta = "MENSAJE";
                    sMensajeError = "No existe el listado de las Formas de Pago...";
                }
            }
            else
            {
                sEtiqueta = "ERROR : FORMAS PAGO";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : FORMAS PAGO";
            sMensajeError = "" + ex;
        }
    }

    private void BancodPagoProveedor(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dtB = (new clsCompras((objGeneral)Session["servidor"])).CargarP_BANCOS_PAGO_PROVEEEDOR(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                if (dtB.Tables[0].Rows.Count != 0)
                {
                    cmbBanco.DataTextField = "CUE_DESCRIPCION";
                    cmbBanco.DataValueField = "BAN_CODIGO";
                    cmbBanco.DataSource = dtB.Tables[0];
                    cmbBanco.DataBind();
                    ViewState.Add("banco", dtB.Tables[0]);
                    cmbBanco_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiqueta = "MENSAJE";
                    sMensajeError = "No existe el listado de Bancos...";
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTADO BANCOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTADO BANCOS";
            sMensajeError = "" + ex;
        }
    }

    private void Sucursales(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsAccesos((objGeneral)Session["servidor"])).CargarDatosSucursal(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                if (dt.Tables[0].Rows.Count != 0)
                {
                    ddlSucursal.DataTextField = "descripcion";
                    ddlSucursal.DataValueField = "codigo_sucursal";
                    ddlSucursal.DataSource = dt.Tables[0];
                    ddlSucursal.DataBind();
                    ddlSucursal.SelectedValue = "0";
                    txtCodigoSucursal.Text = ddlSucursal.SelectedValue;
                }
                else
                {
                    sEtiqueta = "MENSAJE";
                    sMensajeError = "No existe el listado de las Sucursales...";
                }
            }
            else
            {
                sEtiqueta = "ERROR : SUCURSALES";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : SUCURSALES";
            sMensajeError = "" + ex;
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
         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    private void ConfiguracionPagos(string sSucursalPago, string sTipoPago, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sMismaSucursal, sPV_Error;

        lblTituloGRD.Text = null;
        lblTituloGRDOFI.Text = null;

        grdOficinaAdministracion.DataSource = null;
        grdOficinaAdministracion.DataBind();

        grdOficinaPago.DataSource = null;
        grdOficinaPago.DataBind();

        try
        {
            DataSet dt = (new clsCompras((objGeneral)Session["servidor"])).ConfiguracionPagos(((objUsario)Session["usuarios"]).SCodSuc, sSucursalPago,
                                                                                              ((objUsario)Session["usuarios"]).SCodigoPer, sTipoPago,
                                                                                              out sMismaSucursal, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sMismaSucursal == "N")
                {
                    lblTituloGRD.Text = "Proceso Contable de Administración";
                    lblTituloGRDOFI.Text = "Proceso Contable Oficina Pago";

                    grdOficinaAdministracion.DataSource = dt.Tables[0];
                    grdOficinaAdministracion.DataBind();

                    grdOficinaPago.DataSource = dt.Tables[1];
                    grdOficinaPago.DataBind();
                }
                else
                {
                    lblTituloGRD.Text = "Afectación Contable";

                    grdOficinaAdministracion.DataSource = dt.Tables[0];
                    grdOficinaAdministracion.DataBind();
                }
                //cuando es N Dos cursores 
                // 1 procesos contable de administracion
                // 2 proceso contable oficina pago

                // cuando S
                // AFECTACION CONTABLE
            }
            else
            {
                sEtiqueta = "MENSAJE ERROR : CONFIGURACIÓN PAGOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : CONFIGURACIÓN PAGOS";
            sMensajeError = "" + ex;
        }
    }

    private void AsientosContables(string sNumeroPago, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sPV_Error;

        try
        {
            DataSet ds = (new clsCompras((objGeneral)Session["servidor"])).ListaAsientosContables(sNumeroPago, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                grdAsientosContables.DataSource = ds.Tables[0];
                grdAsientosContables.DataBind();
            }
            else
            {
                sEtiqueta = "MENSAJE ERROR : ASIENTOS CONTABLES";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : ASIENTOS CONTABLES";
            sMensajeError = "" + ex;
        }
    }

    private void DatosPagoProveedores()
    {
        string sPV_Error;
        try
        {
            DataSet ds = (new clsCompras((objGeneral)Session["servidor"])).DatosPagoProveedores(lblNumeroPago.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    cmbFormaCancelar.Enabled = false;
                    chkBeneficiario.Enabled = false;
                    txtCodigoProveedor.Enabled = false;
                    btnBuscarProveedor.Enabled = false;

                    txtCodigoProveedor.Text = ds.Tables[0].Rows[0]["PROV_CODIGO"].ToString();
                    lblProveedor.Text = ds.Tables[0].Rows[0]["PROVEEDOR"].ToString();
                    lblFechaPago.Text = ds.Tables[0].Rows[0]["FECHA_PAGO"].ToString();
                    lblCodigoUsuario.Text = ds.Tables[0].Rows[0]["CODIGO_USUARIO"].ToString();
                    lblNombreUsuario.Text = ds.Tables[0].Rows[0]["NOMBRE_USUARIO"].ToString();

                    lblEstadoAUX.Text = ds.Tables[0].Rows[0]["ESTADO"].ToString();

                    if (lblEstadoAUX.Text == "N")
                    {
                        lblEstadoPago.Text = "NORMAL";
                        lblEstadoPago.ForeColor = System.Drawing.Color.DarkGreen;
                    }

                    if (lblEstadoAUX.Text == "A")
                    {
                        lblEstadoPago.Text = "ANULADO";
                        lblEstadoPago.ForeColor = System.Drawing.Color.DarkRed;
                    }

                    cmbFormaCancelar.SelectedValue = ds.Tables[0].Rows[0]["FORMA_PAGO"].ToString();
                    cmbFormaCancelar_SelectedIndexChanged(null, null);


                    //***************FORMA DE PAGO CHEQUE/TRANS 01***************************
                    if (cmbFormaCancelar.SelectedValue == "01")
                    {
                        cmbBanco.SelectedValue = ds.Tables[2].Rows[0]["BAN_CODIGO"].ToString();
                        cmbBanco_SelectedIndexChanged(null, null);
                        lblCueCodigo.Text = ds.Tables[2].Rows[0]["CUENTA_CONTABLE"].ToString();
                        txtNumCheq.Text = ds.Tables[2].Rows[0]["NUMERO_CHEQUE"].ToString();
                        txtValor1.Text = ds.Tables[2].Rows[0]["VALOR_PAGO"].ToString();
                        txtObservacion1.Text = ds.Tables[2].Rows[0]["OBSERVACIONES"].ToString();
                    }



                    //***************FORMA DE PAGO CAJA CHICA 03***************************
                    if (cmbFormaCancelar.SelectedValue == "03")
                    {
                        ddlSucursal.Text = ds.Tables[2].Rows[0]["SUCURSAL_PAGO"].ToString();
                        ddlSucursal_SelectedIndexChanged(null, null);
                        txtValor2.Text = ds.Tables[2].Rows[0]["VALOR_PAGO"].ToString();
                        txtObservacion2.Text = ds.Tables[2].Rows[0]["OBSERVACIONES"].ToString();
                    }



                    //***************FORMA DE PAGO N/C AHORROS 04***************************
                    if (cmbFormaCancelar.SelectedValue == "04")
                    {
                        txtCuenta.Text = ds.Tables[2].Rows[0]["CUENTA_ACREDITA"].ToString();
                        lblNombreSocio.Text = ds.Tables[2].Rows[0]["NOMBRE_SOCIO"].ToString();
                        txtValor3.Text = ds.Tables[2].Rows[0]["VALOR_PAGO"].ToString();
                        txtObservacion3.Text = ds.Tables[2].Rows[0]["OBSERVACIONES"].ToString();
                    }



                    //***************FORMA DE COMPENSACIÓN 05***************************
                    if (cmbFormaCancelar.SelectedValue == "05")
                    {
                        ddlSucursal.Text = ds.Tables[2].Rows[0]["SUCURSAL_PAGO"].ToString();
                        ddlSucursal_SelectedIndexChanged(null, null);
                        txtNumCuentaPlan.Text = ds.Tables[2].Rows[0]["CUENTA_CONTABLE"].ToString();
                        cmdCargarCuenta_Click(null, null);
                        txtValor4.Text = ds.Tables[2].Rows[0]["VALOR_PAGO"].ToString();
                        txtObservacion4.Text = ds.Tables[2].Rows[0]["OBSERVACIONES"].ToString();
                    }

                    ImpComProv.Enabled = true;
                    cmdGrabar.Enabled = false;
                    btnAnular.Enabled = true;

                    grdPagoProveedores.Visible = false;
                    grdListaPagos.Visible = true;

                    grdListaPagos.DataSource = ds.Tables[0];
                    grdListaPagos.DataBind();

                    grdAsientosContables.DataSource = ds.Tables[1];
                    grdAsientosContables.DataBind();

                    pnlForma1.Enabled = false;
                    pnlForma2.Enabled = false;
                    pnlForma3.Enabled = false;
                    pnlForma4.Enabled = false;
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS PAGO PROVEEDORES", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS PAGO PROVEEDORES");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS PAGO PROVEEDORES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS PAGO PROVEEDORES");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS PAGO PROVEEDORES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS PAGO PROVEEDORES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnSIAnula_Click(object sender, EventArgs e)
    {
        string sPVError;
        try
        {
            if (lblNumeroPago.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede Anular debido a que no existe el Número de Pago...");
                return;
            }

            if (lblEstadoAUX.Text == "A")
            {
                OKMessageBox1.ShowMessage("El Pago se encuntra ANULADO.");
                return;
            }

            if ((new clsCompras((objGeneral)Session["servidor"])).AnularPagoProveedores(lblNumeroPago.Text, ((objUsario)Session["usuarios"]).SCodigoUser, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La Anulación del Pago se ha realizado Exitosamente.");
                    DatosPagoProveedores();
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ANULAR PAGO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ANULAR PAGO");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ANULAR PAGO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ANULAR PAGO");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ANULAR PAGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ANULAR PAGO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnSIDesmayoriza_Click(object sender, EventArgs e)
    {
        string sPV_Error;
        try
        {
            string sNumSiFallo, sNumFallo, sTotal;

            if (lblAsientoContableAnula.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el asiento contable.");
                return;
            }

            DataTable dt = new DataTable("comprobantes");
            dt.Columns.Add("documento");
            dt.Columns.Add("com_numero");
            dt.Columns.Add("com_fecha");
            dt.Columns.Add("com_estado");
            dt.Columns.Add("com_concepto");
            dt.Columns.Add("com_fuente");
            dt.Columns.Add("selecionado");
            dt.Columns.Add("mensaje");
            dt.Columns.Add("d");
            dt.Columns.Add("c");

            DataRow dw = dt.NewRow();
            dw["documento"] = "";
            dw["com_numero"] = lblAsientoContableAnula.Text;
            dw["com_fecha"] = "01/01/1900";
            dw["com_estado"] = "";
            dw["com_concepto"] = "";
            dw["com_fuente"] = "";
            dw["selecionado"] = "1";
            dw["mensaje"] = "";
            dw["d"] = "";
            dw["c"] = "";

            dt.Rows.Add(dw);

            if ((new clsComprobantes((objGeneral)Session["servidor"])).ActualizarEstadoComprobantes(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                    ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, "1",
                                                                                    ((objUsario)Session["usuarios"]).SCodigoUser, "P", ref dt, out sNumSiFallo, out sNumFallo,
                                                                                    out sTotal, out sPV_Error,out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La Desmayorización se ha realizado exitosamente.");
                }
                else
                {
                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DESMAYORIZAR", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DESMAYORIZAR");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DESMAYORIZAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DESMAYORIZAR");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CAMBIAR ESTADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CAMBIAR ESTADO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void preparaImpresionNeo()
    {
        if (WebClientPrint.ProcessPrintJob(Request))
        {
            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);
            string sUser = ((objUsario)Session["usuarios"]).SCodigoUser;
            //full path of the txt file to be printed
            string sIP = Request.UserHostAddress;
            string txtFilePath = r.pathTemp + @"temp\CertDepPf_" + sIP + ".doc";
            //create a temp file name for our txt file...
            string fileName = Guid.NewGuid().ToString("N") + System.IO.Path.GetExtension(txtFilePath);
            //Create a PrintFile object with the txt file
            PrintFile file = new PrintFile(txtFilePath, fileName);
            //Create a ClientPrintJob and send it back to the client!  
            ClientPrintJob cpj = new ClientPrintJob();
            //set file to print...
            //cpj.BinaryPrinterCommands = System.IO.File.ReadAllBytes(txtFilePath);//para imp.matriciales
            cpj.PrintFile = file;//para todas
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
        string sIP = Request.UserHostAddress;
        string fic = r.pathTemp + @"temp\CertDep_" + sIP + ".doc";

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
                Response.ContentType = "Application/doc";
                fic = "temp/" + "CertDep_" + sIP + ".doc";
                Response.Redirect(fic);
            }
            catch { }
        }
    }

    protected void cmdBuscarProveedor_Click(object sender, EventArgs e)
    {
        if (txtCodigoProveedor.Text.Trim().Length == 0)
            return;
        try
        {
            string sMensajeError, sEtiqueta;

            txtCuenta.Text = "";
            try
            {
                ddlTipoInsFinan.SelectedIndex = 0;
                ddlTipoInsFinan_SelectedIndexChanged(null, null);

                ddlInstitucion.SelectedIndex = 0;
                ddlInstitucion_SelectedIndexChanged(null, null);

                ddlTipCuentas.SelectedIndex = 0;
                ddlTipCuentas_SelectedIndexChanged(null, null);
            }
            catch(Exception ex)
            { }

            txtNumeroCuentaSPI.Text = null;
            txtNombreDuenoCtaInsFinan.Text = null;
            txtNroCedulaDueno.Text = null;

            DataSet dti = (new clsCompras((objGeneral)Session["servidor"])).cargarProveedor(txtCodigoProveedor.Text, "", "", out sError);
            if (sError.Length == 0)
            {
                if (dti.Tables[0].Rows[0]["TIPO_DOC_CODIGO"].ToString().Length != 0)
                {
                    if (dti.Tables[0].Rows[0]["TIPO_DOC_CODIGO"].ToString() != "06")//--Si es diferente de 06 que es SPI
                    {
                        cmbFormaCancelar.SelectedValue = dti.Tables[0].Rows[0]["TIPO_DOC_CODIGO"].ToString();
                        cmbFormaCancelar_SelectedIndexChanged(null, null);
                    }

                    if (cmbFormaCancelar.SelectedValue == "04" || cmbFormaCancelar.SelectedValue == "08")//***04 N/C AHORROS 08 DIRECTVOS
                    {
                        txtCuenta.Text = dti.Tables[0].Rows[0]["NUMERO_CUENTA"].ToString();
                        cmdBuscarSocio_Click(null, null);
                    }

                    if (dti.Tables[0].Rows[0]["TIPO_DOC_CODIGO"].ToString() == "06")//***SPI
                    {
                        ddlTipoInsFinan.SelectedValue = dti.Tables[0].Rows[0]["TIPO_INS_FINAN"].ToString();
                        ddlTipoInsFinan_SelectedIndexChanged(null, null);

                        ddlInstitucion.SelectedValue = dti.Tables[0].Rows[0]["CODIGO_INS_FINAN"].ToString();
                        ddlInstitucion_SelectedIndexChanged(null, null);

                        ddlTipCuentas.SelectedValue = dti.Tables[0].Rows[0]["TIPO_CUENTA"].ToString();
                        ddlTipCuentas_SelectedIndexChanged(null, null);

                        txtNumeroCuentaSPI.Text = dti.Tables[0].Rows[0]["NUMERO_CUENTA"].ToString();
                        txtNombreDuenoCtaInsFinan.Text = dti.Tables[0].Rows[0]["NOM_DUENIO_CUENTA"].ToString();
                        txtNroCedulaDueno.Text = dti.Tables[0].Rows[0]["NUM_ID_DUENIO"].ToString();
                        txtCuentaProveedor.Text = dti.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString();
                        lblRucProveedor.Text = dti.Tables[0].Rows[0]["PROV_NUMERO_IDENTIFICA"].ToString();

                        pnlForma1.Style.Add("display", "none");
                        pnlForma2.Style.Add("display", "none");
                        pnlForma3.Style.Add("display", "none");
                        pnlForma4.Style.Add("display", "none");
                        pnlSPI.Style.Add("display", "");

                        lblTituloGRD.Visible = true;
                        pnlGrdOfiAdministracion.Visible = true;

                        ConfiguracionPagos(((objUsario)Session["usuarios"]).SCodSuc, cmbFormaCancelar.SelectedValue, out sMensajeError, out sEtiqueta);
                        if (sError.Length != 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                        }

                        cmdGrabar.Enabled = false;
                        OKMessageBox1.ShowMessage("Por favor tiene que seleccionar otra forma de pago para continuar.");
                    }
                }

                lblProveedor.Text = dti.Tables[0].Rows[0]["PROV_NOMBRES_RAZON_SOC"].ToString();
                DataSet dtP = (new clsCompras((objGeneral)Session["servidor"])).CargarP_FACTURAS_PEND_PROVEEDOR(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, txtCodigoProveedor.Text, out sError);
                if (sError.Length == 0)
                {
                    grdPagoProveedores.DataSource = dtP.Tables[0];
                    grdPagoProveedores.DataBind();
                }
                else
                {
                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTADO DE FACTURAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTADO DE FACTURAS");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS DEL PROVEEDOR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS DEL PROVEEDOR");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch(Exception ex)
        {
            lblProveedor.Text = "No Existe el Proveedor o la informacion no esta actualizada";
        }
    }
    protected void chkSn_CheckedChanged(object sender, EventArgs e)
    {
        Decimal dValor = 0;
        for (int i = 0; i < grdPagoProveedores.Rows.Count; i++)
        {
            if (((CheckBox)grdPagoProveedores.Rows[i].FindControl("chkSn")).Checked)
            {
                dValor += Convert.ToDecimal(((Label)grdPagoProveedores.Rows[i].FindControl("lblSaldoPagarGRD")).Text);

                grdPagoProveedores.Rows[i].BackColor = System.Drawing.Color.Yellow;
            }
            else
            {
                grdPagoProveedores.Rows[i].BackColor = System.Drawing.Color.White;
            }
        }
        lblTotal.Text = dValor.ToString();
        txtValor1.Text = dValor.ToString();
        txtValor2.Text = dValor.ToString();
        txtValor3.Text = dValor.ToString();
        txtValor4.Text = dValor.ToString();
    }
    protected void cmbFormaCancelar_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        lblEtiSucursal.Visible = false;
        txtCodigoSucursal.Visible = false;
        ddlSucursal.SelectedValue = "0";
        txtCodigoSucursal.Text = ddlSucursal.SelectedValue;
        ddlSucursal.Visible = false;
        pnlGrdOfiAdministracion.Visible = false;
        pnlOfiPago.Visible = false;
        lblTituloGRD.Visible = false;
        lblTituloGRDOFI.Visible = false;

        lblEtiquetaPlancuenta.Visible = false;
        txtNumCuentaPlan.Visible = false;
        txtNumCuentaPlan.Text = null;
        btnBuscaPlanCuentas.Visible = false;
        lblNomCuentaPlan.Visible = false;
        lblNomCuentaPlan.Text = null;


        grdOficinaAdministracion.DataSource = null;
        grdOficinaAdministracion.DataBind();

        grdOficinaPago.DataSource = null;
        grdOficinaPago.DataBind();

        if (cmbFormaCancelar.SelectedValue == "01")//***CHEQUE/TRANSF.
        {
            pnlForma1.Style.Add("display", "");
            pnlForma2.Style.Add("display", "none");
            pnlForma3.Style.Add("display", "none");
            pnlForma4.Style.Add("display", "none");
            pnlSPI.Style.Add("display", "none");

            lblTituloGRD.Visible = true;
            pnlGrdOfiAdministracion.Visible = true;

            ConfiguracionPagos(((objUsario)Session["usuarios"]).SCodSuc, cmbFormaCancelar.SelectedValue, out sMensajeError, out sEtiqueta);
            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
        }
        if (cmbFormaCancelar.SelectedValue == "02")
        {
            pnlForma1.Style.Add("display", "none");
            pnlForma2.Style.Add("display", "");
            pnlForma3.Style.Add("display", "none");
            pnlForma4.Style.Add("display", "none");
            pnlSPI.Style.Add("display", "none");

            lblTituloGRD.Visible = true;
            pnlGrdOfiAdministracion.Visible = true;

            ConfiguracionPagos(((objUsario)Session["usuarios"]).SCodSuc, cmbFormaCancelar.SelectedValue, out sMensajeError, out sEtiqueta);
            if (sError.Length != 0)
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
        if (cmbFormaCancelar.SelectedValue == "03")//***CAJA CHICA
        {
            pnlForma1.Style.Add("display", "none");
            pnlForma2.Style.Add("display", "");
            pnlForma3.Style.Add("display", "none");
            pnlForma4.Style.Add("display", "none");
            pnlSPI.Style.Add("display", "none");

            lblEtiSucursal.Visible = true;
            txtCodigoSucursal.Visible = true;
            ddlSucursal.Visible = true;

            pnlGrdOfiAdministracion.Visible = true;
            pnlOfiPago.Visible = true;
            lblTituloGRD.Visible = true;
            lblTituloGRDOFI.Visible = true;

            ConfiguracionPagos(ddlSucursal.SelectedValue, cmbFormaCancelar.SelectedValue, out sMensajeError, out sEtiqueta);
            if (sError.Length != 0)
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
        if (cmbFormaCancelar.SelectedValue == "04")//***N/C AHORROS
        {
            pnlForma1.Style.Add("display", "none");
            pnlForma2.Style.Add("display", "none");
            pnlForma3.Style.Add("display", "");
            pnlForma4.Style.Add("display", "none");
            pnlSPI.Style.Add("display", "none");

            lblTituloGRD.Visible = true;
            pnlGrdOfiAdministracion.Visible = true;

            ConfiguracionPagos(((objUsario)Session["usuarios"]).SCodSuc, cmbFormaCancelar.SelectedValue, out sMensajeError, out sEtiqueta);
            if (sError.Length != 0)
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

        if (cmbFormaCancelar.SelectedValue == "05")//****COMPENSACION//****PLAN DE CUENTAS
        {
            pnlForma1.Style.Add("display", "none");
            pnlForma2.Style.Add("display", "none");
            pnlForma3.Style.Add("display", "none");
            pnlForma4.Style.Add("display", "");
            pnlSPI.Style.Add("display", "none");

            lblEtiSucursal.Visible = true;
            txtCodigoSucursal.Visible = true;
            ddlSucursal.Visible = true;

            pnlGrdOfiAdministracion.Visible = true;
            pnlOfiPago.Visible = true;
            lblTituloGRD.Visible = true;
            lblTituloGRDOFI.Visible = true;

            lblEtiquetaPlancuenta.Visible = true;
            txtNumCuentaPlan.Visible = true;
            btnBuscaPlanCuentas.Visible = true;
            lblNomCuentaPlan.Visible = true;


            ConfiguracionPagos(ddlSucursal.SelectedValue, cmbFormaCancelar.SelectedValue, out sMensajeError, out sEtiqueta);
            if (sError.Length != 0)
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

        if (cmbFormaCancelar.SelectedValue == "06")//****SPI
        {
            pnlForma1.Style.Add("display", "none");
            pnlForma2.Style.Add("display", "none");
            pnlForma3.Style.Add("display", "none");
            pnlForma4.Style.Add("display", "none");
            pnlSPI.Style.Add("display", "");

            lblTituloGRD.Visible = true;
            pnlGrdOfiAdministracion.Visible = true;

            ConfiguracionPagos(((objUsario)Session["usuarios"]).SCodSuc, cmbFormaCancelar.SelectedValue, out sMensajeError, out sEtiqueta);
            if (sError.Length != 0)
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

        if (cmbFormaCancelar.SelectedValue == "07")//****EGRESO DE CAJA
        {
            pnlForma1.Style.Add("display", "none");
            pnlForma2.Style.Add("display", "");
            pnlForma3.Style.Add("display", "none");
            pnlForma4.Style.Add("display", "none");
            pnlSPI.Style.Add("display", "none");

            lblEtiSucursal.Visible = true;
            txtCodigoSucursal.Visible = true;
            ddlSucursal.Visible = true;

            pnlGrdOfiAdministracion.Visible = true;
            pnlOfiPago.Visible = true;
            lblTituloGRD.Visible = true;
            lblTituloGRDOFI.Visible = true;

            ConfiguracionPagos(ddlSucursal.SelectedValue, cmbFormaCancelar.SelectedValue, out sMensajeError, out sEtiqueta);
            if (sError.Length != 0)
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

        if (cmbFormaCancelar.SelectedValue == "08")//****DIRECTIVOS
        {
            pnlForma1.Style.Add("display", "none");
            pnlForma2.Style.Add("display", "none");
            pnlForma3.Style.Add("display", "");
            pnlForma4.Style.Add("display", "none");
            pnlSPI.Style.Add("display", "none");

            lblTituloGRD.Visible = true;
            pnlGrdOfiAdministracion.Visible = true;

            ConfiguracionPagos(((objUsario)Session["usuarios"]).SCodSuc, cmbFormaCancelar.SelectedValue, out sMensajeError, out sEtiqueta);
            if (sError.Length != 0)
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


        if (cmbFormaCancelar.SelectedValue == "99")//****OTROS
        {
            pnlForma1.Style.Add("display", "none");
            pnlForma2.Style.Add("display", "none");
            pnlForma3.Style.Add("display", "none");
            pnlForma4.Style.Add("display", "");
            pnlSPI.Style.Add("display", "none");

            lblEtiSucursal.Visible = true;
            txtCodigoSucursal.Visible = true;
            ddlSucursal.Visible = true;

            pnlGrdOfiAdministracion.Visible = true;
            pnlOfiPago.Visible = true;
            lblTituloGRD.Visible = true;
            lblTituloGRDOFI.Visible = true;

            lblEtiquetaPlancuenta.Visible = true;
            txtNumCuentaPlan.Visible = true;
            btnBuscaPlanCuentas.Visible = true;
            lblNomCuentaPlan.Visible = true;


            ConfiguracionPagos(ddlSucursal.SelectedValue, cmbFormaCancelar.SelectedValue, out sMensajeError, out sEtiqueta);
            if (sError.Length != 0)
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
        cmdGrabar.Enabled = true;
    }
    protected void cmdBuscarSocio_Click(object sender, EventArgs e)
    {
        lblSocio.Text = "";
        if (txtCuenta.Text.Trim().Length == 0)
            return;
        try
        {
            DataSet dti = (new clsCompras((objGeneral)Session["servidor"])).CargarP_CUENTAS_SOCIOS_PROVEEEDOR(((objUsario)Session["usuarios"]).SCodigoEmp, txtCuenta.Text, "", out sError);
            lblNombreSocio.Text = dti.Tables[0].Rows[0]["NOMBRES"].ToString();
        }
        catch
        {
            lblSocio.Text = "No Existe el Proveedor";
        }
    }
    protected void cmdGrabar_Click(object sender, EventArgs e)
    {
        string sSucursalPago = "", sCuentaContable = "", sMensajeError, sEtiqueta;
        try
        {
            if (txtCodigoProveedor.Text.Length == 0 || lblProveedor.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se recuperado ningun Proveedor para realizar los Pagos...");
                return;
            }

            if (lblEstadoAUX.Text == "A")
            {
                OKMessageBox1.ShowMessage("No se puede Guardar el Pago porque se encuentra ANULADO.");
                return;
            }

            DataTable dt = new DataTable("facturas");
            dt.Columns.Add("Pv_Ccom_Documento");
            dt.Columns.Add("Pv_Num_factura_Cancela");
            dt.Columns.Add("Pn_ValorOriginalFactura");
            dt.Columns.Add("Pn_ValorSaldoFactura");

            string sNumFacCanc = "";

            for (int i = 0; i < grdPagoProveedores.Rows.Count; i++)
            {
                if (((CheckBox)grdPagoProveedores.Rows[i].FindControl("chkSn")).Checked)
                {
                    DataRow fila = dt.NewRow();
                    fila["Pv_Ccom_Documento"] = grdPagoProveedores.Rows[i].Cells[0].Text;
                    fila["Pv_Num_factura_Cancela"] = grdPagoProveedores.Rows[i].Cells[1].Text;
                    sNumFacCanc += fila["Pv_Num_factura_Cancela"] + "  ";
                    fila["Pn_ValorOriginalFactura"] = ((Label)grdPagoProveedores.Rows[i].FindControl("lblSaldo")).Text;
                    fila["Pn_ValorSaldoFactura"] = ((Label)grdPagoProveedores.Rows[i].FindControl("lblSaldoPagarGRD")).Text;  //grdPagoProveedores.Rows[i].Cells[8].Text;
                    dt.Rows.Add(fila);
                }
            }

            if (dt.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar por lo menos una Factura para realizar le Pago...");
                return;
            }

            sNumFacCanc = sNumFacCanc.Trim();
            string sValorCancFac = "", sObservacion = "";
            if (cmbFormaCancelar.SelectedValue == "01")//---CHEQUES
            {
                sValorCancFac = txtValor1.Text;
                sObservacion = txtObservacion1.Text;
                sSucursalPago = ((objUsario)Session["usuarios"]).SCodSuc;
                sCuentaContable = lblCueCodigo.Text;
                if (sCuentaContable.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que Ingresar la Cuenta Contable...");
                    return;
                }
            }
            if (cmbFormaCancelar.SelectedValue == "02")//---TRANSFERENCIA
            {
                sValorCancFac = txtValor2.Text;
                sObservacion = txtObservacion2.Text;
                sSucursalPago = ((objUsario)Session["usuarios"]).SCodSuc;
                sCuentaContable = ".";
            }
            if (cmbFormaCancelar.SelectedValue == "03" || cmbFormaCancelar.SelectedValue == "07")//---CAJA CHICA
            {
                sValorCancFac = txtValor2.Text;
                sObservacion = txtObservacion2.Text;
                sSucursalPago = ddlSucursal.SelectedValue;
                sCuentaContable = ".";
            }
            if (cmbFormaCancelar.SelectedValue == "04" || cmbFormaCancelar.SelectedValue == "08")//---NOTA DE CREDITO  ---DIRECTIVOS
            {
                sValorCancFac = txtValor3.Text;
                sObservacion = txtObservacion3.Text;
                sSucursalPago = ((objUsario)Session["usuarios"]).SCodSuc;
                sCuentaContable = ".";
            }

            if (cmbFormaCancelar.SelectedValue == "05" || cmbFormaCancelar.SelectedValue == "99")//---COMPENSACION  ---OTROS
            {
                sValorCancFac = txtValor4.Text;
                sObservacion = txtObservacion4.Text;
                sSucursalPago = ddlSucursal.SelectedValue;
                sCuentaContable = txtNumCuentaPlan.Text;

                if (sCuentaContable.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que Ingresar la Cuenta Contable...");
                    return;
                }
            }


            if (cmbFormaCancelar.SelectedValue == "06")//---SPI
            {
                sValorCancFac = txtValorSPI.Text;
                sObservacion = txtObsevacionesSPI.Text;
                sSucursalPago = ((objUsario)Session["usuarios"]).SCodSuc;
                sCuentaContable = ".";

                txtCuenta.Text = txtCuentaProveedor.Text;
            }


            string sBeneficiario = "";
            if (chkBeneficiario.Checked)
                sBeneficiario = txtBeneficiario.Text;
            else
                sBeneficiario = lblProveedor.Text;

            if (sBeneficiario.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar el Nombre del Proveedor o Beneficiario...");
                return;
            }

            if (sValorCancFac.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar el valor a Pagar...");
                return;
            }

            if (sSucursalPago.Length == 0)
            {
                OKMessageBox1.ShowMessage("No Exite el Código de la Sucursal de Pago...");
                return;
            }

            if (Convert.ToDecimal(sValorCancFac) > Convert.ToDecimal(lblTotal.Text))
            {
                OKMessageBox1.ShowMessage("El valor a Pagar no puede ser mayor al total de las Facturas Seleccionadas.<br>" +
                                           "Valor a Pagar:  " + sValorCancFac +
                                           "Total Facturas: " + lblTotal.Text);
                return;
            }

            string sValidaFecha = (new clsValidacion()).ValidaFecha("1", txtFechaContable.Text, "", out sMensajeError);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(txtFechaContable.Text, "VALIDA FECHA");
                return;
            }

            string sSecuencia, sPVError;
            Boolean ban = (new clsCompras((objGeneral)Session["servidor"])).grabarP_GRABA_PAGO_FACT_PROV(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                    ((objUsario)Session["usuarios"]).SCodigoUser, sNumFacCanc, sValorCancFac, cmbFormaCancelar.SelectedValue.ToString(), cmbBanco.SelectedValue.ToString(),
                                                                                    lblCueCodigo.Text, txtNumCheq.Text, sBeneficiario, txtCodigoProveedor.Text, txtNumCuenta.Text, cmbBanco.Text, lblTotal.Text, dt, sObservacion,
                                                                                    txtCuenta.Text, sSucursalPago, ((objUsario)Session["usuarios"]).SCodigoPer, sCuentaContable, lblProveedor.Text, lblNumeroPago.Text, txtFechaContable.Text,

                                                                                    lblRucProveedor.Text, txtNumeroCuentaSPI.Text, txtNombreDuenoCtaInsFinan.Text, txtCodInstitucion.Text, txtCodTipCuenta.Text, txtNroCedulaDueno.Text,
                                                                                    "01", "17", txtCodigoTipoInsFinan.Text,

                                                                                    out sNumComprobante, out sSecuencia, out sPVError, out sError);
            if (ban)
            {
                if (sError.Length == 0)
                {
                    if (sPVError.Length == 0)
                    {
                        lblNumeroPago.Text = sSecuencia;
                        OKMessageBox1.ShowMessage("Exitosamente Grabado con el Numero de Pago: " + sSecuencia);
                        DatosPagoProveedores();
                    }
                    else
                    {
                       
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR PAGO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR PAGO");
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
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR PAGO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR PAGO");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR PAGO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR PAGO");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR PAGO", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR PAGO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void cmbBanco_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dtB = (DataTable)ViewState["banco"];
        txtNumCuenta.Text = dtB.Rows[cmbBanco.SelectedIndex]["CUE_NUMERO"].ToString();
        lblCueCodigo.Text = dtB.Rows[cmbBanco.SelectedIndex]["CUE_CODIGO"].ToString();
    }
    protected void chkBeneficiario_CheckedChanged(object sender, EventArgs e)
    {
        if (chkBeneficiario.Checked)
            txtBeneficiario.Style.Add("display", "");
        else
            txtBeneficiario.Style.Add("display", "none");
    }

    void ImprimirPDF()
    {
        try
        {
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\CompCobroFactura_" + sIP + ".pdf";

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string pdfpath = Server.MapPath("PDFs");

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");


            Doc.SetMargins(10.0f, 10.0f, 10.0f, 10f);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));

            Doc.Open();

            PdfContentByte cb = writer.DirectContent;


            //*****************DATOS EMPRESA**********************
            try
            {
                Font TituloNomEmpresa = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
                Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);

                PdfPTable tcab = new PdfPTable(1);
                tcab.WidthPercentage = 100;
                tcab.TotalWidth = page.Width - 120;
                tcab.HorizontalAlignment = 0;
                float[] widthstcab = new float[] { .3f };
                tcab.SetWidths(widthstcab);
                tcab.SpacingBefore = 10f;

                PdfPCell celd1 = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp, TituloNomEmpresa));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_CENTER;
                tcab.AddCell(celd1);

                PdfPCell celd2 = new PdfPCell(new Phrase("Oficina: " + ((objUsario)Session["usuarios"]).SNomAge, letravalor));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                tcab.AddCell(celd2);

                PdfPCell celd3 = new PdfPCell(new Phrase("Nro. de Pago: " + lblNumeroPago.Text, letravalor));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_CENTER;
                tcab.AddCell(celd3);

                Doc.Add(tcab);
            }
            catch (Exception ex)
            {
           
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS EMPRESA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS EMPRESA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //*****************FIN DATOS EMPRESA**********************


            //*****************DATOS CABECERA**********************
            try
            {
                Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font letras = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                PdfPTable tcab1 = new PdfPTable(6);
                tcab1.WidthPercentage = 100;
                tcab1.TotalWidth = page.Width - 120;
                tcab1.HorizontalAlignment = 0;
                float[] widthstcab1 = new float[] { .1f, .3f, .2f, .2f, .1f, .1f };
                tcab1.SetWidths(widthstcab1);
                tcab1.SpacingBefore = 10f;

                PdfPCell celd1 = new PdfPCell(new Phrase("Proveedor: ", Subtitulos));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd1);

                PdfPCell celd2 = new PdfPCell(new Phrase(txtCodigoProveedor.Text + " " + lblProveedor.Text, letras));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd2);

                PdfPCell celd3 = new PdfPCell(new Phrase("Fecha Transacción: ", Subtitulos));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd3);

                PdfPCell celd4 = new PdfPCell(new Phrase(lblFechaPago.Text, Subtitulos));
                celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd4);

                PdfPCell celd5 = new PdfPCell(new Phrase("Estado: ", Subtitulos));
                celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd5);

                PdfPCell celd6 = new PdfPCell(new Phrase(lblEstadoPago.Text, Subtitulos));
                celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd6);

                //---------------------------------------------------

                if (chkBeneficiario.Checked == true)
                {
                    PdfPCell celd7 = new PdfPCell(new Phrase("Beneficiario: ", Subtitulos));
                    celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                    tcab1.AddCell(celd7);

                    PdfPCell celd8 = new PdfPCell(new Phrase(txtBeneficiario.Text, letras));
                    celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                    tcab1.AddCell(celd8);

                    PdfPCell celd9 = new PdfPCell(new Phrase("", Subtitulos));
                    celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9.HorizontalAlignment = Element.ALIGN_LEFT;
                    tcab1.AddCell(celd9);

                    PdfPCell celd10 = new PdfPCell(new Phrase("", letras));
                    celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                    tcab1.AddCell(celd10);

                    PdfPCell celd11 = new PdfPCell(new Phrase("", Subtitulos));
                    celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd11.HorizontalAlignment = Element.ALIGN_LEFT;
                    tcab1.AddCell(celd9);

                    PdfPCell celd12 = new PdfPCell(new Phrase("", letras));
                    celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                    tcab1.AddCell(celd12);
                }
                Doc.Add(tcab1);
            }
            catch (Exception ex)
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS EMPRESA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS EMPRESA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //*****************FIN DATOS CABECERA**********************


            //*****************DATOS FORMAS PAGO**********************IMP AQUI
            if (cmbFormaCancelar.SelectedValue == "01")//---CHEQUE/TRANSF.
            {
                try
                {
                    Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                    Font letras = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                    PdfPTable tFormPago = new PdfPTable(6);
                    tFormPago.WidthPercentage = 100;
                    tFormPago.TotalWidth = page.Width - 120;
                    tFormPago.HorizontalAlignment = 0;
                    float[] widthstFormPago = new float[] { .2f, .3f, .1f, .3f, .2f, .2f, };
                    tFormPago.SetWidths(widthstFormPago);
                    tFormPago.SpacingBefore = 10f;

                    PdfPCell celd1 = new PdfPCell(new Phrase("Forma de Pago: ", Subtitulos));
                    celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago.AddCell(celd1);

                    PdfPCell celd2 = new PdfPCell(new Phrase(cmbFormaCancelar.SelectedValue + " " + cmbFormaCancelar.SelectedItem, letras));
                    celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago.AddCell(celd2);

                    PdfPCell celd3 = new PdfPCell(new Phrase("Banco: ", Subtitulos));
                    celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago.AddCell(celd3);

                    PdfPCell celd4 = new PdfPCell(new Phrase(lblCueCodigo.Text + " " + cmbBanco.SelectedItem, letras));
                    celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago.AddCell(celd4);

                    PdfPCell celd5 = new PdfPCell(new Phrase("Cuenta: ", Subtitulos));
                    celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd5.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago.AddCell(celd5);

                    PdfPCell celd6 = new PdfPCell(new Phrase(txtNumCuenta.Text, letras));
                    celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago.AddCell(celd6);

                    //-------------------------------------------------------

                    PdfPCell celd7 = new PdfPCell(new Phrase("Número Documento: ", Subtitulos));
                    celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago.AddCell(celd7);

                    PdfPCell celd8 = new PdfPCell(new Phrase(txtNumCheq.Text, letras));
                    celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago.AddCell(celd8);

                    PdfPCell celd9 = new PdfPCell(new Phrase("Valor: ", Subtitulos));
                    celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago.AddCell(celd9);

                    PdfPCell celd10 = new PdfPCell(new Phrase(txtValor1.Text, letras));
                    celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago.AddCell(celd10);

                    PdfPCell celd11 = new PdfPCell(new Phrase("Observaciones: ", Subtitulos));
                    celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd11.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago.AddCell(celd11);

                    PdfPCell celd12 = new PdfPCell(new Phrase(txtObservacion1.Text + "\n\n\n", letras));
                    celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago.AddCell(celd12);

                    Doc.Add(tFormPago);

                }
                catch (Exception ex)
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : FORMA DE PAGO CHEQUE/TRANSF.", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : FORMA DE PAGO CHEQUE/TRANSF.");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }

            if (cmbFormaCancelar.SelectedValue == "03" || cmbFormaCancelar.SelectedValue == "07")//---CAJA CHICA
            {
                try
                {
                    Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                    Font letras = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                    PdfPTable tFormPago03 = new PdfPTable(6);
                    tFormPago03.WidthPercentage = 100;
                    tFormPago03.TotalWidth = page.Width - 120;
                    tFormPago03.HorizontalAlignment = 0;
                    float[] widthstFormPago = new float[] { .2f, .3f, .1f, .3f, .1f, .1f, };
                    tFormPago03.SetWidths(widthstFormPago);
                    tFormPago03.SpacingBefore = 10f;

                    PdfPCell celd1 = new PdfPCell(new Phrase("Forma de Pago: ", Subtitulos));
                    celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago03.AddCell(celd1);

                    PdfPCell celd2 = new PdfPCell(new Phrase(cmbFormaCancelar.SelectedValue + " " + cmbFormaCancelar.SelectedItem, letras));
                    celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago03.AddCell(celd2);

                    PdfPCell celd3 = new PdfPCell(new Phrase("Sucursal: ", Subtitulos));
                    celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago03.AddCell(celd3);

                    PdfPCell celd4 = new PdfPCell(new Phrase(txtCodigoSucursal.Text + " " + ddlSucursal.SelectedItem, letras));
                    celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago03.AddCell(celd4);

                    PdfPCell celd5 = new PdfPCell(new Phrase("Valor: ", Subtitulos));
                    celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd5.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago03.AddCell(celd5);

                    PdfPCell celd6 = new PdfPCell(new Phrase(txtValor2.Text, letras));
                    celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago03.AddCell(celd6);

                    //-------------------------------------------------------

                    PdfPCell celd7 = new PdfPCell(new Phrase("Observaciones:  ", Subtitulos));
                    celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago03.AddCell(celd7);

                    PdfPCell celd8 = new PdfPCell(new Phrase(txtObservacion2.Text + "\n\n\n", letras));
                    celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd8.Colspan = 2;
                    tFormPago03.AddCell(celd8);

                    PdfPCell celd10 = new PdfPCell(new Phrase("", letras));
                    celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago03.AddCell(celd10);

                    PdfPCell celd11 = new PdfPCell(new Phrase("", Subtitulos));
                    celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd11.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago03.AddCell(celd11);

                    PdfPCell celd12 = new PdfPCell(new Phrase("", letras));
                    celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago03.AddCell(celd12);

                    Doc.Add(tFormPago03);

                }
                catch (Exception ex)
                {
                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : FORMA DE PAGO CAJA CHICA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : FORMA DE PAGO CAJA CHICA");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }


            if (cmbFormaCancelar.SelectedValue == "04" || cmbFormaCancelar.SelectedValue == "08")//---NOTA DE CREDITO  ---DIRECTIVOS
            {
                try
                {
                    Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                    Font letras = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                    PdfPTable tFormPago04 = new PdfPTable(6);
                    tFormPago04.WidthPercentage = 100;
                    tFormPago04.TotalWidth = page.Width - 120;
                    tFormPago04.HorizontalAlignment = 0;
                    float[] widthstFormPago = new float[] { .2f, .2f, .2f, .1f, .1f, .4f, };
                    tFormPago04.SetWidths(widthstFormPago);
                    tFormPago04.SpacingBefore = 10f;

                    PdfPCell celd1 = new PdfPCell(new Phrase("Forma de Pago: ", Subtitulos));
                    celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago04.AddCell(celd1);

                    PdfPCell celd2 = new PdfPCell(new Phrase(cmbFormaCancelar.SelectedValue + " " + cmbFormaCancelar.SelectedItem, letras));
                    celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago04.AddCell(celd2);

                    PdfPCell celd3 = new PdfPCell(new Phrase("Cuenta Acredita: ", Subtitulos));
                    celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago04.AddCell(celd3);

                    PdfPCell celd4 = new PdfPCell(new Phrase(txtCuenta.Text, letras));
                    celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago04.AddCell(celd4);

                    PdfPCell celd5 = new PdfPCell(new Phrase("Socio: ", Subtitulos));
                    celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd5.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago04.AddCell(celd5);

                    PdfPCell celd6 = new PdfPCell(new Phrase(lblNombreSocio.Text, letras));
                    celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago04.AddCell(celd6);

                    //-------------------------------------------------------

                    PdfPCell celd7 = new PdfPCell(new Phrase("Valor: ", Subtitulos));
                    celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago04.AddCell(celd7);

                    PdfPCell celd8 = new PdfPCell(new Phrase(txtValor3.Text, letras));
                    celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago04.AddCell(celd8);

                    PdfPCell celd9 = new PdfPCell(new Phrase("Observaciones: ", Subtitulos));
                    celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago04.AddCell(celd9);

                    PdfPCell celd10 = new PdfPCell(new Phrase(txtObservacion3.Text + "\n\n\n", letras));
                    celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd10.Colspan = 3;
                    tFormPago04.AddCell(celd10);

                    Doc.Add(tFormPago04);

                }
                catch (Exception ex)
                {
                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : FORMA DE PAGO N/C AHORROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : FORMA DE PAGO N/C AHORROS");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }


            if (cmbFormaCancelar.SelectedValue == "06")//---SPI
            {
                try
                {
                    Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                    Font letras = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                    PdfPTable tFormPago04 = new PdfPTable(6);
                    tFormPago04.WidthPercentage = 100;
                    tFormPago04.TotalWidth = page.Width - 120;
                    tFormPago04.HorizontalAlignment = 0;
                    float[] widthstFormPago = new float[] { .2f, .2f, .2f, .2f, .2f, .4f, };
                    tFormPago04.SetWidths(widthstFormPago);
                    tFormPago04.SpacingBefore = 10f;

                    PdfPCell celd1 = new PdfPCell(new Phrase("Forma de Pago: ", Subtitulos));
                    celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago04.AddCell(celd1);

                    PdfPCell celd2 = new PdfPCell(new Phrase(cmbFormaCancelar.SelectedValue + " " + cmbFormaCancelar.SelectedItem, letras));
                    celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago04.AddCell(celd2);

                    PdfPCell celd3 = new PdfPCell(new Phrase("Tipo Inf.Finan.: ", Subtitulos));
                    celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago04.AddCell(celd3);

                    PdfPCell celd4 = new PdfPCell(new Phrase(txtCodigoTipoInsFinan.Text + " " + ddlTipoInsFinan.SelectedItem, letras));
                    celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago04.AddCell(celd4);

                    PdfPCell celd5 = new PdfPCell(new Phrase("Ins. Financiera: ", Subtitulos));
                    celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd5.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago04.AddCell(celd5);

                    PdfPCell celd6 = new PdfPCell(new Phrase(txtCodInstitucion.Text + " " + ddlInstitucion.SelectedItem, letras));
                    celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago04.AddCell(celd6);

                    //-------------------------------------------------------

                    PdfPCell celd7 = new PdfPCell(new Phrase("Tipo Cuenta: ", Subtitulos));
                    celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago04.AddCell(celd7);

                    PdfPCell celd8 = new PdfPCell(new Phrase(txtCodTipCuenta.Text + " " + ddlTipCuentas.SelectedItem, letras));
                    celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago04.AddCell(celd8);

                    PdfPCell celd9 = new PdfPCell(new Phrase("Cuenta: ", Subtitulos));
                    celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago04.AddCell(celd9);

                    PdfPCell celd10 = new PdfPCell(new Phrase(txtNumeroCuentaSPI.Text + "\n\n\n", letras));
                    celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago04.AddCell(celd10);

                    PdfPCell celd11 = new PdfPCell(new Phrase("Nombre Dueño Cta: ", Subtitulos));
                    celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd11.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago04.AddCell(celd11);

                    PdfPCell celd12 = new PdfPCell(new Phrase(txtNombreDuenoCtaInsFinan.Text + "\n\n\n", letras));
                    celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago04.AddCell(celd12);

                    //-------------------------------------------------------

                    PdfPCell celd13 = new PdfPCell(new Phrase("Nro. Cédula: ", Subtitulos));
                    celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd13.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago04.AddCell(celd13);

                    PdfPCell celd14 = new PdfPCell(new Phrase(txtNroCedulaDueno.Text + " " + ddlTipCuentas.SelectedItem, letras));
                    celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd14.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago04.AddCell(celd14);

                    PdfPCell celd15 = new PdfPCell(new Phrase("Valor:", Subtitulos));
                    celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd15.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago04.AddCell(celd15);

                    PdfPCell celd16 = new PdfPCell(new Phrase(txtValorSPI.Text + "\n\n\n", letras));
                    celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago04.AddCell(celd16);

                    PdfPCell celd17 = new PdfPCell(new Phrase("Observaciones: ", Subtitulos));
                    celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd17.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago04.AddCell(celd17);

                    PdfPCell celd18 = new PdfPCell(new Phrase(txtObsevacionesSPI.Text + "\n\n\n", letras));
                    celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd18.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago04.AddCell(celd18);

                    Doc.Add(tFormPago04);

                }
                catch (Exception ex)
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : FORMA DE PAGO N/C AHORROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : FORMA DE PAGO N/C AHORROS");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }

            if (cmbFormaCancelar.SelectedValue == "05" || cmbFormaCancelar.SelectedValue == "99")//---COMPENSACION  ---OTROS
            {
                try
                {
                    Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                    Font letras = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                    PdfPTable tFormPago05 = new PdfPTable(6);
                    tFormPago05.WidthPercentage = 100;
                    tFormPago05.TotalWidth = page.Width - 120;
                    tFormPago05.HorizontalAlignment = 0;
                    float[] widthstFormPago05 = new float[] { .2f, .3f, .2f, .2f, .1f, .4f, };
                    tFormPago05.SetWidths(widthstFormPago05);
                    tFormPago05.SpacingBefore = 10f;

                    PdfPCell celd1 = new PdfPCell(new Phrase("Forma de Pago: ", Subtitulos));
                    celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago05.AddCell(celd1);

                    PdfPCell celd2 = new PdfPCell(new Phrase(cmbFormaCancelar.SelectedValue + " " + cmbFormaCancelar.SelectedItem, letras));
                    celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago05.AddCell(celd2);

                    PdfPCell celd3 = new PdfPCell(new Phrase("Sucursal: ", Subtitulos));
                    celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago05.AddCell(celd3);

                    PdfPCell celd4 = new PdfPCell(new Phrase(txtCodigoSucursal.Text + " " + ddlSucursal.SelectedItem, letras));
                    celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago05.AddCell(celd4);

                    PdfPCell celd5 = new PdfPCell(new Phrase("Cuenta: ", Subtitulos));
                    celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd5.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago05.AddCell(celd5);

                    PdfPCell celd6 = new PdfPCell(new Phrase(txtNumCuentaPlan.Text + " " + lblNomCuentaPlan.Text, letras));
                    celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago05.AddCell(celd6);

                    //-------------------------------------------------------

                    PdfPCell celd7 = new PdfPCell(new Phrase("Valor: ", Subtitulos));
                    celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago05.AddCell(celd7);

                    PdfPCell celd8 = new PdfPCell(new Phrase(txtValor4.Text, letras));
                    celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago05.AddCell(celd8);

                    PdfPCell celd9 = new PdfPCell(new Phrase("Observaciones: ", Subtitulos));
                    celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFormPago05.AddCell(celd9);

                    PdfPCell celd10 = new PdfPCell(new Phrase(txtObservacion4.Text + "\n\n\n", letras));
                    celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd10.Colspan = 3;
                    tFormPago05.AddCell(celd10);

                    Doc.Add(tFormPago05);

                }
                catch (Exception ex)
                {
                  
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : FORMA DE PAGO COMPENSACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : FORMA DE PAGO COMPENSACION");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            //*****************FIN DATOS FORMAS PAGO**********************


            //************************DETALLE PAGO PREOVEEDORES********************
            try
            {
                Font SubtitulosCabDet = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);

                PdfPTable tDetPago = new PdfPTable(6);
                tDetPago.WidthPercentage = 100;
                tDetPago.TotalWidth = page.Width - 90;
                tDetPago.HorizontalAlignment = 0;
                float[] widthstDetPago = new float[] { .1f, .1f, .1f, .07f, .1f, .1f };
                tDetPago.SetWidths(widthstDetPago);

                PdfPCell celdDet1 = new PdfPCell(new Phrase("# Compra" + "\n", SubtitulosCabDet));
                celdDet1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdDet1.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetPago.AddCell(celdDet1);

                PdfPCell celdDet2 = new PdfPCell(new Phrase("Cod.Sucur." + "\n", SubtitulosCabDet));
                celdDet2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdDet2.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetPago.AddCell(celdDet2);

                PdfPCell celdDet3 = new PdfPCell(new Phrase("Fecha Pago" + "\n", SubtitulosCabDet));
                celdDet3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdDet3.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetPago.AddCell(celdDet3);

                PdfPCell celdDet4 = new PdfPCell(new Phrase("# Pago" + "\n", SubtitulosCabDet));
                celdDet4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdDet4.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetPago.AddCell(celdDet4);

                PdfPCell celdDet5 = new PdfPCell(new Phrase("Factura" + "\n", SubtitulosCabDet));
                celdDet5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdDet5.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetPago.AddCell(celdDet5);

                PdfPCell celdDet6 = new PdfPCell(new Phrase("Valor Pagado" + "\n", SubtitulosCabDet));
                celdDet6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdDet6.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetPago.AddCell(celdDet6);

                Doc.Add(tDetPago);
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLE ETIQUETA PAGO PROVEEDORES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLE ETIQUETA PAGO PROVEEDORES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //************************FIN DETALLE PAGO PREOVEEDORES********************

            PdfPTable tRecuadro = new PdfPTable(1);
            tRecuadro.WidthPercentage = 100;
            tRecuadro.TotalWidth = page.Width - 90;
            float[] widthstRecuadro = new float[] { .4f, };
            tRecuadro.SetWidths(widthstRecuadro);


            //**********************************INFORMACION DETALLE PAGO PROVEEDORES****************************
            try
            {
                Font LetraContenido = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);

                PdfPTable tDetInfo = new PdfPTable(6);
                tDetInfo.WidthPercentage = 100;
                tDetInfo.TotalWidth = page.Width - 90;
                tDetInfo.HorizontalAlignment = 0;
                float[] widthstDetInfo = new float[] { .1f, .1f, .1f, .07f, .1f, .1f };
                tDetInfo.SetWidths(widthstDetInfo);

                for (int i = 0; i < grdListaPagos.Rows.Count; i++)
                {
                    PdfPCell celd1Det = new PdfPCell(new Phrase(((Label)grdListaPagos.Rows[i].FindControl("lblNumeroCompraGRDLSTPAG")).Text, LetraContenido));
                    celd1Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetInfo.AddCell(celd1Det);

                    PdfPCell celd2Det = new PdfPCell(new Phrase(((Label)grdListaPagos.Rows[i].FindControl("lblCodigoSucursalGRDLSTPAG")).Text, LetraContenido));
                    celd2Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2Det.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetInfo.AddCell(celd2Det);

                    PdfPCell celd3Det = new PdfPCell(new Phrase(((Label)grdListaPagos.Rows[i].FindControl("lblFechaPagoGRDLSTPAG")).Text, LetraContenido));
                    celd3Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd3Det.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetInfo.AddCell(celd3Det);

                    PdfPCell celd4Det = new PdfPCell(new Phrase(((Label)grdListaPagos.Rows[i].FindControl("lblNumeroPagoGRDLSTPAG")).Text, LetraContenido));
                    celd4Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd4Det.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetInfo.AddCell(celd4Det);

                    PdfPCell celd5Det = new PdfPCell(new Phrase(((Label)grdListaPagos.Rows[i].FindControl("lblNumeroFacturaGRDLSTPAG")).Text, LetraContenido));
                    celd5Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd5Det.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetInfo.AddCell(celd5Det);

                    PdfPCell celd5CueCod1 = new PdfPCell(new Phrase(((Label)grdListaPagos.Rows[i].FindControl("lblValorPagadoGRDLSTPAG")).Text, LetraContenido));
                    celd5CueCod1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd5CueCod1.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInfo.AddCell(celd5CueCod1);
                }

                PdfPCell celda = new PdfPCell((tDetInfo));
                celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celda.HorizontalAlignment = Element.ALIGN_CENTER;
                celda.BorderWidth = 1f;
                tRecuadro.AddCell(celda);

                Doc.Add(tRecuadro);

            }
            catch (Exception ex)
            {
                Doc.Close();
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLE DATOS PAGO PROVEEDORES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLE DATOS PAGO PROVEEDORES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //**********************************FIN INFORMACION DETALLE PAGO PROVEEDORES****************************


            //************************************FIRMAS******************************************
            try
            {
                Font LetraFirmas = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);

                PdfPTable tFirmas = new PdfPTable(3);
                tFirmas.WidthPercentage = 100;
                tFirmas.TotalWidth = page.Width - 120;
                tFirmas.HorizontalAlignment = 0;
                float[] widthstFirmas = new float[] { .2f, .2f, .2f };
                tFirmas.SetWidths(widthstFirmas);
                tFirmas.SpacingBefore = 10f;

                PdfPCell celdFirm1 = new PdfPCell(new Phrase("\n\n" + "___________________________", LetraFirmas));
                celdFirm1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFirm1.HorizontalAlignment = Element.ALIGN_CENTER;
                tFirmas.AddCell(celdFirm1);

                PdfPCell celdFirm2 = new PdfPCell(new Phrase("\n\n" + "___________________________", LetraFirmas));
                celdFirm2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFirm2.HorizontalAlignment = Element.ALIGN_CENTER;
                tFirmas.AddCell(celdFirm2);

                PdfPCell celdFirm3 = new PdfPCell(new Phrase("\n\n" + "___________________________", LetraFirmas));
                celdFirm3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFirm3.HorizontalAlignment = Element.ALIGN_CENTER;
                tFirmas.AddCell(celdFirm3);

                /*PdfPCell celdFirm4 = new PdfPCell(new Phrase("\n\n" + "___________________________", LetraFirmas));
                celdFirm4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFirm4.HorizontalAlignment = Element.ALIGN_LEFT;
                tFirmas.AddCell(celdFirm4);*/

                //------------------------------------------------------------

                PdfPCell celdFirm5 = new PdfPCell(new Phrase("Elaborado " + "\n\n" +
                                                              lblNombreUsuario.Text, LetraFirmas));
                celdFirm5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFirm5.HorizontalAlignment = Element.ALIGN_CENTER;
                tFirmas.AddCell(celdFirm5);

                PdfPCell celdFirm6 = new PdfPCell(new Phrase("Aprobado", LetraFirmas));
                celdFirm6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFirm6.HorizontalAlignment = Element.ALIGN_CENTER;
                tFirmas.AddCell(celdFirm6);

                PdfPCell celdFirm7 = new PdfPCell(new Phrase("Beneficiario" + "\n\n" +
                                                              txtBeneficiario.Text, LetraFirmas));
                celdFirm7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFirm7.HorizontalAlignment = Element.ALIGN_CENTER;
                tFirmas.AddCell(celdFirm7);

                /*PdfPCell celdFirm8 = new PdfPCell(new Phrase("Cliente", LetraFirmas));
                celdFirm8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFirm8.HorizontalAlignment = Element.ALIGN_LEFT;
                tFirmas.AddCell(celdFirm8);*/

                Doc.Add(tFirmas);
            }
            catch (Exception ex)
            {
                Doc.Close();
        
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : FIRMAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : FIRMAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //************************************FIN FIRMAS******************************************


            Chunk c0 = new Chunk
            ("Fecha de Impresión: " + System.DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), FontFactory.GetFont("TIMES", 8, Font.BOLD));
            Paragraph p0 = new Paragraph();
            p0.SpacingBefore = 02f;
            p0.Alignment = Element.ALIGN_LEFT;
            p0.Add(c0);
            Doc.Add(p0);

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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR PDF", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR PDF");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void ImpComProv_Click(object sender, EventArgs e)
    {
        try
        {
            if (lblNumeroPago.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se ha Guardado o Recuperado un Pago para realizar la Impresión.");
                return;
            }

            ImprimirPDF();
        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR PDF", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR PDF");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlSucursal_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        txtCodigoSucursal.Text = ddlSucursal.SelectedValue;

        ConfiguracionPagos(ddlSucursal.SelectedValue, cmbFormaCancelar.SelectedValue, out sMensajeError, out sEtiqueta);
        if (sError.Length != 0)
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

    protected void cmdCargarCuenta_Click(object sender, EventArgs e)
    {
        lblNomCuentaPlan.Text = null;
        cmdGrabar.Enabled = true;
        ImpComProv.Enabled = true;
        try
        {
            DataSet dt = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosPlancuentasNormal(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                               ((objUsario)Session["usuarios"]).SCodSuc, "1", "3",
                                                                                               txtNumCuentaPlan.Text, "", "C", out sError);
            if (sError.Length == 0)
            {
                if (dt.Tables[0].Rows.Count != 0)
                {
                    lblNomCuentaPlan.ForeColor = System.Drawing.Color.DarkGreen;
                    lblNomCuentaPlan.Text = dt.Tables[0].Rows[0]["cue_descripcion"].ToString();
                }
                else
                {
                    cmdGrabar.Enabled = false;
                    ImpComProv.Enabled = false;
                    lblNomCuentaPlan.ForeColor = System.Drawing.Color.DarkRed;
                    lblNomCuentaPlan.Text = "Cuenta no Existe";
                    OKMessageBox1.ShowMessage("El Número de Cuenta ingresado no Existe...");
                }
            }
            else
            {
                cmdGrabar.Enabled = false;
                ImpComProv.Enabled = false;
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR CUENTAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR CUENTAS");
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
            cmdGrabar.Enabled = false;
            ImpComProv.Enabled = false;
          
            lblNomCuentaPlan.ForeColor = System.Drawing.Color.DarkRed;
            lblNomCuentaPlan.Text = "Cuenta no Existe";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR CUENTAS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR CUENTAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdAsientosContables_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "AsientoContable")
        {
            try
            {
                string periodo, sCodSucursal;

                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string sAsientoContable = ((LinkButton)row.FindControl("lnkBtnAsientoContableGRDASICONTA")).Text;

                sCodSucursal = ((Label)row.FindControl("lblCodigoSucursalGRDASICONTA")).Text;
                periodo = ((Label)row.FindControl("lblPerCodigoGRDASICONTA")).Text;

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "COMPROBANTES", "NuevaPestanaContabilidad('" + sAsientoContable + "','" + sCodSucursal + "','" + periodo + "');", true);
            }
            catch (Exception ex)
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR ASIENTO CONTABLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR ASIENTO CONTABLE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "Desmayorizar")
        {
            try
            {
                for (int i = 0; i < grdAsientosContables.Rows.Count; i++)
                    grdAsientosContables.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdAsientosContables.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblAsientoContableAnula.Text = ((LinkButton)grdAsientosContables.Rows[rowNum].FindControl("lnkBtnAsientoContableGRDASICONTA")).Text;

                SINOMessageBox2.ShowMessage("¿Esta seguro Desmayorizar el Comprobante?");

            }
            catch (Exception ex)
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DESMAYORIZAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DESMAYORIZAR");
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

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("pagoproveedores.aspx");
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        Iframe2.Attributes.Add("src", "BusquedaPagoProveedores.aspx");
        ModalPopupExtender5.OnOkScript = "NewExpanseOkayf()";
        ModalPopupExtender5.OnCancelScript = "Cancelari()";
        ModalPopupExtender5.Show();
    }

    protected void txtCodigoPago_TextChanged(object sender, EventArgs e)
    {
        lblNumeroPago.Text = txtCodigoPago.Text;
        DatosPagoProveedores();
    }

    protected void btnAnular_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta seguro de ***ANULAR*** el Pago?");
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
        ModalPopupExtender6.Show();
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION : SELECCIONAR INSTITUCIONES", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "EXCEPTION : SELECCIONAR INSTITUCIONES");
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

    protected void btnBuscaInsSPI_Click(object sender, EventArgs e)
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

                    ModalPopupExtender6.Show();
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSCAR INSTITUCIONES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: BUSCAR INSTITUCIONES");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR INSTITUCIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: BUSCAR INSTITUCIONES");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION : BUSCAR INSTITUCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "EXCEPTION : BUSCAR INSTITUCIONES");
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