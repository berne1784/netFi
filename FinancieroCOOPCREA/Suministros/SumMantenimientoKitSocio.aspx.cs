using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Diagnostics;
using System.Data;
using CapaDeDatosSuministros;
using CapaDatosObjetos;
using CapaDeValidacion;

public partial class Suministros_SumMantenimientoKitSocio : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "PREMIOS_GEN_PREMIOS";

    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        if (!IsPostBack)
        {
            dsKitSocio.dtDetalleKitDataTable dtDetalle = new dsKitSocio.dtDetalleKitDataTable();
            ViewState.Add("detalleKit", dtDetalle);
            grdKitSocios.DataSource = dtDetalle;
            grdKitSocios.DataBind();

            lblNewDetalle.Text = "NEW";
        }
    }

    public void BuscarSuministros(string sTipoBusqueda, string sCodigoDescripcion, string sFechaInicial, string sFechaFinal,
                                  out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsSuministros((objGeneral)Session["servidor"])).BuscarSuministros(sTipoBusqueda, sCodigoDescripcion, sFechaInicial, sFechaFinal, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    lblNombreProducto.Text = ds.Tables[0].Rows[0]["PROD_DESCRIPCION"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : BUSCAR SUMINISTROS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : BUCAR SUMINISTROS";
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

            sEtiqueta = "Exception : BUSCAR SUMINISTROS";
            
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

    public void BuscaProductos(string sTipoBusqueda, string sCodigoDescripcion, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsKits((objGeneral)Session["servidor"])).LisProductosKits(sTipoBusqueda, sCodigoDescripcion, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdProductos.DataSource = ds.Tables[0];
                    grdProductos.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : BUSCAR PRODUCTOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : BUCAR PRODUCTOS";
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

            sEtiqueta = "Exception : BUSCAR PRODUCTOS";
      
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

    public void BuscaKit(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsKits((objGeneral)Session["servidor"])).BuscaKits("CD",lblCodigoKIT.Text,"01/01/1900", "01/01/1900", ((objUsario)Session["usuarios"]).SCodSuc,out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    lblCodigoEstado.Text = ds.Tables[0].Rows[0]["estado"].ToString();
                    if (ds.Tables[0].Rows[0]["estado"].ToString() == "A" || ds.Tables[0].Rows[0]["estado"].ToString() == "E")
                    {
                        btnGuardar.Enabled = false;
                        btnEliminar.Enabled = false;
                    }
                    else
                    {
                        btnGuardar.Enabled = true;
                        btnEliminar.Enabled = true;
                    }


                    lblDescripcionEstado.Text = ds.Tables[0].Rows[0]["descripcion_estado"].ToString();
                    txtDescripcion.Text = ds.Tables[0].Rows[0]["descripcion"].ToString();

                    //*****DETALLE****
                    dsKitSocio.dtDetalleKitDataTable dtDetalle = new dsKitSocio.dtDetalleKitDataTable();
                    dtDetalle.Merge(ds.Tables[1], true, MissingSchemaAction.Ignore);
                    ViewState.Add("detalleKit", dtDetalle);
                    grdKitSocios.DataSource = dtDetalle;
                    grdKitSocios.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : BUSCA KIT";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : BUCA KIT";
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

            sEtiqueta = "Exception : BUSCA KIT";
          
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

    protected void txtCodigoKIT_TextChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        lblCodigoKIT.Text = txtCodigoKIT.Text;

        BuscaKit(out sMensajeError, out sEtiqueta);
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

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("SumMantenimientoKitSocio.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sOUTPUTCodigoKit = "", sMensajeError = "", sEtiqueta;
        
        try
        {
            if (grdKitSocios.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el detalle.");
                return;
            }

            for (int i = 0; i < 1; i++)
            {
                if ((new clsKits((objGeneral)Session["servidor"])).GuardarKits("GRABAR", txtDescripcion.Text, lblCodigoEstado.Text,
                                                                  ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                  ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                  ((objUsario)Session["usuarios"]).SNombreMaquina, lblCodigoKIT.Text, (DataTable)ViewState["detalleKit"],
                                                                  out sOUTPUTCodigoKit, out sPV_Error, out sError))
                {
                    if (sPV_Error.Length != 0)
                    {
                        sMensajeError += "MENSAJE_BD : GUARDAR " + sPV_Error + "<br>";
                    }
                }
                else
                {
                    sMensajeError += "ERROR : GUARDAR" + sError + "<br>";
                }
            }

            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError);
            }
            else
            {
                OKMessageBox1.ShowMessage("El premio se genero exitosamente.");

                lblCodigoKIT.Text = sOUTPUTCodigoKit;

                BuscaKit(out sMensajeError, out sEtiqueta);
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

       

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR INFORMACIÓN", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR INFORMACIÓN");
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
        SINOMessageBox1.ShowMessage("¿Esta seguro de eliminar la información?");
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sOUTPUTCodigoKit, sMensajeError, sEtiqueta;

        try
        {
            if (lblCodigoKIT.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que recuperar la información para eliminarla.");
                return;
            }

            if ((new clsKits((objGeneral)Session["servidor"])).GuardarKits("ELIMINAR", txtDescripcion.Text, lblCodigoEstado.Text,
                                                              ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                              ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                              ((objUsario)Session["usuarios"]).SNombreMaquina, lblCodigoKIT.Text, null,
                                                              out sOUTPUTCodigoKit, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La información se eliminó exitosamente.");

                    BuscaKit(out sMensajeError, out sEtiqueta);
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
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE_BD : ELIMINAR");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR: ELIMINAR");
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR INFORMACIÓN", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR INFORMACIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdKitSocios_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdKitSocios.Rows.Count; i++)
                    grdKitSocios.Rows[i].BackColor = System.Drawing.Color.White;


                lblNewDetalle.Text = "MODIFICA";

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdKitSocios.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumeroGRID.Text = rowNum.ToString();

                lblCodigoProductoAUX.Text = ((Label)grdKitSocios.Rows[rowNum].FindControl("lblCodigoProductoGRDSUM")).Text;
                txtCodigoProducto.Text = ((Label)grdKitSocios.Rows[rowNum].FindControl("lblCodigoProductoGRDSUM")).Text;
                lblNombreProducto.Text = ((Label)grdKitSocios.Rows[rowNum].FindControl("lblDescripcionProductoGRDSUM")).Text;
                txtCantidad.Text = ((Label)grdKitSocios.Rows[rowNum].FindControl("lblCantidadGRDSUM")).Text;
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

                

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR REGISTRO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR REGISTRO");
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
                DataTable dtDetalle = (DataTable)ViewState["detalleKit"];
                dtDetalle.Rows.RemoveAt(rowNum);
                ViewState["detalleKit"] = dtDetalle;
                grdKitSocios.DataSource = dtDetalle;
                grdKitSocios.DataBind();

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

                

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR REGISTRO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR REGISTRO");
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

    protected void btnBuscaProducto_Click(object sender, EventArgs e)
    {
        //string sMensajeError, sEtiqueta;

        grdProductos.DataSource = null;
        grdProductos.DataBind();
        rblTipoBusqueda.SelectedIndex = 0;
        rblTipoBusqueda_SelectedIndexChanged(null, null);

        /*BuscaProductos(rblTipoBusqueda.SelectedValue, txtCodigoDescripcion.Text, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            return;
        }*/

        ModalPopupExtender3.Show();
    }

    protected void btnBuscaNombreProducto_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        BuscarSuministros("COD", txtCodigoProducto.Text, "01/01/1900", "01/01/1900", out sMensajeError, out sEtiqueta);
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

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblEtiquetaCodDescrip.Text = null;
        txtCodigoDescripcion.Text = null;
        txtCodigoDescripcion.Enabled = false;

        if (rblTipoBusqueda.SelectedValue == "DES")
        {
            lblEtiquetaCodDescrip.Text = "Descripción";
            txtCodigoDescripcion.Enabled = true;
        }

        if (rblTipoBusqueda.SelectedValue == "COD")
        {
            lblEtiquetaCodDescrip.Text = "Código";
            txtCodigoDescripcion.Enabled = true;
        }

        ModalPopupExtender3.Show();
    }

    protected void btnBuscaProductos_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        grdProductos.DataSource = null;
        grdProductos.DataBind();

        try
        {
            if (rblTipoBusqueda.SelectedValue == "DES")
            {
                if (txtCodigoDescripcion.Text.Length == 0)
                {
                    ModalPopupExtender3.Show();
                    lblMensajeBuscaProductos.Text = "Tiene que ingresar la descripción del suministro...";
                    return;
                }
            }

            if (rblTipoBusqueda.SelectedValue == "COD")
            {
                if (txtCodigoDescripcion.Text.Length == 0)
                {
                    ModalPopupExtender3.Show();
                    lblMensajeBuscaProductos.Text = "Tiene que ingresar el código del suministro...";
                    return;
                }
            }


            BuscaProductos(rblTipoBusqueda.SelectedValue, txtCodigoDescripcion.Text, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                ModalPopupExtender3.Show();
                lblMensajeBuscaProductos.Text = sEtiqueta + "<br>" + sMensajeError;
                return;
            }
            else
            {
                ModalPopupExtender3.Show();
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

            ModalPopupExtender3.Show();
            lblMensajeBuscaProductos.Text = "Exception : BUSCAR PRODUCTOS<br>" +
                                            "Ha ocurrido un error al momento de buscar los productos..." + "<br>" +
                                            "Mensaje de Error: " + ex.Message + "<br>" +
                                            "Número Línea: " + linea;
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR PRODUCTOS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR PRODUCTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnCargarProductos_Click(object sender, EventArgs e)
    {
        string sProductosAgregados = "";
        try
        {
            for (int i = 0; i < grdProductos.Rows.Count; i++)
            {
                if (((TextBox)grdProductos.Rows[i].FindControl("txtCantidadSolicitadaGRDSUM")).Text.Length != 0 &&
                    Convert.ToDecimal(((TextBox)grdProductos.Rows[i].FindControl("txtCantidadSolicitadaGRDSUM")).Text) > 0)
                {
                    DataTable dtDetalle = (DataTable)ViewState["detalleKit"];

                    DataRow[] resulta = dtDetalle.Select("PROD_CODIGO='" + ((Label)grdProductos.Rows[i].FindControl("lblCodigoSuministroGRDSUM")).Text + "'");

                    if (resulta.Count() == 0)
                    {
                        dtDetalle.Rows.Add(((Label)grdProductos.Rows[i].FindControl("lblCodigoSuministroGRDSUM")).Text,//--PROD_CODIGO
                                           ((Label)grdProductos.Rows[i].FindControl("lblDescripcionSuministroGRDSUM")).Text,//--PROD_DESCRIPCION
                                           ((TextBox)grdProductos.Rows[i].FindControl("txtCantidadSolicitadaGRDSUM")).Text//--CANTIDAD
                                           );

                        ViewState["detalleKit"] = dtDetalle;
                        grdKitSocios.DataSource = dtDetalle;
                        grdKitSocios.DataBind();
                    }
                    else
                    {
                        sProductosAgregados = sProductosAgregados + ((Label)grdProductos.Rows[i].FindControl("lblCodigoSuministroGRDSUM")).Text + " "
                                                                  + ((Label)grdProductos.Rows[i].FindControl("lblDescripcionSuministroGRDSUM")).Text + "<br>";
                    }
                }
            }

            if (sProductosAgregados.Length != 0)
            {
                OKMessageBox1.ShowMessage("Los siguientes productos no se cargaron debido a que ya se agrego anteriormente.<br>" +
                                          "" + sProductosAgregados);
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

            ModalPopupExtender3.Show();
            lblMensajeBuscaProductos.Text = "Exception : CARGAR SUMINISTROS<br>" +
                                            "Ha ocurrido un error al momento de cargar los suministros..." + "<br>" +
                                            "Mensaje de Error: " + ex.Message + "<br>" +
                                            "Número Línea: " + linea;
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR SUMINISTROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR SUMINISTROS");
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
        txtCodigoProducto.Text = null;
        lblNombreProducto.Text = null;
        txtCantidad.Text = null;
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        if (txtCodigoProducto.Text.Length == 0 || lblNombreProducto.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe los datos del producto...");
            return;
        }

        if (txtCantidad.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que ingresar la cantidad...");
            return;
        }

        if (lblNewDetalle.Text == "NEW")
        {
            for (int i = 0; i < grdKitSocios.Rows.Count; i++)
            {
                if (((Label)grdKitSocios.Rows[i].FindControl("lblCodigoProductoGRDSUM")).Text == txtCodigoProducto.Text)
                {
                    OKMessageBox1.ShowMessage("No se puede agregar el producto debido a que ya se encuentra en le detalle.");
                    return;
                }
            }


            try
            {
                DataTable dtDetalle = (DataTable)ViewState["detalleKit"];

                dtDetalle.Rows.Add(txtCodigoProducto.Text,//--PROD_CODIGO
                                   lblNombreProducto.Text,//--PROD_DESCRIPCION
                                   txtCantidad.Text//--CANTIDAD
                                   );

                ViewState["detalleKit"] = dtDetalle;
                grdKitSocios.DataSource = dtDetalle;
                grdKitSocios.DataBind();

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

               

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR NUEVO DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR NUEVO DETALLE");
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
                if (lblCodigoProductoAUX.Text != txtCodigoProducto.Text)
                {
                    for (int i = 0; i < grdKitSocios.Rows.Count; i++)
                    {
                        if (((Label)grdKitSocios.Rows[i].FindControl("lblCodigoProductoGRDSUM")).Text == txtCodigoProducto.Text)
                        {
                            OKMessageBox1.ShowMessage("No se puede agregar el suministro debido a que ya se encuentra en le detalle.");
                            return;
                        }
                    }
                }

                int rowNum = Convert.ToInt32(lblNumeroGRID.Text);
                DataTable dtdetalle = (DataTable)ViewState["detalleKit"];

                dtdetalle.Rows[rowNum]["PROD_CODIGO"] = txtCodigoProducto.Text;
                dtdetalle.Rows[rowNum]["PROD_DESCRIPCION"] = lblNombreProducto.Text;
                dtdetalle.Rows[rowNum]["CANTIDAD"] = txtCantidad.Text;

                ViewState["detalleKit"] = dtdetalle;
                grdKitSocios.DataSource = dtdetalle;
                grdKitSocios.DataBind();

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

               

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ACTUALIZAR DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        Iframe2.Attributes.Add("src", "PopupSumBuscaKitSocio.aspx");
        ModalPopupExtender2.OnOkScript = "NewExpanseOkayS()";
        ModalPopupExtender2.OnCancelScript = "CancelarS()";
        ModalPopupExtender2.Show();
    }
}