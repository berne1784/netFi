using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDatosObjetos;
using CapaDeDatosIncentivos;
using CapaDeDatosMantenimiento;
using CapaDeValidacion;

public partial class Mantenimiento_Boletos : System.Web.UI.Page
{
    string sPVError, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "BANDEJA_ENTREGA_PREMIOS";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            txtFechaDesde.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaHasta.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            ListarObsequios(out sMensajeError, out sEtiqueta);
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

            dsMantenimiento.dtPremiosDataTable dtDetalle = new dsMantenimiento.dtPremiosDataTable();
            ViewState.Add("detalle", dtDetalle);
            grdPremiso.DataSource = dtDetalle;
            grdPremiso.DataBind();

            lblNewDetalle.Text = "NEW";
        }
    }

    public void ListarObsequios(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsIncentivos((objGeneral)Session["servidor"])).ListaObsequios("2", "1", out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlPremios.DataValueField = "CODIGO_OBSEQUIO";
                    ddlPremios.DataTextField = "DESCRIPCION";

                    ddlPremios.DataSource = ds.Tables[0];
                    ddlPremios.DataBind();
                }
                else
                {
                    sEtiqueta = "MESAJE_BD: LISTAR PREMIOS";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR PREMIOS";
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

            sEtiqueta = "Exception : LISTAR PREMIOS";
            sMensajeError = "Ha ocurrido un error al momento de recuperar el listado de los premios..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea;
        }
    }

    public void NuevoDetalle()
    {
        ddlPremios.SelectedIndex = 0;
        txtOrden.Text = null;
    }

    public void GuardarCampania(string sAccion,DataTable dt,out string sOUTCodigoCampana, out string sMensaje,out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        sMensaje = "";
        sOUTCodigoCampana = "";
        try
        {
            if ((new clsMantenimiento((objGeneral)Session["servidor"])).GuardarCampania(sAccion, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                        lblCodigoCampana.Text,txtReferencia.Text,txtDescripcion.Text,txtFechaDesde.Text,
                                                                        txtFechaHasta.Text,txtCondiciones.Text,txtPoliticas.Text,"A",
                                                                        ((objUsario)Session["usuarios"]).SNombreMaquina, dt,
                                                                        out sOUTCodigoCampana, out sMensaje, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR CAMPAÑA";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : CAMPAÑA";
                sMensajeError = sError;
            }
        }
        catch(Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : GUARDAR CAMPAÑA";
            sMensajeError = "Ha ocurrido un error al momento de guardar la campaña..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea;
        }
    }

    public void DatosCabeceraDetalle(string sAccion,string sCodigoCampania, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsMantenimiento((objGeneral)Session["servidor"])).BusquedaCapaniaCabDet(sCodigoCampania, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (sAccion == "GRABAR")
                    {
                        txtReferencia.Text = ds.Tables[0].Rows[0]["REFERENCIA"].ToString();
                        txtDescripcion.Text = ds.Tables[0].Rows[0]["NOMBRE"].ToString();
                        txtFechaDesde.Text = ds.Tables[0].Rows[0]["FECHA_INICIO"].ToString();
                        txtFechaHasta.Text = ds.Tables[0].Rows[0]["FECHA_FIN"].ToString();
                        txtCondiciones.Text = ds.Tables[0].Rows[0]["CONDICIONES"].ToString();
                        txtPoliticas.Text = ds.Tables[0].Rows[0]["POLITICAS"].ToString();
                    }
                    else
                    {
                        lblCodigoCampana.Text = null;
                        txtReferencia.Text = null;
                        txtDescripcion.Text = null;
                        txtFechaDesde.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
                        txtFechaHasta.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
                        txtCondiciones.Text = null;
                        txtPoliticas.Text = null;
                    }

                    //***DETALLE***
                    dsMantenimiento.dtPremiosDataTable dtDetalle = new dsMantenimiento.dtPremiosDataTable();
                    dtDetalle.Merge(ds.Tables[1], true, MissingSchemaAction.Ignore);
                    ViewState.Add("detalle", dtDetalle);
                    grdPremiso.DataSource = dtDetalle;
                    grdPremiso.DataBind();
                }
                else
                {
                    sEtiqueta = "MESAJE_BD: DATOS CAMPAÑA";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS CAMPAÑA";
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

            sEtiqueta = "Exception : DATOS CAMPAÑA";
            sMensajeError = "Ha ocurrido un error al momento de recuperar los datos de la campaña..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea;
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sOutCodigoCampana, sMensaje, sMensajeError, sEtiqueta;

        GuardarCampania("ELIMINAR", (DataTable)ViewState["detalle"], out sOutCodigoCampana, out sMensaje, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            lblCodigoCampana.Text = sOutCodigoCampana;

            DatosCabeceraDetalle("ELIMINAR",lblCodigoCampana.Text, out sMensajeError, out sEtiqueta);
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

            OKMessageBox1.ShowMessage(sMensaje);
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

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        try
        {
            if (ddlPremios.SelectedValue.Length != 0 && txtOrden.Text.Length != 0)
            {
                if (lblNewDetalle.Text == "NEW")
                {
                    try
                    {
                        DataTable dtDetalle = (DataTable)ViewState["detalle"];

                        dtDetalle.Rows.Add(ddlPremios.SelectedValue,//--CODIGO_OBSEQUIO
                                           ddlPremios.SelectedItem,//--DESCRIPCION
                                           txtOrden.Text//--ORDEN
                                           );

                        ViewState["detalle"] = dtDetalle;
                        grdPremiso.DataSource = dtDetalle;
                        grdPremiso.DataBind();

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
                        int rowNum = Convert.ToInt32(lblNumeroGRID.Text);
                        DataTable dtdetalle = (DataTable)ViewState["detalle"];

                        dtdetalle.Rows[rowNum]["CODIGO_OBSEQUIO"] = ddlPremios.SelectedValue;
                        dtdetalle.Rows[rowNum]["DESCRIPCION"] = ddlPremios.SelectedItem;
                        dtdetalle.Rows[rowNum]["ORDEN"] = txtOrden.Text;

                        ViewState["detalle"] = dtdetalle;
                        grdPremiso.DataSource = dtdetalle;
                        grdPremiso.DataBind();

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
            else
            {
                OKMessageBox1.ShowMessage("Tiene que completar el detalle...");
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

            

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR PREMIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR PREMIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    protected void grdPremiso_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdPremiso.Rows.Count; i++)
                    grdPremiso.Rows[i].BackColor = System.Drawing.Color.White;


                lblNewDetalle.Text = "MODIFICA";

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdPremiso.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumeroGRID.Text = rowNum.ToString();

                ddlPremios.SelectedValue = ((Label)grdPremiso.Rows[rowNum].FindControl("lblCodigoPremioGRDPRE")).Text;
                txtOrden.Text = ((Label)grdPremiso.Rows[rowNum].FindControl("lblOrdenPremioGRDPRE")).Text;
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR DETALLE");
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
                grdPremiso.DataSource = dtDetalle;
                grdPremiso.DataBind();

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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELMINAR DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELMINAR DETALLE");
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

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sOutCodigoCampana, sMensaje, sMensajeError, sEtiqueta;

        if (txtReferencia.Text.Length == 0 || txtDescripcion.Text.Length == 0 || txtFechaDesde.Text.Length == 0 ||
             txtFechaHasta.Text.Length == 0 || txtCondiciones.Text.Length == 0 || txtPoliticas.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que completar los dato de la campaña....");
            return;
        }

        if (grdPremiso.Rows.Count == 0)
        {
            OKMessageBox1.ShowMessage("No se ha ingresado ningun premio.");
            return;
        }

        GuardarCampania("GRABAR", (DataTable)ViewState["detalle"], out sOutCodigoCampana, out sMensaje,out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            lblCodigoCampana.Text = sOutCodigoCampana;

            DatosCabeceraDetalle("GRABAR", lblCodigoCampana.Text, out sMensajeError, out sEtiqueta);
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

          (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR CAMPANIA", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR CAMPANIA");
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

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        Iframe2.Attributes.Add("src", "PopupBusquedaCampania.aspx");
        ModalPopupExtender5.OnOkScript = "NewExpanseOkayf()";
        ModalPopupExtender5.OnCancelScript = "Cancelari()";
        ModalPopupExtender5.Show();
    }

    protected void txtCodigoCampania_TextChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        lblCodigoCampana.Text = txtCodigoCampania.Text;

        DatosCabeceraDetalle("GRABAR", lblCodigoCampana.Text, out sMensajeError, out sEtiqueta);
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

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        if (lblCodigoCampana.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No se puede eliminar la campaña debido a que no existe el código...");
            return;
        }

        SINOMessageBox1.ShowMessage("¿Esta seguro de eliminar la campaña?");
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("Boletos.aspx");
    }
}