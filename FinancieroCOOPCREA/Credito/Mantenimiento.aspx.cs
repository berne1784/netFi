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

public partial class Incorporar_Mantenimiento : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "Mantenimiento";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CargarParGenerales();
            CargarDetParGenerales();
            txtBuscaParametro.Focus();         
        }
        
    }
    //12/03/2015
    /*//////////////////////////////////////////////////////////////////////////////////////////////////////
     //////////////////////////////////////////////////////////////////////////////////////////////////////
     //////////////////////////////////////CODIGO PARA GRABAR LOS PARAMETROS CABECERA/////////////////////////////////////
     ///////////////////////////////////////////////////////////////////////////////////////////////////*/
    private void GrabarParamGenerales()
    {
        if (txtCodParamGen.Text.Length != 0 && txtDescripParamGene.Text.Length != 0)
        {
            //lblMensaje.Text = "DATOS CORRECTOS...";
            //lblAccion.Text = "GRABAR";
            objUsario objUse = (objUsario)Session["usuarios"];
            

             string sMensaje;          
            if ((new clsInformacion((objGeneral)Session["servidor"])).ParametrosCabGenerales(lblAccion.Text, lblOpcion.Text,txtCodParamGen.Text, txtDescripParamGene.Text,
                                                                    objUse.SCodigoUser, out sMensaje, out sError))
            {
                if (sError.Trim().Length == 0)
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Green;
                    lblMensaje.Text = sMensaje;

                    txtCodParamGen.Enabled = false;
                    txtDescripParamGene.Enabled = false;
                    ibGuarda.Enabled = false;
                    ibBorra.Enabled = false;
                }
                else
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    //lblMensaje.Text = sError;
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CABECERA GENERALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        lblMensaje.Text = "MENSAJE AUDI:" + sMensajeAUDI + " ERROR : CABECERA GENERALES " + sError;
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
/*///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
 ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////*/





/*/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
 /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
 /////////////////////////////////CODIGO PARA GRABAR LOS PARAMETROS DETALLE//////////////////////////////////////////////////////////
 ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////*/
    private void GrabarParametrosDetalle()
    {
        //lblCodParGen.Text = "8";
        
        if (txtCodParDet.Text.Length != 0 && txtDesParDet.Text.Length != 0)
        {
            //lblMenDetalle.Text = "DATOS CORRECTOS....";

            //lblAccionDet.Text = "GRABAR";
            objUsario objUse = (objUsario)Session["usuarios"];

            string sMensaje;
            if ((new clsInformacion((objGeneral)Session["servidor"])).ParametrosDetGenerales(lblAccionDet.Text, lblOpcionDet.Text,lblCodigo.Text ,txtCodParDet.Text,txtDesParDet.Text,
                                                                    objUse.SCodigoUser, out sMensaje, out sError))
            {
                if (sError.Trim().Length == 0)
                {
                    lblMenDetalle.ForeColor = System.Drawing.Color.Green;
                    lblMenDetalle.Text = sMensaje;

                    //ibGuarda1.Enabled = false;

                    txtCodParDet.Enabled = false;
                    txtDesParDet.Enabled = false; ;
                    ibGuarda1.Enabled = false;
                    ibBorra1.Enabled = false;
        
                }
                else
                {
                    lblMenDetalle.ForeColor = System.Drawing.Color.Red;
                    //lblMenDetalle.Text = sError;
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DETALLE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        lblMensaje.Text = "MENSAJE AUDI:" + sMensajeAUDI + " ERROR : CARGAR DETALLE " +  sError ;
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

            lblMenDetalle.ForeColor = System.Drawing.Color.Red;
            lblMenDetalle.Text = "TIENE QUE LLENAR LOS CAMPOS DE--CODIGO-- Y --DESCRIPCION--...";
        }
 
    }


/*/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
 /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////*/



/*/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
 /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
 /////////////////////////////CODIGO PARA CARGAR DATOS DE LOS PARAMETRO GENERALES////////////////////////////////////
 ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////*/

    private void CargarParGenerales()
    {
        try
        {
            
            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarParGenerales(txtBuscaParametro.Text, out sError);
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DETALLE", "" + ee, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensaje.Text = "MENSAJE AUDI:" + sMensajeAUDI + " Exception : CARGAR DETALLE " + ee.Message + "   " + sError; 
                return;
            }
            else
            {
                lblMensaje.Text = "MENSAJE ERROR AUDI:" + sMensajeErrorAUDI + " ETIQUETA AUDI : " + sEtiquetaAUDI;

                return;
            }
        }
 
    }



    /*///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
 ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
 /////////////////////////////CODIGO PARA CARGAR LOS DETALES DE LOS PARAMETRO GENERALES////////////////////////////////////
 /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////*/

    private void CargarDetParGenerales()
    {
        try
        {
            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDetParGenerales(lblCodigo.Text,"", out sError);
            gvParDetalle.DataSource = dt.Tables[0];
            gvParDetalle.DataBind();

            

        }
        catch (Exception ee)
        {
           // lblMensaje.Text = ee.Message + "   " + sError;
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DETALLE", ""+ee, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                lblMensaje.Text = "MENSAJE AUDI:" + sMensajeAUDI + " Exception : CARGAR DETALLE " + ee.Message + "   " + sError; 
                return;
            }
            else
            {
                lblMensaje.Text = "MENSAJE ERROR AUDI:" + sMensajeErrorAUDI + " ETIQUETA AUDI : " + sEtiquetaAUDI;

                return;
            }
        }
 
 
    }

    protected void ibNuevo_Click(object sender, ImageClickEventArgs e)
    {
        lblOpcion.Text = "NUEVO";

        txtCodParamGen.Enabled = true;
        txtDescripParamGene.Enabled = true;
        ibGuarda.Enabled = true;
        ibBorra.Enabled = true;

        txtCodParamGen.Text = null;
        txtDescripParamGene.Text = null;
        lblMensaje.Text = null;
        txtCodParamGen.Focus();
    }
    protected void ibGuarda_Click(object sender, ImageClickEventArgs e)
    {
        
        lblAccion.Text = "GRABAR";
        GrabarParamGenerales();
        CargarParGenerales();

        //gvParamGene.SelectedIndex = 3;
        //gvParamGene.SelectedIndex=gvParamGene.Rows.Count-3;


       // GridView1.Rows[e.NewEditIndex].FindControl("txtEdit").Focus();
        //gvParamGene.Rows(gvParamGene.Rows.Count - 1).Selected = true;
       
        // DataGridView1.Rows(DataGridView1.Rows.Count - 1).Selected = True
        //DataGridView1.FirstDisplayedScrollingRowIndex = DataGridView1.Rows.Count - 1

        //PageCount;
        //PageIndex
        // ibBorra.Enabled = false;
        
    }
    protected void ibBorra_Click(object sender, ImageClickEventArgs e)
    {
        if (txtCodParamGen.Text.Length != 0 && txtDescripParamGene.Text.Length!=0)
        {
            lblOpcion.Text = null;
            lblAccion.Text = "ELIMINA";
            GrabarParamGenerales();
            CargarParGenerales();

            txtCodParamGen.Enabled = false;
            txtDescripParamGene.Enabled = false;
            ibGuarda.Enabled = false;
            ibBorra.Enabled = false;

            txtCodParamGen.Text = null;
            txtDescripParamGene.Text = null;
        }
        else
        {
            lblMensaje.ForeColor = System.Drawing.Color.Red;
            lblMensaje.Text = "NO SE HA SELECCIONADO NINGUN DATO PARA LA ELIMINACION...";
        }

    }
    
    protected void ibGuarda1_Click(object sender, ImageClickEventArgs e)
    {
        lblAccionDet.Text = "GRABAR";
        GrabarParametrosDetalle();
        CargarDetParGenerales();     
    }
    protected void ibNuevo1_Click(object sender, ImageClickEventArgs e)
    {
        lblOpcionDet.Text = "NUEVO";

        ibGuarda1.Enabled = true;
        ibBorra1.Enabled = true;
        txtCodParDet.Enabled = true;
        txtDesParDet.Enabled = true;

        txtCodParDet.Text = null;
        txtDesParDet.Text = null;
        lblMenDetalle.Text = null;

        txtCodParDet.Focus();
        
    }
    protected void gvParamGene_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvParamGene.PageIndex = e.NewPageIndex;       
        CargarParGenerales();       
    }
    protected void gvParamGene_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblOpcion.Text = null;
        lblAccion.Text = null;
        lblMensaje.Text = null;
        lblMenDetalle.Text = null;
        gvParamGene.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;
        lblCodigo.Text=gvParamGene.SelectedRow.Cells[0].Text;
        txtCodParamGen.Text = gvParamGene.SelectedRow.Cells[0].Text;
        txtDescripParamGene.Text = gvParamGene.SelectedRow.Cells[1].Text;

        txtCodParamGen.Enabled = true;
        txtDescripParamGene.Enabled = true;
        ibBorra.Enabled = true;
        ibGuarda.Enabled = true;

        txtCodParDet.Text = null;
        txtCodParDet.Enabled = false;
        txtDesParDet.Text=null;
        txtDesParDet.Enabled=false;
        ibGuarda1.Enabled = false;
        ibBorra1.Enabled = false;
        CargarDetParGenerales();
    }
    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        CargarParGenerales();
        CargarDetParGenerales();
        lblMensaje.Text = null;
        lblMenDetalle.Text = null;
    }
    protected void txtBuscaParametro_TextChanged(object sender, EventArgs e)
    {
        CargarParGenerales();
        
    }
    protected void gvParDetalle_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvParDetalle.PageIndex = e.NewPageIndex;
        CargarDetParGenerales();
    }
    protected void gvParDetalle_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblAccionDet.Text = null;
        lblOpcionDet.Text = null;
        lblMenDetalle.Text = null;

        gvParDetalle.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;
        txtCodParDet.Text = gvParDetalle.SelectedRow.Cells[1].Text;
        txtDesParDet.Text = gvParDetalle.SelectedRow.Cells[2].Text;

        txtCodParDet.Enabled = true;
        txtDesParDet.Enabled = true;
        ibGuarda1.Enabled = true;
        ibBorra1.Enabled = true;

    }
    protected void ibBorra1_Click(object sender, ImageClickEventArgs e)
    {
        if (txtCodParDet.Text.Length != 0 && txtDesParDet.Text.Length != 0)
        {
            lblOpcionDet.Text = null;
            lblAccionDet.Text = "ELIMINA";
            GrabarParametrosDetalle();
            CargarDetParGenerales();

            txtCodParDet.Enabled = false;
            txtDesParDet.Enabled = false;
            ibGuarda1.Enabled = false;
            ibBorra1.Enabled = false;

            txtCodParDet.Text = null;
            txtDesParDet.Text = null;
            
        }
        else
        {
            lblMenDetalle.ForeColor = System.Drawing.Color.Red;
            lblMenDetalle.Text = "NO SE HA SELECCIONADO NINGUN DATO PARA LA ELIMINACION...";
        }

    }
}