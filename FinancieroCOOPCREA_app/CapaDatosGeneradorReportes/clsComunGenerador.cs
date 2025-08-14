using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Collections;

namespace CapaDatosGeneradorReportes
{
    public class clsComunGenerador
    {

        public string DevolverMes(int iMes)
        {
            string sD = "";
            switch (iMes)
            {
                case 1:
                    sD = "Enero";
                    break;
                case 2:
                    sD = "Febrero";
                    break;
                case 3:
                    sD = "Marzo";
                    break;
                case 4:
                    sD = "Abril";
                    break;
                case 5:
                    sD = "Mayo";
                    break;
                case 6:
                    sD = "Junio";
                    break;
                case 7:
                    sD = "Julio";
                    break;
                case 8:
                    sD = "Agosto";
                    break;
                case 9:
                    sD = "Septiembre";
                    break;
                case 10:
                    sD = "Octubre";
                    break;
                case 11:
                    sD = "Noviembre";
                    break;
                case 12:
                    sD = "Diciembre";
                    break;
            }
            return sD;
        }

        public string DevolverValores(string sValor)
        {
             string sD = "";
             //switch (sValor)
             //{
             //    case "&codPeriodo&":
             //        sD = clsVariables.Obj.SPeriodo;
             //        break;
             //    case "&codEmpresa&":
             //        sD = clsVariables.Obj.SCodEmpresa;
             //        break;
             //}
             return sD;
        }

        public string RemplazarValores(string sTexto)
        {
            string sDev = sTexto;
            int iPosI = -1, iPosF = -1;
            while (true)
            {
                iPosI = sTexto.IndexOf("&", iPosF + 1);
                if (iPosI == -1)
                    break;
                else
                {
                    iPosF = sTexto.IndexOf("&", iPosI + 1);
                    if (iPosF == -1)
                        break;
                    else
                    {
                        string sCad = DevolverValores(sTexto.Substring(iPosI, iPosF - iPosI + 1));
                        if (sCad.Length > 0)
                            sDev = sDev.Replace(sTexto.Substring(iPosI, iPosF - iPosI + 1), sCad);
                    }
                }
            }
            return sDev;
        }
        
        public Boolean RestriccionesSentencias(string SQL, ArrayList arr)
        {
            for (int i = 0; i < arr.Count; i++)
            {
                if (SQL.IndexOf(arr[i].ToString()) != -1)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
