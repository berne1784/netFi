using clsKissan_Framework4._7._2;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO.Ports;
using System.Linq;
using System.Net.Sockets;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CapaDeDatosContadoras
{
    public class clsContadoras
    { 
        public void AddInfoContadora(string ipContadora, string nombreUsuario, string usuarioIp, string comentario, out string etiqueta,out string mensajeError)
        {
            etiqueta = "";
            mensajeError = "";

            try
            {
                var tokenSource2 = new CancellationTokenSource();
                CancellationToken ct = tokenSource2.Token;
                Thread.Sleep(5000);
                var task = Task.Run(() => EquadorAPI.SetBankInformation(ipContadora, nombreUsuario, usuarioIp, System.DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), comentario), ct);

                if (!task.Wait(TimeSpan.FromSeconds(60)))
                {
                    mensajeError = "No se puede realizar la conexión.";
                    return;
                }
            }
            catch (Exception ex)
            {
                etiqueta = "Exception: CAPA ADD INFO. CONTADORA";
                mensajeError = "" + ex;
            }
        }

        public void obtenerInfoContadora(string ipContadora, out string userName, out string userIp, out string dateTime, out string commentary,out Boolean data, out string etiqueta, out string mensajeError)
        {
            userName = "";
            userIp = "";
            dateTime = "";
            commentary = "";

            etiqueta = "";
            mensajeError = "";
            data = false;   

            try
            {
                if (EquadorAPI.GetBankInformation(ipContadora))
                {
                    var info = EquadorAPI.BankInformation;

                    userName = info.username;
                    userIp = info.userip;
                    dateTime = info.datetime;
                    commentary = info.commentary;

                    data = true;
                }
                else
                {
                    data = false; 
                }
            }
            catch (Exception ex)
            {
                etiqueta = "Exception: CAPA OBTENER INFO. CONTADORA";
                mensajeError = "" + ex;
            }
        }

        public void eliminarInfoContadora(string ipContadora, out string etiqueta,out string mensajeError)
        {
            etiqueta = "";
            mensajeError = "";

            try
            {
                var tokenSource2 = new CancellationTokenSource();
                CancellationToken ct = tokenSource2.Token;

                var task = Task.Run(() => EquadorAPI.DeleteBankInformation(ipContadora), ct);
                Thread.Sleep(5000);
                if (!task.Wait(TimeSpan.FromSeconds(60)))
                {
                    mensajeError = "No se puede eliminar la sesión.";
                    return;
                }
            }
            catch (Exception ex)
            {
                etiqueta = "Exception: CAPA ELIMINAR INFO. CONTADORA";
                mensajeError = "" + ex;
            }
        }

        public void obtenerInfoTotal(string ipContadora, out DataTable dtSeries, out string machineNumber, out string serialDate, out string transacctionNumber, out string user, out string etiqueta, out string mensajeError)
        {
            etiqueta = "";
            mensajeError = "";

            dtSeries = null;
            machineNumber = "";
            serialDate = "";
            transacctionNumber = "";
            user = "";

            try
            {
                DataTable dt = new DataTable("TOTAL_BILLETES");

                dt.Columns.Add("CURRENCY");
                dt.Columns.Add("DENOMINACION");
                dt.Columns.Add("COUNT");
                dt.Columns.Add("TOTAL");

                if (EquadorAPI.CountDataRequest(ipContadora))
                {
                    var infoDataTotal = EquadorAPI.CountData;

                    machineNumber = infoDataTotal.machine_number;
                    serialDate = infoDataTotal.datetime.ToString("dd/MM/yyyy hh:mm;ss");
                    transacctionNumber = infoDataTotal.transection_number.ToString();
                    user = infoDataTotal.user.ToString();

                    foreach (EquadorAPI.Count count in infoDataTotal.dataList)
                    {
                        DataRow dw = dt.NewRow();

                        dw["CURRENCY"] = count.currency;
                        dw["DENOMINACION"] = count.denom;
                        dw["COUNT"] = count.count;
                        dw["TOTAL"] = Convert.ToString(count.denom * count.count);

                        dt.Rows.Add(dw);
                    }
                }
                else
                {
                    mensajeError = "No se puede obtener información del total de billetes.";
                }
            }
            catch (Exception ex)
            {
                etiqueta = "Exception: CAPA INFO. TOTAL BILLETES";
                mensajeError = "" + ex;
            }
        }

        public void obtenerSeries(string ipContadora, out DataTable dtSeries,out string machineNumber, out string serialDate, out string transacctionNumber, out string user, out string etiqueta, out string mensajeError)
        {
            etiqueta = "";
            mensajeError = "";

            dtSeries = null;
            machineNumber = "";
            serialDate = "";
            transacctionNumber = "";
            user = "";

            try
            {
                DataTable dt = new DataTable("SERIES");

                dt.Columns.Add("CURRENCY");
                dt.Columns.Add("DENOMINACION");
                dt.Columns.Add("SERIAL_NUMBER");

                if (EquadorAPI.SerialNoDataRequest(ipContadora))
                {
                    var infoSerialData = EquadorAPI.SerialNumberData;

                    machineNumber = infoSerialData.machine_number;
                    serialDate = infoSerialData.datetime.ToString("dd/MM/yyyy hh:mm;ss");
                    transacctionNumber = infoSerialData.transection_number.ToString();
                    user = infoSerialData.user.ToString();

                    foreach (EquadorAPI.SerialNumber serialNumber in infoSerialData.dataList)
                    {
                        DataRow dw = dt.NewRow();

                        dw["CURRENCY"] = serialNumber.currency;
                        dw["DENOMINACION"] = serialNumber.denom;
                        dw["SERIAL_NUMBER"] = serialNumber.serial_number;

                        dt.Rows.Add(dw);
                    }

                    dtSeries = dt;
                }
                else
                {
                    mensajeError = "No se tiene informacion de la serie de los billetes";
                }
            }
            catch (Exception ex)
            {
                etiqueta = "Exception: CAPA CONTADORA OBTIENE SERIE";
                mensajeError = "" + ex;
            }
        }
    }
}
