using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Compras_PopupPruebas : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            /*pnlImagen.Visible = false;
            pnlPDF.Visible = false;*/

            lblNumeroFactura.Text = Request["sNumeroFactura"];
            lblCodigoProveedor.Text = Request["sCodigoProveedor"];
            lblNombreProveedor.Text = Request["sNombreProveedor"];
            lblCodigoEstadoFact.Text = Request["sEstadoFactura"];
            /*lblDescripEstadoFact.Text = Request.QueryString["sDescripEstadoFactura"];
            lblActivaEdicion.Text = Request.QueryString["ActivaEdicion"];*/
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        OKMessageBox1.ShowMessage("OK");
    }
}