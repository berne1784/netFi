using System;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeValidacion;
using CapaDeDatosCaja;

public partial class AprobarExcepcionesLicitudes : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "AP_EX_LICITUDES";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            grdDatos.DataSource = new DataTable();
            grdDatos.DataBind();
            lblEstado.Text = "N";
            lblAuxNumRegistro.Text = "0";
        }
    }



    protected void txtNroSocio_TextChanged(object sender, EventArgs e)
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            string sPvError = "";
            int i = txtNroSocio.Text.IndexOf('^');
            if (i >= 0)
            {

                txtNroSocio.Text = (txtNroSocio.Text.Remove(i, txtNroSocio.Text.Length - i)).Trim();
            }

            DataSet dt1 = (new clsInformacion((objGeneral)Session["servidor"])).Cargar_Cuenta_Socio_Certificados(((objUsario)Session["usuarios"]).SCodigoEmp, "1", txtNroSocio.Text, ((objUsario)Session["usuarios"]).SCodigoUser, out sPvError, out sError);


            txtNombreSocio.Text = dt1.Tables[1].Rows[0]["NOMBRES"].ToString();
            txtNumeroID.Text = dt1.Tables[1].Rows[0]["MCLI_NUMERO_ID"].ToString();
            listarInformacionSociosExcepciones();
        }

        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR INFORMACION SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR RUBROS SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

            }
        }
    }

    protected void grdDatos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Seleccionar")
        {
            try
            {
                //for(grdDatos.)
                int rowNum = int.Parse(e.CommandArgument.ToString());

                txtNombreSocio.Text = ((Label)grdDatos.Rows[rowNum].FindControl("lblNombres")).Text;
                txtCupoMensual.Text = ((Label)grdDatos.Rows[rowNum].FindControl("lblCupoMensual")).Text;
                txtFechaHasta.Text = ((Label)grdDatos.Rows[rowNum].FindControl("lblFechaSalida")).Text;
                txtFechaDesde.Text = ((Label)grdDatos.Rows[rowNum].FindControl("lblFechaInicial")).Text;
                lblEstado.Text =  ((Label)grdDatos.Rows[rowNum].FindControl("lblCodEstado")).Text;
                lblAuxNumRegistro.Text = ((Label)grdDatos.Rows[rowNum].FindControl("lblNumRegistro")).Text;

            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR EXCEPCIONES LICITUDES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR CERTIFICADO");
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
    void listarInformacionSociosExcepciones()
    {
        try
        {
            grdDatos.DataSource = null;
            grdDatos.DataBind();
            DataSet dt = (new ClsLicitudFondos((objGeneral)Session["servidor"])).listarInformacionSociosExentosLicitudes("C" ,txtNroSocio.Text,"01/01/1900", "01/01/1900", out sError);
            if (sError.Length == 0)
            {
                grdDatos.DataSource = dt.Tables[0];
                grdDatos.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : LISTA LICITUD");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTA LICITUD");
        }
    }



    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        if (txtNroSocio.Text.Trim().Length == 0)
        {
            OKMessageBox1.ShowMessage("Debe de ingresar un socio", "Atencion");
            return;
        }

        if (txtCupoMensual.Text.Trim().Length == 0)
        {
            OKMessageBox1.ShowMessage("Debe de ingresar el cupo mensual", "Atemcion");
            return;
        }

        if (txtFechaDesde.Text.Trim().Length == 0)
        {
            OKMessageBox1.ShowMessage("Debe de ingresar la fecha desde", "Atencion");
            return;
        }

        if (txtFechaHasta.Text.Trim().Length == 0)
        {
            OKMessageBox1.ShowMessage("Debe de ingresar la fecha hasta", "Atencion");
            return;
        }
        if (Convert.ToDateTime(txtFechaHasta.Text) <= Convert.ToDateTime(txtFechaDesde.Text))
        {
            OKMessageBox1.ShowMessage("La fecha de Hasta no puede ser menor o igual a la fecha Desde", "Atencion");
            return;
        }
        //string sEstado = "A";
        string mensajeError = "", error = "";

        if ((new ClsLicitudFondos((objGeneral)Session["servidor"])).GuardarInformacionSocioExcentosLicitudes(((objUsario)Session["usuarios"]).SCodigoUser, txtNroSocio.Text,
                                                                                                            txtCupoMensual.Text,
                                                                                                            txtFechaDesde.Text,
                                                                                                            txtFechaHasta.Text, lblEstado.Text,lblAuxNumRegistro.Text,
                                                                                                            out mensajeError, out error))
        {
            if (error.Trim().Length > 0)
            {
                OKMessageBox1.ShowMessage(error, "Error al guardar los datos");
                return;
            }

            if (mensajeError.Trim().Length > 0)
            {
                OKMessageBox1.ShowMessage(mensajeError, "Error al guardar los datos");
                return;
            }

            OKMessageBox1.ShowMessage("Se han guardado los datos exitosamente", "Mensaje");
            listarInformacionSociosExcepciones();
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("AprobarExcepcionesLicitudes.aspx");
    }



    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        try
        {
            string mensajeError = "", error = "";
            if ((new ClsLicitudFondos((objGeneral)Session["servidor"])).GuardarInformacionSocioExcentosLicitudes(((objUsario)Session["usuarios"]).SCodigoUser, txtNroSocio.Text,
                                                                                                               txtCupoMensual.Text,  txtFechaDesde.Text,
                                                                                                               txtFechaHasta.Text, "E", lblAuxNumRegistro.Text,
                                                                                                                  out mensajeError, out error))
            {
                if (error.Trim().Length > 0)
                {
                    OKMessageBox1.ShowMessage(error, "Error al Eliminar los datos");
                    return;
                }

                if (mensajeError.Trim().Length > 0)
                {
                    OKMessageBox1.ShowMessage(mensajeError, "Error al Eliminar los datos");
                    return;
                }

                OKMessageBox1.ShowMessage("Se han Eliminado los datos exitosamente", "Mensaje");
                listarInformacionSociosExcepciones();
            }
        }

        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR INFORMACION SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);

            }
        }
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {

    }

}