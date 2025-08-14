using System;
using System.Data;
using CapaDatosGeneradorReportes;
using CapaDatosObjetos;
using CapaDeValidacion;

public partial class GeneradorReportes_PermisosRolesPopup : System.Web.UI.Page
{
    string sError, sMensaje, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "PermisosRolesPopup";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CargarRoles();
            CargarGrupos();
        }
    }

    void CargarRoles()
    {
        string sql = "SELECT CODIGO_ROL, DESCRIPCION, ABREVIATURA FROM SIFV_ROLES_DE_USUARIO";
        try
        {
            DataSet dt = (new clsGeneral((objGeneral)Session["servidor"])).cargarSQL(sql, out sError);

            if (sError.Length == 0)
            {
                grdRoles.DataSource = dt.Tables[0];
                grdRoles.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR SQL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR SQL");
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
          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR SQL", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR SQL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarGrupos()
    {
        try
        {
            DataSet dt1 = (new clsReportes((objGeneral)Session["servidor"])).CargarDatosReportes("", "", out sError);
            if (sError.Length == 0)
            {
                grdGrupos.DataSource = dt1.Tables[0];
                grdGrupos.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS REPORTES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS REPORTES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS REPORTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS REPORTES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarDatosReporte()
    {
        try
        {
            DataSet dt = (new clsReportes((objGeneral)Session["servidor"])).CargarDatosReportes(lblCodGrupo.Text, "", out sError);
            if (sError.Length == 0)
            {
                grdReportes.DataSource = dt.Tables[1];
                grdReportes.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS REPORTES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS REPORTES");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS REPORTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS REPORTES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    void CargarReporteRoles()
    {
        try
        {
            DataSet dt = (new clsUsuariosPermisos((objGeneral)Session["servidor"])).CargarDatosReportesRoles(lblCodUsuario.Text, out sError);
            if (sError.Length == 0)
            {
                grdRolPermiso.DataSource = dt.Tables[0];
                grdRolPermiso.DataBind();
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR REPORTES ROLES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR REPORTES ROLES");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR REPORTES ROLES", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR REPORTES ROLES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void Guardar()
    {
        try
        {
            if (lblCodGrupo.Text != null && lblCodUsuario.Text != null && lblOrden.Text != null)
            {
                if ((new clsUsuariosPermisos((objGeneral)Session["servidor"])).GrabarDatosReportesRoles(lblCodGrupo.Text, lblCodUsuario.Text, Convert.ToDecimal(lblOrden.Text), out sMensaje, out sError))
                {
                    CargarReporteRoles();

                    OKMessageBox1.ShowMessage(sMensaje);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABAR REPORTES ROLES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR REPORTES ROLES");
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
                OKMessageBox1.ShowMessage("Seleccione un Rol, Grupo y Reporte");
            }
        }
        catch
        {
            OKMessageBox1.ShowMessage("Seleccione un Usuario, Grupo y Reporte");
        }
    }

    void Eliminar()
    {
        try
        {
            if (lblCodUsuEli.Text != null && lblCodGruEli.Text != null && lblOrdenEli.Text != null)
            {
                if ((new clsUsuariosPermisos((objGeneral)Session["servidor"])).EliminarDatosReportesRoles(lblCodGruEli.Text, lblCodUsuEli.Text, Convert.ToDecimal(lblOrdenEli.Text), out sMensaje, out sError))
                {
                    CargarReporteRoles();
                    lblCodUsuEli.Text = null;
                    lblCodGruEli.Text = null;
                    lblOrdenEli.Text = null;
                    OKMessageBox1.ShowMessage(sMensaje);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINAR REPORTES ROLES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINAR REPORTES ROLES");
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
                OKMessageBox1.ShowMessage("No se ha Seleccionado Ningun Registro para la Eliminación...", "ATENCIÓN");
            }
        }
        catch
        {
            OKMessageBox1.ShowMessage("No se ha Seleccionado Ningun Registro para la Eliminación...", "ATENCIÓN");
        }
    }

    protected void btnAgreReporte_Click(object sender, EventArgs e)
    {
        Guardar();
    }
    
    protected void btnElimiReporte_Click(object sender, EventArgs e)
    {
        Eliminar();
    }


    protected void grdRoles_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblCodUsuario.Text = grdRoles.SelectedRow.Cells[0].Text;
        CargarReporteRoles();

    }

    protected void grdGrupos_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblCodGrupo.Text = grdGrupos.SelectedRow.Cells[0].Text;
        lblOrden.Text = string.Empty;
        CargarDatosReporte();
    }

    protected void grdReportes_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblOrden.Text = grdReportes.SelectedRow.Cells[0].Text;
    }

    protected void grdRolPermiso_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblCodUsuEli.Text = grdRolPermiso.SelectedRow.Cells[0].Text;
        lblCodGruEli.Text = grdRolPermiso.SelectedRow.Cells[1].Text;
        lblOrdenEli.Text = grdRolPermiso.SelectedRow.Cells[3].Text;
    }
}