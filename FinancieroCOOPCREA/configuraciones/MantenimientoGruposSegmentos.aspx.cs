using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDatosDAL;
using CapaDeDatosSeguridades;

public partial class configuraciones_MantenimientoGruposSegmentos : System.Web.UI.Page
{
    string sPVError, sError;
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        if (!IsPostBack)
        {
            ListGruposSeg();

            lblCodigoOpcion.Text = "H15_MAN_GRUPOS_SEGMENTOS";
            lblDescripcionOpcion.Text = "Mantenimiento de Grupos Segmentos";
        }
    }

    public void Auditoria(string sCodOpcion, string sDescripOpcioc, string sAccion)
    {
        try
        {
            if ((new clsAuditoria((objGeneral)Session["servidor"])).GuardarAuditoria(((objUsario)Session["usuarios"]).SCodigoUser, sCodOpcion, sDescripOpcioc,
                                                                                                        sAccion, ((objUsario)Session["usuarios"]).SNombreMaquina, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : AUDITORIA");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : AUDITORIA");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : AUDITORIA");
        }
    }

    void ListGruposSeg()
    {
        try
        {
            DataSet dt = (new clsProductosColocaciones((objGeneral)Session["servidor"])).ListaGruposSegmento(out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    grdGruposSegmentos.DataSource = dt.Tables[0];
                    grdGruposSegmentos.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR GRUPOS");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : LISTAR GRUPOS");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR GRUPOS");
        }
    }

    void SeleccionarROL()
    {
        for (int i = 0; i < grdGruposSegmentos.Rows.Count; i++)
        {
            if (((Label)grdGruposSegmentos.Rows[i].FindControl("lblCodGrupoGRDGRUPSEG")).Text == txtCodigoG.Text)
            {
                grdGruposSegmentos.Rows[i].BackColor = System.Drawing.Color.Yellow;
                return;
            }
        }
    }

    void GuardarCabeceraContaTransaccionOT()
    {
        if (txtCodigoG.Text.Length != 0 && txtDescripcionG.Text.Length != 0 && txtDiasDecVen.Text.Length != 0 && txtCodSuper.Text.Length != 0)
        {
            try
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                string sPVError, Mensaje;
                if ((new clsProductosColocaciones(objGen)).GuardarGruposSegmentos(lblAccion.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, txtCodigoG.Text,
                                                                              txtDescripcionG.Text, txtDiasDecVen.Text, txtCodSuper.Text, out Mensaje, out sPVError, out sError))
                {
                    if (sPVError.Length == 0)
                    {
                        if (lblAccion.Text == "")
                        {
                            Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "GRABAR_MANT_GRUPOS_SEGMENTOS");
                        }
                        else
                        {
                            Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR_MANT_GRUPOS_SEGMENTOS");
                        }

                        OKMessageBox1.ShowMessage(Mensaje);
                        ListGruposSeg();
                        SeleccionarROL();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : GUARDAR GRUPOS");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : GUARDAR GRUPOS");
                }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : GUARDAR GRUPOS");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Los Datos no Estan Completos...");
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        if (lblElimina.Text == "1")
        {
            lblAccion.Text = null;
            lblAccion.Text = "ELIMINAR";
            GuardarCabeceraContaTransaccionOT();
            ImgBtnNuevo_Click(null, null);
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Seleccionar un Grupo para la Eliminación...");
        }
    }
    protected void ImgBtnNuevo_Click(object sender, ImageClickEventArgs e)
    {
        txtCodigoG.Text = null;
        txtDescripcionG.Text = null;
        txtDiasDecVen.Text = null;
        txtCodSuper.Text = null;
        lblAccion.Text = null;
        lblElimina.Text = null;
    }
    protected void ImgBtnGuardar_Click(object sender, ImageClickEventArgs e)
    {
        lblAccion.Text = null;
        lblAccion.Text = "GRABAR";
        GuardarCabeceraContaTransaccionOT();
        lblElimina.Text = "1";
    }
    protected void ImgBtnEliminar_Click(object sender, ImageClickEventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta Seguro de **ELIMINAR** el Grupo?" +
            "<table border=" + "1px" + ">" +
                   "<tr>" +
                       "<td>" +
                           "Codigo" +
                       "</td>" +
                       "<td>" +
                           "Descripción" +
                       "</td>" +
                   "</tr>" +

                   "<tr>" +
                       "<td>" +
                           txtCodigoG.Text +
                       "</td>" +
                       "<td>" +
                           txtDescripcionG.Text +
                       "</td>" +
                   "</tr>" +
                   "</table>");

    }
    protected void grdGruposSegmentos_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblElimina.Text = null;

            txtCodigoG.Text = ((Label)grdGruposSegmentos.SelectedRow.FindControl("lblCodGrupoGRDGRUPSEG")).Text;
            txtDescripcionG.Text = ((Label)grdGruposSegmentos.SelectedRow.FindControl("lblDesGRDGRUPSEG")).Text;
            txtDiasDecVen.Text = ((Label)grdGruposSegmentos.SelectedRow.FindControl("lblDiasDecVEnGRDGRUPSEG")).Text;
            txtCodSuper.Text = ((Label)grdGruposSegmentos.SelectedRow.FindControl("lblCodSuperGRDGRUPSEG")).Text;

            lblElimina.Text = "1";
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR GRUPOS");
        }
    }
}