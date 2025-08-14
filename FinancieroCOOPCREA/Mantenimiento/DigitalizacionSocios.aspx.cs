using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatos;
using CapaDatosObjetos;
using System.Data;
using System.Collections.Specialized;
using System.IO;
using Neodynamic.SDK.Web;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Net;
using CapaDeDatosCaja;
using System.Diagnostics;
using CapaDeValidacion;

public partial class DigitalizacionSocios : System.Web.UI.Page
{
    string Pverror;
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    string sMensaje;
    const string PRINTER_COMMANDS = "-PrinterCommands";
    const string CODIGO_OPCION = "B22_DIGITALIZACION_SOCIOS";
    string sCodigoOpcion = "B11_F_PAR11_CLI";
    string sSubCodigo = "INFORMACION_SOCIO";

    protected void Page_Load(object sender, EventArgs e)
    {
        OKMessageBox1.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_OkButtonPressed);
        //SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        //SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);

    }

    r2d2 r = new r2d2();

    protected void txtCodSocio_TextChanged(object sender, EventArgs e)
    {
        CargarDatos();
    }
    void CargarDatos()
    {
        string sPV_Error = "";
        try
        {
            if (txtCodSocio.Text.Length != 0)
            {

                grdDatosSocio.Visible = true;
                btnDocumentos.Visible = true;
                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];


                r2d2 rd = new r2d2();
                List<string> L = rd.sith(txtCodSocio.Text);
                txtCodSocio.Text = L[0].ToString();


                DataSet dt1 = ((new clsCaja(objGen)).DatosSocioCetificaciones(txtCodSocio.Text, out sPV_Error, out sError));

                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        txtNomSocio.Text = dt1.Tables[0].Rows[0]["NOMBRES"].ToString();
                        lblCedula.Text = dt1.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
                        lblTelef.Text = dt1.Tables[0].Rows[0]["Telefono"].ToString();
                        lblEmail.Text = dt1.Tables[0].Rows[0]["EMAIL"].ToString();
                        lblTipoPersona.Text = dt1.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString();

                        grdDatosSocio.DataSource = dt1.Tables[0];
                        grdDatosSocio.DataBind();

                    }
                    else
                    {

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS SOCIOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS SOCIOS");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SOCIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS SOCIOS");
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
                OKMessageBox1.ShowMessage("Tiene que Ingresar el Codigo del Socio...");
                txtNomSocio.Text = null;
                grdDatosSocio.Visible = false;

            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS SOCIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS SOCIOS");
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
        CargarDatos();
    }


    void omb_OkButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/Mantenimiento/DigitalizacionSocios.aspx");
    }
    public void VerificaSocio(out string sMensaje)
    {
        sMensaje = "";

        DataSet ds = null;
        DataSet dsCredIndMora = null;
        string sPV_Error;
        string sMensajeCredito = "";
        string sMensajeCredito1 = "";
        string sDiasMora = "";

        string sExisteCred, sExisteCredIndirecto, sMoroso;
        string FechaVence = System.DateTime.Now.ToString("dd/MM/yyyy"); ;

        string sPatrimonio;
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        {
            try
            {
                ds = ((new clsCaja(objGen)).CertificadoCuentaCreditos(txtCodSocio.Text, out sExisteCred, out sExisteCredIndirecto, out sMoroso, out sPV_Error, out sError));
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        if (ds.Tables[0].Rows.Count == 0)
                        {
                            //OKMessageBox1.ShowMessage("El Socio no tiene cuentas activas...", "CREDITO");
                            sMensaje = "El Socio no tiene cuentas activas...";
                        }

                        if ((int.Parse(sExisteCred) == 0) && (int.Parse(sExisteCredIndirecto) == 0))
                        {
                            {
                                sMensajeCredito = ", quien a la fecha no mantiene obligaciones directas, ni obligaciones indirectas con nuestra institución.";
                            }

                        }

                        if ((int.Parse(sExisteCred) > 0) && (int.Parse(sExisteCredIndirecto) == 0)) // si tiene credito y no garantias
                        {
                            if (sMoroso == "S")
                            {
                                //OKMessageBox1.ShowMessage("El socio tiene cuotas pendientes de pago, no se puede generar el certificado de Credito.");
                                sMensaje = "El socio tiene cuotas pendientes de pago, no se puede generar el certificado de Credito.";
                            }
                            else
                            {
                                sMensajeCredito = ", quien a la fecha se encuentra al día en sus obligaciones directas, no mantiene obligaciones indirectas con nuestra institución.";
                            }
                        }

                        if ((int.Parse(sExisteCred) == 0) && (int.Parse(sExisteCredIndirecto) > 0))
                        {
                            if (sMoroso == "S")
                            {
                                //OKMessageBox1.ShowMessage("El socio mantiene obligaciones indirectas vencidas con nuestra Institución.", "CREDITO");
                                sMensaje = "El socio mantiene obligaciones indirectas vencidas con nuestra Institución.";
                            }
                            else
                            {
                                sMensajeCredito = ", quien a la fecha no mantiene obligaciones directas ,se encuentra al día en sus obligaciones Indirectas, con nuestra institución.";

                            }

                        }
                        if ((int.Parse(sExisteCred) > 0) && (int.Parse(sExisteCredIndirecto) > 0))
                        {
                            if (sMoroso == "S")
                            {
                                //OKMessageBox1.ShowMessage("El socio tiene cuotas pendientes de pago o creditos garantizados tiene cuotas pendientes de pago, no se puede generar el certificado de Credito.");
                                sMensaje = "El socio tiene cuotas pendientes de pago o creditos garantizados tiene cuotas pendientes de pago, no se puede generar el certificado de Credito.";
                            }
                            else
                            {

                                dsCredIndMora = ((new clsInformacion(objGen)).CargarDatosSql("select * "
                                                              + "from (select "
                                                                      + "(select sum(v.DIASMORACAL) from cred_garantias_fiduciarias f, cred_creditos c, cred_tabla_amortiza_variable v "
                                                                      + "where  numero_id=s.mcli_numero_id "
                                                                      + "and f.numero_credito=c.numero_credito "
                                                                      + "and f.numero_credito=v.numero_credito "
                                                                      + "and c.estado_cred in ('L') "
                                                                      + "and v.estadocal='P')"
                                                              + "from socios s where codigo_socio = " + txtCodSocio.Text + ")", out sError));


                                if (dsCredIndMora.Tables[0].Rows.Count != 0)
                                {
                                    sDiasMora = dsCredIndMora.Tables[0].Rows[0][0].ToString().Trim();
                                }

                                if (int.Parse(sDiasMora) > 0)
                                {
                                    //OKMessageBox1.ShowMessage("El socio mantiene obligaciones indirectas vencidas con nuestra Institución.", "CREDITO");
                                    sMensaje = "El socio mantiene obligaciones indirectas vencidas con nuestra Institución.";
                                }
                                else
                                {
                                    sMensajeCredito = ", quien a la fecha se encuentra al día en sus obligaciones Directas e Indirectas, con nuestra Institución.";
                                }
                            }

                        }
                    }
                    else
                    {
                        //OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : DATOS CUENTA ACTIVA CREDITO");
                        sMensaje = sPV_Error;
                    }
                }
                else
                {
                    //OKMessageBox1.ShowMessage(sError, "ERROR : DATOS CUENTA ACTIVA CREDITO");
                    sMensaje = sError;
                }
            }
            catch (Exception ex)
            {
                //OKMessageBox1.ShowMessage("" + ex, "Exception : DATOS CUENTA ACTIVA CREDITO");
                sMensaje = " " + ex;
            }
        }
    }
    protected void cmbTipoCertificado_SelectedIndexChanged(object sender, EventArgs e)
    {

    }


    protected void btnDocumentos_Click(object sender, EventArgs e)
    {
        if (txtCodSocio.Text.Length != 0)
        {
            string sActiva = "A";
            IframeDOCUFIN.Attributes["src"] = "~/Documentologia/DocumentacionLectura.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + txtCodSocio.Text + "&NUMERO_OPERACION=" + txtCodSocio.Text + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + "0";
            ModalPopupExtender_DOCUFIN.Show();
        }
        else
        {
            OKMessageBox1.ShowMessage("No se puede cargar la documentación porque no existe el código del socio.");
        }
    }
}
