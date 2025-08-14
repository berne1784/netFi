using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using CapaDeDatosCompras;
using CapaDatosObjetos;
using CapaDeValidacion;
using System.Web.Script.Serialization;

public partial class Compras_BandejaCompras : System.Web.UI.Page
{
    FileInfo[] fileInfo;
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "RECEPCION_FACTURAS";

    protected void Page_Load(object sender, EventArgs e)
    {
        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(btnOK2_Click);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensaje, sMensajeError, sEtiquta;
            btnCargarArchivos.Enabled = false;

            TabContainer1.ActiveTabIndex = 0;

            txtNumeroSolcitud.Enabled = false;
            txtNumeroSolicitudFacManu.Enabled = false;
            txtNumeroSoliCompraSuministro.Enabled = false;
            txtNumeroSolicitudCompManual.Enabled = false;
            txtNombreProveedor.Enabled = false;

            DatosEmpresa(out sMensajeError, out sEtiquta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            ListaFacturasPendientes(out sMensajeError, out sEtiquta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            ListaEstados(out sMensajeError, out sEtiquta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            VerificarMensaje(out sMensaje, out sMensajeError, out sEtiquta);
            if (sMensajeError.Length == 0)
            {
                if (sMensaje.Length != 0)
                    OKMessageBox1.ShowMessage(sMensaje);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            rblTipoBusqueda_SelectedIndexChanged(null, null);
        }
    }

    private void DatosEmpresa(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsCompras(objGen)).CargaDatosSQL("select * from sifv_empresas", out sError));
            if (sError.Length == 0)
            {
                lblIDComprador.Text = ds.Tables[0].Rows[0]["RUC"].ToString();
            }
            else
            {
                sEtiqueta = "ERROR : DATOS EMPRESAS";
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

            sEtiqueta = "Exception : DATOS EMPRESAS";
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

    private void VerificarMensaje(out string sMensajeVerifica, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        sMensajeVerifica = "";
        string sMensaje = "";
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsComprasBandeja(objGen)).MensajeBandejaCompras(out sMensaje, out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : MENSAJE ACTIVOS SUMINISTROS";
                    sMensajeError = sPV_Error;
                }
                else
                {
                    sMensajeVerifica = sMensaje;
                }
            }
            else
            {
                sEtiqueta = "ERROR : MENSAJE ACTIVOS SUMINISTROS";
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

            sEtiqueta = "Exception : MENSAJE ACTIVOS SUMINISTROS";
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
    private void VerificaProveedor(string sNumeroIdentificacion, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsComprasBandeja(objGen)).VerificarProveedor(sNumeroIdentificacion, ((objUsario)Session["usuarios"]).SCodigoEmp, out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : VERIFICAR PROVEEDOR";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : VERIFICAR PROVEEDOR";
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

            sEtiqueta = "Exception : VERIFICAR PROVEEDOR";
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

    private void ListaFacturasPendientes(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsComprasBandeja(objGen)).ListaFacturasPendientes(((objUsario)Session["usuarios"]).SCodigoEmp, out sError));
            if (sError.Length == 0)
            {
                grdListaFactPendientes.DataSource = ds.Tables[0];
                grdListaFactPendientes.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTA FACTURAS PENDIENTES";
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

            sEtiqueta = "Exception : LISTA FACTURAS PENDIENTES";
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

    private void ListaEstados(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsComprasBandeja(objGen)).ListaEstados(out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                ddlEstados.DataValueField = "ESTADO";
                ddlEstados.DataTextField = "DESCRIPCION";

                ddlEstados.DataSource = ds.Tables[0];
                ddlEstados.DataBind();

            }
            else
            {
                sEtiqueta = "ERROR : LISTA ESTADOS";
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

            sEtiqueta = "Exception : LISTA ESTADOS";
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

    private void GuardarArchivos(string sNuemroIdentificacion, string sFechaFactura, string sValorTotal, string sDespartamento,
                                 string sObservaciones, string sNombreFisico, string sNumeroFactura, byte[] sPDFRIDE,string sNumeroSolicitud,
                                 string sID,string sCodigoTramiteCompra, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            if ((new clsComprasBandeja((objGeneral)Session["servidor"])).GuardarFacturas(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                         ((objUsario)Session["usuarios"]).SCodigoUser, sNuemroIdentificacion,
                                                                         sFechaFactura, sValorTotal, sDespartamento, sObservaciones,
                                                                         sNombreFisico, sNumeroFactura, sPDFRIDE, lblClaveAcceso.Text,sNumeroSolicitud,sID, 
                                                                         sCodigoTramiteCompra,"0",out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR FACTURA";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR FACTURA";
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

            sEtiqueta = "Exception GUARDAR FACTURAS";
       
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

    void NuevaFactura()
    {
        lblFactRegistrado.Text = "";
        txtCodigoProv.Text = "";
        txtNombreProveedor.Text = "";
        txtFechaFactura.Text = "";
        txtValorTotal.Text = "";
        lblNewFact.Text = "NEW";
        txtEstablecimiento.Text = "";
        txtPuntoEmision.Text = "";
        txtSecuencias.Text = "";
    }

    void LipiaDatos()
    {
        lblClaveAcceso.Text = "";
        lblNombreArchivo.Text = "";
        lblCodigoFactura.Text = "";
        lblFechaEmision.Text = "";
        lblDireccionEsta.Text = "";
        lblRazonSocialCompra.Text = "";
        lblRUCProveedor.Text = "";
        lblDireccionComprador.Text = "";
        lblTotalSinImpuestos.Text = "";
        lblTotalDescuentos.Text = "";
        lblPropina.Text = "";
        lblImporteTotal.Text = "";
        lblEmail.Text = "";
        lblTelefono.Text = "";

        grdDetalle.DataSource = null;
        grdDetalle.DataBind();

        grdImpuestos.DataSource = null;
        grdImpuestos.DataBind();
    }

    
    protected void btnOK2_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "PROVEEDORES", "NuevaPestanaProveedor('" + lblRazonSocialCompra.Text + "','" + lblRazonSocialCompra.Text + "','" + lblDireccionComprador.Text + "','" + lblTelefono.Text + "','" + lblRUCProveedor.Text + "','" + lblEmail.Text + "','" + lblClaveAcceso.Text + "','" + "1" + "');", true);
    }

    protected void btnCargarArchivos_Click(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;

            VerificaProveedor(lblRUCProveedor.Text, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox2.ShowMessage(sMensajeError + "<br>" +
                                          "El proveedor no se encuentran regitrado en la base de datos. Presiones OK para realizar el registro del proveedor.", sEtiqueta);

                /*(new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }*/
            }
            else
            {
                if (fUpCargarRIDE.HasFile)
                {
                    string ext = fUpCargarRIDE.PostedFile.FileName;
                    ext = ext.Substring(ext.LastIndexOf(".") + 1).ToLower();
                    string[] formatos =
                      new string[] { "pdf" };
                    if (Array.IndexOf(formatos, ext) < 0)
                    {
                        OKMessageBox1.ShowMessage("El archivo no tiene el formato correcto tiene que ser un archivo PDF");
                        return;
                    }

                    using (BinaryReader reader1 = new BinaryReader(fUpCargarRIDE.PostedFile.InputStream))
                    {
                        byte[] sPDFRIDE = reader1.ReadBytes(fUpCargarRIDE.PostedFile.ContentLength);

                        GuardarArchivos(lblRUCProveedor.Text, lblFechaEmision.Text, lblImporteTotal.Text, "99", "", lblNombreArchivo.Text, lblCodigoFactura.Text, sPDFRIDE,txtNumeroSolcitud.Text,"-1",
                                    txtNumeroSoliCompraSuministro.Text, out sMensajeError, out sEtiqueta);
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
                        else
                        {
                            ListaFacturasPendientes(out sMensajeError, out sEtiqueta);
                            if (sMensajeError.Length == 0)
                                OKMessageBox1.ShowMessage("La carga se ha realizado exitosamente...");
                            else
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
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("Tiene que cargar el RIDE de la Factura.");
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

     
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR FACTURAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR FACTURAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("BandejaCompras.aspx");
    }

    protected void grdCargaFacturas_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        HyperLink hl = (HyperLink)e.Row.FindControl("hlCreaProveedor");

        if (hl != null)
        {
            try
            {
                string sRazonSocio, sRepresentante, sCallePrincipal, sTelefono, sNumeroID, Email, sNumeroAutorizacion;

                DataRowView drv = (DataRowView)e.Row.DataItem;

                sRazonSocio = drv["RazonSocialComprador"].ToString();
                sRepresentante = drv["RazonSocialComprador"].ToString();
                sCallePrincipal = drv["direccionComprador"].ToString();
                sTelefono = drv["telefono"].ToString();
                sNumeroID = drv["identificacionComprador"].ToString();
                Email = drv["email"].ToString();
                sNumeroAutorizacion = drv["NombreXML"].ToString();

                hl.NavigateUrl = "mantenimientoProveedores.aspx?sRazonSocio=" + sRazonSocio + "&sRepresentante=" + sRepresentante +
                                                                "&sCallePrincipal=" + sCallePrincipal + "&sTelefono=" + sTelefono +
                                                                "&sNumeroID=" + sNumeroID + "&Email=" + Email + "&sNumeroAutorizacion=" + sNumeroAutorizacion + "&sActiva=1";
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  CREAR PROVEEDOR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CREAR PROVEEDOR");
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

    protected void txtCodigoProv_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (txtCodigoProv.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del proveedor...");
                return;
            }

            if (txtAuxSoliCompra.Text == "1" || txtAuxSoliCompra.Text == "2" || 
                txtAuxSoliCompra.Text == "3" || txtAuxSoliCompra.Text == "4")
                return;

            txtNumeroSolicitudFacManu.Text = null;
            txtAuxSoliCompra.Text = null;
            btnBuscarComprasAutoFacManu.Enabled = false;
            txtEstablecimiento.Text = null;
            txtPuntoEmision.Text = null;
            txtSecuencias.Text = null;
            txtFechaFactura.Text = null;
            txtValorTotal.Text = null;
            txtClaveAccesoManual.Text = null;

            DataSet dti = (new clsCompras((objGeneral)Session["servidor"])).cargarProveedor(txtCodigoProv.Text, "", "", out sError);
            if (sError.Length == 0)
            {
                txtNombreProveedor.Text = dti.Tables[0].Rows[0]["PROV_NOMBRES_RAZON_SOC"].ToString();
                lblNombreProveedor.Text = dti.Tables[0].Rows[0]["PROV_NOMBRES_RAZON_SOC"].ToString();
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  NOMBRE PROVEEDOR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  NOMBRE PROVEEDOR");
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  NOMBRE PROVEEDOR", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  NOMBRE PROVEEDOR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnGuardarFactPend_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        try
        {
            if (fUpRideManual.HasFile)
            {
                string ext = fUpRideManual.PostedFile.FileName;
                ext = ext.Substring(ext.LastIndexOf(".") + 1).ToLower();
                string[] formatos =
                  new string[] { "pdf" };
                if (Array.IndexOf(formatos, ext) < 0)
                {
                    OKMessageBox1.ShowMessage("El archivo no tiene el formato correcto tiene que ser un archivo PDF", "FACTURA MANUAL");
                    return;
                }

                using (BinaryReader reader1 = new BinaryReader(fUpRideManual.PostedFile.InputStream))
                {
                    byte[] sRideManual = reader1.ReadBytes(fUpRideManual.PostedFile.ContentLength);

                    DataTable dtT = new DataTable();

                    dtT.Columns.Add("PROV_CODIGO");
                    dtT.Columns.Add("FECHA_FACTURA");
                    dtT.Columns.Add("VALOR_TOTAL");
                    dtT.Columns.Add("DEP_CODIGO");
                    dtT.Columns.Add("OBSERVACIONES");
                    dtT.Columns.Add("NOMBRE_ARCHIVO");
                    dtT.Columns.Add("ESTADO");
                    dtT.Columns.Add("NUMERO_FACTURA");
                    dtT.Columns.Add("USUARIO_AUTORIZA");
                    dtT.Columns.Add("NUMERO_AUTORIZA");
                    dtT.Columns.Add("REGISTRADO");
                    dtT.Columns.Add("PDF_RIDE", typeof(byte[]));
                    dtT.Columns.Add("ACT_CODIGO_TRAMITE_COMP");
                    dtT.Columns.Add("ID");
                    dtT.Columns.Add("SUM_COD_TRAMITE_COMP");
                    dtT.Columns.Add("CRITERIO");
                    dtT.Columns.Add("COD_CONCEPTO_RECFACT");

                    DataRow dw = dtT.NewRow();

                    dw["PROV_CODIGO"] = txtCodigoProv.Text;
                    dw["FECHA_FACTURA"] = txtFechaFactura.Text;
                    dw["VALOR_TOTAL"] = txtValorTotal.Text;
                    dw["DEP_CODIGO"] = "99";
                    dw["OBSERVACIONES"] = "";
                    dw["NOMBRE_ARCHIVO"] = txtEstablecimiento.Text + "-" + txtPuntoEmision.Text + "-" + txtSecuencias.Text + "FM";
                    dw["ESTADO"] = "P";
                    dw["NUMERO_FACTURA"] = txtEstablecimiento.Text + "-" + txtPuntoEmision.Text + "-" + txtSecuencias.Text;
                    dw["USUARIO_AUTORIZA"] = "0";
                    dw["NUMERO_AUTORIZA"] = txtClaveAccesoManual.Text;
                    dw["REGISTRADO"] = "N";
                    dw["PDF_RIDE"] = sRideManual;
                    dw["ACT_CODIGO_TRAMITE_COMP"] = txtNumeroSolicitudFacManu.Text;
                    dw["ID"] = "-1";
                    dw["SUM_COD_TRAMITE_COMP"] = txtNumeroSolicitudCompManual.Text;
                    dw["CRITERIO"] = "NN";
                    dw["COD_CONCEPTO_RECFACT"] = "0";

                    dtT.Rows.Add(dw);

                    if ((new clsComprasBandeja((objGeneral)Session["servidor"])).IngresoActulizaFacturas(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                 ((objUsario)Session["usuarios"]).SCodigoUser, dtT,
                                                                                 out sPV_Error, out sError))
                    {
                        if (sPV_Error.Length == 0)
                        {
                            ListaFacturasPendientes(out sMensajeError, out sEtiqueta);
                            if (sMensajeError.Length == 0)
                                OKMessageBox1.ShowMessage("Las Facturas se guardaron exitosamente...");
                            else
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
                        else
                        {
                           
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD :  ACTUALIZAR FACTURAS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD :  ACTUALIZAR FACTURAS");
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
                        
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  ACTUALIZAR FACTURAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  ACTUALIZAR FACTURAS");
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
            else
            {
                OKMessageBox1.ShowMessage("Tiene que cargar el RIDE de la Factura Manual.");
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

          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  ACTUALIZAR FACTURAS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  ACTUALIZAR FACTURAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdListaFactPendientes_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet ds = ((new clsComprasBandeja(objGen)).ListaDepartamentos(((objUsario)Session["usuarios"]).SCodigoEmp, out sError));
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlDepCodigoGRDFACTPENDLST");
                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "DEP_DESCRIPCION";
                        DropDownList1.DataValueField = "DEP_CODIGO";
                        DropDownList1.DataBind();

                        DropDownList1.SelectedValue = "99";
                    }
                }
                else
                {
                  
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: CARGAR DEPARTAMENTOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: CARGAR DEPARTAMENTOS");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                DataSet dsCrit = ((new clsComprasBandeja(objGen)).EstadosBandejaEnvia("7", out sError));
                if (sError.Length == 0)
                {
                    if (dsCrit.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlCriterio");
                        DropDownList1.DataSource = dsCrit.Tables[0];
                        DropDownList1.DataTextField = "DESCRIPCION";
                        DropDownList1.DataValueField = "ESTADO";
                        DropDownList1.DataBind();
                    }
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: LISTA CONCEPTO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: LISTA CONCEPTO");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                DataSet dsCon = ((new clsComprasBandeja(objGen))._listaConceptosBandejaCompras(out sPV_Error, out sError));
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlConceptosGRDFACTPENDLST");
                        DropDownList1.DataSource = dsCon.Tables[0];
                        DropDownList1.DataTextField = "CONCEPTO";
                        DropDownList1.DataValueField = "COD_CONCEPTO_RECFACT";
                        DropDownList1.DataBind();
                    }
                    else
                    {
                       
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: LISTA CONCEPTO", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE BD: LISTA CONCEPTO");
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
                
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA CONCEPTO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA CONCEPTO");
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  CARGAR DEPARTAMENTOS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CARGAR DEPARTAMENTOS");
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
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet ds = ((new clsComprasBandeja(objGen)).EstadosBandejaVisualiza("1", out sError));
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlEstadoVisualizaGRDFACTPENDLST");
                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "DESCRIPCION";
                        DropDownList1.DataValueField = "ESTADO";
                        DropDownList1.DataBind();
                    }
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ESTADOS VISUALIZACCIÓN BANDEJA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ESTADOS VISUALIZACCIÓN BANDEJA");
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: ESTADOS VISUALIZACCIÓN BANDEJA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: ESTADOS VISUALIZACCIÓN BANDEJA");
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
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet ds = ((new clsComprasBandeja(objGen)).EstadosBandejaEnvia("1", out sError));
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlEstadoEnviaGRDFACTPENDLST");
                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "DESCRIPCION";
                        DropDownList1.DataValueField = "ESTADO";
                        DropDownList1.DataBind();
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  ESTADOS ENVIA BANDEJA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  ESTADOS ENVIA BANDEJA");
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  ESTADOS ENVIA BANDEJA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  ESTADOS ENVIA BANDEJA");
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

    protected void chkSeleccionaPend_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            for (int i = 0; i < grdListaFactPendientes.Rows.Count; i++)
            {
                if (((CheckBox)grdListaFactPendientes.Rows[i].FindControl("chkSeleccionaPend")).Checked == true)
                {
                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlEstadoEnviaGRDFACTPENDLST")).Enabled = true;
                    ((TextBox)grdListaFactPendientes.Rows[i].FindControl("txtObservacionesGRDFACTPENDLST")).Enabled = true;
                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlDepCodigoGRDFACTPENDLST")).Enabled = true;
                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlUsuariosGRDFACTPENDLST")).Enabled = true;
                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlConceptosGRDFACTPENDLST")).Enabled = true;
                }
                else
                {
                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlEstadoEnviaGRDFACTPENDLST")).Enabled = false;
                    ((TextBox)grdListaFactPendientes.Rows[i].FindControl("txtObservacionesGRDFACTPENDLST")).Enabled = false;
                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlDepCodigoGRDFACTPENDLST")).Enabled = false;
                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlUsuariosGRDFACTPENDLST")).Enabled = false;
                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlConceptosGRDFACTPENDLST")).Enabled = false;

                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlEstadoEnviaGRDFACTPENDLST")).SelectedIndex = 0;
                    ((TextBox)grdListaFactPendientes.Rows[i].FindControl("txtObservacionesGRDFACTPENDLST")).Text = "";
                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlDepCodigoGRDFACTPENDLST")).SelectedValue = "99";
                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlUsuariosGRDFACTPENDLST")).Items.Clear();
                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlConceptosGRDFACTPENDLST")).SelectedIndex = 0;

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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  SELECCIONA FACTURAS PENDIENTES", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  SELECCIONA FACTURAS PENDIENTES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }


    protected void ddlDepCodigoGRDFACTPENDLST_SelectedIndexChanged(object sender, EventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            for (int i = 0; i < grdListaFactPendientes.Rows.Count; i++)
            {
                if (((CheckBox)grdListaFactPendientes.Rows[i].FindControl("chkSeleccionaPend")).Checked == true)
                {
                    DataSet ds = ((new clsComprasBandeja(objGen)).ListaUsuariosDep(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                         ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlDepCodigoGRDFACTPENDLST")).SelectedValue, out sError));
                    if (sError.Length == 0)
                    {
                        ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlUsuariosGRDFACTPENDLST")).Items.Clear();
                        DropDownList DropDownList1 = ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlUsuariosGRDFACTPENDLST"));
                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "USU_NOMBRES";
                        DropDownList1.DataValueField = "CODIGO_USUARIO";
                        DropDownList1.DataBind();
                    }
                    else
                    {
                        
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR USUARIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR USUARIOS");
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR USUARIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR USUARIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnTransferir_Click(object sender, EventArgs e)
    {
        string sPVError, sMensajeError, sEtiqueta, sCodigoError;
        try
        {
            DataTable dtT = new DataTable();

            dtT.Columns.Add("PROV_CODIGO");
            dtT.Columns.Add("FECHA_FACTURA");
            dtT.Columns.Add("VALOR_TOTAL");
            dtT.Columns.Add("DEP_CODIGO");
            dtT.Columns.Add("OBSERVACIONES");
            dtT.Columns.Add("NOMBRE_ARCHIVO");
            dtT.Columns.Add("ESTADO");
            dtT.Columns.Add("NUMERO_FACTURA");
            dtT.Columns.Add("USUARIO_AUTORIZA");
            dtT.Columns.Add("NUMERO_AUTORIZA");
            dtT.Columns.Add("REGISTRADO");
            dtT.Columns.Add("PDF_RIDE", typeof(byte[]));
            dtT.Columns.Add("ACT_CODIGO_TRAMITE_COMP");
            dtT.Columns.Add("ID");
            dtT.Columns.Add("SUM_COD_TRAMITE_COMP");
            dtT.Columns.Add("CRITERIO");
            dtT.Columns.Add("COD_CONCEPTO_RECFACT");

            List<clsVariablesWh> sVariablesProvee = new List<clsVariablesWh>();

            for (int i = 0; i < grdListaFactPendientes.Rows.Count; i++)
            {
                if (((CheckBox)grdListaFactPendientes.Rows[i].FindControl("chkSeleccionaPend")).Checked == true)
                {
                    if (((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlEstadoEnviaGRDFACTPENDLST")).SelectedValue != "E")
                    {
                        if (((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlDepCodigoGRDFACTPENDLST")).SelectedValue.Length == 0 ||
                             ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlDepCodigoGRDFACTPENDLST")).SelectedValue == "99")
                        {
                            OKMessageBox1.ShowMessage("No existe el codigo del departamento o no esta definido.<br>" +
                                                      "# Factura: " + ((Label)grdListaFactPendientes.Rows[i].FindControl("lblNumeroFacturaGRDFACTPENDLST")).Text + "<br>" +
                                                      "Proveedor: " + ((Label)grdListaFactPendientes.Rows[i].FindControl("lblCodigoProveedorGRDFACTPENDLST")).Text + " " +
                                                                      ((Label)grdListaFactPendientes.Rows[i].FindControl("lblNombreProveedorGRDFACTPENDLST")).Text);
                            return;
                        }

                        if (((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlUsuariosGRDFACTPENDLST")).SelectedValue.Length == 0)
                        {
                            OKMessageBox1.ShowMessage("No existe el codigo del Usuario.<br>" +
                                                      "# Factura: " + ((Label)grdListaFactPendientes.Rows[i].FindControl("lblNumeroFacturaGRDFACTPENDLST")).Text + "<br>" +
                                                      "Proveedor: " + ((Label)grdListaFactPendientes.Rows[i].FindControl("lblCodigoProveedorGRDFACTPENDLST")).Text + " " +
                                                                      ((Label)grdListaFactPendientes.Rows[i].FindControl("lblNombreProveedorGRDFACTPENDLST")).Text);
                            return;
                        }
                    }


                    if (((TextBox)grdListaFactPendientes.Rows[i].FindControl("txtObservacionesGRDFACTPENDLST")).Text.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones.<br>" +
                                                  "# Factura: " + ((Label)grdListaFactPendientes.Rows[i].FindControl("lblNumeroFacturaGRDFACTPENDLST")).Text + "<br>" +
                                                  "Proveedor: " + ((Label)grdListaFactPendientes.Rows[i].FindControl("lblCodigoProveedorGRDFACTPENDLST")).Text + " " +
                                                                  ((Label)grdListaFactPendientes.Rows[i].FindControl("lblNombreProveedorGRDFACTPENDLST")).Text);
                        return;
                    }


					#region Envio mensaje a Whatsapp

					///OBTENEGO EL NUMERO DE CELULAR DE USUARIO SELECCIONADO
					objGeneral objGen = (objGeneral)Session["servidor"];
                    objUsario objUse = (objUsario)Session["usuarios"];

                    DataSet dtCelUsu = ((new clsCompras(objGen)).CargaDatosSQL("SELECT  nvl(substr(usu_telefono,2),999999999) usu_telefono "
                                                                    + "FROM sifv_usuarios_sistema "
                                                                    + "WHERE codigo_empresa =1 "
                                                                    + "AND tipo_usuario     ='F' AND estado='A' "
                                                                    + "and codigo_usuario   = " + ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlUsuariosGRDFACTPENDLST")).SelectedValue, out sError));


                    if (((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlEstadoEnviaGRDFACTPENDLST")).SelectedValue == "A")
                    {
                        //Genero passToHash
                        string hashedPassword = BCrypt.Net.BCrypt.HashPassword("223" + "facturas_recurrentes" + "WHA" + "593" + dtCelUsu.Tables[0].Rows[0]["usu_telefono"].ToString() + "0Ht1DS2PF8");

                        clsParametrosWhatsapp sVariables = new clsParametrosWhatsapp();

                        //ARMADO DE ESTRUCTURA JSON
                        sVariables.codCliente = "223";
                        sVariables.template = "facturas_recurrentes";
                        sVariables.canal = "WHA";
                        sVariables.seguro = hashedPassword;
                        sVariables.idioma = "ES";
                        sVariables.to = "593" + dtCelUsu.Tables[0].Rows[0]["usu_telefono"].ToString(); //numero celular de Usuario al que se transfiere  factura autorizada


                        sVariablesProvee.Add(new clsVariablesWh()
                        {
                            text = ((Label)grdListaFactPendientes.Rows[i].FindControl("lblNumeroFacturaGRDFACTPENDLST")).Text, //Numero de fatura,

                        });

                        sVariablesProvee.Add(new clsVariablesWh()
                        {
                            text = ((Label)grdListaFactPendientes.Rows[i].FindControl("lblCodigoProveedorGRDFACTPENDLST")).Text + " - " +
                                   ((Label)grdListaFactPendientes.Rows[i].FindControl("lblNombreProveedorGRDFACTPENDLST")).Text,

                        });

                        sVariablesProvee.Add(new clsVariablesWh()
                        {
                            text = Convert.ToDecimal(((Label)grdListaFactPendientes.Rows[i].FindControl("lblValorTotalGRDFACTPENDLST")).Text).ToString("###,###.00"),

                        });

                        sVariablesProvee.Add(new clsVariablesWh()
                        {
                            text = ((TextBox)grdListaFactPendientes.Rows[i].FindControl("txtObservacionesGRDFACTPENDLST")).Text,  //observaciones

                        });

                        sVariablesProvee.Add(new clsVariablesWh()
                        {
                            text = ((Label)grdListaFactPendientes.Rows[i].FindControl("lblFechaCargaGRDFACTPENDLST")).Text, //fecha carga de factura

                        });


                        sVariables.variables = sVariablesProvee;
                        var sDatosRequest = new JavaScriptSerializer().Serialize(sVariables);

                        //*****CONSUMO DEL WEB SERVICES DE MENSAJERIA WHATSAPP
                        ////Solicitado por Maria Eugenia el lunes 08 de enero del 2024,por correo electrónico
                        //(new clsWSWhatsapp()).WSConsumoWhatsapp("https://www.mensajea.chat/IN/API/enviarTemplate.php", sDatosRequest, out sCodigoError, out sMensajeError);
                        //if (sMensajeError.Length == 0)
                        //{

                        //}

                        //una vex enviado el mensaje se setea las variables
                        sVariables.variables.Clear();

                    }

                    if (((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlEstadoEnviaGRDFACTPENDLST")).SelectedValue == "T")
                    {
                        //Genero passToHash
                        string hashedPassword = BCrypt.Net.BCrypt.HashPassword("223" + "aprobacion_facturas2" + "WHA" + "593" + dtCelUsu.Tables[0].Rows[0]["usu_telefono"].ToString() + "0Ht1DS2PF8");

                        clsParametrosWhatsapp sVariables = new clsParametrosWhatsapp();

                        //ARMADO DE ESTRUCTURA JSON
                        sVariables.codCliente = "223";
                        sVariables.template = "aprobacion_facturas2";
                        sVariables.canal = "WHA";
                        sVariables.seguro = hashedPassword;
                        sVariables.idioma = "ES";
                        sVariables.to = "593" + dtCelUsu.Tables[0].Rows[0]["usu_telefono"].ToString(); //numero celular de Usuario al que se transfiere  factura autorizada


                        sVariablesProvee.Add(new clsVariablesWh()
                        {
                            text = ((Label)grdListaFactPendientes.Rows[i].FindControl("lblNumeroFacturaGRDFACTPENDLST")).Text, //Numero de fatura,

                        });

                        sVariablesProvee.Add(new clsVariablesWh()
                        {
                            text = ((Label)grdListaFactPendientes.Rows[i].FindControl("lblCodigoProveedorGRDFACTPENDLST")).Text + " - " +
                                   ((Label)grdListaFactPendientes.Rows[i].FindControl("lblNombreProveedorGRDFACTPENDLST")).Text,

                        });

                        sVariablesProvee.Add(new clsVariablesWh()
                        {
                            text = Convert.ToDecimal(((Label)grdListaFactPendientes.Rows[i].FindControl("lblValorTotalGRDFACTPENDLST")).Text).ToString("###,###.00"),

                        });

                        sVariables.variables = sVariablesProvee;
                        var sDatosRequest = new JavaScriptSerializer().Serialize(sVariables);

                        //*****CONSUMO DEL WEB SERVICES DE MENSAJERIA WHATSAPP 
                        //Solicitado por Maria Eugenia el lunes 08 de enero del 2024,por correo electrónico
                        //(new clsWSWhatsapp()).WSConsumoWhatsapp("https://www.mensajea.chat/IN/API/enviarTemplate.php", sDatosRequest, out sCodigoError, out sMensajeError);
                        //if (sMensajeError.Length == 0)
                        //{

                        //}
                        //una vex enviado el mensaje se setea las variables
                        sVariables.variables.Clear();
                    }
                    #endregion


                    DataRow dw = dtT.NewRow();

                    dw["PROV_CODIGO"] = ((Label)grdListaFactPendientes.Rows[i].FindControl("lblCodigoProveedorGRDFACTPENDLST")).Text;
                    dw["FECHA_FACTURA"] = ((Label)grdListaFactPendientes.Rows[i].FindControl("lblFechaFacturaGRDFACTPENDLST")).Text;
                    dw["VALOR_TOTAL"] = ((Label)grdListaFactPendientes.Rows[i].FindControl("lblValorTotalGRDFACTPENDLST")).Text;
                    dw["DEP_CODIGO"] = ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlDepCodigoGRDFACTPENDLST")).SelectedValue;
                    dw["OBSERVACIONES"] = ((TextBox)grdListaFactPendientes.Rows[i].FindControl("txtObservacionesGRDFACTPENDLST")).Text;
                    dw["NOMBRE_ARCHIVO"] = "";
                    dw["ESTADO"] = ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlEstadoEnviaGRDFACTPENDLST")).SelectedValue;
                    dw["NUMERO_FACTURA"] = ((Label)grdListaFactPendientes.Rows[i].FindControl("lblNumeroFacturaGRDFACTPENDLST")).Text;
                    dw["USUARIO_AUTORIZA"] = ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlUsuariosGRDFACTPENDLST")).SelectedValue;
                    dw["NUMERO_AUTORIZA"] = ((Label)grdListaFactPendientes.Rows[i].FindControl("lblNumeroAutorizacionGRDFACTPENDLST")).Text;
                    dw["REGISTRADO"] = "S";
                    dw["PDF_RIDE"] = null;
                    dw["ACT_CODIGO_TRAMITE_COMP"] = "-1";
                    dw["ID"] = "-1";
                    dw["SUM_COD_TRAMITE_COMP"] = "-1";
                    dw["CRITERIO"] = ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlCriterio")).SelectedValue;
                    dw["COD_CONCEPTO_RECFACT"] = ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlConceptosGRDFACTPENDLST")).SelectedValue;

                    dtT.Rows.Add(dw);
                }
            }

            if ((new clsComprasBandeja((objGeneral)Session["servidor"])).IngresoActulizaFacturas(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                 ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                                 dtT, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    ListaFacturasPendientes(out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length == 0)
                        OKMessageBox1.ShowMessage("Las Facturas fueron transferidas exitosamente.");
                    else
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
                else
                {
                    OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : TRANSFERIR FACTURAS");
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : TRANSFERIR FACTURAS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : TRANSFERIR FACTURAS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : TRANSFERIR FACTURAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : TRANSFERIR FACTURAS");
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TRANSFERIR FACTURAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TRANSFERIR FACTURAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void txtSecuencias_TextChanged(object sender, EventArgs e)
    {
        txtSecuencias.Text = txtSecuencias.Text.PadLeft(9, '0');
    }

    protected void ddlEstadoEnviaGRDFACTPENDLST_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            for (int i = 0; i < grdListaFactPendientes.Rows.Count; i++)
            {
                if (((CheckBox)grdListaFactPendientes.Rows[i].FindControl("chkSeleccionaPend")).Checked == true)
                {
                    if (((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlEstadoEnviaGRDFACTPENDLST")).SelectedValue == "E")
                    {
                        ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlDepCodigoGRDFACTPENDLST")).Enabled = false;
                        ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlUsuariosGRDFACTPENDLST")).Enabled = false;

                        ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlDepCodigoGRDFACTPENDLST")).SelectedValue = "99";
                        ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlUsuariosGRDFACTPENDLST")).Items.Clear();
                    }
                    else
                    {
                        ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlDepCodigoGRDFACTPENDLST")).Enabled = true;
                        ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlUsuariosGRDFACTPENDLST")).Enabled = true;

                        ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlDepCodigoGRDFACTPENDLST")).SelectedValue = "99";
                        ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlUsuariosGRDFACTPENDLST")).Items.Clear();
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  ESTADO FACTURAS PENDIENTES", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  ESTADO FACTURAS PENDIENTES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        pnlEstados.Enabled = false;
        pnlNumFactura.Enabled = false;
        pnlFechas.Enabled = false;
        pnlProveedor.Enabled = false;

        ddlEstados.SelectedIndex = 0;
        txtEstablecimeintoBus.Text = null;
        txtPuntoEmisionBus.Text = null;
        txtSecuencialBus.Text = null;
        txtCodigoProveedor.Text = null;
        lblNombreProveedor.Text = null;

        txtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        if (rblTipoBusqueda.SelectedValue == "E")
            pnlEstados.Enabled = true;

        if (rblTipoBusqueda.SelectedValue == "N")
            pnlNumFactura.Enabled = true;

        if (rblTipoBusqueda.SelectedValue == "F")
            pnlFechas.Enabled = true;

        if (rblTipoBusqueda.SelectedValue == "PROV")
        {
            pnlFechas.Enabled = true;
            pnlProveedor.Enabled = true;
        }
    }

    protected void brnBuscarFacturas_Click(object sender, EventArgs e)
    {
        try
        {
            string sFiltro = "", sMensajeErrorValFechas;

            if (rblTipoBusqueda.SelectedValue == "E")
            {
                if (ddlEstados.SelectedValue.Length != 0)
                {
                    sFiltro = ddlEstados.SelectedValue;
                }
                else
                {
                    OKMessageBox1.ShowMessage("No existe el códio del estado...");
                    return;
                }
            }


            if (rblTipoBusqueda.SelectedValue == "N")
            {
                if (txtEstablecimeintoBus.Text.Length == 0 || txtPuntoEmisionBus.Text.Length == 0 || txtSecuencialBus.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que Ingresar el Número de la Factura...");
                    return;
                }
                sFiltro = txtEstablecimeintoBus.Text + "-" + txtPuntoEmisionBus.Text + "-" + txtSecuencialBus.Text;
            }

            if (rblTipoBusqueda.SelectedValue == "F")
            {
                string sValidaFecha = (new clsValidacion()).ValidaFecha("2", txtFechaInicial.Text, txtFechaFinal.Text, out sMensajeErrorValFechas);
                if (sMensajeErrorValFechas.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorValFechas, "VALIDA FECHAS");
                    return;
                }
            }

            if (rblTipoBusqueda.SelectedValue == "PROV")
            {
                string sValidaFecha = (new clsValidacion()).ValidaFecha("2", txtFechaInicial.Text, txtFechaFinal.Text, out sMensajeErrorValFechas);
                if (sMensajeErrorValFechas.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorValFechas, "VALIDA FECHAS");
                    return;
                }

                sFiltro = txtCodigoProveedor.Text;
            }
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsComprasBandeja(objGen)).BusquedaFacturas(((objUsario)Session["usuarios"]).SCodigoEmp, rblTipoBusqueda.SelectedValue,
                                                                           sFiltro, txtFechaInicial.Text, txtFechaFinal.Text, out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdConsultaFacturas.DataSource = ds.Tables[0];
                    grdConsultaFacturas.DataBind();
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD :  BUSQUEDA FACTURAS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD :  BUSQUEDA FACTURAS");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  BUSQUEDA FACTURAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  BUSQUEDA FACTURAS");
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  BUSQUEDA FACTURAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  BUSQUEDA FACTURAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void txtSecuencialBus_TextChanged(object sender, EventArgs e)
    {
        txtSecuencialBus.Text = txtSecuencialBus.Text.PadLeft(9, '0');
    }

    protected void grdConsultaFacturas_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                objGeneral objGen = (objGeneral)Session["servidor"];

                DataSet ds = ((new clsComprasBandeja(objGen)).ListaEstados(out sPV_Error, out sError));
                if (sError.Length == 0)
                {
                    DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlEstadosGRDCONSULTFACT");
                    DropDownList1.DataSource = ds.Tables[0];
                    DropDownList1.DataTextField = "DESCRIPCION";
                    DropDownList1.DataValueField = "ESTADO";
                    DropDownList1.DataBind();

                    DropDownList1.SelectedValue = ((Label)e.Row.FindControl("lblEstadoGRDFACTCONSUL")).Text;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : LISTA ESTADOS FACT.CONSUL");
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA ESTADOS FACT.CONSUL.", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA ESTADOS FACT.CONSUL.");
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

      
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA ESTADOS FACT.CONSUL.", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA ESTADOS FACT.CONSUL.");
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

    protected void btnCargarArchivoXML_Click(object sender, EventArgs e)
    {
        try
        {
            LipiaDatos();

            using (BinaryReader reader1 = new BinaryReader(fUpCargaArchivoXML.PostedFile.InputStream))
            {
                byte[] sDocumento = reader1.ReadBytes(fUpCargaArchivoXML.PostedFile.ContentLength);

                string xmlString = System.Text.UTF8Encoding.UTF8.GetString(sDocumento);

                string rutaPrin = @"C:\tem_XML";
                Directory.CreateDirectory(rutaPrin);

                string sFileTemp = rutaPrin + "/" + "temp_" + fUpCargaArchivoXML.FileName + DateTime.Now.Ticks;

                xmlString = xmlString.Replace("< ", "<");
                xmlString = xmlString.Replace(" >", ">");
                xmlString = xmlString.Replace("</ ", "</");

                int iposY = 0;
                int iposX = 0;

                iposX = xmlString.IndexOf("<comprobante>");
                iposY = xmlString.IndexOf("</comprobante>");

                if (iposY == -1)
                {
                    int aux = 0;

                    iposX = xmlString.IndexOf(@"<?xml");
                    iposY = xmlString.IndexOf("</infoAdicional>");

                    if (iposY == -1)
                    {
                        iposY = xmlString.IndexOf("</detalles>");
                        aux++;
                    }

                    xmlString = xmlString.Substring(iposX, iposY - iposX);

                    if (aux == 0)
                        xmlString = xmlString + "</infoAdicional></factura>";
                    else
                        xmlString = xmlString + "</detalles></factura>";


                    StreamWriter objWrite = new StreamWriter(sFileTemp);
                    objWrite.WriteLine(xmlString);
                    objWrite.Close();

                    System.IO.FileStream fsReadXml = new System.IO.FileStream(sFileTemp, System.IO.FileMode.Open);

                    DataSet ds = new DataSet();
                    ds.ReadXml(fsReadXml);

                    if (ds.Tables[1].Rows[0]["codDoc"].ToString() == "03") //--Liquidacion
                    {
                        if (ds.Tables[1].Rows[0]["ruc"].ToString() != lblIDComprador.Text)
                        {
                            OKMessageBox1.ShowMessage("La identificación del comprador es diferente, por favor revise el XML.");
                            return;
                        }
                    }
                    else
                    {
                        if (ds.Tables[2].Rows[0]["identificacionComprador"].ToString().Trim() != lblIDComprador.Text)
                        {
                            OKMessageBox1.ShowMessage("La identificación del comprador es diferente, por favor revise el XML.");
                            return;
                        }
                    }

                    lblNombreArchivo.Text = fUpCargaArchivoXML.FileName;
                    lblClaveAcceso.Text = ds.Tables[1].Rows[0]["claveAcceso"].ToString().Trim();
                    lblCodigoFactura.Text = ds.Tables[1].Rows[0]["estab"].ToString().Trim() + "-" +
                                            ds.Tables[1].Rows[0]["ptoEmi"].ToString().Trim() + "-" +
                                            ds.Tables[1].Rows[0]["secuencial"].ToString().Trim();
                    
                    lblFechaEmision.Text = ds.Tables[2].Rows[0]["fechaEmision"].ToString();
                    lblDireccionEsta.Text = ds.Tables[1].Rows[0]["dirMatriz"].ToString();
                    lblRazonSocialCompra.Text = ds.Tables[1].Rows[0]["razonSocial"].ToString();
                    lblRUCProveedor.Text = ds.Tables[1].Rows[0]["ruc"].ToString();
                    try
                    {
                        lblDireccionComprador.Text = ds.Tables[2].Rows[0]["direccionComprador"].ToString();
                    }
                    catch (Exception ex)
                    {
                        lblDireccionComprador.Text = "";
                    }

                    lblTotalSinImpuestos.Text = ds.Tables[2].Rows[0]["totalSinImpuestos"].ToString();
                    lblTotalDescuentos.Text = ds.Tables[2].Rows[0]["totalDescuento"].ToString();

                    try
                    {
                        lblPropina.Text = ds.Tables[2].Rows[0]["propina"].ToString();
                    }
                    catch (Exception ex)
                    {
                        lblPropina.Text = "";
                    }

                    lblImporteTotal.Text = ds.Tables[2].Rows[0]["importeTotal"].ToString();

                    try
                    {
                        for (int i = 0; i < ds.Tables["campoAdicional"].Rows.Count; i++)
                        {
                            if (ds.Tables["campoAdicional"].Rows[i]["nombre"].ToString() == "Dirección")
                                lblDireccionComprador.Text = ds.Tables["campoAdicional"].Rows[i]["CampoAdicional_Text"].ToString();

                            if (ds.Tables["campoAdicional"].Rows[i]["nombre"].ToString() == "Email")
                                lblEmail.Text = ds.Tables["campoAdicional"].Rows[i]["CampoAdicional_Text"].ToString();

                            if (ds.Tables["campoAdicional"].Rows[i]["nombre"].ToString() == "Teléfono")
                                lblTelefono.Text = ds.Tables["campoAdicional"].Rows[i]["CampoAdicional_Text"].ToString();
                        }
                    }
                    catch (Exception ex) { }

                    grdDetalle.DataSource = ds.Tables["Detalle"];
                    grdDetalle.DataBind();

                    grdImpuestos.DataSource = ds.Tables["impuesto"];
                    grdImpuestos.DataBind();

                    btnCargarArchivos.Enabled = true;
                }
                else
                {
                    string sComprobante = xmlString.Substring(iposX, iposY - iposX);

                    sComprobante = sComprobante.Replace("&lt;", "<");
                    sComprobante = sComprobante.Replace("&gt;", ">");
                    sComprobante = sComprobante.Replace("< ", "<");
                    sComprobante = sComprobante.Replace(" >", ">");
                    sComprobante = sComprobante.Replace("</ ", "</");
                    sComprobante = sComprobante.Replace("&#xD;", "");
                    sComprobante = sComprobante.Replace("&#xd;", "");

                    int posY = 0;
                    int posX = 0;
                    int aux = 0;

                    int posYL = 0;
                    int posXL = 0;

                    posX = sComprobante.IndexOf(@"<?xml");
                    posY = sComprobante.IndexOf("</infoAdicional>");

                    posXL = sComprobante.IndexOf(@"<liquidacionCompra");
                    posYL = sComprobante.IndexOf("</liquidacionCompra>");

                    if (posX == -1)
                    {
                        posX = sComprobante.IndexOf(@"<factura id");
                        posY = sComprobante.IndexOf("</infoAdicional>");
                    }

                    if (posX == -1)
                    {
                        posX = sComprobante.IndexOf(@"<factura");
                        posY = sComprobante.IndexOf("</infoAdicional>");
                    }

                    if (posY == -1)
                    {
                        posY = sComprobante.IndexOf("</detalles>");
                        aux++;
                    }

                    sComprobante = sComprobante.Substring(posX, posY - posX);

                    if (posXL == 61 || posXL == 62)
                    {
                        if (aux == 0)
                            sComprobante = sComprobante + "</infoAdicional></liquidacionCompra>";
                        else
                            sComprobante = sComprobante + "</detalles></liquidacionCompra>";

                    }
                    else
                    {
                        if (aux == 0)
                            sComprobante = sComprobante + "</infoAdicional></factura>";
                        else
                            sComprobante = sComprobante + "</detalles></factura>";

                    }

                    StreamWriter objWrite = new StreamWriter(sFileTemp);
                    objWrite.WriteLine(sComprobante);
                    objWrite.Close();

                    System.IO.FileStream fsReadXmlCom = new System.IO.FileStream(sFileTemp, System.IO.FileMode.Open);

                    DataSet dsCom = new DataSet();
                    dsCom.ReadXml(fsReadXmlCom);

                    if (dsCom.Tables[1].Rows[0]["codDoc"].ToString() == "03") //--Liquidacion
                    {
                        if (dsCom.Tables[1].Rows[0]["ruc"].ToString() != lblIDComprador.Text)
                        {
                            OKMessageBox1.ShowMessage("La identificación del comprador es diferente, por favor revise el XML.");
                            return;
                        }
                    }
                    else
                    {
                        if (dsCom.Tables[2].Rows[0]["identificacionComprador"].ToString().Trim() != lblIDComprador.Text)
                        {
                            OKMessageBox1.ShowMessage("La identificación del comprador es diferente, por favor revise el XML.");
                            return;
                        }
                    }

                    lblNombreArchivo.Text = fUpCargaArchivoXML.FileName;
                    lblClaveAcceso.Text = dsCom.Tables[1].Rows[0]["claveAcceso"].ToString().Trim();
                    lblCodigoFactura.Text = dsCom.Tables[1].Rows[0]["estab"].ToString().Trim() + "-" +
                                            dsCom.Tables[1].Rows[0]["ptoEmi"].ToString().Trim() + "-" +
                                            dsCom.Tables[1].Rows[0]["secuencial"].ToString().Trim();

                    lblFechaEmision.Text = dsCom.Tables[2].Rows[0]["fechaEmision"].ToString();

                    try
                    {
                        lblDireccionEsta.Text = dsCom.Tables[1].Rows[0]["dirMatriz"].ToString();
                    }
                    catch (Exception ex)
                    {
                        lblDireccionEsta.Text = "";
                    }
                    if (posXL == 61 || posXL == 62)
                    {

                        lblRazonSocialCompra.Text = dsCom.Tables[2].Rows[0]["razonSocialProveedor"].ToString();
                        lblRUCProveedor.Text = dsCom.Tables[2].Rows[0]["IdentificacionProveedor"].ToString();
                    }
                    else
                    {
                        lblRazonSocialCompra.Text = dsCom.Tables[1].Rows[0]["razonSocial"].ToString();
                        lblRUCProveedor.Text = dsCom.Tables[1].Rows[0]["ruc"].ToString();
                    }

                    try
                    {
                        if (posXL == 61 || posXL == 62)
                        {
                            lblDireccionComprador.Text = dsCom.Tables[2].Rows[0]["direccionProveedor"].ToString();
                        }
                        else
                        {
                            lblDireccionComprador.Text = dsCom.Tables[2].Rows[0]["direccionComprador"].ToString();
                        }
                    }
                    catch (Exception ex)
                    {
                        lblDireccionComprador.Text = "";
                    }

                    lblTotalSinImpuestos.Text = dsCom.Tables[2].Rows[0]["totalSinImpuestos"].ToString();
                    lblTotalDescuentos.Text = dsCom.Tables[2].Rows[0]["totalDescuento"].ToString();

                    try
                    {
                        lblPropina.Text = dsCom.Tables[2].Rows[0]["propina"].ToString();
                    }
                    catch (Exception ex)
                    {
                        lblPropina.Text = "";
                    }
                    lblImporteTotal.Text = dsCom.Tables[2].Rows[0]["importeTotal"].ToString();


                    try
                    {
                        for (int i = 0; i < dsCom.Tables["campoAdicional"].Rows.Count; i++)
                        {
                            if (dsCom.Tables["campoAdicional"].Rows[i]["nombre"].ToString() == "Dirección")
                                lblDireccionComprador.Text = dsCom.Tables["campoAdicional"].Rows[i]["CampoAdicional_Text"].ToString();

                            if (dsCom.Tables["campoAdicional"].Rows[i]["nombre"].ToString() == "Email")
                                lblEmail.Text = dsCom.Tables["campoAdicional"].Rows[i]["CampoAdicional_Text"].ToString();

                            if (dsCom.Tables["campoAdicional"].Rows[i]["nombre"].ToString() == "Teléfono")
                                lblTelefono.Text = dsCom.Tables["campoAdicional"].Rows[i]["CampoAdicional_Text"].ToString();
                        }
                    }
                    catch (Exception ex)
                    {

                    }

                    grdDetalle.DataSource = dsCom.Tables["Detalle"];
                    grdDetalle.DataBind();

                    grdImpuestos.DataSource = dsCom.Tables["impuesto"];
                    grdImpuestos.DataBind();

                    btnCargarArchivos.Enabled = true;
                }
            }
        }
        catch (Exception ex)
        {
            btnCargarArchivos.Enabled = false;
            LipiaDatos();
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR ARCHIVO XML", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR ARCHIVO XML");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdListaFactPendientes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ver_ride")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                string sNumeroFactura = ((Label)grdListaFactPendientes.Rows[rowNum].FindControl("lblNumeroFacturaGRDFACTPENDLST")).Text;
                string sCodigoProveedor = ((Label)grdListaFactPendientes.Rows[rowNum].FindControl("lblCodigoProveedorGRDFACTPENDLST")).Text;
                string tipoFactura = ((Label)grdListaFactPendientes.Rows[rowNum].FindControl("lblTipoFacturaGRDFACTPENDLST")).Text;

                IframeDOCUPDF.Attributes["src"] = "PopupPDFRIDE.aspx?sNumeroFactura=" + sNumeroFactura + "&sCodigoProveedor=" + sCodigoProveedor + "&tipoFactura=" + tipoFactura;
                ModalPopupExtender_DOCUPDF.Show();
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VISUALIZAR RIDE FACTURA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VISUALIZAR RIDE FACTURA");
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

    protected void grdConsultaFacturas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ver_ride_bus")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                string sNumeroFactura = ((Label)grdConsultaFacturas.Rows[rowNum].FindControl("lblNumeroFacturaGRDFACTCONSUL")).Text;
                string sCodigoProveedor = ((Label)grdConsultaFacturas.Rows[rowNum].FindControl("lblCodigoProveedorGRDFACTCONSUL")).Text;
                string tipoFactura = ((Label)grdConsultaFacturas.Rows[rowNum].FindControl("lblTipoFacturaGRDFACTCONSUL")).Text;

                IframeDOCUPDF.Attributes["src"] = "PopupPDFRIDE.aspx?sNumeroFactura=" + sNumeroFactura + "&sCodigoProveedor=" + sCodigoProveedor + "&tipoFactura=" + tipoFactura;
                ModalPopupExtender_DOCUPDF.Show();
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VISUALIZAR RIDE CONSULTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VISUALIZAR RIDE CONSULTAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "documentos_add_bus")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                string sNumeroFactura = ((Label)grdConsultaFacturas.Rows[rowNum].FindControl("lblNumeroFacturaGRDFACTCONSUL")).Text;
                string sCodigoProveedor = ((Label)grdConsultaFacturas.Rows[rowNum].FindControl("lblCodigoProveedorGRDFACTCONSUL")).Text;
                string sNombreProveedor = ((Label)grdConsultaFacturas.Rows[rowNum].FindControl("lblNombreProveedorGRDFACTCONSUL")).Text;
                string sEstadoFactura = ((DropDownList)grdConsultaFacturas.Rows[rowNum].FindControl("ddlEstadosGRDCONSULTFACT")).SelectedValue;
                string sDecripEstadoFactura = ((DropDownList)grdConsultaFacturas.Rows[rowNum].FindControl("ddlEstadosGRDCONSULTFACT")).SelectedItem.Text;
                string tipoFactura = ((Label)grdConsultaFacturas.Rows[rowNum].FindControl("lblTipoFacturaGRDFACTCONSUL")).Text;

                IframeDOCUPDF.Attributes["src"] = "PopupImagenesFacturas.aspx?sNumeroFactura=" + sNumeroFactura +
                                                                            "&sCodigoProveedor=" + sCodigoProveedor +
                                                                            "&sNombreProveedor=" + sNombreProveedor +
                                                                            "&sEstadoFactura=" + sEstadoFactura +
                                                                            "&sDescripEstadoFactura=" + sDecripEstadoFactura +
                                                                            "&ActivaEdicion=" + "N" +
                                                                            "&tipoFactura=" + tipoFactura;
                ModalPopupExtender_DOCUPDF.Show();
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

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VISUALIZAR DOCUMENTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VISUALIZAR DOCUMENTOS");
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

    protected void cmdBuscarProveedor_Click(object sender, EventArgs e)
    {
        if (txtCodigoProveedor.Text.Trim().Length == 0)
            return;
        try
        {
            DataSet ds = (new clsCompras((objGeneral)Session["servidor"])).cargarProveedor(txtCodigoProveedor.Text, "", "", out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                    lblNombreProveedor.Text = ds.Tables[0].Rows[0]["PROV_NOMBRES_RAZON_SOC"].ToString();
                else
                    OKMessageBox1.ShowMessage("No existe el proveedor con el código ingresado.");
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  DATOS DEL PROVEEDOR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS DEL PROVEEDOR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscarSolcitudCompra_Click(object sender, EventArgs e)
    {
        txtAuxSoliCompra.Text = "1";
        Iframe2.Attributes.Add("src", "PopupBuscaComprasAutorizadas.aspx");
        ModalPopupExtender5.OnOkScript = "NewExpanseOkayf()";
        ModalPopupExtender5.OnCancelScript = "Cancelari()";
        ModalPopupExtender5.Show();
    }

    protected void btnBuscarComprasAutoFacManu_Click(object sender, EventArgs e)
    {
        txtAuxSoliCompra.Text = "2";
        Iframe2.Attributes.Add("src", "PopupBuscaComprasAutorizadas.aspx");
        ModalPopupExtender5.OnOkScript = "NewExpanseOkayf()";
        ModalPopupExtender5.OnCancelScript = "Cancelari()";
        ModalPopupExtender5.Show();
    }

    protected void txtNumeroSolicitudFacManu_TextChanged(object sender, EventArgs e)
    {
        txtNombreProveedor.Text = null;
        txtEstablecimiento.Text = null;
        txtPuntoEmision.Text = null;
        txtSecuencias.Text = null;
        txtFechaFactura.Text = null;
        txtValorTotal.Text = null;
        txtClaveAccesoManual.Text = null;
        btnBUscaProveedor.Enabled = false;
        btnBuscaCompraSumiManual.Enabled = false;

        try
        {
            if (txtCodigoProv.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del proveedor...");
                return;
            }

            DataSet dti = (new clsCompras((objGeneral)Session["servidor"])).cargarProveedor(txtCodigoProv.Text, "", "", out sError);
            if (sError.Length == 0)
            {
                txtNombreProveedor.Text = dti.Tables[0].Rows[0]["PROV_NOMBRES_RAZON_SOC"].ToString();
                lblNombreProveedor.Text = dti.Tables[0].Rows[0]["PROV_NOMBRES_RAZON_SOC"].ToString();
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : NOMBRE PROVEEDOR");
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  NOMBRE PROVEEDOR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  NOMBRE PROVEEDOR");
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

         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  NOMBRE PROVEEDOR", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  NOMBRE PROVEEDOR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnNuevoFactMan_Click(object sender, EventArgs e)
    {
        txtNumeroSolicitudFacManu.Text = null;
        txtNumeroSolicitudCompManual.Text = null;
        txtAuxSoliCompra.Text = null;
        btnBuscarComprasAutoFacManu.Enabled = true;
        txtCodigoProv.Text = null;
        txtNombreProveedor.Text = null;
        btnBUscaProveedor.Enabled = true;
        txtEstablecimiento.Text = null;
        txtPuntoEmision.Text = null;
        txtSecuencias.Text = null;
        txtFechaFactura.Text = null;
        txtValorTotal.Text = null;
        txtClaveAccesoManual.Text = null;
        btnBuscaCompraSumiManual.Enabled = true;
    }

    protected void btnBuscaSoliSuministro_Click(object sender, EventArgs e)
    {
        txtAuxSoliCompra.Text = "3";
        Iframe2.Attributes.Add("src", "../Suministros/PopupSumBuscaSolicitudCompras.aspx");
        ModalPopupExtender5.OnOkScript = "NewExpanseOkayf()";
        ModalPopupExtender5.OnCancelScript = "Cancelari()";
        ModalPopupExtender5.Show();
    }

    protected void btnBuscaCompraSumiManual_Click(object sender, EventArgs e)
    {
        txtAuxSoliCompra.Text = "4";
        Iframe2.Attributes.Add("src", "../Suministros/PopupSumBuscaSolicitudCompras.aspx");
        ModalPopupExtender5.OnOkScript = "NewExpanseOkayf()";
        ModalPopupExtender5.OnCancelScript = "Cancelari()";
        ModalPopupExtender5.Show();
    }

    protected void txtNumeroSolicitudCompManual_TextChanged(object sender, EventArgs e)
    {
        txtNumeroSolicitudFacManu.Text = null;
        txtNombreProveedor.Text = null;
        txtEstablecimiento.Text = null;
        txtPuntoEmision.Text = null;
        txtSecuencias.Text = null;
        txtFechaFactura.Text = null;
        txtValorTotal.Text = null;
        txtClaveAccesoManual.Text = null;
        btnBUscaProveedor.Enabled = false;
        btnBuscarComprasAutoFacManu.Enabled = false;

        try
        {
            if (txtCodigoProv.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del proveedor...");
                return;
            }

            DataSet dti = (new clsCompras((objGeneral)Session["servidor"])).cargarProveedor(txtCodigoProv.Text, "", "", out sError);
            if (sError.Length == 0)
            {
                txtNombreProveedor.Text = dti.Tables[0].Rows[0]["PROV_NOMBRES_RAZON_SOC"].ToString();
                lblNombreProveedor.Text = dti.Tables[0].Rows[0]["PROV_NOMBRES_RAZON_SOC"].ToString();
            }
            else
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  NOMBRE PROVEEDOR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  NOMBRE PROVEEDOR");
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

          

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  NOMBRE PROVEEDOR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  NOMBRE PROVEEDOR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    #region CONCEPTOS
    protected void ddlConceptosGRDFACTPENDLST_SelectedIndexChanged(object sender, EventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            for (int i = 0; i < grdListaFactPendientes.Rows.Count; i++)
            {
                if (((CheckBox)grdListaFactPendientes.Rows[i].FindControl("chkSeleccionaPend")).Checked == true)
                {
                    ((TextBox)grdListaFactPendientes.Rows[i].FindControl("txtObservacionesGRDFACTPENDLST")).Text = ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlConceptosGRDFACTPENDLST")).SelectedItem.ToString();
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de cargar los Usuarios." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName + "<br>", "Exception :  CARGAR USUARIOS");
        }
    }
	#endregion

	protected void grdListaFactPendientes_PageIndexChanging(object sender, GridViewPageEventArgs e)
	{
        grdListaFactPendientes.PageIndex = e.NewPageIndex;
        DisplayCurrentPage();
    }
    void DisplayCurrentPage()
    {
        string sMensajeError, sEtiquta;

        ListaFacturasPendientes(out sMensajeError, out sEtiquta);
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiquta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiquta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

	protected void grdConsultaFacturas_PageIndexChanging(object sender, GridViewPageEventArgs e)
	{
        grdConsultaFacturas.PageIndex = e.NewPageIndex;
        DisplayCurrentPage1();

    }

	private void DisplayCurrentPage1()
	{
        brnBuscarFacturas_Click(null,null);
	}
}
