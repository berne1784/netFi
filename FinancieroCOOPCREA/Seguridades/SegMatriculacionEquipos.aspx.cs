using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosActivosFijos;
using CapaDeDatosSeguridades;
using CapaDeDatosSuministros;
using CapaDeValidacion;
using iTextSharp.text.pdf.codec.wmf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing.Printing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Seguridades_SegMatriculacionEquipos : System.Web.UI.Page
{
    string sError, sPVError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string mensajeError, etiqueta;

            TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaCaduca.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            sucursales(out mensajeError, out etiqueta);
            if (mensajeError.Length != 0)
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

            listaProcesos(out mensajeError, out etiqueta);
            if (mensajeError.Length != 0)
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

            listaMaquinasRegistradas(out mensajeError, out etiqueta);
            if (mensajeError.Length != 0)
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
        }
    }

    private void sucursales(out string mensajeError, out string etiqueta)
    {
        string sError;

        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet dt = (new clsAccesos((objGeneral)Session["servidor"])).CargarDatosSucursal(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlSucursal.DataTextField = "descripcion";
                ddlSucursal.DataValueField = "codigo_sucursal";
                ddlSucursal.DataSource = dt.Tables[0];
                ddlSucursal.DataBind();

                ddlSucursal_SelectedIndexChanged(null, null);
            }
            else
            {
                etiqueta = "ERROR : LISTA SUCURSALES";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception : LISTA SUCURSALES";
            mensajeError = "" + ex;
        }
    }

    private void usuarios(string codigoSucursal, out string mensajeError, out string etiqueta)
    {
        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet dt = (new clsAccesos((objGeneral)Session["servidor"])).CargarDatosAgencia(((objUsario)Session["usuarios"]).SCodigoEmp, codigoSucursal, "F", out sError);
            if (sError.Length == 0)
            {
                ddlUsuarios.DataTextField = "nombres";
                ddlUsuarios.DataValueField = "codigo_usuario";
                ddlUsuarios.DataSource = dt.Tables[1];
                ddlUsuarios.DataBind();

                ddlUsuarios_SelectedIndexChanged(null, null);
            }
            else
            {
                etiqueta = "ERROR : LISTA USUARIOS";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception : LISTA USUARIOS";
            mensajeError = "" + ex;
        }
    }

    private void listaProcesos(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaDepartamentos(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlProcesos.DataValueField = "DEP_CODIGO";
                ddlProcesos.DataTextField = "DEP_DESCRIPCION";

                ddlProcesos.DataSource = dt.Tables[0];
                ddlProcesos.DataBind();

                ddlProcesos_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR PROCESOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTAR PROCESOS";
            sMensajeError = "" + ex;
        }
    }

    private void listaMaquinasRegistradas(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsSeguridad((objGeneral)Session["servidor"])).listMaquinas("TOD", "-1", "", out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdEquipos.DataSource = ds.Tables[0];
                    grdEquipos.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTAR MAQUINAS";
                    sMensajeError = sError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR MAQUINAS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTAR MAQUINAS";
            sMensajeError = "" + ex;
        }
    }

    private void nuevo()
    {
        lblCodigoMatriculacion.Text = "";
        ddlSucursal.SelectedIndex = 0;
        ddlSucursal_SelectedIndexChanged(null, null);
        ddlUsuarios.SelectedIndex = 0;
        ddlUsuarios_SelectedIndexChanged(null, null);
        ddlProcesos.SelectedIndex = 0;
        ddlProcesos_SelectedIndexChanged(null, null);
        txtNombreEquipo.Text = "";
        txtDireccionIP.Text = "";
        txtMac.Text = "";
        TxtFechaInicial.Text = "";
        txtFechaCaduca.Text = "";

        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaCaduca.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
    }

    protected void ddlSucursal_SelectedIndexChanged(object sender, EventArgs e)
    {
        string mensajeError, etiqueta;

        txtCodigoSucursal.Text = ddlSucursal.SelectedValue;

        usuarios(txtCodigoSucursal.Text, out mensajeError, out etiqueta);
        if (mensajeError.Length != 0)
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
    }

    protected void ddlUsuarios_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoUsuario.Text = ddlUsuarios.SelectedValue;
    }

    protected void ddlProcesos_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoProceso.Text = ddlProcesos.SelectedValue;
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        nuevo();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string outCodigoConfPermiso, mensajeError, etiqueta;

        try
        {
            if (txtNombreEquipo.Text.Length == 0 || ddlSucursal.SelectedValue.Length == 0 || txtDireccionIP.Text.Length == 0 ||
                ddlUsuarios.SelectedValue.Length == 0 || txtMac.Text.Length == 0 || ddlProcesos.SelectedValue.Length == 0 ||
                TxtFechaInicial.Text.Length == 0 || txtFechaCaduca.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que completar la información.");
                return;
            }

            (new clsValidacion()).ValidaFecha("2", TxtFechaInicial.Text, txtFechaCaduca.Text, out mensajeError);
            if (mensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "VALIDA FECHAS", mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "VALIDA FECHAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            if ((new clsSeguridad((objGeneral)Session["servidor"])).guardarDatosEquipo("GRABAR", ((objUsario)Session["usuarios"]).SCodigoEmp, txtNombreEquipo.Text, "1",
                                                                    ddlSucursal.SelectedValue, "", txtDireccionIP.Text, "",
                                                                    ddlUsuarios.SelectedValue, txtMac.Text, ddlProcesos.SelectedValue, TxtFechaInicial.Text,
                                                                    txtFechaCaduca.Text, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                    ((objUsario)Session["usuarios"]).SNombreMaquina, ddlEstado.SelectedValue, lblCodigoMatriculacion.Text.Length == 0 ? "-1" : lblCodigoMatriculacion.Text,
                                                                    out outCodigoConfPermiso, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    lblCodigoMatriculacion.Text = outCodigoConfPermiso;
                    OKMessageBox1.ShowMessage("La información se guardo exitosamente.");

                    listaMaquinasRegistradas(out mensajeError, out etiqueta);
                    if (mensajeError.Length != 0)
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
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: GUARDAR", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: GUARDAR");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: GUARDAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: GUARDAR");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: GUARDAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: GUARDAR");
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
        string outCodigoConfPermiso, mensajeError, etiqueta;

        try
        {
            if (lblCodigoMatriculacion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar un registro.");
                return;
            }

            if ((new clsSeguridad((objGeneral)Session["servidor"])).guardarDatosEquipo("ELIMINAR", ((objUsario)Session["usuarios"]).SCodigoEmp, txtNombreEquipo.Text, "1",
                                                                    ddlSucursal.SelectedValue, "", txtDireccionIP.Text, "",
                                                                    ddlUsuarios.SelectedValue, txtMac.Text, ddlProcesos.SelectedValue, TxtFechaInicial.Text,
                                                                    txtFechaCaduca.Text, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                    ((objUsario)Session["usuarios"]).SNombreMaquina, "E", lblCodigoMatriculacion.Text.Length == 0 ? "-1" : lblCodigoMatriculacion.Text,
                                                                    out outCodigoConfPermiso, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La información se elimino exitosamente.");
                    nuevo();
                    listaMaquinasRegistradas(out mensajeError, out etiqueta);
                    if (mensajeError.Length != 0)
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
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: ELIMINAR", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: ELIMINAR");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: ELIMINAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: GUARDAR");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: ELIMINAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: ELIMINAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdEquipos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdEquipos.Rows.Count; i++)
                    grdEquipos.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());
                grdEquipos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodigoMatriculacion.Text = ((Label)grdEquipos.Rows[rowNum].FindControl("lblCodigoConfPermisoGRDEQUI")).Text;
                ddlSucursal.SelectedValue = ((Label)grdEquipos.Rows[rowNum].FindControl("lblCodigoSucursalGRDEQUI")).Text;
                ddlSucursal_SelectedIndexChanged(null, null);
                ddlUsuarios.SelectedValue = ((Label)grdEquipos.Rows[rowNum].FindControl("lblCodigoUsuMaquinaGRDEQUI")).Text;
                ddlUsuarios_SelectedIndexChanged(null, null);
                ddlProcesos.SelectedValue = ((Label)grdEquipos.Rows[rowNum].FindControl("lblCodigoDepGRDEQUI")).Text;
                ddlProcesos_SelectedIndexChanged(null, null);
                txtNombreEquipo.Text = ((Label)grdEquipos.Rows[rowNum].FindControl("lblNombreEquipoGRDEQUI")).Text;
                txtDireccionIP.Text = ((Label)grdEquipos.Rows[rowNum].FindControl("lblDirecionIPGRDEQUI")).Text;
                txtMac.Text = ((Label)grdEquipos.Rows[rowNum].FindControl("lblMacGRDEQUI")).Text;
                TxtFechaInicial.Text = ((Label)grdEquipos.Rows[rowNum].FindControl("lblFechaInicioGRDEQUI")).Text;
                txtFechaCaduca.Text = ((Label)grdEquipos.Rows[rowNum].FindControl("lblFechaCaducaGRDEQUI")).Text;
                ddlEstado.SelectedValue = ((Label)grdEquipos.Rows[rowNum].FindControl("lblEstadoGRDEQUI")).Text;
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: SELECCIONAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: SELECCIONAR");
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