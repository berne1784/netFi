using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDatosObjetos;
using CapaDeDatosNomina;
using CapaDeValidacion;

public partial class Nomina_SolicitudPermisos : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "NOM_SOLI_PERMISOS";

    string sCodigoOpcion = "NOM_SOLI_PERMISOS";
    string sSubCodigo = "NOM_CER_MED";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb2_OkButtonPressed);

        if (!IsPostBack)
        {
            string sCodigoEmpleado, sNombreEmpleado, sCodigoCargo,sMensajeError, sEtiqueta;

            txtCodigoTipoPermoisos.Enabled = false;

            ListaTipoPermisos(out sMensajeError, out sEtiqueta);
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

            DatosEmpleadoSocio(out sCodigoEmpleado, out sNombreEmpleado, out sCodigoCargo, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                /*lblCodigoEmpleado.Text = sCodigoEmpleado;
                lblNombreEmpleado.Text = sNombreEmpleado;*/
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

            lblNumRegGRD.Text = "0";
            rblAdjuntarDocumento.Enabled = false;
        }
    }

    private void DatosEmpleadoSocio(out string sCodigoEmpleado, out string sNombreEmpleado, out string sCodigoCargo, out string sMensajerror, out string sEtiqueta)
    {
        string sPV_Error, sError = "";
        sCodigoEmpleado = "";
        sNombreEmpleado = "";
        sCodigoCargo = "";
        sEtiqueta = "";
        sMensajerror = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet ds = (new clsNomina(objGen)).DatosEmpleado(((objUsario)Session["usuarios"]).SCodigoUser, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        sCodigoEmpleado = ds.Tables[0].Rows[0]["codigo_empleado"].ToString();
                        sNombreEmpleado = ds.Tables[0].Rows[0]["nombre_empleado"].ToString();
                        sCodigoCargo = ds.Tables[0].Rows[0]["codigo_cargo"].ToString();
                    }
                    else
                    {
                        sEtiqueta = "MENSAJE";
                        sMensajerror = "No se ha encontrado ningun registro.<br>" +
                                       "Esto se debe a que no se encuntra registrado como empleado o su información no coincide con su perfil de usuario.<br>" +
                                       "Por favor realizar su ingreso como empleado o actualizar su información de usuario.";
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DATOS EMPLEADO";
                    sMensajerror = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS EMPLEADO";
                sMensajerror = sError;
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

            sEtiqueta = "Exception : DATOS EMPLEADO";
            sMensajerror = "Ha ocurrido un error al momento de obtener los datos del empleado..." + "<br>" +
                           "Mensaje de Error: " + ex.Message + "<br>" +
                           "Número Línea: " + linea;
        }
    }

    private void ListarEmpleados()
    {
        string sError = "";
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dt = (new clsNomina(objGen)).ListarEmpleados(out sError);
            if (sError.Length == 0)
            {
                grdEmpleados.DataSource = dt.Tables[0];
                grdEmpleados.DataBind();
            }
            else
            {
             
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR LISTADO EMPLEADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR LISTADO EMPLEADOS");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTADO EMPLEADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTADO EMPLEADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void ListaTipoPermisos(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).TipoPermisos(out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    ddlTiposPermisos.DataValueField = "NOM_CODIGO_PERMISO";
                    ddlTiposPermisos.DataTextField = "NOM_PERMISO_DESCRIPCION";
                    ddlTiposPermisos.DataSource = ds.Tables[0];
                    ddlTiposPermisos.DataBind();
                    
                    ddlTiposPermisos_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : TIPOS PERMISOS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : TIPOS PERMISOS";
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

            sEtiqueta = "Exception : TIPOS DE PERMISOS";
            sMensajeError = "Ha ocurrido un error al momento de listar los tipo de permisos." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    public void GuardarSolicitudPermiso(string sAccion,out string sCodigoSolicitudOutPut, out string sMensajeError, out string sEtiqueta)
    {
        sCodigoSolicitudOutPut = "";
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            if ((new clsNomina((objGeneral)Session["servidor"])).GuardarSolicitudPermisos(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                 lblNumeroSolicitud.Text,lblCodigoEmpleado.Text,txtCodigoTipoPermoisos.Text,TxtFechaInicial.Text,txtFechaFinal.Text,txtHoraInicial.Text,
                                                                 txtHoraFinal.Text,rblAdjuntarDocumento.SelectedValue,txtObservaciones.Text,sAccion,out sCodigoSolicitudOutPut, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    sEtiqueta = "MENSAJE_BD : " + sAccion + " INFORMACIÓN";
                    sMensajeError = "";
                }
                else
                {
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : " + sAccion + " INFORMACIÓN";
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

            sEtiqueta = "Exception : " + sAccion + " INFORMACIÓN";
            sMensajeError = "Ha ocurrido un error al momento de guardar o eliminar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    void omb2_OkButtonPressed(object sender, EventArgs args)
    {
        btnNuevo_Click(null, null);
    }

    protected void btnBuscarEmpleado_Click(object sender, EventArgs e)
    {
        if (txtFiltroBusquedaEmpleado.Text.Trim().Length > 0)
        {
            try
            {
                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];

                DataSet dt = (new clsNomina(objGen)).BusquedaEmpleados(txtFiltroBusquedaEmpleado.Text.ToUpper(), ddlTipoBusquedaEmpleado.SelectedValue, out sError);
                if (sError.Length == 0)
                {
                    if (dt.Tables[0].Rows[0][0].ToString() == "ok")
                    {
                        grdEmpleados.DataSource = dt.Tables[1];
                        grdEmpleados.DataBind();
                    }
                    else
                    {
                       // OKMessageBox1.ShowMessage(dt.Tables[0].Rows[0][0].ToString(), "MENSAJE BD : BUSCA EMPLEADOS");
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSCA EMPLEADOS", dt.Tables[0].Rows[0][0].ToString(), out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSCA EMPLEADOS");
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
                  
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCA EMPLEADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCA EMPLEADOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCA EMPLEADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCA EMPLEADOS");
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
            ListarEmpleados();
        }
    }

    protected void grdEmpleados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdEmpleados.Rows.Count; i++)
                    grdEmpleados.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                lblCodigoEmpleado.Text = ((Label)grdEmpleados.Rows[rowNum].FindControl("lblCodigoGRD")).Text;
                lblNombreEmpleado.Text = ((Label)grdEmpleados.Rows[rowNum].FindControl("lblApePatGRD")).Text + " " +
                                         ((Label)grdEmpleados.Rows[rowNum].FindControl("lblApeMatGRD")).Text + " " +
                                         ((Label)grdEmpleados.Rows[rowNum].FindControl("lblNombreGRD")).Text;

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

       
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR EMPLEADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR EMPLEADO");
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

    protected void ddlTiposPermisos_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoTipoPermoisos.Text = ddlTiposPermisos.SelectedValue;

        string[] IDTransaIP = new string[2];

        char[] delimiterChars = { ':' };
        string[] words = ddlTiposPermisos.SelectedItem.ToString().Split(delimiterChars);

        rblAdjuntarDocumento.SelectedValue = words[1];
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("SolicitudPermisos.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sHora = "17:30";

        try
        {
            string sCodigoSolicitudOutPut, sMensajeError, sEtiqueta;

            if (lblCodigoEmpleado.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado a ningun empleado...");
                return;
            }

            if (lblCodigoEmpleado.Text.Length == 0 || txtCodigoTipoPermoisos.Text.Length == 0 || TxtFechaInicial.Text.Length == 0 ||
                txtFechaFinal.Text.Length == 0 || txtHoraInicial.Text.Length == 0 || txtObservaciones.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que completar la información...");
                return;
            }


            string sValidaFechas = (new clsValidacion().ValidaFecha("2", TxtFechaInicial.Text, txtFechaFinal.Text, out sMensajeError));
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, "VALIDA FECHAS");
                return;
            }

            if (txtFechaFinal.Text.Length != 0)
            {
                if (Convert.ToDateTime(Convert.ToDateTime(txtHoraInicial.Text).ToString("HH:mm")) > Convert.ToDateTime(sHora))
                {
                    OKMessageBox1.ShowMessage("La hora inicial no puede superar las 17:30");
                    return;
                }
            }

            if (txtHoraFinal.Text.Length != 0)
            {
                if (Convert.ToDateTime(Convert.ToDateTime(txtHoraFinal.Text).ToString("HH:mm")) > Convert.ToDateTime(sHora))
                {
                    OKMessageBox1.ShowMessage("La hora final no puede superar las 17:30");
                    return;
                }
            }

            if (txtHoraFinal.Text.Length != 0 && txtHoraInicial.Text.Length != 0)
            {
                string sValidaHoras = (new clsValidacion().ValidaHora("2", txtHoraInicial.Text, txtHoraFinal.Text, out sMensajeError));
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, "VALIDA HORAS");
                    return;
                }
            }



            //if (Convert.ToDateTime(TxtFechaInicial.Text) == Convert.ToDateTime(txtFechaFinal.Text))
            //{
            //    if (lblCodigoEmpleado.Text.Length == 0 || txtCodigoTipoPermoisos.Text.Length == 0 || TxtFechaInicial.Text.Length == 0 ||
            //    txtFechaFinal.Text.Length == 0 || txtHoraInicial.Text.Length == 0 || txtHoraFinal.Text.Length == 0)
            //    {
            //        OKMessageBox1.ShowMessage("Tiene que completar la información...");
            //        return;
            //    }

            //    string sValidaHoras = (new clsValidacion().ValidaHora("2", txtHoraInicial.Text, txtHoraFinal.Text, out sMensajeError));
            //    if (sMensajeError.Length != 0)
            //    {
            //        OKMessageBox1.ShowMessage(sMensajeError, "VALIDA HORAS");
            //        return;
            //    }

            //    if (Convert.ToDateTime(Convert.ToDateTime(txtHoraInicial.Text).ToString("HH:mm")) > Convert.ToDateTime(sHora))
            //    {
            //        OKMessageBox1.ShowMessage("La hora inicial no puede superar las 17:30");
            //        return;
            //    }

            //    if (Convert.ToDateTime(Convert.ToDateTime(txtHoraFinal.Text).ToString("HH:mm")) > Convert.ToDateTime(sHora))
            //    {
            //        OKMessageBox1.ShowMessage("La hora final no puede superar las 17:30");
            //        return;
            //    }
            //}
            //else
            //{
            //    if (lblCodigoEmpleado.Text.Length == 0 || txtCodigoTipoPermoisos.Text.Length == 0 || 
            //        TxtFechaInicial.Text.Length == 0 || txtFechaFinal.Text.Length == 0)
            //    {
            //        OKMessageBox1.ShowMessage("Tiene que completar la información...");
            //        return;
            //    }
            //}            

           

            GuardarSolicitudPermiso("GRABAR", out sCodigoSolicitudOutPut, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                lblNumeroSolicitud.Text = sCodigoSolicitudOutPut;
                OKMessageBox1.ShowMessage("La solicitud se guardo exitosamente...");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sCodigoSolicitudOutPut, sMensajeError, sEtiqueta;

        if (lblNumeroSolicitud.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No se puede eliminar la solicitud debido a que no existe el código. Verificar la información...");
            return;
        }

        GuardarSolicitudPermiso("ELIMINAR", out sCodigoSolicitudOutPut, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            lblNumeroSolicitud.Text = sCodigoSolicitudOutPut;
            OKMessageBox2.ShowMessage("La solicitud se elimino exitosamente...");
        }
        else
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
        }
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta seguro de elimina la solicitud");
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtNombreEmpleadoFiltro.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el nombre del empleado...");
                return;
            }

            DataSet dt = (new clsNomina((objGeneral)Session["servidor"])).BuscaPermisosEmpleados(txtNombreEmpleadoFiltro.Text,out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdSolicitudPermisos.DataSource = dt.Tables[0];
                    grdSolicitudPermisos.DataBind();
                }
                else
                {
                 
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSQUEDA PERMISOS EMPLEADO", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSQUEDA PERMISOS EMPLEADO");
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
            
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSQUEDA PERMISOS EMPLEADO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSQUEDA PERMISOS EMPLEADO");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSQUEDA PERMISOS EMPLEADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSQUEDA PERMISOS EMPLEADO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdSolicitudPermisos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdSolicitudPermisos.Rows[int.Parse(lblNumRegGRD.Text)].BackColor = System.Drawing.Color.White;

                lblNumRegGRD.Text = rowNum.ToString();

                lblNumeroSolicitud.Text = ((Label)grdSolicitudPermisos.Rows[rowNum].FindControl("lblCodigoSolicitudGRDPERMI")).Text;
                lblCodigoEmpleado.Text = ((Label)grdSolicitudPermisos.Rows[rowNum].FindControl("lblCodigoEmpleadodGRDPERMI")).Text;
                lblNombreEmpleado.Text = ((Label)grdSolicitudPermisos.Rows[rowNum].FindControl("lblApellidoPatEmpleadoGRDPERMI")).Text + " " +
                                         ((Label)grdSolicitudPermisos.Rows[rowNum].FindControl("lblApellidoMatEmpleadoGRDPERMI")).Text + " " +
                                         ((Label)grdSolicitudPermisos.Rows[rowNum].FindControl("lblNombresEmpleadoGRDPERMI")).Text;
                ddlTiposPermisos.Text = ((Label)grdSolicitudPermisos.Rows[rowNum].FindControl("lblCodigoPermisoGRDPERMI")).Text;
                ddlTiposPermisos_SelectedIndexChanged(null, null);
                TxtFechaInicial.Text = ((Label)grdSolicitudPermisos.Rows[rowNum].FindControl("lblFechaIncialGRDPERMI")).Text;
                txtFechaFinal.Text = ((Label)grdSolicitudPermisos.Rows[rowNum].FindControl("lblFechaFinalGRDPERMI")).Text;
                txtHoraInicial.Text = ((Label)grdSolicitudPermisos.Rows[rowNum].FindControl("lblHoraIncialGRDPERMI")).Text;
                txtHoraFinal.Text = ((Label)grdSolicitudPermisos.Rows[rowNum].FindControl("lblHoraFinalGRDPERMI")).Text;
                txtObservaciones.Text = ((Label)grdSolicitudPermisos.Rows[rowNum].FindControl("lblObservacionesGRDPERMI")).Text;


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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR BUSQUEDA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR BUSQUEDA");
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

    protected void btnDocumentos_Click(object sender, EventArgs e)
    {
        string sActiva = "A";

        if (lblCodigoEmpleado.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el código del empleado");
            return;
        }

        if (lblNumeroSolicitud.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el código de solicitud...");
            return;
        }

        IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + lblCodigoEmpleado.Text + "&NUMERO_OPERACION=" + lblNumeroSolicitud.Text + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + "0";
        ModalPopupExtender_DOCUFIN.Show();
    }

    protected void txtFechaFinal_TextChanged(object sender, EventArgs e)
    {
        txtHoraInicial.Text = null;
        txtHoraFinal.Text = null;
        txtHoraInicial.Enabled = true;
        txtHoraFinal.Enabled = true;
        /*txtHoraInicial.Enabled = false;
        txtHoraFinal.Enabled = false;*/

        /*if (Convert.ToDateTime(TxtFechaInicial.Text) == Convert.ToDateTime(txtFechaFinal.Text))
        {
            txtHoraInicial.Enabled = true;
            txtHoraFinal.Enabled = true;
        }*/
    }
}