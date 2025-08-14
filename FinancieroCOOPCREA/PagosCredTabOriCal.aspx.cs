using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosCredito;
using CapaDeDatosCaja;

public partial class PagosCredTabOriCal : System.Web.UI.Page
{
    string sError;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                lblNumCred.Text = Request.QueryString["NumCredito"].ToString();
                lblNumCuota.Text = Request.QueryString["sNumCuota"].ToString();
            }
            catch (Exception ex)
            {
                OKMessageBoxPopup1.ShowMessage(""+ex,"Exception : RECUPERA DATOS");
            }

            DatosTabas();
        }
    }

    void DatosTabas()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = (new clsAnticipoCredito(objGen)).CargarTablasHistoricas(objUse.SCodigoEmp, lblNumCred.Text, lblNumCuota.Text, out sError);
            if (sError.Length == 0)
            {
                DataList1EncaTab1.DataSource = ds.Tables[0];
                DataList1EncaTab1.DataBind();

                dataListTab1.DataSource = ds.Tables[0];
                dataListTab1.DataBind();

                dataListEncaTab2.DataSource = ds.Tables[1];
                dataListEncaTab2.DataBind();

                dataListTab2.DataSource = ds.Tables[1];
                dataListTab2.DataBind();
            }
            else
            {
                OKMessageBoxPopup1.ShowMessage(sError, "ERROR : CARGAR TABLAS HISTORICAS");
            }
        }
        catch (Exception ex)
        {
            OKMessageBoxPopup1.ShowMessage("" + ex, "Exception : CARGAR TABLAS HISTORICAS");
        }
    }
}