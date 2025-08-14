using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using CapaDatosObjetos;
using CapaDeDatos;

namespace CapaDatosDAL
{
    public class clsProductosColocaciones : clsConectar
    {
        public clsProductosColocaciones(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        public clsProductosColocaciones(objGeneral obj)
            : base(obj)
        { }

        //21/09/2016
        //******Configuraciones/ConfigProdColocaciones.aspx
        public DataSet ListProdColocaciones(string sCodEmpresa, string sCodMoneda, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_COLOCACIONES.P_PRODUCTOS_COLOCACIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;

            myCMD.Parameters.Add("C_PRODUCTOS_COLOCACIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //21/09/2016
        //******Configuraciones/ConfigProdColocaciones.aspx
        public Boolean GuardarProdColocaciones(string sCodEmpresa, string sCodigoUsuario, string sCodMoneda, string sCodProd, string sDecripcion, string sCodGrupo, 
                                               string sSolicitud, string sEstado, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_COLOCACIONES.P_MANT_PRODUCTOS_COLOCACIONES", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("Pv_Descripcion", OracleDbType.NVarchar2, 200)).Value = sDecripcion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Grupo", OracleDbType.Decimal)).Value = sCodGrupo;
            myCMD.Parameters.Add(new OracleParameter("Pv_Solicitud", OracleDbType.NVarchar2, 200)).Value = sSolicitud;
            myCMD.Parameters.Add(new OracleParameter("Pv_Estado", OracleDbType.NVarchar2, 200)).Value = sEstado;
            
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

        //21/09/2016
        //******Configuraciones/ConfigProdColocaciones.aspx
        public DataSet ListParamConfiguracion(string sCodEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_COLOCACIONES.P_PARAMETROS_CONFIGURACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;

            myCMD.Parameters.Add("C_PARAMETROS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //21/09/2016
        //******Configuraciones/ConfigProdColocaciones.aspx
        public Boolean GuardarParamConfiguracion(string sCodEmpresa, string sCodigoUsuario, string sCodColocacion, string sDecripcion, string sSolicitud, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_COLOCACIONES.P_MANT_PARAMETROS_CONF", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Colocacion", OracleDbType.Decimal)).Value = sCodColocacion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Descripcion", OracleDbType.NVarchar2, 200)).Value = sDecripcion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Solicitud", OracleDbType.NVarchar2, 200)).Value = sSolicitud;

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

        //21/09/2016
        //******Configuraciones/ConfigProdColocaciones.aspx
        public DataSet ListParamConfiProducto(string sCodEmpresa, string sCodMoneda, string sCodProd,out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_COLOCACIONES.P_PARAMETROS_CONF_PROD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodProd;

            myCMD.Parameters.Add("C_PARAM_PRODUCTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //21/09/2016
        //******Configuraciones/ConfigProdColocaciones.aspx
        public Boolean GuardarAsignacionParamConfig(string sCodEmpresa, string sCodigoUsuario, string sCodMoneda, string sCodProd, string sCodColocacion, string sSolicitud, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_COLOCACIONES.P_ASIGNA_PARAMETROS_PROD", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Colocacion", OracleDbType.Decimal)).Value = sCodColocacion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Solicitud", OracleDbType.NVarchar2, 200)).Value = sSolicitud;

            myCMD.Parameters.Add("C_PARAM_PRODUCTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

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

        //21/09/2016
        //******Configuraciones/ConfigProdColocaciones.aspx
        public DataSet ListaTasaProducto(string sCodEmpresa, string sCodMoneda, string sCodProd,string sCodColocacion, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_COLOCACIONES.P_TASA_PRODUCTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Colocacion", OracleDbType.Decimal)).Value = sCodColocacion;

            myCMD.Parameters.Add("C_TASA_PRODUCTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //21/09/2016
        //******Configuraciones/ConfigProdColocaciones.aspx
        public Boolean GuardarTasaProducto(string sCodEmpresa, string sCodigoUsuario, string sCodMoneda, string sCodProd, string sCodColocacion, string sTipo,
                                           string sPeriodicidad, string sCodInteres, string sTasa, string sFecViIni, string sFecViFin,string sModInteres,
                                           string sSolicitud,out string sCodIntTasa,out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_COLOCACIONES.P_CONFIGURA_TASA_PRODUCTO", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Colocacion", OracleDbType.Decimal)).Value = sCodColocacion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Tipo", OracleDbType.NVarchar2, 200)).Value = sTipo;
            myCMD.Parameters.Add(new OracleParameter("Pv_Periodicidad", OracleDbType.NVarchar2, 200)).Value = sPeriodicidad;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pn_CodigoInteres", OracleDbType.Decimal);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = new OracleDecimal(Decimal.TryParse(sCodInteres, out sDecimal) ? sDecimal : 0);


            myCMD.Parameters.Add(new OracleParameter("Pn_tasa", OracleDbType.Decimal)).Value = sTasa;
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaVigIni", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecViIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaVigFin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecViFin).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_ModificaInteres", OracleDbType.NVarchar2, 200)).Value = sModInteres;
            myCMD.Parameters.Add(new OracleParameter("Pv_Solicitud", OracleDbType.NVarchar2, 200)).Value = sSolicitud;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodIntTasa = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();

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


        //22/09/2016
        //******Configuraciones/ConfigProdColocaciones.aspx
        public DataSet ListaMoraProductos(string sCodEmpresa, string sCodMoneda, string sCodProd, string sCodColocacion, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_COLOCACIONES.P_MORA_PRODUCTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Colocacion", OracleDbType.Decimal)).Value = sCodColocacion;

            myCMD.Parameters.Add("C_MORA_PRODUCTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //21/09/2016
        //******Configuraciones/ConfigProdColocaciones.aspx
        public Boolean GuardarMoraProducto(string sCodEmpresa, string sCodigoUsuario, string sCodMoneda, string sCodProd, string sCodColocacion, string sCodMora, string sTipo,
                                           string sPeriodicidad, string sTasa, string sFecViIni, string sFecViFin,string sSolicitud, DataSet ds,out string sCodMoraInt,out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_COLOCACIONES.P_CONFIGURA_MORA_PRODUCTO", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Colocacion", OracleDbType.Decimal)).Value = sCodColocacion;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pn_CodigoMora", OracleDbType.Decimal);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = new OracleDecimal(Decimal.TryParse(sCodMora, out sDecimal) ? sDecimal : 0);

            myCMD.Parameters.Add(new OracleParameter("Pv_Tipo", OracleDbType.NVarchar2, 200)).Value = sTipo;
            myCMD.Parameters.Add(new OracleParameter("Pv_Periodicidad", OracleDbType.NVarchar2, 200)).Value = sPeriodicidad;
            myCMD.Parameters.Add(new OracleParameter("Pn_tasa", OracleDbType.Decimal)).Value = sTasa;
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaVigIni", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecViIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaVigFin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecViFin).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_Solicitud", OracleDbType.NVarchar2, 200)).Value = sSolicitud;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodMoraInt = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sError.Trim().Length == 0 && sPVError.Length == 0)
            {
                if (sSolicitud == "GRABAR")
                {
                    int con = 1;
                    for (int i = 0; i < ds.Tables["ParamMora"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_CONF_PRODUCTOS_COLOCACIONES.P_MAT_PARAM_MORA";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("Pn_codigo_grupo", OracleDbType.Decimal)).Value = ds.Tables["ParamMora"].Rows[i]["Pn_codigo_grupo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_dias_mora_ini", OracleDbType.Decimal)).Value = ds.Tables["ParamMora"].Rows[i]["Pn_dias_mora_ini"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_dias_mora_fin", OracleDbType.Decimal)).Value = ds.Tables["ParamMora"].Rows[i]["Pn_dias_mora_fin"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_recargo_mpra", OracleDbType.Decimal)).Value = ds.Tables["ParamMora"].Rows[i]["Pn_recargo_mpra"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_Elimina", OracleDbType.Decimal)).Value = con;

                        con = con + 1;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                        {
                            if (sPVError.Length != 0)
                            {
                                sPVError = "MENSAJE BD : GUARDAR PARAM. MORA  : P_MAT_PARAM_MORA : " + sPVError;
                            }
                            if (sError.Length != 0)
                            {
                                sError = "ERROR : GUARDAR PARAM. MORA : P_MAT_PARAM_MORA : " + sError;
                            }
                            myTrans1.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                }
            }
            else
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            myTrans1.Commit();
            return r;
        }

        //22/09/2016
        //******Configuraciones/ConfigProdColocaciones.aspx
        public DataSet ListaCupoProductos(string sCodEmpresa, string sCodMoneda, string sCodProd, string sCodColocacion, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_COLOCACIONES.P_CUPOS_PRODUCTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Colocacion", OracleDbType.Decimal)).Value = sCodColocacion;

            myCMD.Parameters.Add("C_CUPOS_PRODUCTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //21/09/2016
        //******Configuraciones/ConfigProdColocaciones.aspx
        public Boolean GuardarCupoProducto(string sCodEmpresa, string sCodigoUsuario, string sCodMoneda, string sCodProd, string sCodColocacion, string sCodCupo, string sValDesde,
                                           string sValHasta, string sFecViIni, string sFecViFin, string sPlazoMesIni,string sPlazoMesFin,string sSolicitud,
                                           out string sCodCupoInt,out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_COLOCACIONES.P_CONFIGURA_CUPOS_PRODUCTO", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Colocacion", OracleDbType.Decimal)).Value = sCodColocacion;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pn_CodigoCupo", OracleDbType.Decimal);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = new OracleDecimal(Decimal.TryParse(sCodCupo, out sDecimal) ? sDecimal : 0);

            myCMD.Parameters.Add(new OracleParameter("Pn_Valor_Desde", OracleDbType.Decimal)).Value = sValDesde;
            myCMD.Parameters.Add(new OracleParameter("Pn_Valor_Hasta", OracleDbType.Decimal)).Value = sValHasta;
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecViIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecViFin).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pn_PlzMes_Inicial", OracleDbType.Decimal)).Value =sPlazoMesIni;
            myCMD.Parameters.Add(new OracleParameter("Pn_PlzMes_Final", OracleDbType.Decimal)).Value = sPlazoMesFin;
            myCMD.Parameters.Add(new OracleParameter("Pv_Solicitud", OracleDbType.NVarchar2, 200)).Value = sSolicitud;
            
            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodCupoInt = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();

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

        //22/09/2016
        //******Configuraciones/ConfigProdColocaciones.aspx
        public DataSet ListaRubrosProductos(string sCodEmpresa, string sCodMoneda, string sCodProd, string sCodColocacion, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_COLOCACIONES.P_RUBROS_PRODUCTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Colocacion", OracleDbType.Decimal)).Value = sCodColocacion;

            myCMD.Parameters.Add("C_RUBROS_PRODUCTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //21/09/2016
        //******Configuraciones/ConfigProdColocaciones.aspx
        public Boolean GuardarRubrosProducto(string sCodEmpresa, string sCodMoneda, string sCodProd, string sCodColocacion, string sCodRubro, string sDescripcion,
                                           string sTipo, string sAbreviado, string sPocValor, string sValor, string sTipoCuenta, string sFormaAplica,string sFechaIncial,string sFechaFinal,string sTipoCalculo,string sObtencionDatos,string sModValor, 
                                           string sSumaValSoli,string sFormaCalculo,string sCalSaldoInso,string sSolicitud, DataSet ds, out string sCodRubroInt,out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_COLOCACIONES.P_CONFIGURA_RUBROS_PRODUCTO", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Colocacion", OracleDbType.Decimal)).Value = sCodColocacion;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pn_Codigo_ot_Rub_ad", OracleDbType.Decimal);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = new OracleDecimal(Decimal.TryParse(sCodRubro, out sDecimal) ? sDecimal : 0);

            myCMD.Parameters.Add(new OracleParameter("Pv_descripcion", OracleDbType.NVarchar2, 200)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo", OracleDbType.NVarchar2, 200)).Value = sTipo;
            myCMD.Parameters.Add(new OracleParameter("Pv_abreviado", OracleDbType.NVarchar2, 200)).Value = sAbreviado;
            myCMD.Parameters.Add(new OracleParameter("Pv_porc_valor", OracleDbType.NVarchar2, 200)).Value = sPocValor;
            myCMD.Parameters.Add(new OracleParameter("Pn_valor", OracleDbType.Decimal)).Value = sValor;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_cta", OracleDbType.NVarchar2, 200)).Value = sTipoCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_forma_aplica", OracleDbType.Decimal)).Value = sFormaAplica;
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_calculo", OracleDbType.NVarchar2, 200)).Value = sTipoCalculo;
            myCMD.Parameters.Add(new OracleParameter("Pv_obtencion_datos", OracleDbType.NVarchar2, 200)).Value = sObtencionDatos;
            myCMD.Parameters.Add(new OracleParameter("Pv_modifica_valor", OracleDbType.NVarchar2, 200)).Value = sModValor;
            myCMD.Parameters.Add(new OracleParameter("Pv_suma_al_valor_solicitado", OracleDbType.NVarchar2, 200)).Value = sSumaValSoli;
            myCMD.Parameters.Add(new OracleParameter("Pv_forma_calculo", OracleDbType.NVarchar2, 200)).Value = sFormaCalculo;
            myCMD.Parameters.Add(new OracleParameter("Pv_calculo_saldo_insoluto", OracleDbType.NVarchar2, 200)).Value = sCalSaldoInso;
            myCMD.Parameters.Add(new OracleParameter("Pv_Solicitud", OracleDbType.NVarchar2, 200)).Value = sSolicitud;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodRubroInt = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sError.Trim().Length == 0 && sPVError.Length == 0)
            {
                if (sTipoCuenta == "S")
                {
                    int sSoliTransa = 1;
                    for (int i = 0; i < ds.Tables["ConfigTransa"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_CONF_PRODUCTOS_COLOCACIONES.P_CONFIGURA_TRANSA_RUBROS";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = ds.Tables["ConfigTransa"].Rows[i]["Pn_Codigo_Producto"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = ds.Tables["ConfigTransa"].Rows[i]["Pn_Codigo_Transaccion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = ds.Tables["ConfigTransa"].Rows[i]["Pn_Codigo_Concepto"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Ot_Rub_Ad", OracleDbType.Decimal)).Value = sCodRubroInt;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Tipo", OracleDbType.Decimal)).Value = ds.Tables["ConfigTransa"].Rows[i]["Pn_Tipo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pv_Solicitud", OracleDbType.Decimal)).Value = sSoliTransa;
                        sSoliTransa = sSoliTransa + 1;
                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sPVError.Length != 0 || sError.Length != 0)
                        {
                            if (sPVError.Length != 0)
                            {
                                sPVError = "MENSAJE BD : GUARDAR RUBROS TRANSA. : P_CONFIGURA_TRANSA_RUBROS : " + sPVError;
                            }
                            if (sError.Length != 0)
                            {
                                sError = "ERROR : GUARDAR RUBROS TRANSA. : P_CONFIGURA_TRANSA_RUBROS : " + sError;
                            }
                            myTrans1.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                }                
            }
            else
            {
                myTrans1.Rollback();
                cn.Close();
                return r; 
            }
            myTrans1.Commit();
            return r;
        }

        //26/09/2016
        //*****configuraciones/ConfigPordColocaciones.aspx
        public DataSet CargarListaGrupSeg(out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_COLOCACIONES.P_CONSULTA_SEGMENTOS_CRED", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //29/09/2016
        //*****configuraciones/ConfigPordColocaciones.aspx
        public DataSet ListaTransaRubros(string sCodEmpresa, string sCodMoneda, string sCodRubro, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_COLOCACIONES.P_TRANSACCIONES_RUBROS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Ot_Rub_Ad", OracleDbType.Decimal)).Value = sCodRubro;

            myCMD.Parameters.Add("C_TRANSA_RUBROS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);            

            return dt;
        }

        //03/10/2016
        //*****configuraciones/ConfigPordColocaciones.aspx
        public DataSet ListaParamMora(string sCodGrupo,out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_COLOCACIONES.P_CONSULTA_PARAM_MORA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_GRUPO", OracleDbType.Decimal)).Value = sCodGrupo;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //04/10/2016
        //*****configuraciones/ConfigPordColocaciones.aspx
        public DataSet ListaProdTransa(string sCodEmpresa,string sCodMoneda, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_COLOCACIONES.P_LISTA_PRODUCTOS_TIPOCLI", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;

            myCMD.Parameters.Add("C_PRODUCTOS_TIPOCLI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);            

            return dt;
        }

        //04/10/2016
        //*****configuraciones/ConfigPordColocaciones.aspx
        public DataSet ListaTransacciones(string sCodEmpresa, string sCodMoneda, string sCodProducto, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_COLOCACIONES.P_LISTA_TRANSACCIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodProducto;

            myCMD.Parameters.Add("C_TRANSACCIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //04/10/2016
        //*****configuraciones/ConfigPordColocaciones.aspx
        public DataSet ListaConceptos(string sCodEmpresa, string sCodMoneda, string sCodProducto, string sCodTransa,string sCodConcepto,string sCodConta,out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_COLOCACIONES.P_LISTA_CONCEPTOSTRANSAC", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Concepto", OracleDbType.NVarchar2, 200)).Value = sCodConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Contabiliza", OracleDbType.Decimal)).Value = sCodConta;

            myCMD.Parameters.Add("C_CONCEPTOSTRANS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //10/10/2016
        //*****configuraciones/ConfigContaPagosCredito.aspx
        public DataSet ListaEstCartera(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PROCESOS_CONTABLES.P_CARGAR_ESTADO_CARTERA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_ESTADO_CARTERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //10/10/2016
        //*****configuraciones/ConfigContaPagosCredito.aspx
        public DataSet ListaDesCampo(out string sPvError, out string sError)
        {           
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_COLOCACIONES.P_CARGAR_DESC_CAMPO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //10/10/2016
        //*****configuraciones/ConfigContaPagosCredito.aspx
        public DataSet ListaContaPagosCred(string sCodGrupo,string sEstCartera,out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_COLOCACIONES.P_LISTA_CONTA_PAGOS_CREDITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_GRUPO", OracleDbType.Decimal)).Value = sCodGrupo;
            myCMD.Parameters.Add(new OracleParameter("PV_EST_CARTERA", OracleDbType.NVarchar2, 200)).Value = sEstCartera;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }


        //10/10/2016
        //******Configuraciones/ConfigContaPagosCredito.aspx
        public Boolean ActualizarPagosCred(string sCodigoUsuario, string sComConcepto, string sCodTransa, string sCuentaConta, string sDebCred, string sNumLinea, string sCodProcesoRecla,
                                           string sCodGrupo, string sEstadoCartera, string sCodMoneda, string sCodCampo, out string sMensaje, out string sPVError, out string sError)
        {            
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_COLOCACIONES.P_MANT_CONTA_PAGOS_CRED", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PV_COM_CONCEPTO", OracleDbType.NVarchar2, 200)).Value = sComConcepto;
            myCMD.Parameters.Add(new OracleParameter("PN_COD_TRANSA", OracleDbType.Decimal)).Value = sCodTransa;
            myCMD.Parameters.Add(new OracleParameter("PV_CUENTA_CONTA", OracleDbType.NVarchar2, 200)).Value = sCuentaConta;
            myCMD.Parameters.Add(new OracleParameter("PV_DEB_CRED", OracleDbType.NVarchar2, 200)).Value = sDebCred;
            myCMD.Parameters.Add(new OracleParameter("PN_NUM_LINEA_CONTA", OracleDbType.Decimal)).Value = sNumLinea;
            myCMD.Parameters.Add(new OracleParameter("PN_COD_PROCESO_RECLA", OracleDbType.Decimal)).Value = sCodProcesoRecla;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_GRUPO", OracleDbType.Decimal)).Value = sCodGrupo;
            myCMD.Parameters.Add(new OracleParameter("PV_ESTADO_CARTERA", OracleDbType.NVarchar2, 200)).Value = sEstadoCartera;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MONEDA", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_CAMPO", OracleDbType.Decimal)).Value = sCodCampo;

            OracleParameter paramter0 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter0.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();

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

         //18/10/2016
        //*****configuraciones/ProcesosContaOtorgamiento.aspx
        public DataSet ListaProcesosOtor(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PROCESOS_CONTABLES.P_LISTA_PROC_OTORGA_CR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_PROCESOS_CRED", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);            

            return dt;
        }

        //18/10/2016
        //******Configuraciones/ProcesosContaOtorgamiento.aspx
        public Boolean GuardarProcOtor(string sCodEmpresa,string sCodigoUsuario, string sCodProConta,string sCodGrupo,string sObservacion,string sCodTransa,string sAccion, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONF_PROCESOS_CONTABLES.P_GRABA_PROC_OTORGA_CR", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_proc_contable", OracleDbType.Decimal)).Value = sCodProConta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Grupo", OracleDbType.Decimal)).Value = sCodGrupo;
            myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2, 200)).Value = sObservacion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_accion", OracleDbType.NVarchar2, 200)).Value = sAccion;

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

        

         //18/10/2016
        //*****configuraciones/ConfigContaPagosCredito.aspx
        public DataSet ListaConceptosOT(string sCodEmpresa,string sCodMoneda,string sCodTransaOT,out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_CONSULTA_CONCEPTOS_OT", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MONEDA", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("PN_COD_OT_TRANSA", OracleDbType.Decimal)).Value = sCodTransaOT;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }


        //20/10/2016
        //******Configuraciones/MantenimientoGruposSegmentos.aspx
        public DataSet ListaGruposSegmento(out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_COLOCACIONES.P_CONSULTA_GRUPOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //20/10/2016
        //******Configuraciones/MantenimientoGruposSegmentos.aspx
        public Boolean GuardarGruposSegmentos(string sAccion,string sCodigoUsuario, string sCodEmpresa, string sCodGrupo, string sDecripcion, string sDiasDecVen, 
                                              string sCodSuper,  out string sMensaje,out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_COLOCACIONES.P_MANT_GRUPOS_SEGMENTOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2, 200)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_GRUPO", OracleDbType.Decimal)).Value = sCodGrupo;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2, 200)).Value = sDecripcion;
            myCMD.Parameters.Add(new OracleParameter("PN_DIAS_DECLA_VEN", OracleDbType.Decimal)).Value = sDiasDecVen;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_SUPER", OracleDbType.NVarchar2, 200)).Value = sCodSuper;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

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
 