using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosGeneradorReportes;
using CapaDatosObjetos;
using CapaDeValidacion;

public partial class PermisosUsuarios : System.Web.UI.Page
{
    string sError, sMensaje, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "PermisosUsuarios";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CargarUsuarios();
            CargarGrupos();
        }
    }

    void CargarUsuarios()
    {
        try
        {
            DataSet dt = (new clsUsuariosPermisos((objGeneral)Session["servidor"])).CargarDatosUsuarios(out sError);
            if(sError.Length == 0)
            {
                grdUsuarios.DataSource = dt.Tables[0];
                grdUsuarios.DataBind();
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS USUARIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  CARGAR DATOS USUARIOS");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS USUARIOS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CARGAR DATOS USUARIOS");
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
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  CARGAR DATOS REPORTES");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS REPORTES", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CARGAR DATOS REPORTES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    void CargarReporteUsuarios()
    {
        try
        {
            DataSet dt = (new clsUsuariosPermisos((objGeneral)Session["servidor"])).CargarDatosReportesUsuarios(lblCodUsuario.Text, out sError);
            if (sError.Length == 0)                                  
            {
                grdUsuarioPermiso.DataSource = dt.Tables[0];
                grdUsuarioPermiso.DataBind();
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABAR DATOS REPORTES USUARIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  GRABAR DATOS REPORTES USUARIOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRABAR DATOS REPORTES USUARIOS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  GRABAR DATOS REPORTES USUARIOS");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABAR DATOS REPORTES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  GRABAR DATOS REPORTES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRABAR DATOS REPORTES", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  GRABAR DATOS REPORTES");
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
                if ((new clsUsuariosPermisos((objGeneral)Session["servidor"])).GrabarDatosPermisos(lblCodGrupo.Text, lblCodUsuario.Text, Convert.ToDecimal(lblOrden.Text), "GRABAR", out sMensaje, out sError))
                {
                    CargarReporteUsuarios();

                    OKMessageBox1.ShowMessage(sMensaje);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABAR DATOS PERMISOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  GRABAR DATOS PERMISOS");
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
                OKMessageBox1.ShowMessage("Seleccione un Usuario un Grupo y un Reporte");
            }
        }
        catch
        {
            OKMessageBox1.ShowMessage("Seleccione un Usuario un Grupo y un Reporte");
        }
    }

    void Eliminar()
    {
        try
        {
            if (lblCodUsuEli.Text != null && lblCodGruEli.Text != null && lblOrdenEli.Text != null)
            {
                if ((new clsUsuariosPermisos((objGeneral)Session["servidor"])).GrabarDatosPermisos(lblCodGruEli.Text, lblCodUsuEli.Text, Convert.ToDecimal(lblOrdenEli.Text), "ELIMINAR", out sMensaje, out sError))
                {
                    CargarReporteUsuarios();
                    lblCodUsuEli.Text = null;
                    lblCodGruEli.Text = null;
                    lblOrdenEli.Text = null;
                    OKMessageBox1.ShowMessage(sMensaje);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABAR DATOS PERMISOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  GRABAR DATOS PERMISOS");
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

    
    protected void grdUsuarios_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblCodUsuario.Text = grdUsuarios.SelectedRow.Cells[0].Text;       
        CargarReporteUsuarios();
        
    }
    protected void grdGrupos_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblCodGrupo.Text = grdGrupos.SelectedRow.Cells[0].Text;       
        CargarDatosReporte();
    }
    protected void btnAgreReporte_Click(object sender, EventArgs e)
    {
        Guardar();       
    }
    protected void btnElimiReporte_Click(object sender, EventArgs e)
    {
        Eliminar();
    }
    protected void grdReportes_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblOrden.Text = grdReportes.SelectedRow.Cells[0].Text;      
    }
    protected void grdUsuarioPermiso_SelectedIndexChanged(object sender, EventArgs e)
    {
            lblCodUsuEli.Text = grdUsuarioPermiso.SelectedRow.Cells[0].Text;
            lblCodGruEli.Text = grdUsuarioPermiso.SelectedRow.Cells[1].Text;
            lblOrdenEli.Text = grdUsuarioPermiso.SelectedRow.Cells[3].Text;            
    }
}