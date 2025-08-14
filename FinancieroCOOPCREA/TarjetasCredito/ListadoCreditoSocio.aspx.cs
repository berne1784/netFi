using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosCredito;
using System.Data;
using CapaDeDatos;
using System.IO;
using System.Diagnostics;
using CapaDeValidacion;

public partial class Credito_ListadoCreditoSocio : System.Web.UI.Page
{
    string sError, sProd, sMoneda, sTipoPersona, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;

    const string CODIGO_OPCION = "ListadoCreditoSocio";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            rblTiposBusqueda_SelectedIndexChanged(null, null);
        }
    }
   
    protected void cmdBuscar_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_LISTA_BUSQ_CREDITO(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                        ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, txtNroSocio.Text,
                                                        txtNumCredito.Text, cmbEstado.SelectedValue.ToString(),TxtFechaInicial.Text,txtFechaFinal.Text,
                                                        rblTiposBusqueda.SelectedValue,chkSucursales.Checked ? "S" : "N", out sError);
            if (sError.Length == 0)
            {
                grdCreditos.DataSource = dt.Tables[0];
                grdCreditos.DataBind();
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  LISTA CRÉDITOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  LISTA CRÉDITOS");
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            // Los datos separados de nuestra excepción 
            // se encuentran en la variable frame.

            //Obtener el nombre de archivo
            string fileName = frame.GetFileName();

            //Obtener el nombre del método
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;

            //Obtener el número de línea
            int linea = frame.GetFileLineNumber();

            //Obtener el número de columna
            int columna = frame.GetFileColumnNumber();

            //Obtener código del error
            int codigo = frame.GetHashCode();

          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  LISTA CRÉDITOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  LISTA CRÉDITOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdCreditos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                string sCodigoCredito = ((Label)grdCreditos.Rows[rowNum].FindControl("lblNumCredito")).Text;
                string sCodigoProducto = ((Label)grdCreditos.Rows[rowNum].FindControl("lblCodigoProd")).Text;
                string sCodigoSocio = ((Label)grdCreditos.Rows[rowNum].FindControl("lblCodigoSocio")).Text;
                ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + sCodigoCredito + "','" + sCodigoProducto + "','" + sCodigoSocio + "');</script>", false);
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);
                // Los datos separados de nuestra excepción 
                // se encuentran en la variable frame.

                //Obtener el nombre de archivo
                string fileName = frame.GetFileName();

                //Obtener el nombre del método
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;

                //Obtener el número de línea
                int linea = frame.GetFileLineNumber();

                //Obtener el número de columna
                int columna = frame.GetFileColumnNumber();

                //Obtener código del error
                int codigo = frame.GetHashCode();

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  SELECCIONAR CRÉDITOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  SELECCIONAR CRÉDITOS");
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
    protected void grdCreditos_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdCreditos.PageIndex = e.NewPageIndex;
        cmdBuscar_Click(null, null);
    }

    protected void rblTiposBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        cmbEstado.SelectedIndex = 0;
        txtNumCredito.Text = null;
        txtNroSocio.Text = null;
        txtNombreSocio.Text = null;

        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        lblEtiquetaEstado.Visible = false;
        cmbEstado.Visible = false;

        lblEtiFechaIni.Visible = false;
        TxtFechaInicial.Visible = false;
        imgPopup1.Visible = false;

        lblEtiFechaFin.Visible = false;
        txtFechaFinal.Visible = false;
        ImageButton1.Visible = false;

        lblEiquetaNumCred.Visible = false;
        txtNumCredito.Visible = false;

        lblEtiquetaSocio.Visible = false;
        txtNroSocio.Visible = false;
        txtNombreSocio.Visible = false;

        btnBuscaSocio.Visible = false;


        if (rblTiposBusqueda.SelectedValue == "E")
        {
            lblEtiquetaEstado.Visible = true;
            cmbEstado.Visible = true;

            lblEtiFechaIni.Visible = true;
            TxtFechaInicial.Visible = true;
            imgPopup1.Visible = true;

            lblEtiFechaFin.Visible = true;
            txtFechaFinal.Visible = true;
            ImageButton1.Visible = true;
        }

        if (rblTiposBusqueda.SelectedValue == "N")
        {
            lblEiquetaNumCred.Visible = true;
            txtNumCredito.Visible = true;
        }

        if (rblTiposBusqueda.SelectedValue == "S")
        {
            lblEtiquetaSocio.Visible = true;
            txtNroSocio.Visible = true;
            txtNombreSocio.Visible = true;

            btnBuscaSocio.Visible = true;
        }
    }

    protected void txtNroSocio_TextChanged(object sender, EventArgs e)
    {
        try
        {
            DataSet ds = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select f_nombre_socio(" + txtNroSocio.Text + ") nombres_socio from dual", out sError);
            if (sError.Length == 0)
            {
                txtNombreSocio.Text = ds.Tables[0].Rows[0]["nombres_socio"].ToString();
            }
            else
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCA SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCA SOCIO");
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            // Los datos separados de nuestra excepción 
            // se encuentran en la variable frame.

            //Obtener el nombre de archivo
            string fileName = frame.GetFileName();

            //Obtener el nombre del método
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;

            //Obtener el número de línea
            int linea = frame.GetFileLineNumber();

            //Obtener el número de columna
            int columna = frame.GetFileColumnNumber();

            //Obtener código del error
            int codigo = frame.GetHashCode();

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCA SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCA SOCIO");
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