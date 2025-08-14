using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CapaWebService
{
    public class clsUserPassword
    {
        public void UsuarioContaseña(out string sUsuario, out string sContraseña)
        {
            //****PRODUCCION*****
            sUsuario = "PC02-PR-1002"; //Zrecaudacion//C02-PR-1002
            sContraseña = "r@{Nc8IFxPEKxGB";//
            return;

            //*****PRUEBAS****
            /*sUsuario = "C02-PR-1002"; //Zrecaudacion//C02-PR-1002
            sContraseña = "p0o9i8u7";//
            return;*/

            //****PRUEBAS****
            //sUsuario = "C02-PR-1002";
            //sContraseña = "09c0cR3a*";
            //return;

            //****PRUEBAS****
            /*USUARIO : C02-PR-1002
             CONTRASEÑA : p0o9i8u7*/

            //***PRODUCCION***
            /*USUARIO : PC02-PR-1002
              CONTRASEÑA : r@{Nc8IFxPEKxGB*/
        }
    }
}
