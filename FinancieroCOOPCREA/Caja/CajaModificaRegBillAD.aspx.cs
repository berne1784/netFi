using AjaxControlToolkit;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Caja_CajaModificaRegBillAD : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "C_REGU_BILL_AD";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string mensajeError, etiqueta;

            btnGuardar.Enabled = false;
            rblTipoBusqueda_SelectedIndexChanged(null, null);

            listaDesFondos(out mensajeError, out etiqueta);
            if (mensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, etiqueta);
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

    private void listaDesFondos(out string mensajeError, out string etiqueta)
    {
        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet dtj = (new clsTransaccion((objGeneral)Session["servidor"])).listaDestinoFondos("33", out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    ddlDestinoFondos.DataSource = dtj.Tables[0];
                    ddlDestinoFondos.DataTextField = "descripcion_campo";
                    ddlDestinoFondos.DataValueField = "codigo_campo";
                    ddlDestinoFondos.DataBind();
                }
                else
                {
                    etiqueta = "MENSAJE_BD: DESTINO FONDOS";
                    mensajeError = sError;
                }
            }
            else
            {
                etiqueta = "ERROR: DESTINO FONDOS";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: DESTINO FONDOS";
            mensajeError = "" + ex;
        }
    }

    private void recuperaInfoAD(string codigoMovimiento, string codigoSocio, string codigoRegAD, out string mensajeError, out string etiqueta)
    {
        string sPvError;

        etiqueta = "";
        mensajeError = "";
        pnlRepreApo.Visible = false;

        grdRepreApoderado.DataSource = null;
        grdRepreApoderado.DataBind();

        txtIndetificacionAD.Text = "";
        txtNombrePersonaRealizaTransa.Text = "";
        txtOrigenDenominacion.Text = "";
        ddlDestinoFondos.SelectedIndex = 0;
        txtDescripcionOtros.Text = "";
        ddlDestinoFondos.Enabled = true;

        try
        {
            DataSet ds = (new clsTransaccion((objGeneral)Session["servidor"])).datosBilletesAD(codigoMovimiento, codigoSocio, codigoRegAD, out sPvError, out sError);
            if (sError.Length == 0)
            {
                if (sPvError.Length == 0)
                {
                    txtIndetificacionAD.Text = ds.Tables[1].Rows[0]["cedula_realiza_transa"].ToString();
                    txtNombrePersonaRealizaTransa.Text = ds.Tables[1].Rows[0]["nombre_realiza_transa"].ToString();

                    if (ds.Tables[2].Rows.Count != 0)
                    {
                        grdRepreApoderado.DataSource = ds.Tables[2];
                        grdRepreApoderado.DataBind();
                        pnlRepreApo.Visible = true;
                    }

                    txtOrigenDenominacion.Text = ds.Tables[0].Rows[0]["origen_denominacion"].ToString();
                    ddlDestinoFondos.SelectedValue = ds.Tables[0].Rows[0]["codigo_destino_fondos"].ToString();

                    divDescripDesFon.Visible = false;
                    txtDescripcionOtros.Text = null;
                    if (ddlDestinoFondos.SelectedValue == "4")
                    {
                        divDescripDesFon.Visible = true;
                        txtDescripcionOtros.Text = ds.Tables[0].Rows[0]["destino_fondos_descripcion"].ToString();
                    }

                    ddlDestinoFondos.Enabled = false;
                }
                else
                {
                    etiqueta = "MENSAJE_BD: DATOS BILLETES AD";
                    mensajeError = sPvError;
                }
            }
            else
            {
                etiqueta = "ERROR: DATOS BILLETES AD";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: DATOS BILLETES AD";
            mensajeError = "" + ex;
        }
    }
    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtFiltro.Text = "";
        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        divSocio.Visible = false;
        pnlFechas.Visible = false;

        if (rblTipoBusqueda.SelectedValue == "SO")
        {
            divSocio.Visible = true;
            pnlFechas.Visible = true;
            txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            imgPopup1.Enabled = false;
        }
        else
        {
            pnlFechas.Visible = true;
            txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            imgPopup1.Enabled = true;
        }
    }

    protected void btnBuscarSocio_Click(object sender, EventArgs e)
    {
        Iframe2.Attributes.Add("src", "ListadoSocioPopupIngre.aspx?tipo=1");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

    protected void Buttoni_Click(object sender, EventArgs e)
    {
        try
        {
            int i = txtCodigoSocio.Text.IndexOf('^');
            if (i >= 0)
            {
                txtCodigoSocio.Text = (txtCodigoSocio.Text.Remove(i, txtCodigoSocio.Text.Length - i)).Trim();
            }
            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarP_Certificados_Socios(((objUsario)Session["usuarios"]).SCodigoEmp, "", "", txtCodigoSocio.Text, out sError);
            if (sError.Length != 0)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: RECUPERAR INFORMACIÓN DEL SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: RECUPERAR INFORMACIÓN DEL SOCIO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            txtFiltro.Text = dt.Tables[0].Rows[0]["nombres"].ToString().Trim();

        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string mensajeError;

        try
        {
            (new clsValidacion()).ValidaFecha("2", TxtFechaInicial.Text, txtFechaFinal.Text, out mensajeError);
            if (mensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "VALIDA FECHAS", mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "VALIDA FECHAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            DataSet ds = (new clsTransaccion((objGeneral)Session["servidor"])).buscaRegistroBilletes(rblTipoBusqueda.SelectedValue, TxtFechaInicial.Text, txtFechaFinal.Text, txtCodigoSocio.Text.Length == 0 ? "0" : txtCodigoSocio.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdregBillAD.DataSource = ds.Tables[0];
                    grdregBillAD.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSCA REGISTRO BILLETES AD", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSCA REGISTRO BILLETES AD");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCA REGISTRO BILLETES AD", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCA REGISTRO BILLETES AD");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCA REGISTRO BILLETES AD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCA REGISTRO BILLETES AD");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdregBillAD_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                string codigoMovimiento, codigoSocio, codigoRegAD, mensajeError, etiqueta;

                for (int i = 0; i < grdregBillAD.Rows.Count; i++)
                    grdregBillAD.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdregBillAD.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodigoRegistroAD.Text = ((Label)grdregBillAD.Rows[rowNum].FindControl("lblCodigoRegBillGRDAD")).Text;
                codigoMovimiento = ((Label)grdregBillAD.Rows[rowNum].FindControl("lblCodigoMovimientoGRDAD")).Text;
                codigoSocio = ((Label)grdregBillAD.Rows[rowNum].FindControl("lblCodigoSocioGRDAD")).Text;
                codigoRegAD = ((Label)grdregBillAD.Rows[rowNum].FindControl("lblCodigoRegBillGRDAD")).Text;

                recuperaInfoAD(codigoMovimiento, codigoSocio, codigoRegAD, out mensajeError, out etiqueta);
                if (mensajeError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, etiqueta);
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                btnGuardar.Enabled = true;
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR REGISTRO BILLETES AD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR REGISTRO BILLETES AD");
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

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string outPutCodigoAD;

        try
        {
            if (lblCodigoRegistroAD.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado ningun registro.");
                return;
            }

            if (txtOrigenDenominacion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el oirgen de la denominacion.");
                return;
            }

            if (txtOrigenDenominacion.Text.Length < 20)
            {
                OKMessageBox1.ShowMessage("Verifique el origen de la denominación <br> Registro minimo es de 20 caracteres.");
                return;
            }


            int icontador = txtOrigenDenominacion.Text.ToUpper().IndexOf("DEPOSITO", 0);
            int icontador1 = txtOrigenDenominacion.Text.ToUpper().IndexOf("DEPÓSITO", 0);

            if (icontador >= 0 || icontador1 >= 0)
            {
                OKMessageBox1.ShowMessage("Error: No puede colocar la palabra DEPÓSITO");
                return;
            }

            string caracteres = "!\"·$%&/()=¿¡?'_:;,|@#€*+.1234567890";
            string palabra = txtOrigenDenominacion.Text;

            bool hayCoincidencias = (caracteres.Intersect(palabra).Count() > 0);
            if (hayCoincidencias)
            {
                OKMessageBox1.ShowMessage("Verificar el origen de la denominación, no puede contener caracteres especiales.");
                return;
            }

            txtOrigenDenominacion.Text = txtOrigenDenominacion.Text.Replace("  ", " ");
            string sCaracter1 = "";
            string sCaracter2 = "";

            for (int i = 0; i < txtOrigenDenominacion.Text.Length; i++)
            {
                sCaracter1 = txtOrigenDenominacion.Text.Substring(i, 1) +
                             txtOrigenDenominacion.Text.Substring(i, 1) +
                             txtOrigenDenominacion.Text.Substring(i, 1);

                sCaracter2 = txtOrigenDenominacion.Text.Substring(i, 1);

                int cont = txtOrigenDenominacion.Text.ToUpper().IndexOf(sCaracter1, 0);

                if (cont >= 0)
                {
                    OKMessageBox1.ShowMessage("Revisar el origen de la denominación, caracter " + sCaracter2 + " se repite simultaneamente.");
                    return;
                }
            }


            if ((new clsTransaccion((objGeneral)Session["servidor"])).guardaControlBilletesAD("ACTUALIZAR", "-1", "-1", txtOrigenDenominacion.Text,
                                                                      "-1", "", ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                      ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                      ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                      lblCodigoRegistroAD.Text.Length == 0 ? "-1" : lblCodigoRegistroAD.Text, null,
                                                                      out outPutCodigoAD, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La información se guardo exitosamente.");
                    btnBuscar_Click(null, null);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR INFORMACIÓN", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR INFORMACIÓN");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR INFORMACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR INFORMACIÓN");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR INFORMACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR INFORMACIÓN");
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