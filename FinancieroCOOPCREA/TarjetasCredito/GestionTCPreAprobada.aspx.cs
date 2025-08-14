using CapaDatosObjetos;
using CapaDeDatosTarjetasCredito;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TarjetasCredito_GestionTCPreAprobada : System.Web.UI.Page
{

    string sError, sPVError, sPV_Error, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "TAR_GEST_TC_PREAPROBADA";
    clsCallApiCrea callApiCrea = new clsCallApiCrea();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            getListaTarjetaPreaprobadas();
        }
    }

    public void getListaTarjetaPreaprobadas()
    {
        string sPV_Error = "", sError = "", etiqueta = "", mensajeError = "";
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt = (new clsProcedimientosTarjetasCredito(objGen)).getObtieneTCPreaprobadas(((objUsario)Session["usuarios"]).SCodSuc, out sPV_Error, out sError);

            if (dt.Tables[0].Rows.Count <= 0 || dt.Tables.Count <= 0)
            {
                OKMessageBox1.ShowMessage("NO EXISTE DATOS, según los parametros seleccionados", "INFORMACIÓN");
                grdSDTDATOS.DataSource = dt.Tables[0];
                grdSDTDATOS.DataBind();
                return;
            }

            DataTable dtRegistros = new DataTable();
            dtRegistros.Columns.Add(new DataColumn("TipoSolicitud", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("Marca", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("CodSocio", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("Socio", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("Agencia", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("CupoPreaprobado", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("Email", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("NumeroCelular", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("CodigoSucursal", typeof(string)));
            dtRegistros.Columns.Add(new DataColumn("lblIdSolicitud", typeof(string)));

            for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
            {

                DataRow drow = dtRegistros.NewRow();

                drow["TipoSolicitud"] = dt.Tables[0].Rows[i]["TPREM_ORIGEN_SOLICITUD"].ToString();
                drow["Marca"] = dt.Tables[0].Rows[i]["TPREM_MARCA"].ToString();
                drow["CodSocio"] = dt.Tables[0].Rows[i]["TPREM_CODIGO_SOCIO"].ToString();
                drow["Socio"] = dt.Tables[0].Rows[i]["TPREM_NOMBRE_SOCIO"].ToString();
                drow["Agencia"] = dt.Tables[0].Rows[i]["AGENCIA"].ToString();
                drow["CupoPreaprobado"] = dt.Tables[0].Rows[i]["TPREM_CUPO"].ToString();
                drow["Email"] = dt.Tables[0].Rows[i]["EMAIL"].ToString();
                drow["NumeroCelular"] = dt.Tables[0].Rows[i]["TPREM_CELULAR_SOCIO"].ToString();
                drow["CodigoSucursal"] = dt.Tables[0].Rows[i]["TPREM_ID_SUCURSAL"].ToString();
                drow["lblIdSolicitud"] = dt.Tables[0].Rows[i]["TPREM_ID"].ToString();

                dtRegistros.Rows.Add(drow);

                grdSDTDATOS.DataSource = dtRegistros;
                grdSDTDATOS.DataBind();
            }

        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            etiqueta = "Exception : LISTA MOVIMIENTOS";
            mensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void grdSDTDATOS_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        //if (e.CommandName == "seleccionar")
        //{
        //    int rowNum = int.Parse(e.CommandArgument.ToString());
        //    string codigoSocio = ((Label)grdSDTDATOS.Rows[rowNum].FindControl("lblCodSocio")).Text;

        //    string url = "PopupGeneraSolicitudPreaprobado.aspx?codigoSocio=" + codigoSocio;

        //    Iframe2.Attributes["src"] = url;
        //    mdlGestionTCPreaprobada.OnCancelScript = "Cancelari()";
        //    mdlGestionTCPreaprobada.OnOkScript = "Cancelari()";
        //    mdlGestionTCPreaprobada.Show();
        //}
    }

    protected void aceptaTarjeta(Object sender, EventArgs e)
    {
        for (int i = 0; i < grdSDTDATOS.Rows.Count; i++)
        {
            CheckBox chkSiTarjeta = (CheckBox)grdSDTDATOS.Rows[i].FindControl("cbxSIGRD");
            if (chkSiTarjeta.Checked)
            {
                lblCodigoSocio.Text = ((Label)grdSDTDATOS.Rows[i].FindControl("lblCodSocio")).Text;
                lblCupoPreaprobado.Text = ((Label)grdSDTDATOS.Rows[i].FindControl("lblCupoPreaprobado")).Text;
                lblIdSolicitudAux.Text = ((Label)grdSDTDATOS.Rows[i].FindControl("lblIdSolicitud")).Text;

                string url = "PopupGeneraSolicitudPreaprobado.aspx?codigoSocio=" + lblCodigoSocio.Text + "&cupoPreaprobado=" + lblCupoPreaprobado.Text + "&idSolicitud=" + lblIdSolicitudAux.Text;
                Iframe2.Attributes["src"] = url;
                mdlGestionTCPreaprobada.OnCancelScript = "Cancelari()";
                mdlGestionTCPreaprobada.OnOkScript = "Cancelari()";
                mdlGestionTCPreaprobada.Show();
            }
        }
    }

    protected void noAceptaTarjeta(Object sender, EventArgs e)
    {
        for (int i = 0; i < grdSDTDATOS.Rows.Count; i++)
        {
            CheckBox chkNoTarjeta = (CheckBox)grdSDTDATOS.Rows[i].FindControl("cbxNOGRD");
            if (chkNoTarjeta.Checked)
            {
                try
                {
                    lblTipoSolicitud.Text = ((Label)grdSDTDATOS.Rows[i].FindControl("lblTipoSolicitud")).Text;
                    lblCodigoSocio.Text = ((Label)grdSDTDATOS.Rows[i].FindControl("lblCodSocio")).Text;
                    lblSocio.Text = ((Label)grdSDTDATOS.Rows[i].FindControl("lblSocio")).Text;
                    lblCodigoSucursal01.Text = ((Label)grdSDTDATOS.Rows[i].FindControl("lblCodigoSucursal")).Text;
                    lblIdSolicitudAux.Text = ((Label)grdSDTDATOS.Rows[i].FindControl("lblIdSolicitud")).Text;

                    string sPV_Error = "", sError = "";
                    objGeneral objGen = (objGeneral)Session["servidor"];
                    DataSet dt = (new clsProcedimientosTarjetasCredito(objGen)).getObtieneEstadoTCPreaprobadas(out sPV_Error, out sError);
                    if (sPV_Error.Length == 0)
                    {
                        ddlNoGestionTC.DataValueField = "tces_estado";
                        ddlNoGestionTC.DataTextField = "tces_descripcion";
                        ddlNoGestionTC.DataSource = dt.Tables[0];
                        ddlNoGestionTC.DataBind();
                        ddlNoGestionTC_SelectedIndexChanged(null, null);
                    }

                }
                catch (Exception ex)
                {

                }

                mdlNOGestionTC.Show();
            }

        }
    }

    public string GetTokenUsrApp()
    {
        string usuario = System.Configuration.ConfigurationManager.AppSettings["usrAppApiCrea"];
        string rol = ConfigurationManager.AppSettings["rolUsrAppApiCrea"];

        return callApiCrea.getTokenUsrApplication(usuario, rol);
    }

    protected void btnGuardarNO_Click(object sender, EventArgs e)
    {
        string sPV_Error = "", sError = "", etiqueta = "", mensajeError = "";
        try
        {
            if (txtObservacionNO.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Debe de ingresar alguna observación para poder grabar. ");
                return;
            }

            objGeneral objGen = (objGeneral)Session["servidor"];
            if ((new clsProcedimientosTarjetasCredito(objGen)).setRegistraRechazoTCPreaprobadas(lblCodigoSocio.Text, "1", ddlNoGestionTC.SelectedValue.ToString(), "5", lblCodigoSucursal01.Text,
                    "M", "X", txtObservacionNO.Text, lblIdSolicitudAux.Text, "N", out sPV_Error, out sError))
            {
                Response.Redirect("GestionTCPreAprobada.aspx");
            }
            else
            {
                OKMessageBox1.ShowMessage("Existió un error al grabar la información: " + sError);
                Response.Redirect("GestionTCPreAprobada.aspx");
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            etiqueta = "Exception : LISTA MOVIMIENTOS";
            mensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void ddlNoGestionTC_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void btnCancelarNO_Click(object sender, EventArgs e)
    {
        mdlNOGestionTC.Hide();
    }

    protected void btnConsultas_Click1(object sender, EventArgs e)
    {
        getListaTarjetaPreaprobadas();
    }
}