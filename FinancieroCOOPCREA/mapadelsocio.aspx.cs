using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Subgurim.Controles;

public partial class prueba1 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            try
            {
                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "CARGAR MAPA", "CargarDatos();", true);
            }
            catch (Exception ex)
            {

            }
        }
    }

    protected void btnVermapa_Click(object sender, EventArgs e)
    {
        string sLat = Request["lat"].ToString();
        //sLat = sLat.Replace(".", ",");
        string sLng = Request["lng"].ToString();
        //sLng = sLng.Replace(".", ",");
        string sNombre = Request["nombre"].ToString();
        string sDireccionPri = Request["sDireccionPri"].ToString();
        string sDireccionSeg = Request["sDireccionSeg"].ToString();
        string sNumCasa = Request["sNumCasa"].ToString();
        string direccion = sDireccionPri + " " + sDireccionSeg + " " + sNumCasa;
        double dLat = 0;

        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "VER MAPA", "marcarUbicacion('" + sLat + "','" + sLng + "','" + sNombre + "','" + direccion + "');", true);
    }
}