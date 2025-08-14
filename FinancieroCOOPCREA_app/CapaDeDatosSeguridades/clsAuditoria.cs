using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CapaDatosObjetos;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using CapaDeDatos;
using System.Data;

namespace CapaDeDatosSeguridades
{
    //*****Autor: Walter Acevedo

    public class clsAuditoria : clsConectar
    {
        public clsAuditoria(objGeneral obj)
            : base(obj)
        { }


        //24/10/2016
        //*******************MODULO Segutridades/Configuraciones
        public Boolean GuardarAuditoria(string sCodUsuario, string sCodOpcion, string sDescOpcion, string sAccion, string sMaquinaIP, 
                                        out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONF_PROCESOS_CONTABLES.P_GRABA_AUDITORIA_CONF", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_codigo_opcion", OracleDbType.NVarchar2, 200)).Value = sCodOpcion;
            myCMD.Parameters.Add(new OracleParameter("Pv_descripcion_opcion", OracleDbType.NVarchar2, 200)).Value = sDescOpcion;
            myCMD.Parameters.Add(new OracleParameter("Pv_accion", OracleDbType.NVarchar2, 200)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pv_maquina_ip", OracleDbType.NVarchar2, 200)).Value = sMaquinaIP;           

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
            }
            return r;
        }

        //24/10/2016
        //*******************INGRESO AL SISTEMA
        public Boolean GuardarAccesoSistema(string sCodUsuario, string sCodOpcion, string sDescOpcion, string sAccion,
                                            string sFecha, string sMaquinaIP, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ACCESOS.P_GRABA_ACCESO_SISTEMA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_codigo_opcion", OracleDbType.NVarchar2, 200)).Value = sCodOpcion;
            myCMD.Parameters.Add(new OracleParameter("Pv_descripcion_opcion", OracleDbType.NVarchar2, 200)).Value = sDescOpcion;
            myCMD.Parameters.Add(new OracleParameter("Pv_accion", OracleDbType.NVarchar2, 200)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_maquina_ip", OracleDbType.NVarchar2, 200)).Value = sMaquinaIP;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
            }
            return r;
        }
    }
}
