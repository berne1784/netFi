using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatosObjetos;
using CapaDeDatos;
using Oracle.DataAccess.Types;
using Oracle.DataAccess.Client;
using System.Data;

namespace CapaSCI
{
    public class clsSCI : clsConectar
    {
        public clsSCI(objGeneral obj)
            : base(obj)
        { }

        //******FUNCIONES SCI
        public Boolean GuardarDatosArchivoSCI(DataSet ds, string sCodUsuario, out string sPVSecuencia, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL.P_INSERTA_CABECERA_SCI_2", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_fecha_Oci", OracleDbType.NVarchar2)).Value = ds.Tables["CABECERA"].Rows[0]["Column1"].ToString();
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Total_Oci", OracleDbType.Decimal)).Value = ds.Tables["CABECERA"].Rows[0]["Column2"].ToString();
            myCMD.Parameters.Add(new OracleParameter("Pn_Valor_Total_Oci", OracleDbType.Decimal)).Value = ds.Tables["CABECERA"].Rows[0]["Column3"].ToString();
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Corte", OracleDbType.Decimal)).Value = ds.Tables["CABECERA"].Rows[0]["Column4"].ToString();
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;

            OracleParameter paramter = myCMD.Parameters.Add("Pv_secuencia", OracleDbType.NVarchar2, 200);
            paramter.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVSecuencia = paramter.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter.Value.ToString();
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sPVError.Trim().Length == 0 && sError.Trim().Length == 0)
            {
                for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans1;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TRANSFERENCIAS_BCO_CENTRAL.P_INSERTA_DETALLE_SCI_2";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("Pd_fechor_ifi_cobradora", OracleDbType.NVarchar2)).Value = ds.Tables["DETALLE"].Rows[i]["Column1"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_num_ref_ifi_cobradora", OracleDbType.NVarchar2)).Value = ds.Tables["DETALLE"].Rows[i]["Column2"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_monto_transferido", OracleDbType.Decimal)).Value = ds.Tables["DETALLE"].Rows[i]["Column3"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_codigo_concepto_oci", OracleDbType.NVarchar2)).Value = ds.Tables["DETALLE"].Rows[i]["Column4"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_cta_ifi_cobradora_bce_1", OracleDbType.NVarchar2)).Value = ds.Tables["DETALLE"].Rows[i]["Column5"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_tipo_cta_cli_cobrador", OracleDbType.NVarchar2)).Value = ds.Tables["DETALLE"].Rows[i]["Column6"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_nombre_cliente_cobrador", OracleDbType.NVarchar2)).Value = ds.Tables["DETALLE"].Rows[i]["Column7"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_cedula_cliente_pagador", OracleDbType.NVarchar2)).Value = ds.Tables["DETALLE"].Rows[i]["Column8"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = ds.Tables["DETALLE"].Rows[i]["Column9"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_tipo_cta_cli_pagador", OracleDbType.NVarchar2)).Value = ds.Tables["DETALLE"].Rows[i]["Column10"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_nombre_cliente_pagador", OracleDbType.NVarchar2)).Value = ds.Tables["DETALLE"].Rows[i]["Column11"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_instruciones_especiales", OracleDbType.NVarchar2)).Value = ds.Tables["DETALLE"].Rows[i]["Column12"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_numero_suministro", OracleDbType.NVarchar2)).Value = ds.Tables["DETALLE"].Rows[i]["Column13"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_numero_referencia_bce", OracleDbType.NVarchar2)).Value = ds.Tables["DETALLE"].Rows[i]["Column14"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_numero_secuencial_bce", OracleDbType.NVarchar2)).Value = ds.Tables["DETALLE"].Rows[i]["Column15"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_cta_ifi_cobradora_bce_2", OracleDbType.NVarchar2)).Value = ds.Tables["DETALLE"].Rows[i]["Column16"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Secuencia", OracleDbType.Decimal)).Value = sPVSecuencia;

                    OracleParameter paramter3 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                    paramter3.Direction = ParameterDirection.Output;


                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                    if (!r || sPVError.Trim().Length != 0 || sError.Trim().Length != 0)
                    {
                        myTrans1.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                myTrans1.Commit();
                cn.Close();
                return r;
            }

            myTrans1.Rollback();
            cn.Close();
            return r;

        }

        public DataSet cargarDatosArchivoSCI(string sCodEmpresa, string sCodSecuencia, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL.P_VALIDA_CARGA_SCI2", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Secuencia", OracleDbType.Decimal)).Value = sCodSecuencia;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DETALLE_SCI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        public DataSet BuscarSCI(string sCodSecuencia, out string mensaje, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL.p_busca_carga_sci2", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Secuencia", OracleDbType.Decimal)).Value = sCodSecuencia;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_mensaje", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DETALLE_SCI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            mensaje = paramter1.Value.ToString();

            return ds;
        }

        //Para generar SCI3
        public DataSet cargarTransaccionesSCI2(string sCodEmpresa,
                                               string sCodSucursal,
                                               string sCodSecuencia,
                                               string sCodUser,
                                               string sNombreMaquina,
                                               out string sPVError,
                                               out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL.P_TRANSACCIONES_SCI2", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSucursal", OracleDbType.Decimal)).Value = sCodSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Secuencia", OracleDbType.Decimal)).Value = sCodSecuencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigoUsuario", OracleDbType.Decimal)).Value = sCodUser;
            myCMD.Parameters.Add(new OracleParameter("Pv_NombreEquipo", OracleDbType.NVarchar2)).Value = sNombreMaquina;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CABECERA_SCI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DETALLE_SCI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }
    }
}
