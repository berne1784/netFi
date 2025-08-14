using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosColegios;
using CapaDeValidacion;

public partial class Educativo_cursos : System.Web.UI.Page
{
    string sError, sPVError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "MANT_CURSOS";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            CargarPeriodoLectivo();
            CargarInstitucionEducativa();
            CargarCursos("N", "");
            
        }
    }

    void CargarPeriodoLectivo()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            DataSet ds = (new clsColegios(objGen)).CargarPeriodoLectivo(out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    ddlPeriodo.DataTextField = "PER_DESCRIPCION";
                    ddlPeriodo.DataValueField = "PER_CODIGO";
                    ddlPeriodo.DataSource = ds.Tables[0];
                    ddlPeriodo.DataBind();
                    ddlPeriodo_SelectedIndexChanged(null, null);
                }
                else
                {
                    OKMessageBox1.ShowMessage("No existen registros de periodos...");
                }
            }
            else
            {
          
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR PERIODOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR PERIODOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR PERIODOS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR PERIODOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    void CargarInstitucionEducativa()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            DataSet ds = (new clsColegios(objGen)).ListarInstitucion(((objUsario)Session["usuarios"]).SCodigoUser,out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    ddlInstitucion.DataTextField = "NOMBRE";
                    ddlInstitucion.DataValueField = "CODIGO_UNID_EDUCA";
                    ddlInstitucion.DataSource = ds.Tables[0];
                    ddlInstitucion.DataBind();
                    ddlInstitucion_SelectedIndexChanged(null, null);
                }
                else
                {
                    OKMessageBox1.ShowMessage("No se encuentra registrado ninguna institución...");
                }
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR INSTITUCIONES EDUCATIVAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR INSTITUCIONES EDUCATIVAS");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR INSTITUCIONES EDUCATIVAS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR INSTITUCIONES EDUCATIVAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    
    void CargarCursos(string filtro, string datos)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            DataSet ds = (new clsColegios(objGen)).ListarCursos(filtro, datos,ddlInstitucion.SelectedValue, out sError, out sPVError);

            if(sError.Trim().Length == 0)
            {
                if(sPVError.Trim().Length == 0)
                {
                    grdCursos.DataSource = ds.Tables[0];
                    grdCursos.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR CURSOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR CURSOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR CURSOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR CURSOS");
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
            
            OKMessageBox1.ShowMessage(ex+"", "Exception : LISTA CURSOS");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR CURSOS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR CURSOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }


        }
    }
    
    void GrabarEliminarCursos(string accion)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            bool r = (new clsColegios(objGen)).mant_cursos(accion, ((objUsario)Session["usuarios"]).SCodigoUser, ddlPeriodo.SelectedValue, txtCodCurso.Text,
                txtDescripcion1.Text, txtDescripcion2.Text, txtTutor.Text, ddlInstitucion.SelectedValue, out sPVError, out sError);

            if(r && sError.Trim().Length == 0)
            {
                if(sPVError.Trim().Length == 0)
                {
                    if (accion.Equals("ELIMINAR"))
                    {
                        OKMessageBox1.ShowMessage("Registro eliminado con exito!");
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Registro guardado con exito!");
                    }

                    ibGuardar.Enabled = false;
                    ibEliminar.Enabled = false;
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR ELIMINAR DATOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR ELIMINAR DATOS");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR ELIMINAR DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR ELIMINAR DATOS");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR ELIMINAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR ELIMINAR DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlInstitucion_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void ibGuardar_Click(object sender, ImageClickEventArgs e)
    {
        SINOMessageBox1.ShowMessage("Desea guardar esta informacion?");
    }
    
    void omb_SI1ButtonPressed(object sender, EventArgs e)
    {
        GrabarEliminarCursos("GRABAR");
        CargarCursos("N", "");
    }
    void omb_NO1ButtonPressed(object sender, EventArgs e)
    {
        Response.Redirect("cursos.aspx", false);
    }

    protected void ibEliminar_Click(object sender, ImageClickEventArgs e)
    {
        SINOMessageBox2.ShowMessage("Desea eliminar esta informacion?");
    }
    void omb_SI2ButtonPressed(object sender, EventArgs e)
    {
        GrabarEliminarCursos("ELIMINAR");
        CargarCursos("N", "");
    }
    void omb_NO2ButtonPressed(object sender, EventArgs e)
    {
        Response.Redirect("cursos.aspx", false);
    }

    protected void ibNuevo_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("cursos.aspx", false);
    }

    protected void ibBuscar_Click(object sender, ImageClickEventArgs e)
    {
        if (rdCodCurso.Checked)
        {
            CargarCursos("C", txtDatos.Text);
        }

        if (rdCodInstitucion.Checked)
        {
            CargarCursos("I", txtDatos.Text);
        }

        if (rdDescripcion.Checked)
        {
            CargarCursos("N", txtDatos.Text);
        }
    }

    protected void ddlPeriodo_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void grdCursos_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.Equals("seleccionar"))
            {
                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdCursos.Rows[index];
                ////////////////////////////////////////////
                for (int i = 0; i < grdCursos.Rows.Count; i++)
                {
                    grdCursos.Rows[i].BackColor = System.Drawing.Color.White;
                }

                txtCodCurso.Enabled = false;

                txtCodCurso.Text = ((Label)grdCursos.Rows[index].FindControl("lblCodC")).Text;
                ddlInstitucion.SelectedValue = ((Label)grdCursos.Rows[index].FindControl("lblUE")).Text;
                ddlPeriodo.SelectedValue = ((Label)grdCursos.Rows[index].FindControl("lblPeriodoC")).Text;
                txtTutor.Text = ((Label)grdCursos.Rows[index].FindControl("lblTutor")).Text;
                txtDescripcion1.Text = ((Label)grdCursos.Rows[index].FindControl("lblDescripcion1")).Text;
                txtDescripcion2.Text = ((Label)grdCursos.Rows[index].FindControl("lblDescripcion2")).Text;                

                ibGuardar.Enabled = true;
                ibEliminar.Enabled = true;

                grdCursos.Rows[index].BackColor = System.Drawing.Color.Yellow;
                ////////////////////////////////////////////
            }
        }
        catch(Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR CURSOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR CURSOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdCursos_RowCreated(object sender, GridViewRowEventArgs e)
    {
        /*System.Drawing.Color C;

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.RowState == DataControlRowState.Alternate)
            {
                C = grdCursos.AlternatingRowStyle.BackColor;

                e.Row.Attributes.Add("onmouseover", "this.style.backgroundColor ='#FFFF00';");
                e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor ='#FFFFFF';");
            }
            else
            {
                C = grdCursos.RowStyle.BackColor;

                e.Row.Attributes.Add("onmouseover", "this.style.backgroundColor ='#FFFF00';");
                e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor ='#FFFFFF';");
            }
        }*/
    }
}