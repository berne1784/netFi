using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDeDatosSeguridades;
using CapaDatosObjetos;
using CapaDeDatosMantenimiento;
using CapaDeDatosActivosFijos;
using CapaDeValidacion;

public partial class Mantenimiento_MensajesUsuarios : System.Web.UI.Page
{
    string sPVError, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "MENSAJE_OPERACIONAL";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;
            DataSet ds;

            TabContainer1.ActiveTabIndex = 0;

            ListDepartamentos(out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlDepartamento.DataValueField = "DEP_CODIGO";
                ddlDepartamento.DataTextField = "DEP_DESCRIPCION";

                ddlDepartamento.DataSource = ds.Tables[0];
                ddlDepartamento.DataBind();

                ddlDepartamento_SelectedIndexChanged(null, null);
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

            rblTIpoConsulta_SelectedIndexChanged(null, null);

            MensajesUsuario(((objUsario)Session["usuarios"]).SCodigoUser,"R", out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                grdMensaje.DataSource = ds.Tables[0];
                grdMensaje.DataBind();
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


    public void ListDepartamentos(out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        ds = null;

        try
        {
           ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaDepartamentos(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count == 0)
                {
                    sEtiqueta = "MENSAJE_BD";
                    sMensajeError = "No Existen Registros de Departamentos";
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR DEPARTAMENTOS";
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

            sEtiqueta = "Exception : LISTA DEPARTAMENTOS";
            sMensajeError = "Ha ocurrido un error al momento de recuperar los departamentos..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }


    private void ListarUsuarios(string sTipoConsulta, string sCodigoDepartamento, out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        ds = null;

        try
        {
            ds = (new clsMantenimiento((objGeneral)Session["servidor"])).ListaUsuariosDepartamento(((objUsario)Session["usuarios"]).SCodigoEmp,sTipoConsulta,sCodigoDepartamento, out sError, out sPVError);
            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : LISTAR USUARIO";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR USUARIOS";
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

            sEtiqueta = "Exception : LISTA USUARIO";
            sMensajeError = "Ha ocurrido un error al momento de recuperar los usuarios..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void GuardarMensajes(string sCodigoEmpresa, string sCodigoUsuario, string sTerminal, DataTable dt, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sPV_Error;
        try
        {
            if ((new clsMantenimiento((objGeneral)Session["servidor"])).GuardarMensajesUsuarios(sCodigoEmpresa, sCodigoUsuario, sTerminal, dt, out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR MENSAJES";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR MENSAJES";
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

            sEtiqueta = "Exception : GUARDAR MENSAJES";
            sMensajeError = "Ha ocurrido un error al momento de recuperar los mensajes del usuario..." + "<br>" +
                           "Mensaje de Error: " + ex.Message + "<br>" +
                           "Número Línea: " + linea + "<br>" +
                           "Nombre del Archivo: " + fileName;

        }
    }

    private void GuardarEstadoMensaje(string sCodigoUsuario, DataTable dt, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sPV_Error;
        try
        {
            if ((new clsMantenimiento((objGeneral)Session["servidor"])).GuardarEstadosMensajes(sCodigoUsuario, dt, out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR MENSAJE";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR MENSAJE";
                sMensajeError = sPV_Error;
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

            sEtiqueta = "Exception : MENSAJES USUARIO";
            sMensajeError = "Ha ocurrido un error al momento de recuperar los mensajes del usuario..." + "<br>" +
                           "Mensaje de Error: " + ex.Message + "<br>" +
                           "Número Línea: " + linea + "<br>" +
                           "Nombre del Archivo: " + fileName;

        }
    }

    public void selectUnaOpcion(GridView grd, string schk, System.Drawing.Color c, out string sMensajeError, out string sEtiqueta)
    {
        try
        {
            sEtiqueta = "";
            sMensajeError = "";

            for (int i = 0; i < grd.Rows.Count; i++)
            {
                if (((CheckBox)grd.Rows[i].FindControl("" + schk + "")).Checked)
                {
                    grd.Rows[i].BackColor = c;

                }
                else
                {
                    grd.Rows[i].BackColor = System.Drawing.Color.White;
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

            sEtiqueta = "Exception : SELECCIONA UNA OPCIÓN";
            sMensajeError = "Ha ocurrido un error al momento de seleccionar..." + "<br>" +
                           "Mensaje de Error: " + ex.Message + "<br>" +
                           "Número Línea: " + linea + "<br>" +
                           "Nombre del Archivo: " + fileName;
            return;
        }
    }

    public void SeleccionaTodasOpciones(GridView grd, string schk, CheckBox chk, System.Drawing.Color c, out string sMensajeError, out string sEtiqueta)
    {
        try
        {
            sEtiqueta = "";
            sMensajeError = "";

            for (int i = 0; i < grd.Rows.Count; i++)
            {
                if (chk.Checked)
                {
                    ((CheckBox)grd.Rows[i].FindControl("" + schk + "")).Checked = true;
                    grd.Rows[i].BackColor = c;
                }
                else
                {
                    ((CheckBox)grd.Rows[i].FindControl("" + schk + "")).Checked = false;
                    grd.Rows[i].BackColor = System.Drawing.Color.White;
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

            sEtiqueta = "Exception : SELECCIONA TODAS LAS OPCIONES";
            sMensajeError = "Ha ocurrido un error al momento de seleccionar..." + "<br>" +
                           "Mensaje de Error: " + ex.Message + "<br>" +
                           "Número Línea: " + linea + "<br>" +
                           "Nombre del Archivo: " + fileName;
            return;
        }
    }


    public void MensajesUsuario(string sCodigoUsuario, string sEstado, out DataSet ds, out string sMensaje, out string sEtiqueta)
    {
        string sPv_Error;

        sMensaje = "";
        sEtiqueta = "";

        ds = null;

        try
        {
            ds = (new clsMantenimiento((objGeneral)Session["servidor"])).ListaMensajesUsuarios(sCodigoUsuario,sEstado, out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : MENSAJES USUARIO";
                    sMensaje = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : MENSAJES USUARIO";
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

            sEtiqueta = "Exception : MENSAJES USUARIO";
            sMensaje = "Ha ocurrido un error al momento de recuperar los mensajes del usuario..." + "<br>" +
                       "Mensaje de Error: " + ex.Message + "<br>" +
                       "Número Línea: " + linea + "<br>" +
                       "Nombre del Archivo: " + fileName;
        }
    }

    protected void chkSeleccionaGRDUSU_CheckedChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        chkSelecTodosUsuarios.Checked = false;

        selectUnaOpcion(grdUsuarios, "chkSeleccionaGRDUSU", System.Drawing.Color.Yellow,
                                out sMensajeError, out sEtiqueta);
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

    protected void chkSelecTodosUsuarios_CheckedChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        SeleccionaTodasOpciones(grdUsuarios, "chkSeleccionaGRDUSU", chkSelecTodosUsuarios, System.Drawing.Color.Yellow,
                                out sMensajeError, out sEtiqueta);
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
        string sMensajeError, sEtiqueta;

        DataTable dt = new DataTable();

        DataColumn colum1 = dt.Columns.Add("PN_CODIGO_USUARIO_DESTINO");
        DataColumn colum2 = dt.Columns.Add("PV_MENSAJE");

        if (txtMensaje.Text.Length < 5)
        {
            OKMessageBox1.ShowMessage("Tiene que ingresar el mensaje...");
            return;
        }

        for (int i = 0; i < grdUsuarios.Rows.Count; i++)
        {
            if (((CheckBox)grdUsuarios.Rows[i].FindControl("chkSeleccionaGRDUSU")).Checked == true)
            {

                DataRow dr = dt.NewRow();
                dr["PN_CODIGO_USUARIO_DESTINO"] = ((Label)grdUsuarios.Rows[i].FindControl("lblCodigoUsuarioGRD")).Text;
                dr["PV_MENSAJE"] = txtMensaje.Text;

                dt.Rows.Add(dr);
            }
        }

        if (dt.Rows.Count != 0)
        {
            GuardarMensajes(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser,
                            ((objUsario)Session["usuarios"]).SNombreMaquina, dt, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                btnGuardar.Enabled = false;
                OKMessageBox1.ShowMessage("Los mensajes se guardaron exitosamente...");
                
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
        else
        {
            OKMessageBox1.ShowMessage("Tiene que seleccionar por lo menos un usuario para enviar los mensajes...");
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("MensajesUsuarios.aspx");
    }

    protected void chkSeleccionaTodoMensajes_CheckedChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        SeleccionaTodasOpciones(grdMensaje, "chkSeleccionaGRDMEN", chkSeleccionaTodoMensajes, System.Drawing.Color.Yellow,
                                out sMensajeError, out sEtiqueta);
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

    protected void chkSeleccionaGRDMEN_CheckedChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        chkSeleccionaTodoMensajes.Checked = false;

        selectUnaOpcion(grdMensaje, "chkSeleccionaGRDMEN", System.Drawing.Color.Yellow,
                                out sMensajeError, out sEtiqueta);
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

    protected void btnGuardarEstado_Click(object sender, EventArgs e)
    {
        string sEstado = "", sMensajeError, sEtiqueta;
        DataSet ds;
        DataTable dt = new DataTable();

        DataColumn colum1 = dt.Columns.Add("Pn_codigo_mensaje");
        DataColumn colum2 = dt.Columns.Add("pv_estado");

        for (int i = 0; i < grdMensaje.Rows.Count; i++)
        {
            if (((CheckBox)grdMensaje.Rows[i].FindControl("chkSeleccionaGRDMEN")).Checked == true)
            {
                sEstado = "L";

                DataRow dr = dt.NewRow();
                dr["Pn_codigo_mensaje"] = ((Label)grdMensaje.Rows[i].FindControl("lblCodigoMensajeGRDMEN")).Text;
                dr["pv_estado"] = sEstado;

                dt.Rows.Add(dr);
            }
        }

        if (dt.Rows.Count == 0)
        {
            OKMessageBox1.ShowMessage("No se ha seleccionado ningun mensaje...");
            return;
        }

        GuardarEstadoMensaje(((objUsario)Session["usuarios"]).SCodigoUser, dt, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            OKMessageBox1.ShowMessage("Los mensajes fueron procesados exitosamente...");

            MensajesUsuario(((objUsario)Session["usuarios"]).SCodigoUser, "R", out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                grdMensaje.DataSource = ds.Tables[0];
                grdMensaje.DataBind();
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

    protected void rblTIpoConsulta_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds;

        ddlDepartamento.SelectedIndex = 0;

        if (rblTIpoConsulta.SelectedValue == "T")
            ddlDepartamento.Enabled = false;
        else
            ddlDepartamento.Enabled = true;

        ListarUsuarios(rblTIpoConsulta.SelectedValue, txtCodDepartamento.Text, out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            grdUsuarios.DataSource = ds.Tables[0];
            grdUsuarios.DataBind();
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

    protected void ddlDepartamento_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds;

        txtCodDepartamento.Text = ddlDepartamento.SelectedValue;

        if (IsPostBack)
        {
            ListarUsuarios(rblTIpoConsulta.SelectedValue, txtCodDepartamento.Text, out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                grdUsuarios.DataSource = ds.Tables[0];
                grdUsuarios.DataBind();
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