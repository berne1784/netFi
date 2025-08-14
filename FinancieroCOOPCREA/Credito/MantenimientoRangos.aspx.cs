using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using CapaDeValidacion;
//27/04/2015
public partial class Credito_MantenimientoRangos : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "MantenimientoRangos";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CargarParGenRangos();
            CargarDetParGeneralesRango();
            txtBuscarParametro.Focus();            
        }

    }
/************************************************************************************************************
* ****************************FUNCION PARA CARGAR LOS PARAMETROS GENERALES RANGO*****************************
* **********************************************************************************************************/
    private void CargarParGenRangos()
    {
        try
        {

            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarParGeneralesRango(txtBuscarParametro.Text.ToUpper(), out sError);
            gvParamGene.DataSource = dt.Tables[0];
            gvParamGene.DataBind();

            if (dt.Tables[0].Rows.Count != 0)
            {
                gvParDetalle.Visible = true;
            }
            else
            {
                gvParDetalle.Visible = false;
            }


            lblCodigo.Text = dt.Tables[0].Rows[0]["CODIGO_PARAMETRO"].ToString();


        }
        catch (Exception ee)
        {
           // lblMensaje.Text = ee.Message + "   " + sError;
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR PARAMETROS GENERALES RANGO", "" + ee, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensaje.Text = "MENSAJE AUDI:" + sMensajeAUDI + " Exception : CARGAR PARAMETROS GENERALES RANGO " + ee.Message + "   " + sError;
                return;
            }
            else
            {
                lblMensaje.Text = "MENSAJE ERROR AUDI:" + sMensajeErrorAUDI + " ETIQUETA AUDI : " + sEtiquetaAUDI;

                return;
            }
        }
 
    }
/********************************************************************************************************************
 * ******************************************************************************************************************/


    
/************************************************************************************************************
* ****************************FUNCION PARA CARGAR DETALLES DE PARAMETROS GENERALES RANGO****************************
* **********************************************************************************************************/
    private void CargarDetParGeneralesRango()
    {
        try
        {
            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDetParGeneralesRango(lblCodigo.Text, "", out sError);
            gvParDetalle.DataSource = dt.Tables[0];
            gvParDetalle.DataBind();



        }
        catch (Exception ee)
        {
            //lblMensaje.Text = ee.Message + "   " + sError;
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DETALLES GENERALES RANGO", ""+ee, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensaje.Text = "MENSAJE AUDI:" + sMensajeAUDI + " Exception : CARGAR DETALLE GENERALES RANGO " + ee.Message + "   " + sError;
                return;
            }
            else
            {
                lblMensaje.Text = "MENSAJE ERROR AUDI:" + sMensajeErrorAUDI + " ETIQUETA AUDI : " + sEtiquetaAUDI;

                return;
            }
        }


    }
/********************************************************************************************************************
* ******************************************************************************************************************/






/***************************************************************************************************************
**********************************FUNCION PARA GRABAR LOS PARAMETROS CABECERA RANGO*****************************
***************************************************************************************************************/
    private void GrabarParamGeneralesRango()
    {
        if (txtCodParGenRango.Text.Length != 0 && txtDesParGenRango.Text.Length != 0)
        {
            objUsario objUse = (objUsario)Session["usuarios"];


            string sMensaje;
            if ((new clsInformacion((objGeneral)Session["servidor"])).ParametrosCabGeneralesRango(lblAccion.Text, lblOpcion.Text, txtCodParGenRango.Text, txtDesParGenRango.Text.ToUpper(),
                                                                    objUse.SCodigoUser, out sMensaje, out sError))
            {
                if (sError.Trim().Length == 0)
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Green;
                    lblMensaje.Text = sMensaje;

                    txtCodParGenRango.Enabled = false;
                    txtDesParGenRango.Enabled = false;
                    ibGuarda.Enabled = false;
                    ibBorra.Enabled = false;
                }
                else
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    //lblMensaje.Text = sError;
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CABECERA GENERALES RANGO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        lblMensaje.Text = "MENSAJE AUDI:" + sMensajeAUDI + " ERROR : CABECERA GENERALES RANGO" + sError;
                        return;
                    }
                    else
                    {
                        lblMensaje.Text = "MENSAJE ERROR AUDI:" + sMensajeErrorAUDI + " ETIQUETA AUDI : " + sEtiquetaAUDI;

                        return;
                    }

                }

            }
        }
        else
        {
            lblMensaje.ForeColor = System.Drawing.Color.Red;
            lblMensaje.Text = "TIENE QUE LLENAR LOS CAMPOS DE--CODIGO-- Y --DESCRIPCION--...";

        }

    }
/***************************************************************************************************************
***************************************************************************************************************/



/***************************************************************************************************************
**********************************FUNCION PARA GRABAR LOS PARAMETROS DETALLE RANGO*****************************
***************************************************************************************************************/
    private void GrabarParametrosDetalleRango()
    {
        if (txtCodParDetRango.Text.Length != 0 && txtDesParDetRango.Text.Length != 0)
        {
            objUsario objUse = (objUsario)Session["usuarios"];

            string sMensaje;
            if ((new clsInformacion((objGeneral)Session["servidor"])).ParametrosDetGeneralesRango(lblAccionDet.Text, lblOpcionDet.Text, lblCodigo.Text, txtCodParDetRango.Text, txtDesParDetRango.Text.ToUpper(),
                                                                        txtLimInf.Text,txtLimSup.Text,txtDatoAdicional.Text.ToUpper(),objUse.SCodigoUser, out sMensaje, out sError))
            {
                if (sError.Trim().Length == 0)
                {
                    lblMenDetalle.ForeColor = System.Drawing.Color.Green;
                    lblMenDetalle.Text = sMensaje;

                    //ibGuarda1.Enabled = false;

                    txtCodParDetRango.Enabled = false;
                    txtDesParDetRango.Enabled = false;
                    txtLimInf.Enabled = false;
                    txtLimSup.Enabled = false;
                    txtDatoAdicional.Enabled = false;

                    ibGuarda1.Enabled = false;
                    ibBorra1.Enabled = false;

                }
                else
                {
                    lblMenDetalle.ForeColor = System.Drawing.Color.Red;
                    //lblMenDetalle.Text = sError;
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DETALLES GENERALES RANGO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        lblMenDetalle.Text = "MENSAJE AUDI:" + sMensajeAUDI + " ERROR : DETALLE GENERALES RANGO" + sError;
                        return;
                    }
                    else
                    {
                        lblMenDetalle.Text = "MENSAJE ERROR AUDI:" + sMensajeErrorAUDI + " ETIQUETA AUDI : " + sEtiquetaAUDI;

                        return;
                    }

                }

            }

        }
        else
        {

            lblMenDetalle.ForeColor = System.Drawing.Color.Red;
            lblMenDetalle.Text = "TIENE QUE LLENAR LOS CAMPOS DE--CODIGO-- Y --DESCRIPCION--...";
        }

    }

/***************************************************************************************************************
***************************************************************************************************************/



    protected void gvParamGene_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvParamGene.PageIndex = e.NewPageIndex;
        CargarParGenRangos();
    }
    protected void gvParamGene_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblOpcion.Text = null;
        lblAccion.Text = null;
        lblMensaje.Text = null;
        lblMenDetalle.Text = null;
        gvParamGene.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;
        lblCodigo.Text = gvParamGene.SelectedRow.Cells[0].Text;
        txtCodParGenRango.Text = gvParamGene.SelectedRow.Cells[0].Text;
        txtDesParGenRango.Text = gvParamGene.SelectedRow.Cells[1].Text;

        txtCodParGenRango.Enabled = true;
        txtDesParGenRango.Enabled = true;
        ibBorra.Enabled = true;
        ibGuarda.Enabled = true;

        txtCodParDetRango.Text = null;
        txtDesParDetRango.Text = null;
        txtLimInf.Text = null;
        txtLimSup.Text = null;
        txtDatoAdicional.Text = null;

        txtCodParDetRango.Enabled = false;        
        txtDesParDetRango.Enabled = false;
        txtLimInf.Enabled = false;
        txtLimSup.Enabled = false;
        txtDatoAdicional.Enabled = false;

        ibGuarda1.Enabled = false;
        ibBorra1.Enabled = false;
        CargarDetParGeneralesRango();
    }
    protected void ibNuevo_Click(object sender, ImageClickEventArgs e)
    {
        lblOpcion.Text = "NUEVO";

        txtCodParGenRango.Enabled = true;
        txtDesParGenRango.Enabled = true;
        ibGuarda.Enabled = true;
        ibBorra.Enabled = true;

        txtCodParGenRango.Text = null;
        txtDesParGenRango.Text = null;
        lblMensaje.Text = null;
        txtCodParGenRango.Focus();
    }
    protected void ibGuarda_Click(object sender, ImageClickEventArgs e)
    {
        lblAccion.Text = "GRABAR";
        GrabarParamGeneralesRango();
        CargarParGenRangos();
    }
    protected void ibBorra_Click(object sender, ImageClickEventArgs e)
    {
        if (txtCodParGenRango.Text.Length != 0 && txtDesParGenRango.Text.Length != 0)
        {
            lblOpcion.Text = null;
            lblAccion.Text = "ELIMINA";
            GrabarParamGeneralesRango();
            CargarParGenRangos();

            txtCodParGenRango.Enabled = false;
            txtDesParGenRango.Enabled = false;
            ibGuarda.Enabled = false;
            ibBorra.Enabled = false;

            txtCodParGenRango.Text = null;
            txtDesParGenRango.Text = null;
        }
        else
        {
            lblMensaje.ForeColor = System.Drawing.Color.Red;
            lblMensaje.Text = "NO SE HA SELECCIONADO NINGUN DATO PARA LA ELIMINACION...";
        }

    }
    protected void ibNuevo1_Click(object sender, ImageClickEventArgs e)
    {
        lblOpcionDet.Text = "NUEVO";

        ibGuarda1.Enabled = true;
        ibBorra1.Enabled = true;
        txtCodParDetRango.Enabled = true;
        txtDesParDetRango.Enabled = true;
        txtLimInf.Enabled = true;
        txtLimSup.Enabled = true;
        txtDatoAdicional.Enabled = true;

        txtCodParDetRango.Text = null;
        txtDesParDetRango.Text = null;
        txtLimInf.Text = null;
        txtLimSup.Text = null;
        txtDatoAdicional.Text = null;

        lblMenDetalle.Text = null;

        txtCodParDetRango.Focus();
    }
    protected void ibGuarda1_Click(object sender, ImageClickEventArgs e)
    {
        lblAccionDet.Text = "GRABAR";
        GrabarParametrosDetalleRango();
        CargarDetParGeneralesRango();
    }
    protected void ibBorra1_Click(object sender, ImageClickEventArgs e)
    {
        if (txtCodParDetRango.Text.Length != 0 && txtDesParDetRango.Text.Length != 0)
        {
            lblOpcionDet.Text = null;
            lblAccionDet.Text = "ELIMINA";
            GrabarParametrosDetalleRango();
            CargarDetParGeneralesRango();

            txtCodParDetRango.Enabled = false;
            txtDesParDetRango.Enabled = false;
            txtLimInf.Enabled = false;
            txtLimSup.Enabled = false;
            txtDatoAdicional.Enabled = false;
            
            ibGuarda1.Enabled = false;
            ibBorra1.Enabled = false;

            txtCodParDetRango.Text = null;
            txtDesParDetRango.Text = null;
            txtLimInf.Text = null;
            txtLimSup.Text = null;
            txtDatoAdicional.Text = null;

        }
        else
        {
            lblMenDetalle.ForeColor = System.Drawing.Color.Red;
            lblMenDetalle.Text = "NO SE HA SELECCIONADO NINGUN DATO PARA LA ELIMINACION...";
        }
    }
    protected void gvParDetalle_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvParDetalle.PageIndex = e.NewPageIndex;
        CargarDetParGeneralesRango();
    }
    protected void gvParDetalle_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblAccionDet.Text = null;
        lblOpcionDet.Text = null;
        lblMenDetalle.Text = null;

        gvParDetalle.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;
        txtCodParDetRango.Text = gvParDetalle.SelectedRow.Cells[1].Text;
        txtDesParDetRango.Text = gvParDetalle.SelectedRow.Cells[2].Text;
        txtLimInf.Text = gvParDetalle.SelectedRow.Cells[3].Text;
        txtLimSup.Text = gvParDetalle.SelectedRow.Cells[4].Text;
        txtDatoAdicional.Text = gvParDetalle.SelectedRow.Cells[5].Text;

        txtCodParDetRango.Enabled = true;
        txtDesParDetRango.Enabled = true;
        txtLimInf.Enabled = true;
        txtLimSup.Enabled = true;
        txtDatoAdicional.Enabled = true;

        ibGuarda1.Enabled = true;
        ibBorra1.Enabled = true;
    }
    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        CargarParGenRangos();
    }
    protected void txtBuscarParametro_TextChanged(object sender, EventArgs e)
    {
        CargarParGenRangos();
    }
}