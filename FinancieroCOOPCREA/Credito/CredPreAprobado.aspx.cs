using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeValidacion;
using ClosedXML.Excel;
using Ionic.Zip;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Credito_CredPreAprobados : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CRED_PRE_APROBADO";
    string ROL_POR_AGENCIA = "JEF_AGEN";
    string ROL_OFICIAL_CREDITO = "OFC_SR";
    string ROL_JEFE_VENTANILLA = "SUP_VENT";
    string ROL_SERVICIO_CLIENTE = "SUP_SER_CL";
    string ROL_ASESOR_ROTATIVO = "ASIS_ROT";
    bool editUpdate = false;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack) {
            string mensajeError, etiqueta;
            getListaCreditoPreAprobado(out mensajeError, out etiqueta);
            if(mensajeError.Length != 0)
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
            if (((objUsario)Session["usuarios"]).SCodigoRol.Equals("OPER_TEL")) 
            {
                btnExportExcel.Visible = false;
                
            }
        }
    }

    private DataTable getListaCreditoPreAprobado(out string mensajeError, out string etiqueta) {
        string sPV_Error, sError;
        etiqueta = "";
        mensajeError = "";
        DataTable dt = null;
        DataSet ds = null;
        try
        {
            if (((objUsario)Session["usuarios"]).SCodigoRol.Equals(ROL_POR_AGENCIA) || ((objUsario)Session["usuarios"]).SCodigoRol.Equals(ROL_OFICIAL_CREDITO) || ((objUsario)Session["usuarios"]).SCodigoRol.Equals(ROL_JEFE_VENTANILLA)) 
            {
                ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select  trunc(to_date(cpa.FECHA_MODIFICACION)) as FECHA_MODIFICACION, cpa.id_secuencia, cpa.cod_id_sujeto, cpa.nombre, cpa.celular, cpa.asignacion_cupo, cpa.plazo_maximo, cpa.ampliacion_plazo, cpa.canton,  "
                                                                                        + "(select sa.nombre_agencia from VIMACOOP.SIFV_AGENCIAS sa where sa.codigo_agencia = cpa.agencia) as agencia, cpa.observacion, " 
                                                                                        + "case when cpa.estado_gestion='P' THEN 'PENDIENTE' when cpa.estado_gestion='C' THEN 'CONTACTADO' when cpa.estado_gestion='L' THEN 'LLAMAR'  ELSE '' end as estado_gestion from USR_REPORTES.CRED_PREAPROBADOS_CAMPA cpa "
                                                                                        + "inner join coopcrea.sifv_usuarios_roles sur on cpa.agencia = sur.codigo_sucursal where ((sur.codigo_rol = 'JEF_AGEN') or (sur.codigo_rol = 'OFC_SR') or (sur.codigo_rol = 'SUP_VENT')) and sur.codigo_sucursal = "
                                                                                        + ((objUsario)Session["usuarios"]).SCodSuc+ " and sur.codigo_usuario = "+ ((objUsario)Session["usuarios"]).SCodigoUser, out sError));
                editUpdate = false;


            } else if (((objUsario)Session["usuarios"]).SCodigoRol.Equals("DIR_NEG") || ((objUsario)Session["usuarios"]).SCodigoRol.Equals("JEF_CRED") || ((objUsario)Session["usuarios"]).SCodigoRol.Equals("ASIS_NEG") )
            {
                ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select  trunc(to_date(cpa.FECHA_MODIFICACION)) as FECHA_MODIFICACION, cpa.id_secuencia, cpa.cod_id_sujeto, cpa.nombre, cpa.celular, cpa.asignacion_cupo, cpa.plazo_maximo, cpa.ampliacion_plazo, cpa.canton, " +
                                                                                              "(select sa.nombre_agencia from VIMACOOP.SIFV_AGENCIAS sa where sa.codigo_agencia = cpa.agencia) as agencia, cpa.observacion, " +
                                                                                              "case when cpa.estado_gestion='P' THEN 'PENDIENTE' when cpa.estado_gestion='C' THEN 'CONTACTADO' when cpa.estado_gestion='L' THEN 'LLAMAR'  ELSE '' end as estado_gestion " +
                                                                                              "from USR_REPORTES.CRED_PREAPROBADOS_CAMPA cpa ", out sError));
                editUpdate = false;


            }else if (((objUsario)Session["usuarios"]).SCodigoRol.Equals(ROL_SERVICIO_CLIENTE) || ((objUsario)Session["usuarios"]).SCodigoRol.Equals(ROL_ASESOR_ROTATIVO))
            {
                ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select  trunc(to_date(cpa.FECHA_MODIFICACION)) as FECHA_MODIFICACION, cpa.id_secuencia, cpa.cod_id_sujeto, cpa.nombre, cpa.celular, cpa.asignacion_cupo, cpa.plazo_maximo, cpa.ampliacion_plazo, cpa.canton, " +
                                                                                              "(select sa.nombre_agencia from VIMACOOP.SIFV_AGENCIAS sa where sa.codigo_agencia = cpa.agencia) as agencia, cpa.observacion, " +
                                                                                              "case when cpa.estado_gestion='P' THEN 'PENDIENTE' when cpa.estado_gestion='C' THEN 'CONTACTADO' when cpa.estado_gestion='L' THEN 'LLAMAR'  ELSE '' end as estado_gestion, " +
                                                                                              "cpa.usuario_modificacion as cod_usuario_crea, (select s.usu_nombres||' '||s.usu_apellidos from coopcrea.sifv_usuarios_sistema s where s.codigo_usuario = cpa.usuario_modificacion) as usuarioCrea, " +
                                                                                              "cpa.usuario_modifica_contactado as cod_usuario_actualiza,  (select s.usu_nombres||' '||s.usu_apellidos from coopcrea.sifv_usuarios_sistema s where s.codigo_usuario = cpa.usuario_modifica_contactado) as usuarioActualiza " +
                                                                                              "from USR_REPORTES.CRED_PREAPROBADOS_CAMPA cpa ", out sError));
                editUpdate = true;


            }
            else
            {
                ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select  trunc(to_date(cpa.FECHA_MODIFICACION)) as FECHA_MODIFICACION, cpa.id_secuencia, cpa.cod_id_sujeto, cpa.nombre, cpa.celular, cpa.asignacion_cupo, cpa.plazo_maximo, cpa.ampliacion_plazo, cpa.canton, " +
                                                                                               "(select sa.nombre_agencia from VIMACOOP.SIFV_AGENCIAS sa where sa.codigo_agencia = cpa.agencia) as agencia, cpa.observacion, " +
                                                                                               "case when cpa.estado_gestion='P' THEN 'PENDIENTE' when cpa.estado_gestion='C' THEN 'CONTACTADO' when cpa.estado_gestion='L' THEN 'LLAMAR'  ELSE '' end as estado_gestion " +
                                                                                               "from USR_REPORTES.CRED_PREAPROBADOS_CAMPA cpa where cpa.estado_gestion='P' ", out sError));
                editUpdate = true;
            }            

            if (sError.Length == 0)
            {
                
                grdListaCredPreAprobado.DataSource = ds.Tables[0];
                dt = ds.Tables[0];
                //ViewState["DatosGrid"] = ds.Tables[0];
                grdListaCredPreAprobado.DataBind();
                
            }
            else 
            {
                etiqueta = "ERROR : MENSAJE_BD LISTA SUCURSALES";
                mensajeError = sError;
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

            etiqueta = "Exception: LISTA CREDITO PREAPROBADO";
            mensajeError = "Ha ocurrido un error al momento de cargar el listado: " + ex + " linea: " + linea;
            dt = null;
        }
        return dt;
    }

    private DataTable getAgencia(out string mensajeError, out string etiqueta) 
    {
        string sPV_Error, sError;
        etiqueta = "";
        mensajeError = "";
        DataTable dt = new DataTable();
        try
        {
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select sa.codigo_agencia, sa.nombre_agencia "
                                                                                                +"from VIMACOOP.SIFV_AGENCIAS sa "
                                                                                                + "where sa.estado = 1 "
                                                                                                +"order by sa.codigo_agencia ", out sError));
            if (sError.Length == 0)
            {
                dt = ds.Tables[0];
            }
            else
            {
                etiqueta = "ERROR : MENSAJE_BD LISTA SUCURSALES";
                mensajeError = sError;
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

            etiqueta = "Exception: LISTA CREDITO PREAPROBADO";
            mensajeError = "Ha ocurrido un error al momento de cargar el listado: " + ex + " linea: " + linea;
            dt = null;
        }
        return dt;
    }

    protected void grdListaCredPreAprobado_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        string mensajeError, etiqueta;
        DataTable dt = getListaCreditoPreAprobado(out mensajeError, out etiqueta);
        if (mensajeError.Length == 0)
        {
            grdListaCredPreAprobado.EditIndex = -1;
            grdListaCredPreAprobado.DataSource = dt;
            grdListaCredPreAprobado.DataBind();
        }
        else
        {
            OKMessageBox1.ShowMessage(mensajeError, etiqueta);
        }
    }

    protected void grdListaCredPreAprobado_RowEditing(object sender, GridViewEditEventArgs e)
    {
        
    }

    protected void grdListaCredPreAprobado_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        string sPvError, sError, mensajeError, etiqueta;
        string estadoGestion = "C";
        try 
        {
            GridViewRow row = grdListaCredPreAprobado.Rows[e.RowIndex];

            DropDownList ddlAgencia = (DropDownList)row.FindControl("ddlAgencia");
            TextBox txtObservacion = (TextBox)row.FindControl("txtObservacion");

            if (ddlAgencia == null || string.IsNullOrWhiteSpace(ddlAgencia.SelectedValue))
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar el valor de Agencia.");
                return;
            }

            if (txtObservacion == null || string.IsNullOrWhiteSpace(txtObservacion.Text))
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar una observación.");
                return;
            }

            string agenciaSeleccionada = ddlAgencia.SelectedValue.Trim();
            string observacion = txtObservacion.Text.Trim();

            // Obtener ID o clave primaria desde el DataKeys si tienes configurado
            string codIdSujeto = grdListaCredPreAprobado.DataKeys[e.RowIndex].Value.ToString();

            if (((objUsario)Session["usuarios"]).SCodigoRol.Equals(ROL_SERVICIO_CLIENTE) || ((objUsario)Session["usuarios"]).SCodigoRol.Equals(ROL_ASESOR_ROTATIVO))
            {
                (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("update USR_REPORTES.CRED_PREAPROBADOS_CAMPA "
                                                                            + "set agencia = " + agenciaSeleccionada + ", observacion = '" + observacion
                                                                            + "',usuario_modifica_contactado=" + ((objUsario)Session["usuarios"]).SCodigoUser + ",fecha_modifica_contactado = sysdate where id_secuencia=" + codIdSujeto, out sError);
            }
            else 
            {
                (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("update USR_REPORTES.CRED_PREAPROBADOS_CAMPA "
                                                                            + "set agencia = " + agenciaSeleccionada + ", observacion = '" + observacion + "', estado_gestion = '" + estadoGestion
                                                                            + "',USUARIO_MODIFICACION=" + ((objUsario)Session["usuarios"]).SCodigoUser + ",FECHA_MODIFICACION = sysdate where id_secuencia=" + codIdSujeto, out sError);
            }
            

            
            DataTable dt = getListaCreditoPreAprobado(out mensajeError, out etiqueta);
            if (mensajeError.Length == 0)
            {
                grdListaCredPreAprobado.EditIndex = -1;
                grdListaCredPreAprobado.DataSource = dt;
                grdListaCredPreAprobado.DataBind();
            }

            OKMessageBox1.ShowMessage("SE HA ACTUALIZADO LA INFORMACIÓN");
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

            etiqueta = "Exception: ACTUALIZACIÓN DE VALORES";
            mensajeError = "Ha ocurrido un error al momento de actualizar el item seleccionadoo: " + ex + " linea: " + linea;
            
        }

    }

    protected void grdListaCredPreAprobado_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string mensajeError, etiqueta;
            string agenciaActual = DataBinder.Eval(e.Row.DataItem, "agencia").ToString();

            if (((objUsario)Session["usuarios"]).SCodigoRol.Equals("DIR_NEG") || ((objUsario)Session["usuarios"]).SCodigoRol.Equals("JEF_CRED") 
              || ((objUsario)Session["usuarios"]).SCodigoRol.Equals("JEF_AGEN") || ((objUsario)Session["usuarios"]).SCodigoRol.Equals("OFC_SR")
              || ((objUsario)Session["usuarios"]).SCodigoRol.Equals(ROL_JEFE_VENTANILLA)
              || ((objUsario)Session["usuarios"]).SCodigoRol.Equals("ASIS_NEG")
                /*|| ((objUsario)Session["usuarios"]).SCodigoRol.Equals(ROL_SERVICIO_CLIENTE) || ((objUsario)Session["usuarios"]).SCodigoRol.Equals(ROL_ASESOR_ROTATIVO)*/
                ) 
            {
                LinkButton lnkEdit = (LinkButton)e.Row.FindControl("lnkEdit");
                lnkEdit.Visible = editUpdate;

            }

            // Cuando está en modo edición
            if (grdListaCredPreAprobado.EditIndex == e.Row.RowIndex)
            {
                DropDownList ddlEdit = (DropDownList)e.Row.FindControl("ddlAgencia");
                if (ddlEdit != null)
                {
                    ddlEdit.DataSource = getAgencia(out mensajeError, out etiqueta);
                    ddlEdit.DataTextField = "nombre_agencia";
                    ddlEdit.DataValueField = "codigo_agencia";
                    ddlEdit.DataBind();

                    if (ddlEdit.Items.FindByValue(agenciaActual) != null)
                        ddlEdit.SelectedValue = agenciaActual;
                }
            }
            else // Modo visualización (readonly)
            {
                DropDownList ddlReadOnly = (DropDownList)e.Row.FindControl("ddlAgencia");
                if (ddlReadOnly != null)
                {
                    ddlReadOnly.DataSource = getAgencia(out mensajeError, out etiqueta);
                    ddlReadOnly.DataTextField = "nombre_agencia";
                    ddlReadOnly.DataValueField = "codigo_agencia";
                    ddlReadOnly.DataBind();

                    if (ddlReadOnly.Items.FindByText(agenciaActual) != null) 
                    { 
                        //ddlReadOnly.SelectedValue = agenciaActual;
                        ddlReadOnly.SelectedItem.Text = agenciaActual;
                    }
                    

                    ddlReadOnly.Enabled = false; // lo bloqueas
                }
            }
        }
        
    }

    protected void grdListaCredPreAprobado_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdListaCredPreAprobado.PageIndex = e.NewPageIndex;
        string mensajeError, etiqueta;
        DataTable dt = getListaCreditoPreAprobado(out mensajeError, out etiqueta);
        if (mensajeError.Length == 0)
        {
            grdListaCredPreAprobado.EditIndex = -1;
            grdListaCredPreAprobado.DataSource = dt;
            grdListaCredPreAprobado.DataBind();
        }
        else
        {
            OKMessageBox1.ShowMessage(mensajeError, etiqueta);
        }
    }

    protected void btnExportExcel_Click(object sender, EventArgs e)
    {        
        DataSet ds = new DataSet();
        try
        {
            string mensajeError, etiqueta;
            DataTable dt = getListaCreditoPreAprobado(out mensajeError, out etiqueta);
            if (mensajeError.Length == 0)
            {
                grdListaCredPreAprobado.EditIndex = -1;
                grdListaCredPreAprobado.DataSource = dt;
                grdListaCredPreAprobado.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage(mensajeError, etiqueta);
            }
            if (mensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : REPORTE MARCACIONES DE RELOJ BIOMETRICO", mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR EXTRUCTURA EXCEL I02");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            string rutaPrincipal, am1;
            ZipFile zipArchivosMarcacion = new ZipFile();

            rutaPrincipal = @"C:\ReportesCreditoPreaprobados";
            Directory.CreateDirectory(rutaPrincipal);

            string subrutaMarcacion = @"" + rutaPrincipal + "\\reporteCreditoPreaprobados_";
            Directory.CreateDirectory(subrutaMarcacion);

            var mprincipal = new XLWorkbook();
            mprincipal.Worksheets.Add(dt);
            am1 = subrutaMarcacion + "\\reporteCreditoPreaprobados_.xlsx";
            mprincipal.SaveAs(subrutaMarcacion + "\\reporteCreditoPreaprobados_.xlsx");

            zipArchivosMarcacion.AddFile(am1, "");


            zipArchivosMarcacion.Save(subrutaMarcacion + ".zip");


            if (Directory.Exists(subrutaMarcacion))
            {
                Directory.Delete(subrutaMarcacion, true);
            }
            Response.Redirect("~/printxls.aspx?archivo=" + subrutaMarcacion + ".zip");


        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            int linea = frame.GetFileLineNumber();

            //log.Error("Ha ocurrido un error al momento de genrar archivo EXCEL la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Reloj Biometrico");

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REPORTE DE CREDITOS APROBADOS.", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REPORTE DE CREDITOS APROBADOS.");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void txtFiltroCodIdSujeto_TextChanged(object sender, EventArgs e)
    {
        string mensajeError = "", etiqueta = "";
        // Obtener el valor del filtro
        string filtro = ((TextBox)sender).Text.Trim();

        DataTable dt = getListaCreditoPreAprobado(out mensajeError, out etiqueta);
        
        if (!string.IsNullOrEmpty(filtro))
        {
            DataView dv = dt.DefaultView;
            dv.RowFilter = string.Format("cod_id_sujeto LIKE '%{0}%'", filtro.Replace("'", "''"));
            grdListaCredPreAprobado.DataSource = dv;
        }
        else
        {
            grdListaCredPreAprobado.DataSource = dt;
        }

        grdListaCredPreAprobado.DataSource = dt;
        grdListaCredPreAprobado.DataBind();

    }

    protected void txtFiltroNombre_TextChanged(object sender, EventArgs e)
    {
        string mensajeError = "", etiqueta = "";
        // Obtener el valor del filtro
        string filtro = ((TextBox)sender).Text.Trim();

        DataTable dt = getListaCreditoPreAprobado(out mensajeError, out etiqueta);

        if (!string.IsNullOrEmpty(filtro))
        {
            DataView dv = dt.DefaultView;
            dv.RowFilter = string.Format("nombre LIKE '%{0}%'", filtro.Replace("'", "''"));
            grdListaCredPreAprobado.DataSource = dv;
        }
        else
        {
            grdListaCredPreAprobado.DataSource = dt;
        }

        grdListaCredPreAprobado.DataSource = dt;
        grdListaCredPreAprobado.DataBind();
    }
    /*
    protected void grdListaCredPreAprobado_Sorting(object sender, GridViewSortEventArgs e)
    {
        DataTable dt = ViewState["DatosGrid"] as DataTable; // Asegúrate de tener los datos en ViewState

        if (dt != null)
        {
            string sortExpression = e.SortExpression;
            string sortDirection = GridViewSortDirection == "ASC" ? "DESC" : "ASC";

            GridViewSortDirection = sortDirection;

            dt.DefaultView.Sort = sortExpression + " " + sortDirection;

            grdListaCredPreAprobado.DataSource = dt;
            grdListaCredPreAprobado.DataBind();
        }
    }

    private string GridViewSortDirection
    {
        get { return ViewState["SortDirection"] as string ?? "ASC"; }
        set { ViewState["SortDirection"] = value; }
    }
    */
}