using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatosCaja;
using CapaDatosObjetos;

public partial class Caja_LicitudFondosPendientes : System.Web.UI.Page
{
    string sError;
    protected void Page_Load(object sender, EventArgs e)
    {
        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb2_OkButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }
    }

    void ListaLicitud()
    {
        try
        {
            DataSet dt = (new clsCaja((objGeneral)Session["servidor"])).ListaLicitud(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMes.SelectedValue, txtPeriodo.Text, ((objUsario)Session["usuarios"]).SCodSuc, out sError);
            if (sError.Length == 0)
            {
                grdLicitud.DataSource = dt.Tables[0];
                grdLicitud.DataBind();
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

    void omb2_OkButtonPressed(object sender, EventArgs args)
    {
        string sEfectivo = ""; string sCheque = "";
        if (lblchecktransa.Text == "X") //X EFETIVO
        {
            sEfectivo = "S";
            sCheque = "N";
        }
        if (lblchecktransa.Text == "Y") //Y CHEQYE
        {
            sEfectivo = "N";
            sCheque = "S";
        }
        if (lblchecktransa.Text == "Z") //Z AMBOS
        {
            sEfectivo = "S";
            sCheque = "S";
        }
        if (lblchecktransa.Text.Length == 0) //SI VIENE VACIO
        {
            sEfectivo = "S";
            sCheque = "N";
        }
        string url = "../Impresiones/rptImprConcep.aspx?sNumC=" + lblCuenta.Text + "&sProd=" + lblProducto.Text + "&sMod=" + "1" + "&sCodSocio=" + lblCodSocio.Text + "&sSaldoTransa=" + lblSaldoTransa.Text + "&sConcepto=" + lblConcepto.Text + "&sCodTransa=D" + "&sEfectivo=" + sEfectivo + "&sCheque=" + sCheque;
        Iframe1.Attributes["src"] = url;
        ModalPopupExtender4.Show();
    }

    protected void grdLicitud_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        
        if (e.CommandName == "licitud")
        {
            string sPV_Error;
            lblCuenta.Text = null;
            lblProducto.Text = null;
            lblCodSocio.Text = null;
            lblSaldoTransa.Text = null;
            lblConcepto.Text = null;

            try
            {
                string sLicitud;

                for (int i = 0; i < grdLicitud.Rows.Count; i++)
                    grdLicitud.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdLicitud.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCuenta.Text = ((Label)grdLicitud.Rows[rowNum].FindControl("lblNumeroCuentaGRDLICITUD")).Text;
                lblProducto.Text = ((Label)grdLicitud.Rows[rowNum].FindControl("lblCodigoproductoGRDLICITUD")).Text;
                lblCodSocio.Text = ((Label)grdLicitud.Rows[rowNum].FindControl("lblCodigoSocioGRDLICITUD")).Text;
                lblSaldoTransa.Text = ((Label)grdLicitud.Rows[rowNum].FindControl("lblTotalAcumuladoGRDLICITUD")).Text;
                lblConcepto.Text = ((Label)grdLicitud.Rows[rowNum].FindControl("lblDescripcionConceptoGRDLICITUD")).Text;


                DataSet ds = ((new clsCaja((objGeneral)Session["servidor"])).LicitudFondos(((Label)grdLicitud.Rows[rowNum].FindControl("lblCodigoSocioGRDLICITUD")).Text, ((Label)grdLicitud.Rows[rowNum].FindControl("lblCodigoproductoGRDLICITUD")).Text, "1",
                                                                           ((Label)grdLicitud.Rows[rowNum].FindControl("lblNumeroCuentaGRDLICITUD")).Text, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                           ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                           ((objUsario)Session["usuarios"]).SCodAge, ddlMes.SelectedValue, txtPeriodo.Text, lblConcepto.Text, out sLicitud, out sPV_Error, out sError));
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        if (sLicitud == "S")
                        {
                            ListaLicitud();
                            OKMessageBox2.ShowMessage("Tiene Licitud de Fondos...");
                        }
                        else
                        {
                            ListaLicitud();
                            OKMessageBox1.ShowMessage("No tiene ninguna licitud para Imprimir...");
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sPV_Error, "MENSJAE BD : LICITUD FONDOS");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : LICITUD FONDOS");
                }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR SOCIO");
            }
        }
    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        if (txtPeriodo.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar el Periodo...");
            return;
        }

        if (ddlMes.SelectedValue.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el Código del Mes...");
            return;
        }
        ListaLicitud();
    }
}