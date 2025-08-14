using CapaDatosObjetos;
using CapaDeDatosColegios;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Educativo_AsignacionRubCursos : System.Web.UI.Page
{
    string sError, sPVError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "MANT_RUBROS_CURSOS";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        if (!IsPostBack)
        {
            CargarInstitucionEducativa();
            CargarPeriodoLectivo();

            ListaRubrosCursos(rblTipoBusqueda.SelectedValue, "");
        }
    }

    void CargarInstitucionEducativa()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            DataSet ds = (new clsColegios(objGen)).ListarInstitucion(((objUsario)Session["usuarios"]).SCodigoUser, out sError);
            ddlInstitucion.DataTextField = "NOMBRE";
            ddlInstitucion.DataValueField = "CODIGO_UNID_EDUCA";
            ddlInstitucion.DataSource = ds.Tables[0];
            ddlInstitucion.DataBind();
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR INSTITUCION EDUCATIVA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR PERIODO LECTIVO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    public void ListaRubrosCursos(string sFiltro, string sDatos)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            DataSet ds = (new clsColegios(objGen)).ListaRubrosCursos(sFiltro, sDatos, ddlInstitucion.SelectedValue, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdRubAsigCursos.DataSource = ds.Tables[0];
                    grdRubAsigCursos.DataBind();
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTA RUBROS CURSOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTA RUBROS CURSOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA RUBROS CURSOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA RUBROS CURSOS");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA RUBROS CURSOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA RUBROS CURSOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GuardarRubrosCursos()
    {
        try
        {
            if ((new clsColegios((objGeneral)Session["servidor"])).Mant_Rubros_Cursos(lblAccion.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ddlInstitucion.SelectedValue, ddlPeriodo.SelectedValue,
                                                                                        txtCodCurso.Text, txtCodRubro.Text, txtValor.Text, txtOrden.Text,
                                                                                        ddlMes.SelectedValue, ddlMes.SelectedItem.ToString(),
                                                                                        out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    if (lblAccion.Text == "GRABAR")
                    {
                        ListaRubrosCursos(rblTipoBusqueda.SelectedValue, "");
                        OKMessageBox1.ShowMessage("Los Datos se Guardaron Exitosamente...");
                        nuevo();
                    }
                    else
                    {
                        ListaRubrosCursos(rblTipoBusqueda.SelectedValue, "");
                        OKMessageBox1.ShowMessage("Los Datos de Eliminaron Exitosamente...");
                        nuevo();
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : GUARDAR ELIMINAR RUBROS CURSOS");
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR ELIMINAR RUBROS CURSOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR ELIMINAR RUBROS CURSOS");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR ELIMINAR RUBROS CURSOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR ELIMINAR RUBROS CURSOS");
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
        txtCodCurso.Text = null;
        txtCodRubro.Text = null;
        txtValor.Text = null;
        txtOrden.Text = null;
        ddlMes.SelectedIndex = 0;
    }

    void omb_SI1ButtonPressed(object sender, EventArgs e)
    {
        lblAccion.Text = null;
        lblAccion.Text = "ELIMINAR";

        GuardarRubrosCursos();
    }
    void omb_NO1ButtonPressed(object sender, EventArgs e)
    {
        Response.Redirect("AsignacionRubCursos.aspx", false);
    }

    protected void lnkAlumno_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoCursosPopUp.aspx?CodigoInstitucion=" + ddlInstitucion.SelectedValue);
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

    protected void ibNuevo_Click1(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("~/Educativo/AsignacionRubCursos.aspx");
    }

    protected void ibGuardar_Click(object sender, ImageClickEventArgs e)
    {
        if (ddlInstitucion.SelectedValue.Length == 0 || ddlPeriodo.SelectedValue.Length == 0 ||
            txtCodCurso.Text.Length == 0 || txtCodRubro.Text.Length == 0 || txtValor.Text.Length == 0 ||
            txtOrden.Text.Length == 0 || ddlMes.SelectedValue.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que Completar la información antes de guardar...");
            return;
        }
        lblAccion.Text = null;
        lblAccion.Text = "GRABAR";
        GuardarRubrosCursos();
    }

    protected void ibEliminar_Click(object sender, ImageClickEventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Desea eliminar esta informacion?");
    }

    protected void grdRubAsigCursos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.Equals("seleccionar"))
            {
                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdRubAsigCursos.Rows[index];
                ////////////////////////////////////////////
                for (int i = 0; i < grdRubAsigCursos.Rows.Count; i++)
                {
                    grdRubAsigCursos.Rows[i].BackColor = System.Drawing.Color.White;
                }
                grdRubAsigCursos.Rows[index].BackColor = System.Drawing.Color.Aqua;
                ////////////////////////////////////////////                

                ddlInstitucion.SelectedValue = ((Label)grdRubAsigCursos.Rows[index].FindControl("lblCodInsGRDRUBASIGCUR")).Text;
                ddlPeriodo.SelectedValue = ((Label)grdRubAsigCursos.Rows[index].FindControl("lblPerCodigoGRDRUBASIGCUR")).Text;
                txtCodCurso.Text = ((Label)grdRubAsigCursos.Rows[index].FindControl("lblCursoGRDRUBASIGCUR")).Text;
                txtCodRubro.Text = ((Label)grdRubAsigCursos.Rows[index].FindControl("lblCodRubroGRDRUBASIGCUR")).Text;
                txtValor.Text = ((Label)grdRubAsigCursos.Rows[index].FindControl("lblValorGRDRUBASIGCUR")).Text;
                txtOrden.Text = ((Label)grdRubAsigCursos.Rows[index].FindControl("lblOrdenGRDRUBASIGCUR")).Text;
                ddlMes.SelectedValue = ((Label)grdRubAsigCursos.Rows[index].FindControl("lblCodigoMesGRDRUBASIGCUR")).Text;

                ibGuardar.Enabled = true;
                ibEliminar.Enabled = true;
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Atencion!");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ASIGNA CURSO RUBROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ASIGNA CURSO RUBROS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void imgBtnBuscar_Click(object sender, ImageClickEventArgs e)
    {
        ListaRubrosCursos(rblTipoBusqueda.SelectedValue, txtdato.Text);
    }
}