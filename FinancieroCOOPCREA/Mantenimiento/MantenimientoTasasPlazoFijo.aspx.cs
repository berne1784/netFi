using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosMantenimiento;
using CapaDeValidacion;

public partial class MantenimientoTasasPlazoFijo : System.Web.UI.Page
{
    string sError, sPvError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        if (!IsPostBack)
        {
            cargarInformacionTasaInteresPolizas();

            ViewState["rangoInicialAnterior"] = "";
            ViewState["rangoFinalAnterior"] = "";
            ViewState["rangoTasaInteresAnterior"] = "";
            ViewState["tipoPersona"] = "";
            ViewState["diasInicio"] = "";
            ViewState["diasFin"] = "";

        }
    }

    protected void grTasasPolizas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grTasasPolizas.Rows.Count; i++)
                    grTasasPolizas.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                txtRangoInicial.Text = ((Label)grTasasPolizas.Rows[rowNum].FindControl("lblRangoIni")).Text;
                txtRangoFinal.Text = ((Label)grTasasPolizas.Rows[rowNum].FindControl("lblRangoFin")).Text;
                txtTasaDeInteres.Text = ((Label)grTasasPolizas.Rows[rowNum].FindControl("lblTasa")).Text;
                txtDiasInicio.Text = ((Label)grTasasPolizas.Rows[rowNum].FindControl("lblDiasIntIni")).Text;
                txtDiasFin.Text = ((Label)grTasasPolizas.Rows[rowNum].FindControl("lblDiasIntFin")).Text;
                ViewState["rangoInicialAnterior"] = ((Label)grTasasPolizas.Rows[rowNum].FindControl("lblRangoIni")).Text;
                ViewState["rangoFinalAnterior"] = ((Label)grTasasPolizas.Rows[rowNum].FindControl("lblRangoFin")).Text; 
                ViewState["rangoTasaInteresAnterior"] = ((Label)grTasasPolizas.Rows[rowNum].FindControl("lblTasa")).Text;
                ViewState["tipoPersona"] = ((Label)grTasasPolizas.Rows[rowNum].FindControl("lblTipoPersona")).Text; 
                ViewState["diasInicio"] = ((Label)grTasasPolizas.Rows[rowNum].FindControl("lblDiasIntIni")).Text;
                ViewState["diasFin"] = ((Label)grTasasPolizas.Rows[rowNum].FindControl("lblDiasIntFin")).Text; 



            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("Error al seleccionar configuracion: " + ex.ToString(), "Error");
            }
        }
    }

    protected void btnGuardarInformacion_Click(object sender, EventArgs e)
    {

        float number1 = 0;
        if (!float.TryParse(txtRangoInicial.Text, out number1))
        {
            OKMessageBox1.ShowMessage("Ingrese un valor correcto en el rango inicial");
            txtRangoInicial.Text = "";
            return;
        }

        if (!float.TryParse(txtRangoFinal.Text, out number1))
        {
            OKMessageBox1.ShowMessage("Ingrese un valor correcto en el rango final");
            txtRangoFinal.Text = "";
            return;
        }

        if (!float.TryParse(txtTasaDeInteres.Text, out number1))
        {
            OKMessageBox1.ShowMessage("Ingrese un valor correcto en la tasa de interés");
            txtTasaDeInteres.Text = "";
            return;
        }


        if (!float.TryParse(txtDiasInicio.Text, out number1))
        {
            OKMessageBox1.ShowMessage("Ingrese un valor correcto en dias inicio");
            txtDiasInicio.Text = "";
            return;
        }

        if (!float.TryParse(txtDiasFin.Text, out number1))
        {
            OKMessageBox1.ShowMessage("Ingrese un valor correcto en dias final");
            txtDiasFin.Text = "";
            return;
        }


        if (ValidarFilasEnGridView())
        {
            OKMessageBox1.ShowMessage("No se puede guardar la informacion porque esta ya registrado en la tabla la informacion que necesita que se actualize", "Error");
            return;
        }

        SINOMessageBox1.ShowMessage("¿Está seguro/a de actualizar la informacion?", "Atención");
    }

    void omb_SI1ButtonPressed(object sender, EventArgs e)
    {
        try
        {
            Boolean respuesta = (new clsMantenimiento((objGeneral)Session["servidor"])).actualizacionParametosTasasPolizas(txtRangoInicial.Text,
                                                                                                                       txtRangoFinal.Text,
                                                                                                                       txtTasaDeInteres.Text,
                                                                                                                       txtDiasInicio.Text,
                                                                                                                       txtDiasFin.Text,
                                                                                                                       (string)ViewState["rangoInicialAnterior"],
                                                                                                                       (string)ViewState["rangoFinalAnterior"],
                                                                                                                       (string)ViewState["rangoTasaInteresAnterior"],
                                                                                                                       (string)ViewState["diasInicio"],
                                                                                                                       (string)ViewState["diasFin"],
                                                                                                                       (string)ViewState["tipoPersona"],
                                                                                                                       ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                                                       out sPvError,
                                                                                                                       out sError);


            if (sError.Trim().Length > 0)
            {
                OKMessageBox1.ShowMessage(sError, "Error al actualizar");
                return;
            }

            if (sPvError.Trim().Length > 0)
            {
                OKMessageBox1.ShowMessage(sPvError, "Error al actualizar");
                return;
            }

            OKMessageBox1.ShowMessage("Se ha actualizado la informacion correctamente", "Guardado Exitoso");
            cargarInformacionTasaInteresPolizas();

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.ToString(),"Error al actualizar");
        }
        
     
    }

    void cargarInformacionTasaInteresPolizas()
    {
        try
        {
            txtRangoFinal.Text = "";
            txtRangoInicial.Text = "";
            txtTasaDeInteres.Text = "";
            txtDiasFin.Text = "";
            txtDiasInicio.Text = "";
            DataSet datos = (new clsMantenimiento((objGeneral)Session["servidor"])).obtenerTasasPolizas(out sError);
            grTasasPolizas.DataSource = datos.Tables[0];
            grTasasPolizas.DataBind();
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.ToString(), "Error al obtener la informacion");
        }
    }


    protected Boolean ValidarFilasEnGridView()
    {
        foreach (GridViewRow fila in grTasasPolizas.Rows)
        {
            if (fila.RowType == DataControlRowType.DataRow) // Solo filas de datos
            {
                if (((Label)(fila.Cells[0].FindControl("lblRangoIni"))).Text.Trim().Equals(txtRangoInicial.Text) &&
                    ((Label)(fila.Cells[1].FindControl("lblRangoFin"))).Text.Trim().Equals(txtRangoFinal.Text) && 
                    ((Label)(fila.Cells[14].FindControl("lblDiasIntIni"))).Text.Trim().Equals(txtDiasInicio.Text) &&
                    ((Label)(fila.Cells[15].FindControl("lblDiasIntFin"))).Text.Trim().Equals(txtDiasFin.Text))
                {
                    return true;
                }

            }
        }

        return false;
    }
}