using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de clsUtilsTC
/// </summary>
public class clsUtilsTC
{
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
    public clsUtilsTC()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

    public List<string> getFechasPagoTC(int plazo)
    {
        List<string> fechas = new List<string>();

        try
        {
            //---Consumo WS para obtener las fechas de pago por el numero de PLAZO
            var apiCrea = new clsCallApiCrea();
            string usuario = ConfigurationManager.AppSettings["usrAppApiCrea"];
            string rol = ConfigurationManager.AppSettings["rolUsrAppApiCrea"];
            string token = apiCrea.getTokenUsrApplication(usuario, rol);
            if (token == null)
            {
                log.Info(String.Format("Error al obtener el token del usuario de aplicacion {0} \n", usuario));
                return null;
            }

            string sURL = apiCrea.getURL("ServiciosTCService.svc/obtieneFechasPago/plazo/" + plazo.ToString());
            var jsonResp = new clsRespuestasJSON();
            var fechasJson = apiCrea.ConsultMethodGet<clsFechasPagoPlazoJSON>(token, sURL, "", "0");

            if (fechasJson.sRespuesta.CodigoError == "0")
            {
                List<Payload> fechasList = fechasJson.sPayload;
                for (int i = 0; i < fechasList.Count; i++)
                {
                    fechas.Add(fechasList[i].fecha);
                }
            }
            else
            {
                log.Info(fechasJson.sRespuesta.DescripcionError);
                return null;
            }
        }
        catch (Exception ex)
        {
            log.Error("Exception Fechas Pago: " + ex.ToString());
        }

        return fechas;
    }

    protected string getFormatNumber(int dato)
    {
        string formatDato = "";
        if (dato <= 9)
        {
            formatDato = "0" + dato.ToString();
        }
        else
        {
            formatDato = dato.ToString();
        }
        return formatDato;
    }

    /**
     * Metodo burbuja que ordena los plazos que devuelva el BACK APP
     */
    public List<PlazoDiferido> BubbleSortAmountDif(List<PlazoDiferido> items)
    {
        int n = items.Count;
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                // Compara las descripciones como números
                if (int.Parse(items[j].descripcion) > int.Parse(items[j + 1].descripcion))
                {
                    // Intercambia los elementos
                    PlazoDiferido temp = items[j];
                    items[j] = items[j + 1];
                    items[j + 1] = temp;
                }
            }
        }
        return items; // Retornar la lista ordenada
    }
}