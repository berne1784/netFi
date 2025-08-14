using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosCargaMasiva;
using CapaDeDatosLDAP;
using GenericParsing;
using SmartXLS;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using File = System.IO.File;
using TextBox = System.Web.UI.WebControls.TextBox;

public partial class BusquedaSentenciados : System.Web.UI.Page
{
    string sPVError, sError;
    int tabActivo;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            grdSentenciados.DataSource = new DataTable(); 
            grdSentenciados.DataBind();
        }
        else
        {

        }
    }
    void limpiarPanelSentenciado()
    {
        pnlSentenciados.Visible = false;
        txtBuscarSentenciado.Text = "";
        txtNombreSentenciadoIngreso.Text = "";
        txtApellidosSentenciadoIngreso.Text = "";
        txtNacionalidadSentenciadoIngreso.Text = "";
        txtBuscarSentenciado.Text = "";
    }

    void limpiarGridSentenciados()
    {

        grdSentenciados.DataSource = new DataTable();
        grdSentenciados.DataBind();

    }

    protected void btnBuscarSentenciado_Click(object sender, EventArgs e)
    {
        pnlSentenciados.Visible = false;
        if (txtBuscarSentenciado.Text == "")
        {
            OKMessageBox1.ShowMessage("Debe ingresar un valor en el campo de texto", "Error");
            limpiarGridSentenciados();
            limpiarPanelSentenciado();
            return;
        }

        if (!rdNumeroIdentificacion.Checked && !rdNombre.Checked)
        {
            OKMessageBox1.ShowMessage("Debe ingresar el tipo de busqueda", "Error");
            limpiarGridSentenciados();
            limpiarPanelSentenciado();
            return;
        }


        try
        {
            string tipoBusqueda = rdNumeroIdentificacion.Checked ? "I" : "N";
            DataSet dt = (new clsCargaMasiva((objGeneral)Session["servidor"])).obtenerDatosBusquedaCargaSenteciados(txtBuscarSentenciado.Text, tipoBusqueda, out sError);
            if (sError.Trim().Length != 0)
            {
                OKMessageBox1.ShowMessage(sError, "Error");
                limpiarGridSentenciados();
                limpiarPanelSentenciado();
                return;
            }

            if (dt.Tables[0].Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No se encontraron valores con los datos ingresados", "Error");
                limpiarGridSentenciados();
                limpiarPanelSentenciado();
                return;
            }
            grdSentenciados.DataSource = dt.Tables[0];
            grdSentenciados.DataBind();
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.Message, "Error al obtener datos que no se encuentran en la carga masiva");
        }
    }

    protected void btnActualizarDatosCargaMasiva_Click(object sender, EventArgs e)
    {
        if (grdSentenciados.Rows.Count == 0)
        {
            OKMessageBox1.ShowMessage("No hay datos para actualizar", "Atencion");
            return;
        }
        actualizarCargaMasivaSentenciados();
    }

    protected void btnActualizarSentenciado_Click(object sender, EventArgs e)
    {
        int fila = (int)ViewState["filaActualizacion"];
        GridViewRow row = grdSentenciados.Rows[fila];
        (row.Cells[0].FindControl("txtNombresSentenciado") as TextBox).Text = txtNombreSentenciadoIngreso.Text;
        (row.Cells[0].FindControl("txtApellidosSentenciado") as TextBox).Text = txtApellidosSentenciadoIngreso.Text;
        (row.Cells[0].FindControl("txtNacionalidadSentenciado") as TextBox).Text = txtNacionalidadSentenciadoIngreso.Text;
        pnlSentenciados.Visible = false;
    }

    protected void grdSentenciados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Seleccionar")
        {
            pnlSentenciados.Visible = true;
            int fila = int.Parse(e.CommandArgument.ToString());
            GridViewRow row = grdSentenciados.Rows[fila];
            txtNombreSentenciadoIngreso.Text = (row.Cells[0].FindControl("txtNombresSentenciado") as TextBox).Text;
            txtApellidosSentenciadoIngreso.Text = (row.Cells[0].FindControl("txtApellidosSentenciado") as TextBox).Text;
            txtNacionalidadSentenciadoIngreso.Text = (row.Cells[0].FindControl("txtNacionalidadSentenciado") as TextBox).Text;
            ViewState["filaActualizacion"] = fila;
        }
    }



    void actualizarCargaMasivaSentenciados()
    {
        try
        {
            List<string> listaErrores = new List<string>();


            foreach (GridViewRow row in grdSentenciados.Rows)
            {
                string nombre = "";
                try
                {
                    nombre = (row.Cells[0].FindControl("txtNombresSentenciado") as TextBox).Text;
                    bool guardarCargaMasivaTemporalSentenciados = (new clsCargaMasiva((objGeneral)Session["servidor"])).actualizarCargaMasivaSentenciados((row.Cells[0].FindControl("txtIdentificacionSentenciado") as TextBox).Text,
                                                                                                                                                          (row.Cells[0].FindControl("txtNombresSentenciado") as TextBox).Text,
                                                                                                                                                          (row.Cells[0].FindControl("txtApellidosSentenciado") as TextBox).Text,
                                                                                                                                                          (row.Cells[0].FindControl("txtNacionalidadSentenciado") as TextBox).Text,
                                                                                                                                                          out sPVError,
                                                                                                                                                          out sError);
                    if (sError.Trim().Length != 0)
                    {
                        listaErrores.Add("Error al intentar guardar el registro: " + nombre + " " + sError);
                    }
                    if (sPVError.Trim().Length != 0)
                    {
                        listaErrores.Add("Error al intentar guardar el registro: " + nombre + " " + sPVError);
                    }
                }
                catch (Exception ex)
                {
                    listaErrores.Add("Error al intentar guardar el registro: " + nombre + " " + ex.Message);
                }

            }

            if (listaErrores.Count > 0)
            {
                string mensaje = "";
                for (int i = 0; i < listaErrores.Count; i++)
                {
                    mensaje = mensaje + listaErrores[i].ToString() + " \n";
                }
                OKMessageBox1.ShowMessage(mensaje, "Error al guardar los registros acctualizaddos");
                limpiarGridSentenciados();
                limpiarPanelSentenciado();
            }
            {
                OKMessageBox1.ShowMessage("Se ha realizado la actualizacion de manera exitosa");
                limpiarGridSentenciados();
                limpiarPanelSentenciado();
            }

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.Message, "Error al realizar carga masiva sentenciados");
            limpiarGridSentenciados();
            limpiarPanelSentenciado();
        }


    }
}