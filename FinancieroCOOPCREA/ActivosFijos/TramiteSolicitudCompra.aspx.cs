using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDatosObjetos;
using CapaDeDatosActivosFijos;
using CapaDeDatosCompras;
using CapaDeValidacion;

public partial class ActivosFijos_TramiteSolicitudCompra : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    string sCodigoOpcion = "TRAMI_COMP_ACT_FIJOS";
    string sSubCodigo = "ACTFIJO_TRAMITE";
    const string CODIGO_OPCION = "TRAMI_COMP_ACT_FIJOS";

    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            rblTipoBusqueda_SelectedIndexChanged(null, null);

            dsActivosFijos.dtDetalleProformasSoliCompraDataTable dtDetalle = new dsActivosFijos.dtDetalleProformasSoliCompraDataTable();
            ViewState.Add("detalle", dtDetalle);
            grdDetalleProformas.DataSource = dtDetalle;
            grdDetalleProformas.DataBind();

            dsActivosFijos.dtDetalleSoliCompraDataTable dtDetalleSoliComp = new dsActivosFijos.dtDetalleSoliCompraDataTable();
            ViewState.Add("detalleSoliComp", dtDetalleSoliComp);
            grdDetalleSolicitudCompra.DataSource = dtDetalleSoliComp;
            grdDetalleSolicitudCompra.DataBind();

            lblNewDetalle.Text = "NEW";
            lblNumeroRegistroComp.Text = "0";
        }
    }

    public void RecuperarDatosDetalleCompra(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaActivosFijosEntrega("A", "C", "0",rblTipoBusqueda.SelectedValue,out sError);
            if (sError.Length == 0)
            {
                grdDetalleSoliCompra.DataSource = ds.Tables[0];
                grdDetalleSoliCompra.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : RECUPERAR DETALLE SOLI. COMPRA";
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

            sEtiqueta = "Exception : RECUPERAR DETALLE SOLI. COMPRA";
            sMensajeError = "Ha ocurrido un error al momento de listar el detalle de la Asignación de los Bienes ..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    public void NuevoDetalle()
    {
        txtCodigoProveedor.Text = null;
        lblProveedor.Text = null;
        txtValorCompraProv.Text = null;
        txtObservaiconesComp.Text = null;
        lblNewDetalle.Text = "NEW";
    }

    public void GuardarTramite(string sAccion, out string sOutCodigoTramiteCompra, out string sMensajeError, out string sEtiqueta)
    {
        sOutCodigoTramiteCompra = "";
        sEtiqueta = "";
        sMensajeError = "";
        lblNumeroRegistroComp.Text = "0";
        try
        {
            //--cambiamos el esta de P a A para que se cargue en la pantalla de autorizaciones sin seleccionar la proforma.
            if ((new clsActivosFijos((objGeneral)Session["servidor"])).GuardarTramiteCompra(sAccion, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                        ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                        ((objUsario)Session["usuarios"]).SNombreMaquina, "A", txtDescripcionCompra.Text,(DataTable)ViewState["detalle"], 
                                                                        (DataTable)ViewState["detalleSoliComp"], lblNumeroTramiteCompra.Text,out sOutCodigoTramiteCompra, 
                                                                        out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE BD : GUARDAR";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR";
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void EliminarDetalleRegistro(string sActCodigoTramiteComp, string sNumeroSolicitud, string sID, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        lblNumeroRegistroComp.Text = "0";
        try
        {
            if ((new clsActivosFijos((objGeneral)Session["servidor"])).EliminarRegistroSoliCompra(sActCodigoTramiteComp,sNumeroSolicitud,sID, out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : ELIMINAR DETALLE";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : ELIMINAR DETALLE";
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR ", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void RecueperarInformacion(string sCodigoTramiteCompra, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        lblNumeroRegistroComp.Text = "0";

        try
        {
            txtDescripcionCompra.Text = null;

            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).BusquedaTramiteActFijos("CD", sCodigoTramiteCompra, "01/01/1900", "01/01/1900", out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    //*****CACBECERA****

                    lblNumeroTramiteCompra.Text = ds.Tables[0].Rows[0]["act_codigo_tramite_comp"].ToString();

                    if (ds.Tables[0].Rows[0]["estado_tramite_comp"].ToString() == "P")
                    {
                        lblEstado.ForeColor = System.Drawing.Color.DarkGreen;
                        lblEstado.Text = "PENDIENTE";
                    }

                    if (ds.Tables[0].Rows[0]["estado_tramite_comp"].ToString() == "E")
                    {
                        lblEstado.ForeColor = System.Drawing.Color.DarkRed;
                        lblEstado.Text = "ELIMINADO";
                    }

                    if (ds.Tables[0].Rows[0]["estado_tramite_comp"].ToString() == "T")
                    {
                        lblEstado.ForeColor = System.Drawing.Color.DarkBlue;
                        lblEstado.Text = "TRAMITADO";
                    }

                    lblEstadoAUX.Text = ds.Tables[0].Rows[0]["estado_tramite_comp"].ToString();

                    txtDescripcionCompra.Text = ds.Tables[0].Rows[0]["descripcion_trami_compra"].ToString(); 

                    //*****DETALLE PROFORMAS****
                    dsActivosFijos.dtDetalleProformasSoliCompraDataTable dtDetalle = new dsActivosFijos.dtDetalleProformasSoliCompraDataTable();
                    dtDetalle.Merge(ds.Tables[0], true, MissingSchemaAction.Ignore);
                    ViewState.Add("detalle", dtDetalle);
                    grdDetalleProformas.DataSource = dtDetalle;
                    grdDetalleProformas.DataBind();

                    //*****DETALLE****
                    dsActivosFijos.dtDetalleSoliCompraDataTable dtDetalleSoliComp = new dsActivosFijos.dtDetalleSoliCompraDataTable();
                    dtDetalleSoliComp.Merge(ds.Tables[1], true, MissingSchemaAction.Ignore);
                    ViewState.Add("detalleSoliComp", dtDetalleSoliComp);
                    grdDetalleSolicitudCompra.DataSource = dtDetalleSoliComp;
                    grdDetalleSolicitudCompra.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : RECUPERAR DATOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : RECUPERAR DATOS";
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RECUPERAR DATOS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REUPERAR DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sOutCodigoTramiteCompra, sEtiqueta, sMensajeError;

        GuardarTramite("ELIMINAR", out sOutCodigoTramiteCompra, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            OKMessageBox1.ShowMessage("El trámite de compra se Anulo exitosamente...");

            RecueperarInformacion(lblNumeroTramiteCompra.Text, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            }

            RecuperarDatosDetalleCompra(out sMensajeError, out sEtiqueta);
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
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
        }
    }

    protected void grdDetalleSoliCompra_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "selecionar")
        {
            try
            {
                grdDetalleSoliCompra.Rows[int.Parse(lblNumeroRegistroComp.Text)].BackColor = System.Drawing.Color.White;

                int sRowNum = int.Parse(e.CommandArgument.ToString());
                lblNumeroRegistroComp.Text = sRowNum.ToString();

                grdDetalleSoliCompra.Rows[sRowNum].BackColor = System.Drawing.Color.Yellow;

                DataTable dtDetalleSoliComp = (DataTable)ViewState["detalleSoliComp"];

                DataRow[] resulta = dtDetalleSoliComp.Select("NUMERO_SOLICITUD='" + ((Label)grdDetalleSoliCompra.Rows[sRowNum].FindControl("lblNumeroSolicitudGRDDEPCOM")).Text + "' and ID='"
                                                                                  + ((Label)grdDetalleSoliCompra.Rows[sRowNum].FindControl("lblIdGRDDEPCOM")).Text + "'");
                if (resulta.Count() == 0)
                {
                    dtDetalleSoliComp.Rows.Add(((Label)grdDetalleSoliCompra.Rows[sRowNum].FindControl("lblNumeroSolicitudGRDDEPCOM")).Text,//--NUMERO_SOLICITUD
                                           ((Label)grdDetalleSoliCompra.Rows[sRowNum].FindControl("lblIdGRDDEPCOM")).Text,//--ID
                                           ((Label)grdDetalleSoliCompra.Rows[sRowNum].FindControl("lblDescripcionDepartamentoGRDDEPCOM")).Text, //--DEP_DESCRIPCION
                                           ((Label)grdDetalleSoliCompra.Rows[sRowNum].FindControl("lblDescripcionUsuarioGRDDEPCOM")).Text,//--USU_NOMBRES
                                           ((Label)grdDetalleSoliCompra.Rows[sRowNum].FindControl("lblCodigoBienServicioGRDDEPCOM")).Text,//--GB_CODIGO
                                           ((Label)grdDetalleSoliCompra.Rows[sRowNum].FindControl("lblDescripcionBienServicioGRDDEPCOM")).Text,//--GB_DESCRIPCION
                                           ((Label)grdDetalleSoliCompra.Rows[sRowNum].FindControl("lblCantidadGRDDEPCOM")).Text//--CANTIDAD_REALIZA_COMPRA
                                           );

                    ViewState["detalleSoliComp"] = dtDetalleSoliComp;
                    grdDetalleSolicitudCompra.DataSource = dtDetalleSoliComp;
                    grdDetalleSolicitudCompra.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage("La Solicitud seleccionada ya se agrego anteriormente....");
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR ACTIVO FIJO COMPRA", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR ACTIVO FIJO COMPRA");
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
            string sMensajeError, sEtiqueta;

            int sRowNum = int.Parse(e.CommandArgument.ToString());
            lblNumeroRegistroComp.Text = sRowNum.ToString();

            grdDetalleSoliCompra.Rows[sRowNum].BackColor = System.Drawing.Color.Yellow;

            try
            {
                if ((new clsActivosFijos((objGeneral)Session["servidor"]))._anulaOrdenCompra(((Label)grdDetalleSoliCompra.Rows[sRowNum].FindControl("lblNumeroSolicitudGRDDEPCOM")).Text,
                                                                                             ((Label)grdDetalleSoliCompra.Rows[sRowNum].FindControl("lblIdGRDDEPCOM")).Text,
                                                                                              out sPV_Error, out sError))
                {
                    if (sPV_Error.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("La solicitud fue anulada exitosamente");

                        RecuperarDatosDetalleCompra(out sMensajeError, out sEtiqueta);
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
                        OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : ANULAR COMPRA");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : ANULAR COMPRA");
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de eliminar la información." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : ELIMINAR ACTIVO FIJO COMPRA");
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

    protected void grdDetalleProformas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdDetalleProformas.Rows.Count; i++)
                    grdDetalleProformas.Rows[i].BackColor = System.Drawing.Color.White;


                lblNewDetalle.Text = "MODIFICA";

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdDetalleProformas.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumeroGRID.Text = rowNum.ToString();

                txtCodigoProveedor.Text = ((Label)grdDetalleProformas.Rows[rowNum].FindControl("lblCodigoProveedorGRDDETPROF")).Text;
                lblProveedor.Text = ((Label)grdDetalleProformas.Rows[rowNum].FindControl("lblNombreProveedorGRDDETPROF")).Text;
                txtValorCompraProv.Text = ((Label)grdDetalleProformas.Rows[rowNum].FindControl("lblValorGRDDETPROF")).Text;
                txtObservaiconesComp.Text = ((Label)grdDetalleProformas.Rows[rowNum].FindControl("lblObservacionesGRDDETPROF")).Text;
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


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: SELECCIONAR REGISTRO", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: SELECCIONAR REGISTRO");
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
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                DataTable dtDetalle = (DataTable)ViewState["detalle"];
                dtDetalle.Rows.RemoveAt(rowNum);
                ViewState["detalle"] = dtDetalle;
                grdDetalleProformas.DataSource = dtDetalle;
                grdDetalleProformas.DataBind();

                NuevoDetalle();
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de Eliminar el registro..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea + "<br>" +
                                          "Nombre del Archivo: " + fileName, "Exception : ELIMINAR REGISTRO");
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: ELIMINAR REGISTRO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: ELIMINAR REGISTRO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "proforma")
        {
            try
            {
                for (int i = 0; i < grdDetalleProformas.Rows.Count; i++)
                    grdDetalleProformas.Rows[i].BackColor = System.Drawing.Color.White;


                int rowNum = int.Parse(e.CommandArgument.ToString());
                grdDetalleProformas.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;


                string sCodigoProveedor = ((Label)grdDetalleProformas.Rows[rowNum].FindControl("lblCodigoProveedorGRDDETPROF")).Text;
                
                if (sCodigoProveedor.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede cargar la documentologia por que no existe el código del proveedor...");
                    return;
                }

                if (lblNumeroTramiteCompra.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que guardar la información para agregar la proforma...");
                    return;
                }

                string sActiva = "A";
                IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + "0" + "&NUMERO_OPERACION=" + sCodigoProveedor + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + lblNumeroTramiteCompra.Text;
                ModalPopupExtender_DOCUFIN.Show();

            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: Digitalizar", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: Digitalizar");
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
        string sMensajeError, sEtiqueta;

        txtCodigoProveedor.Text = null;
        lblProveedor.Text = null;
        txtValorCompraProv.Text = null;
        txtObservaiconesComp.Text = null;
        lblNumeroTramiteCompra.Text = null;

        dsActivosFijos.dtDetalleProformasSoliCompraDataTable dtDetalle = new dsActivosFijos.dtDetalleProformasSoliCompraDataTable();
        ViewState.Add("detalle", dtDetalle);
        grdDetalleProformas.DataSource = dtDetalle;
        grdDetalleProformas.DataBind();

        dsActivosFijos.dtDetalleSoliCompraDataTable dtDetalleSoliComp = new dsActivosFijos.dtDetalleSoliCompraDataTable();
        ViewState.Add("detalleSoliComp", dtDetalleSoliComp);
        grdDetalleSolicitudCompra.DataSource = dtDetalleSoliComp;
        grdDetalleSolicitudCompra.DataBind();

        lblNewDetalle.Text = "NEW";
        lblNumeroRegistroComp.Text = "0";

        lblEstado.Text = null;
        lblEstadoAUX.Text = null;

        RecuperarDatosDetalleCompra(out sMensajeError, out sEtiqueta);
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

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sOutCodigoTramiteCompra, sEtiqueta, sMensajeError;

        if (grdDetalleProformas.Rows.Count == 0)
        {
            OKMessageBox1.ShowMessage("No se puede guardar el Trámite de la Compra por que no existen las proformas...");
            return;
        }

        if (grdDetalleSolicitudCompra.Rows.Count == 0)
        {
            OKMessageBox1.ShowMessage("No se puede guardar el Trámite de la Compra por que no existe el detalle...");
            return;
        }

        if (lblEstadoAUX.Text.Length != 0)
        {
            if (lblEstadoAUX.Text != "P")
            {
                OKMessageBox1.ShowMessage("Solo se puede actualizar la información cuando el estado del tramita es Pendiente...");
                return;
            }
        }

        if (txtDescripcionCompra.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que ingresar la descripción del tramite de compra...");
            return;
        }

        GuardarTramite("GRABAR",out sOutCodigoTramiteCompra, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            lblNumeroTramiteCompra.Text = sOutCodigoTramiteCompra;
            OKMessageBox1.ShowMessage("La Información se ha guardado exitosamente...");

            RecueperarInformacion(lblNumeroTramiteCompra.Text, out sMensajeError, out sEtiqueta);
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

            RecuperarDatosDetalleCompra(out sMensajeError, out sEtiqueta);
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
        if (grdDetalleSolicitudCompra.Rows.Count == 0)
        {
            OKMessageBox1.ShowMessage("No se puede eliminar el Trámite de la Compra por que no existe el detalle...");
            return;
        }

        if (grdDetalleProformas.Rows.Count == 0)
        {
            OKMessageBox1.ShowMessage("No se puede eliminar el Trámite de la Compra por que no existe el detalle de las proformas...");
            return;
        }

        if (lblEstadoAUX.Text != "P")
        {
            OKMessageBox1.ShowMessage("Solo se puede eliminar el Trámite cuando el estado es Pendiente...");
            return;
        }

        if (lblNumeroTramiteCompra.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No se puede eliminar debido a que no existe el número de trámite");
            return;
        }

        SINOMessageBox1.ShowMessage("¿Esta seguro de Elimiar el tramite de compra?");
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        Iframe2.Attributes.Add("src", "PopupBusquedaTramiteActFijos.aspx");
        ModalPopupExtender5.OnOkScript = "NewExpanseOkayf()";
        ModalPopupExtender5.OnCancelScript = "Cancelari()";
        ModalPopupExtender5.Show();
    }

    protected void txtNumeroSolicitud_TextChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        RecueperarInformacion(txtNumeroSolicitud.Text, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        if (txtCodigoProveedor.Text.Length != 0 && lblProveedor.Text.Length != 0 &&
            txtValorCompraProv.Text.Length != 0 && txtObservaiconesComp.Text.Length != 0)
        {
            if (lblNewDetalle.Text == "NEW")
            {
                try
                {
                    DataTable dtDetalle = (DataTable)ViewState["detalle"];

                    dtDetalle.Rows.Add(txtCodigoProveedor.Text,//--PROV_CODIGO
                                       lblProveedor.Text,//--PROV_NOMBRES_RAZON_SOC
                                       txtValorCompraProv.Text,//--VALOR
                                       txtObservaiconesComp.Text//--OBSERVACIONES
                                       );

                    ViewState["detalle"] = dtDetalle;
                    grdDetalleProformas.DataSource = dtDetalle;
                    grdDetalleProformas.DataBind();

                    NuevoDetalle();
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

                    

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: AGREGAR NUEVO DETALLEr", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: AGREGAR NUEVO DETALLE");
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
                try
                {
                    int rowNum = Convert.ToInt32(lblNumeroGRID.Text);
                    DataTable dtdetalle = (DataTable)ViewState["detalle"];

                    dtdetalle.Rows[rowNum]["PROV_CODIGO"] = txtCodigoProveedor.Text;
                    dtdetalle.Rows[rowNum]["PROV_NOMBRES_RAZON_SOC"] = lblProveedor.Text;
                    dtdetalle.Rows[rowNum]["VALOR"] = txtValorCompraProv.Text;
                    dtdetalle.Rows[rowNum]["OBSERVACIONES"] = txtObservaiconesComp.Text;

                    ViewState["detalle"] = dtdetalle;
                    grdDetalleProformas.DataSource = dtdetalle;
                    grdDetalleProformas.DataBind();

                    lblNewDetalle.Text = "NEW";
                    NuevoDetalle();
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

                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ACTUALIZAR DETALLE", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ACTUALIZAR DETALLE");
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
            OKMessageBox1.ShowMessage("Tiene que completar la información del detalle...");
        }
    }

    protected void grdDetalleSolicitudCompra_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            string sMensajeError, sEtiqueta;
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                if (lblNumeroTramiteCompra.Text.Length == 0)
                {
                    DataTable dtDetalleSoliComp = (DataTable)ViewState["detalleSoliComp"];
                    dtDetalleSoliComp.Rows.RemoveAt(rowNum);
                    ViewState["detalleSoliComp"] = dtDetalleSoliComp;

                    grdDetalleSolicitudCompra.DataSource = dtDetalleSoliComp;
                    grdDetalleSolicitudCompra.DataBind();
                }
                else
                {
                    if (lblEstadoAUX.Text != "P")
                    {
                        OKMessageBox1.ShowMessage("Solo se pueden eliminar el detalle cuando la solicitud esta PENDIENTE.");
                        return;
                    }

                    EliminarDetalleRegistro(lblNumeroTramiteCompra.Text, ((Label)grdDetalleSolicitudCompra.Rows[rowNum].FindControl("lblNumeroSolicitudGRDDETCOMP")).Text, 
                                           ((Label)grdDetalleSolicitudCompra.Rows[rowNum].FindControl("lblIdGRDDETCOM")).Text, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length == 0)
                    {
                        RecueperarInformacion(lblNumeroTramiteCompra.Text, out sMensajeError, out sEtiqueta);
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

                        RecuperarDatosDetalleCompra(out sMensajeError, out sEtiqueta);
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR SOLICITUD", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        RecuperarDatosDetalleCompra(out sMensajeError, out sEtiqueta);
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
}