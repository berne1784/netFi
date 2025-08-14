using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDatosObjetos;
using CapaDeDatosSuministros;
using CapaDeDatosCompras;
using CapaDeValidacion;

public partial class Suministros_SumTramiteComprasSuministros : System.Web.UI.Page
{
    string sCodigoOpcion = "SUM_TRAMI_COMPRA_SUMINISTROS";
    string sSubCodigo = "SUM_PROF_COMP";
    const string CODIGO_OPCION = "SUM_TRAMI_COMPRA_SUMINISTROS";

    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            RecuperarDatosDetalleCompra("C","-1",out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            btnGuardar.Enabled = true;
            lblNewDetalle.Text = "NEW";
            lblNumeroRegistroComp.Text = "0";
        }
    }

    public void RecuperarDatosDetalleCompra(string sTipoBusqueda,string sCodigoSolcitud,out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsSuministros((objGeneral)Session["servidor"])).ListaSuminsitrosCompras(sTipoBusqueda, sCodigoSolcitud, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (sTipoBusqueda == "C")
                    {
                        grdCompraSuministros.DataSource = ds.Tables[0];
                        grdCompraSuministros.DataBind();
                    }

                    if (sTipoBusqueda == "D")
                    {
                        grdDetalle.DataSource = ds.Tables[0];
                        grdDetalle.DataBind();
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA SOLICITUD COMPRA";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA SOLICITUD COMPRA";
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

            sEtiqueta = "Exception : LISTA SOLICITUD COMPRA";
           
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

    public void GuardarTramite(string sAccion, string sCodigoSolicitud, string sCodigoProveedor,
                               string sValor, string sObservaciones, string sInputCodigoTramiteCompra,DataTable dt, out string sOutputCodigoTramiteCompra,
                               out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        lblNumeroRegistroComp.Text = "0";
        sOutputCodigoTramiteCompra = "";
        try
        {
            if ((new clsSuministros((objGeneral)Session["servidor"])).GuardaTramiteCompras(sAccion, sCodigoSolicitud,
                                                                      sCodigoProveedor, sValor, sObservaciones, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                      ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                      ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                       sInputCodigoTramiteCompra, chkCompTarDeb.Checked == true ? "S" : "N", out sOutputCodigoTramiteCompra, dt, out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD :" + sAccion + " TRAMITE";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : " + sAccion + " TRAMITE";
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

            sEtiqueta = "Exception : " + sAccion + " TRAMITE";
       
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

    public void BuscarTramitesCompras(string sTipoBusqueda, string sCodigoTramite, string sFechaInicial, string sFechaFinal,
                                  out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsSuministros((objGeneral)Session["servidor"])).ListaTramiteCompra(sTipoBusqueda, sCodigoTramite, sFechaInicial, sFechaFinal, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    lblNumeroSolicitud.Text = ds.Tables[0].Rows[0]["sum_codigo_solicitud"].ToString();
                    lblEstado.Text = ds.Tables[0].Rows[0]["descripcion_estado"].ToString();
                    lblCodigoSolicitante.Text= ds.Tables[0].Rows[0]["codigo_usu_solicitante"].ToString();
                    lblNombreSolicitante.Text = ds.Tables[0].Rows[0]["nombres_usuairo_soli"].ToString();
                    txtCodigoProveedor.Text = ds.Tables[0].Rows[0]["prov_codigo"].ToString();
                    lblProveedor.Text = ds.Tables[0].Rows[0]["prov_nombres_razon_soc"].ToString();
                    txtValorCompraProv.Text = ds.Tables[0].Rows[0]["valor"].ToString();
                    txtObservaiconesComp.Text = ds.Tables[0].Rows[0]["observaciones"].ToString();
                    chkCompTarDeb.Checked = ds.Tables[0].Rows[0]["compra_tar_deb"].ToString() == "S" ? true : false;

                    grdDetalle.DataSource = ds.Tables[1];
                    grdDetalle.DataBind();

                    btnGuardar.Enabled = false;
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : BUSCA TRAMITE COMPRAS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : BUCAR TRAMITE COMPRAS";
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

            sEtiqueta = "Exception : BUSCAR TRAMITE COMPRAS";
            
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

    public void NuevoDetalle()
    {
        txtCodigoProveedor.Text = null;
        lblProveedor.Text = null;
        txtValorCompraProv.Text = null;
        txtObservaiconesComp.Text = null;
        lblEstado.Text = null;
        lblCodigoTramiteComp.Text = null;
        lblNewDetalle.Text = "NEW";
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sEtiqueta, sMensajeError, OutputCodigoTramiteCompra;

        GuardarTramite("ELIMINAR", lblNumeroSolicitud.Text, txtCodigoProveedor.Text, txtValorCompraProv.Text,
                       txtObservaiconesComp.Text, lblCodigoTramiteComp.Text,null, out OutputCodigoTramiteCompra, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            OKMessageBox1.ShowMessage("El trámite de compra se Anulo exitosamente...");

            BuscarTramitesCompras("CD", lblCodigoTramiteComp.Text, "01/01/1900", "01/01/1900", out sMensajeError, out sEtiqueta);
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

    protected void grdCompraSuministros_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "selecionar")
        {
            string sMensajeError, sEtiqueta;

            try
            {
                NuevoDetalle();

                grdCompraSuministros.Rows[int.Parse(lblNumeroRegistroComp.Text)].BackColor = System.Drawing.Color.White;

                int sRowNum = int.Parse(e.CommandArgument.ToString());
                lblNumeroRegistroComp.Text = sRowNum.ToString();

                grdCompraSuministros.Rows[sRowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumeroSolicitud.Text = ((Label)grdCompraSuministros.Rows[sRowNum].FindControl("lblCodigoSolcitudGRDCOMSUM")).Text;
                lblCodigoSolicitante.Text = ((Label)grdCompraSuministros.Rows[sRowNum].FindControl("lblCodigoUsuSolcitanteGRDCOMSUM")).Text;
                lblNombreSolicitante.Text = ((Label)grdCompraSuministros.Rows[sRowNum].FindControl("lblNombreUsuSolcitanteGRDCOMSUM")).Text;

                RecuperarDatosDetalleCompra("D", lblNumeroSolicitud.Text, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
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

                

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR SOLICITUD COMPRA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR SOLICITUD COMPRA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "eliminar")
        {
            string sPv_Error, mensajeError, etiqueta;

            try
            {
                int sRowNum = int.Parse(e.CommandArgument.ToString());

                if ((new clsSuministros((objGeneral)Session["servidor"])).eliminaSolicitudBandeja(((Label)grdCompraSuministros.Rows[sRowNum].FindControl("lblCodigoSolcitudGRDCOMSUM")).Text,out sPv_Error, out sError))
                {
                    if (sPv_Error.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("La información se eliminó exitosamente");

                        RecuperarDatosDetalleCompra("C", "-1", out mensajeError, out etiqueta);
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
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: ELIMINAR SOLICITUD", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: ELIMINAR SOLICITUD");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: ELIMINAR SOLICITUD", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: ELIMINAR SOLICITUD");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR SOLICITUD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR SOLICITUD");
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
            DataSet dti = (new clsCompras((objGeneral)Session["servidor"])).cargarProveedor(txtCodigoProveedor.Text, "", "", out sError);
            if (sError.Length == 0)
            {
                lblProveedor.Text = dti.Tables[0].Rows[0]["PROV_NOMBRES_RAZON_SOC"].ToString();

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
        catch
        {
            lblProveedor.Text = "No Existe el Proveedor";
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("SumTramiteComprasSuministros.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sEtiqueta, sMensajeError, sOutputCodigoTramiteCompra;

        if (lblNumeroSolicitud.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No se puede guardar debido a que no existe el número de la solicitud...");
            return;
        }

        if (grdDetalle.Rows.Count == 0)
        {
            OKMessageBox1.ShowMessage("No se puede guardar por que no existe el detalle...");
            return;
        }

        DataTable dtT = new DataTable();

        dtT.Columns.Add("PROD_CODIGO");
        dtT.Columns.Add("CANTIDAD");

        for (int i = 0; i < grdDetalle.Rows.Count; i++)
        {
            DataRow dw = dtT.NewRow();

            dw["PROD_CODIGO"] = ((Label)grdDetalle.Rows[i].FindControl("lblProdCodigoGRDDET")).Text;
            dw["CANTIDAD"] = ((Label)grdDetalle.Rows[i].FindControl("lblProdCantidadGRDDET")).Text;

            dtT.Rows.Add(dw);
        }

        GuardarTramite("GRABAR", lblNumeroSolicitud.Text, txtCodigoProveedor.Text, txtValorCompraProv.Text,
                       txtObservaiconesComp.Text, lblCodigoTramiteComp.Text, dtT, out sOutputCodigoTramiteCompra, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            btnGuardar.Enabled = false;
            lblCodigoTramiteComp.Text = sOutputCodigoTramiteCompra;
            OKMessageBox1.ShowMessage("La Información se ha guardado exitosamente...");

            BuscarTramitesCompras("CD", lblCodigoTramiteComp.Text, "01/01/1900", "01/01/1900", out sMensajeError, out sEtiqueta);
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

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        if (lblCodigoTramiteComp.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No se puede eliminar debido a que no existe el código del tramite...");
            return;
        }

        SINOMessageBox1.ShowMessage("¿Esta seguro de Elimiar el tramite de compra?");
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "PopupSumBuscaTramiteCompra.aspx");
        ModalPopupExtender2.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender2.OnCancelScript = "Cancelari()";
        ModalPopupExtender2.Show();
    }

    protected void txtCodigoTramiteComp_TextChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        lblCodigoTramiteComp.Text = txtCodigoTramiteComp.Text;
        BuscarTramitesCompras("CD", lblCodigoTramiteComp.Text, "01/01/1900", "01/01/1900", out sMensajeError, out sEtiqueta);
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

    protected void btnDocumentologia_Click(object sender, EventArgs e)
    {
        string sCodigoProveedor = txtCodigoProveedor.Text;
        string sID = lblNumeroRegistroComp.Text;

        if (sCodigoProveedor.Length == 0)
        {
            OKMessageBox1.ShowMessage("No se puede cargar la documentologia por que no existe el código del proveedor...");
            return;
        }

        if (lblNumeroRegistroComp.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("NO se puede cargar la documentologia por que no exite el código del tramite de la compra.");
            return;
        }

        string sActiva = "A";
        IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + "0" + "&NUMERO_OPERACION=" + sCodigoProveedor + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + sID;
        ModalPopupExtender_DOCUFIN.Show();
    }
}