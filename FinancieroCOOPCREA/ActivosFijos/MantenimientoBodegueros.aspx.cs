using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosActivosFijos;
using CapaDeDatosSeguridades;
using CapaDeValidacion;

public partial class ActivosFijos_MantenimientoCargos : System.Web.UI.Page
{
    string sError, sPVError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ACTFIJO_MAN_BODEGUEROS";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        if (!IsPostBack)
        {
            txtNomUsu.Enabled = false;
            txtCodSuc.Enabled = false;
            txtFechaIni.Focus();
            ListBodeguero();
            ListarUsuarios();
        }
    }

    void ListBodeguero()
    {
        try
        {
            DataSet dt = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaBodeguero(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                grdBodegueros.DataSource = dt.Tables[0];
                grdBodegueros.DataBind();
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR BODEGUEROS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: LISTAR BODEGUEROS");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR BODEGUEROS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR BODEGUEROS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }


        }
    }

    void ListarUsuarios()
    {
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).CargarListadoUsuarios(((objUsario)Session["usuarios"]).SCodigoEmp, out sError, out sPVError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdUsuarios.DataSource = dt.Tables[0];
                    grdUsuarios.DataBind();
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR USUARIOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR USUARIOS");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR USUARIOS...", "" + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR USUARIOS...");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR USUARIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR USUARIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GrabarEliminar()
    {
        try
        {
            //string Codigo;
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            if ((new clsActivosFijos((objGeneral)Session["servidor"])).MantBodegueros(lblCodEmp.Text, ((objUsario)Session["usuarios"]).SCodigoUser, 
                                                                       lblCodUsu.Text, txtFechaIni.Text, txtFechaFin.Text, objUse.SCodSuc, lblSolicitud.Text, 
                                                                       ddlBodegueroPrincipal.SelectedValue, ddlTipoBodeguero.SelectedValue, 
                                                                       out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    if (lblSolicitud.Text == "GRABAR")
                    {
                        OKMessageBox1.ShowMessage("Los Datos se Guardaron Exitosamente...");
                        //lblCodUsu.Text = Codigo;
                        ListBodeguero();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("La Eliminación del Registro se Realizo Exitosamente...");
                        lblCodUsu.Text = null;
                        lblCodEmp.Text = null;
                        txtNomUsu.Text = null;
                        txtFechaIni.Text = null;
                        txtFechaFin.Text = null;
                        lblSolicitud.Text = null;
                        txtFechaIni.Focus();
                        ListBodeguero();
                    }
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE BD : GUARDAR BODEGUERO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE BD : GUARDAR BODEGUERO");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR BODEGUERO", "" + sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR BODEGUERO");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR BODEGUERO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR BODEGUERO");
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
        lblSolicitud.Text = null;
        if (lblCodUsu.Text.Length != 0)
        {
            lblSolicitud.Text = "ELIMINAR";
            GrabarEliminar();
        }
        else
        {
            OKMessageBox1.ShowMessage("No se Encuentra el Codigo del Bodeguero para la Eliminación...");
        }
    }

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        btnNuevo_Click(null, null);
    }

    protected void grdUsuarios_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if(e.CommandName == "seleccionar2")
        {
            try
            {
                ///////////////////////////////////////////////////////////////
                for (int i = 0; i < grdUsuarios.Rows.Count; i++)
                    grdUsuarios.Rows[i].BackColor = System.Drawing.Color.White;
                ///////////////////////////////////////////////////////////////
                int rowNum = int.Parse(e.CommandArgument.ToString());
                grdUsuarios.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
                /////////////////////////////////////////////////////////////////

                lblCodUsu.Text = ((Label)grdUsuarios.Rows[rowNum].FindControl("lblCodUsuario")).Text;
                txtNomUsu.Text = ((Label)grdUsuarios.Rows[rowNum].FindControl("lblNombreUsu")).Text;
                txtCodSuc.Text = ((Label)grdUsuarios.Rows[rowNum].FindControl("lblSuc")).Text;
                lblCodEmp.Text = ((Label)grdUsuarios.Rows[rowNum].FindControl("lblEmp")).Text;
            }
            catch(Exception ex)
            {
                

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception  : Seleccionar USUARIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception  : Seleccionar USUARIO");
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

    protected void grdBodegueros_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdBodegueros.Rows.Count; i++)
                    grdBodegueros.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdBodegueros.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodUsu.Text = ((Label)grdBodegueros.Rows[rowNum].FindControl("lblUsuCodGRD")).Text;
                lblCodEmp.Text = ((Label)grdBodegueros.Rows[rowNum].FindControl("lblCodEmpGRD")).Text;
                txtNomUsu.Text = ((Label)grdBodegueros.Rows[rowNum].FindControl("lblUsuNomGRD")).Text;
                txtFechaIni.Text = Convert.ToDateTime(((Label)grdBodegueros.Rows[rowNum].FindControl("lblFechaIniGRD")).Text).ToString("dd/MM/yyyy");
                txtFechaFin.Text = Convert.ToDateTime(((Label)grdBodegueros.Rows[rowNum].FindControl("lblFechaFinGRD")).Text).ToString("dd/MM/yyyy");
                txtCodSuc.Text = ((Label)grdBodegueros.Rows[rowNum].FindControl("lblCodSucGRD")).Text;
                ddlBodegueroPrincipal.SelectedValue = ((Label)grdBodegueros.Rows[rowNum].FindControl("lblBodegueroPrincipalGRD")).Text;
                ddlTipoBodeguero.SelectedValue = ((Label)grdBodegueros.Rows[rowNum].FindControl("lblBodegueroTipoGRD")).Text;
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR BODEGUERO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR BODEGUERO");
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
                    for (int i = 0; i < grdBodegueros.Rows.Count; i++)
                        grdBodegueros.Rows[i].BackColor = System.Drawing.Color.White;

                    int rowNum = int.Parse(e.CommandArgument.ToString());

                    grdBodegueros.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                    lblCodUsu.Text = ((Label)grdBodegueros.Rows[rowNum].FindControl("lblUsuCodGRD")).Text;
                    lblCodEmp.Text = ((Label)grdBodegueros.Rows[rowNum].FindControl("lblCodEmpGRD")).Text;
                    txtNomUsu.Text = ((Label)grdBodegueros.Rows[rowNum].FindControl("lblUsuNomGRD")).Text;
                    txtFechaIni.Text = Convert.ToDateTime(((Label)grdBodegueros.Rows[rowNum].FindControl("lblFechaIniGRD")).Text).ToString("dd/MM/yyyy");
                    txtFechaFin.Text = Convert.ToDateTime(((Label)grdBodegueros.Rows[rowNum].FindControl("lblFechaFinGRD")).Text).ToString("dd/MM/yyyy");
                    txtCodSuc.Text = ((Label)grdBodegueros.Rows[rowNum].FindControl("lblCodSucGRD")).Text;

                    SINOMessageBox1.ShowMessage("¿Esta seguro de **ELIMINAR** el BODEGUERO? <br> <br>" +
                            "<table border=" + "1px" + ">" +
                            "<tr>" +
                                "<th>" +
                                    "Usuario" +
                                "</th>" +
                                "<th>" +
                                    "Fecha Inicial" +
                                "</th>" +
                                "<th>" +
                                    "Fecha Final" +
                                "</th>" +
                            "</tr>" +

                            "<tr>" +
                                "<td>" +
                                    lblCodUsu.Text +
                                "</td>" +
                                "<td>" +
                                    txtFechaIni.Text +
                                "</td>" +
                                "<td>" +
                                    txtFechaFin.Text +
                                "</td>" +
                            "</tr>" +
                            "</table>");
                }
                catch (Exception ex)
                {
                   
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception  : ELIMINAR BODEGUERO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception  : ELIMINAR BODEGUERO");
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

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/ActivosFijos/MantenimientoBodegueros.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        lblSolicitud.Text = null;
        if (txtFechaIni.Text.Length != 0 && txtFechaFin.Text.Length != 0)
        {
            if (ddlBodegueroPrincipal.SelectedValue == "0")
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar si es el bodeguero principal...");
                return;
            }

            lblSolicitud.Text = "GRABAR";
            GrabarEliminar();
        }
        else
        {
            OKMessageBox1.ShowMessage("Los campos de las Fechas son Obligatorios!");
        }
    }
}