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

public partial class Educativo_AsignarAlumnosCursos : System.Web.UI.Page
{
    string sError, sPVError,sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "MAN_ASIG_ALUMNO_CURSO";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        if (!IsPostBack)
        {
            CargarInstitucionEducativa();
            CargarPeriodoLectivo();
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

    public void ListaAlumnosCursos(string sFiltro, string sDatos)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            DataSet ds = (new clsColegios(objGen)).ListaAlumnosCursos(sFiltro, sDatos, ddlInstitucion.SelectedValue, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdAsigAlumnosCursos.DataSource = ds.Tables[0];
                    grdAsigAlumnosCursos.DataBind();
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR RUBROS CURSOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR RUBROS CURSOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR RUBROS CURSOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR RUBROS CURSOS");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR RUBROS CURSOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR RUBROS CURSOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GuardarAsignaCursos()
    {
        try
        {
            if ((new clsColegios((objGeneral)Session["servidor"])).MantenimientoAlumnosCursos(lblAccion.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ddlInstitucion.SelectedValue,txtCodAlumno.Text,ddlPeriodo.SelectedValue,txtCodCurso.Text,
                                                                                        out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    if (lblAccion.Text == "GRABAR")
                    {
                        ListaAlumnosCursos("CA", txtCodAlumno.Text);
                        OKMessageBox1.ShowMessage("Los Datos se Guardaron Exitosamente...");
                    }
                    else
                    {
                        ListaAlumnosCursos("CA", txtCodAlumno.Text);
                        OKMessageBox1.ShowMessage("Los Datos de Eliminaron Exitosamente...");
                    }
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR ELIMINAR CURSOS ALUMNOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR ELIMINAR CURSOS ALUMNOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR ELIMINAR CURSOS ALUMNOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR ELIMINAR CURSOS ALUMNOS");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR ELIMINAR CURSOS ALUMNOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR ELIMINAR CURSOS ALUMNOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs e)
    {
        lblAccion.Text = null;
        lblAccion.Text = "ELIMINAR";

        GuardarAsignaCursos();
    }

    protected void imgBtnNuevo_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("~/Educativo/AsignarAlumnosCursos.aspx");
    }

    protected void ImageButton2_Click(object sender, ImageClickEventArgs e)
    {
        if (txtCodAlumno.Text.Length == 0 || txtCodCurso.Text.Length == 0 || 
            ddlInstitucion.SelectedValue.Length == 0 || ddlPeriodo.SelectedValue.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que Completar la Informacion...");
            return;
        }

        lblAccion.Text = null;
        lblAccion.Text = "GRABAR";
        GuardarAsignaCursos();
    }

    protected void ImageButton3_Click(object sender, ImageClickEventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta seguro de ELIMINAR la información?");
    }

    protected void lnkAlumno_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoAlumnoPopUp.aspx?CodigoInstitucion=" + ddlInstitucion.SelectedValue);
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

    protected void lnkCursos_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoCursosPopupAsigna.aspx?CodigoInstitucion=" + ddlInstitucion.SelectedValue);
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi1()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

    protected void grdAsigAlumnosCursos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.Equals("seleccionar"))
            {
                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdAsigAlumnosCursos.Rows[index];
                ////////////////////////////////////////////
                for (int i = 0; i < grdAsigAlumnosCursos.Rows.Count; i++)
                {
                    grdAsigAlumnosCursos.Rows[i].BackColor = System.Drawing.Color.White;
                }
                grdAsigAlumnosCursos.Rows[index].BackColor = System.Drawing.Color.Aqua;
                ////////////////////////////////////////////                

                ddlInstitucion.SelectedValue = ((Label)grdAsigAlumnosCursos.Rows[index].FindControl("lblCodInsGRDALUCUR")).Text;
                txtCodAlumno.Text = ((Label)grdAsigAlumnosCursos.Rows[index].FindControl("lblCodAlumnoGRDALUCUR")).Text;
                ddlPeriodo.SelectedValue = ((Label)grdAsigAlumnosCursos.Rows[index].FindControl("lblPerCodigoGRDALUCUR")).Text;
                txtCodCurso.Text = ((Label)grdAsigAlumnosCursos.Rows[index].FindControl("lblCodCursoGRDALUCUR")).Text;
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ASIGNA ALUMNOS CURSOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ASIGNA ALUMNOS CURSOS");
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
        ListaAlumnosCursos(rblTipoBusqueda.SelectedValue, txtdato.Text);
    }
}