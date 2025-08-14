using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosIncentivos;
using System.IO;
using System.Diagnostics;
using CapaDeDatosSuministros;
using CapaDeValidacion;

public partial class Incentivos_MantenimientoObsequios : System.Web.UI.Page
{
    string sError, sPVError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "I4_MAN_OBSEQUIOS";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            ListaTipoObsequios(out sMensajeError, out sEtiqueta);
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

            txtCodObsequio.Focus();
            ListarObsequios();
            txtCodigoProducto.Text = getCodProducto();
            txtCodigoProducto.Enabled = false;

            lblGuardaActualiza.Text = "GUARDAR";
        }
    }

    public void BuscarSuministros(string sTipoBusqueda, string sCodigoDescripcion, string sFechaInicial, string sFechaFinal,
                                  out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsSuministros((objGeneral)Session["servidor"])).BuscarSuministros(sTipoBusqueda, sCodigoDescripcion, sFechaInicial, sFechaFinal, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    //lblNombreProducto.Text = ds.Tables[0].Rows[0]["PROD_DESCRIPCION"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : BUSCAR SUMINISTROS";
                    sMensajeError = sPVError;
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
            sMensajeError = "Ha ocurrido un error al momento de realizar la busqueda de los sumnistros ..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void ListaTipoObsequios(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsIncentivos((objGeneral)Session["servidor"])).ListaTipoPremios(out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlTipoObsequio.DataValueField = "TIPO";
                    ddlTipoObsequio.DataTextField = "DESCRIPCION";

                    ddlTipoObsequio.DataSource = dt.Tables[0];
                    ddlTipoObsequio.DataBind();

                    ddlTipoObsequioBusqueda.DataValueField = "TIPO";
                    ddlTipoObsequioBusqueda.DataTextField = "DESCRIPCION";

                    ddlTipoObsequioBusqueda.DataSource = dt.Tables[0];
                    ddlTipoObsequioBusqueda.DataBind();
                }
                else
                {
                    sEtiqueta = "MESAJE_BD: LISTA TIPO OBSEQUIO";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA TIPO OBSEQUIO";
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

            sEtiqueta = "Exception : LISTA TIPO OBSEQUIOS";
            sMensajeError = "Ha ocurrido un error al momento de Listar el tipo de Obsequio..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea + "<br>" +
                                      "Nombre del Archivo: " + fileName;
        }
    }

    void ListarObsequios()
    {
        try
        {
            DataSet dt = (new clsIncentivos((objGeneral)Session["servidor"])).ListaObsequios(ddlTipoObsequioBusqueda.SelectedValue, "1",out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdObsequio.DataSource = dt.Tables[0];
                    grdObsequio.DataBind();
                    #region Agrego los datos consultados en un DataTable temporal
                    DataTable dtTemp = new DataTable();
                    dtTemp = dt.Tables[0];
                    Session.Add("ObsequiosTemp", dtTemp);
                    #endregion
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR OBSEQUIOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR OBSEQUIOS ");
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
             
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR OBSEQUIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR OBSEQUIOS ");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR OBSEQUIOS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR OBSEQUIOS ");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }


    private void CargarImagen(string sCodigoObsequio, out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        ds = null;

        try
        {
            ds = (new clsIncentivos((objGeneral)Session["servidor"])).ListaFotoObsequio(sCodigoObsequio, "1", out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : RECUPERAR FOTO";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : RECUPERAR FOTO";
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

            sEtiqueta = "Exception : RECUPERAR FOTO";
            sMensajeError = "Ha ocurrido un error al momento de recuperar la Imagen..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void GrabarObsequios(string sAccion, string sCodigoObsequio, string sDescripcionObsequio, 
                                string sValorObsequio, byte[] bImagen,string sTipoObsequio,string sPredeterminado, string sOrden, string sCodigoProducto,string sEstado)
    {
        try
        {
            string Mensaje;
            if ((new clsIncentivos((objGeneral)Session["servidor"])).GrabarObsequios(sAccion, ((objUsario)Session["usuarios"]).SCodigoUser, sCodigoObsequio, sDescripcionObsequio, sValorObsequio, bImagen,sTipoObsequio, 
                                                                     sPredeterminado,sOrden,sCodigoProducto,sEstado,out Mensaje, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    OKMessageBox1.ShowMessage(Mensaje);
                    ddlTipoObsequioBusqueda.SelectedValue = ddlTipoObsequio.SelectedValue;
                    ListarObsequios();
                    txtCodObsequio.Enabled = false;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR OBSEQUIOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR OBSEQUIOS ");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR OBSEQUIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR OBSEQUIOS ");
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
         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR OBSEQUIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR OBSEQUIOS ");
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
        lblAccion.Text = null;
        lblAccion.Text = "ELIMINAR";
        GrabarObsequios(lblAccion.Text, txtCodObsequio.Text, txtDescripObsequio.Text, txtValObsequio.Text,null,ddlTipoObsequio.SelectedValue,txtPredeterminado.Text.Length==0?"0": txtPredeterminado.Text, txtOrden.Text.Length==0?"0":txtOrden.Text,txtCodigoProducto.Text,ddlEstado.SelectedValue);
        omb_NO1ButtonPressed(null, null);
    }

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        txtCodObsequio.Focus();
        txtCodObsequio.Text = null;
        txtDescripObsequio.Text = null;
        txtValObsequio.Text = null;
        ImgFoto.ImageUrl = "";
    }

    protected void grdObsequio_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            DataSet ds;
            string sMensajeError, sEtiqueta;

            try
            {
                for (int i = 0; i < grdObsequio.Rows.Count; i++)
                    grdObsequio.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdObsequio.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                txtCodObsequio.Enabled = false;
                txtCodigoProducto.Enabled = false;

                txtCodObsequio.Text = ((Label)grdObsequio.Rows[rowNum].FindControl("lblCodObsequioGRD")).Text;
                txtDescripObsequio.Text = ((Label)grdObsequio.Rows[rowNum].FindControl("lblDescripObsequioGRD")).Text;
                txtValObsequio.Text = ((Label)grdObsequio.Rows[rowNum].FindControl("lblValorObsequioGRD")).Text;
                txtPredeterminado.Text = ((Label)grdObsequio.Rows[rowNum].FindControl("lblPredeterminadoObsequioGRD")).Text;
                txtOrden.Text = ((Label)grdObsequio.Rows[rowNum].FindControl("lblOrdenObsequioGRD")).Text;
                txtCodigoProducto.Text = ((Label)grdObsequio.Rows[rowNum].FindControl("lblCodigoProductoGRD")).Text;
                //lblNombreProducto.Text = ((Label)grdObsequio.Rows[rowNum].FindControl("lblDescripcionProductoGRD")).Text;
                ddlEstado.SelectedValue = ((Label)grdObsequio.Rows[rowNum].FindControl("lblEstadoGRD")).Text;

                CargarImagen(txtCodObsequio.Text, out ds, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    Byte[] bytes = ((byte[])(ds.Tables[0].Rows[0]["FOTO"]));
                    string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                    ImgFoto.ImageUrl = "data:image/png;base64," + base64String;
                }

                lblGuardaActualiza.Text = "ACTUALIZAR";
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR OBSEQUIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR OBSEQUIOS");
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
                for (int i = 0; i < grdObsequio.Rows.Count; i++)
                    grdObsequio.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdObsequio.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                txtCodObsequio.Text = ((Label)grdObsequio.Rows[rowNum].FindControl("lblCodObsequioGRD")).Text;
                txtDescripObsequio.Text = ((Label)grdObsequio.Rows[rowNum].FindControl("lblDescripObsequioGRD")).Text;
                txtValObsequio.Text = ((Label)grdObsequio.Rows[rowNum].FindControl("lblValorObsequioGRD")).Text;

                SINOMessageBox1.ShowMessage("Esta Seguro de Eliminar al Aplicante? <br> <br>" +
                        "<table border=" + "1px" + ">" +
                        "<tr>" +
                            "<td>" +
                                "Código Obsequio" +
                            "</td>" +
                            "<td>" +
                                "Descripción" +
                            "</td>" +
                             "<td>" +
                                "Valor" +
                            "</td>" +
                        "</tr>" +

                        "<tr>" +
                            "<td>" +
                                txtCodObsequio.Text +
                            "</td>" +
                            "<td>" +
                                txtDescripObsequio.Text +
                            "</td>" +
                             "<td>" +
                                txtValObsequio.Text +
                            "</td>" +
                        "</tr>" +
                        "</table>");
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELMINAR OBSEQUIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELMINAR OBSEQUIOS");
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

    protected void ddlTipoObsequioBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        ListarObsequios();
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Incentivos/MantenimientoObsequios.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds = null;

        lblAccion.Text = null;
        if (txtCodObsequio.Text.Length != 0 && txtCodigoProducto.Text.Length != 0 && txtDescripObsequio.Text.Length != 0 && txtValObsequio.Text.Length != 0 && txtPredeterminado.Text.Length != 0 && txtOrden.Text.Length != 0)
        {
            if (lblGuardaActualiza.Text == "GUARDAR")
            {
                if (FileUploadFoto.HasFile)
                {
                    using (BinaryReader reader1 = new BinaryReader(FileUploadFoto.PostedFile.InputStream))
                    {
                        byte[] image1 = reader1.ReadBytes(FileUploadFoto.PostedFile.ContentLength);

                        lblAccion.Text = "GRABAR";
                        GrabarObsequios(lblAccion.Text, txtCodObsequio.Text, txtDescripObsequio.Text, txtValObsequio.Text, image1, ddlTipoObsequio.SelectedValue, txtPredeterminado.Text, txtOrden.Text, txtCodigoProducto.Text,ddlEstado.SelectedValue);
                        CargarImagen(txtCodObsequio.Text, out ds, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length == 0)
                        {
                            Byte[] bytes = ((byte[])(ds.Tables[0].Rows[0]["FOTO"]));
                            string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                            ImgFoto.ImageUrl = "data:image/png;base64," + base64String;
                        }
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("Tiene que cargar una imagen....");
                }
            }
            else
            {
                if (FileUploadFoto.HasFile)
                {
                    using (BinaryReader reader1 = new BinaryReader(FileUploadFoto.PostedFile.InputStream))
                    {
                        byte[] image1 = reader1.ReadBytes(FileUploadFoto.PostedFile.ContentLength);

                        lblAccion.Text = "GRABAR";
                        GrabarObsequios(lblAccion.Text, txtCodObsequio.Text, txtDescripObsequio.Text, txtValObsequio.Text, image1, ddlTipoObsequio.SelectedValue, txtPredeterminado.Text, txtOrden.Text, txtCodigoProducto.Text,ddlEstado.SelectedValue);
                        CargarImagen(txtCodObsequio.Text, out ds, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length == 0)
                        {
                            Byte[] bytes = ((byte[])(ds.Tables[0].Rows[0]["FOTO"]));
                            string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
                            ImgFoto.ImageUrl = "data:image/png;base64," + base64String;
                        }
                    }
                }
                else
                {
                    CargarImagen(txtCodObsequio.Text, out ds, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length == 0)
                    {
                        if (sError.Length == 0)
                        {
                            if (sPVError.Length == 0)
                            {
                                Byte[] bytes = ((byte[])(ds.Tables[0].Rows[0]["FOTO"]));
                                lblAccion.Text = "GRABAR";
                                GrabarObsequios(lblAccion.Text, txtCodObsequio.Text, txtDescripObsequio.Text, txtValObsequio.Text, bytes, ddlTipoObsequio.SelectedValue, txtPredeterminado.Text, txtOrden.Text, txtCodigoProducto.Text,ddlEstado.SelectedValue);
                            }
                            else
                            {
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : RECUPERAR FOTO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : RECUPERAR FOTO");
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
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RECUPERAR FOTO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RECUPERAR FOTO");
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
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Completar los Datos...");
        }
    }

    protected void btnBuscaProducto_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "PopupBuscaProductos.aspx");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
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

    protected string getCodProducto()
    {
        string seq = "";
        int seqdb = 1;
        DataTable dtObsequiosTemp = (DataTable)Session["ObsequiosTemp"];

        if (dtObsequiosTemp.Rows.Count > 0)
        {
            DataRow lastRow = dtObsequiosTemp.Rows[dtObsequiosTemp.Rows.Count - 1];
            for (int i = 0; i < dtObsequiosTemp.Rows.Count; i++)
            {
                DataRow currentRow = dtObsequiosTemp.Rows[i];
                if (currentRow == lastRow)
                {
                    string seqaux = dtObsequiosTemp.Rows[i]["PROD_CODIGO"].ToString();
                    string lastNum = seqaux.Substring(6, seqaux.Length-6);
                    seqdb = int.Parse(lastNum)+1;
                }
            }
            seq = getLastNumber(seqdb);
         
        } else
        {
            seq = getLastNumber(seqdb);
        }
        
        return seq;
    }

    protected string getLastNumber(int seq)
    {
        string codigo = "";
        string cadena = "PRODOB";
        if (seq > 0 && seq < 10)
        {
            codigo = cadena + "00" + seq.ToString();
        }
        if (seq > 10 && seq < 100)
        {
            codigo = cadena + "0" + seq.ToString();
        }
        if (seq > 100)
        {
            codigo = cadena + seq.ToString();
        }

        return codigo;
    }
}