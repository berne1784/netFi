using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosColegios;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Educativo_ConsultaRecaudaciones : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CONSULTA_RUBROS_X_COBRAR";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CargarInstitucionEducativa();
            CargarPeriodoLectivo();
            DatosUnidEduca();
        }
    }

    void CargarInstitucionEducativa()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            DataSet ds = (new clsColegios(objGen)).ListarInstitucion(((objUsario)Session["usuarios"]).SCodigoUser, out sError);
            ddlUnidadEducativa.DataTextField = "NOMBRE";
            ddlUnidadEducativa.DataValueField = "CODIGO_UNID_EDUCA";
            ddlUnidadEducativa.DataSource = ds.Tables[0];
            ddlUnidadEducativa.DataBind();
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

    void DatosUnidEduca()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsInformacion(objGen)).CargarDatosSql("SELECT * FROM COL_UNIDADES_EDUCATIVAS WHERE CODIGO_UNID_EDUCA=" + ddlUnidadEducativa.SelectedValue, out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    txtCuentaUnidEduca.Text = ds.Tables[0].Rows[0]["COL_NUM_CUENTA_COOP"].ToString();
                    txtIdUnidEduca.Text = ds.Tables[0].Rows[0]["RUC"].ToString();
                    lblCodProducto.Text = ds.Tables[0].Rows[0]["CODIGO_PRODUCTO"].ToString();
                }
                else
                {
                    OKMessageBox1.ShowMessage("No Existen datos de la Unidad Educativa...");
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS UNIDAD EDUCATIVA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS UNIDAD EDUCATIVA");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS UNIDAD EDUCATIVA", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS UNIDAD EDUCATIVA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void RubrosAlumnos()
    {
        string sPV_Error;
        try
        {
            if (txtCodCurso.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No Existe el codigo de Curso...");
                return;
            }
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = (new clsColegios(objGen)).ListaRubrosAlumno(ddlUnidadEducativa.SelectedValue, txtCodCurso.Text, ddlPeriodo.SelectedValue, txtCodAlumno.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdRecaudacion.DataSource = ds.Tables[0];
                    grdRecaudacion.DataBind();
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTA RUBROS ALUMNOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    void SumaRecaudacion()
    {
        Decimal total_dep = 0;
        try
        {
            for (int i = 0; i < grdRecaudacion.Rows.Count; i++)
            {
                grdRecaudacion.Rows[i].BackColor = System.Drawing.Color.Yellow;
                GridViewRow row = grdRecaudacion.Rows[i];
                total_dep += Convert.ToDecimal(((Label)grdRecaudacion.Rows[i].FindControl("lblValorGRDRECAU")).Text);
            }

            lblTotal.Text = Convert.ToDecimal(total_dep).ToString("#####0.00");
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SUMA RECAUDACIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SUMA RECAUDACIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Educativo/ConsultaRecaudaciones.aspx");
    }

    protected void txtCodAlumno_TextChanged(object sender, EventArgs e)
    {
        string sPV_Error;
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsColegios(objGen)).DatosAlumno(ddlUnidadEducativa.SelectedValue, ddlPeriodo.SelectedValue, txtCodAlumno.Text, out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    txtNomAlumno.Text = ds.Tables[0].Rows[0]["apellido_paterno"].ToString() + " " + ds.Tables[0].Rows[0]["apellido_materno"].ToString() + " " + ds.Tables[0].Rows[0]["nombres"].ToString();
                    txtCodCurso.Text = ds.Tables[0].Rows[0]["codigo_curso"].ToString();

                    RubrosAlumnos();
                    SumaRecaudacion();
                }
                else
                {
                    OKMessageBox1.ShowMessage("No Existe ningun alumno con el código Ingresado...");
                }
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS ALUMNOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS ALUMNOS");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS ALUMNOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS ALUMNOs");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnListaAlumnos_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoAlumnoPopUp.aspx?CodigoInstitucion=" + ddlUnidadEducativa.SelectedValue);
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }
}