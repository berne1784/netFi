using CapaDatosObjetos;
using CapaDeDatosSeguridades;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Seguridades_SegUsuariosPermisosEspeciales : System.Web.UI.Page
{
    string sError, sPV_Error, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "K_PERMISOS_USU_PERMISOS_ESP";
    
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            ListarAcciones(out sMensajeError, out sEtiqueta);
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

            ListarUsuarios(out sMensajeError, out sEtiqueta);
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

            ListadoAccionesUsuarios("C", "0", ddlAciones.SelectedValue, out sMensajeError, out sEtiqueta);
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

    private void ListarAcciones(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";

        try
        {
            DataSet ds = (new clsSeguridad((objGeneral)Session["servidor"])).listAccionesSistema(out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    ddlAciones.DataValueField = "CODIGO_ACCION";
                    ddlAciones.DataTextField = "DESCRIPCION_ACCION";

                    ddlAciones.DataSource = ds.Tables[0];
                    ddlAciones.DataBind();

                    ddlAciones_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTAR ACCIONES";
                    sMensaje = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR ACCIONES";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception: LISTAR ACCIONES";
            sMensaje = "" + ex + "<br>ERROR : <br>" + sError;
        }
    }

    private void ListarUsuarios(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";

        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).CargarListadoUsuarios(((objUsario)Session["usuarios"]).SCodigoEmp, out sError, out sPV_Error);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdUsuarios.DataSource = dt.Tables[0];
                    grdUsuarios.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTAR USUARIOS";
                    sMensaje = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR USUARIOS";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception: LISTAR USUARIOS";
            sMensaje = "" + ex + "<br>ERROR : <br>" + sError;
        }
    }

    private void ListadoAccionesUsuarios(string sTipoBusqueda, string sCodigoUsuario, string sCodigoAccion, out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";

        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ListaAccionesUsuarios(sTipoBusqueda, sCodigoUsuario, sCodigoAccion, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdUsuariosPermisos.DataSource = dt.Tables[0];
                    grdUsuariosPermisos.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA PERMISOS USUARIOS";
                    sMensaje = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR PERMISOS USUARIOS";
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

            sEtiqueta = "LISTAR PERMISOS USUARIOS";
            sMensaje = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                        "Mensaje de Error: " + ex.Message + "<br>" +
                        "Número Línea: " + linea;
        }
    }

    private void GuardarEliminar(string sAccion, string sInputCodigoPermiso, string sCodigoOpcion, string sCodigoUsuario, string sCodigoAccion,
                                string sObservacionesElimina, out string sOUTCodigoPermiso, out string sMensajeError, out string sEtiqueta)
    {
        sOUTCodigoPermiso = "";
        sMensajeError = "";
        sEtiqueta = "";

        try
        {
            if ((new clsSeguridad((objGeneral)Session["servidor"])).GurdarPermisosAcciones(sAccion, sInputCodigoPermiso, sCodigoOpcion, sCodigoUsuario, sCodigoAccion,
                                                                    ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                    ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                    ((objUsario)Session["usuarios"]).SNombreMaquina, sObservacionesElimina,
                                                                    out sOUTCodigoPermiso, out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR ELIMINAR";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR ELIMNIAR";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : GUARDAR ELIMINAR";
            sMensajeError = "" + ex;
        }
    }


    protected void grdUsuarios_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string OUTsCodigoPermiso, sMensajeError, sEtiqueta;

        if (e.CommandName == "agregar")
        {
            try
            {
                for (int i = 0; i < grdUsuarios.Rows.Count; i++)
                    grdUsuarios.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdUsuarios.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                GuardarEliminar("GRABAR", "-1", "D6_F_CRE_PAGCRE", ((Label)grdUsuarios.Rows[sNUMROW].FindControl("lblCodigoUsuarioGRD")).Text, ddlAciones.SelectedValue, "",
                    out OUTsCodigoPermiso, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("El usuario se agregó exitosamente.");

                    ListadoAccionesUsuarios("C", "0", ddlAciones.SelectedValue, out sMensajeError, out sEtiqueta);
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
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR USUARIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR USUARIO");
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

    protected void grdUsuariosPermisos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string OUTsCodigoPermiso, sMensajeError, sEtiqueta;

        if (e.CommandName == "eliminar")
        {
            try
            {
                for (int i = 0; i < grdUsuariosPermisos.Rows.Count; i++)
                    grdUsuariosPermisos.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdUsuariosPermisos.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                GuardarEliminar("ELIMINAR", ((Label)grdUsuariosPermisos.Rows[sNUMROW].FindControl("lblCodigoPermisoGRDUSUPER")).Text,
                                ((Label)grdUsuariosPermisos.Rows[sNUMROW].FindControl("lblCodigoOpcionGRDUSUPER")).Text,
                                ((Label)grdUsuariosPermisos.Rows[sNUMROW].FindControl("lblCodigoUsuarioGRDUSUPER")).Text,
                                ((Label)grdUsuariosPermisos.Rows[sNUMROW].FindControl("lblCodigoAccionGRDUSUPER")).Text, "PERMISO ELIMINADO",
                    out OUTsCodigoPermiso, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("El usuario se eliminó exitosamente.");

                    ListadoAccionesUsuarios("C", "0", ddlAciones.SelectedValue, out sMensajeError, out sEtiqueta);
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
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELMINAR PERMISO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELMINAR PERMISO");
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

    protected void ddlAciones_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        ListadoAccionesUsuarios("C", "0", ddlAciones.SelectedValue, out sMensajeError, out sEtiqueta);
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