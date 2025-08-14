using CapaDatosObjetos;
using CapaDeDatosObligacionesFinancieras;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ObligacionesFinancieras_MantInstitucionesFinancieras : System.Web.UI.Page
{
    string sError, sPVError, sMensaje, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "OBL_FINAN_MANT_INST";

    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SIButtonPresssed);

        if (!IsPostBack)
        {
            string sMensaje, sEtiqueta;

            ListarTiposInst(out sMensaje, out sEtiqueta);
            if (sMensaje.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

            ListarProcesosContables(out sMensaje, out sEtiqueta);
            if (sMensaje.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

            cargarGridInstituciones();

        }
    }

    public void ListarProcesosContables(out string sMensaje, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensaje = "";

        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet ds = (new clsObligacionesFinancieras(objGen)).ListarProcesosContables(out sError);
            if (sError.Length == 0)
            {
                ddlPCOtorgamiento.DataTextField = "com_concepto";
                ddlPCOtorgamiento.DataValueField = "codigo_proc_contable";
                ddlPCOtorgamiento.DataSource = ds.Tables[0];
                ddlPCOtorgamiento.DataBind();

                ddlPCProvision.DataTextField = "com_concepto";
                ddlPCProvision.DataValueField = "codigo_proc_contable";
                ddlPCProvision.DataSource = ds.Tables[0];
                ddlPCProvision.DataBind();

                ddlPCMaduracion.DataTextField = "com_concepto";
                ddlPCMaduracion.DataValueField = "codigo_proc_contable";
                ddlPCMaduracion.DataSource = ds.Tables[0];
                ddlPCMaduracion.DataBind();

                ddlProcContPagoCred.DataTextField = "com_concepto";
                ddlProcContPagoCred.DataValueField = "codigo_proc_contable";
                ddlProcContPagoCred.DataSource = ds.Tables[0];
                ddlProcContPagoCred.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTADO PROCESOS CONTABLES";
                sMensaje = sError;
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

            sEtiqueta = "Exception : LISTADO TIPOS INSTITUCIONES FINANCIERAS";
            sMensaje = "Ha ocurrido un error al momento de listar los tipos de instituciones financieras..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    public void ListarTiposInst(out string sMensaje, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensaje = "";

        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet ds = (new clsObligacionesFinancieras(objGen)).ListarTiposEntidadesFin(out sError);
            if (sError.Length == 0)
            {
                ddlTipoInstitucion.DataTextField = "DESCRIPCION";
                ddlTipoInstitucion.DataValueField = "TIPO_ENTIDAD_FINANCIERA";
                ddlTipoInstitucion.DataSource = ds.Tables[0];
                ddlTipoInstitucion.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTADO TIPOS INSTITUCIONES FINANCIERAS";
                sMensaje = sError;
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

            sEtiqueta = "Exception : LISTADO TIPOS INSTITUCIONES FINANCIERAS";
            sMensaje = "Ha ocurrido un error al momento de listar los tipos de instituciones financieras..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        cargarGridInstituciones();
        lblCodInstitucion.Text = null;
        btnGrabar.Enabled = true;
        txtCodigoInstitucion.Text = null;
        txtNombreInstitucion.Text = null;
        txtIdInstitucion.Text = null;
        txtDireccionInst.Text = null;
        txtTelefono.Text = null;
        txtContactoInst.Text = null;
        txtRepresentante.Text = null;
        txtIdRepresentante.Text = null;
        txtCiudad.Text = null;

        // TODO: Agregar cargar listado de instituciones
    }

    protected void btnGrabar_Click(object sender, EventArgs e)
    {
        if(validarCampos())
        {
            string sCodInst = "", sMensaje = "", sEtiqueta = "", sError = "";
            string sInCodInst = txtCodigoInstitucion.Text.Length > 0 ? txtCodigoInstitucion.Text : "0";
            Mantenimiento("GRABAR", sInCodInst, out sCodInst, txtNombreInstitucion.Text, ddlTipoId.SelectedValue, txtIdInstitucion.Text,
                         txtDireccionInst.Text, txtCiudad.Text, txtTelefono.Text, txtContactoInst.Text, txtRepresentante.Text,
                         txtIdRepresentante.Text, ddlTipoInstitucion.SelectedValue, out sMensaje, out sEtiqueta, out sError);

            if(sError.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensaje);
                btnNuevo_Click(null, null);                
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR");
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

    protected bool validarCampos()
    {
        if(txtNombreInstitucion.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("El nombre de institucion es requerido");
            return false;
        }

        if (txtIdInstitucion.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("El numero de identificacion de la institucion es requerido");
            return false;
        }

        if (txtDireccionInst.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("La direccion de la institucion es requerida");
            return false;
        }

        if (txtTelefono.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("El telefono de la institucion es requerido");
            return false;
        }

        if (txtContactoInst.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("El contacto es requerido");
            return false;
        }

        if (txtCiudad.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("La ciudad de la institucion es requerida");
            return false;
        }

        if (txtRepresentante.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("El representante de la institucion es requerido");
            return false;
        }

        if (txtIdRepresentante.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("La identificacion del representante de la institucion es requerido");
            return false;
        }

        return true;
    }

    protected void Mantenimiento(string sAccion, string sInCodInst, out string sCodInst, string sNomInst, string sTipoIdInst, string sIdInst,
                                 string sDireccionInst, string sCiudadInst, string sTelefonoInst, string sContactoInst,
                                 string sRepresentanteInst, string sIdRepresentanteInst, string sTipoInst,
                                 out string sMensaje, out string sEtiqueta, out string sErrorMant)
    {
        var objGen = (objGeneral)Session["servidor"];
        var objUser = (objUsario)Session["usuarios"];
        sCodInst = ""; sMensaje = ""; 

        try
        {
            bool mant = (new clsObligacionesFinancieras(objGen)).MantInstitucionesFin(
                sAccion, objUser.SCodigoEmp, sInCodInst, out sCodInst, sNomInst, sTipoIdInst, sIdInst, sDireccionInst, sCiudadInst,
                sTelefonoInst, sContactoInst, sRepresentanteInst, sIdRepresentanteInst, sTipoInst, ddlPCOtorgamiento.SelectedValue,
                ddlPCProvision.SelectedValue, ddlPCMaduracion.SelectedValue, ddlProcContPagoCred.SelectedValue, out sMensaje, out sPVError, out sError
            );

            if(mant && sError.Length == 0)
            {
                if(sPVError.Length == 0)
                {
                    sEtiqueta = "";
                    sErrorMant = "";
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD: MANTENIMIENTO INSTITUCIONES FINANCIERAS";
                    sErrorMant = sPVError;
                    return;
                }
            }
            else
            {
                sEtiqueta = "ERROR : MANTENIMIENTO INSTITUCIONES FINANCIERAS";
                sErrorMant = sError;
                return;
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

            sEtiqueta = "Exception : MANTENIMIENTO INSTITUCIONES FINANCIERAS";
            sErrorMant = "Mensaje de Error: " + ex.Message + "<br>" +
                     "Número Línea: " + linea;
        }
    }

    protected void grdListaInstituciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sMensaje = "", sEtiqueta = "", sCodInst = "";
        try
        {
            if (e.CommandName.ToString() == "seleccionar")
            {
                int index = int.Parse(e.CommandArgument.ToString());
                ////////////////////////////////////////////
                for (int i = 0; i < grdListaInstituciones.Rows.Count; i++) { grdListaInstituciones.Rows[i].BackColor = System.Drawing.Color.White; }
                grdListaInstituciones.Rows[index].BackColor = System.Drawing.Color.Aqua;
                ////////////////////////////////////////////

                txtCodigoInstitucion.Text = ((Label)grdListaInstituciones.Rows[index].FindControl("lblCodInstGRDListaInst")).Text;
                txtNombreInstitucion.Text = ((Label)grdListaInstituciones.Rows[index].FindControl("lblNomInstGRDListaInst")).Text;
                txtIdInstitucion.Text = ((Label)grdListaInstituciones.Rows[index].FindControl("lblIdInstGRDListaInst")).Text;
                ddlTipoId.SelectedValue = ((Label)grdListaInstituciones.Rows[index].FindControl("lblTipoIdInstGRDListaInst")).Text;
                ddlTipoInstitucion.SelectedValue = ((Label)grdListaInstituciones.Rows[index].FindControl("lblTipoInstGRDListaInst")).Text;
                txtDireccionInst.Text = ((Label)grdListaInstituciones.Rows[index].FindControl("lblDirInstGRDListaInst")).Text;
                txtTelefono.Text = ((Label)grdListaInstituciones.Rows[index].FindControl("lblTelInstGRDListaInst")).Text;
                txtContactoInst.Text = ((Label)grdListaInstituciones.Rows[index].FindControl("lblContInstGRDListaInst")).Text;
                txtRepresentante.Text = ((Label)grdListaInstituciones.Rows[index].FindControl("lblRepInstGRDListaInst")).Text;
                txtIdRepresentante.Text = ((Label)grdListaInstituciones.Rows[index].FindControl("lblIdRepInstoGRDListaInst")).Text;
                txtCiudad.Text = ((Label)grdListaInstituciones.Rows[index].FindControl("lblCiudadInstGRDListaInst")).Text;
                ddlPCOtorgamiento.SelectedValue = ((Label)grdListaInstituciones.Rows[index].FindControl("lblOtorgamientoGRDListaInst")).Text;
                ddlPCProvision.SelectedValue = ((Label)grdListaInstituciones.Rows[index].FindControl("lblProvisionGRDListaInst")).Text;
                ddlPCMaduracion.SelectedValue = ((Label)grdListaInstituciones.Rows[index].FindControl("lblMaduracionGRDListaInst")).Text;
                ddlProcContPagoCred.SelectedValue = ((Label)grdListaInstituciones.Rows[index].FindControl("lblPagoCredGRDListaInst")).Text;
            }

            if (e.CommandName.ToString() == "eliminar")
            {
                int index = int.Parse(e.CommandArgument.ToString());
                ////////////////////////////////////////////
                for (int i = 0; i < grdListaInstituciones.Rows.Count; i++) { grdListaInstituciones.Rows[i].BackColor = System.Drawing.Color.White; }
                grdListaInstituciones.Rows[index].BackColor = System.Drawing.Color.Aqua;
                ////////////////////////////////////////////

                lblCodInstitucion.Text = ((Label)grdListaInstituciones.Rows[index].FindControl("lblCodInstGRDListaInst")).Text;

                SINOMessageBox1.ShowMessage("Desea eliminar esta institucion?");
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

            sEtiqueta = "Exception : GRIDVIEW Instituciones Financieras";
            sError = "Mensaje de Error: " + ex + "<br>" +
                     "Número Línea: " + linea;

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

    void omb_SIButtonPresssed(object sender, EventArgs e)
    {
        string sEtiqueta, sMensaje, sCodInst;
        Mantenimiento(
            "ELIMINAR", lblCodInstitucion.Text, out sCodInst, "", "", "", "", "", "", "", "", "", "", 
            out sMensaje, out sEtiqueta, out sError
        );
        if(sError.Length == 0)
        {
            OKMessageBox1.ShowMessage(sMensaje);
        }
        else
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

        btnNuevo_Click(null, null);
    }

    protected void cargarGridInstituciones()
    {
        var objGen = (objGeneral)Session["servidor"];
        try
        {
            DataSet ds = (new clsObligacionesFinancieras(objGen)).CargarInstFinancieras(out sError);
            if(sError.Length == 0)
            {
                grdListaInstituciones.DataSource = ds.Tables[0];
                grdListaInstituciones.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR INSTITUCIONES FINANCIERAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR INSTITUCIONES FINANCIERAS");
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            string sEtiqueta = "Exception : Cargar Instituciones Financieras";
            sError = "Mensaje de Error: " + ex.Message + "<br>" +
                     "Número Línea: " + linea;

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
}