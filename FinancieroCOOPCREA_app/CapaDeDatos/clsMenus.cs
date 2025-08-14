using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using CapaDatosObjetos;

namespace CapaDeDatos
{
    public class clsMenus : clsConectar
    {
        public clsMenus(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        public clsMenus(objGeneral obj)
            : base(obj)
        { }

        public DataSet CargarDatosMenusPrincipal(string sCodEmpresa, string sCodSucursal,
                                string sCodAgencia, string sCodigoRol, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_accesos.lstOpcionesMenuItem1", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("sCodEmpresa", OracleDbType.NVarchar2)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("sCodSucursal", OracleDbType.NVarchar2)).Value = sCodSucursal;
            myCMD.Parameters.Add(new OracleParameter("sCodAgencia", OracleDbType.NVarchar2)).Value = sCodAgencia;
            myCMD.Parameters.Add(new OracleParameter("sCodigoRol", OracleDbType.NVarchar2)).Value = sCodigoRol;
            myCMD.Parameters.Add("cur_opcionMenu_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosMenusSub(string sCodEmpresa, string sCodigoRol, string sOpcion, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_accesos.lstOpcionesSubMenu1", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("sCodEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("sCodRol", OracleDbType.NVarchar2)).Value = sCodigoRol;
            myCMD.Parameters.Add(new OracleParameter("sOpcion", OracleDbType.NVarchar2)).Value = sOpcion;
            myCMD.Parameters.Add("cur_opcionMenu_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);          
        }




    }
}
