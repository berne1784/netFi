using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeValidacion;

public partial class ReimpresionLicitud : System.Web.UI.Page
{
    string PV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ReimpresionLicitud";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            optOpcion.SelectedValue = "F";
            optOpcion_SelectedIndexChanged(null, null);
            CalculaFecha();
            ListaDatosLicitud();
        }
    }
    void ListaDatosLicitud()
    {
        try
        {
            if (optOpcion.SelectedValue == "F")
            {
                DateTime FI, FF, date;

                if (!DateTime.TryParseExact(txtFechaFactInicio.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                   System.Globalization.DateTimeStyles.None, out date) || !DateTime.TryParseExact(txtFechaFactFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                   System.Globalization.DateTimeStyles.None, out date))
                {
                    OKMessageBox1.ShowMessage("Una de la Fechas no tiene el Formato Correcto...(dd/MM/yyyy)");
                    return;
                }

                FI = Convert.ToDateTime(txtFechaFactInicio.Text);
                FF = Convert.ToDateTime(txtFechaFactFinal.Text);
                txtCodSocio.Text = "0";

                if (txtFechaFactInicio.Text.Length == 0 && txtFechaFactFinal.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Incial y la Fecha Final...");
                    return;
                }
                if (FI > FF)
                {
                    OKMessageBox1.ShowMessage("La Fecha Incial es Mayor a la Fecha Final...");
                    return;
                }

               
            }
            if (optOpcion.SelectedValue == "S")
            {
                if (txtCodSocio.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que Ingresar el Código del Socio...");
                    return;
                }
                txtFechaFactInicio.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
                txtFechaFactFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            }
            DataSet dt = (new clsTransaccion((objGeneral)Session["servidor"])).ListaLicitud(txtCodSocio.Text, txtFechaFactInicio.Text, txtFechaFactFinal.Text,
                                                                                            optOpcion.SelectedValue, out PV_Error, out sError);
            if (sError.Length == 0)
            {
                if (PV_Error.Length == 0)
                {
                    grdLicitud.DataSource = dt.Tables[0];
                    grdLicitud.DataBind();
                    
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS LICITUD", PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR DATOS LICITUD");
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
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS LICITUD", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS LICITUD");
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
        catch (Exception ex)
        {
       
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS LICITUD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS LICITUD");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void DatosSocio()
    {
        try
        {
            if (txtCodSocio.Text.Length != 0)
            {
                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("   select * from socios where codigo_socio =" + txtCodSocio.Text, out sError));
                if (sError.Length == 0)
                {
                    if (d1.Tables[0].Rows.Count != 0)
                    {
                        cmdBuscar.Enabled = true;
                        txtNomSocio.Text = d1.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString() + " " + d1.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString() + " " + d1.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString();
                        ListaDatosLicitud();
                    }
                    else
                    {
                        cmdBuscar.Enabled = false;
                        txtNomSocio.Text = null;
                        OKMessageBox1.ShowMessage("El Código Ingresado no pertenece a Ningun Socio de la Cooperativa...");
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS DEL SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS DEL SOCIO");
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
                OKMessageBox1.ShowMessage("Tiene que Ingresar el Código del Socio...");
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS DEL SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS DEL SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    void CalculaFecha()
    {
        try
        {
            txtFechaFactFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            DateTime fecha2 = Convert.ToDateTime(txtFechaFactFinal.Text);
            string fecha = fecha2.AddDays(-int.Parse("15")).ToString("dd/MM/yyyy");
            txtFechaFactInicio.Text = fecha;
        }
        catch (Exception ex)
        {
         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CALCULA FECHAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CALCULA FECHAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void cmdBuscar_Click(object sender, EventArgs e)
    {
        ListaDatosLicitud();
    }

    protected void txtCodSocio_TextChanged(object sender, EventArgs e)
    {
        DatosSocio();
    }
    protected void optOpcion_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (optOpcion.SelectedValue == "S")
        {
            txtCodSocio.Visible = true;
            txtNomSocio.Visible = true;
            lblEtiSocio.Visible=true;

            txtCodSocio.Text = null;
            txtNomSocio.Text = null;

            lblEtiFecIni.Visible = false;
            lblEtiFecFin.Visible = false;
            txtFechaFactInicio.Visible = false;
            txtFechaFactFinal.Visible = false;
            Image1.Visible = false;
            Image3.Visible = false;

            txtFechaFactInicio.Focus();
        }
        else
        {
            txtCodSocio.Text = null;
            txtNomSocio.Text = null;
            txtFechaFactInicio.Text = null;
            txtFechaFactFinal.Text = null;

            lblEtiSocio.Visible = false;
            txtCodSocio.Visible = false;
            txtNomSocio.Visible = false;

            lblEtiFecIni.Visible = true;
            lblEtiFecFin.Visible = true;
            txtFechaFactInicio.Visible = true;
            txtFechaFactFinal.Visible = true;
            Image1.Visible = true;
            Image3.Visible = true;

            

           

            txtCodSocio.Focus();
        }
    }
    protected void grdLicitud_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string sNumCuenta, sCodProducto, sSecuencia, sDescripcion, sFechaImpresion, sSaldoTransa;

            sNumCuenta = ((Label)grdLicitud.SelectedRow.FindControl("lblNumCuentaGRD")).Text;
            sCodProducto = ((Label)grdLicitud.SelectedRow.FindControl("lblCodProdGRD")).Text;
            sSecuencia = ((Label)grdLicitud.SelectedRow.FindControl("lblSecuenciaGRD")).Text;
          //  sDescripcion = ((Label)grdLicitud.SelectedRow.FindControl("lblTipoGRD")).Text;
            sFechaImpresion = ((Label)grdLicitud.SelectedRow.FindControl("lblFecImpGRD")).Text;
            sSaldoTransa = ((Label)grdLicitud.SelectedRow.FindControl("lblSaldoGRD")).Text;

            //string url = "Impresiones/LicitudReimprime.aspx?sNumC=" + sNumCuenta + "&sProd=" + sCodProducto + "&sSecuencia=" + sSecuencia + "&sDescripcion=" + sDescripcion + "&sCodSocio=" + txtCodSocio.Text + "&sFechaImp=" + sFechaImpresion + "&sSaldoTransa=" + sSaldoTransa;
            string url = "Impresiones/LicitudReimprime.aspx?sNumC=" + sNumCuenta + "&sProd=" + sCodProducto + "&sSecuencia=" + sSecuencia + "&sCodSocio=" + txtCodSocio.Text + "&sFechaImp=" + sFechaImpresion + "&sSaldoTransa=" + sSaldoTransa;
            Iframe1.Attributes["src"] = url;
            ModalPopupExtender4.Show();
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR DATOS LICITUD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR DATOS LICITUD");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void txtFechaFactFinal_TextChanged(object sender, EventArgs e)
    {
        ListaDatosLicitud();
    }
}