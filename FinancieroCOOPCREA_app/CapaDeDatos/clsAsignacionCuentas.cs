using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;

namespace CapaDeDatos
{
    public class clsAsignacionCuentas: clsConectar
    {
        public clsAsignacionCuentas(objGeneral obj)
            : base(obj)
        { }

        public DataSet CargarDatosCuentas(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoSocio,
                                        out string sNombre, out string sID, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ASIGNACION_CUENTAS.P_OBTIENE_CUENTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_NombresSocio", OracleDbType.NVarchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Identificacion", OracleDbType.NVarchar2, 2000);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 2000);
            paramter3.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet d = DevolverDataSet(myCMD, out sError);
            sNombre = Convert.ToString(paramter1.Value);
            sID = Convert.ToString(paramter2.Value);
            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
            return d;
        }

        public DataSet CargarDatosCuentasFirmantes(string sCodigoNumeroCuenta,string sCodigoProducto,string sCodigoCodigoMoneda,
                                                   string sCodigoTipoCliente, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ASIGNACION_CUENTAS.P_FIRMANTES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CuenNumeroCuenta", OracleDbType.Decimal)).Value = sCodigoNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_FIRMANTES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosFirmantes(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ASIGNACION_CUENTAS.P_TIPOS_FIRMANTES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_TiposFimantes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosP_CUENTA_SELECCION(string sCodigoEmpresa, string sCodigoCodigoMoneda, string sCodigoSocio,
                                                   string sCodigoNumeroCuenta, string sCodigoProducto, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ASIGNACION_CUENTAS.P_CUENTA_SELECCION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_CuenNumeroCuenta", OracleDbType.Decimal)).Value = sCodigoNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add("C_CUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosP_FIRMANTES_SELECCION(string sCodigoNumeroCuenta, string sCodigoProducto, string sCedulaFirmante,
                                                   string sCodigoCodigoMoneda, string sCodigoTipoCliente, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ASIGNACION_CUENTAS.P_FIRMANTES_SELECCION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CuenNumeroCuenta", OracleDbType.Decimal)).Value = sCodigoNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_numero_id", OracleDbType.NVarchar2, 200)).Value = sCedulaFirmante;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_FIRMANTES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean GrabarAsignarNumeroLibreta(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoActFinanciera,
                            string sCodigoTipoCliente, string sCodigoProducto, string sCodigoSocio, string sNumCuenta,
                            string sNumeroLibreta, string sCodigoUsuario, string sHost, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_ASIGNACION_CUENTAS.P_ASIGNA_LIBRETA";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cod_Act_Finan", OracleDbType.Decimal)).Value = sCodigoActFinanciera;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_Cli", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_CuenNumeroCuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_CuenNumeroLibreta", OracleDbType.NVarchar2, 200)).Value = sNumeroLibreta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_Host", OracleDbType.NVarchar2, 200)).Value = sHost;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
           // sPVError = Convert.ToString(paramter1.Value);
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {
                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }
            cn.Close();
            return r;
        }

        public Boolean GrabarAsignarCuentas(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoActFinanciera,
                                    string sCodigoTipoCliente, string sCodigoProducto, string sCodigoSocio, string sNumCuenta,
                                    string sSinonimo, string sIdentificacion, string sBeneficiario, string sTipoFirma,
                                    string sCodigoUsuario, string sHost, string sEjecutar, string sTipoCuenta, string sCodMenorEdad, 
                                    string sObservaciones, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_ASIGNACION_CUENTAS.P_ASIGNA_CUENTA";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cod_Act_Finan", OracleDbType.Decimal)).Value = sCodigoActFinanciera;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_Cli", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_CuenNumeroCuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_SinonimoCuen", OracleDbType.NVarchar2, 200)).Value = sSinonimo;
            myCMD.Parameters.Add(new OracleParameter("Pv_IdentificaCuen", OracleDbType.NVarchar2, 200)).Value = sIdentificacion;
            myCMD.Parameters.Add(new OracleParameter("Pv_BeneficiarioCuen", OracleDbType.NVarchar2, 200)).Value = sBeneficiario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_firm_codigo", OracleDbType.Decimal)).Value = sTipoFirma;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_Host", OracleDbType.NVarchar2, 200)).Value = sHost;
            myCMD.Parameters.Add(new OracleParameter("Pv_Ejecutar", OracleDbType.NVarchar2, 200)).Value = sEjecutar;
            myCMD.Parameters.Add(new OracleParameter("Pv_Tipo_cuenta", OracleDbType.NVarchar2, 2)).Value = sTipoCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_Cod_menor_edad", OracleDbType.Decimal)).Value = sCodMenorEdad;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            //sPVError = Convert.ToString(paramter1.Value);
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {
                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }
            cn.Close();
            return r;
        }

        public Boolean GrabarAsignarFirmantes(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoActFinanciera,
                                    string sCodigoTipoCliente, string sCodigoProducto, string sNumCuenta, string sCodigoID,
                                    string sIDFirmanteNuevo, string sIDFirmanteAnterior, string sApellidoMat, string sApellidoPat,
                                    string sNombres, string sDireccion, string sCallePrincipal, string sCalleSecundaria,
                                    string sSector, string sNumeroCasa, string sTelefonos, string sFirmaPrincipal,
                                    string sSexo, string sCodigoUsuario, string sTerminal, string sEsSocio, 
                                    string sCodigoSocio,string sEmail, string sEjecutar, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_ASIGNACION_CUENTAS.P_ASIGNA_FIRMANTE";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cod_Act_Finan", OracleDbType.Decimal)).Value = sCodigoActFinanciera;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_Cli", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_CuenNumeroCuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_iden_codigo", OracleDbType.NVarchar2, 200)).Value = sCodigoID;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_numero_id_nue", OracleDbType.NVarchar2, 200)).Value = sIDFirmanteNuevo;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_numero_id_ant", OracleDbType.NVarchar2, 200)).Value = sIDFirmanteAnterior;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_apellido_mat", OracleDbType.NVarchar2, 200)).Value = sApellidoMat;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_apellido_pat", OracleDbType.NVarchar2, 200)).Value = sApellidoPat;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_nombres", OracleDbType.NVarchar2, 200)).Value = sNombres;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_lugar_dir", OracleDbType.NVarchar2, 200)).Value = sDireccion;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_calle_prin", OracleDbType.NVarchar2, 200)).Value = sCallePrincipal;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_calle_secu", OracleDbType.NVarchar2, 200)).Value = sCalleSecundaria;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_sector", OracleDbType.NVarchar2, 200)).Value = sSector;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_numerocasa", OracleDbType.NVarchar2, 200)).Value = sNumeroCasa;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_telefonos", OracleDbType.NVarchar2, 200)).Value = sTelefonos;
            myCMD.Parameters.Add(new OracleParameter("Pn_firm_principal", OracleDbType.Decimal)).Value = sFirmaPrincipal;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_sexo", OracleDbType.NVarchar2, 200)).Value = sSexo;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2, 200)).Value = sTerminal;
            myCMD.Parameters.Add(new OracleParameter("pv_es_socio", OracleDbType.NVarchar2, 10)).Value = sEsSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_e_mail", OracleDbType.NVarchar2, 200)).Value = sEmail;

            myCMD.Parameters.Add(new OracleParameter("Pv_Ejecutar", OracleDbType.NVarchar2, 200)).Value = sEjecutar;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {
                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }
            cn.Close();
            return r;
        }


        //---06/03/2019
        //---~/AsignacionCuentasNumeroLibreta.aspx
        public Boolean GrabarCuentasAPPWEB(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoActFinanciera,
                                           string sCodigoTipoCliente, string sCodigoProducto, string sNumCuenta, string sCodigoID,
                                           string sIDFirmanteNuevo, string sIDFirmanteAnterior, string sApellidoMat, string sApellidoPat,
                                           string sNombres, string sDireccion, string sCallePrincipal, string sCalleSecundaria,
                                           string sSector, string sNumeroCasa, string sTelefonos, string sFirmaPrincipal,
                                           string sSexo, string sCodigoUsuario, string sTerminal, string sEsSocio,
                                           string sCodigoSocio, string sEmail, string sCodigoSocioTitular, string sEjecutar, 
                                           string sTipoUsuario, string sUsuarioWeb, string sClaveWeb, string sCodigoSucursal, string sCodigoAgencia, string sEstado,
                                           out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_ASIGNACION_CUENTAS.P_GUARDA_CUENTAS_APP_WEB";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cod_Act_Finan", OracleDbType.Decimal)).Value = sCodigoActFinanciera;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_Cli", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_CuenNumeroCuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_iden_codigo", OracleDbType.NVarchar2, 200)).Value = sCodigoID;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_numero_id_nue", OracleDbType.NVarchar2, 200)).Value = sIDFirmanteNuevo;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_numero_id_ant", OracleDbType.NVarchar2, 200)).Value = sIDFirmanteAnterior;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_apellido_mat", OracleDbType.NVarchar2, 200)).Value = sApellidoMat;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_apellido_pat", OracleDbType.NVarchar2, 200)).Value = sApellidoPat;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_nombres", OracleDbType.NVarchar2, 200)).Value = sNombres;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_lugar_dir", OracleDbType.NVarchar2, 200)).Value = sDireccion;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_calle_prin", OracleDbType.NVarchar2, 200)).Value = sCallePrincipal;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_calle_secu", OracleDbType.NVarchar2, 200)).Value = sCalleSecundaria;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_sector", OracleDbType.NVarchar2, 200)).Value = sSector;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_numerocasa", OracleDbType.NVarchar2, 200)).Value = sNumeroCasa;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_telefonos", OracleDbType.NVarchar2, 200)).Value = sTelefonos;
            myCMD.Parameters.Add(new OracleParameter("Pn_firm_principal", OracleDbType.Decimal)).Value = sFirmaPrincipal;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_sexo", OracleDbType.NVarchar2, 200)).Value = sSexo;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2, 200)).Value = sTerminal;
            myCMD.Parameters.Add(new OracleParameter("pv_es_socio", OracleDbType.NVarchar2, 10)).Value = sEsSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_e_mail", OracleDbType.NVarchar2, 200)).Value = sEmail;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio_titular", OracleDbType.Decimal)).Value = sCodigoSocioTitular;
            myCMD.Parameters.Add(new OracleParameter("Pv_Ejecutar", OracleDbType.NVarchar2, 200)).Value = sEjecutar;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_usuario", OracleDbType.NVarchar2, 200)).Value = sTipoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_usuario", OracleDbType.NVarchar2, 200)).Value = sUsuarioWeb;
            myCMD.Parameters.Add(new OracleParameter("pv_clave", OracleDbType.NVarchar2, 200)).Value = sClaveWeb;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = sEstado;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {
                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }

            cn.Close();
            return r;
        }

        public DataSet sGeneraClaveUsuario(string sCodigoSocio, out string sUsuarioWeb, out string sClaveWeb, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_GENERA_USUARIO_CLAVE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodigoSocio;

            OracleParameter paramterUsuario = myCMD.Parameters.Add("PV_USUARIO", OracleDbType.NVarchar2, 2000);
            paramterUsuario.Direction = ParameterDirection.Output;

            OracleParameter paramterClave = myCMD.Parameters.Add("PV_CLAVE", OracleDbType.NVarchar2, 2000);
            paramterClave.Direction = ParameterDirection.Output;
           
            DataSet d = DevolverDataSet(myCMD, out sError);

            sUsuarioWeb = paramterUsuario.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterUsuario.Value.ToString();
            sClaveWeb = paramterClave.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterClave.Value.ToString();
            
            return d;
        }
        
        //---06/03/2019
        //---~/AsignacionCuentasNumeroLibreta.aspx
        public DataSet ListaCuentasAPPWEB(string sCodigoNumeroCuenta, string sCodigoProducto, string sCodigoCodigoMoneda,
                                          string sCodigoTipoCliente, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ASIGNACION_CUENTAS.P_LISTA_CUENTAS_APP_WEB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CuenNumeroCuenta", OracleDbType.Decimal)).Value = sCodigoNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_FIRMANTES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        //---07/03/2019
        //---~/AsignacionCuentasNumeroLibreta.aspx
        public DataSet DatosSocioCuentas(string sCodigoSocio, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ASIGNACION_CUENTAS.P_DATOS_SOCIOS_CUENTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_DATOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //---04/02/2020
        //---~/Lista de menores de edad asigandos a socio
        public DataSet DatosSocioMenoresEdad(string sCodigoSocio, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ASIGNACION_CUENTAS.P_DATOS_SOCIOS_MENORES_EDAD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_DATOS_SOCIO_MENOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //---11/11/2020
        //---~/Elimina Firmantes asigandos al socio.
        public Boolean EliminarFirmantes(string sIDFirmante, string sCodigoProducto, string sNumCuenta, string sCodigoUsuario,
                                         string sCodigoSucursal, string sCodigoAgencia, string sTerminal, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_ASIGNACION_CUENTAS.P_ELIMINA_FIRMANTE";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_firm_numero_id", OracleDbType.NVarchar2, 200)).Value = sIDFirmante;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2, 200)).Value = sTerminal;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {
                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }
            cn.Close();
            return r;
        }
    }
}
