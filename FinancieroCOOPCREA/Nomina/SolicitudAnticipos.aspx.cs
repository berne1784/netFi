
using CapaDatosObjetos;
using CapaDeDatosNomina;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Diagnostics;
using CapaDeValidacion;

public partial class SolicitudAnticipos : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "NOM_SOLI_ANT";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            grdEmpleados.DataSource = null;
            grdEmpleados.DataBind();
            ListarTiposAnticipo();
            ListarEmpleados();

            DatosEmpleadoSocio(out sMensajeError, out sEtiqueta);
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

    private void DatosEmpleadoSocio(out string sMensajerror, out string sEtiqueta)
    {
        string sPV_Error, sError = "";
        sEtiqueta = "";
        sMensajerror = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet ds = (new clsNomina(objGen)).DatosEmpleado(((objUsario)Session["usuarios"]).SCodigoUser,out sPV_Error,out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    txtCodEmpleado.Text = ds.Tables[0].Rows[0]["codigo_empleado"].ToString();
                    txtNombreEmpleado.Text = ds.Tables[0].Rows[0]["nombre_empleado"].ToString();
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
         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR LISTADO EMPLEADOS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR LISTADO EMPLEADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    private void ListarTiposAnticipo()
    {
        string sError, sPVError;
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];
            DataSet ds = (new clsNomina(objGen)).ListarTiposAnticipo(out sPVError, out sError);

            if(sError.Length == 0)
            {
                if(sPVError.Length == 0)
                {
                    ddlTipoAnticipo.DataTextField = "NOM_ANT_DESCRIPCION";
                    ddlTipoAnticipo.DataValueField = "NOM_ANT_CODIGO";
                    ddlTipoAnticipo.DataSource = ds.Tables[0];
                    ddlTipoAnticipo.DataBind();
                    ddlTipoAnticipo_SelectedIndexChanged(null, null);
                }
                else
                {
                  
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTADO TIPOS ANTICIPO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTADO TIPOS ANTICIPO");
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
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTADO TIPOS ANTICIPO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTADO TIPOS ANTICIPO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

        } catch(Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTADO TIPOS ANTICIPO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTADO TIPOS ANTICIPO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdEmpleados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int rowNum = int.Parse(e.CommandArgument.ToString());
        txtCodEmpleado.Text = ((Label)grdEmpleados.Rows[rowNum].FindControl("lblCodigoGRD")).Text;
        txtNombreEmpleado.Text = ((Label)grdEmpleados.Rows[rowNum].FindControl("lblNombreGRD")).Text + " " + ((Label)grdEmpleados.Rows[rowNum].FindControl("lblApePatGRD")).Text + " " + ((Label)grdEmpleados.Rows[rowNum].FindControl("lblApeMatGRD")).Text;
    }

    protected void btnBuscarEmpleado_Click(object sender, EventArgs e)
    {
        if (txtFiltroBusquedaEmpleado.Text.Trim().Length > 0)
        {
            string sError = "";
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
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSCA EMPLEADOS "+ dt.Tables[0].Rows[0][0].ToString());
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

    protected void ddlTipoAnticipo_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodTipoAnticipo.Text = ddlTipoAnticipo.SelectedValue;
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        limpiarCampos();
    }

    private void limpiarCampos()
    {
        btnGuardar.Enabled = true;
        ddlTipoAnticipo.SelectedValue = "1";
        txtMontoAnticipo.Text = "";
        txtCodEmpleado.Text = "";
        txtNombreEmpleado.Text = "";
        txtFiltroBusquedaEmpleado.Text = "";
        txtObservaciones.Value = "";
        ddlTipoBusquedaEmpleado.SelectedValue = "APE";
        ListarEmpleados();
    }

    private bool validarCampos()
    {
        if(txtCodEmpleado.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Seleccione un empleado para continuar.");
            return false;
        }

        if(txtMontoAnticipo.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Ingrese el valor del anticipo para continuar.");
            return false;
        }

        try
        {
            decimal val = Convert.ToDecimal(txtMontoAnticipo.Text);
        }
        catch
        {
            OKMessageBox1.ShowMessage("Ingrese un valor valido de anticipo.");
            return false;
        }

        if(txtObservaciones.Value.Trim().Length == 0)
        {
            OKMessageBox1.ShowMessage("Ingrese una observacion para continuar.");
            return false;
        }

        return true;
    }

    private bool grabarEliminar(string opcion, string numSolicitud)
    {
        string sError, sPVError;
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        string mensaje = opcion.ToUpper().Equals("GRABAR") ? "Solicitud de anticipo generada exitosamente." : "Solicitud de anticipo eliminada exitosamente.";

        try
        {
            bool grabadoEliminado = (new clsNomina(objGen)).MantenimientoAnticipos(opcion.ToUpper(), numSolicitud, objUse.SCodigoUser, objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge,
                txtCodEmpleado.Text, "P", txtCodTipoAnticipo.Text, txtMontoAnticipo.Text, txtObservaciones.InnerText, "", out sPVError, out sError);

            if (grabadoEliminado && sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    OKMessageBox1.ShowMessage(mensaje);
                    return true;
                }
                else
                {
                    mensaje = opcion.ToUpper().Equals("GRABAR") ? "ERROR : GRABAR ANTICIPO" : "ERROR : ELIMINAR ANTICIPO";
                    OKMessageBox1.ShowMessage(sPVError, mensaje);
                    return false;
                }
            }
            else
            {
                mensaje = opcion.ToUpper().Equals("GRABAR") ? "ERROR : GRABAR ANTICIPO" : "ERROR : ELIMINAR ANTICIPO";
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", mensaje, sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, mensaje);
                    return true;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return false;
                }
            }
        }
        catch (Exception ex)
        {

            mensaje = opcion.ToUpper().Equals("GRABAR") ? "Exception : GRABAR ANTICIPO" : "Exception : ELIMINAR ANTICIPO";
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", mensaje, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, mensaje);
                return true;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return false;
            }

        }
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        if(validarCampos())
        {
            if (grabarEliminar("GRABAR", "0"))
                btnGuardar.Enabled = false;
        }
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        if(validarCampos())
        {
            /*if (grabarEliminar("ELIMINAR", "0"))
                btnEliminar.Enabled = false;*/
        }
    }
}