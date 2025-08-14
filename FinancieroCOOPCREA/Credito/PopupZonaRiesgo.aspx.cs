using CapaDatosObjetos;
using CapaDeDatosCommons;
using CapaDeDatosCredito;
//using Oracle.DataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Credito_PopupZonaRiesgo : System.Web.UI.Page
{
    string sError;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            lblCodigoSocio.Text = Request["codigoSocio"].ToString();
            lblNroIdentificacion.Text = Request["identificacion"].ToString();

            clsSolicitudCredito procSolCredito = new clsSolicitudCredito((objGeneral)Session["servidor"]);
            DataSet dt = procSolCredito.GetZonaDeRiesgoSocio(lblCodigoSocio.Text, out sError);

            if (sError.Length == 0)
            {
                string mensaje;
                if (dt.Tables[0].Rows.Count > 0)
                {
                    if (String.IsNullOrWhiteSpace(dt.Tables[0].Rows[0]["NIVEL_RIESGO"].ToString()))
                    {
                        mensaje = "Socio reside en zona donde no registra riesgo.";
                    }
                    else
                    {
                        mensaje = String.Format("Socio reside en zona con nivel de riesgo {0}.", dt.Tables[0].Rows[0]["NIVEL_RIESGO"].ToString().ToUpper());
                    }

                    lblNombreSocio.Text = dt.Tables[0].Rows[0]["NOMBRES"].ToString();
                }
                else
                {
                    mensaje = String.Format("No se encontro información de zona de riesgo para el socio.");
                }
                
                lblMensaje.Text = mensaje;
            }
        }
    }
}