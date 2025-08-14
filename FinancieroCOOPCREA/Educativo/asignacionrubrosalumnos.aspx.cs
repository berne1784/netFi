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
    const string CODIGO_OPCION = "ASIG_RUBROS_ALUM";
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
            CargarInstitucionEducativa();            
            CargarPeriodoLectivo();

            ListaRubrosAlumnos(rblTipoBusqueda.SelectedValue, "");
        }
    }

    void CargarInstitucionEducativa()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            DataSet ds = (new clsColegios(objGen)).ListarInstitucion(((objUsario)Session["usuarios"]).SCodigoUser,out sError);
            ddlInstitucion.DataTextField = "NOMBRE";
            ddlInstitucion.DataValueField = "CODIGO_UNID_EDUCA";
            ddlInstitucion.DataSource = ds.Tables[0];
            ddlInstitucion.DataBind();
            ddlInstitucion_SelectedIndexChanged(null, null);
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR INSTITUCION EDUCATIVA", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR INSTITUCION EDUCATIVA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarPeriodoLectivo()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            DataSet ds = (new clsColegios(objGen)).CargarPeriodoLectivo(out sError);

            ddlPeriodo.DataTextField = "PER_DESCRIPCION";
            ddlPeriodo.DataValueField = "PER_CODIGO";
            ddlPeriodo.DataSource = ds.Tables[0];
            ddlPeriodo.DataBind();
            ddlPeriodo_SelectedIndexChanged(null, null);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR PERIOXDO LECTIVO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR PERIODO LECTIVO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GuardarRubros()
    {
        try
        {
            if ((new clsColegios((objGeneral)Session["servidor"])).mant_rubros_alumnos(lblAccion.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ddlInstitucion.SelectedValue,ddlPeriodo.SelectedValue,
                                                                                        txtCodAlumno.Text,txtCodRubro.Text,txtValor.Text,txtOrden.Text,
                                                                                        ddlMes.SelectedValue,ddlMes.SelectedItem.ToString(), 
                                                                                        out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    if (lblAccion.Text == "GRABAR")
                    {
                        ListaRubrosAlumnos(rblTipoBusqueda.SelectedValue, "");
                        OKMessageBox1.ShowMessage("Los Datos se Guardaron Exitosamente...");
                        nuevo();
                    }
                    else
                    {
                        ListaRubrosAlumnos(rblTipoBusqueda.SelectedValue, "");
                        OKMessageBox1.ShowMessage("Los Datos de Eliminaron Exitosamente...");
                        nuevo();
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR ELIMINAR RUBROS ALUMNOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR ELIMINAR RUBROS ALUMNOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR ELIMINAR RUBROS ALUMNOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR ELIMINAR RUBROS ALUMNOS");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR ELIMINAR RUBROS ALUMNOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR ELIMINAR RUBROS ALUMNOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void ListaRubrosAlumnos(string sFiltro, string sDatos)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            DataSet ds = (new clsColegios(objGen)).ListaRubrosAlumnos(sFiltro, sDatos, ddlInstitucion.SelectedValue,out sPVError,out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdRubrosAlumnos.DataSource = ds.Tables[0];
                    grdRubrosAlumnos.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTA RUBROS ALUMNOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTA RUBROS ALUMNOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA RUBROS ALUMNOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA RUBROS ALUMNOS");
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
       
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA RUBROS ALUMNOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA RUBROS ALUMNOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void nuevo()
    {
        ddlInstitucion.SelectedIndex = 0;
        ddlPeriodo.SelectedIndex = 0;
        txtCodAlumno.Text = null;
        txtCodRubro.Text = null;
        txtValor.Text = null;
        txtOrden.Text = null;
        ddlMes.SelectedIndex = 0;
    }
    //

    protected void ddlInstitucion_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void ibGuardar_Click(object sender, ImageClickEventArgs e)
    {
        if (ddlInstitucion.SelectedValue.Length == 0 || ddlPeriodo.SelectedValue.Length == 0 ||
            txtCodAlumno.Text.Length == 0 || txtCodRubro.Text.Length == 0 || txtValor.Text.Length == 0 ||
            txtOrden.Text.Length == 0 || ddlMes.SelectedValue.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que Completar la información antes de guardar...");
            return;
        }
        lblAccion.Text = null;
        lblAccion.Text = "GRABAR";
        GuardarRubros();
    }

    void omb_SI1ButtonPressed(object sender, EventArgs e)
    {
             
    }
    void omb_NO1ButtonPressed(object sender, EventArgs e)
    {
        Response.Redirect("asignacionrubrosalumnos.aspx", false);
    }

    protected void ibEliminar_Click(object sender, ImageClickEventArgs e)
    {
        SINOMessageBox2.ShowMessage("Desea eliminar esta informacion?");
    }
    void omb_SI2ButtonPressed(object sender, EventArgs e)
    {
        lblAccion.Text = null;
        lblAccion.Text = "ELIMINAR";

        GuardarRubros();
    }
    void omb_NO2ButtonPressed(object sender, EventArgs e)
    {
        Response.Redirect("asignacionrubrosalumnos.aspx", false);
    }

    protected void ddlPeriodo_SelectedIndexChanged(object sender, EventArgs e)
    {

    }


    protected void grdRubrosAlumnos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.Equals("seleccionar"))
            {
                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdRubrosAlumnos.Rows[index];
                ////////////////////////////////////////////
                for (int i = 0; i < grdRubrosAlumnos.Rows.Count; i++) { grdRubrosAlumnos.Rows[i].BackColor = System.Drawing.Color.White; }
                grdRubrosAlumnos.Rows[index].BackColor = System.Drawing.Color.Aqua;
                ////////////////////////////////////////////                
               
                ddlInstitucion.SelectedValue = ((Label)grdRubrosAlumnos.Rows[index].FindControl("lblInstitucion")).Text;
                ddlPeriodo.SelectedValue = ((Label)grdRubrosAlumnos.Rows[index].FindControl("lblPeriodo")).Text;
                txtCodAlumno.Text = ((Label)grdRubrosAlumnos.Rows[index].FindControl("lblAlumno")).Text;
                txtCodRubro.Text = ((Label)grdRubrosAlumnos.Rows[index].FindControl("lblRubro")).Text;
                txtValor.Text = ((Label)grdRubrosAlumnos.Rows[index].FindControl("lblValor")).Text;
                txtOrden.Text = ((Label)grdRubrosAlumnos.Rows[index].FindControl("lblOrden")).Text;
                ddlMes.SelectedValue = ((Label)grdRubrosAlumnos.Rows[index].FindControl("lblNumMes")).Text;

                ibGuardar.Enabled = true;
                ibEliminar.Enabled = true;
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RUBROS ALUMNOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RUBROS ALUMNOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ibNuevo_Click1(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("asignacionrubrosalumnos.aspx", false);
    }

    protected void lnkAlumno_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoAlumnoPopUp.aspx?CodigoInstitucion=" + ddlInstitucion.SelectedValue);
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();               
    }

    protected void lnkRubro_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoRubrosPopUp.aspx?institucion=" + ddlInstitucion.SelectedValue + "&sPeriodo=" + ddlPeriodo.SelectedValue);
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi1()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

    protected void ddlInstitucion_SelectedIndexChanged1(object sender, EventArgs e)
    {
               
    }

    protected void imgBtnBuscar_Click(object sender, ImageClickEventArgs e)
    {
        ListaRubrosAlumnos(rblTipoBusqueda.SelectedValue, txtdato.Text);
    }
}