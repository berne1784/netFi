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
    const string CODIGO_OPCION = "MANT_RUBROS";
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
            CargarRubros("N", "");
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
                    OKMessageBox1.ShowMessage("No existe registro de Periodos Lectivos...");
                }
            }
            else
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR DE PERIODOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA DE PERIODOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR DE PERIODOS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA DE PERIODOS");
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
                    OKMessageBox1.ShowMessage("No Existe Registro de Instituciones Educativas...");
                }
            }
            else
            {
          
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR UNIDADES EDUCATIVAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR UNIDADES EDUCATIVAS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR UNIDADES EDUCATIVAS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR UNIDADES EDUCATIVAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }
    
    void CargarRubros(string filtro, string datos)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            DataSet ds = (new clsColegios(objGen)).ListarRubros(filtro, datos,ddlInstitucion.SelectedValue,ddlPeriodo.SelectedValue, out sError, out sPVError);

            if(sError.Trim().Length == 0)
            {
                if(sPVError.Trim().Length == 0)
                {
                    grdRubros.DataSource = ds.Tables[0];
                    grdRubros.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR RUBROS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR RUBROS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR RUBROS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR RUBROS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR RUBROS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR RUBROS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    void GrabarEliminarRubros(string accion)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            bool r = (new clsColegios(objGen)).mant_rubros(accion, ((objUsario)Session["usuarios"]).SCodigoUser, ddlInstitucion.SelectedValue, ddlPeriodo.SelectedValue, txtCodRubro.Text, txtDescripcion.Text,
                chkGenIva.Checked ? "S" : "N",chkConsideraBeca.Checked ? "S" : "N", out sPVError, out sError);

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
            
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR ELMINAR RUBROS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR ELMINAR RUBROS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR ELMINAR RUBROS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR ELMINAR RUBROS");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR ELMINAR RUBROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR ELMINAR RUBROS");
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
        GrabarEliminarRubros("GRABAR");
        CargarRubros("N", "");
    }
    void omb_NO1ButtonPressed(object sender, EventArgs e)
    {
        Response.Redirect("rubros.aspx", false);
    }

    protected void ibEliminar_Click(object sender, ImageClickEventArgs e)
    {
        SINOMessageBox2.ShowMessage("Desea eliminar esta informacion?");
    }
    void omb_SI2ButtonPressed(object sender, EventArgs e)
    {
        GrabarEliminarRubros("ELIMINAR");
        CargarRubros("N", "");
    }
    void omb_NO2ButtonPressed(object sender, EventArgs e)
    {
        Response.Redirect("rubros.aspx", false);
    }

    protected void ibNuevo_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("rubros.aspx", false);
    }

    protected void ibBuscar_Click(object sender, ImageClickEventArgs e)
    {
        if (rdCodRubro.Checked)
        {
            CargarRubros("C", txtDatos.Text);
        }

        if (rdCodInstitucion.Checked)
        {
            CargarRubros("I", txtDatos.Text);
        }

        if (rdDescripcion.Checked)
        {
            CargarRubros("N", txtDatos.Text);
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
                GridViewRow row = grdRubros.Rows[index];
                ////////////////////////////////////////////
                for (int i = 0; i < grdRubros.Rows.Count; i++) { grdRubros.Rows[i].BackColor = System.Drawing.Color.White; }
                grdRubros.Rows[index].BackColor = System.Drawing.Color.Aqua;
                ////////////////////////////////////////////

                txtCodRubro.Enabled = false;

                txtCodRubro.Text = ((Label)grdRubros.Rows[index].FindControl("lblCodR")).Text;
                ddlInstitucion.SelectedValue = ((Label)grdRubros.Rows[index].FindControl("lblUE")).Text;
                ddlPeriodo.SelectedValue = ((Label)grdRubros.Rows[index].FindControl("lblPeriodoR")).Text;                
                txtDescripcion.Text = ((Label)grdRubros.Rows[index].FindControl("lblDescripcion")).Text;
                if (((Label)grdRubros.Rows[index].FindControl("lblIVA")).Text.Equals("S"))
                {
                    chkGenIva.Checked = true;
                }
                else
                {
                    chkGenIva.Checked = false;
                }

                if (((Label)grdRubros.Rows[index].FindControl("lblBecaGRDRUBROS")).Text.Equals("S"))
                    chkConsideraBeca.Checked = true;
                else
                    chkConsideraBeca.Checked = false;

                ibGuardar.Enabled = true;
                ibEliminar.Enabled = true;
            }
        }
        catch(Exception ex)
        {
            OKMessageBox1.ShowMessage(""+ex, "Atencion!");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CURSOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CURSOS");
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